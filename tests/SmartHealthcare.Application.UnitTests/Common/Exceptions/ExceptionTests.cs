using FluentAssertions;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Domain.Exceptions;

namespace SmartHealthcare.Application.UnitTests.Common.Exceptions;

public class ExceptionTests
{
    [Fact]
    public void DuplicateEmailException_ShouldSetMessageAndEmail()
    {
        var email = "test@hospital.com";
        var ex = new DuplicateEmailException(email);

        ex.Email.Should().Be(email);
        ex.Message.Should().Contain(email);
        ex.Should().BeAssignableTo<DomainException>();
    }

    [Fact]
    public void UserNotFoundException_WithGuid_ShouldSetProperties()
    {
        var id = Guid.NewGuid();
        var ex = new UserNotFoundException(id);

        ex.EntityName.Should().Be("User");
        ex.Key.Should().Be(id);
        ex.UserId.Should().Be(id);
        ex.Email.Should().BeNull();
        ex.Should().BeAssignableTo<NotFoundException>();
    }

    [Fact]
    public void UserNotFoundException_WithEmail_ShouldSetProperties()
    {
        var email = "user@example.com";
        var ex = new UserNotFoundException(email);

        ex.EntityName.Should().Be("User");
        ex.Key.Should().Be(email);
        ex.Email.Should().Be(email);
        ex.UserId.Should().BeNull();
        ex.Should().BeAssignableTo<NotFoundException>();
    }

    [Fact]
    public void AppointmentNotFoundException_ShouldSetProperties()
    {
        var id = Guid.NewGuid();
        var ex = new AppointmentNotFoundException(id);

        ex.EntityName.Should().Be("Appointment");
        ex.Key.Should().Be(id);
        ex.AppointmentId.Should().Be(id);
        ex.Should().BeAssignableTo<NotFoundException>();
    }

    [Fact]
    public void DoctorNotFoundException_ShouldSetProperties()
    {
        var id = Guid.NewGuid();
        var ex = new DoctorNotFoundException(id);

        ex.EntityName.Should().Be("Doctor");
        ex.Key.Should().Be(id);
        ex.DoctorId.Should().Be(id);
        ex.Should().BeAssignableTo<NotFoundException>();
    }

    [Fact]
    public void PatientNotFoundException_ShouldSetProperties()
    {
        var id = Guid.NewGuid();
        var ex = new PatientNotFoundException(id);

        ex.EntityName.Should().Be("Patient");
        ex.Key.Should().Be(id);
        ex.PatientId.Should().Be(id);
        ex.Should().BeAssignableTo<NotFoundException>();
    }

    [Fact]
    public void StaffMemberNotFoundException_ShouldSetProperties()
    {
        var id = Guid.NewGuid();
        var ex = new StaffMemberNotFoundException(id);

        ex.EntityName.Should().Be("StaffMember");
        ex.Key.Should().Be(id);
        ex.StaffMemberId.Should().Be(id);
        ex.Should().BeAssignableTo<NotFoundException>();
    }

    [Fact]
    public void ForbiddenAccessException_ShouldHaveDefaultMessage()
    {
        var ex = new ForbiddenAccessException();
        ex.Message.Should().Contain("Access denied");
    }

    [Fact]
    public void ForbiddenAccessException_WithCustomMessage_ShouldSetMessage()
    {
        var custom = "Custom forbidden message";
        var ex = new ForbiddenAccessException(custom);
        ex.Message.Should().Be(custom);
    }

    [Fact]
    public void IdentityOperationException_ShouldSetErrorsAndMessage()
    {
        var errors = new[] { "Error 1", "Error 2" };
        var ex = new IdentityOperationException("Operation failed", errors);

        ex.Message.Should().Be("Operation failed");
        ex.Errors.Should().BeEquivalentTo(errors);
        ex.Should().BeAssignableTo<DomainException>();
    }

    [Fact]
    public void UserRegistrationException_ShouldFormatMessageCorrectly()
    {
        var errors = new[] { "Password too weak", "Email taken" };
        var ex = new UserRegistrationException(errors);

        ex.Message.Should().Contain("Password too weak").And.Contain("Email taken");
        ex.Errors.Should().BeEquivalentTo(errors);
        ex.Should().BeAssignableTo<IdentityOperationException>();
    }

    [Fact]
    public void UserCreationFailedException_ShouldFormatMessageWithUserType()
    {
        var errors = new[] { "Invalid format" };
        var ex = new UserCreationFailedException("doctor", errors);

        ex.Message.Should().Contain("Failed to create doctor user account").And.Contain("Invalid format");
        ex.UserType.Should().Be("doctor");
        ex.Errors.Should().BeEquivalentTo(errors);
        ex.Should().BeAssignableTo<IdentityOperationException>();
    }

    [Fact]
    public void StaffOperationException_ShouldSetMessage()
    {
        var message = "Database timeout";
        var ex = new StaffOperationException(message);

        ex.Message.Should().Be(message);
        ex.Should().BeAssignableTo<IdentityOperationException>();
    }

    [Fact]
    public void AppointmentAlreadyCancelledException_ShouldSetAppointmentId()
    {
        var id = Guid.NewGuid();
        var ex = new AppointmentAlreadyCancelledException(id);

        ex.AppointmentId.Should().Be(id);
        ex.Message.Should().Contain(id.ToString());
    }

    [Fact]
    public void AppointmentAlreadyCompletedException_ShouldSetAppointmentId()
    {
        var id = Guid.NewGuid();
        var ex = new AppointmentAlreadyCompletedException(id);

        ex.AppointmentId.Should().Be(id);
        ex.Message.Should().Contain(id.ToString());
    }

    [Fact]
    public void DuplicateNationalCodeException_ShouldSetNationalCode()
    {
        var code = "1234567890";
        var ex = new DuplicateNationalCodeException(code);

        ex.NationalCode.Should().Be(code);
        ex.Message.Should().Contain(code);
    }

    [Fact]
    public void InvalidDateOfBirthException_ShouldSetDateOfBirth()
    {
        var dob = DateTime.UtcNow.AddDays(1);
        var ex = new InvalidDateOfBirthException(dob);

        ex.DateOfBirth.Should().Be(dob);
    }
}
