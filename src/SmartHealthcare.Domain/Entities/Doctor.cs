using SmartHealthcare.Domain.Common;
using SmartHealthcare.Domain.Exceptions;
using SmartHealthcare.Domain.ValueObjects;

namespace SmartHealthcare.Domain.Entities;

public class Doctor : BaseEntity
{
    public Guid IdentityUserId { get; private set; }
    public string FirstName { get; private set; } = default!;
    public string LastName { get; private set; } = default!;
    public string Email { get; private set; } = default!;
    public string PhoneNumber { get; private set; } = default!;
    public string MedicalLicenseNumber { get; private set; } = default!;
    public string MedicalSpecialty { get; private set; } = default!;
    public Money ConsultationFee { get; private set; } = default!;
    public string OfficeAddress { get; private set; } = default!;

    public ICollection<Appointment> Appointments { get; private set; } = new List<Appointment>();
    public ICollection<DoctorSchedule> Schedules { get; private set; } = new List<DoctorSchedule>();
    public ICollection<DoctorTimeOff> TimeOffs { get; private set; } = new List<DoctorTimeOff>();

    private Doctor() { }

    public Doctor(
        Guid identityUserId,
        string firstName,
        string lastName,
        string email,
        string phoneNumber,
        string licenseNumber,
        string specialty,
        Money consultationFee,
        string officeAddress)
    {
        if (string.IsNullOrWhiteSpace(licenseNumber))
        {
            throw new InvalidMedicalLicenseNumberException();
        }

        ArgumentNullException.ThrowIfNull(consultationFee);

        IdentityUserId = identityUserId;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        MedicalLicenseNumber = licenseNumber;
        MedicalSpecialty = specialty;
        ConsultationFee = consultationFee;
        OfficeAddress = officeAddress;
    }

    public Doctor(
        Guid identityUserId,
        string firstName,
        string lastName,
        string email,
        string phoneNumber,
        string licenseNumber,
        string specialty,
        decimal consultationFee,
        string officeAddress)
        : this(
            identityUserId,
            firstName,
            lastName,
            email,
            phoneNumber,
            licenseNumber,
            specialty,
            new Money(consultationFee),
            officeAddress)
    {
    }

    public void UpdateProfile(string firstName, string lastName, string email, string phoneNumber)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        MarkUpdated();
    }

    public void UpdateDetails(string specialty, Money consultationFee, string officeAddress)
    {
        ArgumentNullException.ThrowIfNull(consultationFee);

        MedicalSpecialty = specialty;
        ConsultationFee = consultationFee;
        OfficeAddress = officeAddress;
        MarkUpdated();
    }

    public void UpdateDetails(string specialty, decimal consultationFee, string officeAddress)
    {
        UpdateDetails(specialty, new Money(consultationFee), officeAddress);
    }
}
