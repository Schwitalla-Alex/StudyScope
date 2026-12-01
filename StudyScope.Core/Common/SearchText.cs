using System.Text;

namespace StudyScope.Core.Common;

/// <summary>
/// Vereinheitlicht Text für die Stichwortsuche (Chat, Auswahl der Textstellen, Spracherkennung): kleingeschrieben und
/// im Arabischen ohne Vokalzeichen (Taschkil) und Dehnungsstrich (Tatweel), Alef-Formen (أ إ آ ٱ) als ا und ى als ي.
/// So findet „الخلية“ auch „الْخَلِيَّةُ“; Vokalzeichen zerlegen Wörter sonst an der Grenze „kein Buchstabe“.
/// Vorsilben (ال, و) werden bewusst nicht abgeschnitten – der Abgleich über Teilzeichenfolgen findet sie ohnehin.
/// Andere Schriften bleiben bis auf die Kleinschreibung unverändert.
/// </summary>
public static class SearchText
{
    public static string Fold(string? text)
    {
        if (string.IsNullOrEmpty(text)) return string.Empty;
        var lower = text.ToLowerInvariant();
        if (!ContainsArabic(lower)) return lower;

        var sb = new StringBuilder(lower.Length);
        foreach (var c in lower)
        {
            if (IsArabicMark(c)) continue;
            sb.Append(c switch
            {
                'أ' or 'إ' or 'آ' or 'ٱ' => 'ا',
                'ى' => 'ي',
                _ => c
            });
        }
        return sb.ToString();
    }

    /// <summary>Vokalzeichen, Koranzeichen und Tatweel (keine eigenen Buchstaben).</summary>
    private static bool IsArabicMark(char c) =>
        c is >= 'ً' and <= 'ٟ' or 'ٰ' or 'ـ' or >= 'ۖ' and <= 'ۭ' or >= 'ؐ' and <= 'ؚ';

    private static bool ContainsArabic(string text)
    {
        foreach (var c in text)
            if (c is >= '؀' and <= 'ۿ') return true;
        return false;
    }
}
