using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalResearchers.Entities;

namespace NationalResearchers.Data.Configurations;

public class ResearchSpecialtyAnnouncementConfiguration
    : IEntityTypeConfiguration<ResearchSpecialtyAnnouncement>
{
    public void Configure(
        EntityTypeBuilder<ResearchSpecialtyAnnouncement> builder)
    {
        builder.ToTable("ResearchSpecialtyAnnouncements");

        builder.HasKey(x => x.ResearchSpecialtyAnnouncementId);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasOne(x => x.ResearchSpecialty)
            .WithMany(s => s.ResearchSpecialtyAnnouncements)
            .HasForeignKey(x => x.ResearchSpecialtyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.EventAnnouncement)
            .WithMany(a => a.ResearchSpecialtyAnnouncements)
            .HasForeignKey(x => x.AnnouncementId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.ResearchSpecialtyId,
            x.AnnouncementId
        }).IsUnique();
    }
}
