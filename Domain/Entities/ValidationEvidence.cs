using NationalResearchers.Domain.Common;

namespace NationalResearchers.Entities;

public class ValidationEvidence : IAuditableEntity
{
    public int ValidationEvidenceId { get; set; }

    public int FieldReviewDetailId { get; set; }

    public int UserId { get; set; }

    public string? EvidenceType { get; set; }

    public string? FileName { get; set; }

    public string? Description { get; set; }

    public string? StorageKey { get; set; }

    public int? UploadedBy { get; set; }

    public DateTime? UploadDate { get; set; }

    public string? VerificationStatus { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public FieldReviewDetail FieldReviewDetail { get; set; } = null!;

    public User User { get; set; } = null!;
}

