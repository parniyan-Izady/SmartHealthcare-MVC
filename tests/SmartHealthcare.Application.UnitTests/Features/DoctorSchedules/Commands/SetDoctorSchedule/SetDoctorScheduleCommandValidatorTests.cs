using FluentValidation.TestHelper;
using SmartHealthcare.Application.Features.DoctorSchedules.Commands.SetDoctorSchedule;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.DoctorSchedules.Commands.SetDoctorSchedule;

public class SetDoctorScheduleCommandValidatorTests
{
    private readonly SetDoctorScheduleCommandValidator _validator = new();

    [Fact]
    public void Validate_WhenDoctorIdIsEmpty_ShouldHaveValidationError()
    {
        // Arrange
        var command = new SetDoctorScheduleCommand(
            Guid.Empty,
            DayOfWeek.Monday,
            new TimeSpan(9, 0, 0),
            new TimeSpan(13, 0, 0),
            20);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DoctorId);
    }

    [Theory]
    [InlineData(4)]
    [InlineData(481)]
    [InlineData(0)]
    public void Validate_WhenSlotDurationIsOutOfRange_ShouldHaveValidationError(int invalidDuration)
    {
        // Arrange
        var command = new SetDoctorScheduleCommand(
            Guid.NewGuid(),
            DayOfWeek.Monday,
            new TimeSpan(9, 0, 0),
            new TimeSpan(13, 0, 0),
            invalidDuration);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.SlotDurationMinutes);
    }

    [Fact]
    public void Validate_WhenEndTimeIsNotAfterStartTime_ShouldHaveValidationError()
    {
        // Arrange
        var command = new SetDoctorScheduleCommand(
            Guid.NewGuid(),
            DayOfWeek.Monday,
            new TimeSpan(14, 0, 0),
            new TimeSpan(10, 0, 0),
            20);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x)
              .WithErrorMessage("End time must be after start time.");
    }

    [Fact]
    public void Validate_WhenTimeRangeIsShorterThanSlotDuration_ShouldHaveValidationError()
    {
        // Arrange: بازه 15 دقیقه، ولی اسلات 30 دقیقه
        var command = new SetDoctorScheduleCommand(
            Guid.NewGuid(),
            DayOfWeek.Monday,
            new TimeSpan(9, 0, 0),
            new TimeSpan(9, 15, 0),
            30);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x)
              .WithErrorMessage("The time range must be at least as long as one slot duration.");
    }

    [Fact]
    public void Validate_WhenCommandIsValid_ShouldNotHaveAnyErrors()
    {
        // Arrange
        var command = new SetDoctorScheduleCommand(
            Guid.NewGuid(),
            DayOfWeek.Monday,
            new TimeSpan(9, 0, 0),
            new TimeSpan(13, 0, 0),
            20);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}
