using NationalResearchers.Domain.Common;

namespace NationalResearchers.Entities;

public class UserRole : IAuditableEntity
{
    public int UserRoleId { get; set; }

    public int UserId { get; set; }

    public int RoleId { get; set; }

    public string? OrganizationScope { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? AppointmentDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public User User { get; set; } = null!;

    public Role Role { get; set; } = null!;
}


