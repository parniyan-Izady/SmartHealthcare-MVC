using FluentAssertions;
using SmartHealthcare.Domain.Exceptions;
using SmartHealthcare.Domain.ValueObjects;
using Xunit;

namespace SmartHealthcare.Domain.UnitTests.ValueObjects;

public class TimeSlotTests
{
    [Fact]
    public void Constructor_WhenEndTimeBeforeStartTime_ShouldThrowInvalidDoctorScheduleDurationException()
    {
        var start = TimeSpan.FromHours(14);
        var end = TimeSpan.FromHours(10);

        var act = () => new TimeSlot(start, end, 30);

        act.Should().Throw<InvalidDoctorScheduleDurationException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    [InlineData(500)]
    public void Constructor_WhenInvalidDuration_ShouldThrowInvalidSlotDurationException(int duration)
    {
        var start = TimeSpan.FromHours(9);
        var end = TimeSpan.FromHours(17);

        var act = () => new TimeSlot(start, end, duration);

        act.Should().Throw<InvalidSlotDurationException>();
    }

    [Fact]
    public void Equals_WhenSameValues_ShouldBeEqual()
    {
        var slot1 = new TimeSlot(TimeSpan.FromHours(9), TimeSpan.FromHours(13), 30);
        var slot2 = new TimeSlot(TimeSpan.FromHours(9), TimeSpan.FromHours(13), 30);

        slot1.Should().Be(slot2);
        (slot1 == slot2).Should().BeTrue();
    }
}
