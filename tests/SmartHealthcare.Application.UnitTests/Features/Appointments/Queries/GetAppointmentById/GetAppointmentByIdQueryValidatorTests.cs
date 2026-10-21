using FluentValidation.TestHelper;
using SmartHealthcare.Application.Features.Appointments.Queries.GetAppointmentById;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.Appointments.Queries.GetAppointmentById;

public class GetAppointmentByIdQueryValidatorTests
{
    private readonly GetAppointmentByIdQueryValidator _validator = new();

    [Fact]
    public void Validate_WhenIdIsEmpty_ShouldHaveValidationError()
    {
        var query = new GetAppointmentByIdQuery(Guid.Empty);
        var result = _validator.TestValidate(query);
        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void Validate_WhenIdIsValid_ShouldNotHaveAnyErrors()
    {
        var query = new GetAppointmentByIdQuery(Guid.NewGuid());
        var result = _validator.TestValidate(query);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
