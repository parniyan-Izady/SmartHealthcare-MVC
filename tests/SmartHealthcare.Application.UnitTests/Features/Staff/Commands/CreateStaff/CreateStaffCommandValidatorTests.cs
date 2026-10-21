using FluentValidation.TestHelper;
using SmartHealthcare.Application.Features.Staff.Commands.CreateStaff;
using SmartHealthcare.Domain.Enums;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.Staff.Commands.CreateStaff;

public class CreateStaffCommandValidatorTests
{
    private readonly CreateStaffCommandValidator _validator = new();

    [Theory]
    [InlineData("")]
    [InlineData("not-an-email")]
    [InlineData("test@")]
    public void Validate_WhenEmailIsInvalid_ShouldHaveValidationError(string invalidEmail)
    {
        // Arrange: (Email, PhoneNumber, Password, Role)
        var command = new CreateStaffCommand(invalidEmail, "+12345678901", "Password123!", UserRole.Doctor);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Theory]
    [InlineData("")]
    [InlineData("123")]
    [InlineData("abc")]
    [InlineData("+9812")] // کمتر از 10 رقم
    public void Validate_WhenPhoneIsInvalid_ShouldHaveValidationError(string invalidPhone)
    {
        // Arrange
        var command = new CreateStaffCommand("valid@test.com", invalidPhone, "Password123!", UserRole.Doctor);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.PhoneNumber);
    }

    [Fact]
    public void Validate_WhenRoleIsSuperAdmin_ShouldHaveValidationError()
    {
        // Arrange: قانون مهم: اکانت SuperAdmin از پنل ساخته نمی‌شود
        var command = new CreateStaffCommand("admin@test.com", "+12345678901", "Password123!", UserRole.SuperAdmin);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Role)
              .WithErrorMessage("SuperAdmin accounts can only be provisioned directly via the database.");
    }

    [Fact]
    public void Validate_WhenDataIsValid_ShouldNotHaveAnyValidationErrors()
    {
        // Arrange: (Email, PhoneNumber, Password, Role)
        var command = new CreateStaffCommand("doctor@test.com", "+12345678901", "SecurePassword123!", UserRole.Doctor);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}
