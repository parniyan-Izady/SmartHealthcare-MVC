namespace SmartHealthcare.Domain.Exceptions;

public class InvalidEmailException : DomainException
{
    public InvalidEmailException()
        : base("Email address is invalid.") { }

    public InvalidEmailException(string email)
        : base($"Email address '{email}' is invalid.") { }
}
