namespace SmartHealthcare.Domain.Exceptions;

public class AppointmentSlotMismatchException : DomainException
{
    public AppointmentSlotMismatchException()
        : base("Appointment start time must align with doctor's slot intervals.") { }

    public AppointmentSlotMismatchException(DateTime startUtc, int slotDurationMinutes)
        : base($"Appointment start time ({startUtc:HH:mm}) must align with doctor's slot intervals ({slotDurationMinutes} minutes).") { }

    public AppointmentSlotMismatchException(string message)
        : base(message) { }
}
