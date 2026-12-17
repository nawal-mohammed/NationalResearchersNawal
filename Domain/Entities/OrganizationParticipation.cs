using NationalResearchers.Domain.Common;

namespace NationalResearchers.Entities;

public class OrganizationParticipation : IAuditableEntity
{
    public int OrganizationParticipationId { get; set; }

    public int OrganizationId { get; set; }

    public int ParticipationId { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public Organization Organization { get; set; } = null!;

    public Participation Participation { get; set; } = null!;
}
