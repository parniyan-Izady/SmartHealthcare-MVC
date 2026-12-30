using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Mappings;
using SmartHealthcare.Application.Repositories;

namespace SmartHealthcare.Application.Features.Doctors.Queries.GetPagedDoctors;

public class GetPagedDoctorsQueryHandler : IQueryHandler<GetPagedDoctorsQuery, PagedResult<DoctorResponse>>
{
    private readonly IDoctorRepository _doctorRepository;

    public GetPagedDoctorsQueryHandler(IDoctorRepository doctorRepository)
    {
        _doctorRepository = doctorRepository;
    }

    public async Task<PagedResult<DoctorResponse>> Handle(GetPagedDoctorsQuery request, CancellationToken cancellationToken)
    {
        int pageNumber = request.Page > 0 ? request.Page : 1;
        int size = request.PageSize > 0 ? Math.Min(request.PageSize, 100) : 10;

        var (items, totalCount) = await _doctorRepository.GetPagedDoctorsAsync(
            request.Specialty,
            request.SearchTerm,
            request.IsActive,
            pageNumber,
            size,
            request.SortBy ?? "LastName",
            request.SortOrder ?? "asc",
            cancellationToken);

        var dtos = items.Select(d => d.ToResponse()).ToList();
        return new PagedResult<DoctorResponse>(dtos, totalCount, pageNumber, size);
    }
}
