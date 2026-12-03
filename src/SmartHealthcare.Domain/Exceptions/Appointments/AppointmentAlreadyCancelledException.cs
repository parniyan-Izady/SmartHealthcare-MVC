namespace SmartHealthcare.Domain.Exceptions;

public class AppointmentAlreadyCancelledException : DomainException
{
    public Guid AppointmentId { get; }

    public AppointmentAlreadyCancelledException(Guid appointmentId)
        : base($"Appointment with ID ({appointmentId}) is already cancelled.")
    {
        AppointmentId = appointmentId;
    }
}
