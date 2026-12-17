using Microsoft.AspNetCore.Mvc;
using NationalResearchers.API.Filters;
using NationalResearchers.Application.Common;
using NationalResearchers.Application.DTOs;
using NationalResearchers.Application.Interfaces;
using NationalResearchers.Domain.Enums;

namespace NationalResearchers.API.Controllers;

/// <summary>البلاغات العلمية: عرض، مراجعة، معالجة.</summary>
[ApiController]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
    private readonly IScientificReportService _service;

    public ReportsController(IScientificReportService service) => _service = service;  //حقن خدمة البلاغات.

    //قائمة البلاغات  قائمة البلاغات بفلاتر الحالة والعمل والصفحات(المراجع يرى الكل، والمستخدم يرى بلاغاته).
    [HttpGet]
    [RequireRoles]   // بلا معاملات: أي مستخدم مسجل
    public async Task<ActionResult<PagedResult<ReportDto>>> List(
        [FromQuery] string? status, [FromQuery] int? productionId,
        [FromQuery] PagingQuery paging, CancellationToken ct) =>
        Ok(await _service.ListAsync(status, productionId, paging, ct));

    //عرض بلاغ.
    [HttpGet("{id:int}")]
    [RequireRoles]
    public async Task<ActionResult<ReportDto>> GetById(int id, CancellationToken ct) =>
        Ok(await _service.GetByIdAsync(id, ct));

    /// <summary>بدء مراجعة البلاغ: للإداريين..</summary>
    [HttpPost("{id:int}/review")]
    [RequireRoles(AppRoles.Admin, AppRoles.Reviewer)]  //وبـ (Admin, Reviewer): للإداريين فقط.
    public async Task<ActionResult<ReportDto>> StartReview(int id, CancellationToken ct) =>
        Ok(await _service.StartReviewAsync(id, ct));

    /// <summary>معالجة البلاغ وحفظ النتيجة: للإداريين..</summary>
    [HttpPost("{id:int}/process")]
    [RequireRoles(AppRoles.Admin, AppRoles.Reviewer)]
    public async Task<ActionResult<ReportDto>> Process(int id, [FromBody] ProcessReportDto dto, CancellationToken ct) =>
        Ok(await _service.ProcessAsync(id, dto, ct));
}
