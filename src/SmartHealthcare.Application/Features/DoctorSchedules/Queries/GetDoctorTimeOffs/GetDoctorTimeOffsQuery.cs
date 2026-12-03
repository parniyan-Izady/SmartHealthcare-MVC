using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.DTOs;

namespace SmartHealthcare.Application.Features.DoctorSchedules.Queries.GetDoctorTimeOffs;

public record GetDoctorTimeOffsQuery(Guid DoctorId) : IQuery<IReadOnlyList<DoctorTimeOffDto>>;
