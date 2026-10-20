using SmartHealthcare.Domain.Common;
using SmartHealthcare.Domain.Exceptions;

namespace SmartHealthcare.Domain.Entities;

public class DoctorSchedule : BaseEntity
{
    public Guid DoctorId { get; private set; }
    public Doctor Doctor { get; private set; } = default!;

    public DayOfWeek DayOfWeek { get; private set; }

    public TimeSpan StartTime { get; private set; }

    public TimeSpan EndTime { get; private set; }

    public int SlotDurationMinutes { get; private set; }

    public bool IsActive { get; private set; } = true;

    private DoctorSchedule() { }

    public DoctorSchedule(Guid doctorId, DayOfWeek dayOfWeek, TimeSpan startTime, TimeSpan endTime, int slotDurationMinutes)
    {
        ValidateSchedule(startTime, endTime, slotDurationMinutes);

        DoctorId = doctorId;
        DayOfWeek = dayOfWeek;
        StartTime = startTime;
        EndTime = endTime;
        SlotDurationMinutes = slotDurationMinutes;
        IsActive = true;
    }

    public void Update(TimeSpan startTime, TimeSpan endTime, int slotDurationMinutes)
    {
        ValidateSchedule(startTime, endTime, slotDurationMinutes);

        StartTime = startTime;
        EndTime = endTime;
        SlotDurationMinutes = slotDurationMinutes;
        MarkUpdated();
    }

    private static void ValidateSchedule(TimeSpan startTime, TimeSpan endTime, int slotDurationMinutes)
    {
        if (endTime <= startTime)
        {
            throw new InvalidDoctorScheduleDurationException(startTime, endTime);
        }

        if (slotDurationMinutes <= 0 || slotDurationMinutes > 480)
        {
            throw new InvalidSlotDurationException(slotDurationMinutes);
        }

        var totalDuration = endTime - startTime;
        if (totalDuration.TotalMinutes < slotDurationMinutes)
        {
            throw new ScheduleDurationLessThanSlotException(totalDuration, slotDurationMinutes);
        }
    }

    public void Deactivate() { IsActive = false; MarkUpdated(); }
    public void Activate() { IsActive = true; MarkUpdated(); }
}
