namespace NationalResearchers.Domain.Exceptions;

/// <summary>
/// عندما تفشل عملية لسبب مثل عمل غير موجود، بيانات خاطئة، تكرار نرمي استثناءً خاصاً بدل إرجاع قيم نال
/// HTTP  برمز مناسب نحول الاستثناء إلى استجابة 
/// فلا نحتاج try/catch في كل Controller
/// </summary>
public abstract class AppException : Exception
{
    protected AppException(string message, int statusCode) : base(message)
        => StatusCode = statusCode;     ///يأخذ الرسالة ورمز الحالة ويمرر الرسالة للأب 
    
    public int StatusCode { get; }     ///للقراءة فقط ويحمل رمز HTTP
}

/// <summary>العنصر المطلوب غير موجود (404).</summary>
public class NotFoundException : AppException
{
    public NotFoundException(string message) : base(message, 404) { }   /// يمرر الرسالة والرقم للأب
                                                                        /// مثل العمل العلمي غير موجود
}

/// <summary>بيانات المدخلات غير صحيحة (400).</summary>
public class ValidationAppException : AppException
{
    public ValidationAppException(string message, IDictionary<string, string[]>? errors = null)
        : base(message, 400) => Errors = errors;       ///يحمل زيادة على الرسالة قاموساً اسم الحقل ومصفوفة رسائل
                                                       /// ليرى المستخدم كل الأخطاء مرة واحدة 

    public IDictionary<string, string[]>? Errors { get; }
}

/// <summary>تعارض مع بيانات موجودة، مثل DOI مكرر (409).</summary>
public class ConflictException : AppException
{
    public ConflictException(string message) : base(message, 409) { }
}

/// <summary>المستخدم غير مسجّل (401).
///عند عدم تحديد المستخدم
///</summary>
public class UnauthorizedAppException : AppException
{
    public UnauthorizedAppException(string message) : base(message, 401) { }
}

/// <summary>المستخدم لا يملك صلاحية العملية (403).</summary>
public class ForbiddenException : AppException
{
    public ForbiddenException(string message) : base(message, 403) { }
}

/// <summary>خطأ في الاتصال بخدمة خارجية مثل Semantic Scholar (502).</summary>
public class ExternalServiceException : AppException
{
    public ExternalServiceException(string message, int statusCode = 502)
        : base(message, statusCode) { }
}
