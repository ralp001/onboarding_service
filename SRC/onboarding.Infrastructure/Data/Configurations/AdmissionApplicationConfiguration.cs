using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Onboarding.Domain.Entities;

namespace Onboarding.Infrastructure.Data.Configurations
{
    public class AdmissionApplicationConfiguration : IEntityTypeConfiguration<AdmissionApplication>
    {
        public void Configure(EntityTypeBuilder<AdmissionApplication> builder)
        {
            // Primary Key
            builder.HasKey(a => a.Id);

            // Constraints and Indices
            builder.Property(a => a.ReferenceNumber)
                .IsRequired()
                .HasMaxLength(50);

            // Ensure reference number is unique for quick lookup (for GetApplicationStatusQuery)
            builder.HasIndex(a => a.ReferenceNumber).IsUnique();

            // Relationships

            // Application has a collection of Documents (One-to-Many)
            builder.HasMany(a => a.Documents)
                   .WithOne(d => d.Application)
                   .HasForeignKey(d => d.ApplicationId)
                   .OnDelete(DeleteBehavior.Cascade); // If application is deleted, documents are too.

            // Application optionally results in one Student profile (One-to-One)
            builder.HasOne(a => a.AdmittedStudent)
                   .WithOne(s => s.Application)
                   .HasForeignKey<Student>(s => s.ApplicationId)
                   .IsRequired(false); // An Application doesn't necessarily have a Student yet (until admitted)
        }
    }
}