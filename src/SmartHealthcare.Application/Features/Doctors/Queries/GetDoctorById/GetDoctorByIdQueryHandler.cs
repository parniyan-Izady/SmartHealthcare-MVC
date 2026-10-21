using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Mappings;
using SmartHealthcare.Application.Repositories;

namespace SmartHealthcare.Application.Features.Doctors.Queries.GetDoctorById;

public class GetDoctorByIdQueryHandler : IQueryHandler<GetDoctorByIdQuery, DoctorResponse?>
{
    private readonly IDoctorRepository _doctorRepository;

    public GetDoctorByIdQueryHandler(IDoctorRepository doctorRepository)
    {
        _doctorRepository = doctorRepository;
    }

    public async Task<DoctorResponse?> Handle(GetDoctorByIdQuery request, CancellationToken cancellationToken)
    {
        var doctor = await _doctorRepository.GetWithDetailsAsync(request.Id, cancellationToken);
        if (doctor is null)
        {
            return null;
        }

        return doctor.ToResponse();
    }
}
