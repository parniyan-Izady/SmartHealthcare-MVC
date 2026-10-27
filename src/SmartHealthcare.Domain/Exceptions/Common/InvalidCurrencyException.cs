namespace SmartHealthcare.Domain.Exceptions;

public class InvalidCurrencyException : DomainException
{
    public InvalidCurrencyException()
        : base("Currency cannot be empty.")
    {
    }

    public InvalidCurrencyException(string message)
        : base(message)
    {
    }
}
