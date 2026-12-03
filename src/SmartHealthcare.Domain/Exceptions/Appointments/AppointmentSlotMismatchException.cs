namespace SmartHealthcare.Domain.Exceptions;

public class AppointmentSlotMismatchException : DomainException
{
    public DateTime StartUtc { get; }
    public int SlotDurationMinutes { get; }

    public AppointmentSlotMismatchException(DateTime startUtc, int slotDurationMinutes)
        : base($"Appointment start time ({startUtc:HH:mm}) must align with doctor's slot intervals ({slotDurationMinutes} minutes).")
    {
        StartUtc = startUtc;
        SlotDurationMinutes = slotDurationMinutes;
    }
}
