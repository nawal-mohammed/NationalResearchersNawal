using NationalResearchers.Application.Common;
using NationalResearchers.Application.DTOs;

namespace NationalResearchers.Application.Interfaces;

//كل خدمة لها واجهة
//الـ Controller يعتمد على الواجهة وليس التنفيذ، فيسهل استبدال التنفيذ أو اختباره
// نسجل كل واجهة مع تنفيذها في DependencyInjection.cs
//CancellationToken ct في كل دالة: يتيح إلغاء العملية إذا أغلق العميل الاتصال، فلا نضيع موارد القاعدة.

/// <summary>إدارة الإنتاج العلمي والمؤلفين.</summary>
//إنشاء وتعديل وعرض وأرشفة وقائمة أعمال باحث وأنواع الإنتاج، 
// ثم عمليات المؤلفين الأربع (إضافة، تعديل، حذف، إعادة ترتيب).
//<Task> تعني دالة غير متزامنة  
public interface IScientificProductionService
{
    Task<ScientificProductionDto> CreateAsync(CreateScientificProductionDto dto, CancellationToken ct);
    Task<ScientificProductionDto> UpdateAsync(int id, UpdateScientificProductionDto dto, CancellationToken ct);
    Task<ScientificProductionDto> GetByIdAsync(int id, CancellationToken ct);
    Task ArchiveAsync(int id, CancellationToken ct);
    Task<PagedResult<ScientificProductionListItemDto>> ListByResearcherAsync(int researcherId, PagingQuery paging, CancellationToken ct);
    IReadOnlyList<string> GetTypes();

    Task<AuthorDto> AddAuthorAsync(int productionId, AuthorInputDto dto, CancellationToken ct);
    Task<AuthorDto> UpdateAuthorAsync(int productionId, int authorId, UpdateAuthorDto dto, CancellationToken ct);
    Task RemoveAuthorAsync(int productionId, int authorId, CancellationToken ct);
    Task<IReadOnlyList<AuthorDto>> ReorderAuthorsAsync(int productionId, ReorderAuthorsDto dto, CancellationToken ct);
}

/// <summary>البلاغات العلمية.</summary>
//عمليات البلاغات: إنشاء، عرض، قائمة بفلاتر، بدء المراجعة، المعالجة.
public interface IScientificReportService
{
    Task<ReportDto> CreateAsync(int productionId, CreateReportDto dto, CancellationToken ct);
    Task<ReportDto> GetByIdAsync(int reportId, CancellationToken ct);
    Task<PagedResult<ReportDto>> ListAsync(string? status, int? productionId, PagingQuery paging, CancellationToken ct);
    Task<ReportDto> StartReviewAsync(int reportId, CancellationToken ct);
    Task<ReportDto> ProcessAsync(int reportId, ProcessReportDto dto, CancellationToken ct);
}

/// <summary>البحث المتقدم.</summary>
/// دالتا البحث عن الباحثين وعن الإنتاج.
public interface ISearchService
{
    Task<PagedResult<ResearcherSearchItemDto>> SearchResearchersAsync(ResearcherSearchQuery query, CancellationToken ct);
    Task<PagedResult<ScientificProductionListItemDto>> SearchProductionsAsync(ProductionSearchQuery query, CancellationToken ct);
}

/// <summary>المؤشرات العلمية.</summary>
/// مؤشرات الباحث، حفظ مؤشر خارجي، إنشاء اللقطات وعرضها.
public interface IIndicatorService
{
    Task<ResearcherIndicatorsDto> GetResearcherIndicatorsAsync(int researcherId, CancellationToken ct);
    Task<ExternalIndicatorDto> SaveExternalIndicatorAsync(int researcherId, SaveExternalIndicatorDto dto, CancellationToken ct);
    Task<IReadOnlyList<IndicatorSnapshotDto>> CreateSnapshotsAsync(CancellationToken ct);
    Task<PagedResult<IndicatorSnapshotDto>> ListSnapshotsAsync(string? indicatorName, PagingQuery paging, CancellationToken ct);
}

