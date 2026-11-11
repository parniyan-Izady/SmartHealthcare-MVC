using Microsoft.Extensions.Logging;
using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Domain.Enums;

namespace SmartHealthcare.Application.Features.Staff.Queries.GetStaffMemberById;

public class GetStaffMemberByIdQueryHandler : IQueryHandler<GetStaffMemberByIdQuery, StaffMemberDto>
{
    private readonly IIdentityService _identityService;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<GetStaffMemberByIdQueryHandler> _logger;

    public GetStaffMemberByIdQueryHandler(
        IIdentityService identityService,
        ICurrentUserService currentUserService,
        ILogger<GetStaffMemberByIdQueryHandler> logger)
    {
        _identityService = identityService;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    public async Task<StaffMemberDto> Handle(GetStaffMemberByIdQuery request, CancellationToken cancellationToken)
    {
        var currentUserId = _currentUserService.UserId;
        var staffMember = await _identityService.GetStaffMemberByIdAsync(request.Id, cancellationToken);
        if (staffMember == null)
        {
            _logger.LogInformation("Staff member with ID {StaffId} was not found in the database. Requested by User {UserId}.",
                request.Id, currentUserId);
            throw new StaffMemberNotFoundException(request.Id);
        }

        var isSuperAdmin = _currentUserService.IsInRole(UserRole.SuperAdmin);

        if (staffMember.Role == UserRole.SuperAdmin || (staffMember.Role == UserRole.Admin && !isSuperAdmin))
        {
            _logger.LogWarning(
                "[SECURITY_MASK: 403->404] Actual violation was FORBIDDEN (403), masked as NOT FOUND (404). User {UserId} attempted to view Staff member {StaffId} (Role: {StaffRole}) without authorization.",
                currentUserId, staffMember.Id, staffMember.Role);

            throw new StaffMemberNotFoundException(request.Id);
        }

        return staffMember;
    }
}
