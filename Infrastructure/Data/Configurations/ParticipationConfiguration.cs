using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalResearchers.Entities;

namespace NationalResearchers.Data.Configurations;

public class ParticipationConfiguration : IEntityTypeConfiguration<Participation>
{
    public void Configure(EntityTypeBuilder<Participation> builder)
    {
        builder.ToTable("Participations");

        builder.HasKey(x => x.ParticipationId);

        builder.Property(x => x.EventName)
            .HasMaxLength(300);

        builder.Property(x => x.EventType)
            .HasMaxLength(100);

        builder.Property(x => x.Location)
            .HasMaxLength(300);

        builder.Property(x => x.City)
            .HasMaxLength(150);

        builder.Property(x => x.OrganizingOrganizationName)
            .HasMaxLength(300);

        builder.Property(x => x.CreatedAt)
            .IsRequired();
    }
}
