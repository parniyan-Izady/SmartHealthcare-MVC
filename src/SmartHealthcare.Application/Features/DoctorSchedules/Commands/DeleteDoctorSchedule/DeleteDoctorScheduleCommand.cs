using SmartHealthcare.Application.Common.CQRS;

namespace SmartHealthcare.Application.Features.DoctorSchedules.Commands.DeleteDoctorSchedule;

public record DeleteDoctorScheduleCommand(Guid DoctorId, DayOfWeek DayOfWeek) : ICommand<bool>;
