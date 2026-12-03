namespace SmartHealthcare.Domain.Exceptions;

public class InvalidCurrencyException : DomainException
{
    public InvalidCurrencyException(string message = "Currency cannot be empty.")
        : base(message) { }
}
