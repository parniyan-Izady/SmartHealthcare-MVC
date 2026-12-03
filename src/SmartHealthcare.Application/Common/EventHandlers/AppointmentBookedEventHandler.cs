using Microsoft.Extensions.Logging;
using SmartHealthcare.Application.Common.Events;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Domain.Events.Appointments;

namespace SmartHealthcare.Application.Common.EventHandlers;

public class AppointmentBookedEventHandler : DomainEventHandler<AppointmentBookedEvent>
{
    private readonly ILogger<AppointmentBookedEventHandler> _logger;
    private readonly INotificationSender _notificationSender;

    public AppointmentBookedEventHandler(
        ILogger<AppointmentBookedEventHandler> logger,
        INotificationSender notificationSender)
    {
        _logger = logger;
        _notificationSender = notificationSender;
    }

    public override async Task Handle(AppointmentBookedEvent domainEvent, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Appointment booked: AppointmentId {AppointmentId}, PatientId {PatientId}, DoctorId {DoctorId}, StartUtc {StartUtc}",
            domainEvent.AppointmentId,
            domainEvent.PatientId,
            domainEvent.DoctorId,
            domainEvent.StartUtc);

        await Task.CompletedTask;
    }
}
