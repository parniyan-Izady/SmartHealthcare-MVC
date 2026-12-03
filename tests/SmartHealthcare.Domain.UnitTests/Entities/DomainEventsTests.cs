using FluentAssertions;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.Enums;
using SmartHealthcare.Domain.Events.Appointments;
using SmartHealthcare.Domain.Events.Doctors;
using SmartHealthcare.Domain.Events.Patients;
using SmartHealthcare.Domain.ValueObjects;
using Xunit;

namespace SmartHealthcare.Domain.UnitTests.Entities;

public class DomainEventsTests
{
    [Fact]
    public void Appointment_Constructor_ShouldRaise_AppointmentBookedEvent()
    {
        var patientId = Guid.NewGuid();
        var doctorId = Guid.NewGuid();
        var range = new DateTimeRange(DateTime.UtcNow.AddHours(2), DateTime.UtcNow.AddHours(3));

        var appointment = new Appointment(patientId, doctorId, range, "Routine check");

        appointment.DomainEvents.Should().ContainSingle(e => e is AppointmentBookedEvent);
        var bookedEvent = appointment.DomainEvents.OfType<AppointmentBookedEvent>().Single();
        bookedEvent.AppointmentId.Should().Be(appointment.Id);
        bookedEvent.PatientId.Should().Be(patientId);
        bookedEvent.DoctorId.Should().Be(doctorId);
        bookedEvent.Reason.Should().Be("Routine check");
    }

    [Fact]
    public void Appointment_Cancel_ShouldRaise_AppointmentCancelledEvent()
    {
        var appointment = new Appointment(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new DateTimeRange(DateTime.UtcNow.AddHours(2), DateTime.UtcNow.AddHours(3)),
            "Checkup");
        appointment.ClearDomainEvents();

        appointment.Cancel("Cannot make it");

        appointment.DomainEvents.Should().ContainSingle(e => e is AppointmentCancelledEvent);
        var cancelledEvent = appointment.DomainEvents.OfType<AppointmentCancelledEvent>().Single();
        cancelledEvent.AppointmentId.Should().Be(appointment.Id);
        cancelledEvent.Reason.Should().Be("Cannot make it");
    }

    [Fact]
    public void Appointment_Reschedule_ShouldRaise_AppointmentRescheduledEvent()
    {
        var initialRange = new DateTimeRange(DateTime.UtcNow.AddHours(2), DateTime.UtcNow.AddHours(3));
        var newRange = new DateTimeRange(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(1).AddHours(1));
        var appointment = new Appointment(Guid.NewGuid(), Guid.NewGuid(), initialRange, "Checkup");
        appointment.ClearDomainEvents();

        appointment.Reschedule(newRange);

        appointment.DomainEvents.Should().ContainSingle(e => e is AppointmentRescheduledEvent);
        var rescheduledEvent = appointment.DomainEvents.OfType<AppointmentRescheduledEvent>().Single();
        rescheduledEvent.AppointmentId.Should().Be(appointment.Id);
        rescheduledEvent.OldStartUtc.Should().Be(initialRange.StartUtc);
        rescheduledEvent.NewStartUtc.Should().Be(newRange.StartUtc);
    }

    [Fact]
    public void Appointment_Complete_ShouldRaise_AppointmentCompletedEvent()
    {
        var appointment = new Appointment(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new DateTimeRange(DateTime.UtcNow.AddHours(2), DateTime.UtcNow.AddHours(3)),
            "Checkup");
        appointment.ClearDomainEvents();

        appointment.Complete();

        appointment.DomainEvents.Should().ContainSingle(e => e is AppointmentCompletedEvent);
    }

    [Fact]
    public void Appointment_MarkNoShow_ShouldRaise_AppointmentMarkedNoShowEvent()
    {
        var appointment = new Appointment(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new DateTimeRange(DateTime.UtcNow.AddHours(2), DateTime.UtcNow.AddHours(3)),
            "Checkup");
        appointment.ClearDomainEvents();

        appointment.MarkNoShow();

        appointment.DomainEvents.Should().ContainSingle(e => e is AppointmentMarkedNoShowEvent);
    }

    [Fact]
    public void Appointment_MarkNeedsRescheduling_ShouldRaise_AppointmentMarkedNeedsReschedulingEvent()
    {
        var appointment = new Appointment(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new DateTimeRange(DateTime.UtcNow.AddHours(2), DateTime.UtcNow.AddHours(3)),
            "Checkup");
        appointment.ClearDomainEvents();

        appointment.MarkNeedsRescheduling("Doctor unavailable");

        appointment.DomainEvents.Should().ContainSingle(e => e is AppointmentMarkedNeedsReschedulingEvent);
        var evt = appointment.DomainEvents.OfType<AppointmentMarkedNeedsReschedulingEvent>().Single();
        evt.Reason.Should().Be("Doctor unavailable");
    }

