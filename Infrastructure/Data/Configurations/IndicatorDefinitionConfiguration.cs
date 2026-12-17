using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalResearchers.Entities;

namespace NationalResearchers.Data.Configurations;

public class IndicatorDefinitionConfiguration : IEntityTypeConfiguration<IndicatorDefinition>
{
    public void Configure(EntityTypeBuilder<IndicatorDefinition> builder)
    {
        builder.ToTable("IndicatorDefinitions");

        builder.HasKey(x => x.IndicatorDefinitionId);

        builder.Property(x => x.IndicatorName)
            .HasMaxLength(200);

        builder.Property(x => x.IndicatorDescription)
            .HasMaxLength(2000);

        builder.Property(x => x.DisplayScope)
            .HasMaxLength(100);

        builder.Property(x => x.UpdateFrequency)
            .HasMaxLength(100);

        builder.Property(x => x.Status)
            .HasMaxLength(50);

        builder.Property(x => x.MeasurementUnit)
            .HasMaxLength(100);

        builder.Property(x => x.CalculationFormula)
            .HasMaxLength(2000);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasIndex(x => x.IndicatorName)
            .IsUnique()
            .HasFilter("\"IndicatorName\" IS NOT NULL AND \"IndicatorName\" <> ''");
    }
}
