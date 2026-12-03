using FluentAssertions;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.Exceptions;
using SmartHealthcare.Domain.ValueObjects;
using Xunit;

namespace SmartHealthcare.Domain.UnitTests.Entities;

public class DoctorTests
{
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Constructor_WhenLicenseNumberIsInvalid_ShouldThrowInvalidMedicalLicenseNumberException(string? invalidLicense)
    {
        var act = () => new Doctor(
            Guid.NewGuid(),
            "John",
            "Doe",
            new Email("john.doe@example.com"),
            new PhoneNumber("+1234567890"),
            new MedicalLicenseNumber(invalidLicense!),
            "Cardiology",
            new Money(150m),
            new Address("123 Clinic Ave"));

        act.Should().Throw<InvalidMedicalLicenseNumberException>();
    }

    [Fact]
    public void Constructor_WhenConsultationFeeIsNegative_ShouldThrowInvalidConsultationFeeException()
    {
        var act = () => new Doctor(
            Guid.NewGuid(),
            "John",
            "Doe",
            new Email("john.doe@example.com"),
            new PhoneNumber("+1234567890"),
            new MedicalLicenseNumber("MED-12345"),
            "Cardiology",
            new Money(-50m),
            new Address("123 Clinic Ave"));

        act.Should().Throw<InvalidConsultationFeeException>();
    }

    [Fact]
    public void Constructor_WhenDataIsValid_ShouldCreateDoctorSuccessfully()
    {
        var userId = Guid.NewGuid();

        var doctor = new Doctor(
            userId,
            "John",
            "Doe",
            new Email("john.doe@example.com"),
            new PhoneNumber("+1234567890"),
            new MedicalLicenseNumber("MED-99999"),
            "Neurology",
            new Money(200m),
            new Address("Main Hospital, Room 101"));

        doctor.IdentityUserId.Should().Be(userId);
        doctor.FirstName.Should().Be("John");
        doctor.LastName.Should().Be("Doe");
        doctor.Email.Value.Should().Be("john.doe@example.com");
        doctor.MedicalLicenseNumber.Value.Should().Be("MED-99999");
        doctor.MedicalSpecialty.Should().Be("Neurology");
        doctor.ConsultationFee.Amount.Should().Be(200m);
    }

