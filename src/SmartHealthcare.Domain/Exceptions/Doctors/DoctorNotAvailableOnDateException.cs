namespace SmartHealthcare.Domain.Exceptions;

public class DoctorNotAvailableOnDateException : DomainException
{
    public Guid DoctorId { get; }
    public DayOfWeek DayOfWeek { get; }
    public DateTime DateUtc { get; }

    public DoctorNotAvailableOnDateException()
        : base("Doctor does not have an active working schedule on the requested date.") { }

    public DoctorNotAvailableOnDateException(Guid doctorId, DayOfWeek dayOfWeek, DateTime dateUtc)
        : base($"Doctor ({doctorId}) does not have an active working schedule on {dayOfWeek} ({dateUtc:yyyy-MM-dd}).")
    {
        DoctorId = doctorId;
        DayOfWeek = dayOfWeek;
        DateUtc = dateUtc;
    }

    public DoctorNotAvailableOnDateException(string message)
        : base(message) { }
}
