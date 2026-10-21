using SmartHealthcare.Domain.Common;
using SmartHealthcare.Domain.Exceptions;

namespace SmartHealthcare.Domain.ValueObjects;

public sealed class DateTimeRange : ValueObject
{
    public DateTime StartUtc { get; }
    public DateTime EndUtc { get; }

    private DateTimeRange()
    {
        StartUtc = DateTime.UtcNow;
        EndUtc = DateTime.UtcNow.AddMinutes(30);
    }

    public DateTimeRange(DateTime startUtc, DateTime endUtc)
    {
        if (endUtc <= startUtc)
        {
            throw new InvalidAppointmentDurationException(startUtc, endUtc);
        }

        StartUtc = startUtc;
        EndUtc = endUtc;
    }

    public TimeSpan Duration => EndUtc - StartUtc;

    public bool Overlaps(DateTimeRange other)
    {
        if (other is null)
        {
            return false;
        }

        return StartUtc < other.EndUtc && EndUtc > other.StartUtc;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return StartUtc;
        yield return EndUtc;
    }

    public override string ToString() => $"{StartUtc:yyyy-MM-dd HH:mm} - {EndUtc:yyyy-MM-dd HH:mm} UTC";
}
