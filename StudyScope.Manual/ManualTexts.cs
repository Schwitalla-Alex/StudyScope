using System.Xml.Linq;

namespace StudyScope.Manual;

/// <summary>Fehler in der Anleitung (unbekannter Schlüssel, fehlendes Bild, toter Verweis) – bricht den Build ab.</summary>
public sealed class ManualException(string message) : Exception(message);

/// <summary>
/// Texte der Oberfläche direkt aus den <c>.resx</c>-Dateien, mit derselben Kette wie die App:
/// gewählte Sprache → Englisch → neutral (Deutsch). So heißt ein Knopf in der Anleitung immer wie in der App.
/// </summary>
public sealed class ManualTexts
{
    private static readonly string[] SetPaths =
    [
        "StudyScope.UI/Resources/UiStrings", "StudyScope.ViewModels/Resources/VmStrings",
        "StudyScope.Core/Resources/CoreStrings", "StudyScope.Infrastructure/Resources/InfraStrings",
        "StudyScope.Infrastructure/Resources/ExportStrings",
        "StudyScope.Setup.Core/Resources/SetupCoreStrings", "StudyScope.Setup/Resources/SetupStrings",
    ];

    private readonly string _root;
    private readonly Dictionary<string, Dictionary<string, string>> _files = new(StringComparer.Ordinal);

    public ManualTexts(string repositoryRoot)
    {
        _root = repositoryRoot;
        var directory = Path.Combine(repositoryRoot, "StudyScope.ViewModels", "Resources");
        Languages = Directory.EnumerateFiles(directory, "VmStrings.*.resx")
            .Select(f => Path.GetFileNameWithoutExtension(f)["VmStrings.".Length..])
            .Append("de").Order(StringComparer.Ordinal).ToList();
    }

    /// <summary>Alle Sprachen der Oberfläche („de“, „en“, „fr“, …).</summary>
    public IReadOnlyList<string> Languages { get; }

    /// <summary>
    /// Text zu <paramref name="key"/> („Chat_Send“ oder eindeutig „VmStrings:Chat_Send“). Unbekannter Schlüssel oder ein
    /// Schlüssel, der in zwei Sätzen Verschiedenes bedeutet, ist ein Fehler.
    /// </summary>
    public string Get(string key, string language)
    {
        string? setName = null;
        var name = key;
        if (key.IndexOf(':') is var colon and > 0) (setName, name) = (key[..colon], key[(colon + 1)..]);

        var hits = SetPaths
            .Where(p => setName is null || p.EndsWith("/" + setName, StringComparison.Ordinal))
            .Where(p => Load(p + ".resx").ContainsKey(name)).ToList();
        if (hits.Count == 0) throw new ManualException($"Unbekannter Schlüssel '{key}'.");
        if (hits.Select(p => Load(p + ".resx")[name]).Distinct().Count() > 1)
            throw new ManualException($"Schlüssel '{key}' ist mehrdeutig – mit Satz angeben, z. B. '{Path.GetFileName(hits[0])}:{name}'.");

        var path = hits[0];
        foreach (var candidate in language == "de" ? new[] { path + ".resx" } : [$"{path}.{language}.resx", path + ".en.resx", path + ".resx"])
            if (Load(candidate).TryGetValue(name, out var value) && value.Length > 0) return value;
        throw new ManualException($"Schlüssel '{key}' ist leer.");
    }

    private Dictionary<string, string> Load(string relativePath)
    {
        if (_files.TryGetValue(relativePath, out var known)) return known;
        var file = Path.Combine(_root, relativePath);
        var texts = !File.Exists(file)
            ? new Dictionary<string, string>()
            : XDocument.Load(file).Root!.Elements("data")
                .ToDictionary(d => (string)d.Attribute("name")!, d => (string?)d.Element("value") ?? "", StringComparer.Ordinal);
        return _files[relativePath] = texts;
    }
}
