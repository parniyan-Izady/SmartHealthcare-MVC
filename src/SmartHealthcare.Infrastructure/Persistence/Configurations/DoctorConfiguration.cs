using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Infrastructure.Identity;

namespace SmartHealthcare.Infrastructure.Persistence.Configurations;

public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
{
    public void Configure(EntityTypeBuilder<Doctor> builder)
    {
        builder.ToTable("Doctors");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.FirstName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(d => d.LastName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(d => d.Email)
            .HasConversion(
                email => email.Value,
                value => new SmartHealthcare.Domain.ValueObjects.Email(value))
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(d => d.PhoneNumber)
            .HasConversion(
                phone => phone.Value,
                value => new SmartHealthcare.Domain.ValueObjects.PhoneNumber(value))
            .IsRequired()
            .HasMaxLength(20);

        builder.OwnsOne(d => d.MedicalLicenseNumber, ml =>
        {
            ml.Property(m => m.Value)
                .HasColumnName("MedicalLicenseNumber")
                .IsRequired()
                .HasMaxLength(30);

            ml.HasIndex(m => m.Value)
                .HasDatabaseName("IX_Doctors_MedicalLicenseNumber")
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");
        });
        builder.Navigation(d => d.MedicalLicenseNumber).IsRequired();

        builder.Property(d => d.MedicalSpecialty)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(d => d.MedicalSpecialty);

        builder.Property(d => d.ConsultationFee)
            .HasConversion(
                fee => fee.Amount,
                value => new SmartHealthcare.Domain.ValueObjects.Money(value, "IRR"))
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(d => d.OfficeAddress)
            .HasConversion(
                address => address.ToString(),
                value => new SmartHealthcare.Domain.ValueObjects.Address(value))
            .IsRequired()
            .HasMaxLength(200);

        builder.HasOne<ApplicationUser>()
            .WithOne()
            .HasForeignKey<Doctor>(d => d.IdentityUserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(d => d.Appointments)
            .WithOne(a => a.Doctor)
            .HasForeignKey(a => a.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Navigation(d => d.Schedules)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Navigation(d => d.TimeOffs)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
