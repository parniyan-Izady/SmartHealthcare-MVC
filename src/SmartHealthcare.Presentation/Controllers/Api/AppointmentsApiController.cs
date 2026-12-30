using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.Features.Appointments.Commands.BookAppointment;
using SmartHealthcare.Application.Features.Appointments.Commands.CancelAppointment;
using SmartHealthcare.Application.Features.Appointments.Commands.CompleteAppointment;
using SmartHealthcare.Application.Features.Appointments.Commands.MarkNoShow;
using SmartHealthcare.Application.Features.Appointments.Queries.GetAppointmentById;
using SmartHealthcare.Application.Features.Appointments.Queries.GetPagedAppointments;
using SmartHealthcare.Domain.Enums;

namespace SmartHealthcare.Presentation.Controllers.Api;

[Route("api/appointments")]
public class AppointmentsApiController : ApiControllerBase
{
    private readonly ISender _sender;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<AppointmentsApiController> _logger;

    public AppointmentsApiController(
        ISender sender,
        ICurrentUserService currentUserService,
        ILogger<AppointmentsApiController> logger)
    {
        _sender = sender;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    public sealed record BookAppointmentRequest(
        Guid? PatientId,
        Guid DoctorId,
        DateTime StartTimeUtc,
        DateTime? EndTimeUtc,
        string? ReasonForVisit);

    public sealed record CancelAppointmentRequest(string Reason);

    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] Guid? doctorId,
        [FromQuery] Guid? patientId,
        [FromQuery] string? status,
        [FromQuery] DateTime? fromDateUtc,
        [FromQuery] DateTime? toDateUtc,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? sortBy = "StartUtc",
        [FromQuery] string? sortOrder = "asc",
        CancellationToken ct = default)
    {
        var isStaff = _currentUserService.IsInRole(UserRole.SuperAdmin, UserRole.Admin, UserRole.Receptionist);
        if (!isStaff)
        {
            if (_currentUserService.IsInRole(UserRole.Doctor))
            {
                doctorId = _currentUserService.DoctorId;
                patientId = null;
            }
            else if (_currentUserService.IsInRole(UserRole.Patient))
            {
                patientId = _currentUserService.PatientId;
                doctorId = null;
            }
        }

        var result = await _sender.Send(
            new GetPagedAppointmentsQuery(doctorId, patientId, status, fromDateUtc, toDateUtc, page, pageSize, sortBy, sortOrder),
            ct);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct)
    {
        try
        {
            var appointment = await _sender.Send(new GetAppointmentByIdQuery(id), ct);
            if (appointment is null)
            {
                return ErrorResult(StatusCodes.Status404NotFound, "Appointment not found.");
            }

            return Ok(appointment);
        }
        catch (Exception ex)
        {
            return HandleException(ex, _logger, "An error occurred while retrieving the appointment.");
        }
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,Admin,Patient,Receptionist")]
    public async Task<IActionResult> Book([FromBody] BookAppointmentRequest request, CancellationToken ct)
    {
        try
        {
            Guid patientId;
            if (_currentUserService.IsInRole(UserRole.Patient))
            {
                if (!_currentUserService.PatientId.HasValue)
                {
                    return ErrorResult(StatusCodes.Status400BadRequest, "Patient profile not found for the current account.");
                }

                patientId = _currentUserService.PatientId.Value;
            }
            else if (request.PatientId.HasValue && request.PatientId.Value != Guid.Empty)
            {
                patientId = request.PatientId.Value;
            }
            else
            {
                return ErrorResult(StatusCodes.Status400BadRequest, "Patient ID is required.");
            }

            var startUtc = request.StartTimeUtc.Kind == DateTimeKind.Utc
                ? request.StartTimeUtc
                : DateTime.SpecifyKind(request.StartTimeUtc, DateTimeKind.Utc);

            var appointment = await _sender.Send(
                new BookAppointmentCommand(patientId, request.DoctorId, startUtc, request.ReasonForVisit),
                ct);

            return CreatedAtAction(nameof(Get), new { id = appointment.Id }, appointment);
        }
        catch (Exception ex)
        {
            return HandleException(ex, _logger, "An error occurred while booking the appointment.");
        }
    }

    [HttpPost("{id:guid}/cancel")]
    [Authorize(Roles = "SuperAdmin,Admin,Doctor,Patient,Receptionist")]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] CancelAppointmentRequest request, CancellationToken ct)
    {
        try
        {
            var cancelled = await _sender.Send(new CancelAppointmentCommand(id, request.Reason), ct);
            if (!cancelled)
            {
                return ErrorResult(StatusCodes.Status404NotFound, "Appointment not found.");
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            return HandleException(ex, _logger, "An error occurred while cancelling the appointment.");
        }
    }

    [HttpPost("{id:guid}/complete")]
    [Authorize(Roles = "SuperAdmin,Admin,Doctor,Receptionist")]
    public async Task<IActionResult> Complete(Guid id, CancellationToken ct)
    {
        try
        {
            var completed = await _sender.Send(new CompleteAppointmentCommand(id), ct);
            if (!completed)
            {
                return ErrorResult(StatusCodes.Status404NotFound, "Appointment not found.");
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            return HandleException(ex, _logger, "An error occurred while completing the appointment.");
        }
    }

    [HttpPost("{id:guid}/no-show")]
    [Authorize(Roles = "SuperAdmin,Admin,Doctor,Receptionist")]
    public async Task<IActionResult> MarkNoShow(Guid id, CancellationToken ct)
    {
        try
        {
            var updated = await _sender.Send(new MarkNoShowCommand(id), ct);
            if (!updated)
            {
                return ErrorResult(StatusCodes.Status404NotFound, "Appointment not found.");
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            return HandleException(ex, _logger, "An error occurred while marking the appointment as no-show.");
        }
    }
}
