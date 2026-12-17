namespace NationalResearchers.Infrastructure.ExternalServices;

/// <summary>
/// إعدادات الاتصال بـ Semantic Scholar، 
/// تُقرأ من قسم "SemanticScholar" 
/// في appsettings.json.
/// مفتاح API اختياري،
/// لكنه يرفع حد الاستخدام. لا نضعه في الملف؛ نستخدم User Secrets:
///   dotnet user-secrets set "SemanticScholar:ApiKey" "xxxx"
/// </summary>
public class SemanticScholarOptions
{
    public const string SectionName = "SemanticScholar";  //اسم القسم في ملف الإعدادات
    // تنبيه أمني: لا نضع مفتاح API داخل الملف المرفوع للمستودع
    //نستخدم User Secrets

    public string BaseUrl { get; set; } = "https://api.semanticscholar.org/";
    public string? ApiKey { get; set; }
    public int TimeoutSeconds { get; set; } = 20; //عنوان الخدمة، المهلة بالثواني 

    //عدد المحاولات الإضافية عند 429 أو أخطاء الخادم.
    public int MaxRetries { get; set; } = 3;

    //أقل فاصل بين طلبين متتاليين (ميلي ثانية) لتفادي تجاوز الحد للاستخدام
    public int MinIntervalMs { get; set; } = 1000;

    //أقصى عدد أعمال تُجلب في عملية اكتشاف واحدة.
    public int MaxPapersPerDiscovery { get; set; } = 100;
}
