using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.DTOs;

namespace SmartHealthcare.Application.Features.DoctorSchedules.Queries.GetDoctorSchedules;

public record GetDoctorSchedulesQuery(Guid DoctorId) : IQuery<IReadOnlyList<DoctorScheduleDto>>;
