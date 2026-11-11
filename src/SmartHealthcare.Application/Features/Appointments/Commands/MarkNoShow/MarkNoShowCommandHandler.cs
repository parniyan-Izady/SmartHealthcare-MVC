using Microsoft.Extensions.Logging;
using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Domain.Enums;

namespace SmartHealthcare.Application.Features.Appointments.Commands.MarkNoShow;

public class MarkNoShowCommandHandler : ICommandHandler<MarkNoShowCommand, bool>
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<MarkNoShowCommandHandler> _logger;

    public MarkNoShowCommandHandler(
        IAppointmentRepository appointmentRepository,
        ICurrentUserService currentUserService,
        ILogger<MarkNoShowCommandHandler> logger)
    {
        _appointmentRepository = appointmentRepository;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    public async Task<bool> Handle(MarkNoShowCommand request, CancellationToken cancellationToken)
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

        if (!isAdminOrStaff && !isAssignedDoctor)
        {
            _logger.LogWarning(
                "[SECURITY_MASK: 403->404] Actual violation was FORBIDDEN (403), masked as NOT FOUND (return false). User {UserId} attempted to mark Appointment {AppointmentId} as no-show without authorization.",
                currentUserId, appointment.Id);

            return false;
        }

        appointment.MarkNoShow();
        _appointmentRepository.Update(appointment);

        return true;
    }
}
