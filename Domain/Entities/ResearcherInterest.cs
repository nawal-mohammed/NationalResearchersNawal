using NationalResearchers.Domain.Common;

namespace NationalResearchers.Entities;

public class ResearcherInterest : IAuditableEntity
{
    public int ResearcherInterestId { get; set; }

    public int ResearcherId { get; set; }

    public int ResearchInterestId { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public Researcher Researcher { get; set; } = null!;

    public ResearchInterest ResearchInterest { get; set; } = null!;
}
