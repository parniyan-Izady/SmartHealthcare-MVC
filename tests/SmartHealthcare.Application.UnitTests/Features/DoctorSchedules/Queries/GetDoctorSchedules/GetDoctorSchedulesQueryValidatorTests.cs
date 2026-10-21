using FluentValidation.TestHelper;
using SmartHealthcare.Application.Features.DoctorSchedules.Queries.GetDoctorSchedules;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.DoctorSchedules.Queries.GetDoctorSchedules;

public class GetDoctorSchedulesQueryValidatorTests
{
    private readonly GetDoctorSchedulesQueryValidator _validator = new();

    [Fact]
    public void Validate_WhenDoctorIdIsEmpty_ShouldHaveValidationError()
    {
        // Arrange
        var query = new GetDoctorSchedulesQuery(Guid.Empty);

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DoctorId)
              .WithErrorMessage("Doctor ID is required.");
    }

    [Fact]
    public void Validate_WhenDoctorIdIsValid_ShouldNotHaveAnyErrors()
    {
        // Arrange
        var query = new GetDoctorSchedulesQuery(Guid.NewGuid());

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}
