using NationalResearchers.Domain.Common;

namespace NationalResearchers.Entities;

public class Role : IAuditableEntity
{
    public int RoleId { get; set; }

    public string Name { get; set; } = string.Empty;

    public int? PermissionLevel { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}
