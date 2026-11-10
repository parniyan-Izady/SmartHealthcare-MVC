using SmartHealthcare.Domain.Common;

namespace SmartHealthcare.Domain.Events.Doctors;

public sealed record DoctorScheduleUpdatedEvent(
    Guid DoctorId,
    DayOfWeek DayOfWeek,
    TimeSpan StartTime,
    TimeSpan EndTime,
    DateTime EffectiveFromUtc,
    DateTime? EffectiveToUtc) : BaseDomainEvent;
