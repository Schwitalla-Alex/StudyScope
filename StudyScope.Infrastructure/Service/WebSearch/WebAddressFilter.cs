using System.Text.RegularExpressions;
using StudyScope.Core.Models;

namespace StudyScope.Infrastructure.Services;

/// <summary>
/// Webadressen in KI-Texten bei Ergebnissen mit Websuche (Datentabelle, Bericht): Adressen bleiben nur stehen, wenn sie
/// tatsächlich vorliegen – in den an die KI gegebenen Auszügen der Unterlagen oder unter den Treffern. Eine von der KI
/// erfundene Adresse erscheint so weder in der Ansicht noch in einem Export.
/// </summary>
public static partial class WebAddressFilter
{
    /// <summary>Adressen aus den Auszügen der Unterlagen und die Adressen der Treffer (Schlüssel über <see cref="AddressKey"/>).</summary>
    public static IReadOnlySet<string> KnownAddresses(IEnumerable<string>? documentTexts, IReadOnlyList<WebSearchResult> webResults)
    {
        var known = new HashSet<string>(StringComparer.Ordinal);
        foreach (var text in documentTexts ?? Enumerable.Empty<string>())
            foreach (Match m in WebAddressRegex().Matches(text ?? string.Empty))
                known.Add(AddressKey(m.Value));
        foreach (var result in webResults)
            if (!string.IsNullOrWhiteSpace(result.Url))
                known.Add(AddressKey(result.Url));
        return known;
    }

    /// <summary>
    /// Vergleichsschlüssel einer Adresse: ohne Satzzeichen am Ende, „www.…“ wie „http://www.…“, danach wie
    /// <see cref="WebSearchHttp.DuplicateKey"/> (Host ohne Groß-/Kleinschreibung, http/https gleich, ohne Fragment und „/“ am Ende).
    /// </summary>
    public static string AddressKey(string address)
    {
        var trimmed = address.Trim().TrimEnd('.', ',', ';', ':', '!', '?', '\'', '"');
        var absolute = trimmed.StartsWith("www.", StringComparison.OrdinalIgnoreCase) ? "http://" + trimmed : trimmed;
        return Uri.TryCreate(absolute, UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https"
            ? WebSearchHttp.DuplicateKey(uri)
            : trimmed.ToLowerInvariant();
    }

    /// <summary>Entfernt alle Webadressen (http/https bzw. „www.…“) aus einem KI-Text.</summary>
    public static string RemoveAll(string? text) => Remove(text, null);

    /// <summary>Entfernt Webadressen aus einem KI-Text, außer denen in <paramref name="keep"/> (Schlüssel über <see cref="AddressKey"/>).</summary>
    public static string Remove(string? text, IReadOnlySet<string>? keep)
    {
        if (string.IsNullOrEmpty(text)) return string.Empty;
        var cleaned = WebAddressRegex().Replace(text, m => keep != null && keep.Contains(AddressKey(m.Value)) ? m.Value : string.Empty);
        if (cleaned.Length == text.Length) return text;
        return MultiSpaceRegex().Replace(cleaned, " ").Replace(" ,", ",").Replace(" .", ".").Replace("()", string.Empty).Replace("[]", string.Empty).Trim();
    }

    [GeneratedRegex(@"(https?://|www\.)[^\s<>""\]\)]+", RegexOptions.IgnoreCase)]
    private static partial Regex WebAddressRegex();

    [GeneratedRegex(@"[ \t]{2,}")]
    private static partial Regex MultiSpaceRegex();
}
