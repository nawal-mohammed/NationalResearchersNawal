using Microsoft.EntityFrameworkCore;
using NationalResearchers.API.Filters;
using NationalResearchers.API.Middleware;
using NationalResearchers.Application;
using NationalResearchers.Application.Common;
using NationalResearchers.Data;
using NationalResearchers.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------
// 1) تسجيل الخدمات (Dependency Injection)
// ---------------------------------------------------------------

//AddControllers يفعل نظام الـ 
//يفعل نظام الـ Controllers. AddEndpointsApiExplorer وAddSwaggerGen 
//يولدان وثائق Swagger، 
//ونضيف مرشحنا ليظهر حقلا الهوية.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // يضيف رأسي X-User-Id و X-User-Roles
    // لكل عملية في Swagger UI لتسهيل التجربة
    options.OperationFilter<UserHeadersOperationFilter>();
});

// HttpContext يحتاجه
// CurrentUser و AuditService
//تسجيل HttpContextAccessor وCurrentUser 
//كـ ICurrentUser، 
//ثم AddInfrastructure وAddApplication.
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();

builder.Services.AddInfrastructure(builder.Configuration);   // قاعدة البيانات + Semantic Scholar
builder.Services.AddApplication();                           // خدمات المشروع

// CORS: يسمح لتطبيق الواجهة (React/Angular...)
// بمناداة الـ API.
// العناوين من appsettings
//CORS: نقرأ العناوين المسموح لها من الإعدادات
//بدونه تمنع المتصفحات صفحة الواجهة من مناداة  API.
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        if (allowedOrigins.Length > 0)
            policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();    //بعد هذا السطر لا نسجل خدمات، بل نبني خط المعالجة

// ---------------------------------------------------------------
// 2) طبيق الـ Migrations تلقائياً 
// (اختياري، من appsettings
// ---------------------------------------------------------------
//إن كان Database:MigrateOnStartup مفعلاً 
// نفتح نطاق خدمات (scope) 
//ونطبق MigrateAsync 
//فتُنشأ الجداول تلقائياً. 
if (builder.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

// ---------------------------------------------------------------
// 3) خط معالجة الطلب (Pipeline) - الترتيب مهم
// ---------------------------------------------------------------
// Middleware الأخطاء أولاً ليلتقط كل ما بعده
//ثم Swagger في التطوير فقط.
app.UseMiddleware<ExceptionHandlingMiddleware>();   

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//تحويل http
//إلى https
//ثم CORS،
//ثم Authorization 
// ثم MapControllers   
//لربط المسارات بالـ Controllers، وRun 
// لتشغيل الخادم.
app.UseHttpsRedirection();
app.UseCors();
app.UseAuthorization();
app.MapControllers();

app.Run();
