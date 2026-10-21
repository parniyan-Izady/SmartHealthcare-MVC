using FluentValidation.TestHelper;
using SmartHealthcare.Application.Features.Appointments.Commands.MarkNoShow;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.Appointments.Commands.MarkNoShow;

public class MarkNoShowCommandValidatorTests
{
    private readonly MarkNoShowCommandValidator _validator = new();

    [Fact]
    public void Validate_WhenIdIsEmpty_ShouldHaveValidationError()
    {
        var command = new MarkNoShowCommand(Guid.Empty);
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void Validate_WhenIdIsValid_ShouldNotHaveAnyErrors()
    {
        var command = new MarkNoShowCommand(Guid.NewGuid());
        var result = _validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
