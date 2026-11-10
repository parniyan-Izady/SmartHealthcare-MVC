namespace SmartHealthcare.Domain.Common;

public interface IDomainEvent
{
    DateTime OccurredOnUtc { get; }
}
