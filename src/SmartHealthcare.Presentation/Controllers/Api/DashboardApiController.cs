using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Features.Appointments.Queries.GetPagedAppointments;
using SmartHealthcare.Application.Features.Doctors.Queries.GetPagedDoctors;
using SmartHealthcare.Application.Features.Patients.Queries.GetPatientsCount;
using SmartHealthcare.Domain.Enums;

namespace SmartHealthcare.Presentation.Controllers.Api;

[Route("api/dashboard")]
public class DashboardApiController : ApiControllerBase
{
    private readonly ISender _sender;
    private readonly ICurrentUserService _currentUserService;
    private readonly IConfiguration _configuration;

    public DashboardApiController(
        ISender sender,
        ICurrentUserService currentUserService,
        IConfiguration configuration)
    {
        _sender = sender;
        _currentUserService = currentUserService;
        _configuration = configuration;
    }

    public sealed record DashboardResponse(
        int TotalDoctors,
        int TotalAppointments,
        int TotalPatients,
        IReadOnlyList<DoctorResponse> RecentDoctors,
        IReadOnlyList<AppointmentResponse> UpcomingAppointments,
        string ClinicTimeZone);

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        var doctors = await _sender.Send(
            new GetPagedDoctorsQuery(Page: 1, PageSize: 5, SortBy: "LastName", SortOrder: "asc"),
            ct);

        var totalPatients = await _sender.Send(new GetPatientsCountQuery(), ct);

        int totalAppointments = 0;
        IReadOnlyList<AppointmentResponse> upcomingAppointments = Array.Empty<AppointmentResponse>();

        if (_currentUserService.IsAuthenticated)
        {
            Guid? doctorId = null;
            Guid? patientId = null;

            if (_currentUserService.IsInRole(UserRole.Patient))
            {
                patientId = _currentUserService.PatientId;
            }
            else if (_currentUserService.IsInRole(UserRole.Doctor))
            {
                doctorId = _currentUserService.DoctorId;
            }

            var appointments = await _sender.Send(
                new GetPagedAppointmentsQuery(
                    DoctorId: doctorId,
                    PatientId: patientId,
                    Page: 1,
                    PageSize: 5,
                    SortBy: "StartUtc",
                    SortOrder: "asc"),
                ct);

            totalAppointments = appointments.TotalCount;
            upcomingAppointments = appointments.Items;
        }

        var timeZoneId = _configuration["ClinicSettings:TimeZoneId"] ?? "Asia/Tehran";
        return Ok(new DashboardResponse(
            doctors.TotalCount,
            totalAppointments,
            totalPatients,
            doctors.Items,
            upcomingAppointments,
            timeZoneId));
    }
}
