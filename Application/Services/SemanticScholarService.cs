using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using NationalResearchers.Application.Common;
using NationalResearchers.Application.DTOs;
using NationalResearchers.Application.Interfaces;
using NationalResearchers.Application.Mappings;
using NationalResearchers.Data;
using NationalResearchers.Domain.Enums;
using NationalResearchers.Domain.Exceptions;
using NationalResearchers.Entities;
using NationalResearchers.Infrastructure.ExternalServices;

namespace NationalResearchers.Application.Services;

/// <summary>
/// منطق التكامل مع Semantic Scholar:
///  1) اكتشاف الأعمال المحتملة للباحث وحفظها كـ "مقترحة" (ImportedRecords) دون اعتبارها ملكاً له.
///  2) قرار الباحث بالقبول أو الرفض (القبول فقط ينشئ العمل ويربطه به).
///  3) تحديث المؤشرات (H-index) وبيانات الأعمال من المصدر.
/// مبدأ أساسي من المتطلبات: نتيجة Semantic Scholar لا تعني ملكية مؤكدة.
/// لذلك الأعمال المكتشفة تُحفظ كمقترحات (ImportedRecords بحالة Suggested) 
/// ولا تُنشأ كأعمال ولا تُربط بالباحث إلا بقبوله الصريح.
/// </summary>

//يعتمد على ISemanticScholarClient (الاتصال) 
//وليس HttpClient مباشرة، 
//ويقرأ الإعدادات عبر IOptions.
public class SemanticScholarService : ISemanticScholarService
{
    private readonly AppDbContext _db;
    private readonly ISemanticScholarClient _client;
    private readonly ICurrentUser _user;
    private readonly IAuditService _audit;
    private readonly SemanticScholarOptions _options;

    //حقن الاعتماديات.
    public SemanticScholarService(AppDbContext db, ISemanticScholarClient client, ICurrentUser user,
        IAuditService audit, IOptions<SemanticScholarOptions> options)
    {
        _db = db;
        _client = client;
        _user = user;
        _audit = audit;
        _options = options.Value;
    }

    //: مدير/مراجع.
    private bool IsPrivileged =>
        _user.IsInRole(AppRoles.Admin) || _user.IsInRole(AppRoles.Reviewer);

    // ------------------------------------------------------------------
    // 1) اكتشاف الأعمال المحتملة
    // ------------------------------------------------------------------

    //GetResearcherForManageAsync تتحقق أن المستخدم صاحب الملف أو مدير. 
    //GetLinkedAuthorIdAsync تجلب معرف Semantic Scholar 
    //المحفوظ للباحث (وإلا 400 يطلب ربطه أولاً).
    public async Task<DiscoverWorksResultDto> DiscoverWorksAsync(int researcherId, CancellationToken ct)
    {
        var userId = _user.RequireUserId();
        var researcher = await GetResearcherForManageAsync(researcherId, userId, ct);
        var authorId = await GetLinkedAuthorIdAsync(researcherId, ct);

        // نجلب الصفحات من 100  حتى نصل للحد الأقصى أو تنتهي النتائج
        //ثم نقتطع العدد المسموح بـ Take.
        var papers = new List<S2PaperDto>();
        var offset = 0;
        while (papers.Count < _options.MaxPapersPerDiscovery)
        {
            var page = await _client.GetAuthorPapersAsync(authorId, offset, 100, ct);
            if (page.Items.Count == 0) break;
            papers.AddRange(page.Items);
            offset += page.Items.Count;
            if (offset >= page.Total) break;
        }
        papers = papers.Take(_options.MaxPapersPerDiscovery).ToList();

        //نجلب مراجع الأعمال المعروفة مسبقاً لهذا الباحث (أياً كانت حالتها) في HashSet 
        //لسرعة البحث فلا نقترح العمل مرتين، ولا نقترح ما رفضه سابقاً.
        var knownRefs = (await _db.ImportedRecords.AsNoTracking()
            .Where(i => i.ResearcherId == researcherId)
            .Select(i => i.ExternalReference).ToListAsync(ct)).ToHashSet();

        var result = new DiscoverWorksResultDto { ResearcherId = researcherId };

        //لكل عمل: (1) غير مكتمل → نتجاوزه ونعدّه. 
        //(2) معروف → نعدّه 
        //AlreadyKnown. (3) موجود فعلاً ومربوط بالباحث بنفس 
        //DOI → معروف أيضاً.
        foreach (var paper in papers)
        {
            // النتائج غير المكتملة (بلا عنوان أو معرف أو مؤلفين) نتجاوزها ونعدّها
            if (!paper.IsComplete || string.IsNullOrWhiteSpace(paper.PaperId))
            {
                result.SkippedIncomplete++;
                continue;
            }

            if (knownRefs.Contains(paper.PaperId))
            {
                result.AlreadyKnown++;
                continue;
            }

            // إن كان العمل موجوداً ومربوطاً بهذا الباحث (بنفس DOI) فلا داعي لاقتراحه
            var doi = IdentifierHelper.NormalizeDoi(paper.Doi);
            if (doi is not null && await _db.ResearcherScientificProductions.AnyAsync(a =>
                    a.ResearcherId == researcherId && a.ScientificProduction.Doi == doi, ct))
            {
                result.AlreadyKnown++;
                continue;
            }

            //نضيف مقترحاً بحالة Suggested 
            //وبدرجة التطابق (ComputeMatchingScore) 
            //ونزيد عداد الجديد. ثم نسجل التدقيق ونحفظ.
            _db.ImportedRecords.Add(new ImportedRecord
            {
                ResearcherId = researcherId,
                ExternalReference = paper.PaperId,
                RecordStatus = ImportedRecordStatuses.Suggested,
                MatchingScore = ComputeMatchingScore(researcher.Name, authorId, paper),
                CreatedBy = userId
            });
            knownRefs.Add(paper.PaperId);
            result.NewSuggestions++;
        }

        _audit.Log("DiscoverWorks", nameof(ImportedRecord), null, new { researcherId, result.NewSuggestions });
        await _db.SaveChangesAsync(ct);
        return result;
    }

