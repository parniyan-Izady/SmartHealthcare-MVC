using System.Security.Claims;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Presentation.ViewModels.Account;
using SmartHealthcare.Application.Features.Auth.Commands.RegisterUser;
using SmartHealthcare.Domain.Enums;
using SmartHealthcare.Domain.Exceptions;
using SmartHealthcare.Domain.ValueObjects;

namespace SmartHealthcare.Presentation.Controllers;

public class AccountController : Controller
{
    private readonly ISender _sender;
    private readonly ISignInService _signInService;
    private readonly IIdentityService _identityService;
    private readonly IPatientRepository _patientRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AccountController> _logger;

    public AccountController(
        ISender sender,
        ISignInService signInService,
        IIdentityService identityService,
        IPatientRepository patientRepository,
        IDoctorRepository doctorRepository,
        IUnitOfWork unitOfWork,
        ILogger<AccountController> logger)
    {
        _sender = sender;
        _signInService = signInService;
        _identityService = identityService;
        _patientRepository = patientRepository;
        _doctorRepository = doctorRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var (succeeded, isLockedOut, requiresTwoFactor, errorMessage) = await _signInService.PasswordSignInAsync(
                model.Email,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: true);

            if (isLockedOut)
            {
                _logger.LogWarning("User account locked out for {Email}.", model.Email);
                return View("Lockout");
            }

            if (!succeeded)
            {
                ModelState.AddModelError(string.Empty, errorMessage ?? "Invalid email or password.");
                return View(model);
            }

            _logger.LogInformation("User {Email} logged in successfully.", model.Email);
            TempData["SuccessMessage"] = "Welcome back!";

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }

