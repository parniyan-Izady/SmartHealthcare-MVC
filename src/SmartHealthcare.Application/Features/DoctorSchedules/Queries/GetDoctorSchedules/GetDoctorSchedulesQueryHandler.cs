using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Repositories;

namespace SmartHealthcare.Application.Features.DoctorSchedules.Queries.GetDoctorSchedules;

public class GetDoctorSchedulesQueryHandler : IQueryHandler<GetDoctorSchedulesQuery, IReadOnlyList<DoctorScheduleDto>>
{
    private readonly IDoctorScheduleRepository _scheduleRepository;

    public GetDoctorSchedulesQueryHandler(IDoctorScheduleRepository scheduleRepository)
    {
        _scheduleRepository = scheduleRepository;
    }

    public async Task<IReadOnlyList<DoctorScheduleDto>> Handle(GetDoctorSchedulesQuery request, CancellationToken cancellationToken)
    {
        var schedules = await _scheduleRepository.GetByDoctorIdAsync(request.DoctorId, cancellationToken);

        return schedules.Select(s => new DoctorScheduleDto(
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
