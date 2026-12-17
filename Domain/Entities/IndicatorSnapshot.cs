using NationalResearchers.Domain.Common;

namespace NationalResearchers.Entities;

public class IndicatorSnapshot : IAuditableEntity
{
    public int IndicatorSnapshotId { get; set; }

    public int IndicatorDefinitionId { get; set; }

    public decimal? IndicatorValue { get; set; }

    public DateTime? PeriodStartDate { get; set; }

    public DateTime? PeriodEndDate { get; set; }

    public DateTime CalculationTimestamp { get; set; }

    public string? DataQualityStatus { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public IndicatorDefinition IndicatorDefinition { get; set; } = null!;
}

