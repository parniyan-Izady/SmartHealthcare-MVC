using FluentValidation.TestHelper;
using SmartHealthcare.Application.Features.Appointments.Queries.GetPagedAppointments;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.Appointments.Queries.GetPagedAppointments;

public class GetPagedAppointmentsQueryValidatorTests
{
    private readonly GetPagedAppointmentsQueryValidator _validator = new();

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validate_WhenPageIsLessThanOne_ShouldHaveValidationError(int page)
    {
        var query = new GetPagedAppointmentsQuery(Page: page);
        var result = _validator.TestValidate(query);
        result.ShouldHaveValidationErrorFor(x => x.Page);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void Validate_WhenPageSizeIsOutOfRange_ShouldHaveValidationError(int pageSize)
    {
        var query = new GetPagedAppointmentsQuery(PageSize: pageSize);
        var result = _validator.TestValidate(query);
        result.ShouldHaveValidationErrorFor(x => x.PageSize);
    }

    [Theory]
    [InlineData("invalid")]
    [InlineData("ascending")]
    public void Validate_WhenSortOrderIsInvalid_ShouldHaveValidationError(string sortOrder)
    {
        var query = new GetPagedAppointmentsQuery(SortOrder: sortOrder);
        var result = _validator.TestValidate(query);
        result.ShouldHaveValidationErrorFor(x => x.SortOrder);
    }

    [Fact]
    public void Validate_WhenToDateIsBeforeFromDate_ShouldHaveValidationError()
    {
        var fromDate = DateTime.UtcNow.AddDays(5);
        var toDate = DateTime.UtcNow.AddDays(2);
        var query = new GetPagedAppointmentsQuery(FromDateUtc: fromDate, ToDateUtc: toDate);
        var result = _validator.TestValidate(query);
        result.ShouldHaveValidationErrorFor(x => x.ToDateUtc);
    }

    [Fact]
    public void Validate_WhenQueryIsValid_ShouldNotHaveAnyErrors()
    {
        var query = new GetPagedAppointmentsQuery(
            DoctorId: Guid.NewGuid(),
            PatientId: Guid.NewGuid(),
            Status: "Scheduled",
            FromDateUtc: DateTime.UtcNow,
            ToDateUtc: DateTime.UtcNow.AddDays(7),
            Page: 1,
            PageSize: 20,
            SortOrder: "asc");

        var result = _validator.TestValidate(query);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
