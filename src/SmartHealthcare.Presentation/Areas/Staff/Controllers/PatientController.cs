using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Features.Patients.Commands.CreatePatient;
using SmartHealthcare.Application.Features.Patients.Queries.GetPatientReports;
using SmartHealthcare.Domain.Enums;
using SmartHealthcare.Domain.Exceptions;
using SmartHealthcare.Presentation.ViewModels.Patient;

namespace SmartHealthcare.Presentation.Areas.Staff.Controllers;

[Area("Staff")]
[Authorize(Roles = "SuperAdmin,Admin,Doctor,Receptionist")]
public class PatientController : Controller
{
    private readonly ISender _sender;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<PatientController> _logger;

    public PatientController(
        ISender sender, 
        ICurrentUserService currentUserService,
        ILogger<PatientController> logger)
    {
        _sender = sender;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? searchTerm, CancellationToken ct)
    {
        Guid? doctorId = _currentUserService.IsInRole(UserRole.Doctor) ? _currentUserService.DoctorId : null;

        var reports = await _sender.Send(new GetPatientReportsQuery(searchTerm, doctorId), ct);

        var viewModel = new PatientReportViewModel
        {
            Reports = reports,
            SearchTerm = searchTerm
        };

        return View(viewModel);
    }

    [HttpGet]
    [Authorize(Roles = "SuperAdmin,Admin,Receptionist")]
    public IActionResult Create()
    {
        return View(new CreatePatientViewModel());
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,Admin,Receptionist")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreatePatientViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var command = new CreatePatientCommand(
                model.FirstName,
                model.LastName,
                model.Email,
                model.Password,
                model.NationalCode,
                model.DateOfBirth,
                model.Gender,
                model.PhoneNumber,
                model.MedicalInsuranceNumber,
                model.BloodGroup
            );

            await _sender.Send(command, ct);

            _logger.LogInformation("New patient {FirstName} {LastName} ({NationalCode}) registered by staff {Operator}.",
                model.FirstName, model.LastName, model.NationalCode, User.Identity?.Name);

            TempData["SuccessMessage"] = $"Patient {model.FirstName} {model.LastName} was registered successfully!";
            return RedirectToAction(nameof(Index));
        }
        catch (ValidationException ex)
        {
            foreach (var error in ex.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
            return View(model);
        }
        catch (DuplicateNationalCodeException ex)
        {
            ModelState.AddModelError(nameof(model.NationalCode), ex.Message);
            return View(model);
        }
        catch (DuplicateEmailException ex)
        {
            ModelState.AddModelError(nameof(model.Email), ex.Message);
            return View(model);
        }
        catch (UserCreationFailedException ex)
        {
            foreach (var err in ex.Errors)
            {
                ModelState.AddModelError(string.Empty, err);
            }
            return View(model);
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }
}
