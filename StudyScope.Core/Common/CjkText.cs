using System.Text;

namespace StudyScope.Core.Common;

/// <summary>
/// Text ohne Leerzeichen zwischen Wörtern (Chinesisch, Japanisch). Grundlage für Abschnitte, Suche, Spracherkennung,
/// Dauer-Schätzungen und Zeilenumbruch:
/// <list type="bullet">
/// <item>Han-Zeichen, Hiragana und Katakana zählen als „CJK-Zeichen“ (Hangul nicht – Koreanisch trennt Wörter mit Leerzeichen).</item>
/// <item>Sprecheinheiten: ein CJK-Zeichen = ½ Wort (≈ 270 Zeichen je Minute bei 135 Wörtern je Minute), sonst Wörter an Leerraum.</item>
/// <item>Suche: zusammenhängende CJK-Folgen werden in Zeichenpaare zerlegt (ohne Wörterbuch, keine Zusatzbibliothek).</item>
/// <item>Umbruch: zwischen beliebigen CJK-Zeichen, aber nach den Grundregeln von Kinsoku nicht vor schließenden
/// Satzzeichen/Klammern und nicht nach öffnenden Klammern.</item>
/// </list>
/// </summary>
public static class CjkText
{
    /// <summary>Gewicht eines CJK-Zeichens in Wörtern (Sprechdauer, Abschnittsgröße).</summary>
    public const double WordsPerCharacter = 0.5;

    public static bool IsHan(int cp) =>
        cp is >= 0x4E00 and <= 0x9FFF or >= 0x3400 and <= 0x4DBF or >= 0xF900 and <= 0xFAFF
            or >= 0x20000 and <= 0x2FA1F or 0x3005 or 0x3007;

    public static bool IsKana(int cp) =>
        cp is >= 0x3040 and <= 0x309F or >= 0x30A0 and <= 0x30FF or >= 0x31F0 and <= 0x31FF or >= 0xFF66 and <= 0xFF9F;

    public static bool IsHiragana(int cp) => cp is >= 0x3040 and <= 0x309F;

    /// <summary>Buchstabe einer Schrift ohne Wortzwischenräume (Han, Kana).</summary>
    public static bool IsCjk(int cp) => IsHan(cp) || IsKana(cp);

    public static bool IsCjk(char c) => IsCjk((int)c) || char.IsSurrogate(c);

    public static bool ContainsCjk(string? text)
    {
        if (string.IsNullOrEmpty(text)) return false;
        foreach (var rune in text.EnumerateRunes())
            if (IsCjk(rune.Value)) return true;
        return false;
    }

