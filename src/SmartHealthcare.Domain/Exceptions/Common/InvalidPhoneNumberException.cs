namespace SmartHealthcare.Domain.Exceptions;

public class InvalidPhoneNumberException : DomainException
{
    public InvalidPhoneNumberException()
        : base("Phone number is invalid. Length must be between 7 and 20 characters.") { }

    public InvalidPhoneNumberException(string phoneNumber)
        : base($"Phone number '{phoneNumber}' is invalid.") { }
}
