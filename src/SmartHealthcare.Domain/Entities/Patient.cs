using SmartHealthcare.Domain.Common;
using SmartHealthcare.Domain.Enums;
using SmartHealthcare.Domain.Events.Patients;
using SmartHealthcare.Domain.Exceptions;
using SmartHealthcare.Domain.ValueObjects;

namespace SmartHealthcare.Domain.Entities;

public class Patient : BaseEntity, IAggregateRoot
{
    public Guid IdentityUserId { get; private set; }
    public string FirstName { get; private set; } = default!;
    public string LastName { get; private set; } = default!;
    public Email Email { get; private set; } = default!;
    public PhoneNumber PhoneNumber { get; private set; } = default!;
    public NationalCode NationalCode { get; private set; } = default!;
    public DateTime DateOfBirth { get; private set; }
    public Gender Gender { get; private set; }
    public string? MedicalInsuranceNumber { get; private set; }
    public string? BloodGroup { get; private set; }

    public ICollection<Appointment> Appointments { get; private set; } = new List<Appointment>();

    private Patient() { }

    public Patient(
        Guid identityUserId,
        string firstName,
        string lastName,
        Email email,
        PhoneNumber phoneNumber,
        NationalCode nationalCode,
        DateTime dateOfBirth,
        Gender gender,
        string? insuranceNumber = null,
        string? bloodGroup = null)
    {
        if (email is null) throw new InvalidEmailException();
        if (phoneNumber is null) throw new InvalidPhoneNumberException();
        if (nationalCode is null) throw new InvalidNationalCodeException();

        if (dateOfBirth > DateTime.UtcNow)
        {
            throw new InvalidDateOfBirthException(dateOfBirth);
        }

        IdentityUserId = identityUserId;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        NationalCode = nationalCode;
        DateOfBirth = dateOfBirth;
        Gender = gender;
        MedicalInsuranceNumber = insuranceNumber;
        BloodGroup = bloodGroup;

        AddDomainEvent(new PatientRegisteredEvent(
            Id,
            IdentityUserId,
            FirstName,
            LastName,
            Email.Value,
            PhoneNumber.Value,
            NationalCode.Value));
    }

    public void UpdateProfile(
        string firstName,
        string lastName,
        Email email,
        PhoneNumber phoneNumber,
        NationalCode? nationalCode = null,
        DateTime? dateOfBirth = null,
        Gender? gender = null)
    {
        if (email is null) throw new InvalidEmailException();
        if (phoneNumber is null) throw new InvalidPhoneNumberException();

        if (dateOfBirth.HasValue)
        {
            if (dateOfBirth.Value > DateTime.UtcNow)
            {
                throw new InvalidDateOfBirthException(dateOfBirth.Value);
            }
            DateOfBirth = dateOfBirth.Value;
        }

        if (gender.HasValue)
        {
            Gender = gender.Value;
        }

        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        if (nationalCode is not null)
        {
            NationalCode = nationalCode;
        }
        MarkUpdated();

        AddDomainEvent(new PatientContactInfoUpdatedEvent(
            Id,
            FirstName,
            LastName,
            Email.Value,
            PhoneNumber.Value));
    }

    public void UpdateMedicalInfo(string? insuranceNumber, string? bloodGroup)
    {
        MedicalInsuranceNumber = insuranceNumber;
        BloodGroup = bloodGroup;
        MarkUpdated();

        AddDomainEvent(new PatientMedicalInfoUpdatedEvent(
            Id,
            MedicalInsuranceNumber,
            BloodGroup));
    }
}
