namespace SmartHealthcare.Domain.Exceptions;

public class InvalidMedicalLicenseNumberException : DomainException
{
    public string? LicenseNumber { get; }

    public InvalidMedicalLicenseNumberException(string? licenseNumber = null)
        : base(string.IsNullOrWhiteSpace(licenseNumber) ? "Medical license number is invalid or cannot be empty." : $"Medical license number '{licenseNumber}' is invalid.")
    {
        LicenseNumber = licenseNumber;
    }
}
