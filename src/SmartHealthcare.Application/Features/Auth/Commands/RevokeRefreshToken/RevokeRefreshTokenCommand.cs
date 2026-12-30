using MediatR;
using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Interfaces;

namespace SmartHealthcare.Application.Features.Auth.Commands.RevokeRefreshToken;

public record RevokeRefreshTokenCommand(string? RefreshToken, Guid? UserId) : ICommand;

public class RevokeRefreshTokenCommandHandler : ICommandHandler<RevokeRefreshTokenCommand>
{
    private readonly IAuthService _authService;

    public RevokeRefreshTokenCommandHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public async Task<Unit> Handle(RevokeRefreshTokenCommand request, CancellationToken cancellationToken)
    {
        await _authService.RevokeRefreshTokenAsync(request.RefreshToken, request.UserId, cancellationToken);
        return Unit.Value;
    }
}
