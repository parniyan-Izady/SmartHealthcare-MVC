using SmartHealthcare.Domain.Common;
using SmartHealthcare.Domain.Events.Doctors;
using SmartHealthcare.Domain.Exceptions;
using SmartHealthcare.Domain.ValueObjects;

namespace SmartHealthcare.Domain.Entities;

public class Doctor : BaseEntity, IAggregateRoot
{
    public Guid IdentityUserId { get; private set; }
    public string FirstName { get; private set; } = default!;
    public string LastName { get; private set; } = default!;
    public Email Email { get; private set; } = default!;
    public PhoneNumber PhoneNumber { get; private set; } = default!;
    public MedicalLicenseNumber MedicalLicenseNumber { get; private set; } = default!;
    public string MedicalSpecialty { get; private set; } = default!;
    public Money ConsultationFee { get; private set; } = default!;
    public Address OfficeAddress { get; private set; } = default!;

    private readonly List<DoctorSchedule> _schedules = new();
    public IReadOnlyCollection<DoctorSchedule> Schedules => _schedules.AsReadOnly();

    private readonly List<DoctorTimeOff> _timeOffs = new();
    public IReadOnlyCollection<DoctorTimeOff> TimeOffs => _timeOffs.AsReadOnly();

    public ICollection<Appointment> Appointments { get; private set; } = new List<Appointment>();

    private Doctor() { }

    public Doctor(
        Guid identityUserId,
        string firstName,
        string lastName,
        Email email,
        PhoneNumber phoneNumber,
        MedicalLicenseNumber licenseNumber,
        string specialty,
        Money consultationFee,
        Address officeAddress)
    {
        if (email is null) throw new InvalidEmailException();
        if (phoneNumber is null) throw new InvalidPhoneNumberException();
        if (licenseNumber is null) throw new InvalidMedicalLicenseNumberException();
        if (consultationFee is null) throw new InvalidConsultationFeeException();
        if (officeAddress is null) throw new InvalidAddressException();

        IdentityUserId = identityUserId;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        MedicalLicenseNumber = licenseNumber;
        MedicalSpecialty = specialty;
        ConsultationFee = consultationFee;
        OfficeAddress = officeAddress;
    }

    public void UpdateProfile(string firstName, string lastName, Email email, PhoneNumber phoneNumber)
    {
        if (email is null) throw new InvalidEmailException();
        if (phoneNumber is null) throw new InvalidPhoneNumberException();

        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        MarkUpdated();

        AddDomainEvent(new DoctorProfileUpdatedEvent(Id, FirstName, LastName, Email.Value, PhoneNumber.Value));
    }

    public void UpdateDetails(string specialty, Money consultationFee, Address officeAddress)
    {
        if (consultationFee is null) throw new InvalidConsultationFeeException();
        if (officeAddress is null) throw new InvalidAddressException();

        var oldFee = ConsultationFee;

        MedicalSpecialty = specialty;
        ConsultationFee = consultationFee;
        OfficeAddress = officeAddress;
        MarkUpdated();

        if (oldFee is null || oldFee.Amount != consultationFee.Amount || oldFee.Currency != consultationFee.Currency)
        {
            AddDomainEvent(new DoctorConsultationFeeChangedEvent(
                Id,
                oldFee?.Amount ?? 0,
                consultationFee.Amount,
                consultationFee.Currency));
        }
    }


    public DoctorSchedule AddSchedule(
        DayOfWeek dayOfWeek,
        TimeSlot slot,
        DateTime? effectiveFromUtc = null,
        DateTime? effectiveToUtc = null)
    {
        if (slot is null) throw new DoctorScheduleSlotRequiredException();

        var effectiveFrom = effectiveFromUtc?.Date ?? DateTime.MinValue;
        var effectiveTo = effectiveToUtc?.Date;

        if (effectiveTo.HasValue && effectiveFrom > effectiveTo.Value)
        {
            throw new InvalidDoctorScheduleDateRangeException(effectiveFrom, effectiveTo.Value);
        }

        var hasConflict = _schedules.Any(s =>
            s.OverlapsWith(dayOfWeek, slot.StartTime, slot.EndTime, effectiveFrom, effectiveTo));

        if (hasConflict)
        {
            throw new DoctorScheduleOverlapException(dayOfWeek, slot.StartTime, slot.EndTime, effectiveFrom, effectiveTo);
        }

        var schedule = new DoctorSchedule(Id, dayOfWeek, slot, effectiveFrom, effectiveTo);
        _schedules.Add(schedule);
        MarkUpdated();

        AddDomainEvent(new DoctorScheduleUpdatedEvent(
            Id,
            dayOfWeek,
            slot.StartTime,
            slot.EndTime,
            effectiveFrom,
            effectiveTo));

        return schedule;
    }

