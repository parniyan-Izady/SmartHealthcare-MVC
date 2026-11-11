namespace SmartHealthcare.Application.Common.Exceptions;

public class UserCreationFailedException : IdentityOperationException
{
    public string? UserType { get; }

    public UserCreationFailedException(string message)
        : base(message) { }

    public UserCreationFailedException(string userType, IEnumerable<string> errors)
        : base($"Failed to create {userType} user account: {string.Join(", ", errors ?? Array.Empty<string>())}", errors ?? Array.Empty<string>())
    {
        UserType = userType;
    }
}
