using FluentAssertions;
using SmartHealthcare.Domain.Exceptions;
using SmartHealthcare.Domain.ValueObjects;
using Xunit;

namespace SmartHealthcare.Domain.UnitTests.ValueObjects;

public class DateTimeRangeTests
{
    [Fact]
    public void Constructor_WhenEndIsBeforeOrEqualStart_ShouldThrowInvalidAppointmentDurationException()
    {
        var start = DateTime.UtcNow;
        var end = start.AddMinutes(-10);

        var act = () => new DateTimeRange(start, end);

        act.Should().Throw<InvalidAppointmentDurationException>();
    }

    [Fact]
    public void Overlaps_WhenRangesOverlap_ShouldReturnTrue()
    {
        var start = DateTime.UtcNow;
        var range1 = new DateTimeRange(start, start.AddHours(2));
        var range2 = new DateTimeRange(start.AddHours(1), start.AddHours(3));

        range1.Overlaps(range2).Should().BeTrue();
    }

    [Fact]
    public void Overlaps_WhenRangesDoNotOverlap_ShouldReturnFalse()
    {
        var start = DateTime.UtcNow;
        var range1 = new DateTimeRange(start, start.AddHours(1));
        var range2 = new DateTimeRange(start.AddHours(2), start.AddHours(3));

        range1.Overlaps(range2).Should().BeFalse();
    }
}
