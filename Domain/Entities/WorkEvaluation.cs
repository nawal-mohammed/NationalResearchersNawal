using NationalResearchers.Domain.Common;

namespace NationalResearchers.Entities;

public class WorkEvaluation : IAuditableEntity
{
    public int EvaluationId { get; set; }

    public int ResearcherRequestId { get; set; }

    public int UserId { get; set; }

    public string? EvaluationType { get; set; }

    public int? ResponseSpeed { get; set; }

    public int? CooperationQuality { get; set; }

    public int? CommitmentAndProcedureClarity { get; set; }

    public DateTime EvaluationDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public ResearcherRequest ResearcherRequest { get; set; } = null!;

    public User User { get; set; } = null!;
}
