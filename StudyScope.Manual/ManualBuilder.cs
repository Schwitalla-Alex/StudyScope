using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Markdig;
using Markdig.Renderers.Html;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;
using StudyScope.Core.Localization;

namespace StudyScope.Manual;

/// <summary>Ein Kapitel als Quelltext. <paramref name="Id"/> stammt aus dem Dateinamen („08-chat.md“ → „chat“).</summary>
public sealed record ManualChapter(string Id, string FileName, string Language, string Markdown)
{
    /// <summary>Prüfsumme des deutschen Kapitels, aus dem übersetzt wurde (erste Zeile), sonst null.</summary>
    public string? SourceHash => Regex.Match(Markdown, @"^<!-- quelle: ([0-9a-f]{12}) -->") is { Success: true } m ? m.Groups[1].Value : null;
}

/// <summary>
/// Baut aus <c>docs/handbuch/&lt;sprache&gt;/*.md</c> je Sprache der Oberfläche eine Hilfeseite
/// (<c>&lt;ziel&gt;/&lt;sprache&gt;/index.html</c>). Fehlt ein Kapitel in einer Sprache, steht dort der englische Text – mit den
/// Knopfnamen der gewählten Oberfläche – und oben ein Hinweis.
/// </summary>
public sealed partial class ManualBuilder
{
    public const string SourceLanguage = "de";
    public const string FallbackLanguage = "en";

    private readonly string _source;
    private readonly ManualPlaceholders _placeholders;
    private readonly MarkdownPipeline _pipeline = new MarkdownPipelineBuilder()
        .UsePipeTables().UseCustomContainers().UseGenericAttributes().Build();

    public ManualBuilder(string repositoryRoot)
    {
        _source = Path.Combine(repositoryRoot, "docs", "handbuch");
        Texts = new ManualTexts(repositoryRoot);
        _placeholders = new ManualPlaceholders(Texts, new ManualKeys(Path.Combine(_source, "tasten.tsv")));
    }

    public ManualTexts Texts { get; }

    /// <summary>Kapitel einer Sprache in fester Reihenfolge, ohne Rückfall.</summary>
    public IReadOnlyList<ManualChapter> Chapters(string language)
    {
        var directory = Path.Combine(_source, language);
        if (!Directory.Exists(directory)) return [];
        return Directory.EnumerateFiles(directory, "*.md").Order(StringComparer.Ordinal)
            .Select(f => new ManualChapter(ChapterFile().Match(Path.GetFileName(f)).Groups[1].Value, Path.GetFileName(f), language,
                File.ReadAllText(f).Replace("\r\n", "\n")))
            .ToList();
    }

