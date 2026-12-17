using Microsoft.EntityFrameworkCore;
using NationalResearchers.Application.Common;
using NationalResearchers.Application.DTOs;
using NationalResearchers.Application.Interfaces;
using NationalResearchers.Application.Mappings;
using NationalResearchers.Application.Validators;
using NationalResearchers.Data;                      //(فيه AppDbContext) 
using NationalResearchers.Domain.Enums;
using NationalResearchers.Domain.Exceptions;
using NationalResearchers.Entities;                  //(الكيانات) 

namespace NationalResearchers.Application.Services;

/// <summary>
/// نكتب الخدمات بالترتيب من الأهم: الإنتاج العلمي، البلاغات، البحث، المؤشرات، التقييمات، المعرفات
/// الوحدة الأولى: إدارة الإنتاج العلمي (إضافة، تعديل، عرض، أرشفة) وإدارة المؤلفين.
/// </summary>
public class ScientificProductionService : IScientificProductionService   //يطبّق الواجهة 
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _user;
    private readonly IAuditService _audit;

    public ScientificProductionService(AppDbContext db, ICurrentUser user, IAuditService audit)
    {
        _db = db;
        _user = user;
        _audit = audit;
    }

    /// <summary>المدير والمراجع لهم صلاحية كاملة على الأعمال.
    ///هل المستخدم مدير أو مراجع؟ نستخدمها في قرارات الصلاحيات
    ///</summary>
    private bool IsPrivileged =>
        _user.IsInRole(AppRoles.Admin) || _user.IsInRole(AppRoles.Reviewer);

    // ------------------------------------------------------------------
    // إضافة عمل علمي
    // ------------------------------------------------------------------
    public async Task<ScientificProductionDto> CreateAsync(CreateScientificProductionDto dto, CancellationToken ct)
    {
        var userId = _user.RequireUserId();  //يضمن وجود مستخدم. 

        // 1) التحقق من المدخلات (الأخطاء تُرمى كـ 400)
        ProductionValidator.Validate(dto);

        // 2) توحيد DOI ومنع التكرار
        var doi = IdentifierHelper.NormalizeDoi(dto.Doi);
        if (doi is not null) await EnsureDoiUniqueAsync(doi, null, ct);

        // 3) تجهيز قائمة المؤلفين
        var authors = dto.Authors.ToList();   //نأخذ نسخة من قائمة المؤلفين بـ ToList
        var myResearcher = await _db.Researchers.AsNoTracking()
            .Where(r => r.UserId == userId)    //نبحث عن ملف الباحث للمستخدم الحالي 
            .Select(r => new { r.ResearcherId, r.Name })  //ونختار منه Id والاسم فقط
            .FirstOrDefaultAsync(ct);

        if (authors.Count == 0 && myResearcher is not null)
        {
            // إن لم تُرسل قائمة مؤلفين نضيف الباحث الحالي كمؤلف أول
            authors.Add(new AuthorInputDto
            {
                ResearcherId = myResearcher.ResearcherId,
                AuthorRole = "FirstAuthor",
                AuthorOrder = 1
            });
        }

        if (authors.Count == 0 && !IsPrivileged)
            throw new ValidationAppException("يجب إضافة مؤلف واحد على الأقل.");

        //(1) العمل يحتاج مؤلفاً واحداً على الأقل ما لم يكن المنشئ مديراً
        //(2) الباحث العادي يجب أن يكون أحد المؤلفين (لا يضيف عملاً باسم غيره). 
        if (!IsPrivileged && (myResearcher is null || authors.All(a => a.ResearcherId != myResearcher.ResearcherId)))
            throw new ForbiddenException("يمكنك إضافة أعمال تكون أنت أحد مؤلفيها فقط.");

        //تأكد أن كل الباحثين موجودون وبلا تكرار وتعيد قاموساً بأسمائهم.
        var researcherIds = await ValidateAuthorResearchersAsync(authors, ct);

        // 4) بناء الكيان
        //الحالة: إن حددها المستخدم نأخذ الصيغة القياسية بـ Canonical، 
        //وإلا نختار تلقائياً: بلا سنة = Unpublished وبسنة = Published.
        var status = !string.IsNullOrWhiteSpace(dto.Status)
            ? Canonical(ScientificProductionStatuses.All, dto.Status)
            : (dto.PublicationYear is null ? ScientificProductionStatuses.Unpublished : ScientificProductionStatuses.Published);

        var entity = new ScientificProduction   //نبني كائن ScientificProduction ونملأ حقوله
        {
            ScientificProductionTitle = dto.Title!.Trim(),
            ScientificProductionType = Canonical(ScientificProductionTypes.All, dto.Type!),
            ScientificProductionStatus = status,
            Doi = doi,
            ScientificProductionAbstract = dto.Abstract,
            Keywords = dto.Keywords,
            PublisherName = dto.PublisherName?.Trim(),
            ScientificProductionLanguage = dto.Language,
            ScientificProductionClassification = dto.Classification?.Trim(),
            PublicationYear = dto.PublicationYear,
            Issn = dto.Issn?.Trim(),
            Isbn = dto.Isbn?.Trim(),
            SourceLink = dto.SourceLink?.Trim(),
            SourceRecord = string.IsNullOrWhiteSpace(dto.SourceRecord) ? "Manual" : dto.SourceRecord,
            CreatedBy = userId
            //CreatedAt لا نضبطه 
            //لأن AppDbContext يضبطه تلقائياً عند الحفظ.
        };

        // 5) ربط المؤلفين بترتيب واضح
        var nextOrder = 1;
        foreach (var a in authors.OrderBy(a => a.AuthorOrder ?? int.MaxValue))
        {
            //نضيف لكل واحد سجل ResearcherScientificProduction إلى مجموعة العمل
            entity.ResearcherScientificProductions.Add(new ResearcherScientificProduction
            {
                ResearcherId = a.ResearcherId,
                //إن لم يُرسل نأخذه من اسم ملف الباحث
                AuthorName = string.IsNullOrWhiteSpace(a.AuthorName) ? researcherIds[a.ResearcherId] : a.AuthorName.Trim(),
                AuthorRole = a.AuthorRole,
                AuthorOrder = a.AuthorOrder ?? nextOrder,  //إن لم يُرسل نعطيه العداد nextOrder.
                CreatedBy = userId
            });
            nextOrder++;
        }
        EnsureUniqueOrders(entity.ResearcherScientificProductions);  //تتأكد أن الترتيب فريد (وإلا 400).

        _db.ScientificProductions.Add(entity);
        _audit.Log("Create", nameof(ScientificProduction), null, new { entity.ScientificProductionTitle, entity.Doi });
        await _db.SaveChangesAsync(ct);

        //لنعيد العمل بشكله الكامل مع أسماء المؤلفين.
        return await GetByIdAsync(entity.ScientificProductionId, ct);
    }

    // ------------------------------------------------------------------
    // تعديل
    // ------------------------------------------------------------------
    public async Task<ScientificProductionDto> UpdateAsync(int id, UpdateScientificProductionDto dto, CancellationToken ct)
    {
        var userId = _user.RequireUserId();
        ProductionValidator.Validate(dto);

        var entity = await _db.ScientificProductions
            .Include(x => x.ResearcherScientificProductions)   //نحمّل العمل مع مؤلفيه 
            .FirstOrDefaultAsync(x => x.ScientificProductionId == id, ct)
            ?? throw new NotFoundException("العمل العلمي غير موجود.");

        await EnsureCanEditAsync(entity, userId, ct);  //تفحص الصلاحية

        if (entity.ScientificProductionStatus == ScientificProductionStatuses.Archived)
            throw new ConflictException("العمل مؤرشف ولا يمكن تعديله.");

        //نحفظ نسخة "قبل" 
        var before = new { entity.ScientificProductionTitle, entity.Doi, entity.ScientificProductionStatus, entity.PublicationYear };

        //ثم نفحص DOI الجديد
        var doi = IdentifierHelper.NormalizeDoi(dto.Doi);
        if (doi is not null) await EnsureDoiUniqueAsync(doi, id, ct);

        //!تقول للمترجم أعرف أنها ليست "نال" لأن المدقق تأكد منها
        entity.ScientificProductionTitle = dto.Title!.Trim();
        entity.ScientificProductionType = Canonical(ScientificProductionTypes.All, dto.Type!);
        // لا نسمح بتحويل العمل إلى Archived من هنا
        // للأرشفة نقطة نهاية مستقلة endpoint
        if (!string.IsNullOrWhiteSpace(dto.Status))
        {
            var newStatus = Canonical(ScientificProductionStatuses.All, dto.Status);
            if (newStatus == ScientificProductionStatuses.Archived)
                throw new ValidationAppException("استخدم نقطة نهاية الأرشفة لأرشفة العمل.");
            entity.ScientificProductionStatus = newStatus;
        }
        entity.Doi = doi;
        entity.ScientificProductionAbstract = dto.Abstract;
        entity.Keywords = dto.Keywords;
        entity.PublisherName = dto.PublisherName?.Trim();
        entity.ScientificProductionLanguage = dto.Language;
        entity.ScientificProductionClassification = dto.Classification?.Trim();
        entity.PublicationYear = dto.PublicationYear;
        entity.Issn = dto.Issn?.Trim();
        entity.Isbn = dto.Isbn?.Trim();
        entity.SourceLink = dto.SourceLink?.Trim();
        //نغيّره فقط إن أُرسلت قيمة
        if (!string.IsNullOrWhiteSpace(dto.SourceRecord)) entity.SourceRecord = dto.SourceRecord;
        entity.UpdatedBy = userId;  //نسجل من عدّل
        //UpdatedAt   يضبطه AppDbContext تلقائياً.

        _audit.Log("Update", nameof(ScientificProduction), before,
            new { entity.ScientificProductionTitle, entity.Doi, entity.ScientificProductionStatus, entity.PublicationYear });
        await _db.SaveChangesAsync(ct);

        return await GetByIdAsync(id, ct);
    }

    // ------------------------------------------------------------------
    // عرض التفاصيل
    // ------------------------------------------------------------------
    public async Task<ScientificProductionDto> GetByIdAsync(int id, CancellationToken ct)
    {
        var entity = await _db.ScientificProductions.AsNoTracking()  //AsNoTracking لأنه قراءة فقط
            .Include(x => x.ResearcherScientificProductions)  //يحمّل المؤلفين ثم باحثيهم (لنعرض الأسماء).
                .ThenInclude(a => a.Researcher)
            .FirstOrDefaultAsync(x => x.ScientificProductionId == id, ct)
            ?? throw new NotFoundException("العمل العلمي غير موجود.");

        // الأعمال المؤرشفة لا تظهر للعامة، فقط للمدير/المراجع أو أحد مؤلفيها
        if (entity.ScientificProductionStatus == ScientificProductionStatuses.Archived && !IsPrivileged)
        {
            var userId = _user.UserId;
            //تفحص هل المستخدم أحد المؤلفين.
            var isAuthor = userId is not null &&
                           entity.ResearcherScientificProductions.Any(a => a.Researcher.UserId == userId);
            if (!isAuthor) throw new NotFoundException("العمل العلمي غير موجود.");
        }

        return entity.ToDto();
    }

    // ------------------------------------------------------------------
    // أرشفة
    // ------------------------------------------------------------------
    public async Task ArchiveAsync(int id, CancellationToken ct)
    {
        var userId = _user.RequireUserId();
        var entity = await _db.ScientificProductions
            .Include(x => x.ResearcherScientificProductions)
            .FirstOrDefaultAsync(x => x.ScientificProductionId == id, ct)
            ?? throw new NotFoundException("العمل العلمي غير موجود.");

        await EnsureCanEditAsync(entity, userId, ct);

        if (entity.ScientificProductionStatus == ScientificProductionStatuses.Archived) return; // مؤرشف مسبقاً

        var before = new { Status = entity.ScientificProductionStatus };
        entity.ScientificProductionStatus = ScientificProductionStatuses.Archived;
        entity.UpdatedBy = userId;

        _audit.Log("Archive", nameof(ScientificProduction), before, new { Status = entity.ScientificProductionStatus });
        await _db.SaveChangesAsync(ct);
    }

    // ------------------------------------------------------------------
    // أعمال باحث معيّن
    // ------------------------------------------------------------------
    public async Task<PagedResult<ScientificProductionListItemDto>> ListByResearcherAsync(
        int researcherId, PagingQuery paging, CancellationToken ct)
    {
        //نتأكد أولاً من وجود الباحث 
        if (!await _db.Researchers.AnyAsync(r => r.ResearcherId == researcherId, ct))
            throw new NotFoundException("الباحث غير موجود.");

        // الباحث نفسه يرى أعماله المؤرشفة، أما غيره فلا
        var isOwner = _user.UserId is { } uid &&
                      await _db.Researchers.AnyAsync(r => r.ResearcherId == researcherId && r.UserId == uid, ct);
        var showArchived = IsPrivileged || isOwner;   //مدير أو صاحب الملف.

        //نبني الاستعلام من جدول الربط: نختار أعمال الباحث ثم نستخرج 
        var query = _db.ResearcherScientificProductions.AsNoTracking()
            .Where(a => a.ResearcherId == researcherId)
            .Select(a => a.ScientificProduction);

        if (!showArchived)
            query = query.Where(p => p.ScientificProductionStatus != ScientificProductionStatuses.Archived);

        var total = await query.CountAsync(ct);  //لا يُنفذ شيء في القاعدة حتى نستدعي CountAsync أو ToListAsync 

        var items = await query
            .OrderByDescending(p => p.PublicationYear)
            .ThenBy(p => p.ScientificProductionId)
            .Skip((paging.Page - 1) * paging.PageSize)  //تتخطى صفحات سابقة 
            .Take(paging.PageSize)                      //وTake تأخذ حجم الصفحة. 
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
            Items = items, Page = paging.Page, PageSize = paging.PageSize, TotalCount = total
        };
    }

    //ترجع قائمة الأنواع المدعومة من الثوابت (لعرضها في قائمة منسدلة في الواجهة).
    public IReadOnlyList<string> GetTypes() => ScientificProductionTypes.All;

    // ------------------------------------------------------------------
    // المؤلفون والمساهمون
    // ------------------------------------------------------------------
    public async Task<AuthorDto> AddAuthorAsync(int productionId, AuthorInputDto dto, CancellationToken ct)
    {
        var userId = _user.RequireUserId();
        //تحمّل العمل وتتأكد من الصلاحية وأنه غير مؤرشف. نمنع ربط نفس الباحث مرتين (409).
        var production = await LoadForAuthorChangeAsync(productionId, userId, ct);

        if (production.ResearcherScientificProductions.Any(a => a.ResearcherId == dto.ResearcherId))
            throw new ConflictException("هذا الباحث مرتبط بالعمل مسبقاً.");

        var names = await ValidateAuthorResearchersAsync(new[] { dto }, ct);

        var order = dto.AuthorOrder
                    ?? (production.ResearcherScientificProductions.Max(a => a.AuthorOrder) ?? 0) + 1;
        if (production.ResearcherScientificProductions.Any(a => a.AuthorOrder == order))
            //إن كان الترتيب مأخوذاً لمؤلف آخر نرفض ونوجّه لواجهة إعادة الترتيب
            throw new ConflictException($"الترتيب {order} مستخدم لمؤلف آخر. استخدم نقطة نهاية إعادة الترتيب.");

        var link = new ResearcherScientificProduction
        {
            ScientificProductionId = productionId,
            ResearcherId = dto.ResearcherId,
            AuthorName = string.IsNullOrWhiteSpace(dto.AuthorName) ? names[dto.ResearcherId] : dto.AuthorName.Trim(),
            AuthorRole = dto.AuthorRole,
            AuthorOrder = order,
            CreatedBy = userId
        };
        _db.ResearcherScientificProductions.Add(link);
        _audit.Log("AddAuthor", nameof(ResearcherScientificProduction), null,
            new { productionId, dto.ResearcherId, order });
        await _db.SaveChangesAsync(ct);

        //نضيف سجل الربط ونحفظ، ثم نحمل الباحث لنُرجع اسمه.
        link.Researcher = await _db.Researchers.AsNoTracking()
            .FirstAsync(r => r.ResearcherId == link.ResearcherId, ct);
        return link.ToDto();
    }

    //تعديل مؤلف: نبحث عنه ضمن مؤلفي هذا العمل (حتى لا يعدّل أحد مؤلف عمل آخر عبر رقم مختلف). 
    public async Task<AuthorDto> UpdateAuthorAsync(int productionId, int authorId, UpdateAuthorDto dto, CancellationToken ct)
    {
        var userId = _user.RequireUserId();
        var production = await LoadForAuthorChangeAsync(productionId, userId, ct);

        var link = production.ResearcherScientificProductions
            .FirstOrDefault(a => a.ResearcherScientificProductionId == authorId)
            ?? throw new NotFoundException("المؤلف غير مرتبط بهذا العمل.");

        //). نتحقق من أن الترتيب الجديد غير مستخدم (a != link تستثني نفسه)
        if (dto.AuthorOrder is { } newOrder &&
            production.ResearcherScientificProductions.Any(a => a.AuthorOrder == newOrder && a != link))
            throw new ConflictException($"الترتيب {newOrder} مستخدم لمؤلف آخر.");

        if (!string.IsNullOrWhiteSpace(dto.AuthorName)) link.AuthorName = dto.AuthorName.Trim();
        if (dto.AuthorRole is not null) link.AuthorRole = dto.AuthorRole;
        if (dto.AuthorOrder is not null) link.AuthorOrder = dto.AuthorOrder;
        link.UpdatedBy = userId;

        _audit.Log("UpdateAuthor", nameof(ResearcherScientificProduction), null, new { productionId, authorId });
        await _db.SaveChangesAsync(ct);

        link.Researcher = await _db.Researchers.AsNoTracking()
            .FirstAsync(r => r.ResearcherId == link.ResearcherId, ct);
        return link.ToDto();
    }

    public async Task RemoveAuthorAsync(int productionId, int authorId, CancellationToken ct)
    {
        var userId = _user.RequireUserId();
        var production = await LoadForAuthorChangeAsync(productionId, userId, ct);

        var link = production.ResearcherScientificProductions
            .FirstOrDefault(a => a.ResearcherScientificProductionId == authorId)
            ?? throw new NotFoundException("المؤلف غير مرتبط بهذا العمل.");

        if (production.ResearcherScientificProductions.Count == 1)  //نمنع حذف آخر مؤلف (Count == 1) 
            throw new ConflictException("لا يمكن حذف آخر مؤلف في العمل.");

        _db.ResearcherScientificProductions.Remove(link);
        _audit.Log("RemoveAuthor", nameof(ResearcherScientificProduction), new { productionId, link.ResearcherId }, null);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<AuthorDto>> ReorderAuthorsAsync(int productionId, ReorderAuthorsDto dto, CancellationToken ct)
    {
        var userId = _user.RequireUserId();
        var production = await LoadForAuthorChangeAsync(productionId, userId, ct);

        var current = production.ResearcherScientificProductions.ToList();
        var sentIds = dto.Items.Select(i => i.AuthorId).ToList();

        // يجب إرسال كل المؤلفين مرة واحدة، حتى لا نترك ترتيباً مكرراً أو ناقصاً
        if (sentIds.Count != current.Count || sentIds.Distinct().Count() != sentIds.Count ||
            current.Any(c => !sentIds.Contains(c.ResearcherScientificProductionId)))
            throw new ValidationAppException("يجب إرسال جميع مؤلفي العمل مرة واحدة وبدون تكرار.");

        if (dto.Items.Select(i => i.Order).Distinct().Count() != dto.Items.Count)
            throw new ValidationAppException("قيم الترتيب يجب أن تكون فريدة.");

        foreach (var item in dto.Items)
        {
            var link = current.First(c => c.ResearcherScientificProductionId == item.AuthorId);
            link.AuthorOrder = item.Order;
            link.UpdatedBy = userId;
        }

        _audit.Log("ReorderAuthors", nameof(ResearcherScientificProduction), null, new { productionId });
        await _db.SaveChangesAsync(ct);  //نطبق الأرقام الجديدة ونحفظ

        //ونعيد القائمة مرتبة
        var refreshed = await _db.ResearcherScientificProductions.AsNoTracking()
            .Include(a => a.Researcher)
            .Where(a => a.ScientificProductionId == productionId)
            .ToListAsync(ct);
        return refreshed.OrderBy(a => a.AuthorOrder ?? int.MaxValue).Select(a => a.ToDto()).ToList();
    }

    // ------------------------------------------------------------------
    // دوال مساعدة خاصة
    // ------------------------------------------------------------------

    /// <summary>يحمّل العمل مع مؤلفيه ويتأكد من صلاحية التعديل ومن أنه غير مؤرشف.</summary>
    private async Task<ScientificProduction> LoadForAuthorChangeAsync(int productionId, int userId, CancellationToken ct)
    {
        var production = await _db.ScientificProductions
            .Include(p => p.ResearcherScientificProductions)
            .FirstOrDefaultAsync(p => p.ScientificProductionId == productionId, ct)
            ?? throw new NotFoundException("العمل العلمي غير موجود.");

        await EnsureCanEditAsync(production, userId, ct);

        if (production.ScientificProductionStatus == ScientificProductionStatuses.Archived)
            throw new ConflictException("العمل مؤرشف ولا يمكن تعديل مؤلفيه.");
        return production;
    }

    /// <summary>
    /// المسموح لهم بالتعديل: المدير/المراجع، منشئ العمل، أو أحد مؤلفيه.
    /// الكيان يجب أن يكون محمّلاً مع ResearcherScientificProductions.
    /// </summary>
    private async Task EnsureCanEditAsync(ScientificProduction entity, int userId, CancellationToken ct)
    {
        //نبحث عن ملف الباحث للمستخدم ونتأكد أنه ضمن مؤلفي العمل، وإلا نرمي 403.
        if (IsPrivileged || entity.CreatedBy == userId) return;

        var myResearcherId = await _db.Researchers.AsNoTracking()
            .Where(r => r.UserId == userId)
            .Select(r => (int?)r.ResearcherId)
            .FirstOrDefaultAsync(ct);

        if (myResearcherId is null ||
            !entity.ResearcherScientificProductions.Any(a => a.ResearcherId == myResearcherId))
            throw new ForbiddenException("لا تملك صلاحية تعديل هذا العمل.");
    }

    /// <summary>يمنع تكرار DOI. القيد الفريد في القاعدة هو خط الدفاع الأخير، وهذا يعطي رسالة أوضح.</summary>
    private async Task EnsureDoiUniqueAsync(string normalizedDoi, int? excludeId, CancellationToken ct)
    {
        //نبحث عن عمل بنفس DOI مع استثناء العمل الجاري 
        var existingId = await _db.ScientificProductions.AsNoTracking()
            .Where(p => p.Doi == normalizedDoi && (excludeId == null || p.ScientificProductionId != excludeId))
            .Select(p => (int?)p.ScientificProductionId)
            .FirstOrDefaultAsync(ct);

        if (existingId is not null)
            throw new ConflictException($"يوجد عمل بنفس DOI مسبقاً (رقم {existingId}).");
    }

    /// <summary>يتأكد أن كل الباحثين موجودون وبلا تكرار، ويعيد قاموساً (رقم الباحث -> اسمه).</summary>
    private async Task<Dictionary<int, string?>> ValidateAuthorResearchersAsync(
        IEnumerable<AuthorInputDto> authors, CancellationToken ct)
    {
        var ids = authors.Select(a => a.ResearcherId).ToList();
        if (ids.Distinct().Count() != ids.Count)
            throw new ValidationAppException("يوجد باحث مكرر في قائمة المؤلفين.");

        var found = await _db.Researchers.AsNoTracking()
            .Where(r => ids.Contains(r.ResearcherId))
            .Select(r => new { r.ResearcherId, r.Name })
            .ToListAsync(ct);

        var missing = ids.Except(found.Select(f => f.ResearcherId)).ToList(); //وتكتشف المفقودين بـ Except
        if (missing.Count > 0)
            throw new ValidationAppException($"باحثون غير موجودين: {string.Join(", ", missing)}");

        //ترجع قاموساً (رقم ← اسم) نستخدمه لملء AuthorName.
        return found.ToDictionary(f => f.ResearcherId, f => f.Name);
    }

    private static void EnsureUniqueOrders(IEnumerable<ResearcherScientificProduction> authors)
    {
        //تفحص فرادة قيم الترتيب في قائمة المؤلفين
        var orders = authors.Select(a => a.AuthorOrder).ToList();
        if (orders.Distinct().Count() != orders.Count)
            throw new ValidationAppException("ترتيب المؤلفين يجب أن يكون فريداً.");
    }

    /// <summary>يعيد القيمة بالشكل القياسي (حروف النوع كما هي في الثوابت) مهما كتبها المستخدم.</summary>
    private static string Canonical(string[] allowed, string value) =>
        allowed.First(a => string.Equals(a, value, StringComparison.OrdinalIgnoreCase));
}
