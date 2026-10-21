using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.Enums;

namespace SmartHealthcare.Application.Features.DoctorSchedules.Commands.SetDoctorSchedule;

public class SetDoctorScheduleCommandHandler : ICommandHandler<SetDoctorScheduleCommand, DoctorScheduleDto>
{
    private readonly IDoctorScheduleRepository _scheduleRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly ICurrentUserService _currentUserService;

    public SetDoctorScheduleCommandHandler(
        IDoctorScheduleRepository scheduleRepository,
        IDoctorRepository doctorRepository,
        ICurrentUserService currentUserService)
    {
        _scheduleRepository = scheduleRepository;
        _doctorRepository = doctorRepository;
        _currentUserService = currentUserService;
    }

    public async Task<DoctorScheduleDto> Handle(SetDoctorScheduleCommand request, CancellationToken cancellationToken)
    {
        var doctor = await _doctorRepository.GetByIdAsync(request.DoctorId, cancellationToken);
        if (doctor is null)
            throw new DoctorNotFoundException(request.DoctorId);

        var isStaff = _currentUserService.IsInRole(UserRole.SuperAdmin, UserRole.Admin);
        if (!isStaff && doctor.IdentityUserId != _currentUserService.UserId)
            throw new ForbiddenAccessException("You can only manage your own schedule.");

        var existing = await _scheduleRepository.GetByDoctorAndDayAsync(request.DoctorId, request.DayOfWeek, cancellationToken);

        DoctorSchedule schedule;
        if (existing is not null)
        {
            existing.Update(request.StartTime, request.EndTime, request.SlotDurationMinutes);
            existing.Activate();
            _scheduleRepository.Update(existing);
            schedule = existing;
        }
        else
        {
            schedule = new DoctorSchedule(request.DoctorId, request.DayOfWeek, request.StartTime, request.EndTime, request.SlotDurationMinutes);
            await _scheduleRepository.AddAsync(schedule, cancellationToken);
        }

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
