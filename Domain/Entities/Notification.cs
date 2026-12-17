using NationalResearchers.Domain.Common;

namespace NationalResearchers.Entities;

public class Notification : IAuditableEntity
{
    public int NotificationId { get; set; }

    public int UserId { get; set; }

    public string? RelatedEntityType { get; set; }

    public string? NotificationType { get; set; }

    public string? NotificationText { get; set; }

    public string? SendingStatus { get; set; }

    public DateTime Timestamp { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public User User { get; set; } = null!;
}

