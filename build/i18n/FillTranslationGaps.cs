// Build-Aufgabe (RoslynCodeTaskFactory, eingebunden über Directory.Build.targets): Englisch als Rückfall für fehlende Texte.
//
// Für jede Übersetzung <Satz>.<sprache>.resx (neutrale Sprachkennung wie „fr“, nicht „en“) mit einer englischen Datei
// <Satz>.en.resx daneben werden fehlende oder leere Texte aus der englischen Datei ergänzt. Die Quelldatei bleibt
// unverändert; die ergänzte Fassung liegt unter obj/ und ersetzt die Quelle nur für die Satellitenassembly.
// Kette zur Laufzeit damit: gewählte Sprache → Englisch → neutral (Deutsch).
//
// Mehrzahl: In übernommenen englischen Mustern wird in plural-Auswahlen „one“ zu „=1“ – die Pluralregeln der
// Oberflächensprache würden „one“ sonst z. B. im Französischen auch für 0 wählen („0 slide“). selectordinal bleibt.
// MarkFallback (nur Prüfbauten): ergänzte Texte beginnen mit „‹en› “.
#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

public class FillTranslationGaps : Task
{
    [Required] public ITaskItem[] Resources { get; set; } = Array.Empty<ITaskItem>();
    [Required] public string OutputDirectory { get; set; } = string.Empty;
    public bool MarkFallback { get; set; }
    public string ProjectName { get; set; } = string.Empty;

    /// <summary>Ergänzte Fassungen (Metadaten der Quelle übernommen).</summary>
    [Output] public ITaskItem[] Filled { get; set; } = Array.Empty<ITaskItem>();

    /// <summary>Quellen, die durch <see cref="Filled"/> ersetzt werden.</summary>
    [Output] public ITaskItem[] Replaced { get; set; } = Array.Empty<ITaskItem>();

    public const string FallbackMark = "‹en› ";

    public override bool Execute()
    {
        var filled = new List<ITaskItem>();
        var replaced = new List<ITaskItem>();
        var summary = new SortedDictionary<string, (int Filled, int Total)>(StringComparer.Ordinal);

        foreach (var item in Resources)
        {
            var path = item.GetMetadata("FullPath");
            if (!path.EndsWith(".resx", StringComparison.OrdinalIgnoreCase) || !File.Exists(path)) continue;
            var stem = Path.GetFileNameWithoutExtension(path);
            var dot = stem.LastIndexOf('.');
            if (dot <= 0) continue;
            var culture = stem.Substring(dot + 1);
            if (!IsNeutralCultureName(culture) || culture.Equals("en", StringComparison.OrdinalIgnoreCase)) continue;
            var english = Path.Combine(Path.GetDirectoryName(path)!, stem.Substring(0, dot) + ".en.resx");
            if (!File.Exists(english)) continue;

            int count, total;
            XDocument merged;
            try
            {
                merged = Merge(XDocument.Load(path), XDocument.Load(english), MarkFallback, out count, out total);
            }
            catch (Exception ex)
            {
                Log.LogError("StudyScope i18n: {0} konnte nicht ergänzt werden: {1}", path, ex.Message);
                return false;
            }

            var key = culture;
            summary.TryGetValue(key, out var sum);
            summary[key] = (sum.Filled + count, sum.Total + total);
            if (count == 0) continue;

            var target = Path.Combine(OutputDirectory, Path.GetFileName(Path.GetDirectoryName(path)!), Path.GetFileName(path));
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            var text = merged.Declaration + Environment.NewLine + merged.ToString();
            // Nur bei Änderung schreiben, damit der inkrementelle Build die Ressourcen nicht jedes Mal neu erzeugt.
            if (!File.Exists(target) || File.ReadAllText(target, Encoding.UTF8) != text)
                File.WriteAllText(target, text, new UTF8Encoding(false));

            var output = new TaskItem(target);
            item.CopyMetadataTo(output);
            filled.Add(output);
            replaced.Add(item);
        }

        foreach (var entry in summary)
            Log.LogMessage(MessageImportance.High,
                "StudyScope i18n: {0} {1} – {2} von {3} Texten aus Englisch ergänzt",
                ProjectName, entry.Key, entry.Value.Filled, entry.Value.Total);

        Filled = filled.ToArray();
        Replaced = replaced.ToArray();
        return !Log.HasLoggedErrors;
    }

    private static bool IsNeutralCultureName(string name)
    {
        try
        {
            var culture = CultureInfo.GetCultureInfo(name);
            return culture.Name.Length > 0 && culture.IsNeutralCulture;
        }
        catch (CultureNotFoundException)
        {
            return false;
        }
    }

