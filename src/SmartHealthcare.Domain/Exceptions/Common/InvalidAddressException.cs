namespace SmartHealthcare.Domain.Exceptions;

public class InvalidAddressException : DomainException
{
    public InvalidAddressException(string message = "Address is invalid.")
        : base(message) { }
}
