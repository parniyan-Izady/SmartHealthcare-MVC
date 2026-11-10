namespace SmartHealthcare.Domain.Exceptions;

public class InvalidDoctorScheduleDateRangeException : DomainException
{
    public InvalidDoctorScheduleDateRangeException()
        : base("EffectiveFromUtc cannot be later than EffectiveToUtc.") { }

    public InvalidDoctorScheduleDateRangeException(DateTime from, DateTime to)
        : base($"EffectiveFromUtc ({from:yyyy-MM-dd}) cannot be later than EffectiveToUtc ({to:yyyy-MM-dd}).") { }

    public InvalidDoctorScheduleDateRangeException(string message)
        : base(message) { }
}
