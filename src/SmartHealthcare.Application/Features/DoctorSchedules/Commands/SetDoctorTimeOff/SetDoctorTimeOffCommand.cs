using SmartHealthcare.Application.Common.CQRS;

namespace SmartHealthcare.Application.Features.DoctorSchedules.Commands.SetDoctorTimeOff;

public record SetDoctorTimeOffCommand(
    Guid DoctorId,
    DateTime DateUtc,
    string? Reason = null
) : ICommand<Guid>;
