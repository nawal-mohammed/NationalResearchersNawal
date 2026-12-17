using NationalResearchers.Domain.Common;

namespace NationalResearchers.Entities;

public class Permission : IAuditableEntity
{
    public int PermissionId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Category { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}


