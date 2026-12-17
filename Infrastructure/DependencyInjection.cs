using Microsoft.EntityFrameworkCore;
using NationalResearchers.Application.Interfaces;
using NationalResearchers.Data;
using NationalResearchers.Infrastructure.ExternalServices;

namespace NationalResearchers.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))   //تحقق من سلسلة الاتصال 
        {
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is not configured.");
        }

        services.AddDbContext<AppDbContext>(options =>  //يربط AppDbContext 
            options.UseNpgsql(   //بـ PostgreSQL (UseNpgsql) 
                connectionString,
                npgsql => npgsql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName))); //ويحدد مكان الـ Migrations.

        // ---- Semantic Scholar ----
        // نربط قسم "SemanticScholar"
        // من appsettings
        // بالصنف SemanticScholarOptions
        services.Configure<SemanticScholarOptions>(    //يربط قسم الإعدادات بالصنف.
            configuration.GetSection(SemanticScholarOptions.SectionName));

        // AddHttpClient يدير دورة حياة
        // HttpClient بشكل صحيح (يتجنب مشكلة استنزاف المنافذ).
        // نضبط العنوان الأساسي والمهلة ومفتاح API هنا مرة واحدة.
        //AddHttpClient<TInterface, TImpl> يسجل العميل مع 
        //HttpClient  (يتجنب مشكلة استنزاف المنافذ عند إنشاء 
        //HttpClient يدوياً).
        services.AddHttpClient<ISemanticScholarClient, SemanticScholarClient>((sp, http) =>
        {
            var opts = configuration.GetSection(SemanticScholarOptions.SectionName)
                           .Get<SemanticScholarOptions>() ?? new SemanticScholarOptions();

            http.BaseAddress = new Uri(opts.BaseUrl.EndsWith('/') ? opts.BaseUrl : opts.BaseUrl + "/");
            http.Timeout = TimeSpan.FromSeconds(opts.TimeoutSeconds);
            http.DefaultRequestHeaders.Accept.ParseAdd("application/json");
            http.DefaultRequestHeaders.UserAgent.ParseAdd("NationalResearchers/1.0");
            if (!string.IsNullOrWhiteSpace(opts.ApiKey))
                http.DefaultRequestHeaders.Add("x-api-key", opts.ApiKey);
        });

        return services;
    }
}
