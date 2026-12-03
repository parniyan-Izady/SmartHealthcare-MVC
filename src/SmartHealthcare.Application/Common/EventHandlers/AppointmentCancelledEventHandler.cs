using Microsoft.Extensions.Logging;
using SmartHealthcare.Application.Common.Events;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Domain.Events.Appointments;

namespace SmartHealthcare.Application.Common.EventHandlers;

public class AppointmentCancelledEventHandler : DomainEventHandler<AppointmentCancelledEvent>
{
    private readonly ILogger<AppointmentCancelledEventHandler> _logger;
    private readonly INotificationSender _notificationSender;

    public AppointmentCancelledEventHandler(
        ILogger<AppointmentCancelledEventHandler> logger,
        INotificationSender notificationSender)
    {
        _logger = logger;
        _notificationSender = notificationSender;
    }

    public override async Task Handle(AppointmentCancelledEvent domainEvent, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Appointment cancelled: AppointmentId {AppointmentId}, Reason {Reason}",
            domainEvent.AppointmentId,
            domainEvent.Reason);

        await Task.CompletedTask;
    }
}
