using ClinicsManagement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicsManagement.Configurations;

public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
{
    public void Configure(EntityTypeBuilder<Doctor> builder)
    {
        builder.HasOne(d => d.Clinic)
            .WithMany(c => c.Doctors)
            .HasForeignKey(d => d.ClinicId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(d => d.Email).IsUnique();
        builder.HasIndex(d => d.Phone).IsUnique();


        builder.Property(d => d.FullName).IsRequired().HasMaxLength(100);
        builder.Property(d => d.Email).IsRequired().HasMaxLength(100);
        builder.Property(d => d.Phone).IsRequired().HasMaxLength(20);
        builder.Property(d => d.Title).IsRequired().HasMaxLength(20).HasConversion<string>();
        builder.Property(d => d.YearsOfExperience).IsRequired();
    }
}

      