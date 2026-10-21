using SmartHealthcare.Domain.Common;
using SmartHealthcare.Domain.Exceptions;

namespace SmartHealthcare.Domain.ValueObjects;

public sealed class TimeSlot : ValueObject
{
    public TimeSpan StartTime { get; }
    public TimeSpan EndTime { get; }
    public int SlotDurationMinutes { get; }

    private TimeSlot()
    {
        StartTime = TimeSpan.FromHours(9);
        EndTime = TimeSpan.FromHours(17);
        SlotDurationMinutes = 30;
    }

    public TimeSlot(TimeSpan startTime, TimeSpan endTime, int slotDurationMinutes)
    {
        if (endTime <= startTime)
        {
            throw new InvalidDoctorScheduleDurationException(startTime, endTime);
        }

        if (slotDurationMinutes <= 0 || slotDurationMinutes > 480)
        {
            throw new InvalidSlotDurationException(slotDurationMinutes);
        }

        var totalDuration = endTime - startTime;
        if (totalDuration.TotalMinutes < slotDurationMinutes)
        {
            throw new ScheduleDurationLessThanSlotException(totalDuration, slotDurationMinutes);
        }

        StartTime = startTime;
        EndTime = endTime;
        SlotDurationMinutes = slotDurationMinutes;
    }

    public TimeSpan TotalDuration => EndTime - StartTime;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return StartTime;
        yield return EndTime;
        yield return SlotDurationMinutes;
    }

    public override string ToString() => $"{StartTime:hh\\:mm} - {EndTime:hh\\:mm} ({SlotDurationMinutes}m)";
}
