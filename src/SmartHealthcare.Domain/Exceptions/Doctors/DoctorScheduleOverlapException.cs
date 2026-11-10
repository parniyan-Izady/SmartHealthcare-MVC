namespace SmartHealthcare.Domain.Exceptions;

public class DoctorScheduleOverlapException : DomainException
{
    public DoctorScheduleOverlapException()
        : base("Schedule conflict detected with an existing doctor schedule.") { }

    public DoctorScheduleOverlapException(DayOfWeek dayOfWeek, TimeSpan startTime, TimeSpan endTime, DateTime effectiveFrom, DateTime? effectiveTo)
        : base($"Schedule conflict detected on {dayOfWeek} between {startTime:hh\\:mm} and {endTime:hh\\:mm} within the date range {effectiveFrom:yyyy-MM-dd} to {(effectiveTo.HasValue ? effectiveTo.Value.ToString("yyyy-MM-dd") : "indefinite")}.") { }

    public DoctorScheduleOverlapException(string message)
        : base(message) { }
}
