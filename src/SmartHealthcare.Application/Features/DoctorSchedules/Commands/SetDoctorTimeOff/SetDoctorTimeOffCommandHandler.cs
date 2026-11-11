using Microsoft.Extensions.Logging;
using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.Enums;
using SmartHealthcare.Domain.Exceptions;

namespace SmartHealthcare.Application.Features.DoctorSchedules.Commands.SetDoctorTimeOff;

public class SetDoctorTimeOffCommandHandler : ICommandHandler<SetDoctorTimeOffCommand, Guid>
{
    private readonly IDoctorRepository _doctorRepository;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<SetDoctorTimeOffCommandHandler> _logger;

    public SetDoctorTimeOffCommandHandler(
        IDoctorRepository doctorRepository,
        IAppointmentRepository appointmentRepository,
        ICurrentUserService currentUserService,
        ILogger<SetDoctorTimeOffCommandHandler> logger)
    {
        _doctorRepository = doctorRepository;
        _appointmentRepository = appointmentRepository;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    public async Task<Guid> Handle(SetDoctorTimeOffCommand request, CancellationToken cancellationToken)
    {
        var doctor = await _doctorRepository.GetWithSchedulesAndTimeOffsAsync(request.DoctorId, cancellationToken);
        var currentUserId = _currentUserService.UserId;
        var isStaff = _currentUserService.IsInRole(UserRole.SuperAdmin, UserRole.Admin);

        if (doctor is null)
        {
            _logger.LogInformation("Doctor with ID {DoctorId} was not found in the database. Requested by User {UserId}.",
                request.DoctorId, currentUserId);
            throw new DoctorNotFoundException(request.DoctorId);
        }

        var isOwnerDoctor = currentUserId.HasValue && doctor.IdentityUserId == currentUserId.Value;
        if (!isStaff && !isOwnerDoctor)
        {
            _logger.LogWarning(
                "[SECURITY_MASK: 403->404] Actual violation was FORBIDDEN (403), masked as NOT FOUND (404). User {UserId} attempted to modify time-off for Doctor {DoctorId} (Owned by {OwnerIdentityId}) without authorization.",
                currentUserId, doctor.Id, doctor.IdentityUserId);

            throw new DoctorNotFoundException(request.DoctorId);
        }

        var timeOff = doctor.AddTimeOff(request.DateUtc, request.Reason);
        _doctorRepository.Update(doctor);

        var appointments = await _appointmentRepository.GetDoctorAppointmentsForDateAsync(
            request.DoctorId,
            request.DateUtc,
            cancellationToken);

        foreach (var appointment in appointments.Where(a => a.Status == AppointmentStatus.Scheduled))
        {
            appointment.MarkNeedsRescheduling("Doctor time-off scheduled; patient rescheduling required.");
            _appointmentRepository.Update(appointment);
        }

        return timeOff.Id;
    }
}

