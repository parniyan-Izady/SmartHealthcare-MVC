namespace SmartHealthcare.Domain.Exceptions;

public class InvalidDoctorScheduleDurationException : DomainException
{
    public InvalidDoctorScheduleDurationException()
        : base("Schedule end time must be after start time.") { }

    public InvalidDoctorScheduleDurationException(TimeSpan startTime, TimeSpan endTime)
        : base($"Schedule end time ({endTime}) must be after start time ({startTime}).") { }

    public InvalidDoctorScheduleDurationException(string message)
        : base(message) { }
}
