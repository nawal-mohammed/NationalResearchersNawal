using NationalResearchers.Domain.Common;

namespace NationalResearchers.Entities;

public class ScientificProductionReport : IAuditableEntity
{
    public int ScientificProductionReportId { get; set; }

    public int ScientificProductionId { get; set; }

    public int UserId { get; set; }

    public string? ReportType { get; set; }

    public string? ReportDescription { get; set; }

    public DateTime? ReportDate { get; set; }

    public string? ReportStatus { get; set; }

    public DateTime? ProcessingDate { get; set; }

    public string? ProcessingResult { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public ScientificProduction ScientificProduction { get; set; } = null!;

    public User User { get; set; } = null!;
}


