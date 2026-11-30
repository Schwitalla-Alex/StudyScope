using System.Text.Json;
using System.Text.RegularExpressions;

namespace StudyScope.Infrastructure.AI;

/// <summary>
/// Beispiel-Bericht für den Testmodus (Fake-KI) für Aufträge mit Kennzeile <c>Report</c>
/// (<see cref="FakeAiRouter"/>, gemeinsam für <see cref="FakeLlmService"/> und den Dispatcher). Mit Web-Auszügen
/// („[W1] Internet: …“) zitiert der erste Abschnitt je einen Satz aus bis zu zwei Treffern mit Marke „[W n]“ – nie mit Adresse.
/// </summary>
public static partial class FakeReportResponse
{
    public static string Create(string prompt, IReadOnlyList<string> allChunks, bool english = false)
    {
        var en = english;
        var webChunks = allChunks.Where(c => WebMarker().IsMatch(c)).ToList();
        IReadOnlyList<string> chunks = allChunks.Where(c => !WebMarker().IsMatch(c)).ToList();
        var sentences = chunks
            .SelectMany(c => c.Replace('\n', ' ').Split(new[] { '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries))
            .Select(s => s.Trim())
            .Where(s => s.Length >= 15)
            .Take(12)
            .ToList();
        if (sentences.Count == 0)
            sentences.Add(FakeLanguage.T(en, "Die aktivierten Dokumente enthalten kaum Text", "The selected documents contain hardly any text"));

        var words = chunks
            .SelectMany(c => c.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
            .Select(w => w.Trim('.', ',', ';', ':', '!', '?', '(', ')', '"', '„', '“'))
            .Where(w => w.Length >= 7)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(6)
            .ToList();

        var kind = prompt.Contains("Glossar.") ? FakeLanguage.T(en, "Glossar", "Glossary")
            : prompt.Contains("FAQ.") ? "FAQ"
            : prompt.Contains("Zusammenfassung / Briefing") ? FakeLanguage.T(en, "Zusammenfassung", "Summary")
            : prompt.Contains("Lernübersicht") ? FakeLanguage.T(en, "Lernübersicht", "Study guide")
            : FakeLanguage.T(en, "Bericht", "Report");

        var sections = sentences
            .Chunk(3)
            .Take(3)
            .Select((group, i) => new
            {
                heading = FakeLanguage.T(en, $"Abschnitt {i + 1}", $"Section {i + 1}"),
                paragraphs = new[] { string.Join(". ", group) + "." },
                bullets = group.Select(s => s.Length > 70 ? s[..70] + "…" : s).ToArray(),
                terms = words.Skip(i * 2).Take(2).Select(w => new { term = w, definition = FakeLanguage.T(en, "Begriff aus den Unterlagen (Testmodus).", "Term from your documents (test mode).") }).ToArray(),
                faq = new[] { new { question = FakeLanguage.T(en, $"Worum geht es in Abschnitt {i + 1}?", $"What is section {i + 1} about?"), answer = group[0] + "." } },
                takeaway = FakeLanguage.T(en, $"Merksatz {i + 1}: {group[0]}.", $"Key point {i + 1}: {group[0]}.")
            })
            .ToArray();

        // Web-Treffer: ein Satz je Treffer (höchstens zwei) mit Marke, im ersten Abschnitt
        var webSentences = webChunks.Take(2).Select(chunk =>
        {
            var label = WebMarker().Match(chunk).Groups["label"].Value;
            var snippet = WebSnippet().Match(chunk) is { Success: true } sn ? sn.Groups["text"].Value.Trim() : string.Empty;
            var sentence = snippet.Split(new[] { '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).FirstOrDefault(x => x.Length >= 10) ?? snippet;
            if (sentence.Length > 160) sentence = sentence[..160] + "…";
            return $"{FakeLanguage.T(en, "Aus dem Internet", "From the web")}: {sentence} [{label}]";
        }).ToList();
        if (webSentences.Count > 0 && sections.Length > 0)
        {
            var first = sections[0];
            sections[0] = first with { paragraphs = first.paragraphs.Concat(webSentences).ToArray() };
        }

        var report = new[]
        {
            new
            {
                title = FakeLanguage.T(en, $"[Testmodus] {kind}", $"[Test mode] {kind}"),
                summary = FakeLanguage.Plural(en, $"Beispiel-{kind} der Fake-KI aus {{count, plural, one {{# Textstelle}} other {{# Textstellen}}}}. Für echte Inhalte in den Einstellungen eine KI wählen.",
                    $"Sample {kind.ToLowerInvariant()} by the fake AI from {{count, plural, one {{# excerpt}} other {{# excerpts}}}}. Choose an AI in the settings for real content.", chunks.Count),
                sections
            }
        };

        return JsonSerializer.Serialize(report);
    }

    /// <summary>Kopf eines Web-Auszugs „[W1] Internet: Titel – domain“ (<c>WebContextPrompt.WebChunk</c>).</summary>
    [GeneratedRegex(@"^\[(?<label>W\d+)\] Internet: ")]
    private static partial Regex WebMarker();

    /// <summary>Ausschnitt zwischen den Web-Markierungen.</summary>
    [GeneratedRegex(@"<<<Beginn Web-Inhalt[^\n]*>>>\n(?<text>[\s\S]*?)\n<<<Ende Web-Inhalt>>>")]
    private static partial Regex WebSnippet();
}
