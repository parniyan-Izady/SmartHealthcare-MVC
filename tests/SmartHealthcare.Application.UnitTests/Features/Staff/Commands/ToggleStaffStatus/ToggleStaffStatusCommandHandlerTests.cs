using FluentAssertions;
using Moq;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Features.Staff.Commands.ToggleStaffStatus;
using SmartHealthcare.Domain.Enums;
using SmartHealthcare.Domain.Exceptions;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.Staff.Commands.ToggleStaffStatus;

public class ToggleStaffStatusCommandHandlerTests
{
    private readonly Mock<IIdentityService> _identityServiceMock;
    private readonly Mock<ICurrentUserService> _currentUserServiceMock;
    private readonly ToggleStaffStatusCommandHandler _handler;

    public ToggleStaffStatusCommandHandlerTests()
    {
        _identityServiceMock = new Mock<IIdentityService>();
        _currentUserServiceMock = new Mock<ICurrentUserService>();

        _handler = new ToggleStaffStatusCommandHandler(
            _identityServiceMock.Object,
            _currentUserServiceMock.Object);
    }

    [Fact]
    public async Task Handle_WhenStaffNotFound_ShouldThrowNotFoundException()
    {
        // Arrange
        var command = new ToggleStaffStatusCommand(Guid.NewGuid());

        _identityServiceMock
            .Setup(x => x.GetStaffMemberByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((StaffMemberDto?)null);

        // Act
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_WhenTargetIsSuperAdmin_ShouldThrowForbiddenAccessException()
    {
        // Arrange
        var targetId = Guid.NewGuid();
        var command = new ToggleStaffStatusCommand(targetId);

        var superAdmin = new StaffMemberDto(
            targetId,
            "superadmin@hospital.com",
            "1234567890",
            UserRole.SuperAdmin,
            true,
            DateTime.UtcNow);

        _identityServiceMock
            .Setup(x => x.GetStaffMemberByIdAsync(targetId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(superAdmin);

        // Act
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ForbiddenAccessException>()
            .WithMessage("*cannot be deactivated*");
    }

    [Fact]
    public async Task Handle_WhenTargetIsAdminAndCurrentUserIsNotSuperAdmin_ShouldThrowForbiddenAccessException()
    {
        // Arrange
        var targetId = Guid.NewGuid();
        var command = new ToggleStaffStatusCommand(targetId);

        var targetAdmin = new StaffMemberDto(
            targetId,
            "admin@hospital.com",
            "1234567890",
            UserRole.Admin,
            true,
            DateTime.UtcNow);

        _identityServiceMock
            .Setup(x => x.GetStaffMemberByIdAsync(targetId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(targetAdmin);

        _currentUserServiceMock
            .Setup(x => x.IsInRole(UserRole.SuperAdmin))
            .Returns(false);

        // Act
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ForbiddenAccessException>()
            .WithMessage("*Only SuperAdmin can manage Admin accounts*");
    }

    [Fact]
    public async Task Handle_WhenToggleFailsInIdentityService_ShouldThrowDomainException()
    {
        // Arrange
        var targetId = Guid.NewGuid();
        var command = new ToggleStaffStatusCommand(targetId);

        var targetStaff = new StaffMemberDto(
            targetId,
            "nurse@hospital.com",
            "1234567890",
            UserRole.Receptionist,
            true,
            DateTime.UtcNow);

        _identityServiceMock
            .Setup(x => x.GetStaffMemberByIdAsync(targetId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(targetStaff);

        _identityServiceMock
            .Setup(x => x.ToggleUserStatusAsync(targetId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((false, false, new[] { "Database update failed" }));

        // Act
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<DomainException>()
            .WithMessage("*Database update failed*");
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Handle_WhenValidRequest_ShouldToggleStatusAndReturnNewStatus(bool expectedNewStatus)
    {
        // Arrange
        var targetId = Guid.NewGuid();
        var command = new ToggleStaffStatusCommand(targetId);

        var targetStaff = new StaffMemberDto(
            targetId,
            "doctor@hospital.com",
            "1234567890",
            UserRole.Doctor,
            !expectedNewStatus, // وضعیت قبلی برعکس وضعیت جدید است
            DateTime.UtcNow);

        _identityServiceMock
            .Setup(x => x.GetStaffMemberByIdAsync(targetId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(targetStaff);

        _identityServiceMock
            .Setup(x => x.ToggleUserStatusAsync(targetId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((true, expectedNewStatus, Array.Empty<string>()));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().Be(expectedNewStatus);

        _identityServiceMock.Verify(
            x => x.ToggleUserStatusAsync(targetId, It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
