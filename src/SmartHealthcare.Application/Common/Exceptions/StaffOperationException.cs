namespace SmartHealthcare.Application.Common.Exceptions;

public class StaffOperationException : IdentityOperationException
{
    public StaffOperationException(string message)
        : base(message)
    {
    }

    public StaffOperationException(string message, IEnumerable<string> errors)
        : base(message, errors)
    {
    }
}
