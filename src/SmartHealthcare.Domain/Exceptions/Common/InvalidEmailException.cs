namespace SmartHealthcare.Domain.Exceptions;

public class InvalidEmailException : DomainException
{
    public string? Email { get; }

    public InvalidEmailException(string? email = null)
        : base(string.IsNullOrWhiteSpace(email) ? "Email address is invalid." : $"Email address '{email}' is invalid.")
    {
        Email = email;
    }
}
