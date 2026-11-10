namespace SmartHealthcare.Domain.Exceptions;

public class DoctorNotAvailableAtTimeException : DomainException
{
    public Guid DoctorId { get; }
    public TimeSpan StartTime { get; }
    public TimeSpan EndTime { get; }
    public TimeSpan WorkingStartTime { get; }
    public TimeSpan WorkingEndTime { get; }
    public DateTime DateUtc { get; }

    public DoctorNotAvailableAtTimeException()
        : base("Doctor is not available at the requested time.") { }

    public DoctorNotAvailableAtTimeException(
        Guid doctorId,
        TimeSpan startTime,
        TimeSpan endTime,
        TimeSpan workingStartTime,
        TimeSpan workingEndTime,
        DateTime dateUtc)
        : base($"Doctor ({doctorId}) is not available at {startTime:hh\\:mm} - {endTime:hh\\:mm} on {dateUtc:yyyy-MM-dd}. Doctor working hours are {workingStartTime:hh\\:mm} - {workingEndTime:hh\\:mm}.")
    {
        DoctorId = doctorId;
        StartTime = startTime;
        EndTime = endTime;
        WorkingStartTime = workingStartTime;
        WorkingEndTime = workingEndTime;
        DateUtc = dateUtc;
    }

    public DoctorNotAvailableAtTimeException(string message)
        : base(message) { }
}
