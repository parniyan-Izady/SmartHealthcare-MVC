using FluentAssertions;
using SmartHealthcare.Domain.Exceptions;
using SmartHealthcare.Domain.ValueObjects;
using Xunit;

namespace SmartHealthcare.Domain.UnitTests.ValueObjects;

public class NationalCodeTests
{
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("123")]
    [InlineData("12345678901")]
    [InlineData(null)]
    public void Constructor_WhenInvalid_ShouldThrowInvalidNationalCodeException(string? invalidCode)
    {
        var act = () => new NationalCode(invalidCode!);

        act.Should().Throw<InvalidNationalCodeException>();
    }

    [Fact]
    public void Constructor_WhenValid_ShouldCreateInstance()
    {
        var code = new NationalCode("0012345678");

        code.Value.Should().Be("0012345678");
        code.ToString().Should().Be("0012345678");
    }

    [Fact]
    public void Equals_WhenValuesAreEqual_ShouldBeEqual()
    {
        var code1 = new NationalCode("0012345678");
        var code2 = new NationalCode("0012345678");

        code1.Should().Be(code2);
        (code1 == code2).Should().BeTrue();
        code1.GetHashCode().Should().Be(code2.GetHashCode());
    }

    [Fact]
    public void Equals_WhenValuesDiffer_ShouldNotBeEqual()
    {
        var code1 = new NationalCode("0012345678");
        var code2 = new NationalCode("9876543210");

        code1.Should().NotBe(code2);
        (code1 != code2).Should().BeTrue();
    }
}
