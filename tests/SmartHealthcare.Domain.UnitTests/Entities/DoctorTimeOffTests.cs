using FluentAssertions;
using SmartHealthcare.Domain.Entities;
using Xunit;

namespace SmartHealthcare.Domain.UnitTests.Entities;

public class DoctorTimeOffTests
{
    [Fact]
    public void Constructor_WhenDataIsValid_ShouldSetDateWithoutTimeComponent()
    {
        var doctorId = Guid.NewGuid();
        var dateTime = new DateTime(2026, 11, 15, 14, 30, 45, DateTimeKind.Utc);
        var reason = "Attending Medical Conference";

        var timeOff = new DoctorTimeOff(doctorId, dateTime, reason);

        timeOff.DoctorId.Should().Be(doctorId);
        timeOff.DateUtc.Should().Be(new DateTime(2026, 11, 15, 0, 0, 0, DateTimeKind.Utc));
        timeOff.DateUtc.TimeOfDay.Should().Be(TimeSpan.Zero);
        timeOff.Reason.Should().Be(reason);
        timeOff.IsDeleted.Should().BeFalse();
    }
}
