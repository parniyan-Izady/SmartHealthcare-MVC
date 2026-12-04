using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartHealthcare.Domain.Entities;

namespace SmartHealthcare.Infrastructure.Persistence.Configurations;

public class DoctorTimeOffConfiguration : IEntityTypeConfiguration<DoctorTimeOff>
{
    public void Configure(EntityTypeBuilder<DoctorTimeOff> builder)
    {
        builder.ToTable("DoctorTimeOffs");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.DateUtc).IsRequired();
        builder.Property(t => t.Reason).HasMaxLength(200);

        builder.HasIndex(t => new { t.DoctorId, t.DateUtc })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasOne(t => t.Doctor)
            .WithMany(d => d.TimeOffs)
            .HasForeignKey(t => t.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
