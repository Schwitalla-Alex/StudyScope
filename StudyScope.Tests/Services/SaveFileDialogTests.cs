using System.Runtime.Versioning;
using System.Text.RegularExpressions;
using NUnit.Framework;
using StudyScope.Infrastructure.Services;
using StudyScope.Setup.Core.Services;

namespace StudyScope.Tests.Services;

/// <summary>
/// Speichern-Dialog mit Namensvorschlag (Photino kann keinen Dateinamen setzen, deshalb eigener Dialog):
/// Aufbereitung des Vorschlags, Filter je System, echte COM- bzw. GTK-Schnittstelle (ohne Anzeige)
/// und Wächter, dass jeder Speichern-Dialog der App den Vorschlag weitergibt.
/// </summary>
[TestFixture]
public class SaveFileDialogTests
{
    private static readonly (string Name, string[] Patterns)[] Filter =
    {
        ("Markdown (*.md)", new[] { "*.md" }),
        ("Alle Dateien (*.*)", new[] { "*.*" })
    };

    [TestCase("Mindmap_Standard_20261202_0540.md", "md", "Mindmap_Standard_20261202_0540.md")]
    [TestCase("Bericht", "docx", "Bericht.docx")]
    [TestCase("Bericht.DOCX", "docx", "Bericht.docx")]
    [TestCase("Folien.pptx", ".pptx", "Folien.pptx")]
    [TestCase("a/b\\c:d*e?f\"g<h>i|j", "md", "a_b_c_d_e_f_g_h_i_j.md")]
    [TestCase("Tab\tUmbruch\n", "md", "Tab_Umbruch.md")]
    [TestCase("  Titel ...  ", "md", "Titel.md")]
    [TestCase("", "md", "StudyScope.md")]
    [TestCase(null, "md", "StudyScope.md")]
    [TestCase("???", "md", "StudyScope.md")]
    [TestCase("CON", "md", "_CON.md")]
    [TestCase("lpt1.txt", "md", "_lpt1.txt.md")]
    [TestCase("几何与人体结构（视频）_20261202.mp4", "mp4", "几何与人体结构（视频）_20261202.mp4")]
    [TestCase("ohne Endung", "", "ohne Endung")]
    public void SuggestFileName_MakesValidNameWithExtension(string? vorschlag, string endung, string erwartet)
    {
        Assert.That(SaveFileRequest.SuggestFileName(vorschlag, endung), Is.EqualTo(erwartet));
    }

    [Test]
    public void SuggestFileName_LimitsLength_WithoutSplittingSurrogatePairs()
    {
        var lang = new string('x', SaveFileRequest.MaxBaseNameLength - 1) + "😀😀😀";
        var name = SaveFileRequest.SuggestFileName(lang, "md");

        Assert.That(name, Does.EndWith(".md"));
        var stamm = name[..^3];
        Assert.That(stamm.Length, Is.LessThanOrEqualTo(SaveFileRequest.MaxBaseNameLength));
        Assert.That(char.IsHighSurrogate(stamm[^1]), Is.False, "Ersatzpaar wurde zerschnitten");
    }

    [TestCase("/tmp/datei", "md", "/tmp/datei.md")]
    [TestCase("/tmp/datei.md", "md", "/tmp/datei.md")]
    [TestCase("/tmp/datei.txt", "md", "/tmp/datei.txt")]
    [TestCase("/tmp/datei", "", "/tmp/datei")]
    public void EnsureExtension_AppendsOnlyWhenMissing(string pfad, string endung, string erwartet)
    {
        Assert.That(SaveFileRequest.EnsureExtension(pfad, endung), Is.EqualTo(erwartet));
    }

    [Test]
    public void Filters_ForWindowsJoinPatterns_ForGtkAddUpperCase()
    {
        var request = SaveFileRequest.Create("Titel", "Bericht", "md", "/tmp",
            new[] { ("Dokumente", new[] { "*.pdf", "*.txt" }), ("Alle", new[] { "*.*" }) });

        Assert.That(request.WindowsFilterSpecs(), Is.EqualTo(new[] { ("Dokumente", "*.pdf;*.txt"), ("Alle", "*.*") }));
        var gtk = request.GtkFilters();
        Assert.That(gtk[0].Patterns, Is.EqualTo(new[] { "*.pdf", "*.PDF", "*.txt", "*.TXT" }));
        Assert.That(gtk[1].Patterns, Is.EqualTo(new[] { "*.*" }));
    }

