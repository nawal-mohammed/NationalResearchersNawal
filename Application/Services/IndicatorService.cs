using Microsoft.EntityFrameworkCore;
using NationalResearchers.Application.Common;
using NationalResearchers.Application.DTOs;
using NationalResearchers.Application.Interfaces;
using NationalResearchers.Data;
using NationalResearchers.Domain.Enums;
using NationalResearchers.Domain.Exceptions;
using NationalResearchers.Entities;

namespace NationalResearchers.Application.Services;

/// <summary>
/// تغطي: عدد الأعمال، حسب النوع، حسب السنة، حسب التخصص (التصنيف)، تجهيز مؤشرات الباحث، 
/// تخزين H-index من مصدر موثوق مع مصدره وتاريخه
/// وإنشاء Snapshots.
/// </summary>
public class IndicatorService : IIndicatorService  //ثوابت أسماء المؤشرات العامة الخمسة. 
{
    // أسماء المؤشرات العامة. الاسم هو مفتاح الحساب (switch) في CalculateAsync.
    public const string TotalProductions = "TotalScientificProductions";
    public const string PublishedProductions = "PublishedScientificProductions";
    public const string CurrentYearProductions = "ProductionsCurrentYear";
    public const string ResearchersWithProductions = "ResearchersWithProductions";
    public const string AverageHIndex = "AverageHIndex";

    private readonly AppDbContext _db;
    private readonly ICurrentUser _user;
    private readonly IAuditService _audit;
    private readonly string[] _trustedSources;

    //نقرأ المصادر الموثوقة من appsettings (Indicators:TrustedSources)
    //وإن غابت نستخدم قائمة افتراضية. 
    public IndicatorService(AppDbContext db, ICurrentUser user, IAuditService audit, IConfiguration config)
    {
        _db = db;
        _user = user;
        _audit = audit;
        // المصادر الموثوقة لقيمة H-index (من appsettings)
        //وإن غابت نستخدم قائمة افتراضية. 
        _trustedSources = config.GetSection("Indicators:TrustedSources").Get<string[]>()
            ?? new[] { "SemanticScholar", "Scopus", "WebOfScience", "GoogleScholar" };
    }

    //مدير/مراجع.
    private bool IsPrivileged =>
        _user.IsInRole(AppRoles.Admin) || _user.IsInRole(AppRoles.Reviewer);

    // ------------------------------------------------------------------
    // مؤشرات باحث
    // ------------------------------------------------------------------
    public async Task<ResearcherIndicatorsDto> GetResearcherIndicatorsAsync(int researcherId, CancellationToken ct)
    {
        //نتأكد من وجود الباحث (404 وإلا).
        if (!await _db.Researchers.AnyAsync(r => r.ResearcherId == researcherId, ct))
            throw new NotFoundException("الباحث غير موجود.");

        // نحسب فقط الأعمال غير المؤرشفة
        var works = _db.ResearcherScientificProductions.AsNoTracking()
            .Where(a => a.ResearcherId == researcherId &&
                        a.ScientificProduction.ScientificProductionStatus != ScientificProductionStatuses.Archived)
            .Select(a => a.ScientificProduction);

        var total = await works.CountAsync(ct);

        // التجميع داخل قاعدة البيانات (GROUP BY) ثم تحويل المفاتيح إلى نص في الذاكرة
        var byType = await works.GroupBy(p => p.ScientificProductionType)
            .Select(g => new { Key = g.Key, Count = g.Count() }).ToListAsync(ct);
        var byYear = await works.GroupBy(p => p.PublicationYear)
            .Select(g => new { Key = g.Key, Count = g.Count() }).ToListAsync(ct);
        var byClass = await works.GroupBy(p => p.ScientificProductionClassification)
            .Select(g => new { Key = g.Key, Count = g.Count() }).ToListAsync(ct);

        var externals = await _db.ResearcherExternalIndicators.AsNoTracking()
            .Where(i => i.ResearcherId == researcherId)
            .ToListAsync(ct);

        // أحدث قيمة لكل نوع مؤشر
        var latest = externals
            .GroupBy(i => i.IndicatorType)
            .Select(g => g.OrderByDescending(i => i.CapturedAt ?? i.CreatedAt).First())
            .Select(i => new ExternalIndicatorDto
            {
                Id = i.ResearcherExternalIndicatorId,
                IndicatorType = i.IndicatorType,
                Value = i.Value,
                Source = i.Source,
                CapturedAt = i.CapturedAt
            })
            .ToList();

        return new ResearcherIndicatorsDto    //نحوّل المفاتيح الفارغة إلى "Unknown" ونرتب القوائم.
        {
            ResearcherId = researcherId,
            TotalProductions = total,
            ByType = byType.Select(x => new CountByKeyDto { Key = x.Key ?? "Unknown", Count = x.Count })
                .OrderByDescending(x => x.Count).ToList(),
            ByYear = byYear.Select(x => new CountByKeyDto { Key = x.Key?.ToString() ?? "Unknown", Count = x.Count })
                .OrderByDescending(x => x.Key).ToList(),
            ByClassification = byClass.Select(x => new CountByKeyDto { Key = x.Key ?? "Unknown", Count = x.Count })
                .OrderByDescending(x => x.Count).ToList(),
            ExternalIndicators = latest
        };
    }

