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
/// التقييمات (Ratings) فوق جدول WorkEvaluations الموجود.
/// السياسة المطبّقة:
///  1) المقيِّم هو صاحب الطلب (ResearcherRequest.UserId) فقط، ولا يقيّم نفسه.
///  2) الطلب يجب أن يكون بحالة مؤهلة (قابلة للتعديل من appsettings).
///  3) تقييم واحد فقط لكل (طلب، مستخدم، نوع).
///  4) التعديل والإلغاء لصاحب التقييم خلال مدة محددة (افتراضياً 7 أيام).
/// تقييم «الجهة» يُنسب إلى الجهات المرتبطة بالباحث صاحب الطلب لأن الجدول لا يحتوي عمود جهة.
/// </summary>
public class RatingService : IRatingService
{
    //الإعدادات تُقرأ من appsettings
    //حالات الطلب المؤهلة ومدة التعديل بالأيام.
    private readonly AppDbContext _db;
    private readonly ICurrentUser _user;
    private readonly IAuditService _audit;
    private readonly string[] _eligibleStatuses;
    private readonly int _editWindowDays;

    public RatingService(AppDbContext db, ICurrentUser user, IAuditService audit, IConfiguration config)
    {
        _db = db;
        _user = user;
        _audit = audit;
        _eligibleStatuses = config.GetSection("Ratings:EligibleRequestStatuses").Get<string[]>()
                            ?? new[] { "Approved", "Accepted", "Completed" };
        _editWindowDays = config.GetValue<int?>("Ratings:EditWindowDays") ?? 7;
    }

    private bool IsPrivileged =>      //مدير/مراجع (يُستخدم لإظهار هوية المقيِّم).
        _user.IsInRole(AppRoles.Admin) || _user.IsInRole(AppRoles.Reviewer);

    public async Task<RatingDto> CreateAsync(CreateRatingDto dto, CancellationToken ct)
    {
        //نتحقق من نوع التقييم، ثم نجلب الطلب مع الباحث (Include).
        var userId = _user.RequireUserId();

        var type = new[] { EvaluationTypes.Researcher, EvaluationTypes.Organization }
            .FirstOrDefault(t => string.Equals(t, dto.EvaluationType, StringComparison.OrdinalIgnoreCase))
            ?? throw new ValidationAppException("نوع التقييم يجب أن يكون Researcher أو Organization.");

        var request = await _db.ResearcherRequests.AsNoTracking()
            .Include(r => r.Researcher)
            .FirstOrDefaultAsync(r => r.ResearcherRequestId == dto.ResearcherRequestId, ct)
            ?? throw new NotFoundException("الطلب غير موجود.");

        // التحقق من أهلية المستخدم
        if (request.UserId != userId)
            throw new ForbiddenException("يمكن التقييم فقط لمن أرسل الطلب.");
        if (request.Researcher.UserId == userId)
            throw new ForbiddenException("لا يمكنك تقييم نفسك.");
        if (!_eligibleStatuses.Contains(request.RequestStatus ?? "", StringComparer.OrdinalIgnoreCase))
            throw new ForbiddenException("لا يمكن التقييم إلا بعد قبول الطلب أو إنجازه.");

        if (type == EvaluationTypes.Organization &&
            !await _db.ResearcherOrganizationAffiliations.AnyAsync(a => a.ResearcherId == request.ResearcherId, ct))
            throw new ValidationAppException("الباحث غير مرتبط بأي جهة لتقييمها.");

        // منع التكرار
        //إذا وُجد تقييم من نفس المستخدم لنفس الطلب ونفس النوع نرمي409ونوجهه للتعديل
        if (await _db.WorkEvaluations.AnyAsync(e =>
                e.ResearcherRequestId == request.ResearcherRequestId &&
                e.UserId == userId && e.EvaluationType == type, ct))
            throw new ConflictException("لقد قيّمت هذا الطلب من هذا النوع مسبقاً. يمكنك تعديل تقييمك.");

        //نبني التقييم بالمعايير الثلاثة وتاريخ الآن ونحفظه مع التدقيق
        var entity = new WorkEvaluation
        {
            ResearcherRequestId = request.ResearcherRequestId,
            UserId = userId,
            EvaluationType = type,
            ResponseSpeed = dto.ResponseSpeed,
            CooperationQuality = dto.CooperationQuality,
            CommitmentAndProcedureClarity = dto.CommitmentAndProcedureClarity,
            EvaluationDate = DateTime.UtcNow,
            CreatedBy = userId
        };
        _db.WorkEvaluations.Add(entity);
        _audit.Log("CreateRating", nameof(WorkEvaluation), null, new { dto.ResearcherRequestId, type });
        await _db.SaveChangesAsync(ct);

        return Map(entity, canSeeRater: true);   //canSeeRater: true لأن صاحبه هو من أنشأه
    }

