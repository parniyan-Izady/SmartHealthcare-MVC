using SmartHealthcare.Application.Common.CQRS;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Domain.Enums;

namespace SmartHealthcare.Application.Features.DoctorSchedules.Commands.DeleteDoctorSchedule;

public class DeleteDoctorScheduleCommandHandler : ICommandHandler<DeleteDoctorScheduleCommand, bool>
{
    private readonly IDoctorScheduleRepository _scheduleRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly ICurrentUserService _currentUserService;

    public DeleteDoctorScheduleCommandHandler(
        IDoctorScheduleRepository scheduleRepository,
        IDoctorRepository doctorRepository,
        ICurrentUserService currentUserService)
    {
        _scheduleRepository = scheduleRepository;
        _doctorRepository = doctorRepository;
        _currentUserService = currentUserService;
    }

    public async Task<bool> Handle(DeleteDoctorScheduleCommand request, CancellationToken cancellationToken)
    {
        var doctor = await _doctorRepository.GetByIdAsync(request.DoctorId, cancellationToken);
        if (doctor is null) throw new DoctorNotFoundException(request.DoctorId);

        var isStaff = _currentUserService.IsInRole(UserRole.SuperAdmin, UserRole.Admin);
        if (!isStaff && doctor.IdentityUserId != _currentUserService.UserId)
            throw new ForbiddenAccessException("You can only manage your own schedule.");

        return await _scheduleRepository.DeleteByDoctorAndDayAsync(request.DoctorId, request.DayOfWeek, cancellationToken);
    }
}
