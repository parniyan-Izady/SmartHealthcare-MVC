using FluentAssertions;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.Enums;
using SmartHealthcare.Domain.Exceptions;
using SmartHealthcare.Domain.ValueObjects;
using Xunit;

namespace SmartHealthcare.Domain.UnitTests.Entities;

public class AppointmentTests
{
    [Fact]
    public void Constructor_WhenEndTimeIsBeforeOrEqualToStartTime_ShouldThrowInvalidAppointmentDurationException()
    {
        var startTime = DateTime.UtcNow.AddHours(2);
        var endTime = startTime;

        var act = () => new Appointment(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new DateTimeRange(startTime, endTime),
            "Checkup");

        act.Should().Throw<InvalidAppointmentDurationException>();
    }

    [Fact]
    public void Constructor_WhenDataIsValid_ShouldCreateAppointmentWithScheduledStatus()
    {
        var patientId = Guid.NewGuid();
        var doctorId = Guid.NewGuid();
        var startTime = DateTime.UtcNow.AddHours(1);
        var endTime = startTime.AddHours(1);

        var appointment = new Appointment(patientId, doctorId, new DateTimeRange(startTime, endTime), "Initial Consultation");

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
        var appointment = new Appointment(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new DateTimeRange(DateTime.UtcNow.AddHours(1), DateTime.UtcNow.AddHours(2)),
            "Checkup");

        var act = () => appointment.Cancel(invalidReason!);

        act.Should().Throw<AppointmentCancellationReasonRequiredException>();
    }

    [Fact]
    public void Cancel_WhenAppointmentIsAlreadyCancelled_ShouldThrowAppointmentAlreadyCancelledException()
    {
        var appointment = new Appointment(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new DateTimeRange(DateTime.UtcNow.AddHours(1), DateTime.UtcNow.AddHours(2)),
            "Checkup");

        appointment.Cancel("Patient requested cancellation");

        var act = () => appointment.Cancel("Another reason");

        act.Should().Throw<AppointmentAlreadyCancelledException>();
    }

    [Fact]
    public void Cancel_WhenAppointmentIsAlreadyCompleted_ShouldThrowAppointmentAlreadyCompletedException()
    {
        var appointment = new Appointment(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new DateTimeRange(DateTime.UtcNow.AddHours(1), DateTime.UtcNow.AddHours(2)),
            "Checkup");

        appointment.Complete();

        var act = () => appointment.Cancel("Try cancel completed");

        act.Should().Throw<AppointmentAlreadyCompletedException>();
    }

    [Fact]
    public void Complete_WhenAlreadyCompleted_ShouldThrowAppointmentAlreadyCompletedException()
    {
        var appointment = new Appointment(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new DateTimeRange(DateTime.UtcNow.AddHours(1), DateTime.UtcNow.AddHours(2)),
            "Checkup");

        appointment.Complete();

        var act = () => appointment.Complete();

        act.Should().Throw<AppointmentAlreadyCompletedException>();
    }

    [Fact]
    public void Cancel_WhenValid_ShouldSetStatusToCancelledAndSaveReason()
    {
        var appointment = new Appointment(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new DateTimeRange(DateTime.UtcNow.AddHours(1), DateTime.UtcNow.AddHours(2)),
            "Checkup");

        var reason = "Doctor emergency leave";

        appointment.Cancel(reason);

        appointment.Status.Should().Be(AppointmentStatus.Cancelled);
        appointment.CancellationReason.Should().Be(reason);
    }

    [Fact]
    public void MarkNeedsRescheduling_WhenScheduled_ShouldUpdateStatusAndReason()
    {
        var appointment = new Appointment(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new DateTimeRange(DateTime.UtcNow.AddHours(1), DateTime.UtcNow.AddHours(2)),
            "Checkup");

        appointment.MarkNeedsRescheduling("Doctor schedule change");

        appointment.Status.Should().Be(AppointmentStatus.NeedsRescheduling);
        appointment.CancellationReason.Should().Be("Doctor schedule change");
    }

    [Fact]
    public void Reschedule_WhenNeedsRescheduling_ShouldUpdateDatesAndResetStatusToScheduled()
    {
        var appointment = new Appointment(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new DateTimeRange(DateTime.UtcNow.AddHours(1), DateTime.UtcNow.AddHours(2)),
            "Checkup");

        appointment.MarkNeedsRescheduling("Doctor schedule change");

        var newRange = new DateTimeRange(DateTime.UtcNow.AddDays(2), DateTime.UtcNow.AddDays(2).AddHours(1));

        appointment.Reschedule(newRange);

        appointment.Status.Should().Be(AppointmentStatus.Scheduled);
        appointment.AppointmentStartUtc.Should().Be(newRange.StartUtc);
        appointment.AppointmentEndUtc.Should().Be(newRange.EndUtc);
        appointment.CancellationReason.Should().BeNull();
    }

    [Fact]
    public void Constructor_WhenTimeRangeIsNull_ShouldThrowAppointmentTimeRangeRequiredException()
    {
        var act = () => new Appointment(
            Guid.NewGuid(),
            Guid.NewGuid(),
            null!,
            "Checkup");

        act.Should().Throw<AppointmentTimeRangeRequiredException>();
    }

    [Fact]
    public void Reschedule_WhenNewTimeRangeIsNull_ShouldThrowAppointmentTimeRangeRequiredException()
    {
        var appointment = new Appointment(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new DateTimeRange(DateTime.UtcNow.AddHours(1), DateTime.UtcNow.AddHours(2)),
            "Checkup");

        var act = () => appointment.Reschedule(null!);

        act.Should().Throw<AppointmentTimeRangeRequiredException>();
    }
}