    [Fact]
    public void Doctor_AddTimeOff_ShouldRaise_DoctorTimeOffScheduledEvent()
    {
        var doctor = new Doctor(
            Guid.NewGuid(), "Ali", "Rezaei", new Email("ali@hospital.com"), new PhoneNumber("09123456789"),
            new MedicalLicenseNumber("MED-12345"), "Cardiology", new Money(100m), new Address("Clinic 101"));

        doctor.SetSchedule(DayOfWeek.Monday, new TimeSlot(new TimeSpan(9, 0, 0), new TimeSpan(13, 0, 0), 20));
        doctor.ClearDomainEvents();

        var mondayDate = new DateTime(2026, 10, 26, 0, 0, 0, DateTimeKind.Utc); // Monday
        doctor.AddTimeOff(mondayDate, "Holiday");

        doctor.DomainEvents.Should().ContainSingle(e => e is DoctorTimeOffScheduledEvent);
        var evt = doctor.DomainEvents.OfType<DoctorTimeOffScheduledEvent>().Single();
        evt.DoctorId.Should().Be(doctor.Id);
        evt.DateUtc.Should().Be(mondayDate);
        evt.Reason.Should().Be("Holiday");
    }

    [Fact]
    public void Doctor_RemoveTimeOff_ShouldRaise_DoctorTimeOffCancelledEvent()
    {
        var doctor = new Doctor(
            Guid.NewGuid(), "Ali", "Rezaei", new Email("ali@hospital.com"), new PhoneNumber("09123456789"),
            new MedicalLicenseNumber("MED-12345"), "Cardiology", new Money(100m), new Address("Clinic 101"));

        doctor.SetSchedule(DayOfWeek.Monday, new TimeSlot(new TimeSpan(9, 0, 0), new TimeSpan(13, 0, 0), 20));
        var mondayDate = new DateTime(2026, 10, 26, 0, 0, 0, DateTimeKind.Utc);
        doctor.AddTimeOff(mondayDate, "Holiday");
        doctor.ClearDomainEvents();

        doctor.RemoveTimeOff(mondayDate);

        doctor.DomainEvents.Should().ContainSingle(e => e is DoctorTimeOffCancelledEvent);
    }

    [Fact]
    public void Doctor_UpdateDetails_WhenFeeChanges_ShouldRaise_DoctorConsultationFeeChangedEvent()
    {
        var doctor = new Doctor(
            Guid.NewGuid(), "Ali", "Rezaei", new Email("ali@hospital.com"), new PhoneNumber("09123456789"),
            new MedicalLicenseNumber("MED-12345"), "Cardiology", new Money(100m), new Address("Clinic 101"));
        doctor.ClearDomainEvents();

        doctor.UpdateDetails("Cardiology", new Money(150m), new Address("Clinic 101"));

        doctor.DomainEvents.Should().ContainSingle(e => e is DoctorConsultationFeeChangedEvent);
        var evt = doctor.DomainEvents.OfType<DoctorConsultationFeeChangedEvent>().Single();
        evt.OldAmount.Should().Be(100m);
        evt.NewAmount.Should().Be(150m);
    }

    [Fact]
    public void Patient_Constructor_ShouldRaise_PatientRegisteredEvent()
    {
        var identityUserId = Guid.NewGuid();
        var patient = new Patient(
            identityUserId, "Sara", "Ahmadi", new Email("sara@gmail.com"),
            new PhoneNumber("09129876543"), new NationalCode("0012345678"),
            new DateTime(1995, 5, 10), Gender.Female);

        patient.DomainEvents.Should().ContainSingle(e => e is PatientRegisteredEvent);
        var evt = patient.DomainEvents.OfType<PatientRegisteredEvent>().Single();
        evt.PatientId.Should().Be(patient.Id);
        evt.IdentityUserId.Should().Be(identityUserId);
        evt.NationalCode.Should().Be("0012345678");
    }

    [Fact]
    public void Patient_UpdateMedicalInfo_ShouldRaise_PatientMedicalInfoUpdatedEvent()
    {
        var patient = new Patient(
            Guid.NewGuid(), "Sara", "Ahmadi", new Email("sara@gmail.com"),
            new PhoneNumber("09129876543"), new NationalCode("0012345678"),
            new DateTime(1995, 5, 10), Gender.Female);
        patient.ClearDomainEvents();

        patient.UpdateMedicalInfo("INS-999", "A+");

        patient.DomainEvents.Should().ContainSingle(e => e is PatientMedicalInfoUpdatedEvent);
        var evt = patient.DomainEvents.OfType<PatientMedicalInfoUpdatedEvent>().Single();
        evt.MedicalInsuranceNumber.Should().Be("INS-999");
        evt.BloodGroup.Should().Be("A+");
    }
}
