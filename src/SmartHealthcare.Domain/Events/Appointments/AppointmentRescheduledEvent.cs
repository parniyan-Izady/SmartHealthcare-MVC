using SmartHealthcare.Domain.Common;

namespace SmartHealthcare.Domain.Events.Appointments;

public sealed record AppointmentRescheduledEvent(
    Guid AppointmentId,
    Guid PatientId,
    Guid DoctorId,
    DateTime OldStartUtc,
    DateTime OldEndUtc,
    DateTime NewStartUtc,
    DateTime NewEndUtc) : BaseDomainEvent;
