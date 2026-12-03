namespace SmartHealthcare.Domain.Exceptions;

public class AppointmentAlreadyCompletedException : DomainException
{
    public Guid AppointmentId { get; }

    public AppointmentAlreadyCompletedException(Guid appointmentId)
        : base($"Appointment with ID ({appointmentId}) has already been completed and cannot be modified.")
    {
        AppointmentId = appointmentId;
    }
}
