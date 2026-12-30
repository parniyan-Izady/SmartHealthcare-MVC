using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.DTOs;

namespace SmartHealthcare.Application.Features.Auth.Commands.LoginWithJwt;

public record LoginWithJwtCommand(
    string Email,
    string Password,
    bool RememberMe = false
) : ICommand<AuthLoginResultDto>;

public class LoginWithJwtCommandHandler : ICommandHandler<LoginWithJwtCommand, AuthLoginResultDto>
{
    private readonly IAuthService _authService;

    public LoginWithJwtCommandHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public Task<AuthLoginResultDto> Handle(LoginWithJwtCommand request, CancellationToken cancellationToken)
    {
        return _authService.LoginWithJwtAsync(request.Email, request.Password, request.RememberMe, cancellationToken);
    }
}
