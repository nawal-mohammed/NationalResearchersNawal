using System.Text.Json;
using NationalResearchers.Application.Common;
using NationalResearchers.Application.Interfaces;
using NationalResearchers.Data;
using NationalResearchers.Entities;

namespace NationalResearchers.Application.Services;

/// <summary>
/// يكتب سجلاً في جدول AuditLogs لكل عملية حساسة (إنشاء/تعديل/أرشفة/حذف).
/// لا يحفظ بنفسه: يضيف السجل للـ DbContext ويُحفظ مع باقي التغييرات في نفس المعاملة.
/// </summary>
public class AuditService : IAuditService
{
    private static readonly JsonSerializerOptions Json = new()
    {
        // نتجاهل الحلقات المتكررة بين الكيانات إن مُرّر كيان بالخطأ
        ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles
    };

    private readonly AppDbContext _db;               //(القاعدة)
    private readonly ICurrentUser _user;             //(المستخدم) 
    private readonly IHttpContextAccessor _http;     //(عنوان IP) 

    public AuditService(AppDbContext db, ICurrentUser user, IHttpContextAccessor http)
    {
        _db = db;
        _user = user;
        _http = http;
    }

    public void Log(string operation, string entity, object? before, object? after)
    {
        // العمود UserId إلزامي في الجدول، فإن لم يوجد مستخدم نتجاوز التسجيل
        if (_user.UserId is not { } userId) return;

        //لا نستدعي SaveChanges هنا 
        //يحفظه الاستدعاء التالي مع باقي التغييرات فتكون العملية  إما الكل أو لا شي(ذرية)
        _db.AuditLogs.Add(new AuditLog
        {
            UserId = userId,
            OperationType = operation,
            AffectedEntity = entity,
            BeforeValue = before is null ? null : JsonSerializer.Serialize(before, Json),
            AfterValue = after is null ? null : JsonSerializer.Serialize(after, Json),
            Timestamp = DateTime.UtcNow,
            IpAddress = _http.HttpContext?.Connection.RemoteIpAddress?.ToString(),
            CreatedBy = userId
        });
    }
}
