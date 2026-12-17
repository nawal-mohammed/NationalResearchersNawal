using NationalResearchers.Domain.Common;

namespace NationalResearchers.Entities;

public class ResearcherRequest : IAuditableEntity
{
    public int ResearcherRequestId { get; set; }

    public int UserId { get; set; }

    public int ResearcherId { get; set; }

    public string? RequestType { get; set; }

    public string? RequestPurpose { get; set; }

    public string? RequestDescription { get; set; }

    public DateTime? SubmissionDate { get; set; }

    public string? RequestStatus { get; set; }

    public DateTime? ResponseDate { get; set; }

    public string? ResponseNote { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public User User { get; set; } = null!;

    public Researcher Researcher { get; set; } = null!;

    public ICollection<WorkEvaluation> WorkEvaluations { get; set; } = new List<WorkEvaluation>();
}

