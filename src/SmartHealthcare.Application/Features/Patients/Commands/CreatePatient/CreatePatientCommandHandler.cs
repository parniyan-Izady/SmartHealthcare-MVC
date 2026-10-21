using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Mappings;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.Enums;
using SmartHealthcare.Domain.Exceptions;

namespace SmartHealthcare.Application.Features.Patients.Commands.CreatePatient;

public class CreatePatientCommandHandler : ICommandHandler<CreatePatientCommand, PatientResponse>
{
    private readonly IPatientRepository _patientRepository;
    private readonly IIdentityService _identityService;

    public CreatePatientCommandHandler(
        IPatientRepository patientRepository,
        IIdentityService identityService)
    {
        _patientRepository = patientRepository;
        _identityService = identityService;
    }

    public async Task<PatientResponse> Handle(CreatePatientCommand request, CancellationToken cancellationToken)
    {
        var existing = await _patientRepository.GetByNationalCodeAsync(request.NationalCode, cancellationToken);
        if (existing is not null)
        {
            throw new DuplicateNationalCodeException(request.NationalCode);
        }

        var (succeeded, userId, errors) = await _identityService.CreateUserAsync(
            request.Email,
            request.Password,
            UserRole.Patient,
            cancellationToken);

        if (!succeeded)
        {
            var errorMsg = string.Join(", ", errors);
            throw new DomainException($"Failed to create user account: {errorMsg}");
        }

        var patient = request.ToEntity(userId);
        await _patientRepository.AddAsync(patient, cancellationToken);

        var detailedPatient = await _patientRepository.GetWithDetailsAsync(patient.Id, cancellationToken) ?? patient;

        return detailedPatient.ToResponse();
    }
}
