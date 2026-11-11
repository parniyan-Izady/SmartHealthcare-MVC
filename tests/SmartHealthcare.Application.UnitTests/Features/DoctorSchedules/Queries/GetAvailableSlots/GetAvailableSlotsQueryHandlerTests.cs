using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Features.DoctorSchedules.Queries.GetAvailableSlots;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.Enums;
using SmartHealthcare.Domain.ValueObjects;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.DoctorSchedules.Queries.GetAvailableSlots;

public class GetAvailableSlotsQueryHandlerTests
{
    private readonly Mock<IDoctorRepository> _doctorRepositoryMock = new();
    private readonly Mock<IAppointmentRepository> _appointmentRepositoryMock = new();
    private readonly Mock<ILogger<GetAvailableSlotsQueryHandler>> _loggerMock = new();
    private readonly GetAvailableSlotsQueryHandler _handler;

    public GetAvailableSlotsQueryHandlerTests()
    {
        _handler = new GetAvailableSlotsQueryHandler(
            _doctorRepositoryMock.Object,
            _appointmentRepositoryMock.Object,
            _loggerMock.Object);
    }

    private static Doctor CreateDoctor(Guid? doctorId = null)
    {
        return new Doctor(
            doctorId ?? Guid.NewGuid(),
            "John",
            "Smith",
            new Email("dr.smith@example.com"),
            new PhoneNumber("+123456789"),
            new MedicalLicenseNumber("LIC-12345"),
            "Cardiology",
            new Money(150m),
            new Address("Office 101"));
    }

    [Fact]
    public async Task Handle_WhenDoctorDoesNotExist_ShouldThrowNotFoundException()
    {
        var doctorId = Guid.NewGuid();
        _doctorRepositoryMock.Setup(r => r.GetWithSchedulesAndTimeOffsAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Doctor?)null);

