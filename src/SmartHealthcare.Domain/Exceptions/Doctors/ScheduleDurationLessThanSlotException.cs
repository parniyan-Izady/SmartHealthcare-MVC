namespace SmartHealthcare.Domain.Exceptions;

public class ScheduleDurationLessThanSlotException : DomainException
{
    public ScheduleDurationLessThanSlotException()
        : base("Total schedule duration cannot be less than slot duration.") { }

    public ScheduleDurationLessThanSlotException(TimeSpan totalDuration, int slotDurationMinutes)
        : base($"Total schedule duration ({totalDuration.TotalMinutes} minutes) cannot be less than slot duration ({slotDurationMinutes} minutes).") { }

    public ScheduleDurationLessThanSlotException(string message)
        : base(message) { }
}