    //عرض المقترحات بفلتر حالة اختياري، الأعلى تطابقاً أولاً (OrderByDescending(MatchingScore)).
    public async Task<PagedResult<SuggestedWorkDto>> ListSuggestionsAsync(
        int researcherId, string? status, PagingQuery paging, CancellationToken ct)
    {
        var userId = _user.RequireUserId();
        await GetResearcherForManageAsync(researcherId, userId, ct);

        var query = _db.ImportedRecords.AsNoTracking().Where(i => i.ResearcherId == researcherId);
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(i => i.RecordStatus == status);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(i => i.MatchingScore)
            .ThenBy(i => i.ImportedRecordId)
            .Skip((paging.Page - 1) * paging.PageSize)
            .Take(paging.PageSize)
            .Select(i => new SuggestedWorkDto
            {
                ImportedRecordId = i.ImportedRecordId,
                ExternalReference = i.ExternalReference,
                Status = i.RecordStatus,
                MatchingScore = i.MatchingScore
            })
            .ToListAsync(ct);

        return new PagedResult<SuggestedWorkDto>
        {
            Items = items, Page = paging.Page, PageSize = paging.PageSize, TotalCount = total
        };
    }

    // ------------------------------------------------------------------
    // 2) قرار الباحث
    // ------------------------------------------------------------------
    public async Task<SuggestedWorkDto> DecideAsync(
        int researcherId, int importedRecordId, WorkDecisionDto dto, CancellationToken ct)
    {
        var userId = _user.RequireUserId();

        var researcher = await _db.Researchers.FirstOrDefaultAsync(r => r.ResearcherId == researcherId, ct)
            ?? throw new NotFoundException("الباحث غير موجود.");

        // القرار للباحث نفسه فقط، لأنه هو من يؤكد ملكية العمل
        if (researcher.UserId != userId)   //(مقارنة researcher.UserId مع المستخدم) 
            throw new ForbiddenException("قرار القبول أو الرفض للباحث صاحب الملف فقط.");

        var accept = string.Equals(dto.Decision, "Accept", StringComparison.OrdinalIgnoreCase);
        var reject = string.Equals(dto.Decision, "Reject", StringComparison.OrdinalIgnoreCase);
        if (!accept && !reject) throw new ValidationAppException("القرار يجب أن يكون Accept أو Reject.");

        var record = await _db.ImportedRecords
            .FirstOrDefaultAsync(i => i.ImportedRecordId == importedRecordId && i.ResearcherId == researcherId, ct)
            ?? throw new NotFoundException("السجل المقترح غير موجود.");

        if (record.RecordStatus != ImportedRecordStatuses.Suggested)   //ونتأكد أن السجل ما زال Suggested.
            throw new ConflictException("تم اتخاذ قرار على هذا السجل مسبقاً.");

        //الرفض: نغيّر الحالة فقط. القبول: نجلب العمل من المصدر (نرمي 502 إن لم يعد موجوداً أو كان ناقصاً)، 
        //ثم AttachPaperAsync تنشئ العمل وتربطه، 
        //ثم تصبح الحالة Accepted.
        if (reject)
        {
            record.RecordStatus = ImportedRecordStatuses.Rejected;
            record.UpdatedBy = userId;
        }
        else
        {
            // جلب بيانات العمل من المصدر عند القبول
            var paper = await _client.GetPaperAsync(record.ExternalReference!, ct)
                ?? throw new ExternalServiceException("لم يعد العمل متاحاً في Semantic Scholar.", 502);
            if (!paper.IsComplete)
                throw new ExternalServiceException("بيانات العمل في المصدر غير مكتملة، لا يمكن قبوله.", 502);

            var s2AuthorId = await _db.ExternalAcademicLinks.AsNoTracking()
                .Where(l => l.ResearcherId == researcherId && l.PlatformName == ExternalPlatforms.SemanticScholar)
                .Select(l => l.ExternalIdentifier).FirstOrDefaultAsync(ct);
            await AttachPaperAsync(researcher, paper, s2AuthorId, userId, ct);
            record.RecordStatus = ImportedRecordStatuses.Accepted;
            record.UpdatedBy = userId;
        }

        _audit.Log("DecideSuggestedWork", nameof(ImportedRecord), null, new { importedRecordId, record.RecordStatus });
        await _db.SaveChangesAsync(ct);

        return new SuggestedWorkDto
        {
            ImportedRecordId = record.ImportedRecordId,
            ExternalReference = record.ExternalReference,
            Status = record.RecordStatus,
            MatchingScore = record.MatchingScore
        };
    }

