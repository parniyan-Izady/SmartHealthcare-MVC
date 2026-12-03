namespace SmartHealthcare.Domain.Exceptions;

public class DoctorOnTimeOffException : DomainException
{
    public Guid DoctorId { get; }
    public DateTime DateUtc { get; }

    public DoctorOnTimeOffException(Guid doctorId, DateTime dateUtc)
        : base($"Doctor ({doctorId}) is on time off on ({dateUtc:yyyy-MM-dd}).")
    {
        DoctorId = doctorId;
        DateUtc = dateUtc;
    }
}
