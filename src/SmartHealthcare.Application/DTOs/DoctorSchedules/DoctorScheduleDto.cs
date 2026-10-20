namespace SmartHealthcare.Application.DTOs;

public record DoctorScheduleDto(
    Guid Id,
    Guid DoctorId,
    string DayOfWeek,
    string StartTime,
    string EndTime,
    int SlotDurationMinutes,
    bool IsActive
);
