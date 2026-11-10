namespace SmartHealthcare.Domain.Exceptions;

public class DuplicateMedicalLicenseException : DomainException
{
    public DuplicateMedicalLicenseException()
        : base("A doctor with this medical license number already exists.") { }

    public DuplicateMedicalLicenseException(string licenseNumber)
        : base($"A doctor with medical license number '{licenseNumber}' already exists.") { }
}
