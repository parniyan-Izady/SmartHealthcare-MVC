using MediatR;
using Microsoft.Extensions.Logging;
using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Domain.Enums;
using SmartHealthcare.Domain.Exceptions;

namespace SmartHealthcare.Application.Features.Staff.Commands.UpdateStaff;

public class UpdateStaffCommandHandler : ICommandHandler<UpdateStaffCommand>
{
    private readonly IIdentityService _identityService;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<UpdateStaffCommandHandler> _logger;

    public UpdateStaffCommandHandler(
        IIdentityService identityService,
        ICurrentUserService currentUserService,
        ILogger<UpdateStaffCommandHandler> logger)
    {
        _identityService = identityService;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    public async Task<Unit> Handle(UpdateStaffCommand request, CancellationToken cancellationToken)
    {
        var currentUserId = _currentUserService.UserId;
        var existingStaff = await _identityService.GetStaffMemberByIdAsync(request.Id, cancellationToken);
        if (existingStaff == null)
        {
            _logger.LogInformation("Staff member with ID {StaffId} was not found in the database. Requested by User {UserId}.",
                request.Id, currentUserId);
            throw new StaffMemberNotFoundException(request.Id);
        }

        var isSuperAdmin = _currentUserService.IsInRole(UserRole.SuperAdmin);

        if (existingStaff.Role == UserRole.SuperAdmin || (existingStaff.Role == UserRole.Admin && !isSuperAdmin))
        {
            _logger.LogWarning(
                "[SECURITY_MASK: 403->404] Actual violation was FORBIDDEN (403), masked as NOT FOUND (404). User {UserId} attempted to update Staff member {StaffId} (Role: {StaffRole}) without authorization.",
                currentUserId, existingStaff.Id, existingStaff.Role);

            throw new StaffMemberNotFoundException(request.Id);
        }

        if (request.Role != existingStaff.Role && !isSuperAdmin)
        {
            _logger.LogWarning(
                "Forbidden role change. User {UserId} attempted to change role of Staff member {StaffId} to {NewRole}.",
                currentUserId, existingStaff.Id, request.Role);

            throw new ForbiddenAccessException();
        }

        var targetRole = isSuperAdmin ? request.Role : existingStaff.Role;

        var updateDto = new UpdateStaffMemberDto(
            request.Id,
            request.Email,
            request.PhoneNumber,
            targetRole
        );

        var (succeeded, errors) = await _identityService.UpdateStaffMemberAsync(updateDto, cancellationToken);

        if (!succeeded)
        {
            var errorMessage = string.Join("; ", errors);
            throw new StaffOperationException(errorMessage);
        }

        return Unit.Value;
    }
}
