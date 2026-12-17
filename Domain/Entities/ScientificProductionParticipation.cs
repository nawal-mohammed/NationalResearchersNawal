using NationalResearchers.Domain.Common;

namespace NationalResearchers.Entities;

public class ScientificProductionParticipation : IAuditableEntity
{
    public int ScientificProductionParticipationId { get; set; }

    public int ScientificProductionId { get; set; }

    public int ParticipationId { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public ScientificProduction ScientificProduction { get; set; } = null!;

    public Participation Participation { get; set; } = null!;
}
