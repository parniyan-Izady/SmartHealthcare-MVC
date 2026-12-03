namespace SmartHealthcare.Domain.Exceptions;

public class InvalidDoctorScheduleDateRangeException : DomainException
{
    public DateTime From { get; }
    public DateTime To { get; }

    public InvalidDoctorScheduleDateRangeException(DateTime from, DateTime to)
        : base($"EffectiveFromUtc ({from:yyyy-MM-dd}) cannot be later than EffectiveToUtc ({to:yyyy-MM-dd}).")
    {
        From = from;
        To = to;
    }
}
