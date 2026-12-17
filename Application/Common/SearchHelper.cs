namespace NationalResearchers.Application.Common;

public static class SearchHelper
{
    /// <summary>
    /// يبني نمطاً للبحث الجزئي مع ILIKE في PostgreSQL
    /// نهرب الرموز الخاصة (% و _ و \) حتى لا يتحكم المستخدم بالنمط
    /// يعني % أي عدد من الأحرف و_ حرفاً واحداً. لو بحث المستخدم عن "100%" فسيطابق الكل
    ///  لذلك نهرّب  هذه الرموز بشرطة مائلة عكسية قبل إحاطة النص بـ %...%
    /// فتصبح عبارة مثل "100%" بحثاً حرفياً وليس مطابقة لكل شيء.
    /// </summary>
    public static string ToContainsPattern(string term)
    {
        var escaped = term.Trim()
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_");
        return $"%{escaped}%";
    }

    /// اختصار لـ !string.IsNullOrWhiteSpace
    ///نستخدمها لنعرف هل المستخدم أرسل قيمة للفلتر أم تركه فارغاً.
    public static bool HasText(string? value) => !string.IsNullOrWhiteSpace(value);
}
