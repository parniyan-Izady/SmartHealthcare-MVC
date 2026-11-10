using SmartHealthcare.Domain.Common;

namespace SmartHealthcare.Domain.Events.Appointments;

public sealed record AppointmentCompletedEvent(
    Guid AppointmentId,
    Guid PatientId,
    Guid DoctorId) : BaseDomainEvent;
