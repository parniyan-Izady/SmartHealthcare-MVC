using SmartHealthcare.Domain.Common;
using SmartHealthcare.Domain.Exceptions;

namespace SmartHealthcare.Domain.ValueObjects;

public sealed class MedicalLicenseNumber : ValueObject
{
    public string Value { get; }

    private MedicalLicenseNumber()
    {
        Value = string.Empty;
    }

    public MedicalLicenseNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidMedicalLicenseNumberException();
        }

        Value = value.Trim();
    }

    public static MedicalLicenseNumber Create(string value) => new(value);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value.ToUpperInvariant();
    }

    public override string ToString() => Value;

    public static implicit operator string(MedicalLicenseNumber license) => license?.Value ?? string.Empty;
}
