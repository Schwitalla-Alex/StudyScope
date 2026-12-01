using System.Text.RegularExpressions;

namespace StudyScope.Tests.Common;

/// <summary>
/// Gemeinsamer Druckweg (3b): Mindmap, Präsentation, Datentabelle und Karteikarten drucken über
/// <c>studyScopePrint.print(selector)</c>; das Druck-CSS in studyscope-base.css blendet alles außer dem markierten
/// Bereich per display: none aus (WebKitGTK druckt sonst den Hintergrund des body und rechnet 100vh mit der
/// Fensterhöhe). Dazu die robusten Reiter im Einstellungsdialog und die einzeilige Statusleiste.
/// </summary>
[TestFixture]
public class PrintLayoutTests
{
    private static string UiDirectory
    {
        get
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "StudyScope.slnx"))) dir = dir.Parent;
            Assert.That(dir, Is.Not.Null, "Repository-Wurzel (StudyScope.slnx) nicht gefunden");
            return Path.Combine(dir!.FullName, "StudyScope.UI");
        }
    }

    private static string Read(params string[] parts) => File.ReadAllText(Path.Combine([UiDirectory, .. parts]));

    private static IEnumerable<string> UiSources() =>
        Directory.EnumerateFiles(UiDirectory, "*.*", SearchOption.AllDirectories)
            .Where(f => (f.EndsWith(".razor") || f.EndsWith(".css")) &&
                        !f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}") &&
                        !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}"));

    /// <summary>Druckansicht → Druckbereich (Klasse im Markup).</summary>
    private static readonly (string File, string Selector)[] PrintViews =
    [
        ("MindmapView.razor", ".mm-canvas"),
        ("PresentationView.razor", ".pp-print-only"),
        ("DataTableView.razor", ".dt-print-area"),
        ("FlashcardView.razor", ".print-only-container"),
    ];

    [Test]
    public void PrintViews_UseTheSharedPrintPath_WithAnExistingArea()
    {
        foreach (var (file, selector) in PrintViews)
        {
            var razor = Read("Components", file);
            Assert.That(razor, Does.Contain($"InvokeVoidAsync(\"studyScopePrint.print\", \"{selector}\")"), file);
            Assert.That(razor, Does.Contain($"class=\"{selector.TrimStart('.')}\""), $"{file}: Druckbereich {selector} fehlt im Markup");
            Assert.That(razor, Does.Not.Contain("InvokeVoidAsync(\"window.print\")"), $"{file}: druckt am gemeinsamen Druckweg vorbei");
        }
    }

    [Test]
    public void NoComponent_HidesThePageWithVisibility()
    {
        // Das alte Muster ließ den body (Hintergrund, 100vh) stehen – unter Linux graue Fläche und Leerseiten
        var pattern = new Regex(@"body\s*\*\s*\{\s*visibility\s*:\s*hidden", RegexOptions.Compiled);
        foreach (var file in UiSources())
            Assert.That(pattern.IsMatch(File.ReadAllText(file)), Is.False, Path.GetFileName(file));
    }

    [Test]
    public void BaseCss_PrintsOnlyTheTarget_WithoutBackgroundOrScreenHeight()
    {
        var css = Read("wwwroot", "css", "studyscope-base.css");
        var start = css.IndexOf("@media print {", css.IndexOf("Druck (gemeinsamer Druckweg", StringComparison.Ordinal), StringComparison.Ordinal);
        Assert.That(start, Is.GreaterThan(0), "Druckblock des gemeinsamen Druckwegs fehlt");
        var block = css[start..];
        Assert.That(block, Does.Contain("html, body { height: auto !important;"));
        Assert.That(block, Does.Contain("background: none !important"));
        Assert.That(block, Does.Contain("html.ss-printing body *:not(:has(.ss-print-target)):not(.ss-print-target):not(.ss-print-target *) { display: none !important; }"));
        Assert.That(block, Does.Contain("html.ss-printing body :has(.ss-print-target) {"));
    }

    [Test]
    public void PrintScript_IsLoaded_AndMarksTheTarget()
    {
        Assert.That(Read("wwwroot", "index.html"), Does.Contain("<script src=\"js/studyscope-print.js\"></script>"));
        var js = Read("wwwroot", "js", "studyscope-print.js");
        Assert.That(js, Does.Contain("classList.add('ss-print-target')"));
        Assert.That(js, Does.Contain("classList.add('ss-printing')"));
        Assert.That(js, Does.Contain("'afterprint'"));
    }

    [Test]
    public void SettingsTabs_WrapCleanly_WithoutSharedBorderTrick()
    {
        var razor = Read("Components", "SettingsModal.razor");
        Assert.That(razor, Does.Contain("role=\"tablist\""));
        Assert.That(razor, Does.Contain("aria-selected="));
        var tabs = Regex.Match(razor, @"\.st-tabs \{[^}]*\}").Value;
        Assert.That(tabs, Does.Contain("flex-wrap: wrap"));
        var tab = Regex.Match(razor, @"\.st-tab \{[^}]*\}").Value;
        Assert.That(tab, Does.Not.Contain("margin-bottom: -1px"), "aktiver Reiter darf nicht am gemeinsamen Rahmen hängen (bricht beim Umbruch)");
        Assert.That(razor, Does.Contain(".st-tab[data-label]::after"), "fette Fassung muss reserviert sein, sonst springt die Zeile beim Wechsel");
    }

    [Test]
    public void StatusBar_StaysOnOneLine_AndDropsDetailsInOrder()
    {
        var razor = Read("Components", "StatusBar.razor");
        Assert.That(Regex.Match(razor, @"\.sb-inner \{[^}]*\}").Value, Does.Contain("flex-wrap: nowrap"));
        Assert.That(razor, Does.Contain(".sb-bar { container-type: inline-size;"));
        int Breakpoint(string cls) => int.Parse(Regex.Match(razor, @"@@container \(max-width: (\d+)px\) \{ \." + cls + " { display: none; } }").Groups[1].Value);
        Assert.That(Breakpoint("sb-chunks"), Is.GreaterThan(Breakpoint("sb-docs")), "zuerst fallen die Textstellen weg, dann die Dokumentzahl");
        Assert.That(Regex.Matches(razor, "class=\"sb-fit\" title=").Count, Is.EqualTo(2), "KI-Modell und Profil gekürzt mit Tooltip");

        // WebKitGTK rechnet Container-Abfragen ohne Seitenzoom: Dokumentzahl und Textstellen kürzen dann mit „…“
        Assert.That(Regex.Match(razor, @"\.sb-left > span \{[^}]*\}").Value, Does.Contain("text-overflow: ellipsis").And.Contain("min-width: 0"));
        int Shrink(string cls) => int.Parse(Regex.Match(razor, @"\." + cls + @" \{ flex: 0 (\d+) auto;").Groups[1].Value);
        Assert.That(Shrink("sb-chunks"), Is.GreaterThan(Shrink("sb-docs")), "zuerst kürzen die Textstellen");
        Assert.That(Shrink("sb-left"), Is.GreaterThan(1), "Details kürzen vor KI-Modell und Profil");
        Assert.That(razor, Does.Contain("class=\"sb-docs\" title=").And.Contain("class=\"sb-chunks\" title="), "voller Text im Tooltip");
    }

    [Test]
    public void FlashcardPrint_KeepsCardsInBlockRows()
    {
        // Punkt 14: WebKitGTK beachtet break-inside nicht an Grid-Elementen – Karten liefen über den Seitenumbruch.
        // Je zwei Karten stehen daher in einer Zeile, die selbst nicht umbricht; keine Karte ist direktes Grid-Kind
        // eines Containers, der über mehrere Seiten läuft.
        var razor = Read("Components", "FlashcardView.razor");
        Assert.That(razor, Does.Contain("FilteredFlashcards.Chunk(2)").And.Contain("class=\"print-row\""));
        Assert.That(razor, Does.Not.Contain("print-grid"), "alter Grid-Container über alle Karten");
        var row = Regex.Match(razor, @"\.print-row\s*\{(?<body>[^}]*)\}");
        Assert.That(row.Success, Is.True, ".print-row fehlt im Druck-CSS");
        Assert.That(row.Groups["body"].Value, Does.Contain("break-inside: avoid").And.Contain("page-break-inside: avoid"));
    }
}
