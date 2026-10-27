namespace SmartHealthcare.Domain.Exceptions;

public class AppointmentSlotAlignmentException : DomainException
{
    public AppointmentSlotAlignmentException(DateTime startUtc, int slotDurationMinutes)
        : base($"Appointment start time ({startUtc:HH:mm}) must align with doctor's slot intervals ({slotDurationMinutes} minutes).") { }
}
