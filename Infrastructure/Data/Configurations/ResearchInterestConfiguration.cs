using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalResearchers.Entities;

namespace NationalResearchers.Data.Configurations;

public class ResearchInterestConfiguration : IEntityTypeConfiguration<ResearchInterest>
{
    public void Configure(EntityTypeBuilder<ResearchInterest> builder)
    {
        builder.ToTable("ResearchInterests");

        builder.HasKey(x => x.ResearchInterestId);

        builder.Property(x => x.InterestName)
            .HasMaxLength(200);

        builder.Property(x => x.InterestDescription)
            .HasMaxLength(2000);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasIndex(x => x.InterestName)
            .IsUnique()
            .HasFilter("\"InterestName\" IS NOT NULL AND \"InterestName\" <> ''");
    }
}
