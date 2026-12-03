namespace SmartHealthcare.Domain.Exceptions;

public class InvalidAppointmentDurationException : DomainException
{
    public DateTime? StartUtc { get; }
    public DateTime? EndUtc { get; }

    public InvalidAppointmentDurationException(DateTime startUtc, DateTime endUtc)
        : base($"Invalid appointment duration: start time ({startUtc:u}) must be earlier than end time ({endUtc:u}).")
    {
        StartUtc = startUtc;
        EndUtc = endUtc;
    }

    public InvalidAppointmentDurationException(string message = "Appointment end time must be after the start time.")
        : base(message) { }
}
