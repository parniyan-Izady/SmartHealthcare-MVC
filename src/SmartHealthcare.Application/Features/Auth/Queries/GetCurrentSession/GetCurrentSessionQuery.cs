using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.DTOs;

namespace SmartHealthcare.Application.Features.Auth.Queries.GetCurrentSession;

public record GetCurrentSessionQuery(Guid UserId) : IQuery<AuthSessionDto?>;

public class GetCurrentSessionQueryHandler : IQueryHandler<GetCurrentSessionQuery, AuthSessionDto?>
{
    private readonly IAuthService _authService;

    public GetCurrentSessionQueryHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public Task<AuthSessionDto?> Handle(GetCurrentSessionQuery request, CancellationToken cancellationToken)
    {
        return _authService.GetCurrentSessionAsync(request.UserId, cancellationToken);
    }
}
