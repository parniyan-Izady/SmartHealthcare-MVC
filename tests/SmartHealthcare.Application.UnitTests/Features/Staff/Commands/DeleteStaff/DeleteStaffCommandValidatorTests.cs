using FluentValidation.TestHelper;
using SmartHealthcare.Application.Features.Staff.Commands.DeleteStaff;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.Staff.Commands.DeleteStaff;

public class DeleteStaffCommandValidatorTests
{
    private readonly DeleteStaffCommandValidator _validator = new();

    [Fact]
    public void Validate_WhenIdIsEmpty_ShouldHaveValidationError()
    {
        var command = new DeleteStaffCommand(Guid.Empty);
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void Validate_WhenIdIsValid_ShouldNotHaveAnyErrors()
    {
        var command = new DeleteStaffCommand(Guid.NewGuid());
        var result = _validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
