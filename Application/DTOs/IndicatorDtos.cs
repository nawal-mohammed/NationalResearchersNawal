using System.ComponentModel.DataAnnotations;

namespace NationalResearchers.Application.DTOs;

public class CountByKeyDto   //زوج (مفتاح، عدد) يُستخدم لكل التجميعات (حسب النوع، السنة، التصنيف). 
{
    public string Key { get; set; } = string.Empty;
    public int Count { get; set; }
}

//مؤشر خارجي بقيمته ومصدره وتاريخ التقاطه (يحقق "تسجيل مصدر المؤشر" و"تسجيل تاريخ تحديثه").
public class ExternalIndicatorDto
{
    public int Id { get; set; }
    public string? IndicatorType { get; set; }
    public decimal? Value { get; set; }
    public string? Source { get; set; }
    public DateTime? CapturedAt { get; set; }
}

//ملخص مؤشرات الباحث في استجابة واحدة: الإجمالي والقوائم الثلاث وآخر قيم المؤشرات الخارجية.
public class ResearcherIndicatorsDto
{
    public int ResearcherId { get; set; }
    public int TotalProductions { get; set; }
    public List<CountByKeyDto> ByType { get; set; } = new();
    public List<CountByKeyDto> ByYear { get; set; } = new();
    public List<CountByKeyDto> ByClassification { get; set; } = new();

    /// <summary>أحدث قيمة لكل مؤشر خارجي (مثل H-Index) مع مصدرها وتاريخها.</summary>
    public List<ExternalIndicatorDto> ExternalIndicators { get; set; } = new();
}

public class SaveExternalIndicatorDto
{
    /// <summary>مثل H-Index أو CitationCount.</summary>
    [Required, MaxLength(100)] public string? IndicatorType { get; set; }

    [Range(0, 100000)] public decimal Value { get; set; } //حفظ القيمة بنطاق [Range(0, 100000)]

    /// <summary>مصدر موثوق إلزامي (SemanticScholar, Scopus, WebOfScience ...).
    //لا نقبل مؤشراً بلا مصدر، تنفيذاً لشرط "المصدر الموثوق"
    ///</summary>
    [Required, MaxLength(150)] public string? Source { get; set; }
}

//لقطة مؤشر: اسم المؤشر وقيمته وفترته ووقت حسابه وحالة جودة البيانات.
public class IndicatorSnapshotDto
{
    public int Id { get; set; }
    public int IndicatorDefinitionId { get; set; }
    public string? IndicatorName { get; set; }
    public decimal? Value { get; set; }
    public DateTime? PeriodStartDate { get; set; }
    public DateTime? PeriodEndDate { get; set; }
    public DateTime CalculationTimestamp { get; set; }
    public string? DataQualityStatus { get; set; }
}
