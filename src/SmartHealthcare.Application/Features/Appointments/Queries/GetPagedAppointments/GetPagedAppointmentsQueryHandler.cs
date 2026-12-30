using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Mappings;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Domain.Enums;

namespace SmartHealthcare.Application.Features.Appointments.Queries.GetPagedAppointments;

public class GetPagedAppointmentsQueryHandler : IQueryHandler<GetPagedAppointmentsQuery, PagedResult<AppointmentResponse>>
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetPagedAppointmentsQueryHandler(
        IAppointmentRepository appointmentRepository,
        ICurrentUserService currentUserService)
    {
        _appointmentRepository = appointmentRepository;
        _currentUserService = currentUserService;
    }

    public async Task<PagedResult<AppointmentResponse>> Handle(GetPagedAppointmentsQuery request, CancellationToken cancellationToken)
    {
        int pageNumber = request.Page > 0 ? request.Page : 1;
        int size = request.PageSize > 0 ? Math.Min(request.PageSize, 100) : 10;

        Guid? effectiveDoctorId = request.DoctorId;
        Guid? effectivePatientId = request.PatientId;

        var isStaff = _currentUserService.IsInRole(UserRole.SuperAdmin, UserRole.Admin, UserRole.Receptionist);

        if (!isStaff)
        {
            if (_currentUserService.IsInRole(UserRole.Doctor))
            {
                if (!_currentUserService.DoctorId.HasValue)
                {
                    return new PagedResult<AppointmentResponse>(new List<AppointmentResponse>(), 0, pageNumber, size);
                }
                effectiveDoctorId = _currentUserService.DoctorId;
            }
            else if (_currentUserService.IsInRole(UserRole.Patient))
            {
                if (!_currentUserService.PatientId.HasValue)
                {
                    return new PagedResult<AppointmentResponse>(new List<AppointmentResponse>(), 0, pageNumber, size);
                }
                effectivePatientId = _currentUserService.PatientId;
            }
            else
            {
                return new PagedResult<AppointmentResponse>(new List<AppointmentResponse>(), 0, pageNumber, size);
            }
        }

        var (items, totalCount) = await _appointmentRepository.GetPagedAppointmentsAsync(
            effectiveDoctorId,
            effectivePatientId,
            request.Status,
            request.FromDateUtc,
            request.ToDateUtc,
            pageNumber,
            size,
            request.SortBy ?? "StartUtc",
            request.SortOrder ?? "asc",
            cancellationToken);

        var dtos = items.Select(a => a.ToResponse()).ToList();
        return new PagedResult<AppointmentResponse>(dtos, totalCount, pageNumber, size);
    }
}
