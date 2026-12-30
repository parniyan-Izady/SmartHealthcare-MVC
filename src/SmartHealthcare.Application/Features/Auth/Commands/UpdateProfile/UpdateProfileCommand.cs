using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.DTOs;

namespace SmartHealthcare.Application.Features.Auth.Commands.UpdateProfile;

public record UpdateProfileCommand(
    Guid UserId,
    string FirstName,
    string LastName,
    string PhoneNumber,
    string? MedicalSpecialty,
    decimal? ConsultationFee,
    string? OfficeAddress
) : ICommand<AuthSessionDto?>;

public class UpdateProfileCommandHandler : ICommandHandler<UpdateProfileCommand, AuthSessionDto?>
{
    private readonly IAuthService _authService;

    public UpdateProfileCommandHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public Task<AuthSessionDto?> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
    {
        return _authService.UpdateProfileAsync(
            request.UserId,
            request.FirstName,
            request.LastName,
            request.PhoneNumber,
            request.MedicalSpecialty,
            request.ConsultationFee,
            request.OfficeAddress,
            cancellationToken);
    }
}
