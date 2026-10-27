using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.Enums;
using SmartHealthcare.Domain.Exceptions;

namespace SmartHealthcare.Application.Features.DoctorSchedules.Commands.SetDoctorTimeOff;

public class SetDoctorTimeOffCommandHandler : ICommandHandler<SetDoctorTimeOffCommand, Guid>
{
    private readonly IDoctorRepository _doctorRepository;
    private readonly IAppointmentRepository _appointmentRepository;

    public SetDoctorTimeOffCommandHandler(
        IDoctorRepository doctorRepository,
        IAppointmentRepository appointmentRepository)
    {
        _doctorRepository = doctorRepository;
        _appointmentRepository = appointmentRepository;
    }

    public async Task<Guid> Handle(SetDoctorTimeOffCommand request, CancellationToken cancellationToken)
    {
        var doctor = await _doctorRepository.GetWithSchedulesAndTimeOffsAsync(request.DoctorId, cancellationToken);
        if (doctor is null)
        {
            throw new DoctorNotFoundException(request.DoctorId);
        }

        var timeOff = doctor.AddTimeOff(request.DateUtc, request.Reason);
        _doctorRepository.Update(doctor);

        var appointments = await _appointmentRepository.GetDoctorAppointmentsForDateAsync(
            request.DoctorId,
            request.DateUtc,
            cancellationToken);

        foreach (var appointment in appointments.Where(a => a.Status == AppointmentStatus.Scheduled))
        {
            appointment.MarkNeedsRescheduling("تغییر برنامه حضور پزشک / هماهنگی مجدد با بیمار");
            _appointmentRepository.Update(appointment);
        }

        return timeOff.Id;
    }
}

