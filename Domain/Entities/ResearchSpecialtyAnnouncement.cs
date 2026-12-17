using NationalResearchers.Domain.Common;

namespace NationalResearchers.Entities;

public class ResearchSpecialtyAnnouncement : IAuditableEntity
{
    public int ResearchSpecialtyAnnouncementId { get; set; }

    public int ResearchSpecialtyId { get; set; }

    public int AnnouncementId { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public ResearchSpecialty ResearchSpecialty { get; set; } = null!;

    public EventAnnouncement EventAnnouncement { get; set; } = null!;
}
