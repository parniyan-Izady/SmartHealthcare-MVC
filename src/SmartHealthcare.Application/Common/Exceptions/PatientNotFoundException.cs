namespace SmartHealthcare.Application.Common.Exceptions;

public class PatientNotFoundException : NotFoundException
{
    public PatientNotFoundException(Guid patientId)
        : base("Patient", patientId)
    {
    }
}
