using SmartHealthcare.Domain.Enums;

namespace SmartHealthcare.Application.DTOs;

public record UpdateStaffMemberDto(
    Guid Id,
    string Email,
    string PhoneNumber,
    UserRole Role
);
