using Microsoft.AspNetCore.Mvc;
using NationalResearchers.API.Filters;
using NationalResearchers.Application.DTOs;
using NationalResearchers.Application.Interfaces;

namespace NationalResearchers.API.Controllers;

/// <summary>External Research Identifiers: ORCID والروابط الخارجية والبحث بـ DOI.</summary>
[ApiController]
[Route("api/identifiers")]
public class ExternalIdentifiersController : ControllerBase
{
    private readonly IExternalIdentifierService _service;

    //حقن الخدمة.
    public ExternalIdentifiersController(IExternalIdentifierService service) => _service = service;

    /// <summary>التحقق من صيغة ORCID (مع خانة التحقق) دون حفظ.</summary>
    [HttpGet("orcid/validate")]
    public ActionResult<OrcidValidationDto> ValidateOrcid([FromQuery] string? value) =>
        Ok(_service.ValidateOrcid(value));

    //روابط باحث.
    [HttpGet("researchers/{researcherId:int}/links")]
    public async Task<ActionResult<IReadOnlyList<ExternalLinkDto>>> List(int researcherId, CancellationToken ct) =>
        Ok(await _service.ListLinksAsync(researcherId, ct));

    /// <summary>حفظ/تحديث رابط خارجي (ORCID, SemanticScholar ...).</summary>
    [HttpPut("researchers/{researcherId:int}/links")]   //PUT لأن العملية Upsert (تنشئ أو تحدّث).
    [RequireRoles]
    public async Task<ActionResult<ExternalLinkDto>> Save(
        int researcherId, [FromBody] SaveExternalLinkDto dto, CancellationToken ct) =>
        Ok(await _service.SaveLinkAsync(researcherId, dto, ct));

    //حذف رابط.
    [HttpDelete("researchers/{researcherId:int}/links/{linkId:int}")]
    [RequireRoles]
    public async Task<IActionResult> Delete(int researcherId, int linkId, CancellationToken ct)
    {
        await _service.DeleteLinkAsync(researcherId, linkId, ct);
        return NoContent();
    }

    /// <summary>البحث عن عمل بالـ DOI.</summary>
    /// إن رجعت الخدمة نال نرد 404.
    [HttpGet("productions/by-doi")]
    public async Task<ActionResult<ScientificProductionDto>> ByDoi([FromQuery] string doi, CancellationToken ct)
    {
        var result = await _service.FindProductionByDoiAsync(doi, ct);
        return result is null ? NotFound(new { status = 404, message = "لا يوجد عمل بهذا الـ DOI." }) : Ok(result);
    }
}
