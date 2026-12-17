using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Options;
using NationalResearchers.Application.DTOs;
using NationalResearchers.Application.Interfaces;
using NationalResearchers.Domain.Exceptions;

namespace NationalResearchers.Infrastructure.ExternalServices;

/// <summary>
/// عميل Semantic Scholar Graph API (https://api.semanticscholar.org/graph/v1).
/// طبقة الاتصال فقط: ترسل الطلبات، تتحكم بالمعدّل، تعيد المحاولة، تعالج الأخطاء، 
/// وتحوّل JSON 
/// إلى DTO 
/// مع تحمل الحقول الناقصة. (null) لأن النتائج قد تكون غير مكتملة
/// المسؤوليات: إرسال الطلبات، التحكم بالمعدّل، إعادة المحاولة، ومعالجة الأخطاء،
/// </summary>
public class SemanticScholarClient : ISemanticScholarClient
{
    // الحقول التي نطلبها من الخدمة (نطلب ما نحتاجه فقط لتقليل الحجم)
    //PaperFields وAuthorFields: الحقول المطلوبة فقط لتقليل الحجم
    private const string PaperFields = "paperId,title,abstract,year,venue,url,externalIds,citationCount,publicationTypes,authors";
    private const string AuthorFields = "authorId,name,url,affiliations,paperCount,citationCount,hIndex,externalIds";

    //static: مشتركان بين كل النسخ 
    //لأن العميل ينشأ لكل طلب HTTP 
    //لكن حد الاستخدام عام للتطبيق كله
    //Gate (SemaphoreSlim) وآخر وقت استدعاء
    //SemaphoreSlim(1,1) يسمح بدخول خيط واحد فقط في كل مرة (قفل غير متزامن).
    private static readonly SemaphoreSlim Gate = new(1, 1);   
    private static DateTime _lastCallUtc = DateTime.MinValue;

    //نستلم HttpClient جاهزاً من 
    //AddHttpClient (عنوانه ومفتاحه ومهلته مضبوطة في DI)
    //والإعدادات والسجل عبر IOptions<T>
    private readonly HttpClient _http;
    private readonly SemanticScholarOptions _options;
    private readonly ILogger<SemanticScholarClient> _logger;

    public SemanticScholarClient(HttpClient http, IOptions<SemanticScholarOptions> options,
        ILogger<SemanticScholarClient> logger)
    {
        _http = http;
        _options = options.Value;
        _logger = logger;
    }

    //نبني المسار مع Uri.EscapeDataString 
    //لتهريب النص (يحمي من الرموز الخاصة). ثم . using var doc
    //GetJsonAsync تتخلص من 
    //JsonDocument تلقائياً. 
    //ParsePaged تحول النتيجة.
    public async Task<S2PagedResult<S2AuthorDto>> SearchAuthorsAsync(string query, int offset, int limit, CancellationToken ct)
    {
        var path = $"graph/v1/author/search?query={Uri.EscapeDataString(query)}&offset={offset}&limit={limit}&fields={AuthorFields}";
        using var doc = await GetJsonAsync(path, ct) ?? throw new ExternalServiceException("استجابة فارغة من Semantic Scholar.");
        return ParsePaged(doc.RootElement, ParseAuthor);
    }

    //نفس الأسلوب للأعمال.
    public async Task<S2PagedResult<S2PaperDto>> SearchPapersAsync(string query, int offset, int limit, CancellationToken ct)
    {
        var path = $"graph/v1/paper/search?query={Uri.EscapeDataString(query)}&offset={offset}&limit={limit}&fields={PaperFields}";
        using var doc = await GetJsonAsync(path, ct) ?? throw new ExternalServiceException("استجابة فارغة من Semantic Scholar.");
        return ParsePaged(doc.RootElement, ParsePaper);
    }

