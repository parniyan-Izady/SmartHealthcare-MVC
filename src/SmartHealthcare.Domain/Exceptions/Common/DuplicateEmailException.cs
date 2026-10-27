namespace SmartHealthcare.Domain.Exceptions;

public class DuplicateEmailException : DomainException
{
    public string Email { get; }

    public DuplicateEmailException(string email)
        : base($"Email '{email}' is already registered.")
    {
        Email = email;
    }
}
