using Microsoft.AspNetCore.Mvc;
using NationalResearchers.Application.Common;
using NationalResearchers.Application.DTOs;
using NationalResearchers.Application.Interfaces;

namespace NationalResearchers.API.Controllers;

// Controller  لا منطق عمل فيه
//يستقبل الطلب، يستدعي الخدمة، ويُرجع النتيجة.
//[ApiController] تفعّل سلوكيات مثل التحقق التلقائي من النموذج ورد 400
//[Route] تحدد المسار الأساسي. 
//[HttpGet]/[HttpPost] تحدد نوع الطلب
//{id:int} قيد يشترط أن يكون المقطع رقماً.

/// <summary>Scientific Output APIs + Authors APIs: إدارة الإنتاج العلمي والمؤلفين.</summary>
/// ControllerBase (وليس Controller) 
/// لأننا نبني API بدون Views.
[ApiController]
[Route("api/scientific-productions")]
public class ScientificProductionsController : ControllerBase
{
    private readonly IScientificProductionService _service;
    private readonly IScientificReportService _reports;

    //نحقن خدمتي الإنتاج والبلاغات.
    public ScientificProductionsController(IScientificProductionService service, IScientificReportService reports)
    {
        _service = service;
        _reports = reports;
    }

    /// <summary>أنواع الإنتاج العلمي المدعومة.</summary>
    [HttpGet("types")]
    public ActionResult<IReadOnlyList<string>> GetTypes() => Ok(_service.GetTypes());

    /// <summary>إضافة عمل علمي (بحث، كتاب، فصل، رسالة، تقرير، منشور غير تقليدي).</summary
    /// [FromBody] :
    ///  POST: يقرأ الجسم CreatedAtAction 
    ///  JSON ترجع 201
    ///  مع رأس Location 
    ///  يشير لـ GetById
    [HttpPost]
    public async Task<ActionResult<ScientificProductionDto>> Create(
        [FromBody] CreateScientificProductionDto dto, CancellationToken ct)
    {
        var created = await _service.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>عرض تفاصيل العمل.</summary>
    [HttpGet("{id:int}")]     //GET /{id}: تفاصيل عمل
    public async Task<ActionResult<ScientificProductionDto>> GetById(int id, CancellationToken ct) =>
        Ok(await _service.GetByIdAsync(id, ct));   

    /// <summary>تعديل بيانات العمل.</summary>
    [HttpPut("{id:int}")]    //PUT /{id}: تعديل.
    public async Task<ActionResult<ScientificProductionDto>> Update(
        int id, [FromBody] UpdateScientificProductionDto dto, CancellationToken ct) =>
        Ok(await _service.UpdateAsync(id, dto, ct));

    /// <summary>أرشفة العمل.</summary>
    [HttpPost("{id:int}/archive")]    //ترجع 204 NoContent (نجاح بلا جسم)
    public async Task<IActionResult> Archive(int id, CancellationToken ct)
    {
        await _service.ArchiveAsync(id, ct);
        return NoContent();  
    }

    /// <summary>أعمال باحث معيّن (مقسّمة إلى صفحات).</summary>
    /// المسار يبدأ بـ / 
    /// فيتجاهل الـ Route الأساسي: 
    [HttpGet("/api/researchers/{researcherId:int}/scientific-productions")] //تربط page وpageSize من الرابط.
    public async Task<ActionResult<PagedResult<ScientificProductionListItemDto>>> ListByResearcher(
        int researcherId, [FromQuery] PagingQuery paging, CancellationToken ct) =>
        Ok(await _service.ListByResearcherAsync(researcherId, paging, ct));

    // ----- المؤلفون -----

    /// <summary>إضافة مؤلف وربطه بالعمل.</summary>
    [HttpPost("{id:int}/authors")]
    public async Task<ActionResult<AuthorDto>> AddAuthor(
        int id, [FromBody] AuthorInputDto dto, CancellationToken ct) =>
        Ok(await _service.AddAuthorAsync(id, dto, ct));

    /// <summary>تعديل اسم المؤلف أو دوره أو ترتيبه.</summary>
    [HttpPut("{id:int}/authors/{authorId:int}")]
    public async Task<ActionResult<AuthorDto>> UpdateAuthor(
        int id, int authorId, [FromBody] UpdateAuthorDto dto, CancellationToken ct) =>
        Ok(await _service.UpdateAuthorAsync(id, authorId, dto, ct));

    /// <summary>إزالة مؤلف من العمل.</summary>
    [HttpDelete("{id:int}/authors/{authorId:int}")]
    public async Task<IActionResult> RemoveAuthor(int id, int authorId, CancellationToken ct)
    {
        await _service.RemoveAuthorAsync(id, authorId, ct);
        return NoContent();
    }

    /// <summary>إعادة ترتيب كل المؤلفين دفعة واحدة.</summary>
    /// المسار authors/order ثابت 
    ///  لذلك لا يتعارض مع authors/{authorId:int} 
    ///  بفضل قيد int.
    [HttpPut("{id:int}/authors/order")]
    public async Task<ActionResult<IReadOnlyList<AuthorDto>>> Reorder(
        int id, [FromBody] ReorderAuthorsDto dto, CancellationToken ct) =>
        Ok(await _service.ReorderAuthorsAsync(id, dto, ct));

    // ----- البلاغ على العمل -----

    /// <summary>استقبال بلاغ عن عمل علمي.</summary>
    /// إرسال بلاغ على عمل (يستدعي خدمة البلاغات) ويرجع 201 مع رابط عرض البلاغ 
    /// في ReportsController.
    [HttpPost("{id:int}/reports")]
    public async Task<ActionResult<ReportDto>> Report(int id, [FromBody] CreateReportDto dto, CancellationToken ct)
    {
        var report = await _reports.CreateAsync(id, dto, ct);
        return CreatedAtAction("GetById", "Reports", new { id = report.Id }, report);
    }
}
