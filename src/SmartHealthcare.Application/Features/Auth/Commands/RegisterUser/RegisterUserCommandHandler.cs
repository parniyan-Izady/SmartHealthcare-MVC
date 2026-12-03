using Microsoft.Extensions.Logging;
using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Mappings;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.Enums;
using SmartHealthcare.Domain.Exceptions;
using SmartHealthcare.Domain.ValueObjects;

namespace SmartHealthcare.Application.Features.Auth.Commands.RegisterUser;

public class RegisterUserCommandHandler : ICommandHandler<RegisterUserCommand, AuthResponse>
{
    private readonly IIdentityService _identityService;
    private readonly IPatientRepository _patientRepository;
    private readonly ILogger<RegisterUserCommandHandler> _logger;

    public RegisterUserCommandHandler(
        IIdentityService identityService,
        IPatientRepository patientRepository,
        ILogger<RegisterUserCommandHandler> logger)
    {
        _identityService = identityService;
        _patientRepository = patientRepository;
        _logger = logger;
    }

    public async Task<AuthResponse> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var existingUser = await _identityService.GetUserByEmailAsync(request.Email, cancellationToken);
        if (existingUser != null)
        {
            _logger.LogWarning(
                "Registration attempt for already registered email: {Email}. Masking response to prevent account enumeration.",
                request.Email);

            // ارسال پاسخ خنثی و شبیه‌سازی‌شده تا نفوذگر متوجه وجود حساب نشود
            return new AuthResponse(
                existingUser.Id,
                $"{request.FirstName} {request.LastName}",
                request.Email,
                existingUser.Role.ToString()
            );
        }

        if (request.Role == UserRole.Patient && !string.IsNullOrWhiteSpace(request.NationalCode))
        {
            var trimmedCode = request.NationalCode.Trim();
            var existingPatient = await _patientRepository.GetByNationalCodeAsync(trimmedCode, cancellationToken);
            if (existingPatient is not null)
            {
                throw new DuplicateNationalCodeException(trimmedCode);
            }
        }

        var (succeeded, userId, errors) = await _identityService.CreateUserAsync(
            request.Email,
            request.Password,
            request.Role,
            cancellationToken);

        if (!succeeded)
        {
            throw new UserRegistrationException(errors);
        }

        if (request.Role == UserRole.Patient)
        {
            var patient = new Patient(
                userId,
                request.FirstName.Trim(),
                request.LastName.Trim(),
                new Email(request.Email.Trim()),
                new PhoneNumber(request.PhoneNumber!.Trim()),
                new NationalCode(request.NationalCode!.Trim()),
                request.DateOfBirth!.Value,
                request.Gender!.Value);

            await _patientRepository.AddAsync(patient, cancellationToken);
        }

        var user = await _identityService.GetUserByIdAsync(userId, cancellationToken)
            ?? throw new UserNotFoundException(userId);

        return user.ToResponse();
    }
}
