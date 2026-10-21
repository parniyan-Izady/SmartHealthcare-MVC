using FluentValidation.TestHelper;
using SmartHealthcare.Application.Features.Patients.Queries.GetPatientById;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.Patients.Queries.GetPatientById;

public class GetPatientByIdQueryValidatorTests
{
    private readonly GetPatientByIdQueryValidator _validator = new();

    [Fact]
    public void Validate_WhenIdIsEmpty_ShouldHaveValidationError()
    {
        var query = new GetPatientByIdQuery(Guid.Empty);
        var result = _validator.TestValidate(query);
        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void Validate_WhenIdIsValid_ShouldNotHaveAnyErrors()
    {
        var query = new GetPatientByIdQuery(Guid.NewGuid());
        var result = _validator.TestValidate(query);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
