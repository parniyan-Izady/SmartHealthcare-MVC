namespace SmartHealthcare.Application.Common.Exceptions;

public class AppointmentNotFoundException : NotFoundException
{
    public AppointmentNotFoundException(Guid id)
        : base("Appointment", id)
    {
    }
}
