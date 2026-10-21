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
        // Arrange
        var command = new BookAppointmentCommand(
            Guid.Empty,
            Guid.NewGuid(),
            DateTime.UtcNow.AddHours(2),
            DateTime.UtcNow.AddHours(3),
            "Checkup");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.PatientId);
    }

    [Fact]
    public void Validate_WhenStartTimeIsInThePast_ShouldHaveValidationError()
    {
        // Arrange (تاریخ شروع برای ۱۰ دقیقه قبل باشد)
        var command = new BookAppointmentCommand(
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddMinutes(-10),
            DateTime.UtcNow.AddHours(1),
            "Checkup");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.StartTimeUtc)
              .WithErrorMessage("Start time must be in the future.");
    }

    [Fact]
    public void Validate_WhenEndTimeIsBeforeStartTime_ShouldHaveValidationError()
    {
        // Arrange (پایان قبل از شروع باشد)
        var startTime = DateTime.UtcNow.AddHours(2);
        var endTime = startTime.AddHours(-1);

        var command = new BookAppointmentCommand(
            Guid.NewGuid(),
            Guid.NewGuid(),
            startTime,
            endTime,
            "Checkup");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.EndTimeUtc)
              .WithErrorMessage("End time must be after start time.");
    }

    [Fact]
    public void Validate_WhenCommandIsValid_ShouldNotHaveAnyValidationErrors()
    {
        // Arrange
        var startTime = DateTime.UtcNow.AddHours(2);
        var endTime = startTime.AddHours(1);

        var command = new BookAppointmentCommand(
            Guid.NewGuid(),
            Guid.NewGuid(),
            startTime,
            endTime,
            "Routine checkup");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}
