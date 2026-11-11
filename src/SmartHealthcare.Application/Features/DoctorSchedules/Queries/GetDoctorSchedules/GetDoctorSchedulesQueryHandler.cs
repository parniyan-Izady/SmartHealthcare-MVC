using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Repositories;

namespace SmartHealthcare.Application.Features.DoctorSchedules.Queries.GetDoctorSchedules;

public class GetDoctorSchedulesQueryHandler : IQueryHandler<GetDoctorSchedulesQuery, IReadOnlyList<DoctorScheduleDto>>
{
    private readonly IDoctorRepository _doctorRepository;

    public GetDoctorSchedulesQueryHandler(IDoctorRepository doctorRepository)
    {
        _doctorRepository = doctorRepository;
    }

    public async Task<IReadOnlyList<DoctorScheduleDto>> Handle(GetDoctorSchedulesQuery request, CancellationToken cancellationToken)
    {
        var doctor = await _doctorRepository.GetWithSchedulesAsync(request.DoctorId, cancellationToken);
        if (doctor is null)
            throw new DoctorNotFoundException(request.DoctorId);

        return doctor.Schedules
            .Where(s => !s.IsDeleted)
            .OrderBy(s => s.DayOfWeek)
            .ThenBy(s => s.StartTime)
            .Select(s => new DoctorScheduleDto(
                s.Id,
                s.DoctorId,
                s.DayOfWeek.ToString(),
                s.StartTime.ToString(@"hh\:mm"),
                s.EndTime.ToString(@"hh\:mm"),
                s.SlotDurationMinutes,
                s.IsActive
            )).ToList();
    }
}
