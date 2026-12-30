using MediatR;
using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Features.Auth.Commands.RegisterUser;
using SmartHealthcare.Domain.Enums;

namespace SmartHealthcare.Application.Features.Auth.Commands.RegisterWithJwt;

public record RegisterWithJwtCommand(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    string PhoneNumber,
    string NationalCode,
    DateTime DateOfBirth,
    Gender Gender
) : ICommand<AuthSessionDto>;

public class RegisterWithJwtCommandHandler : ICommandHandler<RegisterWithJwtCommand, AuthSessionDto>
{
    private readonly ISender _sender;
    private readonly IAuthService _authService;

    public RegisterWithJwtCommandHandler(ISender sender, IAuthService authService)
    {
        _sender = sender;
        _authService = authService;
    }

    public async Task<AuthSessionDto> Handle(RegisterWithJwtCommand request, CancellationToken cancellationToken)
    {
        var authResponse = await _sender.Send(new RegisterUserCommand(
            request.FirstName,
            request.LastName,
            request.Email,
            request.Password,
            UserRole.Patient,
            request.PhoneNumber,
            request.NationalCode,
            request.DateOfBirth,
            request.Gender), cancellationToken);

        var fullName = $"{request.FirstName} {request.LastName}".Trim();
        return await _authService.IssueSessionTokenAsync(
            authResponse.UserId,
            authResponse.Email,
            fullName,
            authResponse.Role,
            rememberMe: false,
            cancellationToken: cancellationToken);
    }
}
