using SmartHealthcare.Domain.Common;

namespace SmartHealthcare.Domain.Events.Patients;

public sealed record PatientContactInfoUpdatedEvent(
    Guid PatientId,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber) : BaseDomainEvent;
