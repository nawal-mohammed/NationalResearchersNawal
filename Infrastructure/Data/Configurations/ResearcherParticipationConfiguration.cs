using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalResearchers.Entities;

namespace NationalResearchers.Data.Configurations;

public class ResearcherParticipationConfiguration
    : IEntityTypeConfiguration<ResearcherParticipation>
{
    public void Configure(EntityTypeBuilder<ResearcherParticipation> builder)
    {
        builder.ToTable("ResearcherParticipations");

        builder.HasKey(x => x.ResearcherParticipationId);

        builder.Property(x => x.ResearcherRole)
            .HasMaxLength(100);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasOne(x => x.Researcher)
            .WithMany(r => r.Participations)
            .HasForeignKey(x => x.ResearcherId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Participation)
            .WithMany(p => p.ResearcherParticipations)
            .HasForeignKey(x => x.ParticipationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.ResearcherId,
            x.ParticipationId
        }).IsUnique();
    }
}

