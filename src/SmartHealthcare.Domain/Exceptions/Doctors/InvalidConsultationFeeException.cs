namespace SmartHealthcare.Domain.Exceptions;

public class InvalidConsultationFeeException : DomainException
{
    public decimal? Fee { get; }

    public InvalidConsultationFeeException(decimal fee)
        : base($"Consultation fee ({fee:C}) is invalid. It cannot be a negative amount.")
    {
        Fee = fee;
    }

    public InvalidConsultationFeeException(string message = "Consultation fee cannot be negative.")
        : base(message) { }
}
