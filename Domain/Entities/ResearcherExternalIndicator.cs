using NationalResearchers.Domain.Common;

namespace NationalResearchers.Entities;

public class ResearcherExternalIndicator : IAuditableEntity
{
    public int ResearcherExternalIndicatorId { get; set; }

    public int ResearcherId { get; set; }

    public string? IndicatorType { get; set; }

    public decimal? Value { get; set; }

    public string? Source { get; set; }

    public DateTime? CapturedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public Researcher Researcher { get; set; } = null!;
}
