using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalResearchers.Entities;

namespace NationalResearchers.Data.Configurations;

public class ScientificProductionConfiguration : IEntityTypeConfiguration<ScientificProduction>
{
    public void Configure(EntityTypeBuilder<ScientificProduction> builder)
    {
        builder.ToTable("ScientificProductions");

        builder.HasKey(x => x.ScientificProductionId);

        builder.Property(x => x.ScientificProductionTitle)
            .HasMaxLength(500);

        builder.Property(x => x.Doi)
            .HasMaxLength(200);

        builder.Property(x => x.Keywords)
            .HasMaxLength(1000);

        builder.Property(x => x.SourceRecord)
            .HasMaxLength(300);

        builder.Property(x => x.SourceLink)
            .HasMaxLength(1000);

        builder.Property(x => x.PublisherName)
            .HasMaxLength(300);

        builder.Property(x => x.ScientificProductionLanguage)
            .HasMaxLength(100);

        builder.Property(x => x.ScientificProductionType)
            .HasMaxLength(100);

        builder.Property(x => x.ScientificProductionClassification)
            .HasMaxLength(150);

        builder.Property(x => x.ScientificProductionStatus)
            .HasMaxLength(50);

        builder.Property(x => x.Issn)
            .HasMaxLength(50);

        builder.Property(x => x.Isbn)
            .HasMaxLength(50);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasIndex(x => x.Doi)
            .IsUnique()
            .HasFilter("\"Doi\" IS NOT NULL AND \"Doi\" <> ''");

        builder.HasIndex(x => x.PublicationYear);
        builder.HasIndex(x => x.ScientificProductionType);
    }
}
