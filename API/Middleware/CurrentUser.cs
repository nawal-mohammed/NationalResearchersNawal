using NationalResearchers.Application.Common;
using NationalResearchers.Domain.Exceptions;

namespace NationalResearchers.API.Middleware;

/// <summary>
/// تنفيذ ICurrentUser. المشروع الحالي لا يحتوي على نظام مصادقة (JWT) بعد،
/// لذلك نقرأ الهوية من رأسين (Headers) في الطلب:
///   X-User-Id    : رقم المستخدم (UserId)
///   X-User-Roles : أدوار مفصولة بفاصلة، مثل: Admin,Reviewer
/// عند إضافة JWT لاحقاً نستبدل هذا الصنف فقط (يقرأ من Claims) دون تغيير أي خدمة.
/// تنبيه: هذه الطريقة للتطوير فقط ولا تصلح للإنتاج لأن أي أحد يستطيع كتابة الرأس.
/// </summary>
public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _accessor;  //هو الطريقة للوصول إلى الطلب الحالي من خارج الـ Controller
                                                      //يجب تسجيله في Program.cs بـ AddHttpContextAccessor() 

    public CurrentUser(IHttpContextAccessor accessor) => _accessor = accessor;

    public int? UserId    // نقرأ قيمة الرأس
    {
        get
        {
            // intTryParse تحاول التحويل بدون رمي استثناء
            //وتعطي الناتج عبر out var id
            //نقبل فقط الأرقام الأكبر من صفر وإلا null
            var raw = _accessor.HttpContext?.Request.Headers["X-User-Id"].FirstOrDefault();
            return int.TryParse(raw, out var id) && id > 0 ? id : null;
        }
    }

    public IReadOnlyCollection<string> Roles    //نقسم نص الأدوار عند الفاصلة
    {
        get
        {
            //مثال: "Admin, Reviewer" → [Admin, Reviewer]
            var raw = _accessor.HttpContext?.Request.Headers["X-User-Roles"].FirstOrDefault();
            if (string.IsNullOrWhiteSpace(raw)) return Array.Empty<string>();
            return raw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        }
    }

    public bool IsInRole(string role) =>
        Roles.Contains(role, StringComparer.OrdinalIgnoreCase);   //نقارن مع تجاهل حالة الأحرف

    //إن لم يوجد مستخدم نرمي 401
    public int RequireUserId() =>
        UserId ?? throw new UnauthorizedAppException("يجب تحديد المستخدم (الرأس X-User-Id).");
}
