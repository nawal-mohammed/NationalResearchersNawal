using NationalResearchers.Domain.Common;

namespace NationalResearchers.Entities;

public class ResearchSpecialty : IAuditableEntity
{
    public int ResearchSpecialtyId { get; set; }

    public string? SpecialtyName { get; set; }

    public string? SpecialtyDescription { get; set; }

    public string? AvailabilityStatus { get; set; }

    public DateTime? AddedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public ICollection<ResearcherSpecialty> ResearcherSpecialties { get; set; } = new List<ResearcherSpecialty>();

    public ICollection<ResearchSpecialtyAnnouncement> ResearchSpecialtyAnnouncements { get; set; } = new List<ResearchSpecialtyAnnouncement>();
}

