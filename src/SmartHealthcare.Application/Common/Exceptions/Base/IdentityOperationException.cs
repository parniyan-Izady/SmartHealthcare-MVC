using SmartHealthcare.Domain.Exceptions;

namespace SmartHealthcare.Application.Common.Exceptions;

public class IdentityOperationException : DomainException
{
    public IReadOnlyCollection<string> Errors { get; }

    public IdentityOperationException(string message)
        : base(message)
    {
        Errors = Array.Empty<string>();
    }

    public IdentityOperationException(string message, IEnumerable<string> errors)
        : base(message)
    {
        Errors = (errors ?? Array.Empty<string>()).ToList().AsReadOnly();
    }

    public IdentityOperationException(IEnumerable<string> errors)
        : base(string.Join("; ", errors ?? Array.Empty<string>()))
    {
        Errors = (errors ?? Array.Empty<string>()).ToList().AsReadOnly();
    }
}
