using NationalResearchers.Application.Common;
using NationalResearchers.Application.DTOs;
using NationalResearchers.Domain.Enums;
using NationalResearchers.Domain.Exceptions;

namespace NationalResearchers.Application.Validators;

/// <summary>
/// نجمع كل الأخطاء ثم نرميها دفعة واحدة، ليرى المستخدم جميع المشاكل في طلب واحد
/// بدل أن يصلح خطأ ثم يكتشف الذي بعده.
/// </summary>
public static class ProductionValidator
{
    //Validate هي دالة static 
    //لا تعيد قيمة؛ إما تمر بسلام أو ترمي errors
    public static void Validate(ScientificProductionBaseDto dto)
    {
        var errors = new Dictionary<string, List<string>>();

        void Add(string field, string message)
        {
            //دالة محلية داخل Validate 
            //تضيف رسالة لحقل. تفحص وجود المفتاح وإلا تنشئ له قائمة جديدة 
            if (!errors.TryGetValue(field, out var list))
                errors[field] = list = new List<string>();
            list.Add(message);
        }

        if (string.IsNullOrWhiteSpace(dto.Title))
            Add("title", "عنوان العمل مطلوب.");

        if (string.IsNullOrWhiteSpace(dto.Type))
            Add("type", "نوع العمل مطلوب.");
        else if (!ScientificProductionTypes.IsValid(dto.Type))
            Add("type", $"نوع غير مدعوم. القيم المسموحة: {string.Join(", ", ScientificProductionTypes.All)}");

        //الحالة اختيارية لكن إن أُرسلت يجب أن تكون صحيحة.
        if (!string.IsNullOrWhiteSpace(dto.Status) && !ScientificProductionStatuses.IsValid(dto.Status))
            Add("status", $"حالة غير مدعومة. القيم المسموحة: {string.Join(", ", ScientificProductionStatuses.All)}");

        // سنة النشر: من 1900 حتى السنة القادمة (لأن بعض الأعمال تُعلن قبل نشرها)
        var maxYear = DateTime.UtcNow.Year + 1;
        if (dto.PublicationYear is { } y && (y < 1900 || y > maxYear))
            Add("publicationYear", $"سنة النشر يجب أن تكون بين 1900 و {maxYear}.");

        //نوحّد DOI ثم نتحقق من صيغته إن وُجد.
        var doi = IdentifierHelper.NormalizeDoi(dto.Doi);
        if (doi is not null && !IdentifierHelper.IsValidDoi(doi))
            Add("doi", "صيغة DOI غير صحيحة، يجب أن تبدأ بـ 10. مثل 10.1000/xyz123");

        //اختياري لكن إن وُجد فيجب أن يكونا صحيحين 
        if (!string.IsNullOrWhiteSpace(dto.Isbn) && !IdentifierHelper.IsValidIsbn(dto.Isbn))
            Add("isbn", "رقم ISBN غير صحيح (10 أو 13 خانة مع خانة تحقق صحيحة).");

        //اختياري لكن إن وُجد فيجب أن يكونا صحيحين 
        if (!string.IsNullOrWhiteSpace(dto.Issn) && !IdentifierHelper.IsValidIssn(dto.Issn))
            Add("issn", "رقم ISSN غير صحيح، الصيغة: 1234-5678");

        //الرابط يجب أن يكون URL مطلقاً 
        if (!string.IsNullOrWhiteSpace(dto.SourceLink) &&
            !(Uri.TryCreate(dto.SourceLink, UriKind.Absolute, out var uri) &&
              (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)))
            Add("sourceLink", "رابط العمل يجب أن يكون رابط http أو https صحيحاً.");

        // قواعد حسب الحالة والنوع (دعم الأعمال المنشورة وغير المنشورة)
        //قواعد حسب الحالة والنوع: العمل المنشور يتطلب سنة نشر، والكتاب المنشور يتطلب جهة نشر.
        //هكذا ندعم الأعمال غير المنشورة (لا تتطلب سنة) والمنشورة (تتطلب).
        var isPublished = string.Equals(dto.Status, ScientificProductionStatuses.Published, StringComparison.OrdinalIgnoreCase);
        if (isPublished && dto.PublicationYear is null)
            Add("publicationYear", "سنة النشر مطلوبة للأعمال المنشورة.");

        var isBook = string.Equals(dto.Type, ScientificProductionTypes.Book, StringComparison.OrdinalIgnoreCase);
        if (isBook && isPublished && string.IsNullOrWhiteSpace(dto.PublisherName))
            Add("publisherName", "جهة النشر مطلوبة للكتب المنشورة.");

        //إن وُجد أي خطأ نرمي ValidationAppException 
        //مع قاموس اسم الحقل ← قائمة رسائل
        if (errors.Count > 0)
            throw new ValidationAppException(  
                "بيانات العمل العلمي غير صحيحة.",
                errors.ToDictionary(k => k.Key, v => v.Value.ToArray()));
    }
}
