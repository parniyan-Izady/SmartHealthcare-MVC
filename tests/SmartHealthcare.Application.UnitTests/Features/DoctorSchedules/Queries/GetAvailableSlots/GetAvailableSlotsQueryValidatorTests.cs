using FluentValidation.TestHelper;
using SmartHealthcare.Application.Features.DoctorSchedules.Queries.GetAvailableSlots;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.DoctorSchedules.Queries.GetAvailableSlots;

public class GetAvailableSlotsQueryValidatorTests
{
    private readonly GetAvailableSlotsQueryValidator _validator = new();

    [Fact]
    public void Validate_WhenDoctorIdIsEmpty_ShouldHaveValidationError()
    {
        // Arrange
        var query = new GetAvailableSlotsQuery(Guid.Empty, DateTime.UtcNow.Date);

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DoctorId)
              .WithErrorMessage("Doctor ID is required.");
    }

    [Fact]
    public void Validate_WhenDateIsEmpty_ShouldHaveValidationError()
    {
        // Arrange
        var query = new GetAvailableSlotsQuery(Guid.NewGuid(), default);

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Date)
              .WithErrorMessage("Date is required.");
    }

    [Fact]
    public void Validate_WhenQueryIsValid_ShouldNotHaveAnyErrors()
    {
        // Arrange
        var query = new GetAvailableSlotsQuery(Guid.NewGuid(), DateTime.UtcNow.Date);

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}
