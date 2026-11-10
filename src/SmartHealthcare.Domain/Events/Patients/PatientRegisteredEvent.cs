using SmartHealthcare.Domain.Common;

namespace SmartHealthcare.Domain.Events.Patients;

public sealed record PatientRegisteredEvent(
    Guid PatientId,
    Guid IdentityUserId,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    string NationalCode) : BaseDomainEvent;
