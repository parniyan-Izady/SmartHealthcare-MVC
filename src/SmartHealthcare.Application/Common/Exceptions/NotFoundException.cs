namespace SmartHealthcare.Application.Common.Exceptions;

public abstract class NotFoundException : Exception
{
    public string EntityName { get; }
    public object Key { get; }

    protected NotFoundException(string entityName, object key)
        : base($"Entity '{entityName}' with key ({key}) was not found.")
    {
        EntityName = entityName;
        Key = key;
    }

    protected NotFoundException(string message)
        : base(message)
    {
        EntityName = string.Empty;
        Key = string.Empty;
    }
}
