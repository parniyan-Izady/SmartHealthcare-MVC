namespace SmartHealthcare.Application.DTOs;

public record DoctorAvailabilityDto(
    Guid DoctorId,
    string DoctorName,
    DateOnly Date,
    bool HasSchedule,
    bool IsTimeOff,
    IReadOnlyList<TimeSlotDto> Slots
);
