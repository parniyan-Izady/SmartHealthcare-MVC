using FluentAssertions;
using SmartHealthcare.Domain.Exceptions;
using SmartHealthcare.Domain.ValueObjects;
using Xunit;

namespace SmartHealthcare.Domain.UnitTests.ValueObjects;

public class MedicalLicenseNumberTests
{
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Constructor_WhenInvalid_ShouldThrowInvalidMedicalLicenseNumberException(string? invalid)
    {
        var act = () => new MedicalLicenseNumber(invalid!);
        act.Should().Throw<InvalidMedicalLicenseNumberException>();
    }

    [Fact]
    public void Constructor_WhenValid_ShouldTrimAndStore()
    {
        var license = new MedicalLicenseNumber("  MED-12345  ");
        license.Value.Should().Be("MED-12345");
        ((string)license).Should().Be("MED-12345");
    }

    [Fact]
    public void Equals_WhenValuesEqualCaseInsensitive_ShouldBeEqual()
    {
        var l1 = new MedicalLicenseNumber("MED-12345");
        var l2 = new MedicalLicenseNumber("med-12345");

        l1.Should().Be(l2);
        (l1 == l2).Should().BeTrue();
    }
}
