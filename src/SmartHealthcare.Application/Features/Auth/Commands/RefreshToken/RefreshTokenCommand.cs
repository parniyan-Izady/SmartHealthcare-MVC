using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.DTOs;

namespace SmartHealthcare.Application.Features.Auth.Commands.RefreshToken;

public record RefreshTokenCommand(string RefreshToken) : ICommand<AuthSessionDto?>;

public class RefreshTokenCommandHandler : ICommandHandler<RefreshTokenCommand, AuthSessionDto?>
{
    private readonly IAuthService _authService;

    public RefreshTokenCommandHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public Task<AuthSessionDto?> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        return _authService.RefreshSessionAsync(request.RefreshToken, cancellationToken);
    }
}
