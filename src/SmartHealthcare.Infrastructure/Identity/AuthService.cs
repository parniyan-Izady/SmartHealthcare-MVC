using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Domain.Enums;
using SmartHealthcare.Domain.ValueObjects;
using SmartHealthcare.Infrastructure.Persistence.DbContext;

namespace SmartHealthcare.Infrastructure.Identity;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IIdentityService _identityService;
    private readonly IPatientRepository _patientRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly ApplicationDbContext _dbContext;
    private readonly JwtSettings _jwtSettings;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IIdentityService identityService,
        IPatientRepository patientRepository,
        IDoctorRepository doctorRepository,
        IUnitOfWork unitOfWork,
        IJwtTokenService jwtTokenService,
        ApplicationDbContext dbContext,
        IOptions<JwtSettings> jwtSettings)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _identityService = identityService;
        _patientRepository = patientRepository;
        _doctorRepository = doctorRepository;
        _unitOfWork = unitOfWork;
        _jwtTokenService = jwtTokenService;
        _dbContext = dbContext;
        _jwtSettings = jwtSettings.Value;
    }

    public async Task<AuthLoginResultDto> LoginWithJwtAsync(
        string email,
        string password,
        bool rememberMe,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(email.Trim());
        if (user is null || !user.IsActive)
        {
            return new AuthLoginResultDto(false, false, null, "Invalid email or password.");
        }

        var signInResult = await _signInManager.CheckPasswordSignInAsync(
            user,
            password,
            lockoutOnFailure: true);

        if (signInResult.IsLockedOut)
        {
            return new AuthLoginResultDto(false, true, null, "Account temporarily locked.");
        }

        if (!signInResult.Succeeded)
        {
            return new AuthLoginResultDto(false, false, null, "Invalid email or password.");
        }

        var session = await CreateSessionWithRefreshTokenAsync(user, rememberMe, cancellationToken);
        return new AuthLoginResultDto(true, false, session, null);
    }

    public async Task<AuthSessionDto?> RefreshSessionAsync(
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            return null;
        }

        var hash = HashToken(refreshToken);
        var stored = await _dbContext.RefreshTokens
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.TokenHash == hash, cancellationToken);

        if (stored is null || !stored.IsActive || !stored.User.IsActive)
        {
            return null;
        }

        var rawNewToken = GenerateOpaqueToken();
        var newHash = HashToken(rawNewToken);
        var newExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays);

        stored.RevokedAtUtc = DateTime.UtcNow;
        stored.ReplacedByTokenHash = newHash;

        _dbContext.RefreshTokens.Add(new RefreshToken
        {
            UserId = stored.UserId,
            TokenHash = newHash,
            ExpiresAtUtc = newExpiresAt
        });

        await _dbContext.SaveChangesAsync(cancellationToken);

        var (fullName, patientId, doctorId) = await ResolveUserProfileInfoAsync(stored.User, cancellationToken);
        var jwt = await _jwtTokenService.GenerateTokenAsync(
            stored.User.Id,
            stored.User.Email ?? string.Empty,
            fullName,
            stored.User.Role.ToString(),
            patientId,
            doctorId,
            rememberMe: true,
            securityStamp: stored.User.SecurityStamp,
            cancellationToken: cancellationToken);

        return new AuthSessionDto(
            stored.User.Id,
            fullName,
            stored.User.Email ?? string.Empty,
            stored.User.Role.ToString(),
            jwt.Token,
            jwt.ExpiresAtUtc,
            rawNewToken,
            newExpiresAt);
    }

    public async Task RevokeRefreshTokenAsync(
        string? refreshToken,
        Guid? userId = null,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var changed = false;

        if (!string.IsNullOrWhiteSpace(refreshToken))
        {
            var hash = HashToken(refreshToken);
            var stored = await _dbContext.RefreshTokens
                .FirstOrDefaultAsync(r => r.TokenHash == hash && r.RevokedAtUtc == null, cancellationToken);
            if (stored is not null)
            {
                stored.RevokedAtUtc = now;
                changed = true;
            }
        }

        if (userId.HasValue)
        {
            var activeTokens = await _dbContext.RefreshTokens
                .Where(r => r.UserId == userId.Value && r.RevokedAtUtc == null)
                .ToListAsync(cancellationToken);

            foreach (var token in activeTokens)
            {
                token.RevokedAtUtc = now;
                changed = true;
            }
        }

        if (changed)
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<AuthSessionDto?> GetCurrentSessionAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null || !user.IsActive)
        {
            return null;
        }

        var (fullName, _, _) = await ResolveUserProfileInfoAsync(user, cancellationToken);
        return new AuthSessionDto(
            user.Id,
            fullName,
            user.Email ?? string.Empty,
            user.Role.ToString());
    }

    public async Task<AuthSessionDto> IssueSessionTokenAsync(
        Guid userId,
        string email,
        string fullName,
        string role,
        bool rememberMe = false,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString())
            ?? throw new UserNotFoundException(userId);

        return await CreateSessionWithRefreshTokenAsync(user, rememberMe, cancellationToken);
    }

    public async Task<UserProfileDto?> GetProfileAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            return null;
        }

        string firstName = string.Empty;
        string lastName = string.Empty;
        string phoneNumber = user.PhoneNumber ?? string.Empty;
        string specialty = string.Empty;
        decimal fee = 0;
        string officeAddress = string.Empty;

        if (user.Role == UserRole.Patient)
        {
            var patient = await _patientRepository.GetByUserIdAsync(userId, cancellationToken);
            if (patient is not null)
            {
                firstName = patient.FirstName;
                lastName = patient.LastName;
                phoneNumber = patient.PhoneNumber?.Value ?? string.Empty;
            }
        }
        else if (user.Role == UserRole.Doctor)
        {
            var doctor = await _doctorRepository.GetByUserIdAsync(userId, cancellationToken);
            if (doctor is not null)
            {
                firstName = doctor.FirstName;
                lastName = doctor.LastName;
                phoneNumber = doctor.PhoneNumber?.Value ?? string.Empty;
                specialty = doctor.MedicalSpecialty;
                fee = doctor.ConsultationFee?.Amount ?? 0;
                officeAddress = doctor.OfficeAddress?.ToString() ?? string.Empty;
            }
        }
        else
        {
            firstName = (user.Email ?? string.Empty).Split('@')[0];
        }

        return new UserProfileDto(
            firstName,
            lastName,
            user.Email ?? string.Empty,
            phoneNumber,
            user.Role.ToString(),
            specialty,
            fee,
            officeAddress);
    }

    public async Task<AuthSessionDto?> UpdateProfileAsync(
        Guid userId,
        string firstName,
        string lastName,
        string phoneNumber,
        string? medicalSpecialty,
        decimal? consultationFee,
        string? officeAddress,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            return null;
        }

        if (user.Role == UserRole.Patient)
        {
            var patient = await _patientRepository.GetByUserIdAsync(userId, cancellationToken);
            if (patient is not null)
            {
                patient.UpdateProfile(
                    firstName.Trim(),
                    lastName.Trim(),
                    patient.Email,
                    new PhoneNumber(phoneNumber.Trim()));
                _patientRepository.Update(patient);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
        }
        else if (user.Role == UserRole.Doctor)
        {
            var doctor = await _doctorRepository.GetByUserIdAsync(userId, cancellationToken);
            if (doctor is not null)
            {
                doctor.UpdateProfile(
                    firstName.Trim(),
                    lastName.Trim(),
                    doctor.Email,
                    new PhoneNumber(phoneNumber.Trim()));

                if (!string.IsNullOrWhiteSpace(medicalSpecialty) &&
                    consultationFee.HasValue &&
                    !string.IsNullOrWhiteSpace(officeAddress))
                {
                    doctor.UpdateDetails(
                        medicalSpecialty.Trim(),
                        new Money(consultationFee.Value),
                        new Address(officeAddress.Trim()));
                }

                _doctorRepository.Update(doctor);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
        }
        else
        {
            var (succeeded, errors) = await _identityService.UpdateStaffMemberAsync(
                new UpdateStaffMemberDto(
                    user.Id,
                    user.Email ?? string.Empty,
                    phoneNumber.Trim(),
                    user.Role),
                cancellationToken);
            if (!succeeded)
            {
                throw new StaffOperationException(errors.FirstOrDefault() ?? "Failed to update profile.");
            }
        }

        return await CreateSessionWithRefreshTokenAsync(user, rememberMe: true, cancellationToken);
    }

    private async Task<AuthSessionDto> CreateSessionWithRefreshTokenAsync(
        ApplicationUser user,
        bool rememberMe,
        CancellationToken cancellationToken)
    {
        var (fullName, patientId, doctorId) = await ResolveUserProfileInfoAsync(user, cancellationToken);
        var jwt = await _jwtTokenService.GenerateTokenAsync(
            user.Id,
            user.Email ?? string.Empty,
            fullName,
            user.Role.ToString(),
            patientId,
            doctorId,
            rememberMe,
            user.SecurityStamp,
            cancellationToken);

        var rawRefreshToken = GenerateOpaqueToken();
        var refreshExpiresAt = rememberMe
            ? DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays)
            : DateTime.UtcNow.AddHours(_jwtSettings.ShortRefreshTokenExpiryHours);

        _dbContext.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = HashToken(rawRefreshToken),
            ExpiresAtUtc = refreshExpiresAt
        });
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new AuthSessionDto(
            user.Id,
            fullName,
            user.Email ?? string.Empty,
            user.Role.ToString(),
            jwt.Token,
            jwt.ExpiresAtUtc,
            rawRefreshToken,
            refreshExpiresAt);
    }

    private async Task<(string FullName, Guid? PatientId, Guid? DoctorId)> ResolveUserProfileInfoAsync(
        ApplicationUser user,
        CancellationToken cancellationToken)
    {
        if (user.Role == UserRole.Patient)
        {
            var patient = await _patientRepository.GetByUserIdAsync(user.Id, cancellationToken);
            if (patient is not null)
            {
                return ($"{patient.FirstName} {patient.LastName}".Trim(), patient.Id, null);
            }
        }
        else if (user.Role == UserRole.Doctor)
        {
            var doctor = await _doctorRepository.GetByUserIdAsync(user.Id, cancellationToken);
            if (doctor is not null)
            {
                return ($"{doctor.FirstName} {doctor.LastName}".Trim(), null, doctor.Id);
            }
        }

        var fallbackName = (user.Email ?? string.Empty).Split('@')[0];
        return (fallbackName, null, null);
    }

    private static string GenerateOpaqueToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(48);
        return Convert.ToBase64String(bytes);
    }

    private static string HashToken(string rawToken)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawToken));
        return Convert.ToHexString(bytes);
    }
}
