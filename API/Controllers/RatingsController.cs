using Microsoft.AspNetCore.Mvc;
using NationalResearchers.API.Filters;
using NationalResearchers.Application.Common;
using NationalResearchers.Application.DTOs;
using NationalResearchers.Application.Interfaces;
using NationalResearchers.Domain.Enums;

namespace NationalResearchers.API.Controllers;

/// <summary>Ratings APIs: تقييم الباحثين والجهات.</summary>
[ApiController]
[Route("api/ratings")]
public class RatingsController : ControllerBase
{
    private readonly IRatingService _service;

    public RatingsController(IRatingService service) => _service = service;   //حقن الخدمة.

    //إضافة تقييم (مستخدم مسجل).
    [HttpPost]
    [RequireRoles]
    public async Task<ActionResult<RatingDto>> Create([FromBody] CreateRatingDto dto, CancellationToken ct) =>
        Ok(await _service.CreateAsync(dto, ct));

    //تعديل.
    [HttpPut("{id:int}")]
    [RequireRoles]
    public async Task<ActionResult<RatingDto>> Update(int id, [FromBody] UpdateRatingDto dto, CancellationToken ct) =>
        Ok(await _service.UpdateAsync(id, dto, ct));

    /// <summary>إلغاء التقييم (ضمن مدة السياسة)ويرجع 204</summary>
    [HttpDelete("{id:int}")]
    [RequireRoles]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }

    //قائمة تقييمات باحث؛ نمرر الثابت EvaluationTypes.Researcher.
    [HttpGet("researchers/{researcherId:int}")]
    public async Task<ActionResult<PagedResult<RatingDto>>> ForResearcher(
        int researcherId, [FromQuery] PagingQuery paging, CancellationToken ct) =>
        Ok(await _service.ListForResearcherAsync(researcherId, EvaluationTypes.Researcher, paging, ct));

    //متوسطات الباحث.
    [HttpGet("researchers/{researcherId:int}/summary")]
    public async Task<ActionResult<RatingSummaryDto>> ResearcherSummary(int researcherId, CancellationToken ct) =>
        Ok(await _service.GetResearcherSummaryAsync(researcherId, ct));

    //تقييمات جهة.
    [HttpGet("organizations/{organizationId:int}")]
    public async Task<ActionResult<PagedResult<RatingDto>>> ForOrganization(
        int organizationId, [FromQuery] PagingQuery paging, CancellationToken ct) =>
        Ok(await _service.ListForOrganizationAsync(organizationId, paging, ct));

    //متوسطات الجهة.
    [HttpGet("organizations/{organizationId:int}/summary")]
    public async Task<ActionResult<RatingSummaryDto>> OrganizationSummary(int organizationId, CancellationToken ct) =>
        Ok(await _service.GetOrganizationSummaryAsync(organizationId, ct));
}
