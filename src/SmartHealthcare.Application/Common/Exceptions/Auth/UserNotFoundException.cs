namespace SmartHealthcare.Application.Common.Exceptions;

public class UserNotFoundException : NotFoundException
{
    public Guid? UserId => Key is Guid guid ? guid : null;
    public string? Email => Key as string;

    public UserNotFoundException(Guid id)
        : base("User", id) { }

    public UserNotFoundException(string email)
        : base("User", email) { }
}
