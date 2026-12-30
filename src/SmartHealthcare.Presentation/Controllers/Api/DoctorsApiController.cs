using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.Features.Doctors.Commands.CreateDoctor;
using SmartHealthcare.Application.Features.Doctors.Commands.DeleteDoctor;
using SmartHealthcare.Application.Features.Doctors.Commands.UpdateDoctor;
using SmartHealthcare.Application.Features.Doctors.Queries.GetDoctorById;
using SmartHealthcare.Application.Features.Doctors.Queries.GetPagedDoctors;
using SmartHealthcare.Application.Features.DoctorSchedules.Commands.DeleteDoctorSchedule;
using SmartHealthcare.Application.Features.DoctorSchedules.Commands.SetDoctorSchedule;
using SmartHealthcare.Application.Features.DoctorSchedules.Queries.GetAvailableSlots;
using SmartHealthcare.Application.Features.DoctorSchedules.Queries.GetDoctorSchedules;
using SmartHealthcare.Domain.Enums;

namespace SmartHealthcare.Presentation.Controllers.Api;

[Route("api/doctors")]
public class DoctorsApiController : ApiControllerBase
{
    private readonly ISender _sender;
    private readonly ICurrentUserService _currentUserService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<DoctorsApiController> _logger;

    public DoctorsApiController(
        ISender sender,
        ICurrentUserService currentUserService,
        IConfiguration configuration,
        ILogger<DoctorsApiController> logger)
    {
        _sender = sender;
        _currentUserService = currentUserService;
        _configuration = configuration;
        _logger = logger;
    }

    public sealed record CreateDoctorRequest(
        string FirstName,
        string LastName,
        string Email,
        string Password,
        string PhoneNumber,
        string MedicalLicenseNumber,
        string MedicalSpecialty,
        decimal ConsultationFee,
        string OfficeAddress);

    public sealed record UpdateDoctorRequest(
        string FirstName,
        string LastName,
        string MedicalSpecialty,
        decimal ConsultationFee,
        string OfficeAddress);

    public sealed record SaveScheduleRequest(
        int DayOfWeek,
        string StartTime,
        string EndTime,
        int SlotDurationMinutes);

    public sealed record ScheduleItemResponse(
        int DayOfWeek,
        string StartTime,
        string EndTime,
        int SlotDurationMinutes);

