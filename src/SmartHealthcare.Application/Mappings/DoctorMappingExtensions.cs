using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Features.Doctors.Commands.CreateDoctor;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.ValueObjects;

namespace SmartHealthcare.Application.Mappings;

public static class DoctorMappingExtensions
{
    public static DoctorResponse ToResponse(this Doctor doctor)
    {
        return new DoctorResponse(
            doctor.Id,
            doctor.IdentityUserId,
            doctor.FirstName,
            doctor.LastName,
            $"{doctor.FirstName} {doctor.LastName}",
            doctor.Email.Value,
            doctor.PhoneNumber?.Value ?? string.Empty,
            doctor.MedicalLicenseNumber.Value,
            doctor.MedicalSpecialty,
            doctor.ConsultationFee.Amount,
            doctor.OfficeAddress.Value,
            !doctor.IsDeleted
        );
    }

    public static Doctor ToEntity(this CreateDoctorCommand command, Guid identityUserId)
    {
        return new Doctor(
            identityUserId,
            command.FirstName,
            command.LastName,
            new Email(command.Email),
            new PhoneNumber(command.PhoneNumber),
            new MedicalLicenseNumber(command.MedicalLicenseNumber),
            command.MedicalSpecialty,
            new Money(command.ConsultationFee),
            new Address(command.OfficeAddress)
        );
    }
}
