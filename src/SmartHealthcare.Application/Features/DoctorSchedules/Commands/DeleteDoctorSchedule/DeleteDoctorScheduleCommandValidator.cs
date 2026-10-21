using FluentValidation;

namespace SmartHealthcare.Application.Features.DoctorSchedules.Commands.DeleteDoctorSchedule;

public class DeleteDoctorScheduleCommandValidator : AbstractValidator<DeleteDoctorScheduleCommand>
{
    public DeleteDoctorScheduleCommandValidator()
    {
        RuleFor(x => x.DoctorId)
            .NotEmpty().WithMessage("Doctor ID is required.");

        RuleFor(x => x.DayOfWeek)
            .IsInEnum().WithMessage("A valid day of week must be selected.");
    }
}
