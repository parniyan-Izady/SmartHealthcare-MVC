namespace SmartHealthcare.Domain.Exceptions;

public class InvalidSlotDurationException : DomainException
{
    public int DurationMinutes { get; }

    public InvalidSlotDurationException(int durationMinutes)
        : base($"Slot duration ({durationMinutes} minutes) is invalid. It must be between 1 and 480 minutes.")
    {
        DurationMinutes = durationMinutes;
    }
}
