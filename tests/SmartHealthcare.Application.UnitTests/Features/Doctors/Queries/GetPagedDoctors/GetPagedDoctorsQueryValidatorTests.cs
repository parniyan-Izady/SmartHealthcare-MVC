using FluentValidation.TestHelper;
using SmartHealthcare.Application.Features.Doctors.Queries.GetPagedDoctors;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.Doctors.Queries.GetPagedDoctors;

public class GetPagedDoctorsQueryValidatorTests
{
    private readonly GetPagedDoctorsQueryValidator _validator = new();

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Validate_WhenPageIsLessThanOne_ShouldHaveValidationError(int page)
    {
        var query = new GetPagedDoctorsQuery(Page: page);
        var result = _validator.TestValidate(query);
        result.ShouldHaveValidationErrorFor(x => x.Page);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void Validate_WhenPageSizeIsOutOfRange_ShouldHaveValidationError(int pageSize)
    {
        var query = new GetPagedDoctorsQuery(PageSize: pageSize);
        var result = _validator.TestValidate(query);
        result.ShouldHaveValidationErrorFor(x => x.PageSize);
    }

    [Fact]
    public void Validate_WhenSortByIsInvalidColumn_ShouldHaveValidationError()
    {
        var query = new GetPagedDoctorsQuery(SortBy: "InvalidColumn");
        var result = _validator.TestValidate(query);
        result.ShouldHaveValidationErrorFor(x => x.SortBy);
    }

    [Fact]
    public void Validate_WhenSortOrderIsInvalid_ShouldHaveValidationError()
    {
        var query = new GetPagedDoctorsQuery(SortOrder: "unknown");
        var result = _validator.TestValidate(query);
        result.ShouldHaveValidationErrorFor(x => x.SortOrder);
    }

    [Fact]
    public void Validate_WhenQueryIsValid_ShouldNotHaveAnyErrors()
    {
        var query = new GetPagedDoctorsQuery(
            Specialty: "Cardiology",
            SearchTerm: "Smith",
            IsActive: true,
            Page: 1,
            PageSize: 15,
            SortBy: "LastName",
            SortOrder: "asc");

        var result = _validator.TestValidate(query);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
