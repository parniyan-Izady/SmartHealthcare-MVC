namespace SmartHealthcare.Domain.Exceptions;

public class DoctorScheduleSlotRequiredException : DomainException
{
    public DoctorScheduleSlotRequiredException(string message = "Time slot is required for doctor schedule.")
        : base(message) { }
}
