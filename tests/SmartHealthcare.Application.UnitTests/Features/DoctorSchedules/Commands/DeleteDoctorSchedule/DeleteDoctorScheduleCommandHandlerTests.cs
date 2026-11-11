using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.Features.DoctorSchedules.Commands.DeleteDoctorSchedule;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.Enums;
using SmartHealthcare.Domain.ValueObjects;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.DoctorSchedules.Commands.DeleteDoctorSchedule;

public class DeleteDoctorScheduleCommandHandlerTests
{
    private readonly Mock<IDoctorRepository> _doctorRepositoryMock = new();
    private readonly Mock<ICurrentUserService> _currentUserServiceMock = new();
    private readonly Mock<ILogger<DeleteDoctorScheduleCommandHandler>> _loggerMock = new();
    private readonly DeleteDoctorScheduleCommandHandler _handler;

    public DeleteDoctorScheduleCommandHandlerTests()
    {
        _handler = new DeleteDoctorScheduleCommandHandler(
            _doctorRepositoryMock.Object,
            _currentUserServiceMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_WhenDoctorNotFound_ShouldThrowDoctorNotFoundException()
    {
        var doctorId = Guid.NewGuid();
        var scheduleId = Guid.NewGuid();

        _doctorRepositoryMock
            .Setup(x => x.GetWithSchedulesAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Doctor?)null);

        var act = () => _handler.Handle(new DeleteDoctorScheduleCommand(doctorId, scheduleId), CancellationToken.None);

        await act.Should().ThrowAsync<DoctorNotFoundException>();
    }

    [Fact]
    public async Task Handle_WhenUserIsNotStaffAndNotOwnerDoctor_ShouldThrowDoctorNotFoundException()
    {
        var doctorId = Guid.NewGuid();
        var scheduleId = Guid.NewGuid();
        var doctorUserId = Guid.NewGuid();
        var differentUserId = Guid.NewGuid();

        var doctor = new Doctor(
            doctorUserId,
            "John",
            "Doe",
            new Email("john@example.com"),
            new PhoneNumber("+1234567890"),
            new MedicalLicenseNumber("LIC-12345"),
            "Cardiology",
            new Money(150m),
            new Address("123 Hospital St"));

        _doctorRepositoryMock
            .Setup(x => x.GetWithSchedulesAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        _currentUserServiceMock
            .Setup(x => x.IsInRole(UserRole.SuperAdmin, UserRole.Admin))
            .Returns(false);

        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(differentUserId);

        var act = () => _handler.Handle(new DeleteDoctorScheduleCommand(doctorId, scheduleId), CancellationToken.None);

        await act.Should().ThrowAsync<DoctorNotFoundException>();
    }

    [Fact]
    public async Task Handle_WhenValidOwnerDoctor_ShouldRemoveSpecificSchedule()
    {
        var doctorId = Guid.NewGuid();
        var doctorUserId = Guid.NewGuid();

        var doctor = new Doctor(
            doctorUserId,
            "John",
            "Doe",
            new Email("john@example.com"),
            new PhoneNumber("+1234567890"),
            new MedicalLicenseNumber("LIC-12345"),
            "Cardiology",
            new Money(150m),
            new Address("123 Hospital St"));

        var slot = new TimeSlot(new TimeSpan(9, 0, 0), new TimeSpan(12, 0, 0), 30);
        var schedule = doctor.SetSchedule(DayOfWeek.Monday, slot);

        _doctorRepositoryMock
            .Setup(x => x.GetWithSchedulesAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        _currentUserServiceMock
            .Setup(x => x.IsInRole(UserRole.SuperAdmin, UserRole.Admin))
            .Returns(false);

        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(doctorUserId);

        var result = await _handler.Handle(new DeleteDoctorScheduleCommand(doctorId, schedule.Id), CancellationToken.None);

        result.Should().BeTrue();
        _doctorRepositoryMock.Verify(x => x.Update(doctor), Times.Once);
        schedule.IsDeleted.Should().BeTrue();
    }
}
