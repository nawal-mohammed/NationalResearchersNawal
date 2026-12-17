using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalResearchers.Entities;

namespace NationalResearchers.Data.Configurations;

public class ResearcherInterestConfiguration
    : IEntityTypeConfiguration<ResearcherInterest>
{
    public void Configure(EntityTypeBuilder<ResearcherInterest> builder)
    {
        builder.ToTable("ResearcherInterests");

        builder.HasKey(x => x.ResearcherInterestId);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasOne(x => x.Researcher)
            .WithMany(r => r.Interests)
            .HasForeignKey(x => x.ResearcherId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ResearchInterest)
            .WithMany(i => i.ResearcherInterests)
            .HasForeignKey(x => x.ResearchInterestId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.ResearcherId,
            x.ResearchInterestId
        }).IsUnique();
    }
}
