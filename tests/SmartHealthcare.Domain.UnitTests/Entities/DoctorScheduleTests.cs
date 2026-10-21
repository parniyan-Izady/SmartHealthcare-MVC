using FluentAssertions;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.Exceptions;
using Xunit;

namespace SmartHealthcare.Domain.UnitTests.Entities;

public class DoctorScheduleTests
{
    [Fact]
    public void Constructor_WhenEndTimeIsBeforeOrEqualToStartTime_ShouldThrowInvalidDoctorScheduleDurationException()
    {
        // Arrange
        var startTime = new TimeSpan(14, 0, 0);
        var endTime = new TimeSpan(12, 0, 0); // قبل از ساعت شروع

        // Act
        var act = () => new DoctorSchedule(Guid.NewGuid(), DayOfWeek.Saturday, startTime, endTime, 20);

        // Assert
        act.Should().Throw<InvalidDoctorScheduleDurationException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    [InlineData(500)] // بیشتر از 480 دقیقه
    public void Constructor_WhenSlotDurationIsOutOfRange_ShouldThrowInvalidSlotDurationException(int invalidSlotDuration)
    {
        // Arrange
        var startTime = new TimeSpan(9, 0, 0);
        var endTime = new TimeSpan(13, 0, 0);

        // Act
        var act = () => new DoctorSchedule(Guid.NewGuid(), DayOfWeek.Saturday, startTime, endTime, invalidSlotDuration);

        // Assert
        act.Should().Throw<InvalidSlotDurationException>();
    }

    [Fact]
    public void Constructor_WhenTotalDurationIsLessThanSlotDuration_ShouldThrowScheduleDurationLessThanSlotException()
    {
        // Arrange: بازه حضور 15 دقیقه است ولی مدت نوبت 30 دقیقه
        var startTime = new TimeSpan(9, 0, 0);
        var endTime = new TimeSpan(9, 15, 0);

        // Act
        var act = () => new DoctorSchedule(Guid.NewGuid(), DayOfWeek.Saturday, startTime, endTime, 30);

        // Assert
        act.Should().Throw<ScheduleDurationLessThanSlotException>();
    }

    [Fact]
    public void Constructor_WhenDataIsValid_ShouldCreateScheduleSuccessfully()
    {
        // Arrange
        var doctorId = Guid.NewGuid();
        var startTime = new TimeSpan(9, 0, 0);
        var endTime = new TimeSpan(13, 0, 0);

        // Act
        var schedule = new DoctorSchedule(doctorId, DayOfWeek.Saturday, startTime, endTime, 20);

        // Assert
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
        // Arrange
        var schedule = new DoctorSchedule(Guid.NewGuid(), DayOfWeek.Saturday, new TimeSpan(9, 0, 0), new TimeSpan(13, 0, 0), 20);

        // Act
        schedule.Deactivate();

        // Assert
        schedule.IsActive.Should().BeFalse();
    }
}
