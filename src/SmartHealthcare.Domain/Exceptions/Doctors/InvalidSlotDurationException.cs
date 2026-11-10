namespace SmartHealthcare.Domain.Exceptions;

public class InvalidSlotDurationException : DomainException
{
    public InvalidSlotDurationException()
        : base("Slot duration is invalid. It must be between 1 and 480 minutes.") { }

    public InvalidSlotDurationException(int durationMinutes)
        : base($"Slot duration ({durationMinutes} minutes) is invalid. It must be between 1 and 480 minutes.") { }

    public InvalidSlotDurationException(string message)
        : base(message) { }
}
