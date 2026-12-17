using NationalResearchers.Domain.Common;

namespace NationalResearchers.Entities;

public class Token : IAuditableEntity
{
    public int TokenId { get; set; }

    public int UserId { get; set; }

    public string? Type { get; set; }

    public string EncryptedValue { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }

    public bool IsUsed { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public User User { get; set; } = null!;
}
