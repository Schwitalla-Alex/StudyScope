using System.Text;
using Topten.RichTextKit;
using Topten.RichTextKit.Utils;

namespace StudyScope.Infrastructure.Services;

/// <summary>Abschnitt einer Zeile mit einheitlicher Richtung: Lage im Text (UTF-16) und Bidi-Ebene (ungerade = rechts nach links).</summary>
public sealed record BidiRun(int Start, int Length, int Level)
{
    public bool RightToLeft => (Level & 1) == 1;
}

/// <summary>
/// Reihenfolge gemischter Texte (Arabisch mit lateinischen Begriffen, Zahlen, Klammern) für das Zeichnen im MP4-Export.
/// Ebenen nach dem Unicode-Bidi-Algorithmus (UAX #9, Kern aus RichTextKit, Apache-2.0, ThirdParty/RichTextKit), danach
/// Regel L1 (Leerraum am Zeilenende auf die Absatzebene) und L2 (Abschnitte ab der höchsten Ebene umkehren).
/// Die Zeile ist bereits umbrochen (Umbruch in logischer Reihenfolge, Ordnen je Zeile – wie der Browser).
/// Gespiegelte Zeichen („(“ ↔ „)“) spiegelt HarfBuzz beim Shaping der rechts-nach-links-Abschnitte selbst.
/// </summary>
public static class BidiText
{
    /// <summary>Abschnitte in Anzeigereihenfolge (von links nach rechts). Leerer Text → keine Abschnitte.</summary>
    public static IReadOnlyList<BidiRun> VisualRuns(string text, bool rightToLeft)
    {
        var levels = Levels(text, rightToLeft);
        var runs = new List<BidiRun>();
        for (var i = 0; i < levels.Length;)
        {
            var j = i;
            while (j < levels.Length && levels[j] == levels[i]) j++;
            runs.Add(new BidiRun(i, j - i, levels[i]));
            i = j;
        }
        return Reorder(runs);
    }

    /// <summary>Text in Anzeigereihenfolge als Zeichenfolge, rechts-nach-links-Abschnitte zeichenweise umgekehrt (für Tests).</summary>
    public static string VisualString(string text, bool rightToLeft)
    {
        var sb = new StringBuilder(text.Length);
        foreach (var run in VisualRuns(text, rightToLeft))
        {
            var part = text.Substring(run.Start, run.Length);
            if (!run.RightToLeft) { sb.Append(part); continue; }
            var elements = new List<string>();
            var e = System.Globalization.StringInfo.GetTextElementEnumerator(part);
            while (e.MoveNext()) elements.Add((string)e.Current);
            for (var k = elements.Count - 1; k >= 0; k--) sb.Append(elements[k]);
        }
        return sb.ToString();
    }

    /// <summary>Bidi-Ebene je UTF-16-Zeichen (Ersatzpaare erhalten die Ebene ihres Codepunkts).</summary>
    public static sbyte[] Levels(string text, bool rightToLeft)
    {
        text ??= string.Empty;
        var codePoints = new List<int>(text.Length);
        var starts = new List<int>(text.Length);
        for (var i = 0; i < text.Length; i += char.IsSurrogatePair(text, i) ? 2 : 1)
        {
            starts.Add(i);
            codePoints.Add(char.IsSurrogatePair(text, i) ? char.ConvertToUtf32(text, i) : text[i]);
        }

        var result = new sbyte[text.Length];
        if (codePoints.Count == 0) return result;

        var paragraph = (sbyte)(rightToLeft ? 1 : 0);
        var data = new BidiData();
        data.Init(new Slice<int>(codePoints.ToArray()), paragraph);
        var bidi = new Bidi();
        bidi.Process(data);
        var resolved = bidi.ResolvedLevels;

        // L1: Leerraum (und Trenner) am Zeilenende gehört zur Absatzebene
        var cpLevels = new sbyte[codePoints.Count];
        for (var k = 0; k < cpLevels.Length; k++) cpLevels[k] = resolved[k];
        for (var k = cpLevels.Length - 1; k >= 0 && IsTrailingWhitespace(codePoints[k]); k--)
            cpLevels[k] = paragraph;

        for (var k = 0; k < codePoints.Count; k++)
        {
            var end = k + 1 < starts.Count ? starts[k + 1] : text.Length;
            for (var u = starts[k]; u < end; u++) result[u] = cpLevels[k];
        }
        return result;
    }

    private static bool IsTrailingWhitespace(int codePoint)
    {
        var dir = UnicodeClasses.Directionality(codePoint);
        return dir is Directionality.WS or Directionality.S or Directionality.B
            or Directionality.FSI or Directionality.LRI or Directionality.RLI or Directionality.PDI;
    }

    /// <summary>L2: von der höchsten bis zur niedrigsten ungeraden Ebene jede zusammenhängende Folge umkehren.</summary>
    private static IReadOnlyList<BidiRun> Reorder(List<BidiRun> runs)
    {
        if (runs.Count == 0) return runs;
        var highest = runs.Max(r => r.Level);
        var lowestOdd = runs.Where(r => (r.Level & 1) == 1).Select(r => r.Level).DefaultIfEmpty(highest + 1).Min();
        for (var level = highest; level >= lowestOdd; level--)
        {
            for (var i = 0; i < runs.Count;)
            {
                if (runs[i].Level < level) { i++; continue; }
                var j = i;
                while (j < runs.Count && runs[j].Level >= level) j++;
                runs.Reverse(i, j - i);
                i = j;
            }
        }
        return runs;
    }
}
