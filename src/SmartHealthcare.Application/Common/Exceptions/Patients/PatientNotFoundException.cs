namespace SmartHealthcare.Application.Common.Exceptions;

public class PatientNotFoundException : NotFoundException
{
    public Guid PatientId => (Guid)Key;

    public PatientNotFoundException(Guid patientId)
        : base("Patient", patientId) { }
}
