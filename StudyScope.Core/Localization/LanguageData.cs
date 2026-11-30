using System.Reflection;

namespace StudyScope.Core.Localization;

/// <summary>
/// Sprachabhängige Daten als Dateien statt im Code: <c>StudyScope.Core/Languages/&lt;sprache&gt;/&lt;datei&gt;</c>
/// (z. B. <c>de/stopwords.txt</c>), eingebettet in die Assembly. Eine neue Sprache bekommt einen eigenen Ordner;
/// eine Codeänderung ist nicht nötig. Textdateien: eine Angabe je Zeile, Zeilen mit <c>#</c> sind Kommentare.
/// </summary>
public static class LanguageData
{
    private const string Prefix = "StudyScope.Core.Languages.";
    private static readonly Assembly Assembly = typeof(LanguageData).Assembly;

    /// <summary>Sprachen, für die es die Datei gibt, z. B. <c>Languages("stopwords.txt")</c> → de, en.</summary>
    public static IReadOnlyList<string> Languages(string fileName) =>
        Assembly.GetManifestResourceNames()
            .Where(n => n.StartsWith(Prefix, StringComparison.Ordinal) && n.EndsWith("." + fileName, StringComparison.OrdinalIgnoreCase))
            .Select(n => n[Prefix.Length..^(fileName.Length + 1)])
            .Where(lang => lang.Length > 0 && !lang.Contains('.'))
            .OrderBy(lang => lang, StringComparer.Ordinal)
            .ToList();

    /// <summary>Zeilen der Datei einer Sprache ohne Leerzeilen und Kommentare; leer, wenn es die Datei nicht gibt.</summary>
    public static IReadOnlyList<string> ReadLines(string language, string fileName)
    {
        using var stream = Assembly.GetManifestResourceStream(Prefix + language + "." + fileName);
        if (stream == null)
            return Array.Empty<string>();
        using var reader = new StreamReader(stream);
        var lines = new List<string>();
        while (reader.ReadLine() is { } line)
        {
            var trimmed = line.Trim();
            if (trimmed.Length > 0 && !trimmed.StartsWith('#'))
                lines.Add(trimmed);
        }
        return lines;
    }

    /// <summary>Datei mit Angaben je Sprache (<c>language.txt</c>): deutscher Name für die Prompt-Zeile u. a.</summary>
    public const string InfoFileName = "language.txt";

    /// <summary>
    /// Wert einer Angabe „Schlüssel = Wert“ aus <c>language.txt</c> der Sprache (z. B. <c>Info("fr", "german")</c> →
    /// „Französisch“), null ohne Datei oder Eintrag. Schlüssel ohne Groß-/Kleinschreibung.
    /// </summary>
    public static string? Info(string language, string key)
    {
        foreach (var line in ReadLines(language, InfoFileName))
        {
            var eq = line.IndexOf('=');
            if (eq <= 0) continue;
            if (string.Equals(line[..eq].Trim(), key, StringComparison.OrdinalIgnoreCase))
                return line[(eq + 1)..].Trim() is { Length: > 0 } value ? value : null;
        }
        return null;
    }
}
