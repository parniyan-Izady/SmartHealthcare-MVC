namespace SmartHealthcare.Application.DTOs;

public record DoctorTimeOffDto(
    Guid Id,
    Guid DoctorId,
    DateTime Date,
    string? Reason
);
