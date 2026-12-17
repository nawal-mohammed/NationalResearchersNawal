using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using NationalResearchers.API.Filters;
using NationalResearchers.Application.Common;
using NationalResearchers.Application.DTOs;
using NationalResearchers.Application.Interfaces;
using NationalResearchers.Domain.Exceptions;
using NationalResearchers.Infrastructure.ExternalServices;

namespace NationalResearchers.API.Controllers;

/// <summary>Semantic Scholar Integration.</summary>
[ApiController]
[Route("api/semantic-scholar")]
[RequireRoles]   // كل العمليات تتطلب مستخدماً مسجلاً لأنها تستهلك حد الاستخدام الخارجي
public class SemanticScholarController : ControllerBase
{
    //نحقن العميل المباشر (للبحث والجلب) والخدمة (للاكتشاف) والإعدادات.
    private readonly ISemanticScholarClient _client;
    private readonly ISemanticScholarService _service;
    private readonly SemanticScholarOptions _options;

    //تخزين الاعتماديات، 
    public SemanticScholarController(ISemanticScholarClient client, ISemanticScholarService service,
        IOptions<SemanticScholarOptions> options)
    {
        _client = client;
        _service = service;
        _options = options.Value;    //options.Value هي قيمة الإعدادات الفعلية.
    }

    /// <summary>حالة الإعداد (بدون كشف المفتاح).</summary>
    /// نرجع فقط (true/false).
    [HttpGet("status")]
    public IActionResult Status() => Ok(new
    {
        _options.BaseUrl,
        HasApiKey = !string.IsNullOrWhiteSpace(_options.ApiKey),
        _options.MinIntervalMs,
        _options.MaxRetries
    });

    //بحث مؤلفين: نتحقق من النص بـ RequireQuery 
    //ونقيّد الحدود: Math.Max(0, offset) وMath.Clamp(limit, 1, 100).
    [HttpGet("authors/search")]
    public async Task<ActionResult<S2PagedResult<S2AuthorDto>>> SearchAuthors(
        [FromQuery] string q, [FromQuery] int offset = 0, [FromQuery] int limit = 10, CancellationToken ct = default)
    {
        RequireQuery(q);
        return Ok(await _client.SearchAuthorsAsync(q, Math.Max(0, offset), Math.Clamp(limit, 1, 100), ct));
    }

    //بحث أعمال.            
    [HttpGet("papers/search")]
    public async Task<ActionResult<S2PagedResult<S2PaperDto>>> SearchPapers(
        [FromQuery] string q, [FromQuery] int offset = 0, [FromQuery] int limit = 10, CancellationToken ct = default)
    {
        RequireQuery(q);
        return Ok(await _client.SearchPapersAsync(q, Math.Max(0, offset), Math.Clamp(limit, 1, 100), ct));
    }

    /// <summary>بيانات عمل واحد. المعرف قد يكون paperId أو DOI:10.xxx/yyy.</summary>
    /// عبر Query String
    /// (لأن DOI يحتوي /). 
    /// إن لم يوجد نرمي 404.
    [HttpGet("papers/lookup")]
    public async Task<ActionResult<S2PaperDto>> GetPaper([FromQuery] string id, CancellationToken ct)
    {
        RequireQuery(id);
        var paper = await _client.GetPaperAsync(id, ct);
        return paper is null ? throw new NotFoundException("العمل غير موجود في Semantic Scholar.") : Ok(paper);
    }

    //مؤلف بمعرفه.
    [HttpGet("authors/{authorId}")]
    public async Task<ActionResult<S2AuthorDto>> GetAuthor(string authorId, CancellationToken ct)
    {
        var author = await _client.GetAuthorAsync(authorId, ct);
        return author is null ? throw new NotFoundException("المؤلف غير موجود في Semantic Scholar.") : Ok(author);
    }

    /// <summary>اكتشاف الأعمال المحتملة للباحث وحفظها كمقترحات.</summary>
    [HttpPost("researchers/{researcherId:int}/discover")]
    public async Task<ActionResult<DiscoverWorksResultDto>> Discover(int researcherId, CancellationToken ct) =>
        Ok(await _service.DiscoverWorksAsync(researcherId, ct));

    //قائمة المقترحات.
    [HttpGet("researchers/{researcherId:int}/suggestions")]
    public async Task<ActionResult<PagedResult<SuggestedWorkDto>>> Suggestions(
        int researcherId, [FromQuery] string? status, [FromQuery] PagingQuery paging, CancellationToken ct) =>
        Ok(await _service.ListSuggestionsAsync(researcherId, status, paging, ct));

    /// <summary>قرار الباحث بقبول أو رفض عمل مقترح.</summary>
    [HttpPost("researchers/{researcherId:int}/suggestions/{recordId:int}/decision")]
    public async Task<ActionResult<SuggestedWorkDto>> Decide(
        int researcherId, int recordId, [FromBody] WorkDecisionDto dto, CancellationToken ct) =>
        Ok(await _service.DecideAsync(researcherId, recordId, dto, ct));

    /// <summary>تحديث H-index وعدد الاقتباسات من المصدر.</summary>
    [HttpPost("researchers/{researcherId:int}/refresh-indicators")]
    public async Task<IActionResult> RefreshIndicators(int researcherId, CancellationToken ct)
    {
        var result = await _service.RefreshResearcherIndicatorsAsync(researcherId, ct);
        return result is null ? Ok(new { message = "لا تتوفر قيمة H-index في المصدر." }) : Ok(result);
    }

    /// <summary>تحديث بيانات عمل مستورد من المصدر.</summary>
    [HttpPost("productions/{productionId:int}/refresh")]
    public async Task<ActionResult<ScientificProductionDto>> RefreshProduction(int productionId, CancellationToken ct) =>
        Ok(await _service.RefreshProductionAsync(productionId, ct));

    private static void RequireQuery(string? value)
    {
        //تتحقق أن النص غير فارغ وإلا 400.
        if (string.IsNullOrWhiteSpace(value))
            throw new ValidationAppException("نص البحث مطلوب.");
    }
}