    public async Task<RatingDto> UpdateAsync(int ratingId, UpdateRatingDto dto, CancellationToken ct)
    {
        var userId = _user.RequireUserId();
        var entity = await LoadOwnedEditableAsync(ratingId, userId, ct); //LoadOwnedEditableAsync تتحقق من الملكية والمدة. 

        var before = new { entity.ResponseSpeed, entity.CooperationQuality, entity.CommitmentAndProcedureClarity };
        entity.ResponseSpeed = dto.ResponseSpeed;
        entity.CooperationQuality = dto.CooperationQuality;
        entity.CommitmentAndProcedureClarity = dto.CommitmentAndProcedureClarity;
        entity.UpdatedBy = userId;

        _audit.Log("UpdateRating", nameof(WorkEvaluation), before, dto);
        await _db.SaveChangesAsync(ct);
        return Map(entity, canSeeRater: true);
    }

    public async Task DeleteAsync(int ratingId, CancellationToken ct) //إلغاء التقييم: نفس شروط التعديل ثم Remove
    {
        var userId = _user.RequireUserId();
        var entity = await LoadOwnedEditableAsync(ratingId, userId, ct);

        _db.WorkEvaluations.Remove(entity);
        _audit.Log("DeleteRating", nameof(WorkEvaluation), new { ratingId }, null);
        await _db.SaveChangesAsync(ct);
    }

    //تقييمات باحث: نربط التقييم بالطلب (e.ResearcherRequest.ResearcherId) ونفلتر بالنوع.
    public async Task<PagedResult<RatingDto>> ListForResearcherAsync(
        int researcherId, string evaluationType, PagingQuery paging, CancellationToken ct)
    {
        if (!await _db.Researchers.AnyAsync(r => r.ResearcherId == researcherId, ct))
            throw new NotFoundException("الباحث غير موجود.");

        var query = _db.WorkEvaluations.AsNoTracking()
            .Where(e => e.ResearcherRequest.ResearcherId == researcherId && e.EvaluationType == evaluationType);
        return await PageAsync(query, paging, ct);
    }

    //تقييمات جهة: تقييمات النوع Organization لطلبات باحثين منتمين للجهة 
    public async Task<PagedResult<RatingDto>> ListForOrganizationAsync(
        int organizationId, PagingQuery paging, CancellationToken ct)
    {
        if (!await _db.Organizations.AnyAsync(o => o.OrganizationId == organizationId, ct))
            throw new NotFoundException("الجهة غير موجودة.");  //(Any على الانتماءات).

        var query = _db.WorkEvaluations.AsNoTracking()
            .Where(e => e.EvaluationType == EvaluationTypes.Organization &&
                        e.ResearcherRequest.Researcher.OrganizationAffiliations
                            .Any(a => a.OrganizationId == organizationId));
        return await PageAsync(query, paging, ct);
    }

    //ملخص متوسطات الباحث.
    public async Task<RatingSummaryDto> GetResearcherSummaryAsync(int researcherId, CancellationToken ct)
    {
        if (!await _db.Researchers.AnyAsync(r => r.ResearcherId == researcherId, ct))
            throw new NotFoundException("الباحث غير موجود.");

        var query = _db.WorkEvaluations.AsNoTracking()
            .Where(e => e.ResearcherRequest.ResearcherId == researcherId &&
                        e.EvaluationType == EvaluationTypes.Researcher);
        return await SummarizeAsync(query, researcherId, EvaluationTypes.Researcher, ct);
    }

    //ملخص متوسطات الجهة.
    public async Task<RatingSummaryDto> GetOrganizationSummaryAsync(int organizationId, CancellationToken ct)
    {
        if (!await _db.Organizations.AnyAsync(o => o.OrganizationId == organizationId, ct))
            throw new NotFoundException("الجهة غير موجودة.");

        var query = _db.WorkEvaluations.AsNoTracking()
            .Where(e => e.EvaluationType == EvaluationTypes.Organization &&
                        e.ResearcherRequest.Researcher.OrganizationAffiliations
                            .Any(a => a.OrganizationId == organizationId));
        return await SummarizeAsync(query, organizationId, EvaluationTypes.Organization, ct);
    }

    // ------------------------------------------------------------------

