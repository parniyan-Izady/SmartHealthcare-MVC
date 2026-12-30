using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Domain.Entities;

namespace SmartHealthcare.Application.Repositories;

public interface IPatientRepository : IGenericRepository<Patient>
{
    Task<Patient?> GetByNationalCodeAsync(string nationalCode, CancellationToken cancellationToken = default);
    Task<Patient?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Patient?> GetWithAppointmentsAsync(Guid patientId, CancellationToken cancellationToken = default);
    Task<Patient?> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PatientReportDto>> GetPatientReportsAsync(string? searchTerm = null, Guid? doctorId = null, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<PatientReportDto> Items, int TotalCount)> GetPagedPatientReportsAsync(string? searchTerm, Guid? doctorId, int page, int pageSize, CancellationToken cancellationToken = default);
}
