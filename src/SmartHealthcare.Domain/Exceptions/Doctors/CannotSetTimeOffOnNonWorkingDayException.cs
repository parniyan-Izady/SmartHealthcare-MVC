namespace SmartHealthcare.Domain.Exceptions;

public class CannotSetTimeOffOnNonWorkingDayException : DomainException
{
    public DayOfWeek DayOfWeek { get; }
    public DateTime Date { get; }

    public CannotSetTimeOffOnNonWorkingDayException(DayOfWeek dayOfWeek, DateTime date)
        : base($"Cannot set time-off for {date:yyyy-MM-dd} because the doctor does not have an active working schedule on {dayOfWeek}.")
    {
        DayOfWeek = dayOfWeek;
        Date = date;
    }
}
