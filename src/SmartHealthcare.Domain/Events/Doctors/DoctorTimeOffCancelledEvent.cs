using SmartHealthcare.Domain.Common;

namespace SmartHealthcare.Domain.Events.Doctors;

public sealed record DoctorTimeOffCancelledEvent(
    Guid DoctorId,
    DateTime DateUtc) : BaseDomainEvent;
