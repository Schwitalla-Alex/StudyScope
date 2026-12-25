using System.Globalization;
using System.Text.RegularExpressions;
using StudyScope.Manual;
using StudyScope.ViewModels.Menu;

namespace StudyScope.Tests.Manual;

/// <summary>
/// Bedienungsanleitung (<c>docs/handbuch</c>): baut in jeder Sprache, Übersetzungen haben denselben Aufbau wie das
/// Deutsche, Englisch ist auf dem Stand des deutschen Textes.
/// </summary>
[TestFixture]
public class ManualTests
{
    /// <summary>Höchstgröße der Bilder je Sprache (Entscheidung C).</summary>
    private const long MaxImageBytes = 1_000_000;

    private static readonly string Root = FindRoot();
    private static readonly ManualBuilder Builder = new(Root);

    private static string FindRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "StudyScope.slnx"))) dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("Repository-Wurzel nicht gefunden");
    }

    private static IEnumerable<string> Languages => Builder.Texts.Languages;

    [Test]
    public void Languages_AreAllUiLanguages() => Assert.That(Languages.Count(), Is.EqualTo(25));

    [TestCaseSource(nameof(Languages))]
    public void Page_BuildsWithoutLeftoverPlaceholders(string language)
    {
        var html = Builder.BuildPage(language, out _);
        Assert.Multiple(() =>
        {
            Assert.That(html, Does.Not.Contain("{{").And.Not.Contain("}}"));
            Assert.That(html, Does.Not.Contain(":::"));
            // „**…：**文“ wird in Texten ohne Leerzeichen nicht fett, die Sterne blieben sichtbar
            Assert.That(Regex.Matches(html, @".{0,20}\*\*.{0,20}").Select(m => m.Value), Is.Empty);
            Assert.That(html, Does.Contain(language == "ar" ? "dir=\"rtl\">\n<head>" : "dir=\"ltr\">\n<head>"));
            Assert.That(html.Contains("class=\"note\""), Is.EqualTo(Builder.Chapters(language).Count < Builder.Chapters("de").Count));
        });
    }

    /// <summary>Überschriften mit Kennung, Platzhalter, Bilder und Verweise eines Kapitels – in jeder Sprache gleich.</summary>
    private static string Structure(ManualChapter chapter)
    {
        var headings = Regex.Matches(chapter.Markdown, @"^(#+) .*?(\{#[\w-]+\})?$", RegexOptions.Multiline).Select(m => m.Groups[1].Value + m.Groups[2].Value);
        var placeholders = ManualPlaceholders.Pattern().Matches(chapter.Markdown).Select(m => Regex.Replace(m.Groups[1].Value, @"=[^|]*", "=")).Order(StringComparer.Ordinal);
        var links = Regex.Matches(chapter.Markdown, @"\]\(([^)\s]+)").Select(m => m.Groups[1].Value).Order(StringComparer.Ordinal);
        var boxes = Regex.Matches(chapter.Markdown, @"^::: ?(\w*)", RegexOptions.Multiline).Select(m => m.Groups[1].Value);
        return string.Join("\n", headings.Concat(boxes).Concat(placeholders).Concat(links));
    }

    [TestCaseSource(nameof(Languages))]
    public void Translation_HasSameStructureAsGerman(string language)
    {
        var german = Builder.Chapters("de").ToDictionary(c => c.FileName);
        Assert.Multiple(() =>
        {
            foreach (var chapter in Builder.Chapters(language).Where(c => c.Language != "de"))
            {
                Assert.That(german.Keys, Does.Contain(chapter.FileName));
                if (!german.TryGetValue(chapter.FileName, out var source)) continue;
                // Veraltete Übersetzungen (außer Englisch) meldet der CI-Bericht, sie sind kein Fehler
                if (language != "en" && chapter.SourceHash != ManualBuilder.HashOf(source)) continue;
                Assert.That(Structure(chapter), Is.EqualTo(Structure(source)), chapter.FileName);
            }
        });
    }

    [Test]
    public void English_IsCompleteAndUpToDate()
    {
        var english = Builder.Chapters("en").ToDictionary(c => c.FileName);
        Assert.Multiple(() =>
        {
            foreach (var german in Builder.Chapters("de"))
                Assert.That(english.GetValueOrDefault(german.FileName)?.SourceHash, Is.EqualTo(ManualBuilder.HashOf(german)),
                    $"{german.FileName}: englischen Text anpassen, dann 'dotnet run --project StudyScope.Manual -- . --stempel en'");
        });
    }

    /// <summary>Lateinische Wortgruppen einzeln isolieren (wie in den Ressourcen, siehe <see cref="Localization.RtlIsolationTests"/>).</summary>
    [Test]
    public void ArabicChapters_IsolateEveryLatinRun()
    {
        var problems = Builder.Chapters("ar").SelectMany(c => c.Markdown.Split('\n').Select(line =>
            {
                // Knöpfe, Tasten und Code isoliert schon die Seite; Kennungen, Sterne und Linkziele sind kein Text
                var text = Regex.Replace(line, @"\{\{.*?\}\}|`[^`]*`", "\u05D0");
                return (c.FileName, Text: Regex.Replace(text, @"\{#[\w-]+\}|\*\*|\]\([^)\s]*|<!--.*?-->", ""));
            }))
            .SelectMany(l => Localization.RtlIsolationTests.FindUnisolatedRuns(l.Text).Select(run => $"{l.FileName}: {string.Join(" | ", run)}"));
        Assert.That(problems, Is.Empty);
    }

    /// <summary>Absätze stehen in einer Zeile: Ein Zeilenumbruch ergäbe zwischen chinesischen oder japanischen Zeichen ein Leerzeichen.</summary>
    [TestCase("zh")]
    [TestCase("ja")]
    public void CjkChapters_HaveNoLineBreakInsideParagraphs(string language)
    {
        var problems = Builder.Chapters(language).SelectMany(c =>
            Regex.Matches(Regex.Replace(c.Markdown, "```.*?```", "", RegexOptions.Singleline), @"^(?![#|:!<\n]).+\n(?!\s*([-#|!<\n]|\d+\.|:::|$)).+", RegexOptions.Multiline)
                .Select(m => $"{c.FileName}: {m.Value}"));
        Assert.That(problems, Is.Empty);
    }

    [Test]
    public void Images_StayWithinBudgetPerLanguage()
    {
        var directory = Path.Combine(Root, "docs", "handbuch", "bilder");
        if (!Directory.Exists(directory)) return;
        foreach (var language in Directory.EnumerateDirectories(directory))
            Assert.That(Directory.EnumerateFiles(language).Sum(f => new FileInfo(f).Length), Is.LessThanOrEqualTo(MaxImageBytes), Path.GetFileName(language));
    }

    /// <summary>Rahmen um Knöpfe und Tasten ragten im PDF als feiner Strich über den Seitenumbruch (Noto Sans in der CI).</summary>
    [Test]
    public void PrintCss_DrawsButtonFramesInside()
    {
        var css = ManualBuilder.ReadAsset("manual.css");
        var print = css[css.IndexOf("@media print", StringComparison.Ordinal)..];
        Assert.That(print, Does.Contain(".ui { border: none;").And.Contain("kbd { border: none;"));
    }

    [Test]
    public void Css_UsesLogicalProperties() =>
        Assert.That(Regex.Matches(ManualBuilder.ReadAsset("manual.css"), @"(?<![\w-])((margin|padding|border)-(left|right)|(left|right)\s*:|text-align:\s*(left|right))").Select(m => m.Value), Is.Empty);

    [Test]
    public void UnknownKey_IsAnError()
    {
        var placeholders = new ManualPlaceholders(Builder.Texts, new ManualKeys(Path.Combine(Root, "docs", "handbuch", "tasten.tsv")));
        Assert.Multiple(() =>
        {
            Assert.That(() => placeholders.Replace("{{Gibt_EsNicht}}", "de"), Throws.TypeOf<ManualException>());
            Assert.That(() => placeholders.Replace("{{taste:Strg}}", "de"), Throws.TypeOf<ManualException>());
            Assert.That(() => placeholders.Replace("{{Flashcards_Filter_All}}", "de"), Throws.TypeOf<ManualException>(), "Werte fehlen");
            Assert.That(placeholders.Replace("{{Flashcards_Filter_All|count=3}}", "de"), Does.Contain("Alle &#40;3&#41;"));
            Assert.That(placeholders.Replace("{{taste:Ctrl+B}}", "de"), Does.Contain("<kbd>Strg</kbd>"));
        });
    }

    [Test]
    public void EveryTab_HasAChapterForF1() =>
        Assert.That(ManualPage.Chapters.Keys, Is.EquivalentTo(AppTabs.All.Select(t => t.Id)));

    [Test]
    public void Chapters_ForTabsAndSettings_Exist() =>
        Assert.That(ManualPage.Chapters.Values.Append(ManualPage.SettingsChapter),
            Is.SubsetOf(Builder.Chapters("de").Select(c => Regex.Replace(Path.GetFileNameWithoutExtension(c.FileName), @"^\d+-", ""))));

    /// <summary>Jeder Reiter, jeder Menüeintrag und jeder Einstellungsabschnitt kommt in der deutschen Anleitung vor.</summary>
    [Test]
    public void EveryTabAndMenuEntry_IsMentioned()
    {
        var text = string.Join("\n", Builder.Chapters("de").Select(c => c.Markdown));
        var keys = Regex.Matches(File.ReadAllText(Path.Combine(Root, "StudyScope.ViewModels", "Resources", "VmStrings.resx")), "<data name=\"((?:Menu|Tab)_\\w+)\"")
            .Select(m => m.Groups[1].Value).ToList();
        Assert.Multiple(() =>
        {
            Assert.That(keys, Has.Count.GreaterThan(20));
            Assert.That(keys.Where(k => !Regex.IsMatch(text, $@"\b{k}\b")), Is.Empty);
        });
    }

    [TestCase("de-AT", "help/de/index.html#chat")]
    [TestCase("zh-CN", "help/zh/index.html#chat")]
    [TestCase("fr", "help/en/index.html#chat")]
    public void UrlFor_FollowsUiLanguage_ElseEnglish(string culture, string expected) =>
        Assert.That(ManualPage.UrlFor(CultureInfo.GetCultureInfo(culture), "chat", p => p is "help/de/index.html" or "help/en/index.html" or "help/zh/index.html"), Is.EqualTo(expected));

    [Test]
    public void ChapterFor_SettingsBeforeTab() => Assert.Multiple(() =>
    {
        Assert.That(ManualPage.ChapterFor(AppTabs.Quiz, settingsOpen: false), Is.EqualTo("quiz"));
        Assert.That(ManualPage.ChapterFor(AppTabs.Quiz, settingsOpen: true), Is.EqualTo("einstellungen"));
    });
}
