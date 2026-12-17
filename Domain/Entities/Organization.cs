using NationalResearchers.Domain.Common;

namespace NationalResearchers.Entities;

public class Organization : IAuditableEntity
{
    public int OrganizationId { get; set; }

    public string? OrganizationName { get; set; }

    public string? Country { get; set; }

    public DateTime? AddedAt { get; set; }

    public string? AccreditationStatus { get; set; }

    public string? OrganizationType { get; set; }

    public string? DetailedAddress { get; set; }

    public int? ParentOrganizationId { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public Organization? ParentOrganization { get; set; }

    public ICollection<Organization> ChildOrganizations { get; set; } = new List<Organization>();

    public ICollection<ResearcherOrganizationAffiliation> ResearcherAffiliations { get; set; } = new List<ResearcherOrganizationAffiliation>();

    public ICollection<EventAnnouncement> EventAnnouncements { get; set; } = new List<EventAnnouncement>();

    public ICollection<OrganizationParticipation> OrganizationParticipations { get; set; } = new List<OrganizationParticipation>();
}