    [Test, Platform("Win"), Apartment(ApartmentState.STA), SupportedOSPlatform("windows")]
    public void Windows_ComDialog_TakesFileNameFolderAndFilter()
    {
        var ordner = Path.Combine(Path.GetTempPath(), "StudyScope_SaveDialog_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(ordner);
        try
        {
            var request = SaveFileRequest.Create("Bericht speichern unter …", "学习报告：几何.docx", "docx", ordner, Filter);
            var (name, folder, index) = WindowsSaveFileDialog.ConfigureAndReadBack(request);

            Assert.That(name, Is.EqualTo("学习报告：几何.docx"), "vollbreiter Doppelpunkt ist gültig");
            Assert.That(folder, Is.EqualTo(ordner).IgnoreCase);
            Assert.That(index, Is.EqualTo(1));
        }
        finally
        {
            Directory.Delete(ordner, true);
        }
    }

    [Test, Platform("Linux"), SupportedOSPlatform("linux")]
    public void Linux_GtkDialog_TakesFileNameAndFolder()
    {
        if (!GtkSaveFileDialog.TryInitForTests())
            Assert.Ignore("GTK 3 oder eine Anzeige fehlt (z. B. CI ohne DISPLAY).");

        var ordner = Path.Combine(Path.GetTempPath(), "StudyScope_SaveDialog_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(ordner);
        try
        {
            var request = SaveFileRequest.Create("Bericht speichern unter …", "学習レポート.md", "md", ordner, Filter);
            var (name, folder) = GtkSaveFileDialog.ConfigureAndReadBack(request);

            Assert.That(name, Is.EqualTo("学習レポート.md"));
            Assert.That(folder, Is.EqualTo(ordner));
        }
        finally
        {
            Directory.Delete(ordner, true);
        }
    }

    [Test]
    public void GtkImports_UseIntForGboolean()
    {
        // bool mit MarshalAs(I4) ist ungültig (MarshalDirectiveException erst beim Aufruf unter Linux) –
        // gboolean daher immer als int; diese Prüfung läuft auch unter Windows
        var imports = typeof(SaveFileRequest).Assembly
            .GetType("StudyScope.Infrastructure.Services.GtkSaveFileDialog", throwOnError: true)!
            .GetMethods(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
            .Where(m => m.Attributes.HasFlag(System.Reflection.MethodAttributes.PinvokeImpl))
            .ToList();

        Assert.That(imports, Is.Not.Empty);
        var mitBool = imports
            .Where(m => m.ReturnType == typeof(bool) || m.GetParameters().Any(p => p.ParameterType == typeof(bool)))
            .Select(m => m.Name)
            .ToList();
        Assert.That(mitBool, Is.Empty);
    }

    [Test]
    public void DesktopDialogs_PassesSuggestedNameToTheDialog()
    {
        var code = File.ReadAllText(Path.Combine(RepoRoot(), "StudyScope.UI", "Service", "DesktopDialogs.cs"));

        Assert.That(code, Does.Contain("SaveFileRequest.Create("), "Speichern-Dialog baut keinen SaveFileRequest");
        Assert.That(Regex.IsMatch(code, @"SaveFileRequest\.Create\(\s*[^,]+,\s*defaultName\s*,"), Is.True,
            "defaultName wird nicht als Namensvorschlag weitergegeben");
        Assert.That(code, Does.Contain("NativeSaveFileDialog.TryShow("), "eigener Dialog mit Namensvorschlag fehlt");
    }

    [Test]
    public void App_ShowsSaveDialogsOnlyThroughDesktopDialogs()
    {
        // Ein direkter Aufruf von ShowSaveFile(Async) umginge den Namensvorschlag wieder
        var ui = Path.Combine(RepoRoot(), "StudyScope.UI");
        var treffer = Directory.EnumerateFiles(ui, "*.*", SearchOption.AllDirectories)
            .Where(f => (f.EndsWith(".cs") || f.EndsWith(".razor"))
                        && !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}")
                        && !f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}"))
            .Where(f => Regex.IsMatch(File.ReadAllText(f), @"\.ShowSaveFile(Async)?\("))
            .Select(f => Path.GetFileName(f))
            .ToList();

        Assert.That(treffer, Is.EqualTo(new[] { "DesktopDialogs.cs" }));
    }

    [Test]
    public void FolderPickerStart_UsesNearestExistingParent()
    {
        var basis = Path.Combine(Path.GetTempPath(), "StudyScope_Picker_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(basis);
        try
        {
            Assert.That(FolderPickerStart.NearestExisting(Path.Combine(basis, "Programs", "StudyScope")), Is.EqualTo(basis));
            Assert.That(FolderPickerStart.NearestExisting(basis), Is.EqualTo(basis));
            Assert.That(FolderPickerStart.NearestExisting(null), Is.Null);
            Assert.That(FolderPickerStart.NearestExisting("   "), Is.Null);
        }
        finally
        {
            Directory.Delete(basis, true);
        }
    }

    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "StudyScope.slnx")))
            dir = dir.Parent;
        return dir?.FullName ?? throw new DirectoryNotFoundException("StudyScope.slnx nicht gefunden");
    }
}
