namespace SmartHealthcare.Application.Common.Exceptions;

public class DoctorNotFoundException : NotFoundException
{
    public Guid DoctorId => (Guid)Key;

    public DoctorNotFoundException(Guid doctorId)
        : base("Doctor", doctorId) { }
}
