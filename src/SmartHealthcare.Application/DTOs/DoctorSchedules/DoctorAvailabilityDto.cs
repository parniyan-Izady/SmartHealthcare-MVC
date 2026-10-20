namespace SmartHealthcare.Application.DTOs;

public record DoctorAvailabilityDto(
    Guid DoctorId,
    string DoctorName,
    DateTime Date,
    bool HasSchedule,
    bool IsTimeOff,
    IReadOnlyList<TimeSlotDto> Slots
);
