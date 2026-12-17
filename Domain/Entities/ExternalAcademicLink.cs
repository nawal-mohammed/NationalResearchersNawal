using NationalResearchers.Domain.Common;

namespace NationalResearchers.Entities;

public class ExternalAcademicLink : IAuditableEntity
{
    public int ExternalLinkId { get; set; }

    public int ResearcherId { get; set; }

    public string? PlatformName { get; set; }

    public string? ExternalIdentifier { get; set; }

    public string? LinkSource { get; set; }

    public string? LinkStatus { get; set; }

    public DateTime? LinkedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public Researcher Researcher { get; set; } = null!;
}

