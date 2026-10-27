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
        ex.Should().BeAssignableTo<NotFoundException>();
    }

    [Fact]
    public void UserNotFoundException_WithEmail_ShouldSetProperties()
    {
        var email = "user@example.com";
        var ex = new UserNotFoundException(email);

        ex.EntityName.Should().Be("User");
        ex.Key.Should().Be(email);
        ex.Should().BeAssignableTo<NotFoundException>();
    }

    [Fact]
    public void AppointmentNotFoundException_ShouldSetProperties()
    {
        var id = Guid.NewGuid();
        var ex = new AppointmentNotFoundException(id);

        ex.EntityName.Should().Be("Appointment");
        ex.Key.Should().Be(id);
        ex.Should().BeAssignableTo<NotFoundException>();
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
}
