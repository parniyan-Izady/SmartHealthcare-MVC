using FluentValidation.TestHelper;
using SmartHealthcare.Application.Features.Appointments.Commands.CancelAppointment;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.Appointments.Commands.CancelAppointment;

public class CancelAppointmentCommandValidatorTests
{
    private readonly CancelAppointmentCommandValidator _validator = new();

    [Fact]
    public void Validate_WhenIdIsEmpty_ShouldHaveValidationError()
    {
        var command = new CancelAppointmentCommand(Guid.Empty, "Valid reason");
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Validate_WhenReasonIsNullOrWhitespace_ShouldHaveValidationError(string? reason)
    {
        var command = new CancelAppointmentCommand(Guid.NewGuid(), reason!);
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Reason);
    }

    [Fact]
    public void Validate_WhenReasonExceeds250Characters_ShouldHaveValidationError()
    {
        var longReason = new string('a', 251);
        var command = new CancelAppointmentCommand(Guid.NewGuid(), longReason);
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Reason);
    }

    [Fact]
    public void Validate_WhenCommandIsValid_ShouldNotHaveAnyErrors()
    {
        var command = new CancelAppointmentCommand(Guid.NewGuid(), "Patient is feeling sick");
        var result = _validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
