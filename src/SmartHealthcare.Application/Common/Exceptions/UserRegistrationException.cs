namespace SmartHealthcare.Application.Common.Exceptions;

public class UserRegistrationException : IdentityOperationException
{
    public UserRegistrationException(string message)
        : base(message)
    {
    }

    public UserRegistrationException(IEnumerable<string> errors)
        : base($"User registration failed: {string.Join(", ", errors ?? Array.Empty<string>())}", errors ?? Array.Empty<string>())
    {
    }
}
