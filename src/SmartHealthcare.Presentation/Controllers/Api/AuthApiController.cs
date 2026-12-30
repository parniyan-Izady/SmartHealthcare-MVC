using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.Features.Auth.Commands.LoginWithJwt;
using SmartHealthcare.Application.Features.Auth.Commands.RefreshToken;
using SmartHealthcare.Application.Features.Auth.Commands.RegisterWithJwt;
using SmartHealthcare.Application.Features.Auth.Commands.RevokeRefreshToken;
using SmartHealthcare.Application.Features.Auth.Queries.GetCurrentSession;
using SmartHealthcare.Domain.Enums;

namespace SmartHealthcare.Presentation.Controllers.Api;

[Route("api/auth")]
public class AuthApiController : ApiControllerBase
{
    private readonly ISender _sender;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<AuthApiController> _logger;

    public AuthApiController(
        ISender sender,
        ICurrentUserService currentUserService,
        ILogger<AuthApiController> logger)
    {
        _sender = sender;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    public sealed record LoginRequest(string Email, string Password, bool RememberMe = false);

    public sealed record RegisterRequest(
        string FirstName,
        string LastName,
        string Email,
        string Password,
        string PhoneNumber,
        string NationalCode,
        string DateOfBirth,
        string Gender);

    [HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken ct)
    {
        var userId = _currentUserService.UserId;
        if (!userId.HasValue)
        {
            return ErrorResult(StatusCodes.Status401Unauthorized, "Please log in.");
        }

        var session = await _sender.Send(new GetCurrentSessionQuery(userId.Value), ct);
        if (session is null)
        {
            return ErrorResult(StatusCodes.Status401Unauthorized, "Please log in.");
        }

        return Ok(session);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            {
                return ErrorResult(StatusCodes.Status400BadRequest, "Email and password are required.");
            }

            var result = await _sender.Send(
                new LoginWithJwtCommand(request.Email, request.Password, request.RememberMe),
                ct);

            if (result.IsLockedOut)
            {
                return ErrorResult(StatusCodes.Status423Locked, result.ErrorMessage ?? "Account temporarily locked.");
            }

            if (!result.Succeeded || result.Session is null)
            {
                return ErrorResult(StatusCodes.Status401Unauthorized, result.ErrorMessage ?? "Invalid email or password.");
            }

            return Ok(result.Session);
        }
        catch (Exception ex)
        {
            return HandleException(ex, _logger, "An unexpected error occurred during login.");
        }
    }

    [HttpPost("register")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken ct)
    {
        try
        {
            if (!DateTime.TryParse(request.DateOfBirth, out var dob))
            {
                return ErrorResult(StatusCodes.Status400BadRequest, "Invalid date of birth.");
            }

            if (!TryParseGender(request.Gender, out var gender))
            {
                return ErrorResult(StatusCodes.Status400BadRequest, "Please select a valid gender.");
            }

            var session = await _sender.Send(
                new RegisterWithJwtCommand(
                    request.FirstName,
                    request.LastName,
                    request.Email,
                    request.Password,
                    request.PhoneNumber,
                    request.NationalCode,
                    dob,
                    gender),
                ct);

            return Ok(session);
        }
        catch (Exception ex)
        {
            return HandleException(ex, _logger, "An unexpected error occurred during registration.");
        }
    }

    public sealed record RefreshRequest(string RefreshToken);

    public sealed record LogoutRequest(string? RefreshToken = null);

    [HttpPost("refresh")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest request, CancellationToken ct)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                return ErrorResult(StatusCodes.Status401Unauthorized, "Invalid refresh token.");
            }

            var session = await _sender.Send(new RefreshTokenCommand(request.RefreshToken), ct);
            if (session is null)
            {
                return ErrorResult(StatusCodes.Status401Unauthorized, "Session expired. Please log in again.");
            }

            return Ok(session);
        }
        catch (Exception ex)
        {
            return HandleException(ex, _logger, "An unexpected error occurred while refreshing session.");
        }
    }

    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task<IActionResult> Logout([FromBody] LogoutRequest? request, CancellationToken ct)
    {
        await _sender.Send(new RevokeRefreshTokenCommand(request?.RefreshToken, _currentUserService.UserId), ct);
        return NoContent();
    }

    internal static bool TryParseGender(string? value, out Gender gender)
    {
        gender = default;
        if (string.IsNullOrWhiteSpace(value)) return false;

        if (int.TryParse(value, out var numeric) && Enum.IsDefined(typeof(Gender), numeric))
        {
            gender = (Gender)numeric;
            return true;
        }

        return Enum.TryParse(value, ignoreCase: true, out gender) && Enum.IsDefined(typeof(Gender), gender);
    }
}
