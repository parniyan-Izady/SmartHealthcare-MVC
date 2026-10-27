using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Features.Patients.Commands.CreatePatient;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.ValueObjects;

namespace SmartHealthcare.Application.Mappings;

public static class PatientMappingExtensions
{
    public static PatientResponse ToResponse(this Patient patient)
    {
        return new PatientResponse(
            patient.Id,
            patient.IdentityUserId,
            $"{patient.FirstName} {patient.LastName}",
            patient.Email,
            patient.NationalCode,
            patient.DateOfBirth,
            patient.Gender.ToString(),
            patient.PhoneNumber,
            patient.MedicalInsuranceNumber,
            patient.BloodGroup
        );
    }

    public static PatientReportDto ToReportDto(this Patient patient)
    {
        var activeAppointments = patient.Appointments.Where(a => !a.IsDeleted).ToList();

        return new PatientReportDto(
            patient.Id,
            $"{patient.FirstName} {patient.LastName}",
            patient.NationalCode,
            patient.PhoneNumber,
            activeAppointments.Count,
            activeAppointments.Count > 0 ? activeAppointments.Max(a => (DateTime?)a.AppointmentStartUtc) : null
        );
    }

    public static Patient ToEntity(this CreatePatientCommand command, Guid identityUserId)
    {
        return new Patient(
            identityUserId,
            command.FirstName,
            command.LastName,
            new Email(command.Email),
            new PhoneNumber(command.PhoneNumber),
            new NationalCode(command.NationalCode),
            command.DateOfBirth,
            command.Gender,
            command.MedicalInsuranceNumber,
            command.BloodGroup
        );
    }
}
