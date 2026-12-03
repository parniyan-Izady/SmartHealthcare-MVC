namespace SmartHealthcare.Domain.Exceptions;

public class InvalidDoctorScheduleDurationException : DomainException
{
    public TimeSpan StartTime { get; }
    public TimeSpan EndTime { get; }

    public InvalidDoctorScheduleDurationException(TimeSpan startTime, TimeSpan endTime)
        : base($"Schedule end time ({endTime}) must be after start time ({startTime}).")
    {
        StartTime = startTime;
        EndTime = endTime;
    }
}
