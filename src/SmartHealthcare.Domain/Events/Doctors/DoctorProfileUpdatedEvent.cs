using SmartHealthcare.Domain.Common;

namespace SmartHealthcare.Domain.Events.Doctors;

public sealed record DoctorProfileUpdatedEvent(
    Guid DoctorId,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber) : BaseDomainEvent;
