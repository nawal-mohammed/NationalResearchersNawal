using NationalResearchers.Domain.Common;

namespace NationalResearchers.Entities;

public class ResearcherSpecialty : IAuditableEntity
{
    public int ResearcherSpecialtyId { get; set; }

    public int ResearcherId { get; set; }

    public int ResearchSpecialtyId { get; set; }

    public string? DeterminationSource { get; set; }

    public int? SpecialtyOrder { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public Researcher Researcher { get; set; } = null!;

    public ResearchSpecialty ResearchSpecialty { get; set; } = null!;
}

