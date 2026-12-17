using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalResearchers.Entities;

namespace NationalResearchers.Data.Configurations;

public class ResearcherQualificationConfiguration
    : IEntityTypeConfiguration<ResearcherQualification>
{
    public void Configure(EntityTypeBuilder<ResearcherQualification> builder)
    {
        builder.ToTable("ResearcherQualifications");

        builder.HasKey(x => x.ResearcherQualificationId);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasOne(x => x.Researcher)
            .WithMany(r => r.Qualifications)
            .HasForeignKey(x => x.ResearcherId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Qualification)
            .WithMany(q => q.ResearcherQualifications)
            .HasForeignKey(x => x.QualificationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.ResearcherId, x.QualificationId })
            .IsUnique();
    }
}

