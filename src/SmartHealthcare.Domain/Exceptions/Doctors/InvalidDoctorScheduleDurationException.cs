namespace SmartHealthcare.Domain.Exceptions;

public class InvalidDoctorScheduleDurationException : DomainException
{
    public InvalidDoctorScheduleDurationException(TimeSpan startTime, TimeSpan endTime)
        : base($"Schedule end time ({endTime}) must be after start time ({startTime}).")
    {
    }
}
