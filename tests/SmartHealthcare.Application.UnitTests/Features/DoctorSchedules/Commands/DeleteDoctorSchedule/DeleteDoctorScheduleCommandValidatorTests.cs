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
        var command = new DeleteDoctorScheduleCommand(Guid.Empty, Guid.NewGuid());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.DoctorId)
              .WithErrorMessage("Doctor ID is required.");
    }

    [Fact]
    public void Validate_WhenScheduleIdIsEmpty_ShouldHaveValidationError()
    {
        var command = new DeleteDoctorScheduleCommand(Guid.NewGuid(), Guid.Empty);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.ScheduleId)
              .WithErrorMessage("Schedule ID is required.");
    }

    [Fact]
    public void Validate_WhenCommandIsValid_ShouldNotHaveAnyErrors()
    {
        var command = new DeleteDoctorScheduleCommand(Guid.NewGuid(), Guid.NewGuid());

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}