    [Fact]
    public void UpdateProfile_ShouldUpdateProfileFieldsAndSetUpdatedAt()
    {
        var doctor = new Doctor(
            Guid.NewGuid(),
            "Alice",
            "Smith",
            new Email("alice@example.com"),
            new PhoneNumber("+1111111"),
            new MedicalLicenseNumber("LIC-111"),
            "General",
            new Money(100m),
            new Address("Clinic 1"));

        doctor.UpdateProfile("Alicia", "Johnson", new Email("alicia@example.com"), new PhoneNumber("+2222222"));

        doctor.FirstName.Should().Be("Alicia");
        doctor.LastName.Should().Be("Johnson");
        doctor.Email.Value.Should().Be("alicia@example.com");
        doctor.PhoneNumber.Value.Should().Be("+2222222");
        doctor.UpdatedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public void UpdateDetails_WhenFeeIsNegative_ShouldThrowInvalidConsultationFeeException()
    {
        var doctor = new Doctor(
            Guid.NewGuid(),
            "Bob",
            "Brown",
            new Email("bob@example.com"),
            new PhoneNumber("+1111111"),
            new MedicalLicenseNumber("LIC-222"),
            "General",
            new Money(100m),
            new Address("Clinic 2"));

        var act = () => doctor.UpdateDetails("Pediatrics", new Money(-10m), new Address("Clinic New"));

        act.Should().Throw<InvalidConsultationFeeException>();
    }

    [Fact]
    public void UpdateDetails_WhenValid_ShouldUpdateSpecialtyAndFee()
    {
        var doctor = new Doctor(
            Guid.NewGuid(),
            "Bob",
            "Brown",
            new Email("bob@example.com"),
            new PhoneNumber("+1111111"),
            new MedicalLicenseNumber("LIC-222"),
            "General",
            new Money(100m),
            new Address("Clinic 2"));

        doctor.UpdateDetails("Pediatrics", new Money(180m), new Address("New Clinic St"));

        doctor.MedicalSpecialty.Should().Be("Pediatrics");
        doctor.ConsultationFee.Amount.Should().Be(180m);
        doctor.OfficeAddress.Value.Should().Be("New Clinic St");
        doctor.UpdatedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public void SetSchedule_WhenNew_ShouldAddToSchedules()
    {
        var doctor = new Doctor(
            Guid.NewGuid(), "Alice", "Smith", new Email("alice@example.com"), new PhoneNumber("+1234567890"),
            new MedicalLicenseNumber("LIC-333"), "Cardiology", new Money(100m), new Address("Clinic"));

        var slot = new TimeSlot(new TimeSpan(8, 0, 0), new TimeSpan(12, 0, 0), 30);

        var schedule = doctor.SetSchedule(DayOfWeek.Monday, slot);

        doctor.Schedules.Should().ContainSingle();
        schedule.DayOfWeek.Should().Be(DayOfWeek.Monday);
        schedule.StartTime.Should().Be(new TimeSpan(8, 0, 0));
        schedule.EndTime.Should().Be(new TimeSpan(12, 0, 0));
        schedule.SlotDurationMinutes.Should().Be(30);
        schedule.IsActive.Should().BeTrue();
    }

    [Fact]
    public void SetSchedule_WhenExisting_ShouldUpdateSchedule()
    {
        var doctor = new Doctor(
            Guid.NewGuid(), "Alice", "Smith", new Email("alice@example.com"), new PhoneNumber("+1234567890"),
            new MedicalLicenseNumber("LIC-333"), "Cardiology", new Money(100m), new Address("Clinic"));

        doctor.SetSchedule(DayOfWeek.Monday, new TimeSlot(new TimeSpan(8, 0, 0), new TimeSpan(12, 0, 0), 30));

        var updated = doctor.SetSchedule(DayOfWeek.Monday, new TimeSlot(new TimeSpan(10, 0, 0), new TimeSpan(15, 0, 0), 20));

        doctor.Schedules.Should().ContainSingle();
        updated.StartTime.Should().Be(new TimeSpan(10, 0, 0));
        updated.EndTime.Should().Be(new TimeSpan(15, 0, 0));
        updated.SlotDurationMinutes.Should().Be(20);
    }

    [Fact]
    public void SetSchedule_WhenNonOverlappingShiftOnSameDay_ShouldAddSecondSchedule()
    {
        var doctor = new Doctor(
            Guid.NewGuid(), "Alice", "Smith", new Email("alice@example.com"), new PhoneNumber("+1234567890"),
            new MedicalLicenseNumber("LIC-333"), "Cardiology", new Money(100m), new Address("Clinic"));

        doctor.SetSchedule(DayOfWeek.Monday, new TimeSlot(new TimeSpan(8, 0, 0), new TimeSpan(12, 0, 0), 30));
        doctor.SetSchedule(DayOfWeek.Monday, new TimeSlot(new TimeSpan(14, 0, 0), new TimeSpan(18, 0, 0), 20));

        doctor.Schedules.Should().HaveCount(2);
    }

    [Fact]
    public void RemoveSchedule_WhenExists_ShouldMarkDeletedAndReturnTrue()
    {
        var doctor = new Doctor(
            Guid.NewGuid(), "Alice", "Smith", new Email("alice@example.com"), new PhoneNumber("+1234567890"),
            new MedicalLicenseNumber("LIC-333"), "Cardiology", new Money(100m), new Address("Clinic"));

        doctor.SetSchedule(DayOfWeek.Monday, new TimeSlot(new TimeSpan(8, 0, 0), new TimeSpan(12, 0, 0), 30));

        var removed = doctor.RemoveSchedule(DayOfWeek.Monday);

        removed.Should().BeTrue();
        doctor.Schedules.First().IsDeleted.Should().BeTrue();
    }

    [Fact]
    public void RemoveSchedule_WhenMultipleSchedulesExistOnDay_ShouldMarkAllAsDeletedAndReturnTrue()
    {
        var doctor = new Doctor(
            Guid.NewGuid(), "Alice", "Smith", new Email("alice@example.com"), new PhoneNumber("+1234567890"),
            new MedicalLicenseNumber("LIC-333"), "Cardiology", new Money(100m), new Address("Clinic"));

        doctor.AddSchedule(DayOfWeek.Monday, new TimeSlot(new TimeSpan(8, 0, 0), new TimeSpan(12, 0, 0), 30));
        doctor.AddSchedule(DayOfWeek.Monday, new TimeSlot(new TimeSpan(14, 0, 0), new TimeSpan(18, 0, 0), 30));

        var removed = doctor.RemoveSchedule(DayOfWeek.Monday);

        removed.Should().BeTrue();
        doctor.Schedules.Should().OnlyContain(s => s.IsDeleted);
    }

    [Fact]
    public void RemoveSchedule_WhenDoesNotExist_ShouldReturnFalse()
    {
        var doctor = new Doctor(
            Guid.NewGuid(), "Alice", "Smith", new Email("alice@example.com"), new PhoneNumber("+1234567890"),
            new MedicalLicenseNumber("LIC-333"), "Cardiology", new Money(100m), new Address("Clinic"));

        var removed = doctor.RemoveSchedule(DayOfWeek.Friday);

        removed.Should().BeFalse();
    }

    [Fact]
    public void RemoveScheduleById_WhenExists_ShouldMarkDeletedAndReturnTrue()
    {
        var doctor = new Doctor(
            Guid.NewGuid(), "Alice", "Smith", new Email("alice@example.com"), new PhoneNumber("+1234567890"),
            new MedicalLicenseNumber("LIC-333"), "Cardiology", new Money(100m), new Address("Clinic"));

        var schedule = doctor.SetSchedule(DayOfWeek.Monday, new TimeSlot(new TimeSpan(8, 0, 0), new TimeSpan(12, 0, 0), 30));

        var removed = doctor.RemoveSchedule(schedule.Id);

        removed.Should().BeTrue();
        doctor.Schedules.First().IsDeleted.Should().BeTrue();
    }

    [Fact]
    public void RemoveScheduleById_WhenDoesNotExist_ShouldReturnFalse()
    {
        var doctor = new Doctor(
            Guid.NewGuid(), "Alice", "Smith", new Email("alice@example.com"), new PhoneNumber("+1234567890"),
            new MedicalLicenseNumber("LIC-333"), "Cardiology", new Money(100m), new Address("Clinic"));

        var removed = doctor.RemoveSchedule(Guid.NewGuid());

        removed.Should().BeFalse();
    }

    [Fact]
    public void AddTimeOff_WhenNoActiveScheduleOnDay_ShouldThrowCannotSetTimeOffOnNonWorkingDayException()
    {
        var doctor = new Doctor(
            Guid.NewGuid(), "Alice", "Smith", new Email("alice@example.com"), new PhoneNumber("+1234567890"),
            new MedicalLicenseNumber("LIC-333"), "Cardiology", new Money(100m), new Address("Clinic"));

        var sunday = new DateTime(2026, 10, 25, 0, 0, 0, DateTimeKind.Utc);

        var act = () => doctor.AddTimeOff(sunday, "Holiday");

        act.Should().Throw<CannotSetTimeOffOnNonWorkingDayException>();
    }

    [Fact]
    public void AddTimeOff_WhenActiveScheduleExists_ShouldAddToTimeOffs()
    {
        var doctor = new Doctor(
            Guid.NewGuid(), "Alice", "Smith", new Email("alice@example.com"), new PhoneNumber("+1234567890"),
            new MedicalLicenseNumber("LIC-333"), "Cardiology", new Money(100m), new Address("Clinic"));

        var monday = new DateTime(2026, 10, 26, 0, 0, 0, DateTimeKind.Utc);
        doctor.SetSchedule(DayOfWeek.Monday, new TimeSlot(new TimeSpan(8, 0, 0), new TimeSpan(14, 0, 0), 30));

        var timeOff = doctor.AddTimeOff(monday, "Personal Leave");

        doctor.TimeOffs.Should().ContainSingle();
        timeOff.Reason.Should().Be("Personal Leave");
        timeOff.DateUtc.Date.Should().Be(monday.Date);
    }

    [Fact]
    public void AddTimeOff_WhenMultipleShiftsExistOnSameDay_ShouldSucceed()
    {
        var doctor = new Doctor(
            Guid.NewGuid(), "Alice", "Smith", new Email("alice@example.com"), new PhoneNumber("+1234567890"),
            new MedicalLicenseNumber("LIC-333"), "Cardiology", new Money(100m), new Address("Clinic"));

        var monday = new DateTime(2026, 10, 26, 0, 0, 0, DateTimeKind.Utc);
        doctor.AddSchedule(DayOfWeek.Monday, new TimeSlot(new TimeSpan(8, 0, 0), new TimeSpan(12, 0, 0), 30));
        doctor.AddSchedule(DayOfWeek.Monday, new TimeSlot(new TimeSpan(14, 0, 0), new TimeSpan(18, 0, 0), 30));

        var timeOff = doctor.AddTimeOff(monday, "Holiday");

        timeOff.Should().NotBeNull();
        doctor.TimeOffs.Should().ContainSingle();
    }

    [Fact]
    public void AddTimeOff_WhenTargetDateIsOutsideScheduleValidityRange_ShouldThrowCannotSetTimeOffOnNonWorkingDayException()
    {
        var doctor = new Doctor(
            Guid.NewGuid(), "Alice", "Smith", new Email("alice@example.com"), new PhoneNumber("+1234567890"),
            new MedicalLicenseNumber("LIC-333"), "Cardiology", new Money(100m), new Address("Clinic"));

        var nextYearMonday = new DateTime(2027, 10, 25, 0, 0, 0, DateTimeKind.Utc);
        var effectiveFrom = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var effectiveTo = new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc);

        doctor.AddSchedule(DayOfWeek.Monday, new TimeSlot(new TimeSpan(8, 0, 0), new TimeSpan(12, 0, 0), 30), effectiveFrom, effectiveTo);

        var act = () => doctor.AddTimeOff(nextYearMonday, "Leave");

        act.Should().Throw<CannotSetTimeOffOnNonWorkingDayException>();
    }

    [Fact]
    public void AddTimeOff_WhenAlreadyExists_ShouldReturnExistingWithoutDuplicate()
    {
        var doctor = new Doctor(
            Guid.NewGuid(), "Alice", "Smith", new Email("alice@example.com"), new PhoneNumber("+1234567890"),
            new MedicalLicenseNumber("LIC-333"), "Cardiology", new Money(100m), new Address("Clinic"));

        var monday = new DateTime(2026, 10, 26, 0, 0, 0, DateTimeKind.Utc);
        doctor.SetSchedule(DayOfWeek.Monday, new TimeSlot(new TimeSpan(8, 0, 0), new TimeSpan(14, 0, 0), 30));

        var first = doctor.AddTimeOff(monday, "Initial Reason");

        var second = doctor.AddTimeOff(monday, "Different Reason");

        second.Id.Should().Be(first.Id);
        second.Reason.Should().Be("Different Reason");
        doctor.TimeOffs.Should().HaveCount(1);
    }

    [Fact]
    public void RemoveTimeOff_WhenExists_ShouldMarkDeletedAndReturnTrue()
    {
        var doctor = new Doctor(
            Guid.NewGuid(), "Alice", "Smith", new Email("alice@example.com"), new PhoneNumber("+1234567890"),
            new MedicalLicenseNumber("LIC-333"), "Cardiology", new Money(100m), new Address("Clinic"));

        var monday = new DateTime(2026, 10, 26, 0, 0, 0, DateTimeKind.Utc);
        doctor.SetSchedule(DayOfWeek.Monday, new TimeSlot(new TimeSpan(8, 0, 0), new TimeSpan(14, 0, 0), 30));
        var timeOff = doctor.AddTimeOff(monday, "Vacation");

        var removed = doctor.RemoveTimeOff(timeOff.Id);

        removed.Should().BeTrue();
        doctor.TimeOffs.First().IsDeleted.Should().BeTrue();
    }

    [Fact]
    public void AddSchedule_WhenOverlapsWithExistingSchedule_ShouldThrowDoctorScheduleOverlapException()
    {
        var doctor = new Doctor(
            Guid.NewGuid(), "Alice", "Smith", new Email("alice@example.com"), new PhoneNumber("+1234567890"),
            new MedicalLicenseNumber("LIC-333"), "Cardiology", new Money(100m), new Address("Clinic"));

        var slot1 = new TimeSlot(new TimeSpan(8, 0, 0), new TimeSpan(12, 0, 0), 30);
        var slot2 = new TimeSlot(new TimeSpan(10, 0, 0), new TimeSpan(14, 0, 0), 30); // Overlaps from 10 to 12

        var effectiveFrom = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var effectiveTo = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc);

        doctor.AddSchedule(DayOfWeek.Monday, slot1, effectiveFrom, effectiveTo);

        var act = () => doctor.AddSchedule(DayOfWeek.Monday, slot2, effectiveFrom, effectiveTo);

        act.Should().Throw<DoctorScheduleOverlapException>();
    }

