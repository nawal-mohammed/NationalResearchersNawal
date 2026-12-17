using NationalResearchers.Domain.Common;

namespace NationalResearchers.Entities;

public class ResearcherQualification : IAuditableEntity
{
    public int ResearcherQualificationId { get; set; }

    public int ResearcherId { get; set; }

    public int QualificationId { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public Researcher Researcher { get; set; } = null!;

    public Qualification Qualification { get; set; } = null!;
}

