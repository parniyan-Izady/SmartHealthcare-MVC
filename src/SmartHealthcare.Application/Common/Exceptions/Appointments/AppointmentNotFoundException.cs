namespace SmartHealthcare.Application.Common.Exceptions;

public class AppointmentNotFoundException : NotFoundException
{
    public Guid AppointmentId => (Guid)Key;

    public AppointmentNotFoundException(Guid id)
        : base("Appointment", id) { }
}
