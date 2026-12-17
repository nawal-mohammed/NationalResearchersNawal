using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalResearchers.Entities;

namespace NationalResearchers.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(user => user.UserId);

        builder.Property(user => user.FirstName)
            .HasMaxLength(100);

        builder.Property(user => user.LastName)
            .HasMaxLength(100);

        builder.Property(user => user.Email)
            .IsRequired()
            .HasMaxLength(254);

        builder.HasIndex(user => user.Email)
            .IsUnique()
            .HasDatabaseName("UX_Users_Email");

        builder.Property(user => user.PasswordHash)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(user => user.AccountStatus)
            .HasMaxLength(30);

        builder.Property(user => user.AccountType)
            .HasMaxLength(30);

        builder.Property(user => user.PhoneNumber)
            .HasMaxLength(20);

        builder.HasIndex(user => user.PhoneNumber)
            .IsUnique()
            .HasFilter("\"PhoneNumber\" IS NOT NULL AND \"PhoneNumber\" <> ''")
            .HasDatabaseName("UX_Users_PhoneNumber");

        builder.Property(user => user.CreatedAt)
            .IsRequired();
    }
}
