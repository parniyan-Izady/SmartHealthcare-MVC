using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Infrastructure.Identity;

namespace SmartHealthcare.Infrastructure.Persistence.Configurations;

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.ToTable("Patients");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.FirstName).IsRequired().HasMaxLength(50);
        builder.Property(p => p.LastName).IsRequired().HasMaxLength(50);
        builder.Property(p => p.Email)
            .HasConversion(
                email => email.Value,
                value => new SmartHealthcare.Domain.ValueObjects.Email(value))
            .IsRequired()
            .HasMaxLength(150);

        builder.OwnsOne(p => p.NationalCode, nc =>
        {
            nc.Property(n => n.Value)
                .HasColumnName("NationalCode")
                .IsRequired()
                .HasMaxLength(10);

            nc.HasIndex(n => n.Value)
                .HasDatabaseName("IX_Patients_NationalCode")
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");
        });
        builder.Navigation(p => p.NationalCode).IsRequired();

        builder.OwnsOne(p => p.PhoneNumber, pn =>
        {
            pn.Property(p => p.Value)
                .HasColumnName("PhoneNumber")
                .IsRequired()
                .HasMaxLength(20);
        });
        builder.Navigation(p => p.PhoneNumber).IsRequired();

        builder.Property(p => p.Gender).HasConversion<string>().HasMaxLength(10);

        builder.HasOne<ApplicationUser>()
               .WithOne()
               .HasForeignKey<Patient>(p => p.IdentityUserId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
