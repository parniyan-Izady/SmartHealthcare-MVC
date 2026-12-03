namespace SmartHealthcare.Domain.Exceptions;

public class AppointmentTimeRangeRequiredException : DomainException
{
    public AppointmentTimeRangeRequiredException(string message = "Appointment time range cannot be null.")
        : base(message) { }
}