    public sealed record SlotResponse(
        string StartTimeUtc,
        string EndTimeUtc,
        string Label);

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> List(
        [FromQuery] string? specialty,
        [FromQuery] string? searchTerm,
        [FromQuery] bool? isActive,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? sortBy = "LastName",
        [FromQuery] string? sortOrder = "asc",
        CancellationToken ct = default)
    {
        var result = await _sender.Send(
            new GetPagedDoctorsQuery(specialty, searchTerm, isActive, page, pageSize, sortBy, sortOrder),
            ct);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct)
    {
        var doctor = await _sender.Send(new GetDoctorByIdQuery(id), ct);
        if (doctor is null)
        {
            return ErrorResult(StatusCodes.Status404NotFound, "Doctor not found.");
        }

        return Ok(doctor);
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public async Task<IActionResult> Create([FromBody] CreateDoctorRequest request, CancellationToken ct)
    {
        try
        {
            var command = new CreateDoctorCommand(
                request.FirstName,
                request.LastName,
                request.Email,
                request.PhoneNumber,
                request.Password,
                request.MedicalLicenseNumber,
                request.MedicalSpecialty,
                request.ConsultationFee,
                request.OfficeAddress);

            var doctor = await _sender.Send(command, ct);
            return CreatedAtAction(nameof(Get), new { id = doctor.Id }, doctor);
        }
        catch (Exception ex)
        {
            return HandleException(ex, _logger, "An error occurred while creating the doctor.");
        }
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "SuperAdmin,Admin,Doctor")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateDoctorRequest request, CancellationToken ct)
    {
        try
        {
            if (!_currentUserService.IsInRole(UserRole.SuperAdmin, UserRole.Admin) && id != _currentUserService.DoctorId)
            {
                return ErrorResult(StatusCodes.Status403Forbidden, "Access denied.");
            }

            var updated = await _sender.Send(
                new UpdateDoctorCommand(
                    id,
                    request.FirstName,
                    request.LastName,
                    request.MedicalSpecialty,
                    request.ConsultationFee,
                    request.OfficeAddress),
                ct);

            if (updated is null)
            {
                return ErrorResult(StatusCodes.Status404NotFound, "Doctor not found.");
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            return HandleException(ex, _logger, "An error occurred while updating the doctor.");
        }
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        try
        {
            var deleted = await _sender.Send(new DeleteDoctorCommand(id), ct);
            if (!deleted)
            {
                return ErrorResult(StatusCodes.Status404NotFound, "Doctor not found.");
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            return HandleException(ex, _logger, "An error occurred while deleting the doctor.");
        }
    }

    [HttpGet("{id:guid}/schedule")]
    [Authorize(Roles = "SuperAdmin,Admin,Doctor")]
    public async Task<IActionResult> GetSchedule(Guid id, CancellationToken ct)
    {
        if (!_currentUserService.IsInRole(UserRole.SuperAdmin, UserRole.Admin) && id != _currentUserService.DoctorId)
        {
            return ErrorResult(StatusCodes.Status403Forbidden, "Access denied.");
        }

        var doctor = await _sender.Send(new GetDoctorByIdQuery(id), ct);
        if (doctor is null)
        {
            return ErrorResult(StatusCodes.Status404NotFound, "Doctor not found.");
        }

        var schedules = await _sender.Send(new GetDoctorSchedulesQuery(id), ct);
        var response = schedules
            .Where(s => s.IsActive)
            .Select(s => new ScheduleItemResponse(
                Enum.TryParse<DayOfWeek>(s.DayOfWeek, true, out var day) ? (int)day : 0,
                s.StartTime,
                s.EndTime,
                s.SlotDurationMinutes))
            .OrderBy(s => s.DayOfWeek)
            .ToList();

        return Ok(response);
    }

    [HttpPut("{id:guid}/schedule")]
    [Authorize(Roles = "SuperAdmin,Admin,Doctor")]
    public async Task<IActionResult> SaveSchedule(Guid id, [FromBody] SaveScheduleRequest request, CancellationToken ct)
    {
        try
        {
            if (!_currentUserService.IsInRole(UserRole.SuperAdmin, UserRole.Admin) && id != _currentUserService.DoctorId)
            {
                return ErrorResult(StatusCodes.Status403Forbidden, "Access denied.");
            }

            if (!Enum.IsDefined(typeof(DayOfWeek), request.DayOfWeek))
            {
                return ErrorResult(StatusCodes.Status400BadRequest, "Invalid day of week.");
            }

            if (!TimeSpan.TryParse(request.StartTime, out var startTime) ||
                !TimeSpan.TryParse(request.EndTime, out var endTime))
            {
                return ErrorResult(StatusCodes.Status400BadRequest, "Please provide valid start and end times (HH:mm).");
            }

            await _sender.Send(
                new SetDoctorScheduleCommand(
                    id,
                    (DayOfWeek)request.DayOfWeek,
                    startTime,
                    endTime,
                    request.SlotDurationMinutes),
                ct);

            return NoContent();
        }
        catch (Exception ex)
        {
            return HandleException(ex, _logger, "An error occurred while saving the schedule.");
        }
    }

    [HttpDelete("{id:guid}/schedule/{day:int}")]
    [Authorize(Roles = "SuperAdmin,Admin,Doctor")]
    public async Task<IActionResult> DeleteSchedule(Guid id, int day, CancellationToken ct)
    {
        try
        {
            if (!_currentUserService.IsInRole(UserRole.SuperAdmin, UserRole.Admin) && id != _currentUserService.DoctorId)
            {
                return ErrorResult(StatusCodes.Status403Forbidden, "Access denied.");
            }

            if (!Enum.IsDefined(typeof(DayOfWeek), day))
            {
                return ErrorResult(StatusCodes.Status400BadRequest, "Invalid day of week.");
            }

            var targetDay = ((DayOfWeek)day).ToString();
            var schedules = await _sender.Send(new GetDoctorSchedulesQuery(id), ct);
            var match = schedules.FirstOrDefault(s =>
                s.IsActive && string.Equals(s.DayOfWeek, targetDay, StringComparison.OrdinalIgnoreCase));

            if (match is null)
            {
                return ErrorResult(StatusCodes.Status404NotFound, "Schedule not found.");
            }

            await _sender.Send(new DeleteDoctorScheduleCommand(id, match.Id), ct);
            return NoContent();
        }
        catch (Exception ex)
        {
            return HandleException(ex, _logger, "An error occurred while deleting the schedule.");
        }
    }

    [HttpGet("{id:guid}/slots")]
    [AllowAnonymous]
    public async Task<IActionResult> GetSlots(Guid id, [FromQuery] string date, CancellationToken ct)
    {
        if (!DateOnly.TryParse(date, out var parsedDate))
        {
            return Ok(Array.Empty<SlotResponse>());
        }

        try
        {
            var timeZoneId = _configuration["ClinicSettings:TimeZoneId"] ?? "Asia/Tehran";
            TimeZoneInfo tz;
            try { tz = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId); }
            catch { tz = TimeZoneInfo.Utc; timeZoneId = "UTC"; }

            var availability = await _sender.Send(new GetAvailableSlotsQuery(id, parsedDate), ct);
            var slots = availability.Slots
                .Where(s => s.IsAvailable)
                .Select(s =>
                {
                    var localStart = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(s.StartUtc, DateTimeKind.Utc), tz);
                    var localEnd = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(s.EndUtc, DateTimeKind.Utc), tz);
                    return new SlotResponse(
                        s.StartUtc.ToString("o"),
                        s.EndUtc.ToString("o"),
                        $"{localStart:HH:mm} – {localEnd:HH:mm} ({timeZoneId})");
                })
                .ToList();

            return Ok(slots);
        }
        catch (Exception ex)
        {
            return HandleException(ex, _logger, "An error occurred while fetching available slots.");
        }
    }
}
