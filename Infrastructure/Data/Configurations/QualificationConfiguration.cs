using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalResearchers.Entities;

namespace NationalResearchers.Data.Configurations;

public class QualificationConfiguration : IEntityTypeConfiguration<Qualification>
{
    public void Configure(EntityTypeBuilder<Qualification> builder)
    {
        builder.ToTable("Qualifications");

        builder.HasKey(x => x.QualificationId);

        builder.Property(x => x.QualificationSpecialization)
            .HasMaxLength(200);

        builder.Property(x => x.QualificationDegree)
            .HasMaxLength(150);

        builder.Property(x => x.GrantingOrganization)
            .HasMaxLength(300);

        builder.Property(x => x.GrantingOrganizationCountry)
            .HasMaxLength(100);

        builder.Property(x => x.StatementStatus)
            .HasMaxLength(50);

        builder.Property(x => x.DataSource)
            .HasMaxLength(100);

        builder.Property(x => x.CreatedAt)
            .IsRequired();
    }
}
