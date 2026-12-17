using System.ComponentModel.DataAnnotations;

namespace NationalResearchers.Application.DTOs;

//  أي الشكل الذي يستقبله/يرسله الـ API.
// لا نعيد كيانات قاعدة البيانات (Entities) مباشرة حتى لا نكشف حقولاً حساسة
// ولا نربط شكل الـ API بشكل الجداول.

/// <summary>مؤلف/مساهم عند إنشاء العمل أو إضافته لاحقاً.</summary>
public class AuthorInputDto     ////مؤلف يُرسل عند إنشاء عمل أو إضافة مؤلف
{
    /// <summary>
    /// رقم ملف الباحث. إلزامي لأن جدول ResearcherScientificProductions
    /// يربط كل مؤلف بباحث موجود (ResearcherId غير قابل لأن يكون null).
    /// </summary>
    [Range(1, int.MaxValue)]    //تمنع القيم الصفرية والسالبة
    public int ResearcherId { get; set; }

    /// <summary>اسم المؤلف كما يظهر على العمل.</summary>
    [MaxLength(200)]
    public string? AuthorName { get; set; }   // اسم المؤلف كما يظهر على العمل 

    /// <summary>دور المساهم: مثل FirstAuthor, CorrespondingAuthor, CoAuthor, Supervisor.</summary>
    [MaxLength(100)]
    public string? AuthorRole { get; set; }

    /// <summary>ترتيب المؤلف (1 = الأول). إن تُرك فارغاً يُوضع في آخر القائمة.</summary>
    [Range(1, 1000)]
    public int? AuthorOrder { get; set; }
}

/// <summary>الحقول المشتركة بين الإنشاء والتعديل.</summary>
public class ScientificProductionBaseDto
{
    [MaxLength(500)] public string? Title { get; set; }   //سبب أن Title وType بدون [Required] رغم أنهما إلزاميان
    [MaxLength(100)] public string? Type { get; set; }   //أتحقق منهما في ProductionValidator لأجمع كل الأخطاء بعبارات عربية موحدة. 
    [MaxLength(50)] public string? Status { get; set; }
    [MaxLength(200)] public string? Doi { get; set; }
    public string? Abstract { get; set; }
    [MaxLength(1000)] public string? Keywords { get; set; }

    /// <summary>جهة النشر. نستخدم نفس العمود لاسم المجلة أو المؤتمر عند انطباق ذلك.</summary>
    [MaxLength(300)] public string? PublisherName { get; set; }

    [MaxLength(100)] public string? Language { get; set; }

    /// <summary>التصنيف/التخصص العلمي للعمل (يُستخدم في مؤشرات «حسب التخصص»).</summary>
    [MaxLength(150)] public string? Classification { get; set; }

    public int? PublicationYear { get; set; }
    [MaxLength(50)] public string? Issn { get; set; }
    [MaxLength(50)] public string? Isbn { get; set; }
    [MaxLength(1000)] public string? SourceLink { get; set; }

    /// <summary>مصدر السجل مثل: Manual أو SemanticScholar:paperId.</summary>
    [MaxLength(300)] public string? SourceRecord { get; set; }
}

public class CreateScientificProductionDto : ScientificProductionBaseDto
{
    public List<AuthorInputDto> Authors { get; set; } = new();  //الإنشاء يرث الأساس ويضيف قائمة المؤلفين
}

// يرث الأساس فقط (المؤلفون لهم endpoints مستقلة)
public class UpdateScientificProductionDto : ScientificProductionBaseDto { }

public class AuthorDto
{
    public int Id { get; set; }
    public int ResearcherId { get; set; }
    public string? ResearcherName { get; set; }
    public string? AuthorName { get; set; }
    public string? AuthorRole { get; set; }
    public int? AuthorOrder { get; set; }
}

public class ScientificProductionDto
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Type { get; set; }
    public string? Status { get; set; }
    public string? Doi { get; set; }
    public string? Abstract { get; set; }
    public string? Keywords { get; set; }
    public string? PublisherName { get; set; }
    public string? Language { get; set; }
    public string? Classification { get; set; }
    public int? PublicationYear { get; set; }
    public string? Issn { get; set; }
    public string? Isbn { get; set; }
    public string? SourceLink { get; set; }
    public string? SourceRecord { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public List<AuthorDto> Authors { get; set; } = new();
}

/// <summary>نسخة مختصرة للقوائم ونتائج البحث بلا ملخص ولا كلمات مفتاحية .</summary>
public class ScientificProductionListItemDto
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Type { get; set; }
    public string? Status { get; set; }
    public string? Doi { get; set; }
    public int? PublicationYear { get; set; }
    public string? PublisherName { get; set; }
    public string? Classification { get; set; }
    public List<string> AuthorNames { get; set; } = new();
}

public class ReorderAuthorItemDto    //عنصر إعادة الترتيب: رقم المؤلف والترتيب الجديد
{
    [Range(1, int.MaxValue)] public int AuthorId { get; set; }
    [Range(1, 1000)] public int Order { get; set; }
}

public class ReorderAuthorsDto
{
    [Required, MinLength(1)] public List<ReorderAuthorItemDto> Items { get; set; } = new();
}

public class UpdateAuthorDto    //ما يمكن تعديله في مؤلف قائم: الاسم والدور والترتيب (كلها اختيارية).
{
    [MaxLength(200)] public string? AuthorName { get; set; }
    [MaxLength(100)] public string? AuthorRole { get; set; }
    [Range(1, 1000)] public int? AuthorOrder { get; set; }
}

// ---------- البلاغات ----------

public class CreateReportDto
{
    /// <summary>سبب البلاغ: Plagiarism, WrongAuthor, WrongData, Duplicate, Other.</summary>
    [Required, MaxLength(100)] public string? ReportType { get; set; }

    [Required, MaxLength(2000)] public string? Description { get; set; }
}

public class ProcessReportDto   //للمراجع عند معالجة البلاغ
{
    /// <summary>القرار: Resolve (قبول البلاغ) أو Reject (رفضه).</summary>
    [Required] public string? Decision { get; set; }

    [Required, MaxLength(2000)] public string? Result { get; set; }

    /// <summary>
    /// هل يُؤرشف العمل؟ إن تُرك null تُطبَّق سياسة المنصة:
    /// عند قبول بلاغ انتحال أو تكرار يُؤرشف العمل تلقائياً.
    /// </summary>
    public bool? ArchiveWork { get; set; }
}

//شكل البلاغ المُرجع: عنوان العمل، صاحب البلاغ، النوع، الوصف، التواريخ، الحالة، ونتيجة المعالجة.
public class ReportDto
{
    public int Id { get; set; }
    public int ScientificProductionId { get; set; }
    public string? ScientificProductionTitle { get; set; }
    public int ReporterUserId { get; set; }
    public string? ReportType { get; set; }
    public string? Description { get; set; }
    public DateTime? ReportDate { get; set; }
    public string? Status { get; set; }
    public DateTime? ProcessingDate { get; set; }
    public string? ProcessingResult { get; set; }
}
