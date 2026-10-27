namespace SmartHealthcare.Domain.Exceptions;

public class InvalidAddressException : DomainException
{
    public InvalidAddressException()
        : base("Address is invalid.") { }

    public InvalidAddressException(string message)
        : base(message) { }
}
