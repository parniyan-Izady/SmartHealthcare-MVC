using System.Diagnostics;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using SmartHealthcare.Presentation.ViewModels;
using SmartHealthcare.Presentation.ViewModels.Home;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.Features.Doctors.Queries.GetPagedDoctors;
using SmartHealthcare.Application.Features.Patients.Queries.GetPatientsCount;

namespace SmartHealthcare.Presentation.Controllers;

public class HomeController : Controller
{
    private readonly ISender _sender;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<HomeController> _logger;

    public HomeController(ISender sender, ICurrentUserService currentUserService, ILogger<HomeController> logger)
    {
        _sender = sender;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        if (_currentUserService.IsAuthenticated)
        {
            if (_currentUserService.IsInRole(SmartHealthcare.Domain.Enums.UserRole.SuperAdmin, SmartHealthcare.Domain.Enums.UserRole.Admin, SmartHealthcare.Domain.Enums.UserRole.Receptionist))
            {
                return RedirectToAction("Index", "Dashboard", new { area = "Staff" });
            }

            if (_currentUserService.IsInRole(SmartHealthcare.Domain.Enums.UserRole.Patient))
            {
                return RedirectToAction("Index", "Dashboard", new { area = "Patient" });
            }

            if (_currentUserService.IsInRole(SmartHealthcare.Domain.Enums.UserRole.Doctor))
            {
                return RedirectToAction("Index", "Doctor");
            }
        }

        var doctors = await _sender.Send(new GetPagedDoctorsQuery(Page: 1, PageSize: 6, SortBy: "LastName", SortOrder: "asc"), ct);
        var totalPatients = await _sender.Send(new GetPatientsCountQuery(), ct);

        var viewModel = new DashboardViewModel
        {
            TotalDoctors = doctors.TotalCount,
            TotalAppointments = 0,
            TotalPatients = totalPatients,
            RecentDoctors = doctors.Items,
            UpcomingAppointments = new List<SmartHealthcare.Application.DTOs.AppointmentResponse>()
        };

        return View(viewModel);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
