using FluentValidation;

namespace SmartHealthcare.Application.Features.DoctorSchedules.Queries.GetDoctorTimeOffs;

public class GetDoctorTimeOffsQueryValidator : AbstractValidator<GetDoctorTimeOffsQuery>
{
    public GetDoctorTimeOffsQueryValidator()
    {
        RuleFor(x => x.DoctorId)
            .NotEmpty().WithMessage("Doctor ID is required.");
    }
}