    public DoctorSchedule SetSchedule(
        DayOfWeek dayOfWeek,
        TimeSlot slot,
        DateTime? effectiveFromUtc = null,
        DateTime? effectiveToUtc = null)
    {
        if (slot is null) throw new DoctorScheduleSlotRequiredException();

        var effectiveFrom = effectiveFromUtc?.Date ?? DateTime.MinValue;
        var effectiveTo = effectiveToUtc?.Date;

        if (effectiveTo.HasValue && effectiveFrom > effectiveTo.Value)
        {
            throw new InvalidDoctorScheduleDateRangeException(effectiveFrom, effectiveTo.Value);
        }

        var existing = _schedules.FirstOrDefault(s =>
            s.DayOfWeek == dayOfWeek &&
            !s.IsDeleted &&
            s.IsActive &&
            (s.StartTime == slot.StartTime || s.OverlapsWith(dayOfWeek, slot.StartTime, slot.EndTime, effectiveFrom, effectiveTo)));

        var hasConflict = _schedules.Any(s =>
            s != existing &&
            s.OverlapsWith(dayOfWeek, slot.StartTime, slot.EndTime, effectiveFrom, effectiveTo));

        if (hasConflict)
        {
            throw new DoctorScheduleOverlapException(dayOfWeek, slot.StartTime, slot.EndTime, effectiveFrom, effectiveTo);
        }

        if (existing is not null)
        {
            existing.Update(slot, effectiveFromUtc, effectiveToUtc);
            existing.Activate();
            MarkUpdated();

            AddDomainEvent(new DoctorScheduleUpdatedEvent(
                Id,
                dayOfWeek,
                slot.StartTime,
                slot.EndTime,
                effectiveFrom,
                effectiveTo));

            return existing;
        }

        var schedule = new DoctorSchedule(Id, dayOfWeek, slot, effectiveFrom, effectiveTo);
        _schedules.Add(schedule);
        MarkUpdated();

        AddDomainEvent(new DoctorScheduleUpdatedEvent(
            Id,
            dayOfWeek,
            slot.StartTime,
            slot.EndTime,
            effectiveFrom,
            effectiveTo));

        return schedule;
    }

    public bool RemoveSchedule(DayOfWeek dayOfWeek)
    {
        var schedules = _schedules.Where(s => s.DayOfWeek == dayOfWeek && !s.IsDeleted).ToList();
        if (schedules.Count == 0)
        {
            return false;
        }

        foreach (var schedule in schedules)
        {
            schedule.MarkDeleted();
        }

        MarkUpdated();
        AddDomainEvent(new DoctorScheduleRemovedEvent(Id, dayOfWeek));
        return true;
    }

    public bool RemoveSchedule(Guid scheduleId)
    {
        var schedule = _schedules.FirstOrDefault(s => s.Id == scheduleId && !s.IsDeleted);
        if (schedule is null)
        {
            return false;
        }

        schedule.MarkDeleted();
        MarkUpdated();
        AddDomainEvent(new DoctorScheduleRemovedEvent(Id, schedule.DayOfWeek));
        return true;
    }


    public DoctorTimeOff AddTimeOff(DateTime dateUtc, string? reason = null)
    {
        var targetDate = dateUtc.Date;
        var dayOfWeek = targetDate.DayOfWeek;

        var hasActiveSchedule = _schedules.Any(s =>
            s.DayOfWeek == dayOfWeek &&
            s.IsActive &&
            !s.IsDeleted &&
            targetDate >= s.EffectiveFromUtc.Date &&
            (!s.EffectiveToUtc.HasValue || targetDate <= s.EffectiveToUtc.Value.Date));

        if (!hasActiveSchedule)
        {
            throw new CannotSetTimeOffOnNonWorkingDayException(dayOfWeek, targetDate);
        }

        var existingTimeOff = _timeOffs.FirstOrDefault(t => t.DateUtc.Date == targetDate && !t.IsDeleted);
        if (existingTimeOff is not null)
        {
            if (!string.IsNullOrWhiteSpace(reason) && existingTimeOff.Reason != reason)
            {
                existingTimeOff.UpdateReason(reason);
                MarkUpdated();
                AddDomainEvent(new DoctorTimeOffScheduledEvent(Id, targetDate, reason));
            }
            return existingTimeOff;
        }

        var timeOff = new DoctorTimeOff(Id, targetDate, reason);
        _timeOffs.Add(timeOff);
        MarkUpdated();

        AddDomainEvent(new DoctorTimeOffScheduledEvent(Id, targetDate, reason));

        return timeOff;
    }

    public bool RemoveTimeOff(DateTime dateUtc)
    {
        var targetDate = dateUtc.Date;
        var timeOff = _timeOffs.FirstOrDefault(t => t.DateUtc.Date == targetDate && !t.IsDeleted);
        if (timeOff is null)
        {
            return false;
        }

        timeOff.MarkDeleted();
        MarkUpdated();
        AddDomainEvent(new DoctorTimeOffCancelledEvent(Id, targetDate));
        return true;
    }

    public bool RemoveTimeOff(Guid timeOffId)
    {
        var timeOff = _timeOffs.FirstOrDefault(t => t.Id == timeOffId && !t.IsDeleted);
        if (timeOff is null)
        {
            return false;
        }

        timeOff.MarkDeleted();
        MarkUpdated();
        AddDomainEvent(new DoctorTimeOffCancelledEvent(Id, timeOff.DateUtc));
        return true;
    }

