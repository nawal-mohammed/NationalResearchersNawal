using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalResearchers.Entities;

namespace NationalResearchers.Data.Configurations;

public class ResearcherConfiguration : IEntityTypeConfiguration<Researcher>
{
    public void Configure(EntityTypeBuilder<Researcher> builder)
    {
        builder.ToTable("Researchers");

        builder.HasKey(x => x.ResearcherId);

        builder.Property(x => x.NationalId)
            .HasMaxLength(30);

        builder.HasIndex(x => x.NationalId)
            .IsUnique()
            .HasFilter("\"NationalId\" IS NOT NULL AND \"NationalId\" <> ''")
            .HasDatabaseName("UX_Researchers_NationalId");

        builder.Property(x => x.Name)
            .HasMaxLength(200);

        builder.Property(x => x.PersonalPhoto)
            .HasMaxLength(500);

        builder.Property(x => x.Gender)
            .HasMaxLength(20);

        builder.Property(x => x.MaritalStatus)
            .HasMaxLength(20);

        builder.Property(x => x.CurriculumVitae)
            .HasMaxLength(500);

        builder.Property(x => x.AcademicBiography)
            .HasColumnType("text");

        builder.Property(x => x.CurrentProfessionalTitle)
            .HasMaxLength(200);

        builder.Property(x => x.AccountStatus)
            .HasMaxLength(30);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasOne(x => x.User)
            .WithOne(u => u.Researcher)
            .HasForeignKey<Researcher>(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
