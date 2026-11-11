using Microsoft.Extensions.Logging;
using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.Enums;
using SmartHealthcare.Domain.ValueObjects;

namespace SmartHealthcare.Application.Features.DoctorSchedules.Commands.SetDoctorSchedule;

public class SetDoctorScheduleCommandHandler : ICommandHandler<SetDoctorScheduleCommand, DoctorScheduleDto>
{
    private readonly IDoctorRepository _doctorRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<SetDoctorScheduleCommandHandler> _logger;

    public SetDoctorScheduleCommandHandler(
        IDoctorRepository doctorRepository,
        ICurrentUserService currentUserService,
        ILogger<SetDoctorScheduleCommandHandler> logger)
    {
        _doctorRepository = doctorRepository;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    public async Task<DoctorScheduleDto> Handle(SetDoctorScheduleCommand request, CancellationToken cancellationToken)
    {
        var doctor = await _doctorRepository.GetWithSchedulesAsync(request.DoctorId, cancellationToken);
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
                "[SECURITY_MASK: 403->404] Actual violation was FORBIDDEN (403), masked as NOT FOUND (404). User {UserId} attempted to modify schedule for Doctor {DoctorId} (Owned by {OwnerIdentityId}) without authorization.",
                currentUserId, doctor.Id, doctor.IdentityUserId);

            throw new DoctorNotFoundException(request.DoctorId);
        }

        var slot = new TimeSlot(request.StartTime, request.EndTime, request.SlotDurationMinutes);
        var schedule = doctor.SetSchedule(request.DayOfWeek, slot);

        _doctorRepository.Update(doctor);

        return new DoctorScheduleDto(
            schedule.Id,
            schedule.DoctorId,
            schedule.DayOfWeek.ToString(),
            schedule.StartTime.ToString(@"hh\:mm"),
            schedule.EndTime.ToString(@"hh\:mm"),
            schedule.SlotDurationMinutes,
            schedule.IsActive
        );
    }
}
