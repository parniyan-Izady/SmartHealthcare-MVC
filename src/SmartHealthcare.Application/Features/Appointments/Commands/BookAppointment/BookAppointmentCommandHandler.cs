using Microsoft.Extensions.Logging;
using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Mappings;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Domain.Enums;
using SmartHealthcare.Domain.Exceptions;

namespace SmartHealthcare.Application.Features.Appointments.Commands.BookAppointment;

public class BookAppointmentCommandHandler : ICommandHandler<BookAppointmentCommand, AppointmentResponse>
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IPatientRepository _patientRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<BookAppointmentCommandHandler> _logger;

    public BookAppointmentCommandHandler(
        IAppointmentRepository appointmentRepository,
        IPatientRepository patientRepository,
        IDoctorRepository doctorRepository,
        ICurrentUserService currentUserService,
        ILogger<BookAppointmentCommandHandler> logger)
    {
        _appointmentRepository = appointmentRepository;
        _patientRepository = patientRepository;
        _doctorRepository = doctorRepository;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    public async Task<AppointmentResponse> Handle(BookAppointmentCommand request, CancellationToken cancellationToken)
    {
        var currentUserId = _currentUserService.UserId;
        var isStaff = _currentUserService.IsInRole(UserRole.SuperAdmin, UserRole.Admin, UserRole.Receptionist);

        var patient = await _patientRepository.GetByIdAsync(request.PatientId, cancellationToken);
        if (patient is null)
        {
            _logger.LogInformation("Patient with ID {PatientId} was not found in the database. Requested by User {UserId}.",
                request.PatientId, currentUserId);
            throw new PatientNotFoundException(request.PatientId);
        }

        if (!isStaff && (!currentUserId.HasValue || patient.IdentityUserId != currentUserId.Value))
        {
            _logger.LogWarning(
                "[SECURITY_MASK: 403->404] Actual violation was FORBIDDEN (403), masked as NOT FOUND (404). User {UserId} attempted to book appointment for Patient {PatientId} (Owned by {OwnerIdentityId}) without authorization.",
                currentUserId, patient.Id, patient.IdentityUserId);

            throw new PatientNotFoundException(request.PatientId);
        }

        var doctor = await _doctorRepository.GetWithSchedulesAndTimeOffsAsync(request.DoctorId, cancellationToken);
        if (doctor is null)
        {
            throw new DoctorNotFoundException(request.DoctorId);
        }

        var endTimeUtc = doctor.CalculateAppointmentEndTime(request.StartTimeUtc);
        doctor.ValidateAvailability(request.StartTimeUtc, endTimeUtc);

        var existingAppointments = await _appointmentRepository.GetDoctorAppointmentsForDateAsync(
            request.DoctorId, request.StartTimeUtc, cancellationToken);

        var isOverlapping = existingAppointments.Any(a =>
            a.Status != AppointmentStatus.Cancelled &&
            a.AppointmentStartUtc < endTimeUtc && request.StartTimeUtc < a.AppointmentEndUtc);

        if (isOverlapping)
        {
            throw new DoctorScheduleConflictException(request.DoctorId, request.StartTimeUtc, endTimeUtc);
        }

        var appointment = request.ToEntity(endTimeUtc);

        await _appointmentRepository.AddAsync(appointment, cancellationToken);

        var detailedAppointment = await _appointmentRepository.GetWithDetailsAsync(appointment.Id, cancellationToken) ?? appointment;

        return detailedAppointment.ToResponse();
    }
}
