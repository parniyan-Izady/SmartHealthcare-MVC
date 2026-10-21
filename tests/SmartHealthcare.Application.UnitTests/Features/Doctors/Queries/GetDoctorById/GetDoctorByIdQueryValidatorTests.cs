using FluentValidation.TestHelper;
using SmartHealthcare.Application.Features.Doctors.Queries.GetDoctorById;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.Doctors.Queries.GetDoctorById;

public class GetDoctorByIdQueryValidatorTests
{
    private readonly GetDoctorByIdQueryValidator _validator = new();

    [Fact]
    public void Validate_WhenIdIsEmpty_ShouldHaveValidationError()
    {
        var query = new GetDoctorByIdQuery(Guid.Empty);
        var result = _validator.TestValidate(query);
        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void Validate_WhenIdIsValid_ShouldNotHaveAnyErrors()
    {
        var query = new GetDoctorByIdQuery(Guid.NewGuid());
        var result = _validator.TestValidate(query);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
