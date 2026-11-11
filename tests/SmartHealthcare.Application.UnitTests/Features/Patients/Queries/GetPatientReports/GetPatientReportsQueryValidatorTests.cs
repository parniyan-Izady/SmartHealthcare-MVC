using FluentValidation.TestHelper;
using SmartHealthcare.Application.Features.Patients.Queries.GetPatientReports;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.Patients.Queries.GetPatientReports;

public class GetPatientReportsQueryValidatorTests
{
    private readonly GetPatientReportsQueryValidator _validator = new();

    [Fact]
    public void Validate_WhenDoctorIdIsEmptyGuid_ShouldHaveValidationError()
    {
        var query = new GetPatientReportsQuery("John", Guid.Empty);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.DoctorId!.Value);
    }

    [Fact]
    public void Validate_WhenDoctorIdIsNull_ShouldNotHaveAnyErrors()
    {
        var query = new GetPatientReportsQuery("John", null);

        var result = _validator.TestValidate(query);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WhenDoctorIdIsValid_ShouldNotHaveAnyErrors()
    {
        var query = new GetPatientReportsQuery("John", Guid.NewGuid());

        var result = _validator.TestValidate(query);

        result.ShouldNotHaveAnyValidationErrors();
    }
}
