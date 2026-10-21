using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Mappings;
using SmartHealthcare.Application.Repositories;

namespace SmartHealthcare.Application.Features.Doctors.Queries.SearchDoctorsBySpecialty;

public class SearchDoctorsBySpecialtyQueryHandler : IQueryHandler<SearchDoctorsBySpecialtyQuery, IReadOnlyList<DoctorResponse>>
{
    private readonly IDoctorRepository _doctorRepository;

    public SearchDoctorsBySpecialtyQueryHandler(IDoctorRepository doctorRepository)
    {
        _doctorRepository = doctorRepository;
    }

    public async Task<IReadOnlyList<DoctorResponse>> Handle(SearchDoctorsBySpecialtyQuery request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Specialty))
        {
            return Array.Empty<DoctorResponse>();
        }

        var doctors = await _doctorRepository.SearchBySpecialtyAsync(request.Specialty, cancellationToken);
        return doctors.Select(d => d.ToResponse()).ToList();
    }
}
