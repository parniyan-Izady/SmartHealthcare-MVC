using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Features.Appointments.Commands.BookAppointment;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.ValueObjects;

namespace SmartHealthcare.Application.Mappings;

public static class AppointmentMappingExtensions
{
    public static AppointmentResponse ToResponse(this Appointment appointment)
    {
        var patientName = appointment.Patient != null
            ? $"{appointment.Patient.FirstName} {appointment.Patient.LastName}"
            : "Unknown Patient";

        var doctorName = appointment.Doctor != null
            ? $"{appointment.Doctor.FirstName} {appointment.Doctor.LastName}"
            : "Unknown Doctor";

        return new AppointmentResponse(
            appointment.Id,
            appointment.PatientId,
            patientName,
            appointment.DoctorId,
            doctorName,
            appointment.AppointmentStartUtc,
            appointment.AppointmentEndUtc,
            appointment.Status.ToString(),
            appointment.ReasonForVisit,
            appointment.CancellationReason
        );
    }

    public static Appointment ToEntity(this BookAppointmentCommand command, DateTime endTimeUtc)
    {
        return new Appointment(
            command.PatientId,
            command.DoctorId,
            new DateTimeRange(command.StartTimeUtc, endTimeUtc),
            command.ReasonForVisit
        );
    }
}
