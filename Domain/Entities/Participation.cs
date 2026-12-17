using NationalResearchers.Domain.Common;

namespace NationalResearchers.Entities;

public class Participation : IAuditableEntity
{
    public int ParticipationId { get; set; }

    public string? EventName { get; set; }

    public string? EventType { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public string? Location { get; set; }

    public string? City { get; set; }

    public string? OrganizingOrganizationName { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public ICollection<ResearcherParticipation> ResearcherParticipations { get; set; } = new List<ResearcherParticipation>();

    public ICollection<OrganizationParticipation> OrganizationParticipations { get; set; } = new List<OrganizationParticipation>();

    public ICollection<ScientificProductionParticipation> ScientificProductionParticipations { get; set; } = new List<ScientificProductionParticipation>();
}