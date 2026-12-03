namespace SmartHealthcare.Domain.Exceptions;

public class DoctorScheduleConflictException : DomainException
{
    public Guid DoctorId { get; }
    public DateTime StartUtc { get; }
    public DateTime EndUtc { get; }

    public DoctorScheduleConflictException(Guid doctorId, DateTime startUtc, DateTime endUtc)
        : base($"Doctor ({doctorId}) is not available between ({startUtc:u}) and ({endUtc:u}).")
    {
        DoctorId = doctorId;
        StartUtc = startUtc;
        EndUtc = endUtc;
    }
}
