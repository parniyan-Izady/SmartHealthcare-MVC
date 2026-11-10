using SmartHealthcare.Domain.Common;

namespace SmartHealthcare.Domain.Events.Patients;

public sealed record PatientMedicalInfoUpdatedEvent(
    Guid PatientId,
    string? MedicalInsuranceNumber,
    string? BloodGroup) : BaseDomainEvent;
