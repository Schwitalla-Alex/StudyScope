using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace StudyScope.Tests.Localization;

/// <summary>
/// Wächter für rechts-nach-links-Sprachen: Stehen in einem Text mehrere lateinische Wortgruppen nur durch neutrale
/// Trenner getrennt („بطاقة / Google Pay / Apple Pay“, „PowerPoint (.pptx)“), fasst der Bidi-Algorithmus sie zu
/// einem Links-nach-rechts-Block zusammen – beim Zeilenumbruch landen Schrägstriche und Klammern dann an falscher
/// Stelle (fiel am 04.12.2026 im Spendendialog auf: „Google Pay / / بطاقة“). Jede Gruppe steht deshalb einzeln
/// in einer LTR-Isolierung U+2066 … U+2069 (wie <c>OfflineVoiceAttribution.Ltr</c>); ein Name, der als Ganzes
/// zusammengehört (Eintrag im Schlüsselbund), darf auch als Ganzes isoliert sein.
/// Eine Wortgruppe = lateinische Wörter, nur durch Leerzeichen getrennt; eine Zeichenfolge ohne Leerzeichen
/// (Adresse, Pfad, „MP4/MP3“, „Ubuntu/Debian“) ist ein Wort. Trenner: „ / “, Komma (auch „،“), „;“, „–“, „—“
/// und Klammern. HTML-Tags und ICU-Syntax zählen nicht als Text.
/// </summary>
public class RtlIsolationTests
{
    private const char Lri = '\u2066';
    private const char Pdi = '\u2069';
    private const char Mask = '\u05D0'; // starkes RTL-Zeichen: trennt wie arabischer Text

    private const string Letter = @"A-Za-z\u00C0-\u00D6\u00D8-\u00F6\u00F8-\u024F"; // ohne × und ÷
    private static readonly string Token = $@"(?:[./]?[{Letter}0-9][{Letter}0-9./:_+#\-~?=&%]*|\+)";
    private static readonly string Space = @"[ \u00A0]+";
    private static readonly string Chunk = $"{Token}(?:{Space}{Token})*";
    private static readonly string Separator = @"[ \u00A0]*(?:[/,\u060C;\u2013\u2014()][ \u00A0]*)+";

    private static readonly Regex Candidate = new(
        $@"(?<![{Letter}0-9./]){Chunk}(?:{Separator}{Chunk})+", RegexOptions.CultureInvariant);
    private static readonly Regex ChunkRegex = new($@"(?<![{Letter}0-9./]){Chunk}", RegexOptions.CultureInvariant);
    private static readonly Regex HasLetter = new($"[{Letter}]", RegexOptions.CultureInvariant);
    private static readonly Regex HasRtlLetter = new(@"[\u0590-\u08FF]", RegexOptions.CultureInvariant);

    private static readonly Regex[] Structure =
    [
        new(@"<[^>]*>"),                                                    // HTML-Tags
        new($"{Lri}[^{Pdi}]*{Pdi}"),                                        // bereits isoliert
        new(@"'[{}#][^']*'"),                                               // ICU: wörtliche Klammern
        new(@"\{\s*\w+\s*,\s*(?:plural|select|selectordinal)\s*,(?:\s*offset:\d+)?"), // ICU: Kopf
        new(@"\{\s*\w+\s*(?:,\s*\w+\s*(?:,[^{}]*)?)?\}"),                  // ICU: einfacher Platzhalter
        new(@"(?:=\d+|\w+)\s*\{"),                                          // ICU: Auswahlschlüssel
        new(@"\}"),
    ];

    /// <summary>Lateinische Wortgruppen, die zusammenfließen würden (je Fundstelle die Gruppen).</summary>
    public static List<string[]> FindUnisolatedRuns(string value)
    {
        var result = new List<string[]>();
        if (!HasRtlLetter.IsMatch(value)) return result;
        var masked = value;
        foreach (var r in Structure)
            masked = r.Replace(masked, m => new string(Mask, m.Length));
        foreach (Match m in Candidate.Matches(masked))
        {
            var chunks = ChunkRegex.Matches(m.Value).Select(c => c.Value).Where(c => HasLetter.IsMatch(c)).ToArray();
            if (chunks.Length >= 2) result.Add(chunks);
        }
        return result;
    }

    private static IEnumerable<string> RtlResxFiles()
    {
        var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "StudyScope.slnx"))) dir = dir.Parent;
        Assert.That(dir, Is.Not.Null, "Repository-Wurzel (StudyScope.slnx) nicht gefunden");
        foreach (var file in Directory.EnumerateFiles(dir!.FullName, "*.resx", SearchOption.AllDirectories))
        {
            var parts = file.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            if (parts.Contains("obj") || parts.Contains("bin")) continue;
            var name = Path.GetFileNameWithoutExtension(file);
            var dot = name.LastIndexOf('.');
            if (dot < 0) continue;
            CultureInfo culture;
            try { culture = CultureInfo.GetCultureInfo(name[(dot + 1)..]); }
            catch (CultureNotFoundException) { continue; }
            if (culture.TextInfo.IsRightToLeft) yield return file;
        }
    }

    [Test]
    public void RtlTexts_IsolateEveryLatinRun()
    {
        var files = RtlResxFiles().ToList();
        Assert.That(files, Is.Not.Empty, "Keine RTL-Ressourcen gefunden (Arabisch fehlt?)");
        var problems = new List<string>();
        foreach (var file in files)
        {
            foreach (var data in XDocument.Load(file).Root!.Elements("data"))
            {
                var value = data.Element("value")?.Value;
                if (string.IsNullOrEmpty(value)) continue;
                foreach (var run in FindUnisolatedRuns(value))
                    problems.Add($"{Path.GetFileName(file)} › {data.Attribute("name")?.Value}: " +
                                 string.Join(" | ", run.Select(r => $"„{r}“")));
            }
        }
        Assert.That(problems, Is.Empty,
            "Lateinische Wortgruppen einzeln mit U+2066 … U+2069 isolieren:\n" + string.Join("\n", problems));
    }

    [TestCase("بطاقة / Google Pay / Apple Pay", 1)]
    [TestCase("حفظ كملف PowerPoint (.pptx) – مع ملاحظات", 1)]
    [TestCase("باستخدام Ctrl\u00A0+\u00A0Plus / Ctrl\u00A0+\u00A0Minus", 1)]
    [TestCase("بطاقة / \u2066Google Pay\u2069 / \u2066Apple Pay\u2069", 0)]
    [TestCase("مثل: https://api.groq.com/openai/v1", 0)]          // Adresse = ein Wort
    [TestCase("يتحقق من MP4/MP3 – دون حفظ", 0)]                    // ohne Leerzeichen = ein Wort
    [TestCase("Windows وLinux", 0)]                                 // arabischer Buchstabe trennt
    [TestCase("{count, plural, one {# PDF} other {# ملفات PDF}}", 0)] // ICU-Schlüssel sind kein Text
    [TestCase("<code>{command}</code>، وFedora: <code>sudo dnf</code>", 0)]
    [TestCase("Google Pay / Apple Pay", 0)]                         // ohne RTL-Text kein Problem
    public void Detection_FindsOnlyRealMixtures(string value, int expected) =>
        Assert.That(FindUnisolatedRuns(value), Has.Count.EqualTo(expected));
}