    public bool IsOnTimeOff(DateTime dateUtc)
    {
        var targetDate = dateUtc.Date;
        return _timeOffs.Any(t => t.DateUtc.Date == targetDate && !t.IsDeleted);
    }

    public DoctorSchedule? GetActiveScheduleFor(DateTime dateUtc)
    {
        var targetDate = dateUtc.Date;
        var dayOfWeek = targetDate.DayOfWeek;

        return _schedules.FirstOrDefault(s =>
            s.DayOfWeek == dayOfWeek &&
            s.IsActive &&
            !s.IsDeleted &&
            targetDate >= s.EffectiveFromUtc.Date &&
            (!s.EffectiveToUtc.HasValue || targetDate <= s.EffectiveToUtc.Value.Date));
    }

    public DoctorSchedule? GetActiveScheduleFor(DateTime startUtc, DateTime endUtc)
    {
        if (startUtc >= endUtc || startUtc.Date != endUtc.Date)
        {
            return null;
        }

        var targetDate = startUtc.Date;
        var dayOfWeek = targetDate.DayOfWeek;
        var startTime = startUtc.TimeOfDay;
        var endTime = endUtc.TimeOfDay;

        return _schedules.FirstOrDefault(s =>
            s.DayOfWeek == dayOfWeek &&
            s.IsActive &&
            !s.IsDeleted &&
            targetDate >= s.EffectiveFromUtc.Date &&
            (!s.EffectiveToUtc.HasValue || targetDate <= s.EffectiveToUtc.Value.Date) &&
            s.StartTime <= startTime &&
            endTime <= s.EndTime);
    }

    public IReadOnlyList<DoctorSchedule> GetActiveSchedulesForDate(DateTime dateUtc)
    {
        var targetDate = dateUtc.Date;
        var dayOfWeek = targetDate.DayOfWeek;

        return _schedules.Where(s =>
            s.DayOfWeek == dayOfWeek &&
            s.IsActive &&
            !s.IsDeleted &&
            targetDate >= s.EffectiveFromUtc.Date &&
            (!s.EffectiveToUtc.HasValue || targetDate <= s.EffectiveToUtc.Value.Date))
            .OrderBy(s => s.StartTime)
            .ToList();
    }

    public DoctorSchedule? GetActiveScheduleForTime(DateTime dateTimeUtc)
    {
        var targetDate = dateTimeUtc.Date;
        var dayOfWeek = targetDate.DayOfWeek;
        var timeOfDay = dateTimeUtc.TimeOfDay;

        return _schedules.FirstOrDefault(s =>
            s.DayOfWeek == dayOfWeek &&
            s.IsActive &&
            !s.IsDeleted &&
            targetDate >= s.EffectiveFromUtc.Date &&
            (!s.EffectiveToUtc.HasValue || targetDate <= s.EffectiveToUtc.Value.Date) &&
            s.StartTime <= timeOfDay &&
            timeOfDay < s.EndTime);
    }

    public DateTime CalculateAppointmentEndTime(DateTime startUtc)
    {
        var schedule = GetActiveScheduleForTime(startUtc);
        var slotDuration = schedule?.SlotDurationMinutes ?? 30;
        return startUtc.AddMinutes(slotDuration);
    }

    public void ValidateAvailability(DateTime startUtc, DateTime endUtc)
    {
        if (startUtc >= endUtc)
        {
            throw new InvalidAppointmentDurationException(startUtc, endUtc);
        }

        if (startUtc.Date != endUtc.Date)
        {
            throw new InvalidAppointmentDurationException("Appointment must start and end on the same day.");
        }

        var targetDate = startUtc.Date;

        if (IsOnTimeOff(targetDate))
        {
            throw new DoctorOnTimeOffException(Id, targetDate);
        }

        var activeSchedules = GetActiveSchedulesForDate(targetDate);
        if (activeSchedules.Count == 0)
        {
            throw new DoctorNotAvailableOnDateException(Id, targetDate.DayOfWeek, targetDate);
        }

        var schedule = GetActiveScheduleFor(startUtc, endUtc);
        if (schedule is null)
        {
            var referenceSchedule = activeSchedules[0];
            throw new DoctorNotAvailableAtTimeException(
                Id,
                startUtc.TimeOfDay,
                endUtc.TimeOfDay,
                referenceSchedule.StartTime,
                referenceSchedule.EndTime,
                targetDate);
        }

        var duration = endUtc - startUtc;
        if (duration != TimeSpan.FromMinutes(schedule.SlotDurationMinutes))
        {
            throw new InvalidAppointmentDurationException(
                $"Appointment duration ({duration.TotalMinutes} minutes) must match doctor's slot duration ({schedule.SlotDurationMinutes} minutes).");
        }

        var slotOffset = startUtc.TimeOfDay - schedule.StartTime;
        if (slotOffset.TotalMinutes % schedule.SlotDurationMinutes != 0)
        {
            throw new AppointmentSlotMismatchException(startUtc, schedule.SlotDurationMinutes);
        }
    }
}
