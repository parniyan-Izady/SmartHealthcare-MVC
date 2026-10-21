using SmartHealthcare.Application.DTOs;

namespace SmartHealthcare.Application.Mappings;

public static class AuthMappingExtensions
{
    public static AuthResponse ToResponse(this UserDto user)
    {
        return new AuthResponse(
            user.Id,
            user.Email ?? string.Empty,
            user.Email ?? string.Empty,
            user.Role.ToString()
        );
    }
}
