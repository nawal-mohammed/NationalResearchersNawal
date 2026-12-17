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
/// البلاغات العلمية: استقبال، عرض، مراجعة، معالجة وفق السياسة، وحفظ النتيجة.
/// دورة حياة البلاغ: Open -> UnderReview -> Resolved | Rejected
/// </summary>
public class ScientificReportService : IScientificReportService   //يطبق IScientificReportService.
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _user;
    private readonly IAuditService _audit;

    //حقن الاعتماديات الثلاث .
    public ScientificReportService(AppDbContext db, ICurrentUser user, IAuditService audit)
    {
        _db = db;
        _user = user;
        _audit = audit;
    }

    //مدير أو مراجع.
    private bool IsPrivileged =>
        _user.IsInRole(AppRoles.Admin) || _user.IsInRole(AppRoles.Reviewer);

    /// <summary>استقبال بلاغ جديد وتسجيل سببه.</summary>
    public async Task<ReportDto> CreateAsync(int productionId, CreateReportDto dto, CancellationToken ct)
    {
        var userId = _user.RequireUserId();

        //نتحقق أن سبب البلاغ ضمن القائمة، ثم نجلب بيانات العمل (حقلين فقط) ونرمي 404 إن لم يوجد
        if (!ReportTypes.IsValid(dto.ReportType))
            throw new ValidationAppException(
                $"سبب البلاغ غير مدعوم. القيم المسموحة: {string.Join(", ", ReportTypes.All)}");

        var production = await _db.ScientificProductions.AsNoTracking()
            .Where(p => p.ScientificProductionId == productionId)
            .Select(p => new { p.ScientificProductionId, p.ScientificProductionStatus })
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("العمل العلمي غير موجود.");

        if (production.ScientificProductionStatus == ScientificProductionStatuses.Archived)
            throw new ConflictException("لا يمكن الإبلاغ عن عمل مؤرشف.");

        var type = ReportTypes.All.First(t => string.Equals(t, dto.ReportType, StringComparison.OrdinalIgnoreCase));

        // منع تكرار نفس البلاغ المفتوح من نفس المستخدم على نفس العمل (حماية من الإزعاج)
        //لا يحق للمستخدم فتح بلاغين مفتوحين بنفس السبب على نفس العمل. (Open أو UnderReview).
        var duplicate = await _db.ScientificProductionReports.AnyAsync(r =>
            r.ScientificProductionId == productionId &&
            r.UserId == userId &&
            r.ReportType == type &&
            (r.ReportStatus == ReportStatuses.Open || r.ReportStatus == ReportStatuses.UnderReview), ct);
        if (duplicate)
            throw new ConflictException("لديك بلاغ مفتوح من نفس النوع على هذا العمل.");

        var entity = new ScientificProductionReport   //ننشئ البلاغ بحالة Open وتاريخ الآن 
        {
            ScientificProductionId = productionId,
            UserId = userId,
            ReportType = type,
            ReportDescription = dto.Description!.Trim(),
            ReportDate = DateTime.UtcNow,
            ReportStatus = ReportStatuses.Open,
            CreatedBy = userId
        };
        _db.ScientificProductionReports.Add(entity);
        _audit.Log("CreateReport", nameof(ScientificProductionReport), null, new { productionId, type });
        await _db.SaveChangesAsync(ct);

        return await GetByIdAsync(entity.ScientificProductionReportId, ct);
    }

    /// <summary>عرض بلاغ: لصاحب البلاغ أو للمدير/المراجع فقط.</summary>
    public async Task<ReportDto> GetByIdAsync(int reportId, CancellationToken ct)
    {
        var userId = _user.RequireUserId();

        var report = await _db.ScientificProductionReports.AsNoTracking()
            .Include(r => r.ScientificProduction)
            .FirstOrDefaultAsync(r => r.ScientificProductionReportId == reportId, ct)
            ?? throw new NotFoundException("البلاغ غير موجود.");

        if (!IsPrivileged && report.UserId != userId)
            throw new ForbiddenException("لا تملك صلاحية عرض هذا البلاغ.");

        return Map(report);
    }

    /// <summary>قائمة البلاغات: المدير/المراجع يرون الكل، والمستخدم العادي يرى بلاغاته فقط.</summary>
    public async Task<PagedResult<ReportDto>> ListAsync(
        string? status, int? productionId, PagingQuery paging, CancellationToken ct)
    {
        var userId = _user.RequireUserId();

        var query = _db.ScientificProductionReports.AsNoTracking()
            .Include(r => r.ScientificProduction)
            .AsQueryable();

        if (!IsPrivileged) query = query.Where(r => r.UserId == userId);
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(r => r.ReportStatus == status);
        if (productionId is not null) query = query.Where(r => r.ScientificProductionId == productionId);

        var total = await query.CountAsync(ct);
        var rows = await query
            .OrderByDescending(r => r.ReportDate)
            .Skip((paging.Page - 1) * paging.PageSize)
            .Take(paging.PageSize)
            .ToListAsync(ct);

        return new PagedResult<ReportDto>
        {
            Items = rows.Select(Map).ToList(),
            Page = paging.Page,
            PageSize = paging.PageSize,
            TotalCount = total
        };
    }

    /// <summary>مراجعة البلاغ: ينقله المراجع من Open إلى UnderReview.</summary>
    public async Task<ReportDto> StartReviewAsync(int reportId, CancellationToken ct)
    {
        var userId = _user.RequireUserId();
        RequirePrivileged();

        var report = await _db.ScientificProductionReports
            .FirstOrDefaultAsync(r => r.ScientificProductionReportId == reportId, ct)
            ?? throw new NotFoundException("البلاغ غير موجود.");

        if (report.ReportStatus != ReportStatuses.Open)
            throw new ConflictException("يمكن بدء المراجعة للبلاغات الجديدة فقط.");

        report.ReportStatus = ReportStatuses.UnderReview;
        report.UpdatedBy = userId;
        _audit.Log("StartReportReview", nameof(ScientificProductionReport), null, new { reportId });
        await _db.SaveChangesAsync(ct);

        return await GetByIdAsync(reportId, ct);
    }

    /// <summary>
    /// معالجة البلاغ وفق السياسة وحفظ النتيجة:
    /// - Resolve: قُبل البلاغ. سياسة المنصة: بلاغ الانتحال أو التكرار يؤرشف العمل تلقائياً.
    /// - Reject : رُفض البلاغ ولا يتغير العمل.
    /// ثم يُرسل إشعار لصاحب البلاغ.
    /// </summary>
    public async Task<ReportDto> ProcessAsync(int reportId, ProcessReportDto dto, CancellationToken ct)
    {
        var userId = _user.RequireUserId();
        RequirePrivileged();

        var isResolve = string.Equals(dto.Decision, "Resolve", StringComparison.OrdinalIgnoreCase);
        var isReject = string.Equals(dto.Decision, "Reject", StringComparison.OrdinalIgnoreCase);
        if (!isResolve && !isReject)
            throw new ValidationAppException("القرار يجب أن يكون Resolve أو Reject.");

        var report = await _db.ScientificProductionReports
            .Include(r => r.ScientificProduction)
            .FirstOrDefaultAsync(r => r.ScientificProductionReportId == reportId, ct)
            ?? throw new NotFoundException("البلاغ غير موجود.");

        if (report.ReportStatus is ReportStatuses.Resolved or ReportStatuses.Rejected)
            throw new ConflictException("تمت معالجة هذا البلاغ مسبقاً.");

        //نسجل الحالة النهائية وتاريخ المعالجة ونص النتيجة (حفظ نتيجة المعالجة).
        report.ReportStatus = isResolve ? ReportStatuses.Resolved : ReportStatuses.Rejected;
        report.ProcessingDate = DateTime.UtcNow;
        report.ProcessingResult = dto.Result!.Trim();
        report.UpdatedBy = userId;

        // تطبيق السياسة على العمل
        //السياسة: عند قبول بلاغ انتحال أو تكرار يُؤرشف العمل تلقائياً
        var archived = false;
        if (isResolve)
        {
            var policyArchive = report.ReportType is ReportTypes.Plagiarism or ReportTypes.Duplicate;
            var shouldArchive = dto.ArchiveWork ?? policyArchive;
            var work = report.ScientificProduction;

            if (shouldArchive && work.ScientificProductionStatus != ScientificProductionStatuses.Archived)
            {
                work.ScientificProductionStatus = ScientificProductionStatuses.Archived;
                work.UpdatedBy = userId;
                archived = true;
            }
        }

        // إشعار لصاحب البلاغ بالنتيجة (جدول Notifications)
        _db.Notifications.Add(new Notification   //ننشئ إشعاراً في جدول Notifications 
        {
            UserId = report.UserId,
            RelatedEntityType = nameof(ScientificProductionReport),
            NotificationType = "ReportProcessed",
            NotificationText = $"تمت معالجة بلاغك على العمل «{report.ScientificProduction.ScientificProductionTitle}»: {report.ProcessingResult}",
            SendingStatus = "Pending",   //ليُرسل لاحقاً بآلية إرسال منفصلة
            Timestamp = DateTime.UtcNow,
            CreatedBy = userId
        });

        _audit.Log("ProcessReport", nameof(ScientificProductionReport), null,
            new { reportId, report.ReportStatus, archived });
        await _db.SaveChangesAsync(ct);  //نحفظ كل شيء (تغيير البلاغ + أرشفة العمل + الإشعار + التدقيق) في معاملة واحدة.

        return await GetByIdAsync(reportId, ct);
    }

    private void RequirePrivileged()   //ترمي 403 إن لم يكن المستخدم مديراً أو مراجعاً.
    {
        if (!IsPrivileged)
            throw new ForbiddenException("هذه العملية للمدير أو المراجع فقط.");
    }

    private static ReportDto Map(ScientificProductionReport r) => new()  //تحويل البلاغ إلى DTO.
    {
        Id = r.ScientificProductionReportId,
        ScientificProductionId = r.ScientificProductionId,
        ScientificProductionTitle = r.ScientificProduction?.ScientificProductionTitle,
        ReporterUserId = r.UserId,
        ReportType = r.ReportType,
        Description = r.ReportDescription,
        ReportDate = r.ReportDate,
        Status = r.ReportStatus,
        ProcessingDate = r.ProcessingDate,
        ProcessingResult = r.ProcessingResult
    };
}