    [Fact]
    public void AddSchedule_WhenTimesDoNotOverlap_ShouldAddSuccessfully()
    {
        var doctor = new Doctor(
            Guid.NewGuid(), "Alice", "Smith", new Email("alice@example.com"), new PhoneNumber("+1234567890"),
            new MedicalLicenseNumber("LIC-333"), "Cardiology", new Money(100m), new Address("Clinic"));

        var morningSlot = new TimeSlot(new TimeSpan(8, 0, 0), new TimeSpan(12, 0, 0), 30);
        var eveningSlot = new TimeSlot(new TimeSpan(14, 0, 0), new TimeSpan(18, 0, 0), 30); // Non-overlapping hours

        var effectiveFrom = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        doctor.AddSchedule(DayOfWeek.Monday, morningSlot, effectiveFrom);
        doctor.AddSchedule(DayOfWeek.Monday, eveningSlot, effectiveFrom);

        doctor.Schedules.Should().HaveCount(2);
    }

    [Fact]
    public void ValidateAvailability_WhenStartDoesNotAlignWithSlotInterval_ShouldThrowAppointmentSlotMismatchException()
    {
        var doctor = new Doctor(
            Guid.NewGuid(), "Alice", "Smith", new Email("alice@example.com"), new PhoneNumber("+1234567890"),
            new MedicalLicenseNumber("LIC-333"), "Cardiology", new Money(100m), new Address("Clinic"));

        // Schedule: Monday 09:00 - 13:00 with 30 min slots
        var slot = new TimeSlot(new TimeSpan(9, 0, 0), new TimeSpan(13, 0, 0), 30);
        doctor.SetSchedule(DayOfWeek.Monday, slot);

        // Requested: 09:15 to 09:45 (duration is 30 mins, but offset is 15 mins which is not aligned with 30 min grid)
        var mondayDate = new DateTime(2026, 10, 26, 0, 0, 0, DateTimeKind.Utc);
        var startUtc = mondayDate.AddHours(9).AddMinutes(15);
        var endUtc = startUtc.AddMinutes(30);

        var act = () => doctor.ValidateAvailability(startUtc, endUtc);

        act.Should().Throw<AppointmentSlotMismatchException>()
            .WithMessage("*must align with doctor's slot intervals (30 minutes)*");
    }
}