    /// <summary>ينشئ العمل
    /// (أو يعيد استخدام الموجود بنفس DOIاو المصدر)
    /// ننشئ العمل أو نعيد استخدام الموجود: 
    /// نبحث بالـ DOI 
    /// أو بنفس مرجع المصدر "SemanticScholar:{id}". 
    /// إن لم يوجد نبني ScientificProduction: 
    /// العنوان مقتطعاً لـ 500 حرف (Truncate)،
    /// النوع بـ MapType
    /// الحالة حسب وجود سنة، جهة النشر من Venue
    /// الرابط، ومصدر السجل.
    /// ويربطه بالباحث.</summary>
    private async Task AttachPaperAsync(Researcher researcher, S2PaperDto paper, string? s2AuthorId, int userId, CancellationToken ct)
    {
        var doi = IdentifierHelper.NormalizeDoi(paper.Doi);
        if (!IdentifierHelper.IsValidDoi(doi)) doi = null;
        var sourceRecord = $"SemanticScholar:{paper.PaperId}";

        // 1) هل العمل موجود مسبقاً في النظام (DOI أو نفس مصدر الاستيراد)
        var work = await _db.ScientificProductions
            .Include(p => p.ResearcherScientificProductions)
            .FirstOrDefaultAsync(p => (doi != null && p.Doi == doi) || p.SourceRecord == sourceRecord, ct);

        if (work is null)  // DOI غير الصالح نهمله (نال) حتى لا يخرق القيد.
        {
            work = new ScientificProduction
            {
                ScientificProductionTitle = Truncate(paper.Title!.Trim(), 500)!,
                ScientificProductionType = MapType(paper.PublicationTypes),
                ScientificProductionStatus = paper.Year is null
                    ? ScientificProductionStatuses.Unpublished : ScientificProductionStatuses.Published,
                Doi = doi,
                ScientificProductionAbstract = paper.Abstract,
                PublisherName = Truncate(paper.Venue, 300),
                PublicationYear = paper.Year,
                SourceLink = Truncate(paper.Url, 1000),
                SourceRecord = Truncate(sourceRecord, 300),
                CreatedBy = userId
            };
            _db.ScientificProductions.Add(work);
        }

        // 2) ربط الباحث إن لم يكن مربوطاً
        //إن كان مربوطاً نخرج. وإلا نحدد ترتيبه: موضع معرفه في قائمة مؤلفي المصدر (FindIndex)، 
        //وإن كان الترتيب مأخوذاً نضعه في آخر القائمة. ثم نضيف سجل الربط.
        if (work.ResearcherScientificProductions.Any(a => a.ResearcherId == researcher.ResearcherId)) return;

        // ترتيب المؤلف كما في المصدر إن أمكن (موضع معرّفه في قائمة مؤلفي العمل)، وإلا في النهاية
        var s2Index = string.IsNullOrEmpty(s2AuthorId) ? -1 : paper.Authors.FindIndex(a => a.AuthorId == s2AuthorId);
        var order = (work.ResearcherScientificProductions.Max(a => a.AuthorOrder) ?? 0) + 1;
        if (s2Index >= 0 && !work.ResearcherScientificProductions.Any(a => a.AuthorOrder == s2Index + 1))
            order = s2Index + 1;

        work.ResearcherScientificProductions.Add(new ResearcherScientificProduction
        {
            ResearcherId = researcher.ResearcherId,
            AuthorName = researcher.Name,
            AuthorOrder = order,
            CreatedBy = userId
        });
    }

