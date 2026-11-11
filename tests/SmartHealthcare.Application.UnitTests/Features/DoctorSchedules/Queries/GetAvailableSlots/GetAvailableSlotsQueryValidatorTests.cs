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
        var query = new GetAvailableSlotsQuery(Guid.Empty, DateOnly.FromDateTime(DateTime.UtcNow));

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.DoctorId)
              .WithErrorMessage("Doctor ID is required.");
    }

    [Fact]
    public void Validate_WhenDateIsEmpty_ShouldHaveValidationError()
    {
        var query = new GetAvailableSlotsQuery(Guid.NewGuid(), default);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.Date)
              .WithErrorMessage("Date is required.");
    }

    [Fact]
    public void Validate_WhenQueryIsValid_ShouldNotHaveAnyErrors()
    {
        var query = new GetAvailableSlotsQuery(Guid.NewGuid(), DateOnly.FromDateTime(DateTime.UtcNow));

        var result = _validator.TestValidate(query);

        result.ShouldNotHaveAnyValidationErrors();
    }
}
