namespace NationalResearchers.Domain.Enums;

/// <summary>
/// تجميع القيم النصية في مكان واحد بدل من ان تكون متناثرة في الكود
/// static =  لا ننشئ منه كائن
/// اعندة نصية بدل اينم مشان لا نضطر نحولها مشان قاعدة البيانات واصلا في ميجراشن
/// </summary>
public static class ScientificProductionTypes
{
    public const string Research = "Research";               // بحث علمي
    public const string Book = "Book";                       // كتاب
    public const string BookChapter = "BookChapter";         // فصل كتاب
    public const string Thesis = "Thesis";                   // رسالة علمية
    public const string Report = "Report";                   // تقرير علمي
    public const string NonTraditional = "NonTraditional";   // منشور علمي غير تقليدي

    /// <summary>قائمة كل الأنواع المسموحة، تُستخدم في التحقق من المدخلات.
    /// readonly بدل const لأنها ما تقبل مصفوفات
    ///</summary>
    public static readonly string[] All =
    {
        Research, Book, BookChapter, Thesis, Report, NonTraditional
    };

    ///</summary>
    /// فحص النال باسلوب c# الحديث
    /// يتجاهل حالة الاحرف ويقبل "research" و"RESEARCH".
    ///</summary>
    public static bool IsValid(string? value) =>
        value is not null && All.Contains(value, StringComparer.OrdinalIgnoreCase);
}

public static class ScientificProductionStatuses
{
    public const string Published = "Published";         /// منشور
    public const string Unpublished = "Unpublished";     ///غير منشور
    public const string Archived = "Archived";           /// مؤرشف

    public static readonly string[] All = { Published, Unpublished, Archived };

    public static bool IsValid(string? value) =>
        value is not null && All.Contains(value, StringComparer.OrdinalIgnoreCase);
}

public static class ReportStatuses
{
    public const string Open = "Open";               // جديد
    public const string UnderReview = "UnderReview"; // قيد المراجعة
    public const string Resolved = "Resolved";       // تمت المعالجة (قُبل البلاغ(
    public const string Rejected = "Rejected";       // مرفوض
}

/// <summary>أسباب البلاغ المقبولة.</summary>
public static class ReportTypes
{
    public const string Plagiarism = "Plagiarism";           // انتحال
    public const string WrongAuthor = "WrongAuthor";         // مؤلف خاطئ
    public const string WrongData = "WrongData";             // بيانات خاطئة
    public const string Duplicate = "Duplicate";             // مكرر
    public const string Other = "Other";

    public static readonly string[] All =
        { Plagiarism, WrongAuthor, WrongData, Duplicate, Other };

    public static bool IsValid(string? v) =>
        v is not null && All.Contains(v, StringComparer.OrdinalIgnoreCase);
}

/// <summary>حالات الأعمال المستوردة (ImportedRecord) من Semantic Scholar.</summary>
public static class ImportedRecordStatuses
{
    public const string Suggested = "Suggested"; // مقترح بانتظار قرار الباحث
    public const string Accepted = "Accepted";   // قبل الباحث
    public const string Rejected = "Rejected";   // رفض الباحث
}

/// <summary>أنواع التقييم (Ratings).</summary>
public static class EvaluationTypes
{
    public const string Researcher = "Researcher"; // تقييم باحث
    public const string Organization = "Organization"; // تقييم جهة
}

/// <summary>أسماء المنصات الخارجية المخزنة في ExternalAcademicLink.</summary>
public static class ExternalPlatforms
{
    public const string Orcid = "ORCID";
    public const string SemanticScholar = "SemanticScholar";
    public const string GoogleScholar = "GoogleScholar";
    public const string Scopus = "Scopus";
    public const string ResearchGate = "ResearchGate";
}

/// <summary>أسماء المؤشرات العلمية الخارجية.</summary>
public static class IndicatorTypes
{
    public const string HIndex = "H-Index";
    public const string CitationCount = "CitationCount";
}

/// <summary>أسماء الصلاحيات (Policies) المستخدمة في المشروع.</summary>
public static class AppRoles
{
    public const string Admin = "Admin";
    public const string Reviewer = "Reviewer";
    public const string Researcher = "Researcher";
    public const string User = "User";
}
