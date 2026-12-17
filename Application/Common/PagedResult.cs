namespace NationalResearchers.Application.Common;

/// <summary>
/// بدل إرجاع آلاف السجلات دفعة واحدة نرجع صفحة صغيرة مع معلومات تساعد الواجهة على بناء أزرار الصفحات
/// </summary>
public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; init; } = Array.Empty<T>();   ///قيمة ابتدائية
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }     ///عدد كل النتائج في القاعدة وليس الصفحة

    /// <summary>عدد الصفحات الكلي، يُحسب تلقائياً.</summary>
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
    /// <summary>نقسم الإجمالي على حجم الصفحة ونقرّب للأعلى 
    /// PageSize <= 0 يمنع القسمة على صفر
    /// double ضرورية لأن قسمة عددين صحيحين تقطع الكسر
    ///</summary>
}

/// <summary>
/// معاملات الصفحات المشتركة. نحدد حداً أقصى لحجم الصفحة (100) لحماية الخادم.
/// صنف يستقبل رقم الصفحة وحجمها من الرابط (?page=2&pageSize=20)
/// </summary>
public class PagingQuery
{
    private int _page = 1;            /// يخزنان القيمة الفعلية، والقيم الافتراضية 1 و20
    private int _pageSize = 20;

    ///إذا أرسل المستخدم صفحة أقل من 1 نحوّلها إلى 1. 
    public int Page { get => _page; set => _page = value < 1 ? 1 : value; }    

    public int PageSize
    {
        /// حجم الصفحة: أقل من 1 يصبح 20، وأكثر من 100 يصبح 100
        /// هذا الحد الأقصى حماية للخادم حتى لا يطلب أحد ملايين السجلات في طلب واحد.
        get => _pageSize;
        set => _pageSize = value < 1 ? 20 : (value > 100 ? 100 : value);
    }
}
