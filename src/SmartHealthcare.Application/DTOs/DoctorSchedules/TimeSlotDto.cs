namespace SmartHealthcare.Application.DTOs;

public record TimeSlotDto(
    DateTime StartUtc,
    DateTime EndUtc,
    bool IsAvailable
);