            return RedirectToAction("Index", "Home");
        }
        catch (ValidationException ex)
        {
            foreach (var error in ex.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
            return View(model);
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during login.");
            ModelState.AddModelError(string.Empty, "An unexpected error occurred during login. Please try again.");
            return View(model);
        }
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new RegisterViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model, CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var command = new RegisterUserCommand(
                model.FirstName,
                model.LastName,
                model.Email,
                model.Password,
                UserRole.Patient,
                model.PhoneNumber,
                model.NationalCode,
                model.DateOfBirth,
                model.Gender
            );

            var authResponse = await _sender.Send(command, ct);

            await _signInService.SignInUserAsync(authResponse.UserId, isPersistent: false);

            _logger.LogInformation("New user {Email} registered successfully.", model.Email);
            TempData["SuccessMessage"] = "Registration completed successfully! Welcome aboard.";
            return RedirectToAction("Index", "Home");
        }
        catch (ValidationException ex)
        {
            foreach (var error in ex.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
            return View(model);
        }
        catch (DuplicateEmailException ex)
        {
            ModelState.AddModelError(nameof(model.Email), ex.Message);
            return View(model);
        }
        catch (UserRegistrationException ex)
        {
            foreach (var err in ex.Errors)
            {
                if (err.Contains("Password", StringComparison.OrdinalIgnoreCase))
                {
                    ModelState.AddModelError(nameof(model.Password), err);
                }
                else if (err.Contains("Email", StringComparison.OrdinalIgnoreCase) || err.Contains("UserName", StringComparison.OrdinalIgnoreCase))
                {
                    ModelState.AddModelError(nameof(model.Email), err);
                }
                else
                {
                    ModelState.AddModelError(string.Empty, err);
                }
            }
            return View(model);
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during registration.");
            ModelState.AddModelError(string.Empty, "An unexpected error occurred during registration. Please try again.");
            return View(model);
        }
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Profile(CancellationToken ct = default)
    {
        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            return RedirectToAction(nameof(Login));
        }

        var user = await _identityService.GetUserByIdAsync(userId, ct);
        if (user == null)
        {
            return NotFound();
        }

        var model = new UserProfileViewModel
        {
            UserId = user.Id,
            Email = user.Email ?? string.Empty,
            Role = user.Role.ToString()
        };

        if (user.Role == UserRole.Patient)
        {
            var patient = await _patientRepository.GetByUserIdAsync(userId, ct);
            if (patient != null)
            {
                model.FirstName = patient.FirstName;
                model.LastName = patient.LastName;
                model.PhoneNumber = patient.PhoneNumber?.Value ?? string.Empty;
                model.NationalCode = patient.NationalCode?.Value;
                model.DateOfBirth = patient.DateOfBirth;
                model.Gender = patient.Gender.ToString();
                model.InsuranceNumber = patient.MedicalInsuranceNumber;
                model.BloodGroup = patient.BloodGroup;
                model.CreatedAtUtc = patient.CreatedAtUtc;
            }
        }
        else if (user.Role == UserRole.Doctor)
        {
            var doctor = await _doctorRepository.GetByUserIdAsync(userId, ct);
            if (doctor != null)
            {
                model.FirstName = doctor.FirstName;
                model.LastName = doctor.LastName;
                model.PhoneNumber = doctor.PhoneNumber?.Value ?? string.Empty;
                model.MedicalLicenseNumber = doctor.MedicalLicenseNumber?.Value;
                model.MedicalSpecialty = doctor.MedicalSpecialty;
                model.ConsultationFee = doctor.ConsultationFee?.Amount;
                model.OfficeAddress = doctor.OfficeAddress?.ToString();
                model.CreatedAtUtc = doctor.CreatedAtUtc;
            }
        }
        else
        {
            var staff = await _identityService.GetStaffMemberByIdAsync(userId, ct);
            if (staff != null)
            {
                model.PhoneNumber = staff.PhoneNumber ?? string.Empty;
                model.CreatedAtUtc = staff.CreatedAtUtc;
            }

            var parts = (User.Identity?.Name ?? "").Split(' ', 2);
            model.FirstName = parts.Length > 0 ? parts[0] : "";
            model.LastName = parts.Length > 1 ? parts[1] : "";
        }

        return View(model);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(UserProfileViewModel model, CancellationToken ct = default)
    {
        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            return RedirectToAction(nameof(Login));
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var user = await _identityService.GetUserByIdAsync(userId, ct);
            if (user == null)
            {
                return NotFound();
            }

            model.Email = user.Email ?? string.Empty;
            model.Role = user.Role.ToString();

            if (user.Role == UserRole.Patient)
            {
                var patient = await _patientRepository.GetByUserIdAsync(userId, ct);
                if (patient != null)
                {
                    patient.UpdateProfile(
                        model.FirstName.Trim(),
                        model.LastName.Trim(),
                        patient.Email,
                        new PhoneNumber(model.PhoneNumber.Trim())
                    );
                    _patientRepository.Update(patient);
                    await _unitOfWork.SaveChangesAsync(ct);
                }
            }
            else if (user.Role == UserRole.Doctor)
            {
                var doctor = await _doctorRepository.GetByUserIdAsync(userId, ct);
                if (doctor != null)
                {
                    doctor.UpdateProfile(
                        model.FirstName.Trim(),
                        model.LastName.Trim(),
                        doctor.Email,
                        new PhoneNumber(model.PhoneNumber.Trim())
                    );

                    if (!string.IsNullOrWhiteSpace(model.MedicalSpecialty) && model.ConsultationFee.HasValue && !string.IsNullOrWhiteSpace(model.OfficeAddress))
                    {
                        doctor.UpdateDetails(
                            model.MedicalSpecialty.Trim(),
                            new Money(model.ConsultationFee.Value),
                            new Address(model.OfficeAddress.Trim())
                        );
                    }

                    _doctorRepository.Update(doctor);
                    await _unitOfWork.SaveChangesAsync(ct);
                }
            }
            else
            {
                await _identityService.UpdateStaffMemberAsync(new UpdateStaffMemberDto(
                    user.Id,
                    user.Email ?? string.Empty,
                    model.PhoneNumber.Trim(),
                    user.Role
                ), ct);
            }

            await _signInService.SignInUserAsync(userId, isPersistent: true);

            TempData["SuccessMessage"] = "Your profile has been successfully updated.";
            return RedirectToAction(nameof(Profile));
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating profile for user {UserId}", userId);
            ModelState.AddModelError(string.Empty, "An error occurred while updating your profile. Please try again.");
            return View(model);
        }
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInService.SignOutAsync();
        TempData["SuccessMessage"] = "You have been logged out.";
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
