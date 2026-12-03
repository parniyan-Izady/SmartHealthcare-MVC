namespace SmartHealthcare.Domain.Exceptions;

public class InvalidNationalCodeException : DomainException
{
    public string? NationalCode { get; }

    public InvalidNationalCodeException(string? nationalCode = null)
        : base(string.IsNullOrWhiteSpace(nationalCode) ? "National code is invalid. It must be a valid 10-digit number." : $"National code '{nationalCode}' is invalid.")
    {
        NationalCode = nationalCode;
    }
}
