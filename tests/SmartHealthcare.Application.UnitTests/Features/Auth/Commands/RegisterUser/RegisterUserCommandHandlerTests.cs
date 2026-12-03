using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Features.Auth.Commands.RegisterUser;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.Enums;
using SmartHealthcare.Domain.Exceptions;
using SmartHealthcare.Domain.ValueObjects;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.Auth.Commands.RegisterUser;

public class RegisterUserCommandHandlerTests
{
    private readonly Mock<IIdentityService> _identityServiceMock = new();
    private readonly Mock<IPatientRepository> _patientRepositoryMock = new();
    private readonly Mock<ILogger<RegisterUserCommandHandler>> _loggerMock = new();
    private readonly RegisterUserCommandHandler _handler;

    public RegisterUserCommandHandlerTests()
    {
        _handler = new RegisterUserCommandHandler(
            _identityServiceMock.Object,
            _patientRepositoryMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_WhenRegisteringPatient_ShouldCreateIdentityUserAndPatientEntity()
    {
        var userId = Guid.NewGuid();
        var command = new RegisterUserCommand(
            "Sara",
            "Ahmadi",
            "sara@example.com",
            "Password123",
            UserRole.Patient,
            "+989121234567",
            "1234567890",
            new DateTime(1995, 5, 10, 0, 0, 0, DateTimeKind.Utc),
            Gender.Female);

        _identityServiceMock
            .Setup(x => x.GetUserByEmailAsync(command.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserDto?)null);

        _patientRepositoryMock
            .Setup(x => x.GetByNationalCodeAsync("1234567890", It.IsAny<CancellationToken>()))
            .ReturnsAsync((Patient?)null);

        _identityServiceMock
            .Setup(x => x.CreateUserAsync(command.Email, command.Password, UserRole.Patient, It.IsAny<CancellationToken>()))
            .ReturnsAsync((true, userId, Array.Empty<string>()));

        _identityServiceMock
            .Setup(x => x.GetUserByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UserDto(userId, command.Email, UserRole.Patient, true));

        var result = await _handler.Handle(command, CancellationToken.None);

        result.UserId.Should().Be(userId);
        result.Email.Should().Be(command.Email);
        _patientRepositoryMock.Verify(
            x => x.AddAsync(
                It.Is<Patient>(p =>
                    p.IdentityUserId == userId &&
                    p.FirstName == "Sara" &&
                    p.LastName == "Ahmadi" &&
                    p.NationalCode.Value == "1234567890" &&
                    p.PhoneNumber.Value == "+989121234567"),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenNationalCodeAlreadyExists_ShouldThrowDuplicateNationalCodeException()
    {
        var command = new RegisterUserCommand(
            "Sara",
            "Ahmadi",
            "sara@example.com",
            "Password123",
            UserRole.Patient,
            "+989121234567",
            "1234567890",
            new DateTime(1995, 5, 10, 0, 0, 0, DateTimeKind.Utc),
            Gender.Female);

        _identityServiceMock
            .Setup(x => x.GetUserByEmailAsync(command.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserDto?)null);

        var existingPatient = new Patient(
            Guid.NewGuid(),
            "Existing",
            "Patient",
            new Email("other@example.com"),
            new PhoneNumber("+989120000000"),
            new NationalCode("1234567890"),
            new DateTime(1990, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            Gender.Male);

        _patientRepositoryMock
            .Setup(x => x.GetByNationalCodeAsync("1234567890", It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingPatient);

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<DuplicateNationalCodeException>();
        _identityServiceMock.Verify(
            x => x.CreateUserAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UserRole>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
