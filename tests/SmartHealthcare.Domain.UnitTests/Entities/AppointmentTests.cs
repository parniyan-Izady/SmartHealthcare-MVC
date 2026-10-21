using FluentAssertions;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.Enums;
using SmartHealthcare.Domain.Exceptions;
using Xunit;

namespace SmartHealthcare.Domain.UnitTests.Entities;

public class AppointmentTests
{
    [Fact]
    public void Constructor_WhenEndTimeIsBeforeOrEqualToStartTime_ShouldThrowInvalidAppointmentDurationException()
    {
        // Arrange
        var startTime = DateTime.UtcNow.AddHours(2);
        var endTime = startTime; // همزمان با زمان شروع (مدت زمان صفر یا منفی)

        // Act
        var act = () => new Appointment(
            Guid.NewGuid(),
            Guid.NewGuid(),
            startTime,
            endTime,
            "Checkup");

        // Assert
        act.Should().Throw<InvalidAppointmentDurationException>();
    }

    [Fact]
    public void Constructor_WhenDataIsValid_ShouldCreateAppointmentWithScheduledStatus()
    {
        // Arrange
        var patientId = Guid.NewGuid();
        var doctorId = Guid.NewGuid();
        var startTime = DateTime.UtcNow.AddHours(1);
        var endTime = startTime.AddHours(1);

        // Act
        var appointment = new Appointment(patientId, doctorId, startTime, endTime, "Initial Consultation");

        // Assert
        appointment.PatientId.Should().Be(patientId);
        appointment.DoctorId.Should().Be(doctorId);
        appointment.Status.Should().Be(AppointmentStatus.Scheduled);
        appointment.ReasonForVisit.Should().Be("Initial Consultation");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Cancel_WhenReasonIsNullOrWhiteSpace_ShouldThrowAppointmentCancellationReasonRequiredException(string? invalidReason)
    {
        // Arrange
        var appointment = new Appointment(
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddHours(1),
            DateTime.UtcNow.AddHours(2),
            "Checkup");

        // Act
        var act = () => appointment.Cancel(invalidReason!);

        // Assert
        act.Should().Throw<AppointmentCancellationReasonRequiredException>();
    }

    [Fact]
    public void Cancel_WhenAppointmentIsAlreadyCancelled_ShouldThrowAppointmentAlreadyCancelledException()
    {
        // Arrange
        var appointment = new Appointment(
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddHours(1),
            DateTime.UtcNow.AddHours(2),
            "Checkup");

        appointment.Cancel("Patient requested cancellation");

        // Act: لغو مجدد نوبتی که قبلاً لغو شده
        var act = () => appointment.Cancel("Another reason");

        // Assert
        act.Should().Throw<AppointmentAlreadyCancelledException>();
    }

    [Fact]
    public void Cancel_WhenAppointmentIsAlreadyCompleted_ShouldThrowAppointmentAlreadyCompletedException()
    {
        // Arrange
        var appointment = new Appointment(
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddHours(1),
            DateTime.UtcNow.AddHours(2),
            "Checkup");

        appointment.Complete();

        // Act: تلاش برای لغو نوبتی که انجام و تمام شده است
        var act = () => appointment.Cancel("Try cancel completed");

        // Assert
        act.Should().Throw<AppointmentAlreadyCompletedException>();
    }

    [Fact]
    public void Cancel_WhenValid_ShouldSetStatusToCancelledAndSaveReason()
    {
        // Arrange
        var appointment = new Appointment(
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddHours(1),
            DateTime.UtcNow.AddHours(2),
            "Checkup");

        var reason = "Doctor emergency leave";

        // Act
        appointment.Cancel(reason);

        // Assert
        appointment.Status.Should().Be(AppointmentStatus.Cancelled);
        appointment.CancellationReason.Should().Be(reason);
    }
}
