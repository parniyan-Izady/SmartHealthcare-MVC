using SmartHealthcare.Domain.Common;
using SmartHealthcare.Domain.Exceptions;

namespace SmartHealthcare.Domain.ValueObjects;

public sealed class NationalCode : ValueObject
{
    public string Value { get; }

    private NationalCode()
    {
        Value = string.Empty;
    }

    public NationalCode(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Trim().Length != 10)
        {
            throw new InvalidNationalCodeException(value);
        }

        Value = value.Trim();
    }

    public static NationalCode Create(string value) => new(value);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;

    public static implicit operator string(NationalCode nationalCode) => nationalCode?.Value ?? string.Empty;
}
