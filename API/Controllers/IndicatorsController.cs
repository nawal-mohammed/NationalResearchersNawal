using Microsoft.AspNetCore.Mvc;
using NationalResearchers.API.Filters;
using NationalResearchers.Application.Common;
using NationalResearchers.Application.DTOs;
using NationalResearchers.Application.Interfaces;
using NationalResearchers.Domain.Enums;

namespace NationalResearchers.API.Controllers;

/// <summary>Scientific Indicators APIs: المؤشرات العلمية.</summary>
[ApiController]
[Route("api/indicators")]
public class IndicatorsController : ControllerBase
{
    private readonly IIndicatorService _service;

    public IndicatorsController(IIndicatorService service) => _service = service;  //حقن خدمة المؤشرات.

    /// <summary>مؤشرات باحث(عامة).: أعداد الأعمال حسب النوع والسنة والتصنيف + H-index.</summary>
    [HttpGet("researchers/{researcherId:int}")]
    public async Task<ActionResult<ResearcherIndicatorsDto>> ForResearcher(int researcherId, CancellationToken ct) =>
        Ok(await _service.GetResearcherIndicatorsAsync(researcherId, ct));

    /// <summary>حفظ مؤشر خارجي (مثل H-index) مع مصدره الموثوق.</summary>
    [HttpPost("researchers/{researcherId:int}/external")]
    [RequireRoles(AppRoles.Admin, AppRoles.Reviewer)]
    public async Task<ActionResult<ExternalIndicatorDto>> SaveExternal(
        int researcherId, [FromBody] SaveExternalIndicatorDto dto, CancellationToken ct) =>
        Ok(await _service.SaveExternalIndicatorAsync(researcherId, dto, ct));

    /// <summary>إنشاء Indicator Snapshots لكل المؤشرات العامة الفعّالة.</summary>
    [HttpPost("snapshots")]
    [RequireRoles(AppRoles.Admin, AppRoles.Reviewer)]
    public async Task<ActionResult<IReadOnlyList<IndicatorSnapshotDto>>> CreateSnapshots(CancellationToken ct) =>
        Ok(await _service.CreateSnapshotsAsync(ct));

    //عرض اللقطات مع فلتر باسم المؤشر.
    [HttpGet("snapshots")]
    public async Task<ActionResult<PagedResult<IndicatorSnapshotDto>>> ListSnapshots(
        [FromQuery] string? indicatorName, [FromQuery] PagingQuery paging, CancellationToken ct) =>
        Ok(await _service.ListSnapshotsAsync(indicatorName, paging, ct));
}
