using FluentValidation.TestHelper;
using SmartHealthcare.Application.Features.Auth.Commands.RegisterUser;
using SmartHealthcare.Domain.Enums;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.Auth.Commands.RegisterUser;

public class RegisterUserCommandValidatorTests
{
    private readonly RegisterUserCommandValidator _validator = new();

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Validate_WhenFirstNameIsEmpty_ShouldHaveValidationError(string? firstName)
    {
        var command = new RegisterUserCommand(firstName!, "Doe", "user@example.com", "Password123", UserRole.Patient);
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.FirstName);
    }

    [Fact]
    public void Validate_WhenEmailIsInvalid_ShouldHaveValidationError()
    {
        var command = new RegisterUserCommand("John", "Doe", "invalid-email", "Password123", UserRole.Patient);
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void Validate_WhenPasswordIsTooShort_ShouldHaveValidationError()
    {
        var command = new RegisterUserCommand("John", "Doe", "user@example.com", "short", UserRole.Patient);
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void Validate_WhenRoleIsSuperAdmin_ShouldHaveValidationError()
    {
        var command = new RegisterUserCommand("John", "Doe", "user@example.com", "Password123", UserRole.SuperAdmin);
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Role)
              .WithErrorMessage("Cannot create a SuperAdmin account through registration.");
    }

    [Fact]
    public void Validate_WhenPatientFieldsAreMissing_ShouldHaveValidationErrors()
    {
        var command = new RegisterUserCommand("John", "Doe", "user@example.com", "Password123", UserRole.Patient);
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.PhoneNumber);
        result.ShouldHaveValidationErrorFor(x => x.NationalCode);
        result.ShouldHaveValidationErrorFor(x => x.DateOfBirth);
        result.ShouldHaveValidationErrorFor(x => x.Gender);
    }

    [Fact]
    public void Validate_WhenCommandIsValid_ShouldNotHaveAnyErrors()
    {
        var command = new RegisterUserCommand(
            "John",
            "Doe",
            "user@example.com",
            "Password123",
            UserRole.Patient,
            "+989121234567",
            "1234567890",
            new DateTime(1995, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            Gender.Male);
        var result = _validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
