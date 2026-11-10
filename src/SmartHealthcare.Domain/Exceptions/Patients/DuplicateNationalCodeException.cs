namespace SmartHealthcare.Domain.Exceptions;

public class DuplicateNationalCodeException : DomainException
{
    public DuplicateNationalCodeException()
        : base("A patient with this national code is already registered.") { }

    public DuplicateNationalCodeException(string nationalCode)
        : base($"A patient with national code '{nationalCode}' is already registered.") { }
}
