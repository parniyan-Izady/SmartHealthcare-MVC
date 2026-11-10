using SmartHealthcare.Domain.Common;

namespace SmartHealthcare.Domain.Events.Appointments;

public sealed record AppointmentMarkedNeedsReschedulingEvent(
    Guid AppointmentId,
    Guid PatientId,
    Guid DoctorId,
    string? Reason) : BaseDomainEvent;
