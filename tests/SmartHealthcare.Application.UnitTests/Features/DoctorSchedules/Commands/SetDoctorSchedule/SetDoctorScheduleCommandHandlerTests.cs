using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.Features.DoctorSchedules.Commands.SetDoctorSchedule;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.Enums;
using SmartHealthcare.Domain.ValueObjects;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.DoctorSchedules.Commands.SetDoctorSchedule;

public class SetDoctorScheduleCommandHandlerTests
{
    private readonly Mock<IDoctorRepository> _doctorRepositoryMock = new();
    private readonly Mock<ICurrentUserService> _currentUserServiceMock = new();
    private readonly Mock<ILogger<SetDoctorScheduleCommandHandler>> _loggerMock = new();
    private readonly SetDoctorScheduleCommandHandler _handler;

    public SetDoctorScheduleCommandHandlerTests()
    {
        _handler = new SetDoctorScheduleCommandHandler(
            _doctorRepositoryMock.Object,
            _currentUserServiceMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_WhenDoctorNotFound_ShouldThrowNotFoundException()
    {
        var doctorId = Guid.NewGuid();
        _doctorRepositoryMock.Setup(r => r.GetWithSchedulesAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Doctor?)null);

        var command = new SetDoctorScheduleCommand(
            doctorId, DayOfWeek.Monday, new TimeSpan(9, 0, 0), new TimeSpan(12, 0, 0), 20);

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<DoctorNotFoundException>();
    }

    [Fact]
    public async Task Handle_WhenUserIsNotStaffAndNotSameDoctor_ShouldThrowDoctorNotFoundException()
    {
        var doctorId = Guid.NewGuid();
        var doctorUserId = Guid.NewGuid();
        var currentUserId = Guid.NewGuid();

        var doctor = new Doctor(
            doctorUserId, "John", "Doe", new Email("john@example.com"), new PhoneNumber("+1234567890"),
            new MedicalLicenseNumber("LIC-01"), "General", new Money(100m), new Address("Clinic"));

        _doctorRepositoryMock.Setup(r => r.GetWithSchedulesAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        _currentUserServiceMock.Setup(u => u.IsInRole(UserRole.SuperAdmin, UserRole.Admin))
            .Returns(false);
        _currentUserServiceMock.Setup(u => u.UserId)
            .Returns(currentUserId);

        var command = new SetDoctorScheduleCommand(
            doctorId, DayOfWeek.Monday, new TimeSpan(9, 0, 0), new TimeSpan(12, 0, 0), 20);

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<DoctorNotFoundException>();
    }

    [Fact]
    public async Task Handle_WhenScheduleDoesNotExist_ShouldCreateNewSchedule()
    {
        var doctorId = Guid.NewGuid();
        var doctorUserId = Guid.NewGuid();
        var doctor = new Doctor(
            doctorUserId, "John", "Doe", new Email("john@example.com"), new PhoneNumber("+1234567890"),
            new MedicalLicenseNumber("LIC-01"), "General", new Money(100m), new Address("Clinic"));

        _doctorRepositoryMock.Setup(r => r.GetWithSchedulesAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        _currentUserServiceMock.Setup(u => u.IsInRole(UserRole.SuperAdmin, UserRole.Admin))
            .Returns(true);

        var command = new SetDoctorScheduleCommand(
            doctorId, DayOfWeek.Monday, new TimeSpan(8, 0, 0), new TimeSpan(14, 0, 0), 30);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.DoctorId.Should().Be(doctor.Id);
        result.DayOfWeek.Should().Be("Monday");
        result.StartTime.Should().Be("08:00");
        result.EndTime.Should().Be("14:00");
        result.SlotDurationMinutes.Should().Be(30);

        doctor.Schedules.Should().HaveCount(1);
        _doctorRepositoryMock.Verify(r => r.Update(doctor), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenScheduleAlreadyExists_ShouldUpdateExistingSchedule()
    {
        var doctorId = Guid.NewGuid();
        var doctorUserId = Guid.NewGuid();
        var doctor = new Doctor(
            doctorUserId, "Alice", "Brown", new Email("alice@example.com"), new PhoneNumber("+1234567890"),
            new MedicalLicenseNumber("LIC-99"), "General", new Money(100m), new Address("Clinic"));

        doctor.SetSchedule(DayOfWeek.Wednesday, new TimeSlot(new TimeSpan(9, 0, 0), new TimeSpan(12, 0, 0), 20));

        _doctorRepositoryMock.Setup(r => r.GetWithSchedulesAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        _currentUserServiceMock.Setup(u => u.IsInRole(UserRole.SuperAdmin, UserRole.Admin))
            .Returns(true);

        var command = new SetDoctorScheduleCommand(
            doctorId, DayOfWeek.Wednesday, new TimeSpan(10, 0, 0), new TimeSpan(16, 0, 0), 25);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.StartTime.Should().Be("10:00");
        result.EndTime.Should().Be("16:00");
        result.SlotDurationMinutes.Should().Be(25);

        doctor.Schedules.Should().HaveCount(1);
        _doctorRepositoryMock.Verify(r => r.Update(doctor), Times.Once);
    }
}
