using FluentAssertions;
using MediatR;
using Moq;
using SmartHealthcare.Application.Common.Events;
using SmartHealthcare.Domain.Events.Appointments;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Common.Events;

public class MediatRDomainEventDispatcherTests
{
    private readonly Mock<IPublisher> _publisherMock = new();
    private readonly MediatRDomainEventDispatcher _dispatcher;

    public MediatRDomainEventDispatcherTests()
    {
        _dispatcher = new MediatRDomainEventDispatcher(_publisherMock.Object);
    }

    [Fact]
    public async Task DispatchAsync_ShouldWrapDomainEventInNotificationAndPublish()
    {
        var domainEvent = new AppointmentBookedEvent(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow,
            DateTime.UtcNow.AddHours(1),
            "Test Reason");

        await _dispatcher.DispatchAsync(domainEvent, CancellationToken.None);

        _publisherMock.Verify(
            p => p.Publish(
                It.Is<INotification>(n =>
                    n is DomainEventNotification<AppointmentBookedEvent> &&
                    ((DomainEventNotification<AppointmentBookedEvent>)n).DomainEvent == domainEvent),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
