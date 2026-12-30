using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.DTOs;

namespace SmartHealthcare.Application.Features.Auth.Queries.GetProfile;

public record GetProfileQuery(Guid UserId) : IQuery<UserProfileDto?>;

public class GetProfileQueryHandler : IQueryHandler<GetProfileQuery, UserProfileDto?>
{
    private readonly IAuthService _authService;

    public GetProfileQueryHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public Task<UserProfileDto?> Handle(GetProfileQuery request, CancellationToken cancellationToken)
    {
        return _authService.GetProfileAsync(request.UserId, cancellationToken);
    }
}
