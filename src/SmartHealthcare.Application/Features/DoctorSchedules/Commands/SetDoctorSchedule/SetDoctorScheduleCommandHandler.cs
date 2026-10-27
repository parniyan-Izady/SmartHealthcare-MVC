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

    public SetDoctorScheduleCommandHandler(
        IDoctorRepository doctorRepository,
        ICurrentUserService currentUserService)
    {
        _doctorRepository = doctorRepository;
        _currentUserService = currentUserService;
    }

    public async Task<DoctorScheduleDto> Handle(SetDoctorScheduleCommand request, CancellationToken cancellationToken)
    {
        var doctor = await _doctorRepository.GetWithSchedulesAsync(request.DoctorId, cancellationToken);
        if (doctor is null)
            throw new DoctorNotFoundException(request.DoctorId);

        var isStaff = _currentUserService.IsInRole(UserRole.SuperAdmin, UserRole.Admin);
        if (!isStaff && doctor.IdentityUserId != _currentUserService.UserId)
            throw new ForbiddenAccessException("You can only manage your own schedule.");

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
