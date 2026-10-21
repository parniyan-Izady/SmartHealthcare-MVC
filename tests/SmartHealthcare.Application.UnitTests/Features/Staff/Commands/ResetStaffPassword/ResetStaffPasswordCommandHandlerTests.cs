using FluentAssertions;
using Moq;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Features.Staff.Commands.ResetStaffPassword;
using SmartHealthcare.Domain.Enums;
using SmartHealthcare.Domain.Exceptions;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.Staff.Commands.ResetStaffPassword;

public class ResetStaffPasswordCommandHandlerTests
{
    private readonly Mock<IIdentityService> _identityServiceMock;
    private readonly Mock<ICurrentUserService> _currentUserServiceMock;
    private readonly ResetStaffPasswordCommandHandler _handler;

    public ResetStaffPasswordCommandHandlerTests()
    {
        _identityServiceMock = new Mock<IIdentityService>();
        _currentUserServiceMock = new Mock<ICurrentUserService>();

        _handler = new ResetStaffPasswordCommandHandler(
            _identityServiceMock.Object,
            _currentUserServiceMock.Object);
    }

    [Fact]
    public async Task Handle_WhenStaffMemberDoesNotExist_ShouldThrowNotFoundException()
    {
        // Arrange
        var command = new ResetStaffPasswordCommand(Guid.NewGuid(), "NewSecretPassword123!");

        _identityServiceMock
            .Setup(x => x.GetStaffMemberByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((StaffMemberDto?)null);

        // Act
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_WhenTargetIsAdminAndCurrentUserIsNotSuperAdmin_ShouldThrowForbiddenAccessException()
    {
        // Arrange
        var targetId = Guid.NewGuid();
        var command = new ResetStaffPasswordCommand(targetId, "NewSecretPassword123!");

        var targetStaff = new StaffMemberDto(
            targetId,
            "admin@hospital.com",
            "1234567890",
            UserRole.Admin,
            true,
            DateTime.UtcNow);

        _identityServiceMock
            .Setup(x => x.GetStaffMemberByIdAsync(targetId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(targetStaff);

        _currentUserServiceMock
            .Setup(x => x.IsInRole(UserRole.SuperAdmin))
            .Returns(false);

        // Act
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ForbiddenAccessException>();
    }

    [Fact]
    public async Task Handle_WhenIdentityServiceFailsToResetPassword_ShouldThrowDomainException()
    {
        // Arrange
        var targetId = Guid.NewGuid();
        var command = new ResetStaffPasswordCommand(targetId, "WeakPass");

        var targetStaff = new StaffMemberDto(
            targetId,
            "doctor@hospital.com",
            "1234567890",
            UserRole.Doctor,
            true,
            DateTime.UtcNow);

        _identityServiceMock
            .Setup(x => x.GetStaffMemberByIdAsync(targetId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(targetStaff);

        _identityServiceMock
            .Setup(x => x.ResetPasswordAsync(targetId, command.NewPassword, It.IsAny<CancellationToken>()))
            .ReturnsAsync((false, new[] { "Password is too weak" }));

        // Act
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<DomainException>()
            .WithMessage("*Password is too weak*");
    }

    [Theory]
    [InlineData(UserRole.Doctor)]
    [InlineData(UserRole.Receptionist)]
    public async Task Handle_WhenTargetRoleIsPermitted_ShouldResetPasswordSuccessfully(UserRole allowedRole)
    {
        // Arrange
        var targetId = Guid.NewGuid();
        var command = new ResetStaffPasswordCommand(targetId, "ValidStrongPass123!");

        var targetStaff = new StaffMemberDto(
            targetId,
            "staff@hospital.com",
            "1234567890",
            allowedRole,
            true,
            DateTime.UtcNow);

        _identityServiceMock
            .Setup(x => x.GetStaffMemberByIdAsync(targetId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(targetStaff);

        _identityServiceMock
            .Setup(x => x.ResetPasswordAsync(targetId, command.NewPassword, It.IsAny<CancellationToken>()))
            .ReturnsAsync((true, Array.Empty<string>()));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().Be(MediatR.Unit.Value);

        _identityServiceMock.Verify(
            x => x.ResetPasswordAsync(targetId, command.NewPassword, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenTargetIsSuperAdmin_ShouldThrowForbiddenAccessException()
    {
        // Arrange
        var targetId = Guid.NewGuid();
        var command = new ResetStaffPasswordCommand(targetId, "NewSecretPassword123!");

        var targetStaff = new StaffMemberDto(
            targetId,
            "superadmin@hospital.com",
            "1234567890",
            UserRole.SuperAdmin,
            true,
            DateTime.UtcNow);

        _identityServiceMock
            .Setup(x => x.GetStaffMemberByIdAsync(targetId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(targetStaff);

        // Act
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ForbiddenAccessException>();
    }
}
