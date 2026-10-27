using FluentAssertions;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.Exceptions;
using SmartHealthcare.Domain.ValueObjects;
using Xunit;

namespace SmartHealthcare.Domain.UnitTests.Entities;

public class DoctorScheduleTests
{
    [Fact]
    public void Constructor_WhenEndTimeIsBeforeOrEqualToStartTime_ShouldThrowInvalidDoctorScheduleDurationException()
    {
        var startTime = new TimeSpan(14, 0, 0);
        var endTime = new TimeSpan(12, 0, 0);

        var act = () => new DoctorSchedule(Guid.NewGuid(), DayOfWeek.Saturday, new TimeSlot(startTime, endTime, 20));

        act.Should().Throw<InvalidDoctorScheduleDurationException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    [InlineData(500)]
    public void Constructor_WhenSlotDurationIsOutOfRange_ShouldThrowInvalidSlotDurationException(int invalidSlotDuration)
    {
        var startTime = new TimeSpan(9, 0, 0);
        var endTime = new TimeSpan(13, 0, 0);

        var act = () => new DoctorSchedule(Guid.NewGuid(), DayOfWeek.Saturday, new TimeSlot(startTime, endTime, invalidSlotDuration));

        act.Should().Throw<InvalidSlotDurationException>();
    }

    [Fact]
    public void Constructor_WhenTotalDurationIsLessThanSlotDuration_ShouldThrowScheduleDurationLessThanSlotException()
    {
        var startTime = new TimeSpan(9, 0, 0);
        var endTime = new TimeSpan(9, 15, 0);

        var act = () => new DoctorSchedule(Guid.NewGuid(), DayOfWeek.Saturday, new TimeSlot(startTime, endTime, 30));

        act.Should().Throw<ScheduleDurationLessThanSlotException>();
    }

    [Fact]
    public void Constructor_WhenDataIsValid_ShouldCreateScheduleSuccessfully()
    {
        var doctorId = Guid.NewGuid();
        var startTime = new TimeSpan(9, 0, 0);
        var endTime = new TimeSpan(13, 0, 0);

        var schedule = new DoctorSchedule(doctorId, DayOfWeek.Saturday, new TimeSlot(startTime, endTime, 20));

        schedule.DoctorId.Should().Be(doctorId);
        schedule.DayOfWeek.Should().Be(DayOfWeek.Saturday);
        schedule.StartTime.Should().Be(startTime);
        schedule.EndTime.Should().Be(endTime);
        schedule.SlotDurationMinutes.Should().Be(20);
        schedule.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Deactivate_WhenCalled_ShouldSetIsActiveToFalse()
    {
        var schedule = new DoctorSchedule(Guid.NewGuid(), DayOfWeek.Saturday, new TimeSlot(new TimeSpan(9, 0, 0), new TimeSpan(13, 0, 0), 20));

        schedule.Deactivate();

        schedule.IsActive.Should().BeFalse();
    }

    [Fact]
    public void Deactivate_WhenFutureExpirationDateGiven_ShouldRemainActiveWithEffectiveToSet()
    {
        var schedule = new DoctorSchedule(Guid.NewGuid(), DayOfWeek.Saturday, new TimeSlot(new TimeSpan(9, 0, 0), new TimeSpan(13, 0, 0), 20));
        var futureDate = DateTime.UtcNow.AddMonths(1).Date;

        schedule.Deactivate(futureDate);

        schedule.IsActive.Should().BeTrue();
        schedule.EffectiveToUtc.Should().Be(futureDate);
    }
}
