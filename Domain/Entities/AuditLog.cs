using NationalResearchers.Domain.Common;

namespace NationalResearchers.Entities;

public class AuditLog : IAuditableEntity
{
    public int AuditLogId { get; set; }

    public int UserId { get; set; }

    public string? BeforeValue { get; set; }

    public string? AfterValue { get; set; }

    public string? OperationType { get; set; }

    public string? AffectedEntity { get; set; }

    public DateTime Timestamp { get; set; }

    public string? IpAddress { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public User User { get; set; } = null!;
}


