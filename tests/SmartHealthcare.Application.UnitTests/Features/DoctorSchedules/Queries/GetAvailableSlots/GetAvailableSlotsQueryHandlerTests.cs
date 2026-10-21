using FluentAssertions;
using Moq;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Features.DoctorSchedules.Queries.GetAvailableSlots;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.Enums;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.DoctorSchedules.Queries.GetAvailableSlots;

public class GetAvailableSlotsQueryHandlerTests
{
    private readonly Mock<IDoctorScheduleRepository> _scheduleRepositoryMock = new();
    private readonly Mock<IDoctorRepository> _doctorRepositoryMock = new();
    private readonly Mock<IAppointmentRepository> _appointmentRepositoryMock = new();
    private readonly GetAvailableSlotsQueryHandler _handler;

    public GetAvailableSlotsQueryHandlerTests()
    {
        _handler = new GetAvailableSlotsQueryHandler(
            _scheduleRepositoryMock.Object,
            _doctorRepositoryMock.Object,
            _appointmentRepositoryMock.Object);
    }

    private static Doctor CreateDoctor(Guid doctorId)
    {
        return new Doctor(
            Guid.NewGuid(),
            "John",
            "Smith",
            "dr.smith@example.com",
            "+123456789",
            "LIC-12345",
            "Cardiology",
            150m,
            "Office 101");
    }

    [Fact]
    public async Task Handle_WhenDoctorDoesNotExist_ShouldThrowNotFoundException()
    {
        // Arrange
        var doctorId = Guid.NewGuid();
        _doctorRepositoryMock.Setup(r => r.GetByIdAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Doctor?)null);

        var query = new GetAvailableSlotsQuery(doctorId, DateTime.UtcNow.AddDays(1));

