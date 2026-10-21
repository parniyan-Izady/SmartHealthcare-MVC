using FluentAssertions;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.Enums;
using SmartHealthcare.Domain.Exceptions;
using Xunit;

namespace SmartHealthcare.Domain.UnitTests.Entities;

public class PatientTests
{
    [Theory]
    [InlineData("")]
    [InlineData("123")]
    [InlineData("12345678901")] // 11 digits
    [InlineData(null)]
    public void Constructor_WhenNationalCodeIsNot10Digits_ShouldThrowInvalidNationalCodeException(string? invalidCode)
    {
        // Act
        var act = () => new Patient(
            Guid.NewGuid(),
            "Sarah",
            "Connor",
            "sarah@example.com",
            "+989120000000",
            invalidCode!,
            new DateTime(1990, 1, 1),
            Gender.Female);

        // Assert
        act.Should().Throw<InvalidNationalCodeException>();
    }

    [Fact]
    public void Constructor_WhenDateOfBirthIsInFuture_ShouldThrowInvalidDateOfBirthException()
    {
        // Act
        var act = () => new Patient(
            Guid.NewGuid(),
            "Sarah",
            "Connor",
            "sarah@example.com",
            "+989120000000",
            "1234567890",
            DateTime.UtcNow.AddDays(1),
            Gender.Female);

        // Assert
        act.Should().Throw<InvalidDateOfBirthException>();
    }

    [Fact]
    public void Constructor_WhenDataIsValid_ShouldCreatePatientSuccessfully()
    {
        // Act
        var patient = new Patient(
            Guid.NewGuid(),
            "Sarah",
            "Connor",
            "sarah@example.com",
            "+989120000000",
            "0012345678",
            new DateTime(1995, 5, 20),
            Gender.Female,
            "INS-789",
            "O+");

        // Assert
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
        // Arrange
        var patient = new Patient(
            Guid.NewGuid(), "Sarah", "Connor", "sarah@example.com", "+111", "0012345678", new DateTime(1995, 5, 20), Gender.Female);

        // Act
        patient.UpdateProfile("Sarah", "Smith", "newemail@example.com", "+999");

        // Assert
        patient.LastName.Should().Be("Smith");
        patient.Email.Should().Be("newemail@example.com");
        patient.PhoneNumber.Should().Be("+999");
        patient.UpdatedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public void UpdateMedicalInfo_ShouldUpdateInsuranceAndBloodGroup()
    {
        // Arrange
        var patient = new Patient(
            Guid.NewGuid(), "Sarah", "Connor", "sarah@example.com", "+111", "0012345678", new DateTime(1995, 5, 20), Gender.Female);

        // Act
        patient.UpdateMedicalInfo("INS-NEW-99", "AB+");

        // Assert
        patient.MedicalInsuranceNumber.Should().Be("INS-NEW-99");
        patient.BloodGroup.Should().Be("AB+");
        patient.UpdatedAtUtc.Should().NotBeNull();
    }
}
