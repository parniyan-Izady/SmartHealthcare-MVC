using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.Exceptions;

namespace SmartHealthcare.Application.Features.DoctorSchedules.Commands.SetDoctorTimeOff;

public class SetDoctorTimeOffCommandHandler : ICommandHandler<SetDoctorTimeOffCommand, Guid>
{
    private readonly IDoctorScheduleRepository _scheduleRepository;
    private readonly IDoctorRepository _doctorRepository;

    public SetDoctorTimeOffCommandHandler(
        IDoctorScheduleRepository scheduleRepository,
        IDoctorRepository doctorRepository)
    {
        _scheduleRepository = scheduleRepository;
        _doctorRepository = doctorRepository;
    }

    public async Task<Guid> Handle(SetDoctorTimeOffCommand request, CancellationToken cancellationToken)
    {
        var doctor = await _doctorRepository.GetByIdAsync(request.DoctorId, cancellationToken);
        if (doctor is null)
        {
            throw new DoctorNotFoundException(request.DoctorId);
        }

        var dateUtc = request.DateUtc.Date;
        var dayOfWeek = dateUtc.DayOfWeek;

        var activeSchedule = await _scheduleRepository.GetByDoctorAndDayAsync(request.DoctorId, dayOfWeek, cancellationToken);
        if (activeSchedule is null || !activeSchedule.IsActive)
        {
            throw new CannotSetTimeOffOnNonWorkingDayException(dayOfWeek, dateUtc);
        }

        var existingTimeOff = await _scheduleRepository.GetTimeOffAsync(request.DoctorId, dateUtc, cancellationToken);
        if (existingTimeOff is not null)
        {
            return existingTimeOff.Id;
        }

        var timeOff = new DoctorTimeOff(request.DoctorId, dateUtc, request.Reason);
        await _scheduleRepository.AddTimeOffAsync(timeOff, cancellationToken);

        return timeOff.Id;
    }
}