/// <summary>التقييمات.</summary>
/// إضافة وتعديل وحذف التقييم، قوائم التقييم للباحث والجهة، وملخصاتها.
public interface IRatingService
{
    Task<RatingDto> CreateAsync(CreateRatingDto dto, CancellationToken ct);
    Task<RatingDto> UpdateAsync(int ratingId, UpdateRatingDto dto, CancellationToken ct);
    Task DeleteAsync(int ratingId, CancellationToken ct);
    Task<PagedResult<RatingDto>> ListForResearcherAsync(int researcherId, string evaluationType, PagingQuery paging, CancellationToken ct);
    Task<PagedResult<RatingDto>> ListForOrganizationAsync(int organizationId, PagingQuery paging, CancellationToken ct);
    Task<RatingSummaryDto> GetResearcherSummaryAsync(int researcherId, CancellationToken ct);
    Task<RatingSummaryDto> GetOrganizationSummaryAsync(int organizationId, CancellationToken ct);
}

/// <summary>ORCID والمعرفات الخارجية.</summary>
/// تحقق ORCID (دالة متزامنة لأنها لا تلمس القاعدة)، 
/// حفظ وعرض وحذف الروابط، والبحث بـ DOI.
public interface IExternalIdentifierService
{
    OrcidValidationDto ValidateOrcid(string? value);
    Task<ExternalLinkDto> SaveLinkAsync(int researcherId, SaveExternalLinkDto dto, CancellationToken ct);
    Task<IReadOnlyList<ExternalLinkDto>> ListLinksAsync(int researcherId, CancellationToken ct);
    Task DeleteLinkAsync(int researcherId, int linkId, CancellationToken ct);
    Task<ScientificProductionDto?> FindProductionByDoiAsync(string doi, CancellationToken ct);
}

/// <summary>
/// العميل الذي يتكلم مباشرة مع API (طبقة الاتصال فقط).
/// مفصول عن منطق العمل ليسهل استبداله أو اختباره.
/// طبقة الاتصال الخالصة بالخدمة الخارجية: بحث المؤلفين والأعمال، جلب عمل أو مؤلف، وجلب أعمال مؤلف.
/// </summary>
public interface ISemanticScholarClient
{
    Task<S2PagedResult<S2AuthorDto>> SearchAuthorsAsync(string query, int offset, int limit, CancellationToken ct);
    Task<S2PagedResult<S2PaperDto>> SearchPapersAsync(string query, int offset, int limit, CancellationToken ct);
    Task<S2PaperDto?> GetPaperAsync(string paperIdOrDoi, CancellationToken ct);
    Task<S2AuthorDto?> GetAuthorAsync(string authorId, CancellationToken ct);
    Task<S2PagedResult<S2PaperDto>> GetAuthorPapersAsync(string authorId, int offset, int limit, CancellationToken ct);
}

/// <summary>منطق التكامل: اكتشاف الأعمال، عرض المقترحات، قرار الباحث، تحديث المؤشرات وتحديث عمل</summary>
public interface ISemanticScholarService
{
    Task<DiscoverWorksResultDto> DiscoverWorksAsync(int researcherId, CancellationToken ct);
    Task<PagedResult<SuggestedWorkDto>> ListSuggestionsAsync(int researcherId, string? status, PagingQuery paging, CancellationToken ct);
    Task<SuggestedWorkDto> DecideAsync(int researcherId, int importedRecordId, WorkDecisionDto dto, CancellationToken ct);
    Task<ExternalIndicatorDto?> RefreshResearcherIndicatorsAsync(int researcherId, CancellationToken ct);
    Task<ScientificProductionDto> RefreshProductionAsync(int productionId, CancellationToken ct);
}

/// <summary>تسجيل العمليات الحساسة في جدول AuditLogs.</summary>
public interface IAuditService
{
    //يضيف السجل إلى الـ DbContext فقط دون حفظ؛ 
    //يُحفظ مع SaveChangesAsync التالي في نفس العملية 
    void Log(string operation, string entity, object? before, object? after);
}
