namespace SmartHealthcare.Domain.Exceptions;

public class DoctorScheduleSlotRequiredException : DomainException
{
    public DoctorScheduleSlotRequiredException()
        : base("Time slot is required for doctor schedule.")
    {
    }
}
