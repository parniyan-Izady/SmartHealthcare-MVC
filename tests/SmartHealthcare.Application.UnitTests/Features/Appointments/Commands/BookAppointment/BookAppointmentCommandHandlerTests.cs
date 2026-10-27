using FluentAssertions;
using Moq;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Features.Appointments.Commands.BookAppointment;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.Enums;
using SmartHealthcare.Domain.Exceptions;
using SmartHealthcare.Domain.ValueObjects;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.Appointments.Commands.BookAppointment;

public class BookAppointmentCommandHandlerTests
{
    private readonly Mock<IAppointmentRepository> _appointmentRepositoryMock = new();
    private readonly Mock<IPatientRepository> _patientRepositoryMock = new();
    private readonly Mock<IDoctorRepository> _doctorRepositoryMock = new();
    private readonly Mock<ICurrentUserService> _currentUserServiceMock = new();
    private readonly BookAppointmentCommandHandler _handler;

    public BookAppointmentCommandHandlerTests()
    {
        _handler = new BookAppointmentCommandHandler(
            _appointmentRepositoryMock.Object,
            _patientRepositoryMock.Object,
            _doctorRepositoryMock.Object,
            _currentUserServiceMock.Object);
    }

    [Fact]
    public async Task Handle_WhenPatientNotFound_ShouldThrowNotFoundException()
    {
        var patientId = Guid.NewGuid();
        _patientRepositoryMock.Setup(r => r.GetByIdAsync(patientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Patient?)null);

        var command = new BookAppointmentCommand(
            patientId, Guid.NewGuid(), DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(1).AddMinutes(30), "Checkup");

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_WhenUserHasNoPermissionForPatient_ShouldThrowForbiddenAccessException()
    {
        var patientUserId = Guid.NewGuid();
        var patient = CreateTestPatient(patientUserId);

        _patientRepositoryMock.Setup(r => r.GetByIdAsync(patient.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(patient);

        _currentUserServiceMock.Setup(u => u.IsInRole(UserRole.SuperAdmin, UserRole.Admin, UserRole.Receptionist))
            .Returns(false);
        _currentUserServiceMock.Setup(u => u.UserId)
            .Returns(Guid.NewGuid());

        var command = new BookAppointmentCommand(
            patient.Id, Guid.NewGuid(), DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(1).AddMinutes(30), "Checkup");

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<ForbiddenAccessException>();
    }

    [Fact]
    public async Task Handle_WhenDoctorNotFound_ShouldThrowNotFoundException()
    {
        var patientUserId = Guid.NewGuid();
        var patient = CreateTestPatient(patientUserId);

        _patientRepositoryMock.Setup(r => r.GetByIdAsync(patient.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(patient);

        _currentUserServiceMock.Setup(u => u.IsInRole(UserRole.SuperAdmin, UserRole.Admin, UserRole.Receptionist))
            .Returns(true);

        var doctorId = Guid.NewGuid();
        _doctorRepositoryMock.Setup(r => r.GetWithSchedulesAndTimeOffsAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Doctor?)null);

        var command = new BookAppointmentCommand(
            patient.Id, doctorId, DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(1).AddMinutes(30), "Checkup");

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_WhenDoctorHasNoActiveScheduleOnDay_ShouldThrowDoctorNotAvailableOnDateException()
    {
        var patientUserId = Guid.NewGuid();
        var patient = CreateTestPatient(patientUserId);
        var doctor = CreateTestDoctor();

        _patientRepositoryMock.Setup(r => r.GetByIdAsync(patient.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(patient);
        _currentUserServiceMock.Setup(u => u.IsInRole(UserRole.SuperAdmin, UserRole.Admin, UserRole.Receptionist))
            .Returns(true);
        _doctorRepositoryMock.Setup(r => r.GetWithSchedulesAndTimeOffsAsync(doctor.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        var startTime = DateTime.UtcNow.Date.AddDays(1).AddHours(10);
        var endTime = startTime.AddMinutes(30);

        var command = new BookAppointmentCommand(patient.Id, doctor.Id, startTime, endTime, "Checkup");

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<DoctorNotAvailableOnDateException>();
    }

    [Fact]
    public async Task Handle_WhenAppointmentTimeOutsideScheduleHours_ShouldThrowDoctorNotAvailableAtTimeException()
    {
        var patientUserId = Guid.NewGuid();
        var patient = CreateTestPatient(patientUserId);
        var doctor = CreateTestDoctor();

        var appointmentDate = DateTime.UtcNow.Date.AddDays(1);
        doctor.AddSchedule(appointmentDate.DayOfWeek, new TimeSlot(new TimeSpan(9, 0, 0), new TimeSpan(17, 0, 0), 30));

        _patientRepositoryMock.Setup(r => r.GetByIdAsync(patient.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(patient);
        _currentUserServiceMock.Setup(u => u.IsInRole(UserRole.SuperAdmin, UserRole.Admin, UserRole.Receptionist))
            .Returns(true);
        _doctorRepositoryMock.Setup(r => r.GetWithSchedulesAndTimeOffsAsync(doctor.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        // 3:00 AM is way outside 09:00 - 17:00
        var startTime = appointmentDate.AddHours(3);
        var endTime = startTime.AddMinutes(30);

        var command = new BookAppointmentCommand(patient.Id, doctor.Id, startTime, endTime, "Early visit");

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<DoctorNotAvailableAtTimeException>();
    }

    [Fact]
    public async Task Handle_WhenDoctorIsOnTimeOff_ShouldThrowDoctorOnTimeOffException()
    {
        var patientUserId = Guid.NewGuid();
        var patient = CreateTestPatient(patientUserId);
        var doctor = CreateTestDoctor();

        var appointmentDate = DateTime.UtcNow.Date.AddDays(2);
        doctor.AddSchedule(appointmentDate.DayOfWeek, new TimeSlot(new TimeSpan(9, 0, 0), new TimeSpan(17, 0, 0), 30));
        doctor.AddTimeOff(appointmentDate, "Conference");

        _patientRepositoryMock.Setup(r => r.GetByIdAsync(patient.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(patient);
        _currentUserServiceMock.Setup(u => u.IsInRole(UserRole.SuperAdmin, UserRole.Admin, UserRole.Receptionist))
            .Returns(true);
        _doctorRepositoryMock.Setup(r => r.GetWithSchedulesAndTimeOffsAsync(doctor.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        var startTime = appointmentDate.AddHours(10);
        var endTime = startTime.AddMinutes(30);

        var command = new BookAppointmentCommand(patient.Id, doctor.Id, startTime, endTime, "Checkup");

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<DoctorOnTimeOffException>();
    }

    [Fact]
    public async Task Handle_WhenOverlappingAppointmentExists_ShouldThrowDoctorScheduleConflictException()
    {
        var patientUserId = Guid.NewGuid();
        var patient = CreateTestPatient(patientUserId);
        var doctor = CreateTestDoctor();

        var startTime = DateTime.UtcNow.Date.AddDays(1).AddHours(10);
        var endTime = startTime.AddMinutes(30);

        doctor.AddSchedule(startTime.DayOfWeek, new TimeSlot(new TimeSpan(8, 0, 0), new TimeSpan(18, 0, 0), 30));

        _patientRepositoryMock.Setup(r => r.GetByIdAsync(patient.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(patient);

        _currentUserServiceMock.Setup(u => u.IsInRole(UserRole.SuperAdmin, UserRole.Admin, UserRole.Receptionist))
            .Returns(true);

        _doctorRepositoryMock.Setup(r => r.GetWithSchedulesAndTimeOffsAsync(doctor.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        var existing = new Appointment(Guid.NewGuid(), doctor.Id, new DateTimeRange(startTime, endTime), "Previous visit");

        _appointmentRepositoryMock.Setup(r => r.GetDoctorAppointmentsForDateAsync(doctor.Id, startTime, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Appointment> { existing });

        var command = new BookAppointmentCommand(patient.Id, doctor.Id, startTime, endTime, "New visit");

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<DoctorScheduleConflictException>();
    }

    [Fact]
    public async Task Handle_WhenNoConflict_ShouldBookAppointmentAndReturnResponse()
    {
        var patientUserId = Guid.NewGuid();
        var patient = CreateTestPatient(patientUserId);
        var doctor = CreateTestDoctor();

        var startTime = DateTime.UtcNow.Date.AddDays(1).AddHours(11);
        var endTime = startTime.AddMinutes(30);

        doctor.AddSchedule(startTime.DayOfWeek, new TimeSlot(new TimeSpan(8, 0, 0), new TimeSpan(18, 0, 0), 30));

        _patientRepositoryMock.Setup(r => r.GetByIdAsync(patient.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(patient);

        _currentUserServiceMock.Setup(u => u.IsInRole(UserRole.SuperAdmin, UserRole.Admin, UserRole.Receptionist))
            .Returns(true);

        _doctorRepositoryMock.Setup(r => r.GetWithSchedulesAndTimeOffsAsync(doctor.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        _appointmentRepositoryMock.Setup(r => r.GetDoctorAppointmentsForDateAsync(doctor.Id, startTime, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Appointment>());

        var command = new BookAppointmentCommand(patient.Id, doctor.Id, startTime, endTime, "Annual checkup");

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.PatientId.Should().Be(patient.Id);
        result.DoctorId.Should().Be(doctor.Id);
        result.StartUtc.Should().Be(startTime);
        result.EndUtc.Should().Be(endTime);
        result.ReasonForVisit.Should().Be("Annual checkup");

        _appointmentRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Appointment>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    private static Patient CreateTestPatient(Guid userId) => new(
        userId,
        "John",
        "Doe",
        new Email("john@example.com"),
        new PhoneNumber("+1234567890"),
        new NationalCode("0012345678"),
        new DateTime(1990, 1, 1),
        Gender.Male);

    private static Doctor CreateTestDoctor(Guid? id = null) => new(
        id ?? Guid.NewGuid(),
        "Jane",
        "Smith",
        new Email("jane@example.com"),
        new PhoneNumber("+1234567890"),
        new MedicalLicenseNumber("LIC-001"),
        "Cardio",
        new Money(100m),
        new Address("Clinic"));
}
