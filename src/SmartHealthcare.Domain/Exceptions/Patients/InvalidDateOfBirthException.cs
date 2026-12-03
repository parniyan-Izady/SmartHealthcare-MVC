namespace SmartHealthcare.Domain.Exceptions;

public class InvalidDateOfBirthException : DomainException
{
    public DateTime DateOfBirth { get; }

    public InvalidDateOfBirthException(DateTime dateOfBirth)
        : base($"Date of birth ({dateOfBirth:yyyy-MM-dd}) is invalid. It cannot be in the future.")
    {
        DateOfBirth = dateOfBirth;
    }
}
