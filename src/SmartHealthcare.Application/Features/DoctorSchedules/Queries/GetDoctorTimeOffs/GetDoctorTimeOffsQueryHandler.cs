using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Repositories;

namespace SmartHealthcare.Application.Features.DoctorSchedules.Queries.GetDoctorTimeOffs;

public class GetDoctorTimeOffsQueryHandler : IQueryHandler<GetDoctorTimeOffsQuery, IReadOnlyList<DoctorTimeOffDto>>
{
    private readonly IDoctorRepository _doctorRepository;

    public GetDoctorTimeOffsQueryHandler(IDoctorRepository doctorRepository)
    {
        _doctorRepository = doctorRepository;
    }

    public async Task<IReadOnlyList<DoctorTimeOffDto>> Handle(GetDoctorTimeOffsQuery request, CancellationToken cancellationToken)
    {
        var doctor = await _doctorRepository.GetWithSchedulesAndTimeOffsAsync(request.DoctorId, cancellationToken);
        if (doctor is null)
        {
            throw new DoctorNotFoundException(request.DoctorId);
        }

        return doctor.TimeOffs
            .Where(t => !t.IsDeleted)
            .OrderBy(t => t.DateUtc)
            .Select(t => new DoctorTimeOffDto(t.Id, t.DoctorId, t.DateUtc, t.Reason))
            .ToList();
    }
}
