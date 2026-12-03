namespace SmartHealthcare.Domain.Exceptions;

public class AppointmentCancellationReasonRequiredException : DomainException
{
    public AppointmentCancellationReasonRequiredException(string message = "A valid cancellation reason must be provided when cancelling an appointment.")
        : base(message) { }
}