    /// <summary>
    /// Sprecheinheiten in „Wörtern“: Wörter an Leerraum; CJK-Zeichen zählen je ½, auch wenn sie ohne Leerzeichen an
    /// lateinischen Wörtern hängen („DNA是…“ = 1 Wort + Zeichen). Gerundet, mindestens 1 bei nicht leerem Text.
    /// </summary>
    public static int SpeechUnits(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return 0;
        double units = 0;
        foreach (var token in text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
        {
            var cjk = 0;
            var other = false;
            foreach (var rune in token.EnumerateRunes())
            {
                if (IsCjk(rune.Value)) cjk++;
                else if (Rune.IsLetterOrDigit(rune)) other = true;
            }
            units += cjk * WordsPerCharacter + (other || cjk == 0 ? 1 : 0);
        }
        return Math.Max(1, (int)Math.Round(units, MidpointRounding.AwayFromZero));
    }

    /// <summary>
    /// Suchbegriffe aus einem (kleingeschriebenen) Text-Stück: CJK-Folgen als Zeichenpaare (ein einzelnes Zeichen bleibt
    /// einzeln), alles andere unverändert als ein Begriff. Japanische Paare nur aus Hiragana (Partikeln, Endungen) entfallen.
    /// </summary>
    public static IEnumerable<string> SearchTerms(string token)
    {
        if (!ContainsCjk(token))
        {
            yield return token;
            yield break;
        }

        var runes = token.EnumerateRunes().ToList();
        var other = new StringBuilder();
        for (var i = 0; i < runes.Count;)
        {
            if (!IsCjk(runes[i].Value))
            {
                other.Append(runes[i].ToString());
                i++;
                continue;
            }
            if (other.Length > 0) { yield return other.ToString(); other.Clear(); }
            var j = i;
            while (j < runes.Count && IsCjk(runes[j].Value)) j++;
            if (j - i == 1)
            {
                yield return runes[i].ToString();
            }
            else
            {
                for (var k = i; k + 1 < j; k++)
                {
                    if (IsHiragana(runes[k].Value) && IsHiragana(runes[k + 1].Value)) continue;
                    yield return runes[k].ToString() + runes[k + 1].ToString();
                }
            }
            i = j;
        }
        if (other.Length > 0) yield return other.ToString();
    }

    /// <summary>
    /// Breite in „Zeichen“ für grobe Schätzungen (Mindmap-Knoten, PowerPoint-Schriftgröße): CJK-Zeichen sind etwa doppelt
    /// so breit wie ein durchschnittlicher lateinischer Buchstabe (<paramref name="cjkWidth"/> je Schrift).
    /// </summary>
    public static double WidthUnits(string? text, double cjkWidth)
    {
        if (string.IsNullOrEmpty(text)) return 0;
        double units = 0;
        foreach (var rune in text.EnumerateRunes())
            units += IsCjk(rune.Value) ? cjkWidth : 1;
        return units;
    }

    /// <summary>Zeichen, vor denen nicht umbrochen werden darf (schließende Satzzeichen, Klammern, Dehnungsstrich, kleine Kana).</summary>
    public const string NoBreakBefore = "、。，．・：；？！）〕］｝〉》」』】〙〗〟’”ー…‥〜々ゝゞヽヾぁぃぅぇぉっゃゅょゎァィゥェォッャュョヮヵヶ,.:;?!)]}%";

    /// <summary>Zeichen, nach denen nicht umbrochen werden darf (öffnende Klammern und Anführungszeichen).</summary>
    public const string NoBreakAfter = "（〔［｛〈《「『【〘〖〝‘“([{";

    /// <summary>
    /// Zerlegt Text in umbrechbare Stücke: lateinische Wörter mit Leerzeichen bleiben zusammen (Stück endet nach dem
    /// Leerzeichen), CJK-Zeichen sind je ein Stück. Kinsoku: Zeichen aus <see cref="NoBreakBefore"/> hängen am vorigen,
    /// Stücke nach <see cref="NoBreakAfter"/> am folgenden Stück. Zusammengesetzt ergeben die Stücke den Text.
    /// </summary>
    public static List<string> BreakablePieces(string text)
    {
        var pieces = new List<string>();
        if (string.IsNullOrEmpty(text)) return pieces;
        var current = new StringBuilder();
        var glueNext = false;
        foreach (var element in TextElements(text))
        {
            var first = char.ConvertToUtf32(element, 0);
            var isCjk = IsCjk(first);
            // Leerzeichen hängen immer am vorigen Stück (Umbruch erst danach)
            var noBreakBefore = NoBreakBefore.Contains(element, StringComparison.Ordinal) || element == " ";
            var startsNew = current.Length > 0 && !glueNext && !noBreakBefore
                            && (isCjk || IsCjk(char.ConvertToUtf32(current.ToString(), PreviousElementStart(current.ToString())))
                                || current[^1] == ' ');
            if (startsNew)
            {
                pieces.Add(current.ToString());
                current.Clear();
            }
            current.Append(element);
            glueNext = NoBreakAfter.Contains(element, StringComparison.Ordinal);
        }
        if (current.Length > 0) pieces.Add(current.ToString());
        return pieces;
    }

    private static IEnumerable<string> TextElements(string text)
    {
        var e = System.Globalization.StringInfo.GetTextElementEnumerator(text);
        while (e.MoveNext()) yield return (string)e.Current;
    }

    private static int PreviousElementStart(string s)
    {
        var index = s.Length - 1;
        if (index > 0 && char.IsLowSurrogate(s[index]) && char.IsHighSurrogate(s[index - 1])) index--;
        return index;
    }
}