    /// <summary>Kurze Prüfsumme eines Kapitels, unabhängig von den Zeilenenden.</summary>
    public static string HashOf(ManualChapter chapter) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(chapter.Markdown)))[..12];

    /// <summary>Datei eines Bildes: Sprache der Oberfläche, sonst Englisch, sonst <c>alle</c> (Bilder ohne Text).</summary>
    public string ImagePath(string name, string language) =>
        new[] { language, FallbackLanguage, "alle" }.Select(l => Path.Combine(_source, "bilder", l, name)).FirstOrDefault(File.Exists)
        ?? throw new ManualException($"Bild '{name}' fehlt (docs/handbuch/bilder/{language}, en oder alle).");

    /// <summary>Schreibt alle Sprachen, Bilder und Beigaben nach <paramref name="target"/>.</summary>
    public void Build(string target)
    {
        if (Directory.Exists(target)) Directory.Delete(target, recursive: true);
        Directory.CreateDirectory(target);
        foreach (var asset in new[] { "manual.css", "manual.js" })
            File.WriteAllText(Path.Combine(target, asset), ReadAsset(asset));

        foreach (var language in Texts.Languages)
        {
            var html = BuildPage(language, out var images);
            Directory.CreateDirectory(Path.Combine(target, language));
            File.WriteAllText(Path.Combine(target, language, "index.html"), html);
            foreach (var image in images)
            {
                var relative = Path.GetRelativePath(_source, image);
                var copy = Path.Combine(target, relative);
                Directory.CreateDirectory(Path.GetDirectoryName(copy)!);
                File.Copy(image, copy, overwrite: true);
            }
        }
    }

    /// <summary>Hilfeseite einer Sprache.</summary>
    public string BuildPage(string language, out IReadOnlyCollection<string> images)
    {
        var used = new SortedSet<string>(StringComparer.Ordinal);
        images = used;
        var translated = Chapters(language).ToDictionary(c => c.FileName);
        var chapters = Chapters(SourceLanguage)
            .Select(c => translated.GetValueOrDefault(c.FileName)
                         ?? Chapters(FallbackLanguage).FirstOrDefault(e => e.FileName == c.FileName)
                         ?? throw new ManualException($"Kapitel '{c.FileName}' fehlt auf Englisch."))
            .ToList();

        var body = new StringBuilder();
        var toc = new StringBuilder();
        var ids = new HashSet<string>(StringComparer.Ordinal);
        var links = new List<(string Chapter, string Target)>();
        foreach (var chapter in chapters)
        {
            try { AppendChapter(chapter, language, body, toc, ids, links, used); }
            catch (ManualException ex) { throw new ManualException($"docs/handbuch/{chapter.Language}/{chapter.FileName}: {ex.Message}"); }
        }
        foreach (var (chapter, link) in links)
            if (!ids.Contains(link)) throw new ManualException($"docs/handbuch: {chapter} verweist auf unbekannte Stelle '#{link}'.");

        string T(string key) => WebUtility.HtmlEncode(Texts.Get(key, language));
        var note = chapters.Any(c => c.Language != language) ? $"<p class=\"note\">{T("UiStrings:Manual_FallbackNote")}</p>" : "";
        var (tag, direction) = Attributes(language);
        return $"""
            <!DOCTYPE html>
            <html lang="{tag}" dir="{direction}">
            <head>
            <meta charset="utf-8">
            <meta name="viewport" content="width=device-width, initial-scale=1">
            <title>StudyScope – {T("VmStrings:Menu_Manual")}</title>
            <link rel="stylesheet" href="../manual.css">
            <script src="../manual.js" defer></script>
            </head>
            <body>
            <nav aria-label="{T("UiStrings:Manual_Contents")}">
            <p class="print-title">StudyScope<small>{T("VmStrings:Menu_Manual")} · {Core.Common.AppInfo.Version}</small></p>
            <input id="q" type="search" autocomplete="off" placeholder="{T("UiStrings:Manual_Search")}" aria-label="{T("UiStrings:Manual_Search")}">
            <p id="none" role="status" data-text="{T("UiStrings:Manual_NoHits")}"></p>
            <ol id="hits" hidden></ol>
            <h2 class="toc-title">{T("UiStrings:Manual_Contents")}</h2>
            <ol id="toc">
            {toc}</ol>
            </nav>
            <main>
            <header class="cover"><h1>StudyScope</h1><p>{T("VmStrings:Menu_Manual")} · {Core.Common.AppInfo.Version}</p></header>
            {note}
            {body}</main>
            </body>
            </html>
            """.Replace("\r\n", "\n");
    }

    private void AppendChapter(ManualChapter chapter, string language, StringBuilder body, StringBuilder toc,
        HashSet<string> ids, List<(string, string)> links, SortedSet<string> images)
    {
        if (chapter.Id.Length == 0) throw new ManualException("Dateiname muss '<nn>-<kapitel>.md' heißen.");
        if (!ids.Add(chapter.Id)) throw new ManualException($"Kennung '{chapter.Id}' doppelt.");
        var document = Markdown.Parse(_placeholders.Replace(chapter.Markdown, language), _pipeline);

        var headings = document.Descendants<HeadingBlock>().ToList();
        if (headings.Count(h => h.Level == 1) != 1 || headings[0].Level != 1) throw new ManualException("Genau eine Überschrift '# …' am Anfang nötig.");
        foreach (var heading in headings.Skip(1))
        {
            var id = heading.TryGetAttributes()?.Id;
            if (string.IsNullOrEmpty(id)) throw new ManualException($"Überschrift in Zeile {heading.Line + 1} braucht eine Kennung {{#{chapter.Id}-…}}.");
            if (!ids.Add(id)) throw new ManualException($"Kennung '{id}' doppelt.");
        }

        foreach (var link in document.Descendants<LinkInline>().ToList())
        {
            var url = link.Url ?? "";
            if (!link.IsImage)
            {
                if (url.StartsWith('#')) links.Add((chapter.FileName, url[1..]));
                else if (!Core.Common.ExternalUrl.TryParse(url, out _)) throw new ManualException($"Unzulässige Adresse '{url}'.");
                continue;
            }
            var file = ImagePath(url, language);
            images.Add(file);
            var (width, height) = WebpSize.Read(file);
            link.Url = "../" + Path.GetRelativePath(_source, file).Replace('\\', '/');
            var attributes = link.GetAttributes();
            attributes.AddProperty("width", width.ToString(CultureInfo.InvariantCulture));
            attributes.AddProperty("height", height.ToString(CultureInfo.InvariantCulture));
            attributes.AddProperty("loading", "lazy");
        }

        var html = FigurePattern().Replace(document.ToHtml(_pipeline), "<figure>$1$3<figcaption>$2</figcaption></figure>");
        var (tag, direction) = Attributes(chapter.Language);
        body.Append($"<section class=\"chapter\" id=\"{chapter.Id}\" lang=\"{tag}\" dir=\"{direction}\">\n{html}</section>\n");
        var title = Regex.Match(html, "<h1[^>]*>(.*?)</h1>", RegexOptions.Singleline).Groups[1].Value;
        toc.Append($"<li><a href=\"#{chapter.Id}\" lang=\"{tag}\" dir=\"{direction}\">{Regex.Replace(title, "<[^>]+>", "")}</a></li>\n");
    }

    private static (string Tag, string Direction) Attributes(string language)
    {
        var culture = CultureInfo.GetCultureInfo(language);
        return (CultureScope.HtmlLanguageTag(culture), CultureScope.Direction(culture));
    }

    public static string ReadAsset(string name)
    {
        using var reader = new StreamReader(typeof(ManualBuilder).Assembly.GetManifestResourceStream(name)!);
        return reader.ReadToEnd();
    }

    [GeneratedRegex(@"^\d{2}-([a-z-]+)\.md$")]
    private static partial Regex ChapterFile();

    /// <summary>Bild allein im Absatz mit Titel → Abbildung mit Bildunterschrift.</summary>
    [GeneratedRegex("<p>(<img [^>]*?) title=\"([^\"]*)\"([^>]*>)</p>")]
    private static partial Regex FigurePattern();
}
