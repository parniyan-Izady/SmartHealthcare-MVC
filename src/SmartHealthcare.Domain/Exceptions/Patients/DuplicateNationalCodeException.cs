namespace SmartHealthcare.Domain.Exceptions;

public class DuplicateNationalCodeException : DomainException
{
    public string NationalCode { get; }

    public DuplicateNationalCodeException(string nationalCode)
        : base($"A patient with national code '{nationalCode}' is already registered.")
    {
        NationalCode = nationalCode;
    }
}
