using FluentValidation.TestHelper;
using SmartHealthcare.Application.Features.Staff.Commands.ResetStaffPassword;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.Staff.Commands.ResetStaffPassword;

public class ResetStaffPasswordCommandValidatorTests
{
    private readonly ResetStaffPasswordCommandValidator _validator = new();

    [Fact]
    public void Validate_WhenIdIsEmpty_ShouldHaveValidationError()
    {
        var command = new ResetStaffPasswordCommand(Guid.Empty, "ValidPass123!");

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Id)
              .WithErrorMessage("Staff member ID is required.");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Validate_WhenPasswordIsEmpty_ShouldHaveValidationError(string? password)
    {
        var command = new ResetStaffPasswordCommand(Guid.NewGuid(), password!);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.NewPassword);
    }

    [Theory]
    [InlineData("1")]
    [InlineData("12345")]
    public void Validate_WhenPasswordIsShorterThan6Characters_ShouldHaveValidationError(string shortPassword)
    {
        var command = new ResetStaffPasswordCommand(Guid.NewGuid(), shortPassword);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.NewPassword)
              .WithErrorMessage("Password must be at least 6 characters long.");
    }

    [Fact]
    public void Validate_WhenCommandIsValid_ShouldNotHaveAnyValidationErrors()
    {
        var command = new ResetStaffPasswordCommand(Guid.NewGuid(), "StrongPassword123!");

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}
