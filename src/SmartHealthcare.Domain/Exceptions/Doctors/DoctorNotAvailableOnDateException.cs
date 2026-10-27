namespace SmartHealthcare.Domain.Exceptions;

public class DoctorNotAvailableOnDateException : DomainException
{
    public Guid DoctorId { get; }
    public DayOfWeek DayOfWeek { get; }
    public DateTime DateUtc { get; }

    public DoctorNotAvailableOnDateException(Guid doctorId, DayOfWeek dayOfWeek, DateTime dateUtc)
        : base($"Doctor ({doctorId}) does not have an active working schedule on {dayOfWeek} ({dateUtc:yyyy-MM-dd}).")
    {
        DoctorId = doctorId;
        DayOfWeek = dayOfWeek;
        DateUtc = dateUtc;
    }
}
