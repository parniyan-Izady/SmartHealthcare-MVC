using FluentValidation.TestHelper;
using SmartHealthcare.Application.Features.Doctors.Commands.CreateDoctor;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.Doctors.Commands.CreateDoctor;

public class CreateDoctorCommandValidatorTests
{
    private readonly CreateDoctorCommandValidator _validator = new();

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Validate_WhenFirstNameIsEmpty_ShouldHaveValidationError(string? firstName)
    {
        var command = new CreateDoctorCommand(firstName!, "Doe", "doc@example.com", "+123", "P@ssword123", "MED-1", "Cardio", 100m, "Address");
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.FirstName);
    }

    [Fact]
    public void Validate_WhenEmailIsInvalid_ShouldHaveValidationError()
    {
        var command = new CreateDoctorCommand("John", "Doe", "not-an-email", "+123", "P@ssword123", "MED-1", "Cardio", 100m, "Address");
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Theory]
    [InlineData("short")]
    [InlineData("")]
    [InlineData(null)]
    public void Validate_WhenPasswordIsTooShort_ShouldHaveValidationError(string? password)
    {
        var command = new CreateDoctorCommand("John", "Doe", "doc@example.com", "+123", password!, "MED-1", "Cardio", 100m, "Address");
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void Validate_WhenConsultationFeeIsNegative_ShouldHaveValidationError()
    {
        var command = new CreateDoctorCommand("John", "Doe", "doc@example.com", "+123", "P@ssword123", "MED-1", "Cardio", -10m, "Address");
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.ConsultationFee);
    }

    [Theory]
    [InlineData("")]
    [InlineData("123")]
    [InlineData(null)]
    public void Validate_WhenPhoneNumberIsInvalid_ShouldHaveValidationError(string? phone)
    {
        var command = new CreateDoctorCommand("John", "Doe", "doc@example.com", phone!, "P@ssword123", "MED-1", "Cardio", 100m, "Address");
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.PhoneNumber);
    }

    [Fact]
    public void Validate_WhenCommandIsValid_ShouldNotHaveAnyErrors()
    {
        var command = new CreateDoctorCommand("John", "Doe", "doc@example.com", "+123456789", "P@ssword123", "MED-12345", "Cardiology", 150m, "Clinic 101");
        var result = _validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
