using NationalResearchers.Domain.Common;

namespace NationalResearchers.Entities;

public class FieldReviewDetail : IAuditableEntity
{
    public int FieldReviewDetailId { get; set; }

    public int FormValidationId { get; set; }

    public string? SourceType { get; set; }

    public string? FieldValue { get; set; }

    public string? FieldStatus { get; set; }

    public string? ReviewerNotes { get; set; }

    public DateTime? ReviewDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public FormValidation FormValidation { get; set; } = null!;

    public ICollection<ValidationEvidence> ValidationEvidences { get; set; } = new List<ValidationEvidence>();
}
