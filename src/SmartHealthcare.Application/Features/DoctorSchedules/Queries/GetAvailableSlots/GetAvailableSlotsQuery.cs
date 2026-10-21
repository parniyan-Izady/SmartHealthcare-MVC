using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.DTOs;

namespace SmartHealthcare.Application.Features.DoctorSchedules.Queries.GetAvailableSlots;

public record GetAvailableSlotsQuery(Guid DoctorId, DateTime Date) : IQuery<DoctorAvailabilityDto>;
