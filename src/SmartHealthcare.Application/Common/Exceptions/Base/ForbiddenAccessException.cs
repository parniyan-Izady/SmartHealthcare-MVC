namespace SmartHealthcare.Application.Common.Exceptions;

public class ForbiddenAccessException : Exception
{
    public ForbiddenAccessException(string message = "Access denied. You do not have permission to access this resource or perform this action.")
        : base(message) { }
}
