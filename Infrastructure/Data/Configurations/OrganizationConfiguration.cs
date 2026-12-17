using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalResearchers.Entities;

namespace NationalResearchers.Data.Configurations;

public class OrganizationConfiguration : IEntityTypeConfiguration<Organization>
{
    public void Configure(EntityTypeBuilder<Organization> builder)
    {
        builder.ToTable("Organizations", table =>
        {
            table.HasCheckConstraint(
                "CK_Organizations_NoSelfParent",
                "\"ParentOrganizationId\" IS NULL OR \"ParentOrganizationId\" <> \"OrganizationId\"");
        });

        builder.HasKey(x => x.OrganizationId);

        builder.Property(x => x.OrganizationName)
            .HasMaxLength(250);

        builder.Property(x => x.Country)
            .HasMaxLength(100);

        builder.Property(x => x.AccreditationStatus)
            .HasMaxLength(50);

        builder.Property(x => x.OrganizationType)
            .HasMaxLength(100);

        builder.Property(x => x.DetailedAddress)
            .HasMaxLength(500);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasOne(x => x.ParentOrganization)
            .WithMany(p => p.ChildOrganizations)
            .HasForeignKey(x => x.ParentOrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.ParentOrganizationId);
    }
}
