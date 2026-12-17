using Microsoft.AspNetCore.Mvc.Filters;
using NationalResearchers.Application.Common;
using NationalResearchers.Domain.Exceptions;

namespace NationalResearchers.API.Filters;

/// <summary>
/// Attribute يوضع على
/// الـ Controller 
/// أو الـ Action 
/// لتقييد الدخول بأدوار معينة، مثال:
/// [RequireRoles("Admin", "Reviewer")]
/// يكفي أن يملك المستخدم أحد الأدوار المذكورة. عند الفشل يرمي استثناء يحوّله الـ Middleware 
/// إلى401 أو 403.
/// عندما نضيف JWT لاحقاً يمكن استبداله بـ [Authorize(Roles = "...")] القياسي.
/// </summary>
 
//الصنف يرث Attribute 
//فيمكن وضعه على Controller أو Action، 
//ويطبّق IAsyncActionFilter 
//فيعمل قبل تنفيذ الـ Action. 
//AttributeUsage يحدد أين يوضع ويسمح بتكراره.
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public class RequireRolesAttribute : Attribute, IAsyncActionFilter
{
    private readonly string[] _roles;

    //params string[] تسمح بكتابة 
    //[RequireRoles("Admin","Reviewer")] أو [RequireRoles] بلا أي دور (أي مستخدم مسجل).
    public RequireRolesAttribute(params string[] roles) => _roles = roles;

    //نجلب ICurrentUser 
    //من RequestServices 
    //(لأن Attribute لا يدعم الحقن بالمُنشئ). 
    //بلا مستخدم → 401
    //إن حُددت أدوار ولم يملك أياً منها → 403
    //الاستثناء المرمي يلتقطه ExceptionHandlingMiddleware.
    public Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var user = context.HttpContext.RequestServices.GetRequiredService<ICurrentUser>();

        if (user.UserId is null)
            throw new UnauthorizedAppException("يجب تسجيل الدخول (الرأس X-User-Id).");

        if (_roles.Length > 0 && !_roles.Any(user.IsInRole))
            throw new ForbiddenException($"هذه العملية تتطلب أحد الأدوار: {string.Join(", ", _roles)}.");

        return next();   //next() ينفذ الـ Action. 
    }
}
