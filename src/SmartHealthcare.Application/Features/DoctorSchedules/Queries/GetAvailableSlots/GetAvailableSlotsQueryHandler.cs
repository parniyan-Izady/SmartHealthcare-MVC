using Microsoft.Extensions.Logging;
using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Domain.Enums;

namespace SmartHealthcare.Application.Features.DoctorSchedules.Queries.GetAvailableSlots;

public class GetAvailableSlotsQueryHandler : IQueryHandler<GetAvailableSlotsQuery, DoctorAvailabilityDto>
{
    private readonly IDoctorRepository _doctorRepository;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly ILogger<GetAvailableSlotsQueryHandler> _logger;

    public GetAvailableSlotsQueryHandler(
        IDoctorRepository doctorRepository,
        IAppointmentRepository appointmentRepository,
        ILogger<GetAvailableSlotsQueryHandler> logger)
    {
        _doctorRepository = doctorRepository;
        _appointmentRepository = appointmentRepository;
        _logger = logger;
    }

    public async Task<DoctorAvailabilityDto> Handle(GetAvailableSlotsQuery request, CancellationToken cancellationToken)
    {
        var doctor = await _doctorRepository.GetWithSchedulesAndTimeOffsAsync(request.DoctorId, cancellationToken);
        if (doctor is null)
        {
            _logger.LogInformation("Available slots requested for non-existing Doctor ID {DoctorId}.", request.DoctorId);
            throw new DoctorNotFoundException(request.DoctorId);
        }

        var date = request.Date;
        var dateUtc = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

        if (doctor.IsOnTimeOff(dateUtc))
        {
            return new DoctorAvailabilityDto(
                request.DoctorId,
                $"Dr. {doctor.FirstName} {doctor.LastName}",
                date,
                HasSchedule: false,
                IsTimeOff: true,
                Slots: []
            );
        }

        var schedules = doctor.GetActiveSchedulesForDate(dateUtc);
        if (schedules.Count == 0)
        {
            return new DoctorAvailabilityDto(
                request.DoctorId,
                $"Dr. {doctor.FirstName} {doctor.LastName}",
                date,
                HasSchedule: false,
                IsTimeOff: false,
                Slots: []
            );
        }

        var existingAppointments = await _appointmentRepository.GetDoctorAppointmentsForDateAsync(
            request.DoctorId, dateUtc, cancellationToken);

        var slots = new List<TimeSlotDto>();
        foreach (var schedule in schedules)
        {
            slots.AddRange(GenerateSlots(schedule, date, existingAppointments));
        }

        return new DoctorAvailabilityDto(
            request.DoctorId,
            $"Dr. {doctor.FirstName} {doctor.LastName}",
            date,
            HasSchedule: true,
            IsTimeOff: false,
            Slots: slots
        );
    }

    private static List<TimeSlotDto> GenerateSlots(
        SmartHealthcare.Domain.Entities.DoctorSchedule schedule,
        DateOnly date,
        IReadOnlyList<SmartHealthcare.Domain.Entities.Appointment> existingAppointments)
    {
        var slots = new List<TimeSlotDto>();
        var now = DateTime.UtcNow;
        var currentTime = schedule.StartTime;
        var duration = TimeSpan.FromMinutes(schedule.SlotDurationMinutes);

        while (currentTime + duration <= schedule.EndTime)
        {
            var timeOnly = TimeOnly.FromTimeSpan(currentTime);
            var slotStart = date.ToDateTime(timeOnly, DateTimeKind.Utc);
            var slotEnd = slotStart + duration;

            var isBooked = existingAppointments.Any(a =>
                a.Status != AppointmentStatus.Cancelled &&
                a.AppointmentStartUtc < slotEnd &&
                slotStart < a.AppointmentEndUtc);

            var isPast = slotEnd <= now;

            slots.Add(new TimeSlotDto(slotStart, slotEnd, !isBooked && !isPast));
            currentTime += duration;
        }

        return slots;
    }
}
