using FluentValidation;

namespace SmartHealthcare.Application.Features.DoctorSchedules.Commands.SetDoctorTimeOff;

public class SetDoctorTimeOffCommandValidator : AbstractValidator<SetDoctorTimeOffCommand>
{
    public SetDoctorTimeOffCommandValidator()
    {
        RuleFor(x => x.DoctorId)
            .NotEmpty().WithMessage("Doctor ID is required.");

        RuleFor(x => x.DateUtc)
            .NotEmpty().WithMessage("Date is required.");

        RuleFor(x => x.Reason)
            .MaximumLength(250).WithMessage("Reason cannot exceed 250 characters.");
    }
}