    /// <summary>Übersetzung um fehlende bzw. leere Texte der englischen Datei ergänzen.</summary>
    public static XDocument Merge(XDocument translation, XDocument english, bool mark, out int filled, out int total)
    {
        var result = new XDocument(translation);
        var root = result.Root!;
        var existing = root.Elements("data")
            .Where(d => d.Attribute("type") == null && d.Attribute("mimetype") == null)
            .ToDictionary(d => (string)d.Attribute("name")!, StringComparer.Ordinal);
        filled = 0;
        total = 0;
        foreach (var source in english.Root!.Elements("data").Where(d => d.Attribute("type") == null && d.Attribute("mimetype") == null))
        {
            total++;
            var name = (string)source.Attribute("name")!;
            var value = (string?)source.Element("value") ?? string.Empty;
            if (existing.TryGetValue(name, out var present))
            {
                if (!string.IsNullOrWhiteSpace((string?)present.Element("value"))) continue;
                present.Remove();
            }
            var copy = new XElement(source);
            copy.Elements("comment").Remove();
            copy.SetElementValue("value", (mark ? FallbackMark : string.Empty) + ExactOne(value));
            root.Add(copy);
            filled++;
        }
        return result;
    }

    /// <summary>
    /// Ersetzt in plural-Auswahlen den Selektor „one“ durch „=1“ (genau eins, unabhängig von den Regeln der Sprache).
    /// Kleiner ICU-Leser: Apostroph-Maskierung wie MessageFormat ('{…}', ''), verschachtelte Auswahlen.
    /// </summary>
    public static string ExactOne(string pattern)
    {
        if (pattern.IndexOf("plural", StringComparison.Ordinal) < 0) return pattern;
        var replace = new List<int>();
        var pos = 0;
        try
        {
            ReadMessage(pattern, ref pos, false, replace);
        }
        catch (FormatException)
        {
            return pattern;  // Ungültiges Muster unverändert lassen – die Ressourcentests melden es.
        }
        var sb = new StringBuilder(pattern);
        for (var i = replace.Count - 1; i >= 0; i--)
            sb.Remove(replace[i], 3).Insert(replace[i], "=1");
        return sb.ToString();
    }

    private static void ReadMessage(string s, ref int i, bool nested, List<int> replace)
    {
        while (i < s.Length)
        {
            var c = s[i];
            if (c == '\'')
            {
                if (i + 1 < s.Length && s[i + 1] == '\'') { i += 2; continue; }
                if (i + 1 < s.Length && (s[i + 1] == '{' || s[i + 1] == '}' || s[i + 1] == '#'))
                {
                    var end = s.IndexOf('\'', i + 1);
                    i = end < 0 ? s.Length : end + 1;
                    continue;
                }
                i++;
                continue;
            }
            if (c == '{') { i++; ReadArgument(s, ref i, replace); continue; }
            if (c == '}')
            {
                if (!nested) throw new FormatException("unerwartete }");
                return;  // Ende der Teilnachricht; der Aufrufer überspringt die Klammer
            }
            i++;
        }
        if (nested) throw new FormatException("offene {");
    }

    private static void ReadArgument(string s, ref int i, List<int> replace)
    {
        ReadToken(s, ref i, out _);
        SkipSpace(s, ref i);
        if (i < s.Length && s[i] == '}') { i++; return; }
        Expect(s, ref i, ',');
        ReadToken(s, ref i, out var type);
        SkipSpace(s, ref i);
        if (type != "plural" && type != "select" && type != "selectordinal")
        {
            // Andere Arten (number, date …): bis zur passenden Klammer überspringen
            var depth = 1;
            while (i < s.Length && depth > 0)
            {
                if (s[i] == '{') depth++;
                else if (s[i] == '}') depth--;
                i++;
            }
            if (depth > 0) throw new FormatException("offene {");
            return;
        }
        Expect(s, ref i, ',');
        while (true)
        {
            SkipSpace(s, ref i);
            if (i >= s.Length) throw new FormatException("offene {");
            if (s[i] == '}') { i++; return; }
            var start = i;
            ReadToken(s, ref i, out var selector);
            if (selector.StartsWith("offset:", StringComparison.Ordinal)) continue;
            if (selector.Length == 0) throw new FormatException("Auswahl ohne Namen");
            if (type == "plural" && selector == "one") replace.Add(start);
            SkipSpace(s, ref i);
            Expect(s, ref i, '{');
            ReadMessage(s, ref i, true, replace);
            Expect(s, ref i, '}');
        }
    }

    private static void ReadToken(string s, ref int i, out string token)
    {
        SkipSpace(s, ref i);
        var start = i;
        while (i < s.Length && !char.IsWhiteSpace(s[i]) && s[i] != ',' && s[i] != '{' && s[i] != '}') i++;
        token = s.Substring(start, i - start);
    }

    private static void SkipSpace(string s, ref int i)
    {
        while (i < s.Length && char.IsWhiteSpace(s[i])) i++;
    }

    private static void Expect(string s, ref int i, char c)
    {
        SkipSpace(s, ref i);
        if (i >= s.Length || s[i] != c) throw new FormatException($"„{c}“ erwartet");
        i++;
    }
}
