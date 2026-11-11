using MediatR;
using Microsoft.Extensions.Logging;
using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Domain.Enums;
using SmartHealthcare.Domain.Exceptions;

namespace SmartHealthcare.Application.Features.Staff.Commands.ResetStaffPassword;

public class ResetStaffPasswordCommandHandler : ICommandHandler<ResetStaffPasswordCommand>
{
    private readonly IIdentityService _identityService;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<ResetStaffPasswordCommandHandler> _logger;

    public ResetStaffPasswordCommandHandler(
        IIdentityService identityService,
        ICurrentUserService currentUserService,
        ILogger<ResetStaffPasswordCommandHandler> logger)
    {
        _identityService = identityService;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    public async Task<Unit> Handle(ResetStaffPasswordCommand request, CancellationToken cancellationToken)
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
                "[SECURITY_MASK: 403->404] Actual violation was FORBIDDEN (403), masked as NOT FOUND (404). User {UserId} attempted to reset password for Staff member {StaffId} (Role: {StaffRole}) without authorization.",
                currentUserId, staffMember.Id, staffMember.Role);

            throw new StaffMemberNotFoundException(request.Id);
        }

        var (succeeded, errors) = await _identityService.ResetPasswordAsync(request.Id, request.NewPassword, cancellationToken);
        if (!succeeded)
        {
            var errorMessage = string.Join("; ", errors);
            throw new StaffOperationException(errorMessage);
        }

        return Unit.Value;
    }
}
