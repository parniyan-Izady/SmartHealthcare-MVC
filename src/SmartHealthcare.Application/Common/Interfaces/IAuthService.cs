using SmartHealthcare.Application.DTOs;

namespace SmartHealthcare.Application.Common.Interfaces;

public interface IAuthService
{
    Task<AuthLoginResultDto> LoginWithJwtAsync(
        string email,
        string password,
        bool rememberMe,
        CancellationToken cancellationToken = default);

    Task<AuthSessionDto?> RefreshSessionAsync(
        string refreshToken,
        CancellationToken cancellationToken = default);

    Task RevokeRefreshTokenAsync(
        string? refreshToken,
        Guid? userId = null,
        CancellationToken cancellationToken = default);

    Task<AuthSessionDto?> GetCurrentSessionAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<AuthSessionDto> IssueSessionTokenAsync(
        Guid userId,
        string email,
        string fullName,
        string role,
        bool rememberMe = false,
        CancellationToken cancellationToken = default);

    Task<UserProfileDto?> GetProfileAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<AuthSessionDto?> UpdateProfileAsync(
        Guid userId,
        string firstName,
        string lastName,
        string phoneNumber,
        string? medicalSpecialty,
        decimal? consultationFee,
        string? officeAddress,
        CancellationToken cancellationToken = default);
}
