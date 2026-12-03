namespace SmartHealthcare.Domain.Exceptions;

public class DoctorScheduleOverlapException : DomainException
{
    public DayOfWeek DayOfWeek { get; }
    public TimeSpan StartTime { get; }
    public TimeSpan EndTime { get; }
    public DateTime EffectiveFrom { get; }
    public DateTime? EffectiveTo { get; }

    public DoctorScheduleOverlapException(DayOfWeek dayOfWeek, TimeSpan startTime, TimeSpan endTime, DateTime effectiveFrom, DateTime? effectiveTo)
        : base($"Schedule conflict detected on {dayOfWeek} between {startTime:hh\\:mm} and {endTime:hh\\:mm} within the date range {effectiveFrom:yyyy-MM-dd} to {(effectiveTo.HasValue ? effectiveTo.Value.ToString("yyyy-MM-dd") : "indefinite")}.")
    {
        DayOfWeek = dayOfWeek;
        StartTime = startTime;
        EndTime = endTime;
        EffectiveFrom = effectiveFrom;
        EffectiveTo = effectiveTo;
    }
}
