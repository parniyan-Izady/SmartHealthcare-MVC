namespace SmartHealthcare.Domain.Exceptions;

public class ScheduleDurationLessThanSlotException : DomainException
{
    public TimeSpan TotalDuration { get; }
    public int SlotDurationMinutes { get; }

    public ScheduleDurationLessThanSlotException(TimeSpan totalDuration, int slotDurationMinutes)
        : base($"Total schedule duration ({totalDuration.TotalMinutes} minutes) cannot be less than slot duration ({slotDurationMinutes} minutes).")
    {
        TotalDuration = totalDuration;
        SlotDurationMinutes = slotDurationMinutes;
    }
}
