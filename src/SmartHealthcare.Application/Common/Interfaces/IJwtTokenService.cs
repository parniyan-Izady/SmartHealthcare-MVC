namespace SmartHealthcare.Application.Common.Interfaces;

public record JwtTokenResult(
    string Token,
    DateTime ExpiresAtUtc
);

public interface IJwtTokenService
{
    Task<JwtTokenResult> GenerateTokenAsync(
        Guid userId,
        string email,
        string fullName,
        string role,
        Guid? patientId = null,
        Guid? doctorId = null,
        bool rememberMe = false,
        string? securityStamp = null,
        CancellationToken cancellationToken = default);
}
