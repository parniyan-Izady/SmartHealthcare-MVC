using FluentValidation.TestHelper;
using SmartHealthcare.Application.Features.Appointments.Commands.BookAppointment;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.Appointments.Commands.BookAppointment;

public class BookAppointmentCommandValidatorTests
{
    private readonly BookAppointmentCommandValidator _validator = new();

    [Fact]
    public void Validate_WhenPatientIdIsEmpty_ShouldHaveValidationError()
    {
        var command = new BookAppointmentCommand(
            Guid.Empty,
            Guid.NewGuid(),
            DateTime.UtcNow.AddHours(2),
            DateTime.UtcNow.AddHours(3),
            "Checkup");

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.PatientId);
    }

    [Fact]
    public void Validate_WhenStartTimeIsInThePast_ShouldHaveValidationError()
    {
        var command = new BookAppointmentCommand(
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddMinutes(-10),
            DateTime.UtcNow.AddHours(1),
            "Checkup");

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.StartTimeUtc)
              .WithErrorMessage("Start time must be in the future.");
    }

    [Fact]
    public void Validate_WhenEndTimeIsBeforeStartTime_ShouldHaveValidationError()
    {
        var startTime = DateTime.UtcNow.AddHours(2);
        var endTime = startTime.AddHours(-1);

        var command = new BookAppointmentCommand(
            Guid.NewGuid(),
            Guid.NewGuid(),
            startTime,
            endTime,
            "Checkup");

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.EndTimeUtc)
              .WithErrorMessage("End time must be after start time.");
    }

    [Fact]
    public void Validate_WhenCommandIsValid_ShouldNotHaveAnyValidationErrors()
    {
        var startTime = DateTime.UtcNow.AddHours(2);
        var endTime = startTime.AddHours(1);

        var command = new BookAppointmentCommand(
            Guid.NewGuid(),
            Guid.NewGuid(),
            startTime,
            endTime,
            "Routine checkup");

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}
