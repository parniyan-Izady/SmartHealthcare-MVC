using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Mappings;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Domain.Enums;

namespace SmartHealthcare.Application.Features.Appointments.Queries.GetAppointmentById;

public class GetAppointmentByIdQueryHandler : IQueryHandler<GetAppointmentByIdQuery, AppointmentResponse?>
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetAppointmentByIdQueryHandler(
        IAppointmentRepository appointmentRepository,
        ICurrentUserService currentUserService)
    {
        _appointmentRepository = appointmentRepository;
        _currentUserService = currentUserService;
    }

    public async Task<AppointmentResponse?> Handle(GetAppointmentByIdQuery request, CancellationToken cancellationToken)
    {
        var appointment = await _appointmentRepository.GetWithDetailsAsync(request.Id, cancellationToken);
        if (appointment is null)
        {
            return null;
        }

        var isStaff = _currentUserService.IsInRole(UserRole.SuperAdmin, UserRole.Admin, UserRole.Receptionist);

        if (!isStaff)
        {
            var isDoctor = _currentUserService.IsInRole(UserRole.Doctor);
            var isPatient = _currentUserService.IsInRole(UserRole.Patient);

            bool isAuthorized = false;

            if (isDoctor && _currentUserService.DoctorId.HasValue && appointment.DoctorId == _currentUserService.DoctorId.Value)
            {
                isAuthorized = true;
            }

            if (isPatient && _currentUserService.PatientId.HasValue && appointment.PatientId == _currentUserService.PatientId.Value)
            {
                isAuthorized = true;
            }

            if (!isAuthorized)
            {
                return null;
            }
        }

        return appointment.ToResponse();
    }
}
