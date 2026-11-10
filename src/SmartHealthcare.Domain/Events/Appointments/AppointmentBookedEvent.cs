using SmartHealthcare.Domain.Common;

namespace SmartHealthcare.Domain.Events.Appointments;

public sealed record AppointmentBookedEvent(
    Guid AppointmentId,
    Guid PatientId,
    Guid DoctorId,
    DateTime StartUtc,
    DateTime EndUtc,
    string? Reason) : BaseDomainEvent;
