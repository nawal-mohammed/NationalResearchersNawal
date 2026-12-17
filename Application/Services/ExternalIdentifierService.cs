using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using NationalResearchers.Application.Common;
using NationalResearchers.Application.DTOs;
using NationalResearchers.Application.Interfaces;
using NationalResearchers.Application.Mappings;
using NationalResearchers.Data;
using NationalResearchers.Domain.Enums;
using NationalResearchers.Domain.Exceptions;
using NationalResearchers.Entities;

namespace NationalResearchers.Application.Services;

/// <summary>
/// ORCID والمعرفات الخارجية: تخزين، تحقق من التنسيق، حفظ روابط الحسابات الخارجية.
/// تنبيه مهم من المتطلبات: وجود المعرف لا يعني توثيقاً حكومياً، لذلك نحفظ الحالة "Unverified".
/// </summary>
public class ExternalIdentifierService : IExternalIdentifierService
{
    private static readonly string[] Platforms =    //Platforms: قائمة المنصات المسموح بها.
    {
        ExternalPlatforms.Orcid, ExternalPlatforms.SemanticScholar, ExternalPlatforms.GoogleScholar,
        ExternalPlatforms.Scopus, ExternalPlatforms.ResearchGate
    };

    private readonly AppDbContext _db;
    private readonly ICurrentUser _user;
    private readonly IAuditService _audit;

    //حقن الاعتماديات.
    public ExternalIdentifierService(AppDbContext db, ICurrentUser user, IAuditService audit)
    {
        _db = db;
        _user = user;
        _audit = audit;
    }

    private bool IsPrivileged =>      //مدير/مراجع
        _user.IsInRole(AppRoles.Admin) || _user.IsInRole(AppRoles.Reviewer);

    //دالة متزامنة لأنها لا تلمس القاعدة
    //أولاً نوحّد الصيغة: إن فشل نرجع رسالة الصيغة. ثم نتحقق من خانة الفحص ونرجع أحد ثلاثة ردود.
    public OrcidValidationDto ValidateOrcid(string? value)
    {
        var normalized = IdentifierHelper.NormalizeOrcid(value);
        if (normalized is null)
            return new OrcidValidationDto { IsValid = false, Message = "الصيغة غير صحيحة، المطلوب 16 خانة مثل 0000-0002-1825-0097." };

        return IdentifierHelper.IsValidOrcid(normalized)
            ? new OrcidValidationDto { IsValid = true, Normalized = normalized, Message = "ORCID صحيح من حيث الصيغة وخانة التحقق." }
            : new OrcidValidationDto { IsValid = false, Normalized = normalized, Message = "خانة التحقق (الرقم الأخير) غير صحيحة." };
    }

    //نتحقق من صلاحية إدارة ملف الباحث (EnsureCanManageAsync)، 
    //ثم من اسم المنصة، ثم نوحّد المعرف حسب المنصة (NormalizeIdentifier). 
    //نمنع ربط نفس المعرف بباحثين مختلفين.
    public async Task<ExternalLinkDto> SaveLinkAsync(int researcherId, SaveExternalLinkDto dto, CancellationToken ct)
    {
        var userId = _user.RequireUserId();
        await EnsureCanManageAsync(researcherId, userId, ct);

        var platform = Platforms.FirstOrDefault(p => string.Equals(p, dto.PlatformName, StringComparison.OrdinalIgnoreCase))
            ?? throw new ValidationAppException($"منصة غير مدعومة. المنصات: {string.Join(", ", Platforms)}");

        var identifier = NormalizeIdentifier(platform, dto.ExternalIdentifier!);

        // معرف واحد لا يُربط بباحثين مختلفين
        var usedByOther = await _db.ExternalAcademicLinks.AsNoTracking().AnyAsync(l =>
            l.PlatformName == platform && l.ExternalIdentifier == identifier && l.ResearcherId != researcherId, ct);
        if (usedByOther)
            throw new ConflictException("هذا المعرف مرتبط بباحث آخر.");

        //Upsert: إن كان للباحث رابط على هذه المنصة نعدّله وإلا ننشئ جديداً.
        var link = await _db.ExternalAcademicLinks
            .FirstOrDefaultAsync(l => l.ResearcherId == researcherId && l.PlatformName == platform, ct);

        if (link is null)
        {
            link = new ExternalAcademicLink
            {
                ResearcherId = researcherId,
                PlatformName = platform,
                CreatedBy = userId
            };
            _db.ExternalAcademicLinks.Add(link);
        }
        else
        {
            link.UpdatedBy = userId;
        }

        //نحفظ المعرف الموحد، المصدر Manual، 
        //والحالة Unverified (غير موثّق حكومياً)، 
        //وتاريخ الربط.
        link.ExternalIdentifier = identifier;
        link.LinkSource = "Manual";
        link.LinkStatus = "Unverified";   // غير موثّق حكومياً
        link.LinkedAt = DateTime.UtcNow;

        _audit.Log("SaveExternalLink", nameof(ExternalAcademicLink), null, new { researcherId, platform, identifier });
        await _db.SaveChangesAsync(ct);
        return Map(link);
    }