    //المقيِّم نفسه أو المدير
    //وبعد انتهاء المدة نرفض بـ 409 إلا للمدير
    private async Task<WorkEvaluation> LoadOwnedEditableAsync(int ratingId, int userId, CancellationToken ct)
    {
        var entity = await _db.WorkEvaluations.FirstOrDefaultAsync(e => e.EvaluationId == ratingId, ct)
            ?? throw new NotFoundException("التقييم غير موجود.");

        if (entity.UserId != userId && !_user.IsInRole(AppRoles.Admin))
            throw new ForbiddenException("لا تملك صلاحية تعديل هذا التقييم.");

        // سياسة المدة: لا تعديل ولا إلغاء بعد انتهاء المدة (إلا للمدير)
        if (!_user.IsInRole(AppRoles.Admin) &&      //TimeSpan.FromDays يحوّل الأيام لمدة
            DateTime.UtcNow - entity.EvaluationDate > TimeSpan.FromDays(_editWindowDays))
            throw new ConflictException($"انتهت مدة تعديل التقييم ({_editWindowDays} أيام).");

        return entity;
    }

    //دالة مشتركة للصفحات. نخفي هوية المقيِّم إلا عن صاحبه والمدير/المراجع 
    private async Task<PagedResult<RatingDto>> PageAsync(
        IQueryable<WorkEvaluation> query, PagingQuery paging, CancellationToken ct)
    {
        var total = await query.CountAsync(ct);
        var rows = await query
            .OrderByDescending(e => e.EvaluationDate)
            .Skip((paging.Page - 1) * paging.PageSize)
            .Take(paging.PageSize)
            .ToListAsync(ct);

        var me = _user.UserId;
        return new PagedResult<RatingDto>
        {
            // هوية المقيِّم تظهر لصاحب التقييم وللمدير/المراجع فقط
            Items = rows.Select(e => Map(e, IsPrivileged || e.UserId == me)).ToList(),
            Page = paging.Page, PageSize = paging.PageSize, TotalCount = total
        };
    }

    //نجلب المعايير الثلاثة فقط للتقييمات ثم نحسب المتوسطات في الذاكرة. إن لم توجد تقييمات نرجع ملخصاً أصفاراً.
    private static async Task<RatingSummaryDto> SummarizeAsync(
        IQueryable<WorkEvaluation> query, int targetId, string targetType, CancellationToken ct)
    {
        var rows = await query
            .Select(e => new { e.ResponseSpeed, e.CooperationQuality, e.CommitmentAndProcedureClarity })
            .ToListAsync(ct);

        if (rows.Count == 0)
            return new RatingSummaryDto { TargetId = targetId, TargetType = targetType };

        //دالة محلية تحسب المتوسط متجاهلة القيم الفارغة وتقرّب لخانتين عشريتين بـ Math.Round. 
        //المتوسط العام = متوسط المتوسطات الثلاثة
        decimal Avg(IEnumerable<int?> values)
        {
            var list = values.Where(v => v.HasValue).Select(v => v!.Value).ToList();
            return list.Count == 0 ? 0 : Math.Round((decimal)list.Average(), 2);
        }

        var speed = Avg(rows.Select(r => r.ResponseSpeed));
        var coop = Avg(rows.Select(r => r.CooperationQuality));
        var commit = Avg(rows.Select(r => r.CommitmentAndProcedureClarity));

        return new RatingSummaryDto
        {
            TargetId = targetId,
            TargetType = targetType,
            RatingsCount = rows.Count,
            AverageResponseSpeed = speed,
            AverageCooperationQuality = coop,
            AverageCommitment = commit,
            OverallAverage = Math.Round((speed + coop + commit) / 3, 2)
        };
    }

    //تحويل إلى DTO مع حساب متوسط المعايير الثلاثة، وإخفاء رقم المقيِّم إن لم يكن مسموحاً.
    private static RatingDto Map(WorkEvaluation e, bool canSeeRater)
    {
        var values = new[] { e.ResponseSpeed, e.CooperationQuality, e.CommitmentAndProcedureClarity }
            .Where(v => v.HasValue).Select(v => v!.Value).ToList();

        return new RatingDto
        {
            Id = e.EvaluationId,
            ResearcherRequestId = e.ResearcherRequestId,
            RaterUserId = canSeeRater ? e.UserId : null,
            EvaluationType = e.EvaluationType,
            ResponseSpeed = e.ResponseSpeed,
            CooperationQuality = e.CooperationQuality,
            CommitmentAndProcedureClarity = e.CommitmentAndProcedureClarity,
            Average = values.Count == 0 ? 0 : Math.Round((decimal)values.Average(), 2),
            EvaluationDate = e.EvaluationDate
        };
    }
}