    // ------------------------------------------------------------------
    // حفظ H-index أو غيره مع المصدر والتاريخ
    // ------------------------------------------------------------------
    public async Task<ExternalIndicatorDto> SaveExternalIndicatorAsync(
        int researcherId, SaveExternalIndicatorDto dto, CancellationToken ct)
    {
        var userId = _user.RequireUserId();
        if (!IsPrivileged)
            throw new ForbiddenException("إدخال المؤشرات يدوياً للمدير أو المراجع فقط.");

        if (!await _db.Researchers.AnyAsync(r => r.ResearcherId == researcherId, ct))
            throw new NotFoundException("الباحث غير موجود.");

        var allowedTypes = new[] { IndicatorTypes.HIndex, IndicatorTypes.CitationCount };
        var type = allowedTypes.FirstOrDefault(t => string.Equals(t, dto.IndicatorType, StringComparison.OrdinalIgnoreCase))
            ?? throw new ValidationAppException($"نوع المؤشر غير مدعوم: {string.Join(", ", allowedTypes)}");

        // شرط «عند توفر مصدر موثوق»: نرفض أي مصدر خارج القائمة
        var source = _trustedSources.FirstOrDefault(s => string.Equals(s, dto.Source, StringComparison.OrdinalIgnoreCase))
            ?? throw new ValidationAppException($"المصدر غير موثوق. المصادر المقبولة: {string.Join(", ", _trustedSources)}");

        var entity = AddIndicator(researcherId, type, dto.Value, source, userId);
        _audit.Log("SaveExternalIndicator", nameof(ResearcherExternalIndicator), null, new { researcherId, type, dto.Value, source });
        await _db.SaveChangesAsync(ct);

        return ToDto(entity);  //نضيف سجلاً بالقيمة والمصدر والتاريخ.
    }

    /// <summary>تضيف صفاً جديداً دائماً بدل تعديل القديم، فيتكوّن تاريخ لقيم المؤشر عبر الزمن. </summary>
    private ResearcherExternalIndicator AddIndicator(int researcherId, string type, decimal value, string source, int? userId)
    {
        var entity = new ResearcherExternalIndicator
        {
            ResearcherId = researcherId,
            IndicatorType = type,
            Value = value,
            Source = source,
            CapturedAt = DateTime.UtcNow,   //CapturedAt = الآن
            CreatedBy = userId
        };
        _db.ResearcherExternalIndicators.Add(entity);
        return entity;
    }

    private static ExternalIndicatorDto ToDto(ResearcherExternalIndicator i) => new()  //تحويل المؤشر إلى DTO.
    {
        Id = i.ResearcherExternalIndicatorId,
        IndicatorType = i.IndicatorType,
        Value = i.Value,
        Source = i.Source,
        CapturedAt = i.CapturedAt
    };

