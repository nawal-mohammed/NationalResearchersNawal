using NationalResearchers.Domain.Common;

namespace NationalResearchers.Entities;

public class User : IAuditableEntity
{
    public int UserId { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public DateTime? EmailConfirmedAt { get; set; }

    public string? AccountStatus { get; set; }

    public string? AccountType { get; set; }

    public string? PhoneNumber { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public Researcher? Researcher { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

    public ICollection<Token> Tokens { get; set; } = new List<Token>();

    public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public ICollection<FormValidation> ReviewedFormValidations { get; set; } = new List<FormValidation>();

    public ICollection<ValidationEvidence> UploadedEvidences { get; set; } = new List<ValidationEvidence>();

    public ICollection<ScientificProductionReport> SubmittedReports { get; set; } = new List<ScientificProductionReport>();

    public ICollection<ResearcherRequest> SentRequests { get; set; } = new List<ResearcherRequest>();

    public ICollection<WorkEvaluation> WorkEvaluations { get; set; } = new List<WorkEvaluation>();
}