    //عرض روابط باحث.
    public async Task<IReadOnlyList<ExternalLinkDto>> ListLinksAsync(int researcherId, CancellationToken ct)
    {
        if (!await _db.Researchers.AnyAsync(r => r.ResearcherId == researcherId, ct))
            throw new NotFoundException("الباحث غير موجود.");

        var links = await _db.ExternalAcademicLinks.AsNoTracking()
            .Where(l => l.ResearcherId == researcherId)
            .OrderBy(l => l.PlatformName)
            .ToListAsync(ct);
        return links.Select(Map).ToList();
    }

    //حذف رابط (مع التأكد أنه يخص هذا الباحث).
    public async Task DeleteLinkAsync(int researcherId, int linkId, CancellationToken ct)
    {
        var userId = _user.RequireUserId();
        await EnsureCanManageAsync(researcherId, userId, ct);

        var link = await _db.ExternalAcademicLinks
            .FirstOrDefaultAsync(l => l.ExternalLinkId == linkId && l.ResearcherId == researcherId, ct)
            ?? throw new NotFoundException("الرابط غير موجود.");

        _db.ExternalAcademicLinks.Remove(link);
        _audit.Log("DeleteExternalLink", nameof(ExternalAcademicLink), new { linkId, link.PlatformName }, null);
        await _db.SaveChangesAsync(ct);
    }

    //البحث بـ DOI: 
    //نوحده ونتحقق من صيغته (400) ثم نبحث. 
    //نخفي المؤرشف عن العامة ونرجع نال إن لم يوجد (الـ Controller يحوله إلى 404).
    public async Task<ScientificProductionDto?> FindProductionByDoiAsync(string doi, CancellationToken ct)
    {
        var normalized = IdentifierHelper.NormalizeDoi(doi);
        if (!IdentifierHelper.IsValidDoi(normalized))
            throw new ValidationAppException("صيغة DOI غير صحيحة.");

        var entity = await _db.ScientificProductions.AsNoTracking()
            .Include(p => p.ResearcherScientificProductions).ThenInclude(a => a.Researcher)
            .FirstOrDefaultAsync(p => p.Doi == normalized, ct);

        // المؤرشف لا يُكشف للعامة
        if (entity is null ||
            (entity.ScientificProductionStatus == ScientificProductionStatuses.Archived && !IsPrivileged))
            return null;

        return entity.ToDto();
    }

    // ------------------------------------------------------------------

    //الصلاحية: صاحب الملف أو المدير/المراجع. نجلب UserId مالك الملف ونقارنه.
    private async Task EnsureCanManageAsync(int researcherId, int userId, CancellationToken ct)
    {
        var owner = await _db.Researchers.AsNoTracking()
            .Where(r => r.ResearcherId == researcherId)
            .Select(r => (int?)r.UserId)
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("الباحث غير موجود.");

        if (!IsPrivileged && owner != userId)
            throw new ForbiddenException("يمكنك إدارة معرفاتك الخارجية فقط.");
    }

    /// <summary>توحيد شكل المعرف حسب المنصة والتحقق منه.
    //ORCID يُتحقق ويُوحّد
    //معرف Semantic Scholar: 
    //نقبل رقماً أو رابطاً ينتهي برقم باستخدام Regex (\d{3,})\s*/?$ 
    //ونأخذ الرقم. غير ذلك يُحفظ كما هو بعد Trim
    ///</summary>
    private static string NormalizeIdentifier(string platform, string raw)
    {
        var value = raw.Trim();

        if (platform == ExternalPlatforms.Orcid)
        {
            var normalized = IdentifierHelper.NormalizeOrcid(value);
            if (normalized is null || !IdentifierHelper.IsValidOrcid(normalized))
                throw new ValidationAppException("ORCID غير صحيح (الصيغة أو خانة التحقق).");
            return normalized;
        }

        if (platform == ExternalPlatforms.SemanticScholar)
        {
            // نقبل الرقم مباشرة أو رابط الصفحة الذي ينتهي برقم المؤلف
            var match = Regex.Match(value, @"(\d{3,})\s*/?$");
            if (!match.Success)
                throw new ValidationAppException("معرف Semantic Scholar يجب أن يكون رقماً أو رابط مؤلف ينتهي برقم.");
            return match.Groups[1].Value;
        }

        return value;
    }

    //تحويل إلى DTO.
    private static ExternalLinkDto Map(ExternalAcademicLink l) => new()
    {
        Id = l.ExternalLinkId,
        ResearcherId = l.ResearcherId,
        PlatformName = l.PlatformName,
        ExternalIdentifier = l.ExternalIdentifier,
        LinkSource = l.LinkSource,
        LinkStatus = l.LinkStatus,
        LinkedAt = l.LinkedAt
    };
}
