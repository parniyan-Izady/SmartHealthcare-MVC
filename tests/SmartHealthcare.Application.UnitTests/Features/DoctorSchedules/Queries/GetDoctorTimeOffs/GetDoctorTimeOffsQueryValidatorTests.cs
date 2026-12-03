using FluentValidation.TestHelper;
using SmartHealthcare.Application.Features.DoctorSchedules.Queries.GetDoctorTimeOffs;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.DoctorSchedules.Queries.GetDoctorTimeOffs;

public class GetDoctorTimeOffsQueryValidatorTests
{
    private readonly GetDoctorTimeOffsQueryValidator _validator = new();

    [Fact]
    public void Validate_WhenDoctorIdIsEmpty_ShouldHaveValidationError()
    {
        var query = new GetDoctorTimeOffsQuery(Guid.Empty);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.DoctorId)
              .WithErrorMessage("Doctor ID is required.");
    }

    [Fact]
    public void Validate_WhenDoctorIdIsValid_ShouldNotHaveAnyErrors()
    {
        var query = new GetDoctorTimeOffsQuery(Guid.NewGuid());

        var result = _validator.TestValidate(query);

        result.ShouldNotHaveAnyValidationErrors();
    }
}
