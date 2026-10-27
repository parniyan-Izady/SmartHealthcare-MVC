using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Domain.Enums;

namespace SmartHealthcare.Application.Features.DoctorSchedules.Commands.DeleteDoctorSchedule;

public class DeleteDoctorScheduleCommandHandler : ICommandHandler<DeleteDoctorScheduleCommand, bool>
{
    private readonly IDoctorRepository _doctorRepository;
    private readonly ICurrentUserService _currentUserService;

    public DeleteDoctorScheduleCommandHandler(
        IDoctorRepository doctorRepository,
        ICurrentUserService currentUserService)
    {
        _doctorRepository = doctorRepository;
        _currentUserService = currentUserService;
    }

    public async Task<bool> Handle(DeleteDoctorScheduleCommand request, CancellationToken cancellationToken)
    {
        var doctor = await _doctorRepository.GetWithSchedulesAsync(request.DoctorId, cancellationToken);
        if (doctor is null) throw new DoctorNotFoundException(request.DoctorId);

        var isStaff = _currentUserService.IsInRole(UserRole.SuperAdmin, UserRole.Admin);
        if (!isStaff && doctor.IdentityUserId != _currentUserService.UserId)
            throw new ForbiddenAccessException("You can only manage your own schedule.");

        var removed = doctor.RemoveSchedule(request.DayOfWeek);
        if (removed)
        {
            _doctorRepository.Update(doctor);
        }

        return removed;
    }
}
