using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Domain.Entities;

namespace SmartHealthcare.Application.Repositories;

public interface IDoctorScheduleRepository : IGenericRepository<DoctorSchedule>
{
    Task<IReadOnlyList<DoctorSchedule>> GetByDoctorIdAsync(Guid doctorId, CancellationToken ct = default);
    Task<DoctorSchedule?> GetByDoctorAndDayAsync(Guid doctorId, DayOfWeek day, CancellationToken ct = default);
    Task<bool> DeleteByDoctorAndDayAsync(Guid doctorId, DayOfWeek day, CancellationToken ct = default);
    Task<DoctorTimeOff?> GetTimeOffAsync(Guid doctorId, DateTime dateUtc, CancellationToken ct = default);
    Task<IReadOnlyList<DoctorTimeOff>> GetTimeOffsByDoctorAsync(Guid doctorId, DateTime fromUtc, DateTime toUtc, CancellationToken ct = default);
    Task AddTimeOffAsync(DoctorTimeOff timeOff, CancellationToken ct = default);
    Task RemoveTimeOffAsync(Guid timeOffId, CancellationToken ct = default);
}
