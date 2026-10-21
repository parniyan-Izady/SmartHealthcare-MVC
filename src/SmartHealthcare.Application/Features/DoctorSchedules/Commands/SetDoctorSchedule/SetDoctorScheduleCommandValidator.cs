using FluentValidation;

namespace SmartHealthcare.Application.Features.DoctorSchedules.Commands.SetDoctorSchedule;

public class SetDoctorScheduleCommandValidator : AbstractValidator<SetDoctorScheduleCommand>
{
    public SetDoctorScheduleCommandValidator()
    {
        RuleFor(x => x.DoctorId).NotEmpty();
        RuleFor(x => x.SlotDurationMinutes).InclusiveBetween(5, 480);
        RuleFor(x => x).Must(x => x.EndTime > x.StartTime)
            .WithMessage("End time must be after start time.");
        RuleFor(x => x).Must(x =>
        {
            var totalMinutes = (x.EndTime - x.StartTime).TotalMinutes;
            return totalMinutes >= x.SlotDurationMinutes;
        }).WithMessage("The time range must be at least as long as one slot duration.");
    }
}
