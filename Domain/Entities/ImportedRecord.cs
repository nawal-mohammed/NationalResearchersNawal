using NationalResearchers.Domain.Common;

namespace NationalResearchers.Entities;

public class ImportedRecord : IAuditableEntity
{
    public int ImportedRecordId { get; set; }

    public int? ResearcherId { get; set; }

    public string? ExternalReference { get; set; }

    public string? RecordStatus { get; set; }

    public decimal? MatchingScore { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public Researcher? Researcher { get; set; }
}
