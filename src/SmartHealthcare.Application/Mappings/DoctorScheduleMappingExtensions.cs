using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Domain.Entities;

namespace SmartHealthcare.Application.Mappings;

public static class DoctorScheduleMappingExtensions
{
    public static DoctorScheduleDto ToDto(this DoctorSchedule schedule)
    {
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
