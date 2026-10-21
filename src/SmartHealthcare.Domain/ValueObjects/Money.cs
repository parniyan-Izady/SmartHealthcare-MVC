using SmartHealthcare.Domain.Common;
using SmartHealthcare.Domain.Exceptions;

namespace SmartHealthcare.Domain.ValueObjects;

public sealed class Money : ValueObject
{
    public decimal Amount { get; }
    public string Currency { get; }

    private Money()
    {
        Amount = 0;
        Currency = "IRR";
    }

    public Money(decimal amount, string currency = "IRR")
    {
        if (amount < 0)
        {
            throw new InvalidConsultationFeeException(amount);
        }

        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new ArgumentException("Currency cannot be empty.", nameof(currency));
        }

        Amount = amount;
        Currency = currency.Trim().ToUpperInvariant();
    }

    public static Money Zero(string currency = "IRR") => new(0, currency);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }

    public override string ToString() => $"{Amount} {Currency}";

    public static implicit operator decimal(Money money) => money?.Amount ?? 0m;
}
