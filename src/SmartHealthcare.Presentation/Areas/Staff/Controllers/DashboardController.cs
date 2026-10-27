using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.Features.Appointments.Queries.GetPagedAppointments;
using SmartHealthcare.Application.Features.Doctors.Queries.GetPagedDoctors;
using SmartHealthcare.Application.Features.Patients.Queries.GetPatientsCount;
using SmartHealthcare.Presentation.ViewModels.Home;

namespace SmartHealthcare.Presentation.Areas.Staff.Controllers;

[Area("Staff")]
[Authorize(Roles = "SuperAdmin,Admin,Receptionist")]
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
        var doctors = await _sender.Send(new GetPagedDoctorsQuery(Page: 1, PageSize: 6, SortBy: "LastName", SortOrder: "asc"), ct);
        var appointments = await _sender.Send(new GetPagedAppointmentsQuery(Page: 1, PageSize: 6, SortBy: "StartUtc", SortOrder: "asc"), ct);
        var totalPatients = await _sender.Send(new GetPatientsCountQuery(), ct);

        var viewModel = new DashboardViewModel
        {
            TotalDoctors = doctors.TotalCount,
            TotalAppointments = appointments.TotalCount,
            TotalPatients = totalPatients,
            RecentDoctors = doctors.Items,
            UpcomingAppointments = appointments.Items
        };

        return View(viewModel);
    }
}
