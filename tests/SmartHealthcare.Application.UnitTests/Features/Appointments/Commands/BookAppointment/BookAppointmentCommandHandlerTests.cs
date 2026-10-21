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
        // Arrange
        var patientId = Guid.NewGuid();
        _patientRepositoryMock.Setup(r => r.GetByIdAsync(patientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Patient?)null);

        var command = new BookAppointmentCommand(
            patientId, Guid.NewGuid(), DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(1).AddMinutes(30), "Checkup");

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_WhenUserHasNoPermissionForPatient_ShouldThrowForbiddenAccessException()
    {
        // Arrange
        var patientUserId = Guid.NewGuid();
        var patient = new Patient(patientUserId, "John", "Doe", "john@example.com", "+123", "0012345678", new DateTime(1990, 1, 1), Gender.Male);

        _patientRepositoryMock.Setup(r => r.GetByIdAsync(patient.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(patient);

        _currentUserServiceMock.Setup(u => u.IsInRole(UserRole.SuperAdmin, UserRole.Admin, UserRole.Receptionist))
            .Returns(false);
        _currentUserServiceMock.Setup(u => u.UserId)
            .Returns(Guid.NewGuid()); // کاربری غیر از این بیمار

        var command = new BookAppointmentCommand(
            patient.Id, Guid.NewGuid(), DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(1).AddMinutes(30), "Checkup");

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ForbiddenAccessException>();
    }

    [Fact]
    public async Task Handle_WhenDoctorNotFound_ShouldThrowNotFoundException()
    {
        // Arrange
        var patientUserId = Guid.NewGuid();
        var patient = new Patient(patientUserId, "John", "Doe", "john@example.com", "+123", "0012345678", new DateTime(1990, 1, 1), Gender.Male);

        _patientRepositoryMock.Setup(r => r.GetByIdAsync(patient.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(patient);

        _currentUserServiceMock.Setup(u => u.IsInRole(UserRole.SuperAdmin, UserRole.Admin, UserRole.Receptionist))
            .Returns(true);

        var doctorId = Guid.NewGuid();
        _doctorRepositoryMock.Setup(r => r.GetWithDetailsAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Doctor?)null);

        var command = new BookAppointmentCommand(
            patient.Id, doctorId, DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(1).AddMinutes(30), "Checkup");

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_WhenOverlappingAppointmentExists_ShouldThrowDoctorScheduleConflictException()
    {
        // Arrange
        var patientUserId = Guid.NewGuid();
        var patient = new Patient(patientUserId, "John", "Doe", "john@example.com", "+123", "0012345678", new DateTime(1990, 1, 1), Gender.Male);
        var doctor = new Doctor(Guid.NewGuid(), "Jane", "Smith", "jane@example.com", "+123", "LIC-001", "Cardio", 100m, "Clinic");

        _patientRepositoryMock.Setup(r => r.GetByIdAsync(patient.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(patient);

        _currentUserServiceMock.Setup(u => u.IsInRole(UserRole.SuperAdmin, UserRole.Admin, UserRole.Receptionist))
            .Returns(true);

        _doctorRepositoryMock.Setup(r => r.GetWithDetailsAsync(doctor.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        var startTime = DateTime.UtcNow.Date.AddDays(1).AddHours(10);
        var endTime = startTime.AddMinutes(30);

        // نوبت موجود در همان بازه
        var existing = new Appointment(Guid.NewGuid(), doctor.Id, startTime, endTime, "Previous visit");

        _appointmentRepositoryMock.Setup(r => r.GetDoctorAppointmentsForDateAsync(doctor.Id, startTime, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Appointment> { existing });

        var command = new BookAppointmentCommand(patient.Id, doctor.Id, startTime, endTime, "New visit");

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<DoctorScheduleConflictException>();
    }

    [Fact]
    public async Task Handle_WhenNoConflict_ShouldBookAppointmentAndReturnResponse()
    {
        // Arrange
        var patientUserId = Guid.NewGuid();
        var patient = new Patient(patientUserId, "John", "Doe", "john@example.com", "+123", "0012345678", new DateTime(1990, 1, 1), Gender.Male);
        var doctor = new Doctor(Guid.NewGuid(), "Jane", "Smith", "jane@example.com", "+123", "LIC-001", "Cardio", 100m, "Clinic");

        _patientRepositoryMock.Setup(r => r.GetByIdAsync(patient.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(patient);

        _currentUserServiceMock.Setup(u => u.IsInRole(UserRole.SuperAdmin, UserRole.Admin, UserRole.Receptionist))
            .Returns(true);

        _doctorRepositoryMock.Setup(r => r.GetWithDetailsAsync(doctor.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        var startTime = DateTime.UtcNow.Date.AddDays(1).AddHours(11);
        var endTime = startTime.AddMinutes(30);

        _appointmentRepositoryMock.Setup(r => r.GetDoctorAppointmentsForDateAsync(doctor.Id, startTime, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Appointment>());

        var command = new BookAppointmentCommand(patient.Id, doctor.Id, startTime, endTime, "Annual checkup");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.PatientId.Should().Be(patient.Id);
        result.DoctorId.Should().Be(doctor.Id);
        result.StartUtc.Should().Be(startTime);
        result.EndUtc.Should().Be(endTime);
        result.ReasonForVisit.Should().Be("Annual checkup");

        _appointmentRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Appointment>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