        var query = new GetAvailableSlotsQuery(doctorId, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)));

        var act = () => _handler.Handle(query, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_WhenDoctorIsOnTimeOff_ShouldReturnIsTimeOffTrueAndNoSlots()
    {
        var doctorId = Guid.NewGuid();
        var doctor = CreateDoctor(doctorId);
        var targetDate = DateTime.UtcNow.Date.AddDays(3);
        var targetDateOnly = DateOnly.FromDateTime(targetDate);

        doctor.AddSchedule(targetDate.DayOfWeek, new TimeSlot(new TimeSpan(9, 0, 0), new TimeSpan(17, 0, 0), 30));
        doctor.AddTimeOff(targetDate, "Vacation");

        _doctorRepositoryMock.Setup(r => r.GetWithSchedulesAndTimeOffsAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        var query = new GetAvailableSlotsQuery(doctorId, targetDateOnly);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.IsTimeOff.Should().BeTrue();
        result.HasSchedule.Should().BeFalse();
        result.Slots.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_WhenDoctorHasNoScheduleForDay_ShouldReturnHasScheduleFalseAndNoSlots()
    {
        var doctorId = Guid.NewGuid();
        var doctor = CreateDoctor(doctorId);
        var targetDate = DateTime.UtcNow.Date.AddDays(2);
        var targetDateOnly = DateOnly.FromDateTime(targetDate);

        _doctorRepositoryMock.Setup(r => r.GetWithSchedulesAndTimeOffsAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        var query = new GetAvailableSlotsQuery(doctorId, targetDateOnly);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.HasSchedule.Should().BeFalse();
        result.IsTimeOff.Should().BeFalse();
        result.Slots.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_WhenDoctorHasActiveSchedule_ShouldGenerateSlotsCorrectly()
    {
        var doctorId = Guid.NewGuid();
        var doctor = CreateDoctor(doctorId);
        var targetDate = DateTime.UtcNow.Date.AddDays(4);
        var targetDateOnly = DateOnly.FromDateTime(targetDate);

        doctor.AddSchedule(
            targetDate.DayOfWeek,
            new TimeSlot(new TimeSpan(9, 0, 0), new TimeSpan(10, 0, 0), 20));

        _doctorRepositoryMock.Setup(r => r.GetWithSchedulesAndTimeOffsAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        _appointmentRepositoryMock.Setup(r => r.GetDoctorAppointmentsForDateAsync(doctorId, targetDate, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Appointment>());

        var query = new GetAvailableSlotsQuery(doctorId, targetDateOnly);

        var result = await _handler.Handle(query, CancellationToken.None);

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
        var doctorId = Guid.NewGuid();
        var doctor = CreateDoctor(doctorId);
        var targetDate = DateTime.UtcNow.Date.AddDays(5);
        var targetDateOnly = DateOnly.FromDateTime(targetDate);

        doctor.AddSchedule(
            targetDate.DayOfWeek,
            new TimeSlot(new TimeSpan(9, 0, 0), new TimeSpan(10, 0, 0), 20));

        _doctorRepositoryMock.Setup(r => r.GetWithSchedulesAndTimeOffsAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        var bookedAppointment = new Appointment(
            Guid.NewGuid(),
            doctorId,
            new DateTimeRange(targetDate.AddHours(9).AddMinutes(20), targetDate.AddHours(9).AddMinutes(40)),
            "General checkup");

        _appointmentRepositoryMock.Setup(r => r.GetDoctorAppointmentsForDateAsync(doctorId, targetDate, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Appointment> { bookedAppointment });

        var query = new GetAvailableSlotsQuery(doctorId, targetDateOnly);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.Slots.Should().HaveCount(3);
        result.Slots[0].IsAvailable.Should().BeTrue();
        result.Slots[1].IsAvailable.Should().BeFalse();
        result.Slots[2].IsAvailable.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_WhenAppointmentIsCancelled_CorrespondingSlotShouldRemainAvailable()
    {
        var doctorId = Guid.NewGuid();
        var doctor = CreateDoctor(doctorId);
        var targetDate = DateTime.UtcNow.Date.AddDays(6);
        var targetDateOnly = DateOnly.FromDateTime(targetDate);

        doctor.AddSchedule(
            targetDate.DayOfWeek,
            new TimeSlot(new TimeSpan(9, 0, 0), new TimeSpan(10, 0, 0), 30));

        _doctorRepositoryMock.Setup(r => r.GetWithSchedulesAndTimeOffsAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        var cancelledAppointment = new Appointment(
            Guid.NewGuid(),
            doctorId,
            new DateTimeRange(targetDate.AddHours(9), targetDate.AddHours(9).AddMinutes(30)),
            "Checkup");
        cancelledAppointment.Cancel("Patient could not attend");

        _appointmentRepositoryMock.Setup(r => r.GetDoctorAppointmentsForDateAsync(doctorId, targetDate, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Appointment> { cancelledAppointment });

        var query = new GetAvailableSlotsQuery(doctorId, targetDateOnly);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.Slots.Should().HaveCount(2);
        result.Slots[0].IsAvailable.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_WhenDoctorHasMultipleSchedulesOnSameDay_ShouldGenerateSlotsFromAllSchedules()
    {
        var doctorId = Guid.NewGuid();
        var doctor = CreateDoctor(doctorId);
        var targetDate = DateTime.UtcNow.Date.AddDays(7);
        var targetDateOnly = DateOnly.FromDateTime(targetDate);

        // شیفت صبح: 09:00 تا 10:00 (اسلات‌های 30 دقیقه‌ای -> 2 اسلات)
        doctor.AddSchedule(
            targetDate.DayOfWeek,
            new TimeSlot(new TimeSpan(9, 0, 0), new TimeSpan(10, 0, 0), 30));

        // شیفت عصر: 16:00 تا 17:00 (اسلات‌های 30 دقیقه‌ای -> 2 اسلات)
        doctor.AddSchedule(
            targetDate.DayOfWeek,
            new TimeSlot(new TimeSpan(16, 0, 0), new TimeSpan(17, 0, 0), 30));

        _doctorRepositoryMock.Setup(r => r.GetWithSchedulesAndTimeOffsAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        _appointmentRepositoryMock.Setup(r => r.GetDoctorAppointmentsForDateAsync(doctorId, targetDate, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Appointment>());

        var query = new GetAvailableSlotsQuery(doctorId, targetDateOnly);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.HasSchedule.Should().BeTrue();
        result.IsTimeOff.Should().BeFalse();
        // مجموعاً باید ۴ اسلات (۲ تا صبح و ۲ تا عصر) وجود داشته باشد
        result.Slots.Should().HaveCount(4);
        result.Slots[0].StartUtc.Should().Be(targetDate.AddHours(9));
        result.Slots[1].StartUtc.Should().Be(targetDate.AddHours(9).AddMinutes(30));
        result.Slots[2].StartUtc.Should().Be(targetDate.AddHours(16));
        result.Slots[3].StartUtc.Should().Be(targetDate.AddHours(16).AddMinutes(30));
    }
}
