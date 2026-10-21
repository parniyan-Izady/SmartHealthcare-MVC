using FluentValidation.TestHelper;
using SmartHealthcare.Application.Features.Staff.Commands.ToggleStaffStatus;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.Staff.Commands.ToggleStaffStatus;

public class ToggleStaffStatusCommandValidatorTests
{
    private readonly ToggleStaffStatusCommandValidator _validator = new();

    [Fact]
    public void Validate_WhenIdIsEmpty_ShouldHaveValidationError()
    {
        var command = new ToggleStaffStatusCommand(Guid.Empty);
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void Validate_WhenIdIsValid_ShouldNotHaveAnyErrors()
    {
        var command = new ToggleStaffStatusCommand(Guid.NewGuid());
        var result = _validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
