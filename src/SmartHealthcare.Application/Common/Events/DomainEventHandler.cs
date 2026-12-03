using MediatR;
using SmartHealthcare.Domain.Common;

namespace SmartHealthcare.Application.Common.Events;

public abstract class DomainEventHandler<TDomainEvent> : INotificationHandler<DomainEventNotification<TDomainEvent>>
    where TDomainEvent : IDomainEvent
{
    public Task Handle(DomainEventNotification<TDomainEvent> notification, CancellationToken cancellationToken)
    {
        return Handle(notification.DomainEvent, cancellationToken);
    }

    public abstract Task Handle(TDomainEvent domainEvent, CancellationToken cancellationToken);
}
