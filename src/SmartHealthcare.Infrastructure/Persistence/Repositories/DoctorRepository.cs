using Microsoft.EntityFrameworkCore;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Infrastructure.Persistence.DbContext;

namespace SmartHealthcare.Infrastructure.Persistence.Repositories;

public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
{
    public DoctorRepository(ApplicationDbContext dbContext) : base(dbContext) { }

    public async Task<Doctor?> GetByLicenseNumberAsync(string licenseNumber, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(licenseNumber))
        {
            return null;
        }

        var trimmed = licenseNumber.Trim();
        return await _dbContext.Doctors
            .FirstOrDefaultAsync(d => d.MedicalLicenseNumber.Value == trimmed && !d.IsDeleted, cancellationToken);
    }

    public async Task<Doctor?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Doctors
            .FirstOrDefaultAsync(d => d.IdentityUserId == userId && !d.IsDeleted, cancellationToken);
    }

    public async Task<Doctor?> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Doctors
            .Include(d => d.Appointments)
            .FirstOrDefaultAsync(d => d.Id == id && !d.IsDeleted, cancellationToken);
    }

    public async Task<Doctor?> GetWithSchedulesAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Doctors
            .Include(d => d.Schedules.Where(s => !s.IsDeleted))
            .FirstOrDefaultAsync(d => d.Id == id && !d.IsDeleted, cancellationToken);
    }

    public async Task<Doctor?> GetWithSchedulesAndTimeOffsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Doctors
            .Include(d => d.Schedules.Where(s => !s.IsDeleted))
            .Include(d => d.TimeOffs.Where(t => !t.IsDeleted))
            .FirstOrDefaultAsync(d => d.Id == id && !d.IsDeleted, cancellationToken);
    }

    public async Task<(IReadOnlyList<Doctor> Items, int TotalCount)> GetPagedDoctorsAsync(
        string? specialty,
        string? searchTerm,
        bool? isActive,
        int page,
        int pageSize,
        string? sortBy,
        string? sortOrder,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Doctors.AsQueryable();

        if (isActive.HasValue)
        {
            query = isActive.Value
                ? query.Where(d => !d.IsDeleted)
                : query.Where(d => d.IsDeleted);
        }
        else
        {
            query = query.Where(d => !d.IsDeleted);
        }

        if (!string.IsNullOrWhiteSpace(specialty))
        {
            var spec = specialty.Trim().ToLower();
            query = query.Where(d => d.MedicalSpecialty.ToLower().Contains(spec));
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim().ToLower();
            query = query.Where(d =>
                d.FirstName.ToLower().Contains(term) ||
                d.LastName.ToLower().Contains(term) ||
                (d.FirstName + " " + d.LastName).ToLower().Contains(term) ||
                d.MedicalSpecialty.ToLower().Contains(term) ||
                d.MedicalLicenseNumber.Value.ToLower().Contains(term));
        }

        bool isDescending = string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase);

        query = (sortBy?.ToLower()) switch
        {
            "lastname" => isDescending
                ? query.OrderByDescending(d => d.LastName).ThenByDescending(d => d.FirstName)
                : query.OrderBy(d => d.LastName).ThenBy(d => d.FirstName),
            "firstname" => isDescending
                ? query.OrderByDescending(d => d.FirstName).ThenByDescending(d => d.LastName)
                : query.OrderBy(d => d.FirstName).ThenBy(d => d.LastName),
            "specialty" => isDescending ? query.OrderByDescending(d => d.MedicalSpecialty) : query.OrderBy(d => d.MedicalSpecialty),
            "consultationfee" => isDescending ? query.OrderByDescending(d => d.ConsultationFee) : query.OrderBy(d => d.ConsultationFee),
            _ => isDescending ? query.OrderByDescending(d => d.CreatedAtUtc) : query.OrderBy(d => d.CreatedAtUtc),
        };

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}