    //جلب عمل: المعرف قد يكون paperId أو DOI:10.xxx/yyy 
    //فنهرّبه كاملاً. إن رجعت نال(404) نرجع نال
    public async Task<S2PaperDto?> GetPaperAsync(string paperIdOrDoi, CancellationToken ct)
    {
        // المعرف قد يكون paperId أو DOI:10.xxx/yyy، لذلك نهرّبه كاملاً
        var path = $"graph/v1/paper/{Uri.EscapeDataString(paperIdOrDoi)}?fields={PaperFields}";
        using var doc = await GetJsonAsync(path, ct);
        return doc is null ? null : ParsePaper(doc.RootElement);
    }

    //جلب مؤلف بمعرفه.
    public async Task<S2AuthorDto?> GetAuthorAsync(string authorId, CancellationToken ct)
    {
        var path = $"graph/v1/author/{Uri.EscapeDataString(authorId)}?fields={AuthorFields}";
        using var doc = await GetJsonAsync(path, ct);
        return doc is null ? null : ParseAuthor(doc.RootElement);
    }

    //أعمال مؤلف (تستخدمها خدمة الاكتشاف) مع 
    //offset وlimit للصفحات.
    public async Task<S2PagedResult<S2PaperDto>> GetAuthorPapersAsync(string authorId, int offset, int limit, CancellationToken ct)
    {
        var path = $"graph/v1/author/{Uri.EscapeDataString(authorId)}/papers?offset={offset}&limit={limit}&fields={PaperFields}";
        using var doc = await GetJsonAsync(path, ct);
        if (doc is null) return new S2PagedResult<S2PaperDto> { Offset = offset };
        return ParsePaged(doc.RootElement, ParsePaper);
    }

    // ------------------------------------------------------------------
    // الاتصال: إعادة المحاولة + التحكم بحد الاستخدام
    // ------------------------------------------------------------------