        // Act
        var act = () => _handler.Handle(query, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_WhenDoctorIsOnTimeOff_ShouldReturnIsTimeOffTrueAndNoSlots()
    {
        // Arrange
        var doctorId = Guid.NewGuid();
        var doctor = CreateDoctor(doctorId);
        var targetDate = DateTime.UtcNow.Date.AddDays(3);

        _doctorRepositoryMock.Setup(r => r.GetByIdAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        var timeOff = new DoctorTimeOff(doctorId, targetDate, "Vacation");
        _scheduleRepositoryMock.Setup(r => r.GetTimeOffAsync(doctorId, targetDate, It.IsAny<CancellationToken>()))
            .ReturnsAsync(timeOff);

        var query = new GetAvailableSlotsQuery(doctorId, targetDate);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsTimeOff.Should().BeTrue();
        result.HasSchedule.Should().BeFalse();
        result.Slots.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_WhenDoctorHasNoScheduleForDay_ShouldReturnHasScheduleFalseAndNoSlots()
    {
        // Arrange
        var doctorId = Guid.NewGuid();
        var doctor = CreateDoctor(doctorId);
        var targetDate = DateTime.UtcNow.Date.AddDays(2);

        _doctorRepositoryMock.Setup(r => r.GetByIdAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);
        _scheduleRepositoryMock.Setup(r => r.GetTimeOffAsync(doctorId, targetDate, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DoctorTimeOff?)null);
        _scheduleRepositoryMock.Setup(r => r.GetByDoctorAndDayAsync(doctorId, targetDate.DayOfWeek, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DoctorSchedule?)null);

        var query = new GetAvailableSlotsQuery(doctorId, targetDate);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.HasSchedule.Should().BeFalse();
        result.IsTimeOff.Should().BeFalse();
        result.Slots.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_WhenDoctorHasActiveSchedule_ShouldGenerateSlotsCorrectly()
    {
        // Arrange: شیفت ۹ تا ۱۰ با اسلات‌های ۲۰ دقیقه‌ای => ۳ اسلات تولید می‌شود
        var doctorId = Guid.NewGuid();
        var doctor = CreateDoctor(doctorId);
        var targetDate = DateTime.UtcNow.Date.AddDays(4);

        _doctorRepositoryMock.Setup(r => r.GetByIdAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);
        _scheduleRepositoryMock.Setup(r => r.GetTimeOffAsync(doctorId, targetDate, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DoctorTimeOff?)null);

        var schedule = new DoctorSchedule(
            doctorId,
            targetDate.DayOfWeek,
            new TimeSpan(9, 0, 0),
            new TimeSpan(10, 0, 0),
            20);

        _scheduleRepositoryMock.Setup(r => r.GetByDoctorAndDayAsync(doctorId, targetDate.DayOfWeek, It.IsAny<CancellationToken>()))
            .ReturnsAsync(schedule);

        _appointmentRepositoryMock.Setup(r => r.GetDoctorAppointmentsForDateAsync(doctorId, targetDate, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Appointment>());

        var query = new GetAvailableSlotsQuery(doctorId, targetDate);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.HasSchedule.Should().BeTrue();
        result.IsTimeOff.Should().BeFalse();
        result.Slots.Should().HaveCount(3);
        result.Slots.Should().OnlyContain(s => s.IsAvailable);
        result.Slots[0].StartUtc.Should().Be(targetDate.AddHours(9));
        result.Slots[0].EndUtc.Should().Be(targetDate.AddHours(9).AddMinutes(20));
        result.Slots[1].StartUtc.Should().Be(targetDate.AddHours(9).AddMinutes(20));
        result.Slots[2].StartUtc.Should().Be(targetDate.AddHours(9).AddMinutes(40));
    }

    [Fact]
    public async Task Handle_WhenAnAppointmentIsBooked_CorrespondingSlotShouldBeUnavailable()
    {
        // Arrange
        var doctorId = Guid.NewGuid();
        var doctor = CreateDoctor(doctorId);
        var targetDate = DateTime.UtcNow.Date.AddDays(5);

        _doctorRepositoryMock.Setup(r => r.GetByIdAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);
        _scheduleRepositoryMock.Setup(r => r.GetTimeOffAsync(doctorId, targetDate, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DoctorTimeOff?)null);

        var schedule = new DoctorSchedule(
            doctorId,
            targetDate.DayOfWeek,
            new TimeSpan(9, 0, 0),
            new TimeSpan(10, 0, 0),
            20);

        _scheduleRepositoryMock.Setup(r => r.GetByDoctorAndDayAsync(doctorId, targetDate.DayOfWeek, It.IsAny<CancellationToken>()))
            .ReturnsAsync(schedule);

        // نوبت رزرو شده برای اسلات دوم (09:20 تا 09:40)
        var bookedAppointment = new Appointment(
            Guid.NewGuid(),
            doctorId,
            targetDate.AddHours(9).AddMinutes(20),
            targetDate.AddHours(9).AddMinutes(40),
            "General checkup");

        _appointmentRepositoryMock.Setup(r => r.GetDoctorAppointmentsForDateAsync(doctorId, targetDate, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Appointment> { bookedAppointment });

        var query = new GetAvailableSlotsQuery(doctorId, targetDate);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Slots.Should().HaveCount(3);
        result.Slots[0].IsAvailable.Should().BeTrue();
        result.Slots[1].IsAvailable.Should().BeFalse(); // رزرو شده
        result.Slots[2].IsAvailable.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_WhenAppointmentIsCancelled_CorrespondingSlotShouldRemainAvailable()
    {
        // Arrange
        var doctorId = Guid.NewGuid();
        var doctor = CreateDoctor(doctorId);
        var targetDate = DateTime.UtcNow.Date.AddDays(6);

        _doctorRepositoryMock.Setup(r => r.GetByIdAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);
        _scheduleRepositoryMock.Setup(r => r.GetTimeOffAsync(doctorId, targetDate, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DoctorTimeOff?)null);

        var schedule = new DoctorSchedule(
            doctorId,
            targetDate.DayOfWeek,
            new TimeSpan(9, 0, 0),
            new TimeSpan(10, 0, 0),
            30);

        _scheduleRepositoryMock.Setup(r => r.GetByDoctorAndDayAsync(doctorId, targetDate.DayOfWeek, It.IsAny<CancellationToken>()))
            .ReturnsAsync(schedule);

        // نوبت لغو شده
        var cancelledAppointment = new Appointment(
            Guid.NewGuid(),
            doctorId,
            targetDate.AddHours(9),
            targetDate.AddHours(9).AddMinutes(30),
            "Checkup");
        cancelledAppointment.Cancel("Patient could not attend");

        _appointmentRepositoryMock.Setup(r => r.GetDoctorAppointmentsForDateAsync(doctorId, targetDate, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Appointment> { cancelledAppointment });

        var query = new GetAvailableSlotsQuery(doctorId, targetDate);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert: اسلات اول نباید مسدود باشد چون نوبت لغو شده
        result.Slots.Should().HaveCount(2);
        result.Slots[0].IsAvailable.Should().BeTrue();
    }
}
