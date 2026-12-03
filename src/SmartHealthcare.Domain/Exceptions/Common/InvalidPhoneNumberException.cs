namespace SmartHealthcare.Domain.Exceptions;

public class InvalidPhoneNumberException : DomainException
{
    public string? PhoneNumber { get; }

    public InvalidPhoneNumberException(string? phoneNumber = null)
        : base(string.IsNullOrWhiteSpace(phoneNumber) ? "Phone number is invalid. Length must be between 7 and 20 characters." : $"Phone number '{phoneNumber}' is invalid.")
    {
        PhoneNumber = phoneNumber;
    }
}
