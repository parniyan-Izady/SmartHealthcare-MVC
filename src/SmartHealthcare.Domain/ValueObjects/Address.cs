using SmartHealthcare.Domain.Common;
using SmartHealthcare.Domain.Exceptions;

namespace SmartHealthcare.Domain.ValueObjects;

public sealed class Address : ValueObject
{
    public string Street { get; }
    public string City { get; }
    public string? Province { get; }
    public string? PostalCode { get; }

    private Address()
    {
        Street = string.Empty;
        City = string.Empty;
    }

    public Address(string street, string city, string? province = null, string? postalCode = null)
    {
        if (string.IsNullOrWhiteSpace(street))
        {
            throw new InvalidAddressException("Street is required.");
        }

        if (string.IsNullOrWhiteSpace(city))
        {
            throw new InvalidAddressException("City is required.");
        }

        if (!string.IsNullOrWhiteSpace(postalCode) && (postalCode.Trim().Length < 5 || postalCode.Trim().Length > 10))
        {
            throw new InvalidAddressException($"Postal code '{postalCode}' is invalid.");
        }

        Street = street.Trim();
        City = city.Trim();
        Province = string.IsNullOrWhiteSpace(province) ? null : province.Trim();
        PostalCode = string.IsNullOrWhiteSpace(postalCode) ? null : postalCode.Trim();
    }

    public Address(string fullAddress)
    {
        if (string.IsNullOrWhiteSpace(fullAddress))
        {
            throw new InvalidAddressException("Address cannot be empty.");
        }

        var parts = fullAddress.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length >= 2)
        {
            Street = parts[0];
            City = parts[1];
            Province = parts.Length >= 3 ? parts[2] : null;
            PostalCode = parts.Length >= 4 ? parts[3] : null;
        }
        else
        {
            Street = fullAddress.Trim();
            City = string.Empty;
            Province = null;
            PostalCode = null;
        }
    }

    public string Value => ToString();

    public override string ToString()
    {
        if (string.IsNullOrWhiteSpace(City))
        {
            return Street;
        }

        var parts = new[] { Street, City, Province, PostalCode }
            .Where(p => !string.IsNullOrWhiteSpace(p));

        return string.Join(", ", parts);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Street.ToLowerInvariant();
        yield return City.ToLowerInvariant();
        yield return Province?.ToLowerInvariant();
        yield return PostalCode?.ToLowerInvariant();
    }

    public static implicit operator string(Address address) => address?.ToString() ?? string.Empty;
}
