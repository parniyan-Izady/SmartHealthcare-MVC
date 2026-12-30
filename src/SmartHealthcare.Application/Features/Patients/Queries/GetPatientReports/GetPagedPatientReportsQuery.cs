using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Repositories;

namespace SmartHealthcare.Application.Features.Patients.Queries.GetPatientReports;

public record GetPagedPatientReportsQuery(
    string? SearchTerm = null,
    Guid? DoctorId = null,
    int Page = 1,
    int PageSize = 10
) : IQuery<PagedResult<PatientReportDto>>;

public class GetPagedPatientReportsQueryHandler : IQueryHandler<GetPagedPatientReportsQuery, PagedResult<PatientReportDto>>
{
    private readonly IPatientRepository _patientRepository;

    public GetPagedPatientReportsQueryHandler(IPatientRepository patientRepository)
    {
        _patientRepository = patientRepository;
    }

    public async Task<PagedResult<PatientReportDto>> Handle(
        GetPagedPatientReportsQuery request,
        CancellationToken cancellationToken)
    {
        var page = request.Page > 0 ? request.Page : 1;
        var pageSize = request.PageSize > 0 ? Math.Min(request.PageSize, 100) : 10;

        var (items, totalCount) = await _patientRepository.GetPagedPatientReportsAsync(
            request.SearchTerm,
            request.DoctorId,
            page,
            pageSize,
            cancellationToken);

        return new PagedResult<PatientReportDto>(items, totalCount, page, pageSize);
    }
}
