using SmartHealthcare.Domain.Common;
using SmartHealthcare.Domain.Enums;
using SmartHealthcare.Domain.Exceptions;
using SmartHealthcare.Domain.ValueObjects;

namespace SmartHealthcare.Domain.Entities;

public class Appointment : BaseEntity, IAggregateRoot
{
    public Guid PatientId { get; private set; }
    public Patient Patient { get; private set; } = default!;
    
    public Guid DoctorId { get; private set; }
    public Doctor Doctor { get; private set; } = default!;

    public DateTime AppointmentStartUtc { get; private set; }
    public DateTime AppointmentEndUtc { get; private set; }
    public DateTimeRange TimeRange => new(AppointmentStartUtc, AppointmentEndUtc);
    public AppointmentStatus Status { get; private set; } = AppointmentStatus.Scheduled;
    public string? ReasonForVisit { get; private set; }
    public string? CancellationReason { get; private set; }

    private Appointment() { }

    public Appointment(Guid patientId, Guid doctorId, DateTimeRange timeRange, string? reason)
    {
        if (timeRange is null)
        {
            throw new AppointmentTimeRangeRequiredException();
        }

        PatientId = patientId;
        DoctorId = doctorId;
        AppointmentStartUtc = timeRange.StartUtc;
        AppointmentEndUtc = timeRange.EndUtc;
        ReasonForVisit = reason;
        Status = AppointmentStatus.Scheduled;
    }


    public void Cancel(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new AppointmentCancellationReasonRequiredException();
        }

        if (Status == AppointmentStatus.Cancelled)
        {
            throw new AppointmentAlreadyCancelledException(Id);
        }

        if (Status == AppointmentStatus.Completed)
        {
            throw new AppointmentAlreadyCompletedException(Id);
        }

        Status = AppointmentStatus.Cancelled;
        CancellationReason = reason;
        MarkUpdated();
    }

    public void Complete()
    {
        if (Status == AppointmentStatus.Cancelled)
        {
            throw new AppointmentAlreadyCancelledException(Id);
        }

        if (Status == AppointmentStatus.Completed)
        {
            throw new AppointmentAlreadyCompletedException(Id);
        }

        Status = AppointmentStatus.Completed;
        MarkUpdated();
    }

    public void MarkNoShow()
    {
        if (Status == AppointmentStatus.Cancelled)
        {
            throw new AppointmentAlreadyCancelledException(Id);
        }

        if (Status == AppointmentStatus.Completed)
        {
            throw new AppointmentAlreadyCompletedException(Id);
        }

        Status = AppointmentStatus.NoShow;
        MarkUpdated();
    }

    public void MarkNeedsRescheduling(string? reason = null)
    {
        if (Status == AppointmentStatus.Cancelled || Status == AppointmentStatus.Completed)
        {
            return;
        }

        Status = AppointmentStatus.NeedsRescheduling;
        if (!string.IsNullOrWhiteSpace(reason))
        {
            CancellationReason = reason;
        }
        MarkUpdated();
    }

    public void Reschedule(DateTimeRange newTimeRange)
    {
        if (newTimeRange is null)
        {
            throw new AppointmentTimeRangeRequiredException();
        }

        if (Status == AppointmentStatus.Cancelled)
        {
            throw new AppointmentAlreadyCancelledException(Id);
        }

        if (Status == AppointmentStatus.Completed)
        {
            throw new AppointmentAlreadyCompletedException(Id);
        }

        AppointmentStartUtc = newTimeRange.StartUtc;
        AppointmentEndUtc = newTimeRange.EndUtc;
        Status = AppointmentStatus.Scheduled;
        CancellationReason = null;
        MarkUpdated();
    }
}
