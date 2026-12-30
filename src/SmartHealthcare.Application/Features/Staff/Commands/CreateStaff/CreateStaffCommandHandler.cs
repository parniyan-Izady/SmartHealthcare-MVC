using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Domain.Enums;
using SmartHealthcare.Domain.Exceptions;

namespace SmartHealthcare.Application.Features.Staff.Commands.CreateStaff;

public class CreateStaffCommandHandler : ICommandHandler<CreateStaffCommand, Guid>
{
    private readonly IIdentityService _identityService;
    private readonly ICurrentUserService _currentUserService;

    public CreateStaffCommandHandler(
        IIdentityService identityService,
        ICurrentUserService currentUserService)
    {
        _identityService = identityService;
        _currentUserService = currentUserService;
    }

    public async Task<Guid> Handle(CreateStaffCommand request, CancellationToken cancellationToken)
    {
        if (request.Role is not (UserRole.Receptionist or UserRole.Admin))
        {
            throw new ForbiddenAccessException();
        }

        if (request.Role == UserRole.Admin && !_currentUserService.IsInRole(UserRole.SuperAdmin))
        {
            throw new ForbiddenAccessException();
        }

        var existingUser = await _identityService.GetUserByEmailAsync(request.Email, cancellationToken);
        if (existingUser != null)
        {
            throw new DuplicateEmailException(request.Email);
        }

        var (succeeded, userId, errors) = await _identityService.CreateUserAsync(
            request.Email,
            request.Password,
            request.Role,
            request.PhoneNumber,
            cancellationToken);

        if (!succeeded)
        {
            var errorMessage = string.Join("; ", errors);
            throw new StaffOperationException($"Failed to create staff account: {errorMessage}");
        }

        return userId;
    }
}
