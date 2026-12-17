using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalResearchers.Entities;

namespace NationalResearchers.Data.Configurations;

public class ScientificProductionParticipationConfiguration : IEntityTypeConfiguration<ScientificProductionParticipation>
{
    public void Configure(EntityTypeBuilder<ScientificProductionParticipation> builder)
    {
        builder.ToTable("ScientificProductionParticipations");

        builder.HasKey(x => x.ScientificProductionParticipationId);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasOne(x => x.ScientificProduction)
            .WithMany(sp => sp.ScientificProductionParticipations)
            .HasForeignKey(x => x.ScientificProductionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Participation)
            .WithMany(p => p.ScientificProductionParticipations)
            .HasForeignKey(x => x.ParticipationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.ScientificProductionId, x.ParticipationId })
            .IsUnique();
    }
}