    // ------------------------------------------------------------------
    // لقطات المؤشرات العامة
    // ------------------------------------------------------------------
    //Snapshot: صورة ثابتة لقيمة المؤشر في لحظة معينة. نتأكد أن التعريفات موجودة ثم نجلب التعريفات الفعّالة 
    public async Task<IReadOnlyList<IndicatorSnapshotDto>> CreateSnapshotsAsync(CancellationToken ct)
    {
        var userId = _user.RequireUserId();
        if (!IsPrivileged)
            throw new ForbiddenException("إنشاء اللقطات للمدير أو المراجع فقط.");

        await EnsureDefinitionsAsync(userId, ct);

        var definitions = await _db.IndicatorDefinitions
            .Where(d => d.Status == "Active")
            .ToListAsync(ct);

        var now = DateTime.UtcNow;
        var created = new List<IndicatorSnapshot>();


        //لكل تعريف: نحسب قيمته وجودة بياناته. التعريفات التي لا نعرف طريقة حسابها (أضافها شخص يدوياً) نتجاوزها. 
        //. ننشئ لقطة بالقيمة ونهاية الفترة ووقت الحساب وحالة الجودة، ثم نحفظ الكل مرة واحدة.
        foreach (var def in definitions)
        {
            var (value, quality) = await CalculateAsync(def.IndicatorName, ct);
            // تعريفات غير معروفة (أضافها المدير يدوياً) لا نعرف كيف نحسبها فنتجاوزها
            if (quality == "Unsupported") continue;

            var snapshot = new IndicatorSnapshot
            {
                IndicatorDefinitionId = def.IndicatorDefinitionId,
                IndicatorValue = value,
                PeriodEndDate = now,
                CalculationTimestamp = now,
                DataQualityStatus = quality,
                CreatedBy = userId
            };
            _db.IndicatorSnapshots.Add(snapshot);
            snapshot.IndicatorDefinition = def;
            created.Add(snapshot);
        }

        _audit.Log("CreateIndicatorSnapshots", nameof(IndicatorSnapshot), null, new { count = created.Count });
        await _db.SaveChangesAsync(ct);

        return created.Select(MapSnapshot).ToList();
    }

    //عرض اللقطات مع فلتر اختياري باسم المؤشر وصفحات، الأحدث أولاً.
    public async Task<PagedResult<IndicatorSnapshotDto>> ListSnapshotsAsync(
        string? indicatorName, PagingQuery paging, CancellationToken ct)
    {
        var query = _db.IndicatorSnapshots.AsNoTracking().Include(s => s.IndicatorDefinition).AsQueryable();
        if (!string.IsNullOrWhiteSpace(indicatorName))
            query = query.Where(s => s.IndicatorDefinition.IndicatorName == indicatorName);

        var total = await query.CountAsync(ct);
        var rows = await query
            .OrderByDescending(s => s.CalculationTimestamp)
            .Skip((paging.Page - 1) * paging.PageSize)
            .Take(paging.PageSize)
            .ToListAsync(ct);

        return new PagedResult<IndicatorSnapshotDto>
        {
            Items = rows.Select(MapSnapshot).ToList(),
            Page = paging.Page, PageSize = paging.PageSize, TotalCount = total
        };
    }

    //تحويل اللقطة إلى DTO.
    private static IndicatorSnapshotDto MapSnapshot(IndicatorSnapshot s) => new()
    {
        Id = s.IndicatorSnapshotId,
        IndicatorDefinitionId = s.IndicatorDefinitionId,
        IndicatorName = s.IndicatorDefinition?.IndicatorName,
        Value = s.IndicatorValue,
        PeriodStartDate = s.PeriodStartDate,
        PeriodEndDate = s.PeriodEndDate,
        CalculationTimestamp = s.CalculationTimestamp,
        DataQualityStatus = s.DataQualityStatus
    };

