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

    public GetAvailableSlotsQueryHandler(
        IDoctorRepository doctorRepository,
        IAppointmentRepository appointmentRepository)
    {
        _doctorRepository = doctorRepository;
        _appointmentRepository = appointmentRepository;
    }

    public async Task<DoctorAvailabilityDto> Handle(GetAvailableSlotsQuery request, CancellationToken cancellationToken)
    {
        var doctor = await _doctorRepository.GetWithSchedulesAndTimeOffsAsync(request.DoctorId, cancellationToken);
        if (doctor is null)
            throw new DoctorNotFoundException(request.DoctorId);

        var dateUtc = request.Date.Date;

        if (doctor.IsOnTimeOff(dateUtc))
        {
            return new DoctorAvailabilityDto(
                request.DoctorId,
                $"Dr. {doctor.FirstName} {doctor.LastName}",
                dateUtc,
                HasSchedule: false,
                IsTimeOff: true,
                Slots: []
            );
        }

        var schedule = doctor.GetActiveScheduleFor(dateUtc);
        if (schedule is null || !schedule.IsActive)
        {
            return new DoctorAvailabilityDto(
                request.DoctorId,
                $"Dr. {doctor.FirstName} {doctor.LastName}",
                dateUtc,
                HasSchedule: false,
                IsTimeOff: false,
                Slots: []
            );
        }

        var existingAppointments = await _appointmentRepository.GetDoctorAppointmentsForDateAsync(
            request.DoctorId, dateUtc, cancellationToken);

        var slots = GenerateSlots(schedule, dateUtc, existingAppointments);

        return new DoctorAvailabilityDto(
            request.DoctorId,
            $"Dr. {doctor.FirstName} {doctor.LastName}",
            dateUtc,
            HasSchedule: true,
            IsTimeOff: false,
            Slots: slots
        );
    }

    private static List<TimeSlotDto> GenerateSlots(
        SmartHealthcare.Domain.Entities.DoctorSchedule schedule,
        DateTime dateUtc,
        IReadOnlyList<SmartHealthcare.Domain.Entities.Appointment> existingAppointments)
    {
        var slots = new List<TimeSlotDto>();
        var now = DateTime.UtcNow;
        var currentTime = schedule.StartTime;
        var duration = TimeSpan.FromMinutes(schedule.SlotDurationMinutes);

        while (currentTime + duration <= schedule.EndTime)
        {
            var slotStart = dateUtc.Add(currentTime);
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
