using NationalResearchers.Domain.Common;

namespace NationalResearchers.Entities;

public class ResearchInterest : IAuditableEntity
{
    public int ResearchInterestId { get; set; }

    public string? InterestName { get; set; }

    public string? InterestDescription { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public ICollection<ResearcherInterest> ResearcherInterests { get; set; } = new List<ResearcherInterest>();
}

