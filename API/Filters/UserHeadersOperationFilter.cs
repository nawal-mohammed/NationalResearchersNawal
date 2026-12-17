using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace NationalResearchers.API.Filters;

/// <summary>
/// يضيف حقلي X-User-Id و X-User-Roles 
/// إلى كل عملية في Swagger UI
/// حتى نستطيع تجربة الـ API 
/// يدوياً بدون نظام تسجيل دخول.
/// </summary>
public class UserHeadersOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        //نضمن وجود قائمة Parameters 
        //(??= تعيّن إن كانت null) ثم نضيف المعاملين.
        operation.Parameters ??= new List<OpenApiParameter>();

        operation.Parameters.Add(new OpenApiParameter
        {
            Name = "X-User-Id",
            In = ParameterLocation.Header,   //يعني أن القيمة ترسل في رأس الطلب. 
            Required = false,     //لأن بعض العمليات عامة.
            Description = "رقم المستخدم الحالي (للتطوير فقط)",
            Schema = new OpenApiSchema { Type = "integer" }
        });
        operation.Parameters.Add(new OpenApiParameter
        {
            Name = "X-User-Roles",
            In = ParameterLocation.Header,
            Required = false,
            Description = "الأدوار مفصولة بفاصلة مثل Admin,Reviewer (للتطوير فقط)",
            Schema = new OpenApiSchema { Type = "string" }
        });
    }
}
