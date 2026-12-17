using System.Text.Json;
using NationalResearchers.Domain.Exceptions;

namespace NationalResearchers.API.Middleware;

/// <summary>
/// Middleware يلتقط أي استثناء يحدث أثناء معالجة الطلب ويحوّله إلى JSON موحّد.
/// بهذا لا نحتاج try/catch في كل Controller.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        ///المُنشئ يستقبل الاعتماديات من نظام Dependency Injection تلقائياً 
        _next = next;        ///الـ Middleware التالي في السلسلة
        _logger = logger;    ///لتسجيل الأخطاء. 
    }

    public async Task InvokeAsync(HttpContext context)    ///الدالة التي يستدعيها ASP.NET لكل طلب
    {
        try
        {
            // نمرّر الطلب للخطوة التالية في الـ Pipeline
            await _next(context);   /// ننفذ بقية السلسلة وإن حدث استثناء نلتقطه في catch.
        }
        catch (AppException ex)
        {
            // أخطاء متوقعة (404 / 400 / 409 ...): نكتفي بتحذير في السجل لأنها ليست عطلاً في الخادم
            _logger.LogWarning(ex, "Handled application exception: {Message}", ex.Message);
            await WriteAsync(context, ex.StatusCode, ex.Message,
                (ex as ValidationAppException)?.Errors);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // العميل أغلق الاتصال مثلاً أغلق المتصفح؛ لا حاجة لإرجاع شيء
            //الشرط when يحصر الالتقاط بهذه الحالة فقط.
            context.Response.StatusCode = 499;
        }
        catch (Exception ex)
        {
            // خطأ غير متوقع: نسجله كاملاً لكن لا نكشف تفاصيله للعميل 
            _logger.LogError(ex, "Unhandled exception");
            await WriteAsync(context, 500, "حدث خطأ غير متوقع في الخادم.", null);
        }
    }

    private static async Task WriteAsync(HttpContext context, int status, string message,
        IDictionary<string, string[]>? errors)
    {
        if (context.Response.HasStarted) return;
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/json; charset=utf-8";
        var body = JsonSerializer.Serialize(new { status, message, errors },
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        await context.Response.WriteAsync(body);
    }
}
