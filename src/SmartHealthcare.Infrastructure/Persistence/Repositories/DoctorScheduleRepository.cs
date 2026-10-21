using Microsoft.EntityFrameworkCore;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Infrastructure.Persistence.DbContext;

namespace SmartHealthcare.Infrastructure.Persistence.Repositories;

public class DoctorScheduleRepository : GenericRepository<DoctorSchedule>, IDoctorScheduleRepository
{
    public DoctorScheduleRepository(ApplicationDbContext dbContext) : base(dbContext) { }

    public async Task<IReadOnlyList<DoctorSchedule>> GetByDoctorIdAsync(Guid doctorId, CancellationToken ct = default)
    {
        return await _dbContext.DoctorSchedules
            .Where(s => s.DoctorId == doctorId && !s.IsDeleted)
            .OrderBy(s => s.DayOfWeek)
            .ToListAsync(ct);
    }

    public async Task<DoctorSchedule?> GetByDoctorAndDayAsync(Guid doctorId, DayOfWeek day, CancellationToken ct = default)
    {
        return await _dbContext.DoctorSchedules
            .FirstOrDefaultAsync(s => s.DoctorId == doctorId && s.DayOfWeek == day && !s.IsDeleted, ct);
    }

    public async Task<bool> DeleteByDoctorAndDayAsync(Guid doctorId, DayOfWeek day, CancellationToken ct = default)
    {
        var schedule = await GetByDoctorAndDayAsync(doctorId, day, ct);
        if (schedule is null) return false;
        schedule.MarkDeleted();
        _dbContext.DoctorSchedules.Update(schedule);
        return true;
    }

    public async Task<DoctorTimeOff?> GetTimeOffAsync(Guid doctorId, DateTime dateUtc, CancellationToken ct = default)
    {
        var date = dateUtc.Date;
        return await _dbContext.DoctorTimeOffs
            .FirstOrDefaultAsync(t => t.DoctorId == doctorId && t.DateUtc == date && !t.IsDeleted, ct);
    }

    public async Task<IReadOnlyList<DoctorTimeOff>> GetTimeOffsByDoctorAsync(Guid doctorId, DateTime fromUtc, DateTime toUtc, CancellationToken ct = default)
    {
        return await _dbContext.DoctorTimeOffs
            .Where(t => t.DoctorId == doctorId && t.DateUtc >= fromUtc.Date && t.DateUtc <= toUtc.Date && !t.IsDeleted)
            .OrderBy(t => t.DateUtc)
            .ToListAsync(ct);
    }

    public async Task AddTimeOffAsync(DoctorTimeOff timeOff, CancellationToken ct = default)
    {
        await _dbContext.DoctorTimeOffs.AddAsync(timeOff, ct);
    }

    public async Task RemoveTimeOffAsync(Guid timeOffId, CancellationToken ct = default)
    {
        var timeOff = await _dbContext.DoctorTimeOffs.FindAsync([timeOffId], ct);
        if (timeOff is not null)
        {
            timeOff.MarkDeleted();
            _dbContext.DoctorTimeOffs.Update(timeOff);
        }
    }
}
