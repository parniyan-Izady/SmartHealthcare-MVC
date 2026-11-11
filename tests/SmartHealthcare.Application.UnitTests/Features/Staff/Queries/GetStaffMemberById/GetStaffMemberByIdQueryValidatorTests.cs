using FluentValidation.TestHelper;
using SmartHealthcare.Application.Features.Staff.Queries.GetStaffMemberById;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.Staff.Queries.GetStaffMemberById;

public class GetStaffMemberByIdQueryValidatorTests
{
    private readonly GetStaffMemberByIdQueryValidator _validator = new();

    [Fact]
    public void Validate_WhenIdIsEmptyGuid_ShouldHaveValidationError()
    {
        var query = new GetStaffMemberByIdQuery(Guid.Empty);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void Validate_WhenIdIsValid_ShouldNotHaveAnyErrors()
    {
        var query = new GetStaffMemberByIdQuery(Guid.NewGuid());

        var result = _validator.TestValidate(query);

        result.ShouldNotHaveAnyValidationErrors();
    }
}
