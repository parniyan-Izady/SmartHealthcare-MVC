using Microsoft.Extensions.Logging;
using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Mappings;
using SmartHealthcare.Domain.Exceptions;

namespace SmartHealthcare.Application.Features.Auth.Commands.RegisterUser;

public class RegisterUserCommandHandler : ICommandHandler<RegisterUserCommand, AuthResponse>
{
    private readonly IIdentityService _identityService;
    private readonly ILogger<RegisterUserCommandHandler> _logger;

    public RegisterUserCommandHandler(
        IIdentityService identityService,
        ILogger<RegisterUserCommandHandler> logger)
    {
        _identityService = identityService;
        _logger = logger;
    }

    public async Task<AuthResponse> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var existingUser = await _identityService.GetUserByEmailAsync(request.Email, cancellationToken);
        if (existingUser != null)
        {
            _logger.LogWarning(
                "Registration attempt for already registered email: {Email}. Masking response to prevent account enumeration.",
                request.Email);

            // ارسال پاسخ خنثی و شبیه‌سازی‌شده تا نفوذگر متوجه وجود حساب نشود
            return new AuthResponse(
                existingUser.Id,
                $"{request.FirstName} {request.LastName}",
                request.Email,
                existingUser.Role.ToString()
            );
        }

        var (succeeded, userId, errors) = await _identityService.CreateUserAsync(
            request.Email,
            request.Password,
            request.Role,
            cancellationToken);

        if (!succeeded)
        {
            throw new UserRegistrationException(errors);
        }

        var user = await _identityService.GetUserByIdAsync(userId, cancellationToken)
            ?? throw new UserNotFoundException(userId);

        return user.ToResponse();
    }
}
