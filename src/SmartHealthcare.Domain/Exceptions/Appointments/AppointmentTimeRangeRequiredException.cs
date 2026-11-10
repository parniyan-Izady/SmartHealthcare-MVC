namespace SmartHealthcare.Domain.Exceptions;

public class AppointmentTimeRangeRequiredException : DomainException
{
    public AppointmentTimeRangeRequiredException()
        : base("Appointment time range cannot be null.") { }

    public AppointmentTimeRangeRequiredException(string message)
        : base(message) { }
}
