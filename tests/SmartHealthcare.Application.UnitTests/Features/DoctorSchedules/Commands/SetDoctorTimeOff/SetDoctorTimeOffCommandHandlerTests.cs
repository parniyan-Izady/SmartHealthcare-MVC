using FluentAssertions;
using Moq;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.Features.DoctorSchedules.Commands.SetDoctorTimeOff;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.Exceptions;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.DoctorSchedules.Commands.SetDoctorTimeOff;

public class SetDoctorTimeOffCommandHandlerTests
{
    private readonly Mock<IDoctorScheduleRepository> _scheduleRepositoryMock;
    private readonly Mock<IDoctorRepository> _doctorRepositoryMock;
    private readonly SetDoctorTimeOffCommandHandler _handler;

    public SetDoctorTimeOffCommandHandlerTests()
    {
        _scheduleRepositoryMock = new Mock<IDoctorScheduleRepository>();
        _doctorRepositoryMock = new Mock<IDoctorRepository>();

        _handler = new SetDoctorTimeOffCommandHandler(
            _scheduleRepositoryMock.Object,
            _doctorRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WhenDoctorHasNoActiveScheduleOnThatDay_ShouldThrowCannotSetTimeOffOnNonWorkingDayException()
    {
        // Arrange
        var doctorId = Guid.NewGuid();
        var targetDate = new DateTime(2026, 10, 23, 0, 0, 0, DateTimeKind.Utc);
        var command = new SetDoctorTimeOffCommand(doctorId, targetDate, "Vacation");

        var doctor = new Doctor(
            Guid.NewGuid(), "Ali", "Rezaei", "ali@hospital.com", "09123456789", 
            "MED-12345", "Cardiology", 100, "Clinic 101");

        _doctorRepositoryMock
            .Setup(x => x.GetByIdAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        _scheduleRepositoryMock
            .Setup(x => x.GetByDoctorAndDayAsync(doctorId, targetDate.DayOfWeek, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DoctorSchedule?)null);

        // Act
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<CannotSetTimeOffOnNonWorkingDayException>()
            .WithMessage("*does not have an active working schedule*");

        _scheduleRepositoryMock.Verify(
            x => x.AddTimeOffAsync(It.IsAny<DoctorTimeOff>(), It.IsAny<CancellationToken>()), 
            Times.Never);
    }

    [Fact]
    public async Task Handle_WhenDoctorHasActiveScheduleOnThatDay_ShouldSaveTimeOffSuccessfully()
    {
        // Arrange
        var doctorId = Guid.NewGuid();
        var targetDate = new DateTime(2026, 10, 24, 0, 0, 0, DateTimeKind.Utc);
        var command = new SetDoctorTimeOffCommand(doctorId, targetDate, "Family emergency");

        var doctor = new Doctor(
            Guid.NewGuid(), "Ali", "Rezaei", "ali@hospital.com", "09123456789", 
            "MED-12345", "Cardiology", 100, "Clinic 101");

        var activeSchedule = new DoctorSchedule(
            doctorId, DayOfWeek.Saturday, new TimeSpan(9, 0, 0), new TimeSpan(13, 0, 0), 20);

        _doctorRepositoryMock
            .Setup(x => x.GetByIdAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        _scheduleRepositoryMock
            .Setup(x => x.GetByDoctorAndDayAsync(doctorId, DayOfWeek.Saturday, It.IsAny<CancellationToken>()))
            .ReturnsAsync(activeSchedule);

        _scheduleRepositoryMock
            .Setup(x => x.GetTimeOffAsync(doctorId, targetDate.Date, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DoctorTimeOff?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeEmpty();

        _scheduleRepositoryMock.Verify(
            x => x.AddTimeOffAsync(It.IsAny<DoctorTimeOff>(), It.IsAny<CancellationToken>()), 
            Times.Once);
    }
}
