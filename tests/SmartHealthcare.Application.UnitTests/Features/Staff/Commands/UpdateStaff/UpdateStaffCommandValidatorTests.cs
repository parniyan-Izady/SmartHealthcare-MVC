using FluentValidation.TestHelper;
using SmartHealthcare.Application.Features.Staff.Commands.UpdateStaff;
using SmartHealthcare.Domain.Enums;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.Staff.Commands.UpdateStaff;

public class UpdateStaffCommandValidatorTests
{
    private readonly UpdateStaffCommandValidator _validator = new();

    [Fact]
    public void Validate_WhenIdIsEmpty_ShouldHaveValidationError()
    {
        var command = new UpdateStaffCommand(Guid.Empty, "staff@example.com", "+1234567890", UserRole.Receptionist);
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void Validate_WhenEmailIsInvalid_ShouldHaveValidationError()
    {
        var command = new UpdateStaffCommand(Guid.NewGuid(), "invalid-email", "+1234567890", UserRole.Receptionist);
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Theory]
    [InlineData("123")]
    [InlineData("abc-phone")]
    public void Validate_WhenPhoneIsInvalid_ShouldHaveValidationError(string invalidPhone)
    {
        var command = new UpdateStaffCommand(Guid.NewGuid(), "staff@example.com", invalidPhone, UserRole.Receptionist);
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.PhoneNumber);
    }

    [Fact]
    public void Validate_WhenRoleIsSuperAdmin_ShouldHaveValidationError()
    {
        var command = new UpdateStaffCommand(Guid.NewGuid(), "staff@example.com", "+1234567890", UserRole.SuperAdmin);
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Role)
              .WithErrorMessage("SuperAdmin accounts cannot be assigned via the management panel.");
    }

    [Fact]
    public void Validate_WhenCommandIsValid_ShouldNotHaveAnyErrors()
    {
        var command = new UpdateStaffCommand(Guid.NewGuid(), "staff@example.com", "+1234567890", UserRole.Receptionist);
        var result = _validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
