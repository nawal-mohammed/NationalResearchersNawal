using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalResearchers.Entities;

namespace NationalResearchers.Data.Configurations;

public class OrganizationParticipationConfiguration : IEntityTypeConfiguration<OrganizationParticipation>
{
    public void Configure(EntityTypeBuilder<OrganizationParticipation> builder)
    {
        builder.ToTable("OrganizationParticipations");

        builder.HasKey(x => x.OrganizationParticipationId);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasOne(x => x.Organization)
            .WithMany(o => o.OrganizationParticipations)
            .HasForeignKey(x => x.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Participation)
            .WithMany(p => p.OrganizationParticipations)
            .HasForeignKey(x => x.ParticipationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.OrganizationId, x.ParticipationId })
            .IsUnique();
    }
}
