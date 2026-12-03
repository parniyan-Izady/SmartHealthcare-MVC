using FluentAssertions;
using Moq;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Application.Features.DoctorSchedules.Queries.GetDoctorTimeOffs;
using SmartHealthcare.Application.Repositories;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.ValueObjects;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.DoctorSchedules.Queries.GetDoctorTimeOffs;

public class GetDoctorTimeOffsQueryHandlerTests
{
    private readonly Mock<IDoctorRepository> _doctorRepositoryMock = new();
    private readonly GetDoctorTimeOffsQueryHandler _handler;

    public GetDoctorTimeOffsQueryHandlerTests()
    {
        _handler = new GetDoctorTimeOffsQueryHandler(_doctorRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WhenDoctorNotFound_ShouldThrowDoctorNotFoundException()
    {
        var doctorId = Guid.NewGuid();
        _doctorRepositoryMock
            .Setup(x => x.GetWithSchedulesAndTimeOffsAsync(doctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Doctor?)null);

        var query = new GetDoctorTimeOffsQuery(doctorId);
        var act = () => _handler.Handle(query, CancellationToken.None);

        await act.Should().ThrowAsync<DoctorNotFoundException>();
    }

    [Fact]
    public async Task Handle_WhenDoctorFound_ShouldReturnTimeOffs()
    {
        var doctor = new Doctor(
            Guid.NewGuid(), "Ali", "Rezaei", new Email("ali@hospital.com"), new PhoneNumber("09123456789"),
            new MedicalLicenseNumber("MED-12345"), "Cardiology", new Money(100m), new Address("Clinic 101"));

        var targetDate = new DateTime(2026, 10, 23, 0, 0, 0, DateTimeKind.Utc);
        doctor.AddSchedule(targetDate.DayOfWeek, new TimeSlot(new TimeSpan(8, 0, 0), new TimeSpan(12, 0, 0), 30));
        doctor.AddTimeOff(targetDate, "Vacation");

        _doctorRepositoryMock
            .Setup(x => x.GetWithSchedulesAndTimeOffsAsync(doctor.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        var query = new GetDoctorTimeOffsQuery(doctor.Id);
        var result = await _handler.Handle(query, CancellationToken.None);

        result.Should().HaveCount(1);
        result[0].Reason.Should().Be("Vacation");
        result[0].DoctorId.Should().Be(doctor.Id);
    }
}
