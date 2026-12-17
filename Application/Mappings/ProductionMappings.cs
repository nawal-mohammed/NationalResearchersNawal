using NationalResearchers.Application.DTOs;
using NationalResearchers.Entities;

namespace NationalResearchers.Application.Mappings;

/// تحويل الكيانات إلى DTO حقلا بحقل

public static class ProductionMappings
{
    public static ScientificProductionDto ToDto(this ScientificProduction p) => new()
    {
        Id = p.ScientificProductionId,
        Title = p.ScientificProductionTitle,
        Type = p.ScientificProductionType,
        Status = p.ScientificProductionStatus,
        Doi = p.Doi,
        Abstract = p.ScientificProductionAbstract,
        Keywords = p.Keywords,
        PublisherName = p.PublisherName,
        Language = p.ScientificProductionLanguage,
        Classification = p.ScientificProductionClassification,
        PublicationYear = p.PublicationYear,
        Issn = p.Issn,
        Isbn = p.Isbn,
        SourceLink = p.SourceLink,
        SourceRecord = p.SourceRecord,
        CreatedAt = p.CreatedAt,
        UpdatedAt = p.UpdatedAt,
        Authors = p.ResearcherScientificProductions
            .OrderBy(a => a.AuthorOrder ?? int.MaxValue)
            .Select(a => a.ToDto())   //ثم يُحوَّلون كلٌّ بـ ToDto
            .ToList()
    };

    public static AuthorDto ToDto(this ResearcherScientificProduction a) => new()  //تحويل المؤلف
    {
        Id = a.ResearcherScientificProductionId,
        ResearcherId = a.ResearcherId,
        ResearcherName = a.Researcher?.Name,  //? لأن الباحث قد لا يكون محمّلاً من القاعدة 
        AuthorName = a.AuthorName,
        AuthorRole = a.AuthorRole,
        AuthorOrder = a.AuthorOrder
    };
}
