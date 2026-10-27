using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.Features.Appointments.Queries.GetPagedAppointments;
using SmartHealthcare.Domain.Enums;
using SmartHealthcare.Presentation.ViewModels.Appointment;

namespace SmartHealthcare.Presentation.Areas.Patient.Controllers;

[Area("Patient")]
[Authorize(Roles = "Patient")]
public class DashboardController : Controller
{
    private readonly ISender _sender;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<DashboardController> _logger;

    public DashboardController(ISender sender, ICurrentUserService currentUserService, ILogger<DashboardController> logger)
    {
        _sender = sender;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var patientId = _currentUserService.PatientId;
        var appointments = new List<SmartHealthcare.Application.DTOs.AppointmentResponse>();

        if (patientId.HasValue)
        {
            var result = await _sender.Send(new GetPagedAppointmentsQuery(
                PatientId: patientId.Value,
                Page: 1,
                PageSize: 10,
                SortBy: "StartUtc",
                SortOrder: "asc"), ct);

            appointments = result.Items.ToList();
        }

        return View(appointments);
    }
}
