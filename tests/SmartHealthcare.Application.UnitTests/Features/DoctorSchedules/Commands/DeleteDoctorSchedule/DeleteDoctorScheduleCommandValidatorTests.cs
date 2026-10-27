using FluentValidation.TestHelper;
using SmartHealthcare.Application.Features.DoctorSchedules.Commands.DeleteDoctorSchedule;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.DoctorSchedules.Commands.DeleteDoctorSchedule;

public class DeleteDoctorScheduleCommandValidatorTests
{
    private readonly DeleteDoctorScheduleCommandValidator _validator = new();

    [Fact]
    public void Validate_WhenDoctorIdIsEmpty_ShouldHaveValidationError()
    {
        var command = new DeleteDoctorScheduleCommand(Guid.Empty, DayOfWeek.Saturday);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.DoctorId)
              .WithErrorMessage("Doctor ID is required.");
    }

    [Fact]
    public void Validate_WhenDayOfWeekIsInvalidEnum_ShouldHaveValidationError()
    {
        var command = new DeleteDoctorScheduleCommand(Guid.NewGuid(), (DayOfWeek)99);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.DayOfWeek)
              .WithErrorMessage("A valid day of week must be selected.");
    }

    [Fact]
    public void Validate_WhenCommandIsValid_ShouldNotHaveAnyErrors()
    {
        var command = new DeleteDoctorScheduleCommand(Guid.NewGuid(), DayOfWeek.Monday);

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}
