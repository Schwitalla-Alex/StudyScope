using System.Text.Json;
using System.Text.RegularExpressions;

namespace StudyScope.Infrastructure.AI;

/// <summary>
/// Beispiel-Datentabelle für den Testmodus (Fake-KI) für Aufträge mit Kennzeile <c>DataTable</c>
/// (<see cref="FakeAiRouter"/>, gemeinsam für <see cref="FakeLlmService"/> und den Dispatcher).
/// Übernimmt die Spalten aus dem Prompt und die Quellen aus den Markierungen „[Quelle: …]“ der Textstellen. Web-Auszüge
/// („[W1] Internet: …“, nur vorhanden bei Websuche) ergeben eigene Zeilen mit der Quelle „W1“; die erste Zeile aus den
/// Unterlagen nennt dann zusätzlich „W1“ (Unterlage und Web, getrennt durch „; “). Adressen gibt die Fake-KI nie aus.
/// </summary>
public static partial class FakeDataTableResponse
{
    public static string Create(string prompt, IReadOnlyList<string> chunks, bool english = false)
    {
        var en = english;
        var columns = ColumnLine().Match(prompt) is { Success: true } m && !m.Groups["cols"].Value.StartsWith("Wähle", StringComparison.Ordinal)
            ? m.Groups["cols"].Value.Split('|').Select(c => c.Trim()).Where(c => c.Length > 0).ToList()
            : new List<string>();
        if (columns.Count == 0)
            columns = en ? new List<string> { "Term", "Explanation" } : new List<string> { "Begriff", "Erklärung" };

        // Bereits vorhandene Zeilen („- Eintrag“ unter „…gibt es bereits“) nicht wiederholen
        var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var existingIndex = prompt.IndexOf("gibt es bereits", StringComparison.OrdinalIgnoreCase);
        if (existingIndex >= 0)
        {
            foreach (var line in prompt[existingIndex..].Split('\n').Where(l => l.StartsWith("- ")))
                existing.Add(line[2..].Split(" – ")[0].Trim());
        }

        var webChunks = chunks.Where(c => WebMarker().IsMatch(c)).ToList();
        var documentChunks = chunks.Where(c => !WebMarker().IsMatch(c)).ToList();
        var maxDocumentRows = webChunks.Count > 0 ? 6 : 8;

        var rows = new List<(string[] cells, string source)>();
        var usedWords = new HashSet<string>(existing, StringComparer.OrdinalIgnoreCase);
        foreach (var chunk in documentChunks)
        {
            var source = SourceMarker().Match(chunk) is { Success: true } s ? s.Groups["src"].Value.Trim() : string.Empty;
            var text = SourceMarker().Replace(chunk, string.Empty).Replace('\n', ' ').Trim();

            var sentence = text.Split(new[] { '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .FirstOrDefault(x => x.Length >= 15) ?? text;
            if (sentence.Length > 120) sentence = sentence[..120] + "…";

            var words = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
                .Select(w => w.Trim('.', ',', ';', ':', '!', '?', '(', ')', '"', '„', '“'))
                .Where(w => w.Length >= 6 && char.IsLetter(w[0]))
                .Where(w => usedWords.Add(w))
                .Take(2)
                .ToList();

            foreach (var word in words)
            {
                // Erste Spalte: Stichwort, zweite: Satz aus dem Text, weitere bleiben leer (nichts erfinden)
                var cells = columns.Select((_, i) => i == 0 ? word : i == 1 ? sentence : string.Empty).ToArray();
                rows.Add((cells, source));
                if (rows.Count >= maxDocumentRows) break;
            }

            if (rows.Count >= maxDocumentRows) break;
        }

        // Web-Treffer: je Treffer höchstens eine Zeile (Stichwort aus dem Titel, Satz aus dem Ausschnitt), höchstens zwei
        var webRows = 0;
        foreach (var chunk in webChunks)
        {
            var match = WebMarker().Match(chunk);
            var label = match.Groups["label"].Value;
            var title = match.Groups["title"].Value.Split(" – ")[0].Trim();
            var snippet = WebSnippet().Match(chunk) is { Success: true } sn ? sn.Groups["text"].Value.Trim() : string.Empty;
            var sentence = snippet.Split(new[] { '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).FirstOrDefault(x => x.Length >= 10) ?? snippet;
            if (sentence.Length > 120) sentence = sentence[..120] + "…";
            var word = title.Length > 0 ? title : label;
            if (!usedWords.Add(word)) continue;

            var cells = columns.Select((_, i) => i == 0 ? word : i == 1 ? sentence : string.Empty).ToArray();
            rows.Add((cells, label));
            if (++webRows >= 2) break;
        }

        // Erste Zeile aus den Unterlagen stützt sich zusätzlich auf den ersten Web-Treffer
        if (webRows > 0 && rows.Count > webRows && rows[0].source.Length > 0)
            rows[0] = (rows[0].cells, rows[0].source + "; " + WebMarker().Match(webChunks[0]).Groups["label"].Value);

        var table = new[]
        {
            new
            {
                title = FakeLanguage.T(en, "[Testmodus] Datentabelle", "[Test mode] Data table"),
                columns,
                rows = rows.Select(r => new { r.cells, r.source }).ToList()
            }
        };

        return JsonSerializer.Serialize(table, new JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
    }

    [GeneratedRegex(@"^Spalten[^:\n]*:\s*(?<cols>[^\n]+)$", RegexOptions.Multiline)]
    private static partial Regex ColumnLine();

    [GeneratedRegex(@"\[Quelle:\s*(?<src>[^\]]+)\]")]
    private static partial Regex SourceMarker();

    /// <summary>Kopf eines Web-Auszugs „[W1] Internet: Titel – domain“ (<c>WebContextPrompt.WebChunk</c>).</summary>
    [GeneratedRegex(@"^\[(?<label>W\d+)\] Internet: (?<title>[^\n]*)")]
    private static partial Regex WebMarker();

    /// <summary>Ausschnitt zwischen den Web-Markierungen.</summary>
    [GeneratedRegex(@"<<<Beginn Web-Inhalt[^\n]*>>>\n(?<text>[\s\S]*?)\n<<<Ende Web-Inhalt>>>")]
    private static partial Regex WebSnippet();
}
