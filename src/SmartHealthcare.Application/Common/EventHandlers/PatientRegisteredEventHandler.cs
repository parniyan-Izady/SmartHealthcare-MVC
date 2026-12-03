using Microsoft.Extensions.Logging;
using SmartHealthcare.Application.Common.Events;
using SmartHealthcare.Domain.Events.Patients;

namespace SmartHealthcare.Application.Common.EventHandlers;

public class PatientRegisteredEventHandler : DomainEventHandler<PatientRegisteredEvent>
{
    private readonly ILogger<PatientRegisteredEventHandler> _logger;

    public PatientRegisteredEventHandler(ILogger<PatientRegisteredEventHandler> logger)
    {
        _logger = logger;
    }

    public override async Task Handle(PatientRegisteredEvent domainEvent, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Patient registered: PatientId {PatientId}, Name {FirstName} {LastName}, NationalCode {NationalCode}",
            domainEvent.PatientId,
            domainEvent.FirstName,
            domainEvent.LastName,
            domainEvent.NationalCode);

        await Task.CompletedTask;
    }
}
