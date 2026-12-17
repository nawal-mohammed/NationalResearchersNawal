using NationalResearchers.Domain.Common;

namespace NationalResearchers.Entities;

public class ResearcherParticipation : IAuditableEntity
{
    public int ResearcherParticipationId { get; set; }

    public int ResearcherId { get; set; }

    public int ParticipationId { get; set; }

    public string? ResearcherRole { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public Researcher Researcher { get; set; } = null!;

    public Participation Participation { get; set; } = null!;
}

