using FluentAssertions;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.Enums;
using SmartHealthcare.Domain.Exceptions;
using SmartHealthcare.Domain.ValueObjects;
using Xunit;

namespace SmartHealthcare.Domain.UnitTests.Entities;

public class PatientTests
{
    [Theory]
    [InlineData("")]
    [InlineData("123")]
    [InlineData("12345678901")]
    [InlineData(null)]
    public void Constructor_WhenNationalCodeIsNot10Digits_ShouldThrowInvalidNationalCodeException(string? invalidCode)
    {
        var act = () => new Patient(
            Guid.NewGuid(),
            "Sarah",
            "Connor",
            new Email("sarah@example.com"),
            new PhoneNumber("+989120000000"),
            new NationalCode(invalidCode!),
            new DateTime(1990, 1, 1),
            Gender.Female);

        act.Should().Throw<InvalidNationalCodeException>();
    }

    [Fact]
    public void Constructor_WhenDateOfBirthIsInFuture_ShouldThrowInvalidDateOfBirthException()
    {
        var act = () => new Patient(
            Guid.NewGuid(),
            "Sarah",
            "Connor",
            new Email("sarah@example.com"),
            new PhoneNumber("+989120000000"),
            new NationalCode("1234567890"),
            DateTime.UtcNow.AddDays(1),
            Gender.Female);

        act.Should().Throw<InvalidDateOfBirthException>();
    }

    [Fact]
    public void Constructor_WhenDataIsValid_ShouldCreatePatientSuccessfully()
    {
        var patient = new Patient(
            Guid.NewGuid(),
            "Sarah",
            "Connor",
            new Email("sarah@example.com"),
            new PhoneNumber("+989120000000"),
            new NationalCode("0012345678"),
            new DateTime(1995, 5, 20),
            Gender.Female,
            "INS-789",
            "O+");

        patient.FirstName.Should().Be("Sarah");
        patient.LastName.Should().Be("Connor");
        patient.NationalCode.Value.Should().Be("0012345678");
        patient.Gender.Should().Be(Gender.Female);
        patient.MedicalInsuranceNumber.Should().Be("INS-789");
        patient.BloodGroup.Should().Be("O+");
    }

    [Fact]
    public void UpdateProfile_ShouldUpdateFieldsAndSetUpdatedAt()
    {
        var patient = new Patient(
            Guid.NewGuid(),
            "Sarah",
            "Connor",
            new Email("sarah@example.com"),
            new PhoneNumber("+1111111"),
            new NationalCode("0012345678"),
            new DateTime(1995, 5, 20),
            Gender.Female);

        patient.UpdateProfile("Sarah", "Smith", new Email("newemail@example.com"), new PhoneNumber("+9999999"), new NationalCode("9998887776"), new DateTime(1990, 1, 1), Gender.Male);

        patient.LastName.Should().Be("Smith");
        patient.Email.Value.Should().Be("newemail@example.com");
        patient.PhoneNumber.Value.Should().Be("+9999999");
        patient.NationalCode.Value.Should().Be("9998887776");
        patient.DateOfBirth.Should().Be(new DateTime(1990, 1, 1));
        patient.Gender.Should().Be(Gender.Male);
        patient.UpdatedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public void UpdateMedicalInfo_ShouldUpdateInsuranceAndBloodGroup()
    {
        var patient = new Patient(
            Guid.NewGuid(),
            "Sarah",
            "Connor",
            new Email("sarah@example.com"),
            new PhoneNumber("+1111111"),
            new NationalCode("0012345678"),
            new DateTime(1995, 5, 20),
            Gender.Female);

        patient.UpdateMedicalInfo("INS-NEW-99", "AB+");

        patient.MedicalInsuranceNumber.Should().Be("INS-NEW-99");
        patient.BloodGroup.Should().Be("AB+");
        patient.UpdatedAtUtc.Should().NotBeNull();
    }
}
