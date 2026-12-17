using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalResearchers.Entities;

namespace NationalResearchers.Data.Configurations;

public class ResearchSpecialtyConfiguration : IEntityTypeConfiguration<ResearchSpecialty>
{
    public void Configure(EntityTypeBuilder<ResearchSpecialty> builder)
    {
        builder.ToTable("ResearchSpecialties");

        builder.HasKey(x => x.ResearchSpecialtyId);

        builder.Property(x => x.SpecialtyName)
            .HasMaxLength(200);

        builder.Property(x => x.SpecialtyDescription)
            .HasMaxLength(2000);

        builder.Property(x => x.AvailabilityStatus)
            .HasMaxLength(50);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasIndex(x => x.SpecialtyName)
            .IsUnique()
            .HasFilter("\"SpecialtyName\" IS NOT NULL AND \"SpecialtyName\" <> ''");
    }
}
