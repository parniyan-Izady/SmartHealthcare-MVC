using FluentAssertions;
using Moq;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.Features.DoctorSchedules.Commands.SetDoctorSchedule;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.Enums;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.DoctorSchedules.Commands.SetDoctorSchedule;

public class SetDoctorScheduleCommandHandlerTests
{
    private readonly Mock<IDoctorScheduleRepository> _scheduleRepositoryMock = new();
    private readonly Mock<IDoctorRepository> _doctorRepositoryMock = new();
    private readonly Mock<ICurrentUserService> _currentUserServiceMock = new();
    private readonly SetDoctorScheduleCommandHandler _handler;

    public SetDoctorScheduleCommandHandlerTests()
    {
        _handler = new SetDoctorScheduleCommandHandler(
            _scheduleRepositoryMock.Object,
            _doctorRepositoryMock.Object,
            _currentUserServiceMock.Object);
    }

    [Fact]
    public async Task Handle_WhenDoctorNotFound_ShouldThrowNotFoundException()
    {
        // Arrange
        var doctorId = Guid.NewGuid();
        _doctorRepositoryMock.Setup(r => r.GetByIdAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Doctor?)null);

        var command = new SetDoctorScheduleCommand(
            doctorId, DayOfWeek.Monday, new TimeSpan(9, 0, 0), new TimeSpan(12, 0, 0), 20);

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<DoctorNotFoundException>();
    }

    [Fact]
    public async Task Handle_WhenUserIsNotStaffAndNotSameDoctor_ShouldThrowForbiddenAccessException()
    {
        // Arrange
        var doctorId = Guid.NewGuid();
        var doctorUserId = Guid.NewGuid();
        var currentUserId = Guid.NewGuid(); // کاربر دیگری لاگین کرده

        var doctor = new Doctor(doctorUserId, "John", "Doe", "john@example.com", "+123", "LIC-01", "General", 100m, "Clinic");

        _doctorRepositoryMock.Setup(r => r.GetByIdAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        _currentUserServiceMock.Setup(u => u.IsInRole(UserRole.SuperAdmin, UserRole.Admin))
            .Returns(false);
        _currentUserServiceMock.Setup(u => u.UserId)
            .Returns(currentUserId);

        var command = new SetDoctorScheduleCommand(
            doctorId, DayOfWeek.Monday, new TimeSpan(9, 0, 0), new TimeSpan(12, 0, 0), 20);

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ForbiddenAccessException>()
            .WithMessage("You can only manage your own schedule.");
    }

    [Fact]
    public async Task Handle_WhenScheduleDoesNotExist_ShouldCreateNewSchedule()
    {
        // Arrange
        var doctorId = Guid.NewGuid();
        var doctorUserId = Guid.NewGuid();
        var doctor = new Doctor(doctorUserId, "John", "Doe", "john@example.com", "+123", "LIC-01", "General", 100m, "Clinic");

        _doctorRepositoryMock.Setup(r => r.GetByIdAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        _currentUserServiceMock.Setup(u => u.IsInRole(UserRole.SuperAdmin, UserRole.Admin))
            .Returns(true);

        _scheduleRepositoryMock.Setup(r => r.GetByDoctorAndDayAsync(doctorId, DayOfWeek.Monday, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DoctorSchedule?)null);

        var command = new SetDoctorScheduleCommand(
            doctorId, DayOfWeek.Monday, new TimeSpan(8, 0, 0), new TimeSpan(14, 0, 0), 30);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.DoctorId.Should().Be(doctorId);
        result.DayOfWeek.Should().Be("Monday");
        result.StartTime.Should().Be("08:00");
        result.EndTime.Should().Be("14:00");
        result.SlotDurationMinutes.Should().Be(30);

        _scheduleRepositoryMock.Verify(r => r.AddAsync(It.IsAny<DoctorSchedule>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenScheduleAlreadyExists_ShouldUpdateExistingSchedule()
    {
        // Arrange
        var doctorId = Guid.NewGuid();
        var doctorUserId = Guid.NewGuid();
        var doctor = new Doctor(doctorUserId, "Alice", "Brown", "alice@example.com", "+123", "LIC-99", "General", 100m, "Clinic");

        _doctorRepositoryMock.Setup(r => r.GetByIdAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        _currentUserServiceMock.Setup(u => u.IsInRole(UserRole.SuperAdmin, UserRole.Admin))
            .Returns(true);

        var existingSchedule = new DoctorSchedule(
            doctorId, DayOfWeek.Wednesday, new TimeSpan(9, 0, 0), new TimeSpan(12, 0, 0), 20);

        _scheduleRepositoryMock.Setup(r => r.GetByDoctorAndDayAsync(doctorId, DayOfWeek.Wednesday, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingSchedule);

        var command = new SetDoctorScheduleCommand(
            doctorId, DayOfWeek.Wednesday, new TimeSpan(10, 0, 0), new TimeSpan(16, 0, 0), 25);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.StartTime.Should().Be("10:00");
        result.EndTime.Should().Be("16:00");
        result.SlotDurationMinutes.Should().Be(25);

        _scheduleRepositoryMock.Verify(r => r.Update(existingSchedule), Times.Once);
    }
}
