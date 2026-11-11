using FluentValidation;

namespace SmartHealthcare.Application.Features.Staff.Queries.GetStaffMemberById;

public class GetStaffMemberByIdQueryValidator : AbstractValidator<GetStaffMemberByIdQuery>
{
    public GetStaffMemberByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Staff member ID is required.")
            .NotEqual(Guid.Empty).WithMessage("Staff member ID cannot be empty.");
    }
}
