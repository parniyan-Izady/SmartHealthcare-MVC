using FluentValidation;

namespace SmartHealthcare.Application.Features.DoctorSchedules.Queries.GetDoctorSchedules;

public class GetDoctorSchedulesQueryValidator : AbstractValidator<GetDoctorSchedulesQuery>
{
    public GetDoctorSchedulesQueryValidator()
    {
        RuleFor(x => x.DoctorId)
            .NotEmpty().WithMessage("Doctor ID is required.");
    }
}