    // ------------------------------------------------------------------
    // 3) تحديث المؤشرات والبيانات
    // ------------------------------------------------------------------

    //تحديث المؤشرات: نجلب المؤلف من المصدر ونضيف صفين جديدين: 
    //H-index وعدد الاقتباسات، 
    //المصدر SemanticScholar  
    //والتاريخ الآن. (لا نكتب فوق القيم القديمة)
    //نرجع H-index إن توفر.
    public async Task<ExternalIndicatorDto?> RefreshResearcherIndicatorsAsync(int researcherId, CancellationToken ct)
    {
        var userId = _user.RequireUserId();
        await GetResearcherForManageAsync(researcherId, userId, ct);
        var authorId = await GetLinkedAuthorIdAsync(researcherId, ct);

        var author = await _client.GetAuthorAsync(authorId, ct)
            ?? throw new NotFoundException("المؤلف غير موجود في Semantic Scholar.");

        var now = DateTime.UtcNow;
        ResearcherExternalIndicator? hIndex = null;

        if (author.HIndex is { } h)
        {
            hIndex = new ResearcherExternalIndicator
            {
                ResearcherId = researcherId, IndicatorType = IndicatorTypes.HIndex, Value = h,
                Source = ExternalPlatforms.SemanticScholar, CapturedAt = now, CreatedBy = userId
            };
            _db.ResearcherExternalIndicators.Add(hIndex);
        }

        if (author.CitationCount is { } c)
        {
            _db.ResearcherExternalIndicators.Add(new ResearcherExternalIndicator
            {
                ResearcherId = researcherId, IndicatorType = IndicatorTypes.CitationCount, Value = c,
                Source = ExternalPlatforms.SemanticScholar, CapturedAt = now, CreatedBy = userId
            });
        }

        _audit.Log("RefreshIndicators", nameof(ResearcherExternalIndicator), null, new { researcherId, author.HIndex });
        await _db.SaveChangesAsync(ct);

        return hIndex is null ? null : new ExternalIndicatorDto
        {
            Id = hIndex.ResearcherExternalIndicatorId,
            IndicatorType = hIndex.IndicatorType,
            Value = hIndex.Value,
            Source = hIndex.Source,
            CapturedAt = hIndex.CapturedAt
        };
    }

    //تحديث عمل مستورد: للمؤلف أو المدير. العمل يجب أن يبدأ مصدره بـ "SemanticScholar:". 
    //نجلب البيانات الحديثة.
    public async Task<ScientificProductionDto> RefreshProductionAsync(int productionId, CancellationToken ct)
    {
        var userId = _user.RequireUserId();

        var work = await _db.ScientificProductions
            .Include(p => p.ResearcherScientificProductions).ThenInclude(a => a.Researcher)
            .FirstOrDefaultAsync(p => p.ScientificProductionId == productionId, ct)
            ?? throw new NotFoundException("العمل العلمي غير موجود.");

        var isAuthor = work.ResearcherScientificProductions.Any(a => a.Researcher.UserId == userId);
        if (!IsPrivileged && !isAuthor)
            throw new ForbiddenException("لا تملك صلاحية تحديث هذا العمل.");

        const string prefix = "SemanticScholar:";
        if (work.SourceRecord is null || !work.SourceRecord.StartsWith(prefix, StringComparison.Ordinal))
            throw new ValidationAppException("هذا العمل غير مستورد من Semantic Scholar.");

        var paper = await _client.GetPaperAsync(work.SourceRecord[prefix.Length..], ct)
            ?? throw new NotFoundException("العمل لم يعد موجوداً في Semantic Scholar.");

        // سياسة التحديث: نملأ الحقول الفارغة فقط ولا نكتب فوق ما أدخله الباحث بنفسه. 
        if (string.IsNullOrWhiteSpace(work.ScientificProductionAbstract)) work.ScientificProductionAbstract = paper.Abstract;
        if (work.PublicationYear is null) work.PublicationYear = paper.Year;
        if (string.IsNullOrWhiteSpace(work.PublisherName)) work.PublisherName = Truncate(paper.Venue, 300);
        if (string.IsNullOrWhiteSpace(work.SourceLink)) work.SourceLink = Truncate(paper.Url, 1000);

        if (work.Doi is null)   //DOI يُضاف فقط إن كان فارغاً وغير مستخدم. 
        {
            var doi = IdentifierHelper.NormalizeDoi(paper.Doi);
            if (IdentifierHelper.IsValidDoi(doi) &&
                !await _db.ScientificProductions.AnyAsync(p => p.Doi == doi, ct))
                work.Doi = doi;
        }

        // وقت الجلب يُحفظ في UpdatedAt (نضبطه صراحة حتى لو لم تتغير أي قيمة)
        work.UpdatedAt = DateTime.UtcNow;
        work.UpdatedBy = userId;

        _audit.Log("RefreshProduction", nameof(ScientificProduction), null, new { productionId });
        await _db.SaveChangesAsync(ct);
        return work.ToDto();
    }

