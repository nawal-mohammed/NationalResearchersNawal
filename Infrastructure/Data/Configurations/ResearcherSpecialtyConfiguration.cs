using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalResearchers.Entities;

namespace NationalResearchers.Data.Configurations;

public class ResearcherSpecialtyConfiguration
    : IEntityTypeConfiguration<ResearcherSpecialty>
{
    public void Configure(EntityTypeBuilder<ResearcherSpecialty> builder)
    {
        builder.ToTable("ResearcherSpecialties");

        builder.HasKey(x => x.ResearcherSpecialtyId);

        builder.Property(x => x.DeterminationSource)
            .HasMaxLength(100);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasOne(x => x.Researcher)
            .WithMany(r => r.Specialties)
            .HasForeignKey(x => x.ResearcherId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ResearchSpecialty)
            .WithMany(s => s.ResearcherSpecialties)
            .HasForeignKey(x => x.ResearchSpecialtyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.ResearcherId,
            x.ResearchSpecialtyId
        }).IsUnique();
    }
}
