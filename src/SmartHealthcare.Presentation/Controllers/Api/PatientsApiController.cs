using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Features.Patients.Commands.CreatePatient;
using SmartHealthcare.Application.Features.Patients.Queries.GetPatientReports;
using SmartHealthcare.Domain.Enums;

namespace SmartHealthcare.Presentation.Controllers.Api;

[Route("api/patients")]
[Authorize(Roles = "SuperAdmin,Admin,Doctor,Receptionist")]
public class PatientsApiController : ApiControllerBase
{
    private readonly ISender _sender;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<PatientsApiController> _logger;

    public PatientsApiController(
        ISender sender,
        ICurrentUserService currentUserService,
        ILogger<PatientsApiController> logger)
    {
        _sender = sender;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    public sealed record CreatePatientRequest(
        string FirstName,
        string LastName,
        string Email,
        string Password,
        string NationalCode,
        string DateOfBirth,
        string Gender,
        string? PhoneNumber,
        string? MedicalInsuranceNumber,
        string? BloodGroup);

    [HttpGet("reports")]
    public async Task<IActionResult> Reports(
        [FromQuery] string? searchTerm,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        Guid? doctorId = _currentUserService.IsInRole(UserRole.Doctor) ? _currentUserService.DoctorId : null;
        var result = await _sender.Send(new GetPagedPatientReportsQuery(searchTerm, doctorId, page, pageSize), ct);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,Admin,Receptionist")]
    public async Task<IActionResult> Create([FromBody] CreatePatientRequest request, CancellationToken ct)
    {
        try
        {
            if (!DateTime.TryParse(request.DateOfBirth, out var dob))
            {
                return ErrorResult(StatusCodes.Status400BadRequest, "Invalid date of birth.");
            }

            if (!AuthApiController.TryParseGender(request.Gender, out var gender))
            {
                return ErrorResult(StatusCodes.Status400BadRequest, "Please select a valid gender.");
            }

            var patient = await _sender.Send(
                new CreatePatientCommand(
                    request.FirstName,
                    request.LastName,
                    request.Email,
                    request.Password,
                    request.NationalCode,
                    dob,
                    gender,
                    request.PhoneNumber ?? string.Empty,
                    string.IsNullOrWhiteSpace(request.MedicalInsuranceNumber) ? null : request.MedicalInsuranceNumber,
                    string.IsNullOrWhiteSpace(request.BloodGroup) ? null : request.BloodGroup),
                ct);

            return StatusCode(StatusCodes.Status201Created, patient);
        }
        catch (Exception ex)
        {
            return HandleException(ex, _logger, "An error occurred while creating the patient.");
        }
    }
}
