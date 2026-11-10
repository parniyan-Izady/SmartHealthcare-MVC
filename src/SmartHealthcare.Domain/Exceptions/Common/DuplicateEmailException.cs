namespace SmartHealthcare.Domain.Exceptions;

public class DuplicateEmailException : DomainException
{
    public string? Email { get; }

    public DuplicateEmailException()
        : base("Email is already registered.") { }

    public DuplicateEmailException(string email)
        : base($"Email '{email}' is already registered.")
    {
        Email = email;
    }
}
