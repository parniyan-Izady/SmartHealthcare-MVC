using SmartHealthcare.Domain.Common;

namespace SmartHealthcare.Domain.Events.Doctors;

public sealed record DoctorScheduleRemovedEvent(
    Guid DoctorId,
    DayOfWeek DayOfWeek) : BaseDomainEvent;
