using System.ComponentModel.DataAnnotations;

namespace NationalResearchers.Application.DTOs;

// ---------- Semantic Scholar ----------

public class S2AuthorDto  //مؤلف كما يعيده Semantic Scholar (بعد تبسيطه).
{
    public string? AuthorId { get; set; }
    public string? Name { get; set; }
    public string? Url { get; set; }
    public List<string> Affiliations { get; set; } = new();
    public int? PaperCount { get; set; }
    public int? CitationCount { get; set; }
    public int? HIndex { get; set; }
    public string? Orcid { get; set; }
}

public class S2PaperAuthorDto  //مؤلف داخل عمل (معرف واسم فقط).
{
    public string? AuthorId { get; set; }
    public string? Name { get; set; }
}

public class S2PaperDto
{
    public string? PaperId { get; set; }
    public string? Title { get; set; }
    public string? Abstract { get; set; }
    public int? Year { get; set; }
    public string? Venue { get; set; }
    public string? Url { get; set; }
    public string? Doi { get; set; }
    public int? CitationCount { get; set; }
    public List<string> PublicationTypes { get; set; } = new();
    public List<S2PaperAuthorDto> Authors { get; set; } = new();

    /// <summary>false عندما تكون النتيجة ناقصة (بدون عنوان أو بدون مؤلفين).
    //الخاصية IsComplete محسوبة: true 
    //true إذا وُجد عنوان ومؤلف واحد على الأقل. نستخدمها لمعالجة "النتائج غير المكتملة" (نتجاوز غير المكتمل).
    ///</summary>
    public bool IsComplete => !string.IsNullOrWhiteSpace(Title) && Authors.Count > 0;
}

public class S2PagedResult<T>  //نتيجة مقسمة من الخدمة الخارجية
{
    public int Total { get; set; }
    public int Offset { get; set; }  //الإجمالي والإزاحة 
    public List<T> Items { get; set; } = new();
    public DateTime FetchedAt { get; set; } = DateTime.UtcNow;  //لحفظ "تاريخ جلب البيانات".
}

public class SuggestedWorkDto  //العمل المقترح من جدول ImportedRecords رقمه ومرجعه الخارجي وحالته ودرجة التطابق.
{
    public int ImportedRecordId { get; set; }
    public string? ExternalReference { get; set; }
    public string? Status { get; set; }
    public decimal? MatchingScore { get; set; }
}

//نتيجة عملية الاكتشاف: كم اقتراحاً جديداً، كم معروفاً مسبقاً، كم نتيجة ناقصة تم تجاوزها، مع ملاحظة بأن الملكية غير مؤكدة.
public class DiscoverWorksResultDto
{
    public int ResearcherId { get; set; }
    public int NewSuggestions { get; set; }
    public int AlreadyKnown { get; set; }
    public int SkippedIncomplete { get; set; }
    public string Note { get; set; } =
        "الأعمال المقترحة غير مؤكدة الملكية إلى أن يقبلها الباحث.";
}

public class WorkDecisionDto  //قرار الباحث
{
    /// <summary>Accept أو Reject.</summary>
    [Required] public string? Decision { get; set; }
}

// ---------- المعرفات الخارجية ----------

public class SaveExternalLinkDto //اسم المنصة والمعرف (أو رابطه الكامل).
{
    /// <summary>ORCID, SemanticScholar, GoogleScholar, Scopus, ResearchGate.</summary>
    [Required, MaxLength(100)] public string? PlatformName { get; set; }

    /// <summary>المعرف أو الرابط. لـ ORCID يمكن إدخال المعرف أو رابطه الكامل.</summary>
    [Required, MaxLength(255)] public string? ExternalIdentifier { get; set; }
}

public class ExternalLinkDto  
{
    public int Id { get; set; }
    public int ResearcherId { get; set; }
    public string? PlatformName { get; set; }
    public string? ExternalIdentifier { get; set; }
    public string? LinkSource { get; set; }
    public string? LinkStatus { get; set; }
    public DateTime? LinkedAt { get; set; }

    //الرابط المرجَع، وفيه Disclaimer ثابت يذكّر بأن وجود المعرف لا يعني توثيقاً حكومياً (تنفيذ حرفي لملاحظة المتطلبات).
    public string Disclaimer { get; set; } =
        "وجود المعرف لا يعني أن الباحث موثق حكومياً أو أن الأعمال تعود إليه بشكل مؤكد.";
}

public class OrcidValidationDto  //نتيجة التحقق من ORCID: صحيح أم لا، الصيغة الموحدة، ورسالة توضيحية.
{
    public bool IsValid { get; set; }
    public string? Normalized { get; set; }
    public string? Message { get; set; }
}
