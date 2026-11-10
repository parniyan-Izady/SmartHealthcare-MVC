namespace SmartHealthcare.Domain.Exceptions;

public class DoctorOnTimeOffException : DomainException
{
    public Guid DoctorId { get; }
    public DateTime DateUtc { get; }

    public DoctorOnTimeOffException()
        : base("Doctor is on time off on the requested date.") { }

    public DoctorOnTimeOffException(Guid doctorId, DateTime dateUtc)
        : base($"Doctor ({doctorId}) is on time off on ({dateUtc:yyyy-MM-dd}).")
    {
        DoctorId = doctorId;
        DateUtc = dateUtc;
    }

    public DoctorOnTimeOffException(string message)
        : base(message) { }
}
