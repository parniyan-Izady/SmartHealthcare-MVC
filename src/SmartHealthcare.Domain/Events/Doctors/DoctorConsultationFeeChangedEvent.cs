using SmartHealthcare.Domain.Common;

namespace SmartHealthcare.Domain.Events.Doctors;

public sealed record DoctorConsultationFeeChangedEvent(
    Guid DoctorId,
    decimal OldAmount,
    decimal NewAmount,
    string Currency) : BaseDomainEvent;
