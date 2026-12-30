namespace SmartHealthcare.Application.DTOs;

public record AuthSessionDto(
    Guid UserId,
    string FullName,
    string Email,
    string Role,
    string? Token = null,
    DateTime? ExpiresAtUtc = null,
    string? RefreshToken = null,
    DateTime? RefreshTokenExpiresAtUtc = null
);

public record AuthLoginResultDto(
    bool Succeeded,
    bool IsLockedOut,
    AuthSessionDto? Session,
    string? ErrorMessage
);

public record UserProfileDto(
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    string Role,
    string MedicalSpecialty,
    decimal ConsultationFee,
    string OfficeAddress
);
