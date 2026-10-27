namespace SmartHealthcare.Application.Common.Exceptions;

public class UserNotFoundException : NotFoundException
{
    public UserNotFoundException(Guid id)
        : base("User", id)
    {
    }

    public UserNotFoundException(string email)
        : base("User", email)
    {
    }
}
