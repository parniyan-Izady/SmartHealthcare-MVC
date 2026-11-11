using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.Features.DoctorSchedules.Commands.SetDoctorTimeOff;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.Exceptions;
using SmartHealthcare.Domain.ValueObjects;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.DoctorSchedules.Commands.SetDoctorTimeOff;

public class SetDoctorTimeOffCommandHandlerTests
{
    private readonly Mock<IDoctorRepository> _doctorRepositoryMock = new();
    private readonly Mock<IAppointmentRepository> _appointmentRepositoryMock = new();
    private readonly Mock<ICurrentUserService> _currentUserServiceMock = new();
    private readonly Mock<ILogger<SetDoctorTimeOffCommandHandler>> _loggerMock = new();
    private readonly SetDoctorTimeOffCommandHandler _handler;

    public SetDoctorTimeOffCommandHandlerTests()
    {
        _currentUserServiceMock
            .Setup(x => x.IsInRole(SmartHealthcare.Domain.Enums.UserRole.SuperAdmin, SmartHealthcare.Domain.Enums.UserRole.Admin))
            .Returns(true);

        _appointmentRepositoryMock
            .Setup(x => x.GetDoctorAppointmentsForDateAsync(It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Appointment>());

        _handler = new SetDoctorTimeOffCommandHandler(
            _doctorRepositoryMock.Object,
            _appointmentRepositoryMock.Object,
            _currentUserServiceMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_WhenDoctorHasNoActiveScheduleOnThatDay_ShouldThrowCannotSetTimeOffOnNonWorkingDayException()
    {
        var doctorId = Guid.NewGuid();
        var targetDate = new DateTime(2026, 10, 23, 0, 0, 0, DateTimeKind.Utc);
        var command = new SetDoctorTimeOffCommand(doctorId, targetDate, "Vacation");

        var doctor = new Doctor(
            Guid.NewGuid(), "Ali", "Rezaei", new Email("ali@hospital.com"), new PhoneNumber("09123456789"), 
            new MedicalLicenseNumber("MED-12345"), "Cardiology", new Money(100m), new Address("Clinic 101"));

        _doctorRepositoryMock
            .Setup(x => x.GetWithSchedulesAndTimeOffsAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<CannotSetTimeOffOnNonWorkingDayException>()
            .WithMessage("*does not have an active working schedule*");

        _doctorRepositoryMock.Verify(x => x.Update(It.IsAny<Doctor>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenDoctorHasActiveScheduleOnThatDay_ShouldSaveTimeOffSuccessfully()
    {
        var doctorId = Guid.NewGuid();
        var targetDate = new DateTime(2026, 10, 24, 0, 0, 0, DateTimeKind.Utc);
        var command = new SetDoctorTimeOffCommand(doctorId, targetDate, "Family emergency");

        var doctor = new Doctor(
            Guid.NewGuid(), "Ali", "Rezaei", new Email("ali@hospital.com"), new PhoneNumber("09123456789"), 
            new MedicalLicenseNumber("MED-12345"), "Cardiology", new Money(100m), new Address("Clinic 101"));

        doctor.SetSchedule(DayOfWeek.Saturday, new TimeSlot(new TimeSpan(9, 0, 0), new TimeSpan(13, 0, 0), 20));

        _doctorRepositoryMock
            .Setup(x => x.GetWithSchedulesAndTimeOffsAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeEmpty();
        doctor.TimeOffs.Should().HaveCount(1);
        _doctorRepositoryMock.Verify(x => x.Update(doctor), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenAppointmentsExistOnTimeOffDate_ShouldMarkThemAsNeedsRescheduling()
    {
        var doctorId = Guid.NewGuid();
        var targetDate = new DateTime(2026, 10, 24, 0, 0, 0, DateTimeKind.Utc);
        var command = new SetDoctorTimeOffCommand(doctorId, targetDate, "Conference");

        var doctor = new Doctor(
            Guid.NewGuid(), "Ali", "Rezaei", new Email("ali@hospital.com"), new PhoneNumber("09123456789"), 
            new MedicalLicenseNumber("MED-12345"), "Cardiology", new Money(100m), new Address("Clinic 101"));

        doctor.SetSchedule(DayOfWeek.Saturday, new TimeSlot(new TimeSpan(9, 0, 0), new TimeSpan(13, 0, 0), 20));

        var appointment = new Appointment(
            Guid.NewGuid(),
            doctorId,
            new DateTimeRange(targetDate.AddHours(9), targetDate.AddHours(10)),
            "Checkup");

        _doctorRepositoryMock
            .Setup(x => x.GetWithSchedulesAndTimeOffsAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        _appointmentRepositoryMock
            .Setup(x => x.GetDoctorAppointmentsForDateAsync(doctorId, targetDate, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Appointment> { appointment });

        await _handler.Handle(command, CancellationToken.None);

        appointment.Status.Should().Be(SmartHealthcare.Domain.Enums.AppointmentStatus.NeedsRescheduling);
        _appointmentRepositoryMock.Verify(x => x.Update(appointment), Times.Once);
    }
}
