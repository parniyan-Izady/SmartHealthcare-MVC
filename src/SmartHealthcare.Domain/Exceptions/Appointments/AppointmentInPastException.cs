namespace SmartHealthcare.Domain.Exceptions;

public class AppointmentInPastException : DomainException
{
    public DateTime RequestedTimeUtc { get; }

    public AppointmentInPastException(DateTime requestedTimeUtc)
        : base($"Cannot schedule an appointment in the past. Requested time was ({requestedTimeUtc:u}).")
    {
        RequestedTimeUtc = requestedTimeUtc;
    }
}
