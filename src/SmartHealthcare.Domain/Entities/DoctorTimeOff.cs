using SmartHealthcare.Domain.Common;

namespace SmartHealthcare.Domain.Entities;

public class DoctorTimeOff : BaseEntity
{
    public Guid DoctorId { get; private set; }
    public Doctor Doctor { get; private set; } = default!;

    public DateTime DateUtc { get; private set; }

    public string? Reason { get; private set; }

    private DoctorTimeOff() { }

    public DoctorTimeOff(Guid doctorId, DateTime dateUtc, string? reason = null)
    {
        DoctorId = doctorId;
        DateUtc = dateUtc.Date;
        Reason = reason;
    }

    public void UpdateReason(string? reason)
    {
        Reason = reason;
        MarkUpdated();
    }
}
