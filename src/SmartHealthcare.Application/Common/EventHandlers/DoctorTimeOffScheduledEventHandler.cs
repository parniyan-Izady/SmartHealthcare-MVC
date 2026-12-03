using Microsoft.Extensions.Logging;
using SmartHealthcare.Application.Common.Events;
using SmartHealthcare.Domain.Events.Doctors;

namespace SmartHealthcare.Application.Common.EventHandlers;

public class DoctorTimeOffScheduledEventHandler : DomainEventHandler<DoctorTimeOffScheduledEvent>
{
    private readonly ILogger<DoctorTimeOffScheduledEventHandler> _logger;

    public DoctorTimeOffScheduledEventHandler(ILogger<DoctorTimeOffScheduledEventHandler> logger)
    {
        _logger = logger;
    }

    public override async Task Handle(DoctorTimeOffScheduledEvent domainEvent, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Doctor scheduled time off: DoctorId {DoctorId}, DateUtc {DateUtc}, Reason {Reason}",
            domainEvent.DoctorId,
            domainEvent.DateUtc,
            domainEvent.Reason);

        await Task.CompletedTask;
    }
}
