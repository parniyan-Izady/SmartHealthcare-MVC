using SmartHealthcare.Domain.Common;

namespace SmartHealthcare.Domain.Events.Doctors;

public sealed record DoctorTimeOffScheduledEvent(
    Guid DoctorId,
    DateTime DateUtc,
    string? Reason) : BaseDomainEvent;
