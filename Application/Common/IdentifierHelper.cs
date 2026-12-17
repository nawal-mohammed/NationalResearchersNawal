using System.Text.RegularExpressions;

namespace NationalResearchers.Application.Common;

/// <summary>
/// دوال مساعدة للتحقق من المعرّفات العلمية وتوحيد شكلها (DOI, ORCID, ISBN, ISSN).
/// توحيد الشكل مهم جداً: لو خُزّن DOI مرة بحروف كبيرة ومرة بصغيرة لظهر العمل مكرراً.
/// </summary>
public static class IdentifierHelper
{
    // DOI  يبدأ بـ 10. ثم 4 إلى 9 أرقام ثم / ثم أي نص بلا فراغات
    private static readonly Regex DoiRegex =
        new(@"^10\.\d{4,9}/\S+$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    /// <summary>
    /// يزيل البادئات الشائعة (https://doi.org/ , doi:) ويحوّل الحروف إلى صغيرة.
    /// </summary>
    public static string? NormalizeDoi(string? doi)
    {
        if (string.IsNullOrWhiteSpace(doi)) return null;    /// يعيد نال إذا كانت القيمة فارغة.
        var v = doi.Trim();    ///تزيل الفراغات
        foreach (var prefix in new[] { "https://doi.org/", "http://doi.org/", "https://dx.doi.org/", "http://dx.doi.org/", "doi:" })
        {
            if (v.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                v = v[prefix.Length..];   ///إذا بدأ النص بإحداها نقصها 
                break;
            }
        }
        return v.Trim().ToLowerInvariant();   ///فنوحدها بحروف صغيرة
    }

    public static bool IsValidDoi(string? normalizedDoi) =>
        normalizedDoi is not null && DoiRegex.IsMatch(normalizedDoi); /// ترجع ترو اذا كان DOI بعد التوحيد
                                                                      /// يتطابق Regex

    /// <summary>
    /// ORCID بصيغة 0000-0002-1825-0097. الرقم الأخير هو خانة تحقق (Checksum)
    /// بخوارزمية ISO 7064 MOD 11-2، ونتحقق منها فعلياً وليس الشكل فقط.
    /// </summary>
    public static string? NormalizeOrcid(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return null;
        var v = input.Trim();
        foreach (var prefix in new[] { "https://orcid.org/", "http://orcid.org/", "orcid.org/" })
        {
            if (v.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                v = v[prefix.Length..];
                break;
            }
        }
        v = v.Replace("-", "").Replace(" ", "").ToUpperInvariant();
        if (v.Length != 16) return null;  ///إن لم يكن الطول 16 نرجع نال. وإلا نعيد بناء الصيغة بتقطيعها 4-4-4-
        return $"{v[..4]}-{v.Substring(4, 4)}-{v.Substring(8, 4)}-{v.Substring(12, 4)}";
    }

    public static bool IsValidOrcid(string? input)
    {
        ///لا نكتفي بالشكل بل نتحقق من الخانة الأخيرة (Checksum) 
        ///بخوارزمية ISO 7064 MOD 11-2 
        var n = NormalizeOrcid(input);
        if (n is null) return false;
        var digits = n.Replace("-", "");

        //  نتأكد أن أول 15 خانة أرقام وأن الأخيرة رقم أو X
        for (var i = 0; i < 15; i++)
            if (!char.IsDigit(digits[i])) return false;
        if (!(char.IsDigit(digits[15]) || digits[15] == 'X')) return false;

        // حساب خانة التحقق
        var total = 0;
        for (var i = 0; i < 15; i++)
            total = (total + (digits[i] - '0')) * 2;
        var remainder = total % 11;
        var result = (12 - remainder) % 11;
        var expected = result == 10 ? 'X' : (char)('0' + result);
        return digits[15] == expected;
    }

    /// <summary>ISBN-10 أو ISBN-13 مع التحقق من خانة الفحص.</summary>
    public static bool IsValidIsbn(string? isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn)) return false;
        var s = isbn.Replace("-", "").Replace(" ", "").ToUpperInvariant();

        if (s.Length == 10)
        {
            var sum = 0;
            for (var i = 0; i < 10; i++)
            {
                ///نضرب كل خانة بوزن من 10 نزولاً إلى 1 ويجب أن يقبل المجموع القسمة على 11 والخانة الاخيرة قد تكون
                ///X وتعني عشرة
                int val;
                if (i == 9 && s[i] == 'X') val = 10;
                else if (char.IsDigit(s[i])) val = s[i] - '0';
                else return false;
                sum += val * (10 - i);
            }
            return sum % 11 == 0;
        }

        if (s.Length == 13 && s.All(char.IsDigit))
        {
            ///نضرب الخانات بالتناوب بـ 1 و3 ويجب أن يقبل المجموع القسمة على 10. 
            var sum = 0;
            for (var i = 0; i < 13; i++)
                sum += (s[i] - '0') * (i % 2 == 0 ? 1 : 3);
            return sum % 10 == 0;
        }

        return false;
    }

    /// <summary>ISSN بصيغة 1234-5678 (آخر خانة قد تكون X).</summary>
    public static bool IsValidIssn(string? issn) =>
        !string.IsNullOrWhiteSpace(issn) &&
        Regex.IsMatch(issn.Trim(), @"^\d{4}-\d{3}[\dXx]$");
}
