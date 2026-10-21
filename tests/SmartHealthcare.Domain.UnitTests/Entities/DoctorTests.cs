using FluentAssertions;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.Exceptions;
using Xunit;

namespace SmartHealthcare.Domain.UnitTests.Entities;

public class DoctorTests
{
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Constructor_WhenLicenseNumberIsInvalid_ShouldThrowInvalidMedicalLicenseNumberException(string? invalidLicense)
    {
        // Act
        var act = () => new Doctor(
            Guid.NewGuid(),
            "John",
            "Doe",
            "john.doe@example.com",
            "+1234567890",
            invalidLicense!,
            "Cardiology",
            150m,
            "123 Clinic Ave");

        // Assert
        act.Should().Throw<InvalidMedicalLicenseNumberException>();
    }

    [Fact]
    public void Constructor_WhenConsultationFeeIsNegative_ShouldThrowInvalidConsultationFeeException()
    {
        // Act
        var act = () => new Doctor(
            Guid.NewGuid(),
            "John",
            "Doe",
            "john.doe@example.com",
            "+1234567890",
            "MED-12345",
            "Cardiology",
            -50m,
            "123 Clinic Ave");

        // Assert
        act.Should().Throw<InvalidConsultationFeeException>();
    }

    [Fact]
    public void Constructor_WhenDataIsValid_ShouldCreateDoctorSuccessfully()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var doctor = new Doctor(
            userId,
            "John",
            "Doe",
            "john.doe@example.com",
            "+1234567890",
            "MED-99999",
            "Neurology",
            200m,
            "Main Hospital, Room 101");

        // Assert
        doctor.IdentityUserId.Should().Be(userId);
        doctor.FirstName.Should().Be("John");
        doctor.LastName.Should().Be("Doe");
        doctor.Email.Should().Be("john.doe@example.com");
        doctor.MedicalLicenseNumber.Should().Be("MED-99999");
        doctor.MedicalSpecialty.Should().Be("Neurology");
        doctor.ConsultationFee.Amount.Should().Be(200m);
    }

    [Fact]
    public void UpdateProfile_ShouldUpdateProfileFieldsAndSetUpdatedAt()
    {
        // Arrange
        var doctor = new Doctor(
            Guid.NewGuid(), "Alice", "Smith", "alice@example.com", "+1111111", "LIC-111", "General", 100m, "Clinic 1");

        // Act
        doctor.UpdateProfile("Alicia", "Johnson", "alicia@example.com", "+2222222");

        // Assert
        doctor.FirstName.Should().Be("Alicia");
        doctor.LastName.Should().Be("Johnson");
        doctor.Email.Should().Be("alicia@example.com");
        doctor.PhoneNumber.Should().Be("+2222222");
        doctor.UpdatedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public void UpdateDetails_WhenFeeIsNegative_ShouldThrowInvalidConsultationFeeException()
    {
        // Arrange
        var doctor = new Doctor(
            Guid.NewGuid(), "Bob", "Brown", "bob@example.com", "+1111111", "LIC-222", "General", 100m, "Clinic 2");

        // Act
        var act = () => doctor.UpdateDetails("Pediatrics", -10m, "Clinic New");

        // Assert
        act.Should().Throw<InvalidConsultationFeeException>();
    }

    [Fact]
    public void UpdateDetails_WhenValid_ShouldUpdateSpecialtyAndFee()
    {
        // Arrange
        var doctor = new Doctor(
            Guid.NewGuid(), "Bob", "Brown", "bob@example.com", "+1111111", "LIC-222", "General", 100m, "Clinic 2");

        // Act
        doctor.UpdateDetails("Pediatrics", 180m, "New Clinic St");

        // Assert
        doctor.MedicalSpecialty.Should().Be("Pediatrics");
        doctor.ConsultationFee.Amount.Should().Be(180m);
        doctor.OfficeAddress.Should().Be("New Clinic St");
        doctor.UpdatedAtUtc.Should().NotBeNull();
    }
}
