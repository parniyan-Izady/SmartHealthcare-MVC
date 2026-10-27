using FluentAssertions;
using SmartHealthcare.Domain.Exceptions;
using SmartHealthcare.Domain.ValueObjects;
using Xunit;

namespace SmartHealthcare.Domain.UnitTests.ValueObjects;

public class AddressTests
{
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Constructor_WhenFullAddressIsNullOrWhitespace_ShouldThrowInvalidAddressException(string? invalid)
    {
        var act = () => new Address(invalid!);
        act.Should().Throw<InvalidAddressException>();
    }

    [Fact]
    public void Constructor_WhenFullAddressWithoutCommas_ShouldPopulateStreetAndLeaveCityEmpty()
    {
        var address = new Address("123 Main Street");
        address.Street.Should().Be("123 Main Street");
        address.City.Should().BeEmpty();
        address.ToString().Should().Be("123 Main Street");
        address.Value.Should().Be("123 Main Street");
        ((string)address).Should().Be("123 Main Street");
    }

    [Fact]
    public void Constructor_WhenFullAddressWithCommas_ShouldParseComponents()
    {
        var address = new Address("Valiasr St, Tehran, Tehran Province, 1234567890");
        address.Street.Should().Be("Valiasr St");
        address.City.Should().Be("Tehran");
        address.Province.Should().Be("Tehran Province");
        address.PostalCode.Should().Be("1234567890");
        address.ToString().Should().Be("Valiasr St, Tehran, Tehran Province, 1234567890");
    }

    [Theory]
    [InlineData("", "Tehran")]
    [InlineData(" ", "Tehran")]
    [InlineData("Street", "")]
    [InlineData("Street", " ")]
    public void Constructor_WhenStructuredStreetOrCityEmpty_ShouldThrowInvalidAddressException(string street, string city)
    {
        var act = () => new Address(street, city);
        act.Should().Throw<InvalidAddressException>();
    }

    [Theory]
    [InlineData("123")]
    [InlineData("12345678901")]
    public void Constructor_WhenPostalCodeInvalidLength_ShouldThrowInvalidAddressException(string invalidPostal)
    {
        var act = () => new Address("Main St", "Tehran", "Tehran", invalidPostal);
        act.Should().Throw<InvalidAddressException>();
    }

    [Fact]
    public void Equals_WhenComponentsAreEqual_ShouldBeEqual()
    {
        var addr1 = new Address("Main St", "Tehran", "Tehran", "12345");
        var addr2 = new Address("main st", "tehran", "tehran", "12345");

        addr1.Should().Be(addr2);
        (addr1 == addr2).Should().BeTrue();
    }
}
