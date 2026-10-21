using FluentValidation.TestHelper;
using SmartHealthcare.Application.Features.Doctors.Queries.SearchDoctorsBySpecialty;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.Doctors.Queries.SearchDoctorsBySpecialty;

public class SearchDoctorsBySpecialtyQueryValidatorTests
{
    private readonly SearchDoctorsBySpecialtyQueryValidator _validator = new();

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Validate_WhenSpecialtyIsEmpty_ShouldHaveValidationError(string? specialty)
    {
        var query = new SearchDoctorsBySpecialtyQuery(specialty!);
        var result = _validator.TestValidate(query);
        result.ShouldHaveValidationErrorFor(x => x.Specialty);
    }

    [Fact]
    public void Validate_WhenSpecialtyIsTooShort_ShouldHaveValidationError()
    {
        var query = new SearchDoctorsBySpecialtyQuery("A");
        var result = _validator.TestValidate(query);
        result.ShouldHaveValidationErrorFor(x => x.Specialty);
    }

    [Fact]
    public void Validate_WhenSpecialtyIsValid_ShouldNotHaveAnyErrors()
    {
        var query = new SearchDoctorsBySpecialtyQuery("Neurology");
        var result = _validator.TestValidate(query);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