    /// <summary>
    /// ينفّذ GET ويعيد 
    /// JsonDocument، أو نال عند 404.
    /// 429 (تجاوز الحد) 
    /// 5xx:نعيد المحاولة مع انتظار متزايد،
    ///  ثم نرمي ExternalServiceException.
    /// </summary>
    private async Task<JsonDocument?> GetJsonAsync(string path, CancellationToken ct)
    {
        var attempt = 0;  //عداد المحاولات.
        while (true)   //تنفذ الطلب وتعيد المحاولة حسب النتيجة. 
        {
            await ThrottleAsync(ct);   //ننتظر دورنا في ThrottleAsync 

            HttpResponseMessage? response = null;
            try
            {
                response = await _http.GetAsync(path, ct);   //ثم نرسل GET

                if (response.IsSuccessStatusCode)   //عند النجاح نقرأ الجسم كاملاً في JsonDocument 
                {
                    var stream = await response.Content.ReadAsStreamAsync(ct);
                    return await JsonDocument.ParseAsync(stream, cancellationToken: ct);
                }

                //الرمز 404 يعني "غير موجود" فنرجع نال بدل خطأ.
                if (response.StatusCode == HttpStatusCode.NotFound) return null;

                //القابل لإعادة المحاولة: 429 (تجاوز الحد(
                //أو أخطاء الخادم xx5
                //إن لم يكن قابلاً أو انتهت المحاولات نرمي ExternalServiceException برسالة حسب الرمز: 
                //429 تجاوز الحد
                //401/403 مفتاح غير صالح
                //400 طلب غير صالح
                //غير ذلك خطأ عام
                var retryable = response.StatusCode == HttpStatusCode.TooManyRequests ||
                                (int)response.StatusCode >= 500;

                if (!retryable || attempt >= _options.MaxRetries)
                {
                    _logger.LogWarning("Semantic Scholar returned {Status} for {Path}", (int)response.StatusCode, path);
                    throw response.StatusCode switch  
                    //switch expression ترجع الاستثناء المناسب 
                    //وthrow يرميه.
                    {
                        HttpStatusCode.TooManyRequests => new ExternalServiceException(
                            "تم تجاوز حد استخدام Semantic Scholar. حاول لاحقاً أو أضف مفتاح API.", 429),
                        HttpStatusCode.Forbidden or HttpStatusCode.Unauthorized => new ExternalServiceException(
                            "مفتاح Semantic Scholar غير صالح أو غير مصرّح به."),
                        HttpStatusCode.BadRequest => new ExternalServiceException(
                            "طلب غير صالح إلى Semantic Scholar.", 400),
                        _ => new ExternalServiceException($"خطأ من Semantic Scholar (الرمز {(int)response.StatusCode}).")
                    };
                }

                // ننتظر قبل إعادة المحاولة: نحترم Retry-After إن ارسله الخادم
                // (بحد أقصى 10 ثوانٍ)
                // والا انتظاراً متزايداً أسياً 2، 4، 8 ثوانٍ 
                var delay = response.Headers.RetryAfter?.Delta
                            ?? TimeSpan.FromSeconds(Math.Pow(2, attempt + 1));
                if (delay > TimeSpan.FromSeconds(10)) delay = TimeSpan.FromSeconds(10);
                _logger.LogInformation("Semantic Scholar retry {Attempt} after {Delay}s", attempt + 1, delay.TotalSeconds);
                await Task.Delay(delay, ct);
                attempt++;
            }
            catch (HttpRequestException ex)
            {
                // انقطاع شبكة/DNS
                //نعيد المحاولة بنفس منطق الانتظار، وبعد استنفاد المحاولات نرمي 503.
                if (attempt >= _options.MaxRetries)
                    throw new ExternalServiceException("تعذر الاتصال بخدمة Semantic Scholar.", 503);
                _logger.LogWarning(ex, "Semantic Scholar network error, retrying");
                await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt + 1)), ct);
                attempt++;
            }
            catch (TaskCanceledException) when (!ct.IsCancellationRequested)
            {
                // انتهت مهلة HttpClient (وليس إلغاء من العميل)
                throw new ExternalServiceException("انتهت مهلة الاتصال بـ Semantic Scholar.", 504);
            }
            catch (JsonException)  //JsonException (استجابة غير مفهومة) 
            {
                throw new ExternalServiceException("استجابة غير مفهومة من Semantic Scholar.");
            }
            finally   //وfinally لتحرير الاستجابة.
            {
                response?.Dispose();
            }
        }
    }

    /// <summary>يضمن فاصلاً زمنياً أدنى بين الطلبات (حماية من 429).
    //نحجز القفل وننتظر حتى يمضي MinIntervalMs 
    //منذ آخر طلب ثم نسجل وقت الطلب الحالي ونحرر القفل في finally
    //هذا يمنع إرسال طلبات أسرع من المسموح عبر كل المستخدمين.
    ///</summary>
    private async Task ThrottleAsync(CancellationToken ct)
    {
        await Gate.WaitAsync(ct);
        try
        {
            var wait = _lastCallUtc.AddMilliseconds(_options.MinIntervalMs) - DateTime.UtcNow;
            if (wait > TimeSpan.Zero) await Task.Delay(wait, ct);
            _lastCallUtc = DateTime.UtcNow;
        }
        finally
        {
            Gate.Release();
        }
    }

    // ------------------------------------------------------------------
    // تحويل JSON -> DTO (كل القراءات آمنة ضد الحقول الناقصة)
    // ------------------------------------------------------------------

    //دالة عامة تحوّل مصفوفة data 
    //إلى قائمة بتمرير دالة تحويل لكل عنصر (delegate Func)
    //نقرأ total وoffset
    //وإن غاب total نستخدم عدد العناصر.
    private static S2PagedResult<T> ParsePaged<T>(JsonElement root, Func<JsonElement, T> parse)
    {
        var result = new S2PagedResult<T>
        {
            Total = GetInt(root, "total") ?? 0,
            Offset = GetInt(root, "offset") ?? 0
        };

        if (root.TryGetProperty("data", out var data) && data.ValueKind == JsonValueKind.Array)
            foreach (var item in data.EnumerateArray())
                if (item.ValueKind == JsonValueKind.Object)
                    result.Items.Add(parse(item));

        if (result.Total == 0) result.Total = result.Items.Count;
        return result;
    }

    //تحويل عمل: نقرأ كل حقل بدوال آمنة. 
    //DOI داخل externalIds
    //وPublicationTypes مصفوفة نصوص
    //وauthors مصفوفة كائنات
    //كل قراءة تتحقق من ValueKind 
    //فلا تنهار عند نال أو نوع غير متوقع (التعامل مع النتائج غير المكتملة).
    private static S2PaperDto ParsePaper(JsonElement e)
    {
        var paper = new S2PaperDto
        {
            PaperId = GetString(e, "paperId"),
            Title = GetString(e, "title"),
            Abstract = GetString(e, "abstract"),
            Year = GetInt(e, "year"),
            Venue = GetString(e, "venue"),
            Url = GetString(e, "url"),
            CitationCount = GetInt(e, "citationCount")
        };

        if (e.TryGetProperty("externalIds", out var ids) && ids.ValueKind == JsonValueKind.Object)
            paper.Doi = GetString(ids, "DOI");

        if (e.TryGetProperty("publicationTypes", out var types) && types.ValueKind == JsonValueKind.Array)
            paper.PublicationTypes = types.EnumerateArray()
                .Where(t => t.ValueKind == JsonValueKind.String).Select(t => t.GetString()!).ToList();

        if (e.TryGetProperty("authors", out var authors) && authors.ValueKind == JsonValueKind.Array)
            paper.Authors = authors.EnumerateArray()
                .Where(a => a.ValueKind == JsonValueKind.Object)
                .Select(a => new S2PaperAuthorDto { AuthorId = GetString(a, "authorId"), Name = GetString(a, "name") })
                .ToList();

        return paper;
    }

    //تحويل مؤلف. 
    private static S2AuthorDto ParseAuthor(JsonElement e)
    {
        var author = new S2AuthorDto
        {
            AuthorId = GetString(e, "authorId"),
            Name = GetString(e, "name"),
            Url = GetString(e, "url"),
            PaperCount = GetInt(e, "paperCount"),
            CitationCount = GetInt(e, "citationCount"),
            HIndex = GetInt(e, "hIndex")
        };

        if (e.TryGetProperty("affiliations", out var aff) && aff.ValueKind == JsonValueKind.Array)
            author.Affiliations = aff.EnumerateArray()
                .Where(a => a.ValueKind == JsonValueKind.String).Select(a => a.GetString()!).ToList();

        if (e.TryGetProperty("externalIds", out var ids) && ids.ValueKind == JsonValueKind.Object)
        {
            // ORCID قد يأتي نصاً أو مصفوفة نصوص حسب الحالة
            // فنتعامل مع الحالتين بـ switch expression.
            if (ids.TryGetProperty("ORCID", out var orcid))
            {
                author.Orcid = orcid.ValueKind switch
                {
                    JsonValueKind.String => orcid.GetString(),
                    JsonValueKind.Array => orcid.EnumerateArray().Select(x => x.GetString()).FirstOrDefault(),
                    _ => null
                };
            }
        }

        return author;
    }

    //دالتان مساعدتان: GetString وGetInt 
    //تُرجعان القيمة أو نال إن غابت الخاصية أو اختلف نوعها.
    private static string? GetString(JsonElement e, string name) =>
        e.TryGetProperty(name, out var p) && p.ValueKind == JsonValueKind.String ? p.GetString() : null;

    private static int? GetInt(JsonElement e, string name) =>
        e.TryGetProperty(name, out var p) && p.ValueKind == JsonValueKind.Number && p.TryGetInt32(out var v) ? v : null;
}
