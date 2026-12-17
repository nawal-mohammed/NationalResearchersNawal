using NationalResearchers.Domain.Common;

namespace NationalResearchers.Entities;

public class FormValidation : IAuditableEntity
{
    public int FormValidationId { get; set; }

    public int ResearcherId { get; set; }

    public int? ReviewerUserId { get; set; }

    public string? ValidationStatus { get; set; }

    public int CurrentVersionNumber { get; set; }

    public string? ReviewDecision { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public Researcher Researcher { get; set; } = null!;

    public User? ReviewerUser { get; set; }

    public ICollection<FieldReviewDetail> FieldReviewDetails { get; set; } = new List<FieldReviewDetail>();
}

