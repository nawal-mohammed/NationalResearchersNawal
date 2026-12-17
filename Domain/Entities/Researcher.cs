using NationalResearchers.Domain.Common;

namespace NationalResearchers.Entities;

public class Researcher : IAuditableEntity
{
    public int ResearcherId { get; set; }

    public int UserId { get; set; }

    public string? NationalId { get; set; }

    public string? Name { get; set; }

    public string? PersonalPhoto { get; set; }

    public DateTime? BirthDate { get; set; }

    public string? Gender { get; set; }

    public string? MaritalStatus { get; set; }

    public string? CurriculumVitae { get; set; }

    public string? AcademicBiography { get; set; }

    public string? CurrentProfessionalTitle { get; set; }

    public string? AccountStatus { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public User User { get; set; } = null!;

    public ICollection<FormValidation> FormValidations { get; set; } = new List<FormValidation>();

    public ICollection<ExternalAcademicLink> ExternalAcademicLinks { get; set; } = new List<ExternalAcademicLink>();

    public ICollection<ImportedRecord> ImportedRecords { get; set; } = new List<ImportedRecord>();

    public ICollection<ResearcherExternalIndicator> ExternalIndicators { get; set; } = new List<ResearcherExternalIndicator>();

    public ICollection<ResearcherRequest> ReceivedRequests { get; set; } = new List<ResearcherRequest>();

    public ICollection<ResearcherOrganizationAffiliation> OrganizationAffiliations { get; set; } = new List<ResearcherOrganizationAffiliation>();

    public ICollection<ResearcherQualification> Qualifications { get; set; } = new List<ResearcherQualification>();

    public ICollection<ResearcherSpecialty> Specialties { get; set; } = new List<ResearcherSpecialty>();

    public ICollection<ResearcherInterest> Interests { get; set; } = new List<ResearcherInterest>();

    public ICollection<ResearcherScientificProduction> ScientificProductions { get; set; } = new List<ResearcherScientificProduction>();

    public ICollection<ResearcherParticipation> Participations { get; set; } = new List<ResearcherParticipation>();
}

