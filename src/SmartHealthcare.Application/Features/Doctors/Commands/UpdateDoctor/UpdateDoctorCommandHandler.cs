using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Mappings;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Domain.Enums;
using SmartHealthcare.Domain.ValueObjects;

namespace SmartHealthcare.Application.Features.Doctors.Commands.UpdateDoctor;

public class UpdateDoctorCommandHandler : ICommandHandler<UpdateDoctorCommand, DoctorResponse?>
{
    private readonly IDoctorRepository _doctorRepository;
    private readonly ICurrentUserService _currentUserService;

    public UpdateDoctorCommandHandler(
        IDoctorRepository doctorRepository,
        ICurrentUserService currentUserService)
    {
        _doctorRepository = doctorRepository;
        _currentUserService = currentUserService;
    }

    public async Task<DoctorResponse?> Handle(UpdateDoctorCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsInRole(UserRole.SuperAdmin, UserRole.Admin))
        {
            throw new ForbiddenAccessException();
        }

        var doctor = await _doctorRepository.GetWithDetailsAsync(request.Id, cancellationToken);
        if (doctor is null)
        {
            return null;
        }

        var phone = !string.IsNullOrWhiteSpace(request.PhoneNumber)
            ? new PhoneNumber(request.PhoneNumber)
            : doctor.PhoneNumber;

        doctor.UpdateProfile(request.FirstName, request.LastName, doctor.Email, phone);
        doctor.UpdateDetails(request.MedicalSpecialty, new Money(request.ConsultationFee), new Address(request.OfficeAddress));

        _doctorRepository.Update(doctor);

        return doctor.ToResponse();
    }
}
