using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalResearchers.Entities;

namespace NationalResearchers.Data.Configurations;

public class ResearcherScientificProductionConfiguration
    : IEntityTypeConfiguration<ResearcherScientificProduction>
{
    public void Configure(
        EntityTypeBuilder<ResearcherScientificProduction> builder)
    {
        builder.ToTable("ResearcherScientificProductions");

        builder.HasKey(x => x.ResearcherScientificProductionId);

        builder.Property(x => x.AuthorName)
            .HasMaxLength(200);

        builder.Property(x => x.AuthorRole)
            .HasMaxLength(100);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasOne(x => x.Researcher)
            .WithMany(r => r.ScientificProductions)
            .HasForeignKey(x => x.ResearcherId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ScientificProduction)
            .WithMany(s => s.ResearcherScientificProductions)
            .HasForeignKey(x => x.ScientificProductionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.ResearcherId,
            x.ScientificProductionId
        }).IsUnique();
    }
}
