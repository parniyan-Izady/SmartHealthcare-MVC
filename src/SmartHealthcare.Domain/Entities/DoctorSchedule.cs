using SmartHealthcare.Domain.Common;
using SmartHealthcare.Domain.Exceptions;
using SmartHealthcare.Domain.ValueObjects;

namespace SmartHealthcare.Domain.Entities;

public class DoctorSchedule : BaseEntity
{
    public Guid DoctorId { get; private set; }
    public Doctor Doctor { get; private set; } = default!;

    public DayOfWeek DayOfWeek { get; private set; }

    public TimeSpan StartTime { get; private set; }

    public TimeSpan EndTime { get; private set; }

    public int SlotDurationMinutes { get; private set; }

    public TimeSlot Slot => new(StartTime, EndTime, SlotDurationMinutes);

    public bool IsActive { get; private set; } = true;
    public DateTime EffectiveFromUtc { get; private set; } = DateTime.MinValue;
    public DateTime? EffectiveToUtc { get; private set; }

    private DoctorSchedule() { }

    public DoctorSchedule(
        Guid doctorId,
        DayOfWeek dayOfWeek,
        TimeSlot slot,
        DateTime effectiveFromUtc,
        DateTime? effectiveToUtc = null)
    {
        if (slot is null) throw new DoctorScheduleSlotRequiredException();

        if (effectiveToUtc.HasValue && effectiveFromUtc.Date > effectiveToUtc.Value.Date)
        {
            throw new InvalidDoctorScheduleDateRangeException(effectiveFromUtc.Date, effectiveToUtc.Value.Date);
        }

        DoctorId = doctorId;
        DayOfWeek = dayOfWeek;
        StartTime = slot.StartTime;
        EndTime = slot.EndTime;
        SlotDurationMinutes = slot.SlotDurationMinutes;
        EffectiveFromUtc = effectiveFromUtc.Date;
        EffectiveToUtc = effectiveToUtc?.Date;
        IsActive = true;
    }

    public DoctorSchedule(Guid doctorId, DayOfWeek dayOfWeek, TimeSlot slot)
        : this(doctorId, dayOfWeek, slot, DateTime.MinValue, null)
    {
    }

    public void Update(TimeSlot slot, DateTime? effectiveFromUtc = null, DateTime? effectiveToUtc = null)
    {
        if (slot is null) throw new DoctorScheduleSlotRequiredException();

        var from = effectiveFromUtc?.Date ?? EffectiveFromUtc;
        var to = effectiveToUtc?.Date;

        if (to.HasValue && from > to.Value)
        {
            throw new InvalidDoctorScheduleDateRangeException(from, to.Value);
        }

        StartTime = slot.StartTime;
        EndTime = slot.EndTime;
        SlotDurationMinutes = slot.SlotDurationMinutes;
        if (effectiveFromUtc.HasValue)
        {
            EffectiveFromUtc = effectiveFromUtc.Value.Date;
        }
        EffectiveToUtc = to;
        MarkUpdated();
    }

    public void Deactivate(DateTime? expirationDateUtc = null)
    {
        if (expirationDateUtc.HasValue)
        {
            EffectiveToUtc = expirationDateUtc.Value.Date;
            if (expirationDateUtc.Value.Date <= DateTime.UtcNow.Date)
            {
                IsActive = false;
            }
        }
        else
        {
            IsActive = false;
            EffectiveToUtc = DateTime.UtcNow.Date;
        }
        MarkUpdated();
    }

    public void Activate()
    {
        IsActive = true;
        EffectiveToUtc = null;
        MarkUpdated();
    }

    public bool OverlapsWith(
        DayOfWeek dayOfWeek,
        TimeSpan startTime,
        TimeSpan endTime,
        DateTime effectiveFromUtc,
        DateTime? effectiveToUtc)
    {
        if (DayOfWeek != dayOfWeek || !IsActive || IsDeleted)
        {
            return false;
        }

        var thisEnd = EffectiveToUtc ?? DateTime.MaxValue;
        var otherEnd = effectiveToUtc ?? DateTime.MaxValue;

        var datesOverlap = effectiveFromUtc.Date <= thisEnd.Date && otherEnd.Date >= EffectiveFromUtc.Date;
        if (!datesOverlap)
        {
            return false;
        }

        var timesOverlap = startTime < EndTime && endTime > StartTime;
        return timesOverlap;
    }
}