    // ------------------------------------------------------------------
    // دوال مساعدة
    // ------------------------------------------------------------------

    //تتحقق من وجود الباحث وأن المستخدم صاحبه أو مدير.
    private async Task<Researcher> GetResearcherForManageAsync(int researcherId, int userId, CancellationToken ct)
    {
        var researcher = await _db.Researchers.AsNoTracking()
            .FirstOrDefaultAsync(r => r.ResearcherId == researcherId, ct)
            ?? throw new NotFoundException("الباحث غير موجود.");

        if (!IsPrivileged && researcher.UserId != userId)
            throw new ForbiddenException("هذه العملية لصاحب الملف أو المدير/المراجع فقط.");
        return researcher;
    }

    ///يقرأ معرف مؤلف Semantic Scholar 
    //من ExternalAcademicLinks.من جدول الروابط الخارجية 
    private async Task<string> GetLinkedAuthorIdAsync(int researcherId, CancellationToken ct)
    {
        var id = await _db.ExternalAcademicLinks.AsNoTracking()
            .Where(l => l.ResearcherId == researcherId && l.PlatformName == ExternalPlatforms.SemanticScholar)
            .Select(l => l.ExternalIdentifier).FirstOrDefaultAsync(ct);

        if (string.IsNullOrWhiteSpace(id))
            throw new ValidationAppException("اربط معرّف Semantic Scholar بالباحث أولاً (واجهة المعرفات الخارجية).");
        return id;
    }

    /// <summary>
    /// درجة التطابق 0-100: تشابه اسم الباحث مع اسم المؤلف المرتبط بالمعرف داخل العمل.
    ///  نقسم الاسمين إلى كلمات بـ Regex.Split 
    ///  على غير الحروف، ونحسب 
    ///  Jaccard = المشترك ÷ الاتحاد × 100. 
    /// الأسماء بحروف مختلفة (عربي مقابل إنجليزي) تعطي 0 وتحتاج مراجعة بشرية.
    /// </summary>
    private static decimal ComputeMatchingScore(string? researcherName, string authorId, S2PaperDto paper)
    {
        var s2Name = paper.Authors.FirstOrDefault(a => a.AuthorId == authorId)?.Name;
        if (string.IsNullOrWhiteSpace(researcherName) || string.IsNullOrWhiteSpace(s2Name)) return 0;

        static HashSet<string> Tokens(string s) =>
            Regex.Split(s.ToLowerInvariant(), @"[^\p{L}]+").Where(t => t.Length > 1).ToHashSet();

        var a = Tokens(researcherName);
        var b = Tokens(s2Name);
        if (a.Count == 0 || b.Count == 0) return 0;
        var union = a.Union(b).Count();
        return Math.Round(100m * a.Intersect(b).Count() / union, 2);
    }

    //تحويل نوع المصدر: Book → كتاب
    //BookSection → فصل كتاب
    // غيرها بحث.
    private static string MapType(IEnumerable<string> s2Types)
    {
        var types = s2Types.ToList();
        if (types.Contains("Book")) return ScientificProductionTypes.Book;
        if (types.Contains("BookSection")) return ScientificProductionTypes.BookChapter;
        return ScientificProductionTypes.Research; // JournalArticle, Conference, Review ... كلها بحث
    }

    //اقتطاع النص ليناسب طول العمود حتى لا يفشل الحفظ.
    private static string? Truncate(string? value, int max) =>
        value is null ? null : (value.Length <= max ? value : value[..max]);
}
