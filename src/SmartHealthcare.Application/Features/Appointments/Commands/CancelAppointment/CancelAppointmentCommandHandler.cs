using Microsoft.Extensions.Logging;
using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Domain.Enums;

namespace SmartHealthcare.Application.Features.Appointments.Commands.CancelAppointment;

public class CancelAppointmentCommandHandler : ICommandHandler<CancelAppointmentCommand, bool>
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<CancelAppointmentCommandHandler> _logger;

    public CancelAppointmentCommandHandler(
        IAppointmentRepository appointmentRepository,
        ICurrentUserService currentUserService,
        ILogger<CancelAppointmentCommandHandler> logger)
    {
        _appointmentRepository = appointmentRepository;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    public async Task<bool> Handle(CancelAppointmentCommand request, CancellationToken cancellationToken)
    {
        var currentUserId = _currentUserService.UserId;
        var appointment = await _appointmentRepository.GetWithDetailsAsync(request.Id, cancellationToken);
        if (appointment is null)
        {
            _logger.LogInformation("Appointment with ID {AppointmentId} was not found. Requested by User {UserId}.",
                request.Id, currentUserId);
            return false;
        }

        var isAdminOrStaff = _currentUserService.IsInRole(UserRole.SuperAdmin, UserRole.Admin, UserRole.Receptionist);
        var isAssignedDoctor = _currentUserService.DoctorId.HasValue && appointment.DoctorId == _currentUserService.DoctorId.Value;
        var isOwnerPatient = _currentUserService.PatientId.HasValue && appointment.PatientId == _currentUserService.PatientId.Value;

        if (!isAdminOrStaff && !isAssignedDoctor && !isOwnerPatient)
        {
            _logger.LogWarning(
                "[SECURITY_MASK: 403->404] Actual violation was FORBIDDEN (403), masked as NOT FOUND (return false). User {UserId} attempted to cancel Appointment {AppointmentId} without authorization.",
                currentUserId, appointment.Id);

            return false;
        }

        appointment.Cancel(request.Reason);
        _appointmentRepository.Update(appointment);

        return true;
    }
}
