using FluentAssertions;
using SmartHealthcare.Domain.Exceptions;
using SmartHealthcare.Domain.ValueObjects;
using Xunit;

namespace SmartHealthcare.Domain.UnitTests.ValueObjects;

public class MoneyTests
{
    [Theory]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Constructor_WhenAmountIsNegative_ShouldThrowInvalidConsultationFeeException(decimal amount)
    {
        var act = () => new Money(amount);
        act.Should().Throw<InvalidConsultationFeeException>();
    }

    [Fact]
    public void Constructor_WhenValid_ShouldCreateMoneyWithDefaultCurrency()
    {
        var money = new Money(500);

        money.Amount.Should().Be(500);
        money.Currency.Should().Be("IRR");
        ((decimal)money).Should().Be(500m);
    }

    [Fact]
    public void Equals_WhenValuesAreEqual_ShouldBeEqual()
    {
        var m1 = new Money(250, "IRR");
        var m2 = new Money(250, "IRR");

        m1.Should().Be(m2);
        (m1 == m2).Should().BeTrue();
        m1.GetHashCode().Should().Be(m2.GetHashCode());
    }

    [Fact]
    public void Equals_WhenAmountOrCurrencyDiffers_ShouldNotBeEqual()
    {
        var m1 = new Money(250, "IRR");
        var m2 = new Money(300, "IRR");
        var m3 = new Money(250, "USD");

        m1.Should().NotBe(m2);
        m1.Should().NotBe(m3);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_WhenCurrencyIsEmpty_ShouldThrowInvalidCurrencyException(string? invalidCurrency)
    {
        var act = () => new Money(100, invalidCurrency!);
        act.Should().Throw<InvalidCurrencyException>();
    }
}