    /// <summary>ينشئ تعريفات المؤشرات الافتراضية إن لم تكن موجودة (Seed عند أول استخدام).
    ///عند أول استخدام: تعريف خمسة مؤشرات (الاسم والوصف والنطاق والتكرار ووحدة القياس ونص معادلة الحساب). 
    ///</summary>
    private async Task EnsureDefinitionsAsync(int userId, CancellationToken ct)
    {
        var defaults = new (string Name, string Description, string Unit, string Formula)[]
        {
            (TotalProductions, "إجمالي الأعمال العلمية غير المؤرشفة", "count", "COUNT(ScientificProductions) WHERE Status <> Archived"),
            (PublishedProductions, "عدد الأعمال المنشورة", "count", "COUNT(ScientificProductions) WHERE Status = Published"),
            (CurrentYearProductions, "عدد أعمال السنة الحالية", "count", "COUNT(ScientificProductions) WHERE PublicationYear = current year"),
            (ResearchersWithProductions, "عدد الباحثين الذين لديهم عمل واحد على الأقل", "count", "COUNT(DISTINCT ResearcherId) FROM ResearcherScientificProductions"),
            (AverageHIndex, "متوسط H-index (أحدث قيمة لكل باحث)", "index", "AVG(latest H-Index per researcher)")
        };

        var existing = await _db.IndicatorDefinitions
            .Select(d => d.IndicatorName).ToListAsync(ct);

        foreach (var d in defaults.Where(d => !existing.Contains(d.Name)))
        {
            _db.IndicatorDefinitions.Add(new IndicatorDefinition
            {
                IndicatorName = d.Name,
                IndicatorDescription = d.Description,
                DisplayScope = "Public",
                UpdateFrequency = "OnDemand",
                ImplementationStartDate = DateTime.UtcNow,
                Status = "Active",
                MeasurementUnit = d.Unit,
                CalculationFormula = d.Formula,
                CreatedBy = userId
            });
        }
        await _db.SaveChangesAsync(ct);
    }

    /// <summary>يحسب قيمة مؤشر عام. يعيد (القيمة، جودة البيانات).
    ///الأعمال غير المؤرشفة هي أساس الحساب. 
    ///</summary>
    private async Task<(decimal? Value, string Quality)> CalculateAsync(string? name, CancellationToken ct)
    {
        var notArchived = _db.ScientificProductions.AsNoTracking()
            .Where(p => p.ScientificProductionStatus != ScientificProductionStatuses.Archived);

        switch (name)  //اسم المؤشر: الإجمالي، المنشورة، أعمال السنة الحالية، عدد الباحثين الذين لديهم أعمال (Distinct).
        {
            case TotalProductions:
                return (await notArchived.CountAsync(ct), "Complete");

            case PublishedProductions:
                return (await notArchived.CountAsync(
                    p => p.ScientificProductionStatus == ScientificProductionStatuses.Published, ct), "Complete");

            case CurrentYearProductions:
                var year = DateTime.UtcNow.Year;
                return (await notArchived.CountAsync(p => p.PublicationYear == year, ct), "Complete");

            case ResearchersWithProductions:
                return (await _db.ResearcherScientificProductions.AsNoTracking()
                    .Where(a => a.ScientificProduction.ScientificProductionStatus != ScientificProductionStatuses.Archived)
                    .Select(a => a.ResearcherId).Distinct().CountAsync(ct), "Complete");

            case AverageHIndex:   //نأخذ أحدث قيمة لكل باحث ثم المتوسط. 
                var rows = await _db.ResearcherExternalIndicators.AsNoTracking()
                    .Where(i => i.IndicatorType == IndicatorTypes.HIndex && i.Value != null)
                    .Select(i => new { i.ResearcherId, i.Value, i.CapturedAt, i.CreatedAt })
                    .ToListAsync(ct);
                if (rows.Count == 0) return (null, "NoData");
                var latestPerResearcher = rows.GroupBy(r => r.ResearcherId)
                    .Select(g => g.OrderByDescending(r => r.CapturedAt ?? r.CreatedAt).First().Value!.Value);
                return (Math.Round(latestPerResearcher.Average(), 4), "Partial"); // جزئي لأن بعض الباحثين بلا قيمة

            default:
                return (null, "Unsupported");
        }
    }
}
