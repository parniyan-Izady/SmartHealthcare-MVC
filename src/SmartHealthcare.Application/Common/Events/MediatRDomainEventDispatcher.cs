using MediatR;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Domain.Common;

namespace SmartHealthcare.Application.Common.Events;

public class MediatRDomainEventDispatcher : IDomainEventDispatcher
{
    private readonly IPublisher _publisher;

    public MediatRDomainEventDispatcher(IPublisher publisher)
    {
        _publisher = publisher;
    }

    public async Task DispatchAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        var notificationType = typeof(DomainEventNotification<>).MakeGenericType(domainEvent.GetType());
        var notification = (INotification)Activator.CreateInstance(notificationType, domainEvent)!;
        await _publisher.Publish(notification, cancellationToken);
    }
}
