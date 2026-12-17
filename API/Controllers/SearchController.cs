using Microsoft.AspNetCore.Mvc;
using NationalResearchers.Application.Common;
using NationalResearchers.Application.DTOs;
using NationalResearchers.Application.Interfaces;

namespace NationalResearchers.API.Controllers;

/// <summary>Advanced Search APIs: البحث عن الباحثين والإنتاج العلمي.</summary>
/// بلا قيود دخول: البحث عام والخدمة نفسها تقرر ما يُرى حسب الدور.
[ApiController]
[Route("api/search")]
public class SearchController : ControllerBase
{
    private readonly ISearchService _service;

    public SearchController(ISearchService service) => _service = service;

    //على كائن مركب يربط كل المعاملات (q، specialty، page ...) بخصائصه.
    [HttpGet("researchers")]
    public async Task<ActionResult<PagedResult<ResearcherSearchItemDto>>> Researchers(
        [FromQuery] ResearcherSearchQuery query, CancellationToken ct) =>
        Ok(await _service.SearchResearchersAsync(query, ct));

    [HttpGet("productions")]
    public async Task<ActionResult<PagedResult<ScientificProductionListItemDto>>> Productions(
        [FromQuery] ProductionSearchQuery query, CancellationToken ct) =>
        Ok(await _service.SearchProductionsAsync(query, ct));
}
