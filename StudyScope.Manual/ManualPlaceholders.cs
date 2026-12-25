using System.Globalization;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using StudyScope.Core.Common;
using StudyScope.Core.Localization;

namespace StudyScope.Manual;

/// <summary>
/// Platzhalter der Kapitel. Sie werden vor dem Umwandeln durch HTML ersetzt:
/// <list type="bullet">
/// <item><c>{{Chat_Send}}</c> – Text der Oberfläche (Knopf, Feld, Reiter); mit Werten <c>{{Schlüssel|count=3}}</c></item>
/// <item><c>{{pfad:☰/Menu_Settings/Menu_SettingsAi}}</c> – Weg durch Menüs</item>
/// <item><c>{{taste:Ctrl+B}}</c> – Tasten, Namen je Sprache aus <c>docs/handbuch/tasten.tsv</c></item>
/// <item><c>{{app:version}}</c>, <c>{{app:name}}</c></item>
/// </list>
/// </summary>
public sealed partial class ManualPlaceholders(ManualTexts texts, ManualKeys keys)
{
    [GeneratedRegex(@"\{\{(.+?)\}\}")]
    public static partial Regex Pattern();

    /// <summary>Ersetzt alle Platzhalter; <paramref name="language"/> ist die Sprache der Oberfläche.</summary>
    public string Replace(string markdown, string language) =>
        Pattern().Replace(markdown, m => Render(m.Groups[1].Value.Trim(), language));

    private string Render(string content, string language)
    {
        if (content.StartsWith("app:", StringComparison.Ordinal))
            return content switch
            {
                "app:version" => Encode(AppInfo.Version),
                "app:name" => Encode(AppInfo.ProductName),
                _ => throw new ManualException($"Unbekannter Platzhalter '{content}'."),
            };

        if (content.StartsWith("taste:", StringComparison.Ordinal))
        {
            var parts = content["taste:".Length..].Split('+').Select(k => $"<kbd>{Encode(keys.Get(k, language))}</kbd>");
            return $"<span class=\"keys\" dir=\"ltr\">{string.Join("&#43;", parts)}</span>";
        }

        if (content.StartsWith("pfad:", StringComparison.Ordinal))
        {
            var parts = content["pfad:".Length..].Split('/').Select(k => k == "☰" ? Label("☰", language) : Label(Text(k, language), language));
            return $"<span class=\"path\">{string.Join(" › ", parts)}</span>";
        }

        return Label(Text(content, language), language);
    }

    private static string Label(string text, string language) => $"<bdi class=\"ui\" lang=\"{language}\">{Encode(text)}</bdi>";

    private string Text(string content, string language)
    {
        var parts = content.Split('|');
        var text = texts.Get(parts[0], language);
        if (text.Contains('<')) throw new ManualException($"Text '{parts[0]}' enthält HTML und eignet sich nicht als Platzhalter.");
        if (text.Contains('{'))
        {
            if (parts.Length == 1) throw new ManualException($"Text '{parts[0]}' braucht Werte, z. B. '{parts[0]}|count=3'.");
            var values = parts.Skip(1).Select(p => p.Split('=', 2)).ToDictionary(
                p => p[0].Trim(),
                p => (object?)(double.TryParse(p[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var n) ? n : p[1].Trim()));
            using var scope = CultureScope.Use(CultureInfo.GetCultureInfo(language));
            text = Loc.Format(text, values);
        }
        return text.Trim().TrimEnd(':', '：').TrimEnd();
    }

    /// <summary>Für HTML und Markdown unschädlich: Sonderzeichen beider Sprachen als numerische Zeichenverweise.</summary>
    private static string Encode(string text)
    {
        var result = new StringBuilder();
        foreach (var c in text)
            result.Append("&<>\"'*_[]()`~|#\\!:{}$^+=-".Contains(c) ? $"&#{(int)c};" : c.ToString());
        return result.ToString();
    }
}

/// <summary>Tastennamen je Sprache (<c>docs/handbuch/tasten.tsv</c>: erste Spalte Englisch, Kopfzeile mit Sprachkürzeln).</summary>
public sealed class ManualKeys
{
    private readonly Dictionary<string, Dictionary<string, string>> _names = new(StringComparer.Ordinal);

    public ManualKeys(string file)
    {
        var lines = File.ReadAllLines(file).Where(l => l.Length > 0 && l[0] != '#').Select(l => l.Split('\t')).ToList();
        foreach (var line in lines.Skip(1))
        {
            var row = _names[line[0]] = new Dictionary<string, string>(StringComparer.Ordinal);
            for (var i = 1; i < line.Length; i++)
                if (line[i].Length > 0) row[lines[0][i]] = line[i];
        }
    }

    /// <summary>Einzelne Zeichen und F-Tasten stehen für sich; benannte Tasten müssen in der Tabelle stehen.</summary>
    public string Get(string key, string language)
    {
        if (_names.TryGetValue(key, out var names)) return names.GetValueOrDefault(language, key);
        if (key.Length == 1 || (key[0] == 'F' && int.TryParse(key[1..], out _))) return key;
        throw new ManualException($"Unbekannte Taste '{key}' (docs/handbuch/tasten.tsv).");
    }
}
