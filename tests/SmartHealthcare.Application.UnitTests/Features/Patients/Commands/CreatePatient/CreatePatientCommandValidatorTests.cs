using FluentValidation.TestHelper;
using SmartHealthcare.Application.Features.Patients.Commands.CreatePatient;
using SmartHealthcare.Domain.Enums;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.Patients.Commands.CreatePatient;

public class CreatePatientCommandValidatorTests
{
    private readonly CreatePatientCommandValidator _validator = new();

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Validate_WhenFirstNameIsEmpty_ShouldHaveValidationError(string? firstName)
    {
        var command = new CreatePatientCommand(
            firstName!, "Doe", "patient@example.com", "P@ssword123", "1234567890", 
            new DateTime(1990, 1, 1), Gender.Male, "+12345678901", null, null);

        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.FirstName);
    }

    [Theory]
    [InlineData("123")]
    [InlineData("12345678901")]
    [InlineData("")]
    public void Validate_WhenNationalCodeIsNot10Digits_ShouldHaveValidationError(string nationalCode)
    {
        var command = new CreatePatientCommand(
            "John", "Doe", "patient@example.com", "P@ssword123", nationalCode, 
            new DateTime(1990, 1, 1), Gender.Male, "+12345678901", null, null);

        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.NationalCode);
    }

    [Fact]
    public void Validate_WhenCommandIsValid_ShouldNotHaveAnyErrors()
    {
        var command = new CreatePatientCommand(
            "John", "Doe", "patient@example.com", "P@ssword123", "1234567890", 
            new DateTime(1990, 1, 1), Gender.Male, "+12345678901", null, null);

        var result = _validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
