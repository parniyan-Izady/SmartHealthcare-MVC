namespace SmartHealthcare.Domain.Common;

public abstract record BaseDomainEvent : IDomainEvent
{
    public DateTime OccurredOnUtc { get; init; } = DateTime.UtcNow;
}
