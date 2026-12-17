using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalResearchers.Entities;

namespace NationalResearchers.Data.Configurations;

public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.ToTable("UserRoles");

        builder.HasKey(x => x.UserRoleId);

        builder.Property(x => x.OrganizationScope)
            .HasMaxLength(150);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasOne(x => x.User)
            .WithMany(u => u.UserRoles)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Role)
            .WithMany(r => r.UserRoles)
            .HasForeignKey(x => x.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.UserId, x.RoleId })
            .IsUnique()
            .HasFilter("\"OrganizationScope\" IS NULL")
            .HasDatabaseName("UX_UserRoles_User_Role_Global");

        builder.HasIndex(x => new { x.UserId, x.RoleId, x.OrganizationScope })
            .IsUnique()
            .HasFilter("\"OrganizationScope\" IS NOT NULL")
            .HasDatabaseName("UX_UserRoles_User_Role_Scope");
    }
}

