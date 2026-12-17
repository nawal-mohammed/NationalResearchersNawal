using Microsoft.EntityFrameworkCore;
using NationalResearchers.Application.Common;
using NationalResearchers.Application.DTOs;
using NationalResearchers.Application.Interfaces;
using NationalResearchers.Data;
using NationalResearchers.Domain.Enums;
using NationalResearchers.Domain.Exceptions;

namespace NationalResearchers.Application.Services;

/// <summary>
/// البحث المتقدم عن الباحثين والإنتاج العلمي.
/// البحث بالاسم العربي والإنجليزي والتخصص والمؤهل والجهة والموقع والاهتمام، والبحث في الأعمال بالعنوان والنوع 
/// والسنة والمؤلف وDOI وجهة النشر، ودمج المعايير، والفلاتر، والترتيب، والصفحات، والبحث الجزئي، وحسب الصلاحيات والخصوصية
/// - دمج عدة معايير (AND بينها).
/// - بحث جزئي غير حساس لحالة الأحرف عبر ILIKE (خاص بـ PostgreSQL).
/// - ترتيب + Pagination.
/// - إظهار النتائج حسب صلاحية المستخدم واحترام خصوصية الملفات.
/// كل الاستعلامات AsNoTracking لأنها قراءة فقط (أسرع وأقل استهلاكاً للذاكرة).
/// </summary>
public class SearchService : ISearchService
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _user;
    private readonly string[] _publicStatuses;

    public SearchService(AppDbContext db, ICurrentUser user, IConfiguration config)
    {
        _db = db;
        _user = user;
        // حالات حساب الباحث التي يُسمح بإظهارها للعامة (قابلة للتعديل من appsettings)
        _publicStatuses = config.GetSection("Search:PublicResearcherStatuses").Get<string[]>()
                          ?? new[] { "Active" };  //وإن غابت نستخدم "Active".
    }

    //مدير/مراجع.
    private bool IsPrivileged =>
        _user.IsInRole(AppRoles.Admin) || _user.IsInRole(AppRoles.Reviewer);

    // ------------------------------------------------------------------
    // البحث عن الباحثين
    // ------------------------------------------------------------------
    public async Task<PagedResult<ResearcherSearchItemDto>> SearchResearchersAsync(
        ResearcherSearchQuery s, CancellationToken ct)
    {
        var query = _db.Researchers.AsNoTracking().AsQueryable();

        // الخصوصية: العامة ترى الحسابات الفعّالة فقط، والمدير/المراجع يرون الكل
        if (!IsPrivileged)
            query = query.Where(r => r.AccountStatus != null && _publicStatuses.Contains(r.AccountStatus));

        // الاسم العربي والإنجليزي: كلاهما بحث جزئي في اسم الملف واسم المستخدم
        foreach (var name in new[] { s.ArabicName, s.EnglishName })
        {
            //لا نوحّد الهمزات والتاء المربوطة العربية (أ/إ/آ، ة/ه) لأن ذلك يتطلب دالة تطبيع في القاعدة.
            if (!SearchHelper.HasText(name)) continue;
            var p = SearchHelper.ToContainsPattern(name!);
            query = query.Where(r =>
                EF.Functions.ILike(r.Name!, p) ||
                EF.Functions.ILike(r.User.FirstName!, p) ||
                EF.Functions.ILike(r.User.LastName!, p));
        }

        if (SearchHelper.HasText(s.Specialty))
        {
            var p = SearchHelper.ToContainsPattern(s.Specialty!);
            query = query.Where(r => r.Specialties.Any(x => EF.Functions.ILike(x.ResearchSpecialty.SpecialtyName!, p)));
        }

        if (SearchHelper.HasText(s.Qualification))
        {
            var p = SearchHelper.ToContainsPattern(s.Qualification!);
            query = query.Where(r => r.Qualifications.Any(x =>
                EF.Functions.ILike(x.Qualification.QualificationDegree!, p) ||
                EF.Functions.ILike(x.Qualification.QualificationSpecialization!, p)));
        }

        if (SearchHelper.HasText(s.Organization))
        {
            var p = SearchHelper.ToContainsPattern(s.Organization!);
            query = query.Where(r => r.OrganizationAffiliations.Any(x =>
                EF.Functions.ILike(x.Organization.OrganizationName!, p)));
        }

        if (SearchHelper.HasText(s.Location))
        {
            //الموقع الجغرافي: دولة جهة الباحث أو عنوانها التفصيلي (لا يوجد عمود موقع في ملف الباحث، فنستنتجه من جهاته).
            var p = SearchHelper.ToContainsPattern(s.Location!);
            query = query.Where(r => r.OrganizationAffiliations.Any(x =>
                EF.Functions.ILike(x.Organization.Country!, p) ||
                EF.Functions.ILike(x.Organization.DetailedAddress!, p)));
        }

        if (SearchHelper.HasText(s.Interest))
        {
            var p = SearchHelper.ToContainsPattern(s.Interest!);
            query = query.Where(r => r.Interests.Any(x => EF.Functions.ILike(x.ResearchInterest.InterestName!, p)));
        }

        // البحث العام: يكفي أن يتطابق أي حقل من الحقول التالية
        if (SearchHelper.HasText(s.Q))
        {
            var p = SearchHelper.ToContainsPattern(s.Q!);
            query = query.Where(r =>
                EF.Functions.ILike(r.Name!, p) ||
                EF.Functions.ILike(r.CurrentProfessionalTitle!, p) ||
                r.Specialties.Any(x => EF.Functions.ILike(x.ResearchSpecialty.SpecialtyName!, p)) ||
                r.Interests.Any(x => EF.Functions.ILike(x.ResearchInterest.InterestName!, p)) ||
                r.OrganizationAffiliations.Any(x => EF.Functions.ILike(x.Organization.OrganizationName!, p)));
        }

        var total = await query.CountAsync(ct);   //الإجمالي قبل تقسيم الصفحات (يُستخدم في TotalCount).

        // الترتيب (مع ResearcherId كمعيار ثانٍ ليبقى الترتيب ثابتاً بين الصفحات)
        //حسب عدد الأعمال أو الأحدث أو الاسم 
        var sort = s.SortBy?.ToLowerInvariant();
        IOrderedQueryable<NationalResearchers.Entities.Researcher> ordered = sort switch
        {
            "productions" => s.Descending   //يعكس الاتجاه. 
                ? query.OrderByDescending(r => r.ScientificProductions.Count)
                : query.OrderBy(r => r.ScientificProductions.Count),
            "newest" => query.OrderByDescending(r => r.CreatedAt),
            _ => s.Descending ? query.OrderByDescending(r => r.Name) : query.OrderBy(r => r.Name)
        };
        //معيار ترتيب ثانٍ مهم جداً؛ بدونه قد تتكرر عناصر أو تضيع بين الصفحات لأن الترتيب غير محدد عند تساوي القيم
        ordered = ordered.ThenBy(r => r.ResearcherId);

        var items = await ordered
            //نقسم الصفحة (Skip/Take) 
            .Skip((s.Page - 1) * s.PageSize)
            .Take(s.PageSize)
            .Select(r => new ResearcherSearchItemDto   //ونسقط إلى DTO. 
            {
                //كل التخصصات والاهتمامات والجهات تُجلب كقوائم نصية، وعدد الأعمال لا يشمل المؤرشفة
                ResearcherId = r.ResearcherId,
                Name = r.Name,
                CurrentProfessionalTitle = r.CurrentProfessionalTitle,
                PersonalPhoto = r.PersonalPhoto,
                Specialties = r.Specialties
                    .OrderBy(x => x.SpecialtyOrder ?? int.MaxValue)
                    .Select(x => x.ResearchSpecialty.SpecialtyName ?? string.Empty)
                    .ToList(),
                Interests = r.Interests
                    .Select(x => x.ResearchInterest.InterestName ?? string.Empty)
                    .ToList(),
                Organizations = r.OrganizationAffiliations
                    .Select(x => x.Organization.OrganizationName ?? string.Empty)
                    .ToList(),
                ScientificProductionsCount = r.ScientificProductions.Count(
                    x => x.ScientificProduction.ScientificProductionStatus != ScientificProductionStatuses.Archived)
            })
            .ToListAsync(ct);

        return new PagedResult<ResearcherSearchItemDto>
        {
            Items = items, Page = s.Page, PageSize = s.PageSize, TotalCount = total
        };
    }

    // ------------------------------------------------------------------
    // البحث عن الإنتاج العلمي
    // ------------------------------------------------------------------
    public async Task<PagedResult<ScientificProductionListItemDto>> SearchProductionsAsync(
        ProductionSearchQuery s, CancellationToken ct)
    {
        var query = _db.ScientificProductions.AsNoTracking().AsQueryable();

        // المؤرشف لا يظهر إلا للمدير/المراجع
        if (!IsPrivileged)
            query = query.Where(p => p.ScientificProductionStatus != ScientificProductionStatuses.Archived);

        if (SearchHelper.HasText(s.Title))   //بحث جزئي بالعنوان.
        {
            var p = SearchHelper.ToContainsPattern(s.Title!);
            query = query.Where(x => EF.Functions.ILike(x.ScientificProductionTitle!, p));
        }

        if (SearchHelper.HasText(s.Type))   //النوع: نحوله للصيغة القياسية أو نرمي 400 مع القيم المسموحة
        {
            var canonical = ScientificProductionTypes.All.FirstOrDefault(
                t => string.Equals(t, s.Type, StringComparison.OrdinalIgnoreCase))
                ?? throw new ValidationAppException(
                    $"نوع غير مدعوم. القيم: {string.Join(", ", ScientificProductionTypes.All)}");
            query = query.Where(x => x.ScientificProductionType == canonical); //مطابقة تامة (==) لأن النوع قائمة مغلقة.
        }

        //السنة المحددة، أو نطاق من/إلى.
        if (s.Year is not null) query = query.Where(x => x.PublicationYear == s.Year);
        if (s.YearFrom is not null) query = query.Where(x => x.PublicationYear >= s.YearFrom);
        if (s.YearTo is not null) query = query.Where(x => x.PublicationYear <= s.YearTo);

        if (SearchHelper.HasText(s.AuthorName))  //اسم المؤلف: مؤلف العمل كما كُتب أو اسم ملفه.
        {
            var p = SearchHelper.ToContainsPattern(s.AuthorName!);
            query = query.Where(x => x.ResearcherScientificProductions.Any(a =>
                EF.Functions.ILike(a.AuthorName!, p) || EF.Functions.ILike(a.Researcher.Name!, p)));
        }

        if (SearchHelper.HasText(s.Doi))   //مطابقة تامة بعد التوحيد وليس جزئية لأنه معرّف فريد
        {
            // DOI يُطابق مطابقة تامة بعد التوحيد (وليس جزئياً) لأنه معرّف فريد
            var doi = IdentifierHelper.NormalizeDoi(s.Doi);
            query = query.Where(x => x.Doi == doi);
        }

        if (SearchHelper.HasText(s.Publisher))   //جهة النشر جزئياً.
        {
            var p = SearchHelper.ToContainsPattern(s.Publisher!);
            query = query.Where(x => EF.Functions.ILike(x.PublisherName!, p));
        }

        if (SearchHelper.HasText(s.Classification))   //التصنيف/التخصص جزئياً.
        {
            var p = SearchHelper.ToContainsPattern(s.Classification!);
            query = query.Where(x => EF.Functions.ILike(x.ScientificProductionClassification!, p));
        }

        if (SearchHelper.HasText(s.Q))   //بحث عام في العنوان والكلمات المفتاحية وجهة النشر وDOI.
        {
            var p = SearchHelper.ToContainsPattern(s.Q!);
            query = query.Where(x =>
                EF.Functions.ILike(x.ScientificProductionTitle!, p) ||
                EF.Functions.ILike(x.Keywords!, p) ||
                EF.Functions.ILike(x.PublisherName!, p) ||
                EF.Functions.ILike(x.Doi!, p));
        }

        var total = await query.CountAsync(ct);   //الإجمالي.

        //الترتيب: بالعنوان أو بالسنة أو الأحدث (افتراضي: السنة تنازلياً) مع معيار ثانوي بالمعرف.
        var sort = s.SortBy?.ToLowerInvariant();
        IOrderedQueryable<NationalResearchers.Entities.ScientificProduction> ordered = sort switch
        {
            "title" => s.Descending
                ? query.OrderByDescending(x => x.ScientificProductionTitle)
                : query.OrderBy(x => x.ScientificProductionTitle),
            "year" => s.Descending
                ? query.OrderByDescending(x => x.PublicationYear)
                : query.OrderBy(x => x.PublicationYear),
            _ => query.OrderByDescending(x => x.PublicationYear)
        };
        ordered = ordered.ThenBy(x => x.ScientificProductionId);

        //الصفحة والإسقاط إلى DTO 
        //مع أسماء المؤلفين مرتبة.
        var items = await ordered
            .Skip((s.Page - 1) * s.PageSize)
            .Take(s.PageSize)
            .Select(p => new ScientificProductionListItemDto
            {
                Id = p.ScientificProductionId,
                Title = p.ScientificProductionTitle,
                Type = p.ScientificProductionType,
                Status = p.ScientificProductionStatus,
                Doi = p.Doi,
                PublicationYear = p.PublicationYear,
                PublisherName = p.PublisherName,
                Classification = p.ScientificProductionClassification,
                AuthorNames = p.ResearcherScientificProductions
                    .OrderBy(a => a.AuthorOrder ?? int.MaxValue)
                    .Select(a => a.AuthorName ?? a.Researcher.Name ?? string.Empty)
                    .ToList()
            })
            .ToListAsync(ct);

        return new PagedResult<ScientificProductionListItemDto>
        {
            Items = items, Page = s.Page, PageSize = s.PageSize, TotalCount = total
        };
    }
}
