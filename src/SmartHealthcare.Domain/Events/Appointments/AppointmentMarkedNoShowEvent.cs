using SmartHealthcare.Domain.Common;

namespace SmartHealthcare.Domain.Events.Appointments;

public sealed record AppointmentMarkedNoShowEvent(
    Guid AppointmentId,
    Guid PatientId,
    Guid DoctorId) : BaseDomainEvent;
