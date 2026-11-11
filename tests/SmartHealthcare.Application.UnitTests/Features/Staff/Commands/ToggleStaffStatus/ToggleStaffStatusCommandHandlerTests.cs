using FluentAssertions;
using Microsoft.Extensions.Logging;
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
    private readonly Mock<ILogger<ToggleStaffStatusCommandHandler>> _loggerMock;
    private readonly ToggleStaffStatusCommandHandler _handler;

    public ToggleStaffStatusCommandHandlerTests()
    {
        _identityServiceMock = new Mock<IIdentityService>();
        _currentUserServiceMock = new Mock<ICurrentUserService>();
        _loggerMock = new Mock<ILogger<ToggleStaffStatusCommandHandler>>();

        _handler = new ToggleStaffStatusCommandHandler(
            _identityServiceMock.Object,
            _currentUserServiceMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_WhenStaffNotFound_ShouldThrowNotFoundException()
    {
        var command = new ToggleStaffStatusCommand(Guid.NewGuid());

        _identityServiceMock
            .Setup(x => x.GetStaffMemberByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((StaffMemberDto?)null);

        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_WhenTargetIsSuperAdmin_ShouldThrowStaffMemberNotFoundException()
    {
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

        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<StaffMemberNotFoundException>();
    }

    [Fact]
    public async Task Handle_WhenTargetIsAdminAndCurrentUserIsNotSuperAdmin_ShouldThrowStaffMemberNotFoundException()
    {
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

        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<StaffMemberNotFoundException>();
    }

    [Fact]
    public async Task Handle_WhenToggleFailsInIdentityService_ShouldThrowDomainException()
    {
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

        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<DomainException>()
            .WithMessage("*Database update failed*");
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Handle_WhenValidRequest_ShouldToggleStatusAndReturnNewStatus(bool expectedNewStatus)
    {
        var targetId = Guid.NewGuid();
        var command = new ToggleStaffStatusCommand(targetId);

        var targetStaff = new StaffMemberDto(
            targetId,
            "doctor@hospital.com",
            "1234567890",
            UserRole.Doctor,
            !expectedNewStatus,
            DateTime.UtcNow);

        _identityServiceMock
            .Setup(x => x.GetStaffMemberByIdAsync(targetId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(targetStaff);

        _identityServiceMock
            .Setup(x => x.ToggleUserStatusAsync(targetId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((true, expectedNewStatus, Array.Empty<string>()));

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().Be(expectedNewStatus);

        _identityServiceMock.Verify(
            x => x.ToggleUserStatusAsync(targetId, It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
