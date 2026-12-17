namespace NationalResearchers.Application.Common;

/// <summary>
/// الخدمات تحتاج أن تعرف من هو المستخدم الحالي وما أدواره
/// يعطي الخدمات معلومات المستخدم الحالي دون أن تعتمد على HttpContext 
/// (هذا يسهّل الاختبار ويجعل الطبقات منفصلة).
/// </summary>
public interface ICurrentUser
{
    /// رقم المستخدم، أو نال إذا لم يُسجّل الدخول.
    int? UserId { get; }

    /// أدوار المستخدم للقراءة فقط (Admin, Reviewer ...).
    IReadOnlyCollection<string> Roles { get; }

    bool IsInRole(string role);     ///هل يملك المستخدم هذا الدور؟

    /// يرمي UnauthorizedAppException إذا لم يكن هناك مستخدم.
    int RequireUserId();
}
