using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalResearchers.Entities;

namespace NationalResearchers.Data.Configurations;

public class ResearcherOrganizationAffiliationConfiguration
    : IEntityTypeConfiguration<ResearcherOrganizationAffiliation>
{
    public void Configure(
        EntityTypeBuilder<ResearcherOrganizationAffiliation> builder)
    {
        builder.ToTable("ResearcherOrganizationAffiliations");

        builder.HasKey(x => x.ResearcherOrganizationAffiliationId);

        builder.Property(x => x.Position)
            .HasMaxLength(150);

        builder.Property(x => x.AffiliationSource)
            .HasMaxLength(100);

        builder.Property(x => x.AcademicRank)
            .HasMaxLength(100);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasOne(x => x.Researcher)
            .WithMany(r => r.OrganizationAffiliations)
            .HasForeignKey(x => x.ResearcherId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Organization)
            .WithMany(o => o.ResearcherAffiliations)
            .HasForeignKey(x => x.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.ResearcherId,
            x.OrganizationId
        });
    }
}
