using NationalResearchers.Application.Interfaces;
using NationalResearchers.Application.Services;

namespace NationalResearchers.Application;

/// <summary>
/// بدل أن ننشئ الخدمات بـ new 
/// ندع .NET ينشئها ويحقنها حيث تُطلب. نسجل كل واجهة مع تنفيذها.
/// تسجيل خدمات طبقة Application 
/// في حاوية الـ Dependency Injection.
/// AddScoped = نسخة واحدة لكل طلب HTTP 
/// (مناسب لأن AppDbContext أيضاً Scoped).
/// </summary>
public static class DependencyInjection
{
    //(this IServiceCollection) تسمح باستدعاء 
    //services.AddApplication() في Program.cs.
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<IScientificProductionService, ScientificProductionService>();
        services.AddScoped<IScientificReportService, ScientificReportService>();
        services.AddScoped<ISearchService, SearchService>();
        services.AddScoped<IIndicatorService, IndicatorService>();
        services.AddScoped<IRatingService, RatingService>();
        services.AddScoped<IExternalIdentifierService, ExternalIdentifierService>();
        services.AddScoped<ISemanticScholarService, SemanticScholarService>();
        return services;
    }
}
