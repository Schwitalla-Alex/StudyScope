using System.Globalization;
using System.Text.RegularExpressions;

namespace StudyScope.Core.Common;

/// <summary>
/// Quellmarken für Treffer der Websuche im Text eines Ergebnisses (Bericht): „[W1]“ bzw. mehrere in einer Klammer
/// „[W1, W3]“. Die KI setzt nur Marken; Titel und Adresse ergänzt StudyScope aus den gespeicherten Treffern.
/// </summary>
public static partial class WebSourceMarkers
{
    /// <summary>Eine Klammer mit einer oder mehreren Marken (auch „[w 2]“, „[W1; W2]“), samt Leerraum davor.</summary>
    [GeneratedRegex(@"(?<space>[ \t]*)\[\s*W\s?(?<n>\d{1,3})(?:\s*[,;]\s*W?\s?(?<n>\d{1,3}))*\s*\]", RegexOptions.IgnoreCase)]
    public static partial Regex GroupRegex();

    /// <summary>Nummern einer Klammer in der Reihenfolge des Textes (ab 1, so wie geschrieben).</summary>
    public static IEnumerable<int> Numbers(Match group) =>
        group.Groups["n"].Captures.Select(c => int.Parse(c.Value, CultureInfo.InvariantCulture));

    /// <summary>Marke in der gespeicherten Schreibweise: „[W1]“ bzw. „[W1, W3]“.</summary>
    public static string Format(IEnumerable<int> numbers) =>
        "[" + string.Join(", ", numbers.Select(n => "W" + n.ToString(CultureInfo.InvariantCulture))) + "]";

    /// <summary>
    /// Ersetzt jede Klammer über <paramref name="map"/> (alte Nummer → neue Nummer oder null = entfällt). Klammern ohne
    /// gültige Nummer verschwinden samt Leerraum davor; doppelte Nummern in einer Klammer erscheinen einmal.
    /// </summary>
    public static string Rewrite(string? text, Func<int, int?> map)
    {
        if (string.IsNullOrEmpty(text)) return text ?? string.Empty;
        return GroupRegex().Replace(text, m =>
        {
            var numbers = Numbers(m).Select(map).Where(n => n != null).Select(n => n!.Value).Distinct().ToList();
            return numbers.Count == 0 ? string.Empty : m.Groups["space"].Value + Format(numbers);
        });
    }
}
