namespace SmartHealthcare.Application.Common.Exceptions;

public class DoctorNotFoundException : NotFoundException
{
    public DoctorNotFoundException(Guid doctorId)
        : base("Doctor", doctorId)
    {
    }
}
