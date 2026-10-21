using FluentAssertions;
using SmartHealthcare.Domain.Exceptions;
using SmartHealthcare.Domain.ValueObjects;
using Xunit;

namespace SmartHealthcare.Domain.UnitTests.ValueObjects;

public class EmailTests
{
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    [InlineData("not-an-email")]
    [InlineData("missing@domain")]
    public void Constructor_WhenInvalid_ShouldThrowInvalidEmailException(string? invalidEmail)
    {
        var act = () => new Email(invalidEmail!);
        act.Should().Throw<InvalidEmailException>();
    }

    [Fact]
    public void Constructor_WhenValid_ShouldNormalizeToLowercase()
    {
        var email = new Email("Test.User@Example.COM ");
        email.Value.Should().Be("test.user@example.com");
        ((string)email).Should().Be("test.user@example.com");
    }

    [Fact]
    public void Equals_WhenValuesAreEqual_ShouldBeEqual()
    {
        var e1 = new Email("doctor@hospital.com");
        var e2 = new Email("DOCTOR@hospital.com");

        e1.Should().Be(e2);
        (e1 == e2).Should().BeTrue();
    }
}
