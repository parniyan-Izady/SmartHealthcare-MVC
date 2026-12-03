using Microsoft.Extensions.Logging;
using SmartHealthcare.Application.Common.Events;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Domain.Events.Appointments;

namespace SmartHealthcare.Application.Common.EventHandlers;

public class AppointmentRescheduledEventHandler : DomainEventHandler<AppointmentRescheduledEvent>
{
    private readonly ILogger<AppointmentRescheduledEventHandler> _logger;
    private readonly INotificationSender _notificationSender;

    public AppointmentRescheduledEventHandler(
        ILogger<AppointmentRescheduledEventHandler> logger,
        INotificationSender notificationSender)
    {
        _logger = logger;
        _notificationSender = notificationSender;
    }

    public override async Task Handle(AppointmentRescheduledEvent domainEvent, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Appointment rescheduled: AppointmentId {AppointmentId}, NewStartUtc {NewStartUtc}",
            domainEvent.AppointmentId,
            domainEvent.NewStartUtc);

        await Task.CompletedTask;
    }
}
