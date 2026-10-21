using FluentAssertions;
using SmartHealthcare.Domain.Exceptions;
using SmartHealthcare.Domain.ValueObjects;
using Xunit;

namespace SmartHealthcare.Domain.UnitTests.ValueObjects;

public class PhoneNumberTests
{
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    [InlineData("123")] // too short
    [InlineData("123456789012345678901")] // too long
    public void Constructor_WhenInvalid_ShouldThrowInvalidPhoneNumberException(string? invalidPhone)
    {
        var act = () => new PhoneNumber(invalidPhone!);
        act.Should().Throw<InvalidPhoneNumberException>();
    }

    [Fact]
    public void Constructor_WhenValid_ShouldTrimAndStore()
    {
        var phone = new PhoneNumber(" +989121112233 ");
        phone.Value.Should().Be("+989121112233");
        ((string)phone).Should().Be("+989121112233");
    }

    [Fact]
    public void Equals_WhenValuesAreEqual_ShouldBeEqual()
    {
        var p1 = new PhoneNumber("+989121112233");
        var p2 = new PhoneNumber("+989121112233");

        p1.Should().Be(p2);
        (p1 == p2).Should().BeTrue();
    }
}
