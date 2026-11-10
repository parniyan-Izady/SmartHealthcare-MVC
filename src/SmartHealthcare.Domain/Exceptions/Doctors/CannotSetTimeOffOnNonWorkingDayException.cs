namespace SmartHealthcare.Domain.Exceptions;

public class CannotSetTimeOffOnNonWorkingDayException : DomainException
{
    public CannotSetTimeOffOnNonWorkingDayException()
        : base("Cannot set time-off on a non-working day.") { }

    public CannotSetTimeOffOnNonWorkingDayException(DayOfWeek dayOfWeek, DateTime date)
        : base($"Cannot set time-off for {date:yyyy-MM-dd} because the doctor does not have an active working schedule on {dayOfWeek}.") { }

    public CannotSetTimeOffOnNonWorkingDayException(string message)
        : base(message) { }
}
