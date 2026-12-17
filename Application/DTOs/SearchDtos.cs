using NationalResearchers.Application.Common;

namespace NationalResearchers.Application.DTOs;

/// <summary>معايير البحث عن الباحثين. كلها اختيارية ويمكن دمجها معاً (AND).
//معاملات البحث تأتي من Query String مثل ?q=ahmad&specialty=AI&page=2. 
//يربطها بخصائص الصنف تلقائياً عند استخدام [FromQuery] في الـ Controller.
///</summary>
public class ResearcherSearchQuery : PagingQuery  //يرث PagingQuery (فيحصل على Page وPageSize). 
{
    /// <summary>بحث عام جزئي في الاسم والتخصص والاهتمامات والجهة.</summary>
    public string? Q { get; set; }
    public string? ArabicName { get; set; }
    public string? EnglishName { get; set; }
    public string? Specialty { get; set; }
    public string? Qualification { get; set; }
    public string? Organization { get; set; }

    /// <summary>الموقع الجغرافي: يطابق دولة الجهة أو عنوانها.</summary>
    public string? Location { get; set; }
    public string? Interest { get; set; }

    /// <summary>name | productions | newest</summary>
    public string? SortBy { get; set; }
    public bool Descending { get; set; }
}

/// <summary>
/// بيانات الباحث العامة فقط. لا نُرجع الهوية الوطنية ولا تاريخ الميلاد ولا الحالة الاجتماعيةاحتراماً لخصوصية الملفات
/// غياب NationalId وBirthDate وMaritalStatus وGender 
/// </summary>
public class ResearcherSearchItemDto
{
    public int ResearcherId { get; set; }
    public string? Name { get; set; }
    public string? CurrentProfessionalTitle { get; set; }
    public string? PersonalPhoto { get; set; }
    public List<string> Specialties { get; set; } = new();
    public List<string> Interests { get; set; } = new();
    public List<string> Organizations { get; set; } = new();
    public int ScientificProductionsCount { get; set; }
}

public class ProductionSearchQuery : PagingQuery   //معايير بحث الإنتاج
{
    public string? Q { get; set; }
    public string? Title { get; set; }
    public string? Type { get; set; }
    public int? Year { get; set; }
    public int? YearFrom { get; set; }
    public int? YearTo { get; set; }
    public string? AuthorName { get; set; }
    public string? Doi { get; set; }
    public string? Publisher { get; set; }
    public string? Classification { get; set; }

    /// <summary>title | year | newest</summary>
    public string? SortBy { get; set; }
    public bool Descending { get; set; }
}
