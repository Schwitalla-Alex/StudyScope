using System.Globalization;
using System.IO.Compression;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using StudyScope.Core.Localization;
using StudyScope.Core.Models;
using StudyScope.Infrastructure.Services;
using StudyScope.Tests.Common;
using StudyScope.ViewModels.Mindmap;

namespace StudyScope.Tests.Localization;

/// <summary>
/// Rechts-nach-links (Welle 3, Arabisch): Richtung der Inhalte nach ihrer eigenen Sprache, gespiegelte Mindmap,
/// logische Pfeiltasten, Mediensteuerung bleibt links nach rechts, Exporte Word/PowerPoint/Excel/HTML mit RTL-Kennzeichen –
/// und Dateien in links-nach-rechts-Sprachen unverändert ohne diese Kennzeichen.
/// </summary>
[TestFixture]
public class RightToLeftTests
{
    private static readonly XNamespace W = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
    private static readonly XNamespace A = "http://schemas.openxmlformats.org/drawingml/2006/main";
    private static readonly XNamespace P = "http://schemas.openxmlformats.org/presentationml/2006/main";
    private static readonly CultureInfo Ar = CultureInfo.GetCultureInfo("ar");

    // ---------- Richtung der Inhalte ----------

    [Test]
    public void TextDirection_FollowsContentLanguage()
    {
        Assert.That(TextDirection.Of("ar"), Is.EqualTo("rtl"));
        Assert.That(TextDirection.Of("en"), Is.EqualTo("ltr"));
        Assert.That(TextDirection.Of("de"), Is.EqualTo("ltr"));
        Assert.That(TextDirection.Of(null), Is.Null, "ältere Daten erben die Richtung der Oberfläche");
        Assert.That(TextDirection.Of(" "), Is.Null);
    }

    [Test, SetUICulture("ar")]
    public void TextDirection_WithoutLanguage_UsesInterface()
    {
        Assert.That(TextDirection.IsRightToLeft(null), Is.True);
        Assert.That(TextDirection.IsRightToLeft("en"), Is.False, "englischer Inhalt in arabischer Oberfläche bleibt links nach rechts");
        Assert.That(TextDirection.UiIsRightToLeft, Is.True);
    }

    [Test]
    public void TextDirection_ContentLanguageWinsOverGermanInterface()
    {
        Assert.That(TextDirection.IsRightToLeft("ar"), Is.True);
        Assert.That(TextDirection.IsRightToLeft(null), Is.False);
        Assert.That(TextDirection.UiIsRightToLeft, Is.False);
    }

    [Test]
    public void ArrowKeys_AreMirroredOnlyForRightToLeft()
    {
        Assert.That(TextDirection.LogicalArrowKey("ArrowLeft", rightToLeft: false), Is.EqualTo("ArrowLeft"));
        Assert.That(TextDirection.LogicalArrowKey("ArrowLeft", rightToLeft: true), Is.EqualTo("ArrowRight"));
        Assert.That(TextDirection.LogicalArrowKey("ArrowRight", rightToLeft: true), Is.EqualTo("ArrowLeft"));
        Assert.That(TextDirection.LogicalArrowKey("PageDown", rightToLeft: true), Is.EqualTo("PageDown"));
        Assert.That(TextDirection.LogicalArrowKey(" ", rightToLeft: true), Is.EqualTo(" "));
        Assert.That(TextDirection.BackArrow(false) + TextDirection.NextArrow(false), Is.EqualTo("←→"));
        Assert.That(TextDirection.BackArrow(true) + TextDirection.NextArrow(true), Is.EqualTo("→←"));
    }

    // ---------- Aufzählungen ----------

    [Test]
    public void List_LeftToRightWithoutRtlCharacters_IsUnchanged() =>
        Assert.That(Loc.List(new[] { "skript.txt", null, "", "zellen.pdf" }), Is.EqualTo("skript.txt, zellen.pdf"));

    [Test]
    public void List_WithArabicNames_IsolatesEveryItem()
    {
        Assert.That(Loc.List(new[] { "الخلية.txt", "notes.pdf" }),
            Is.EqualTo("⁨الخلية.txt⁩, ⁨notes.pdf⁩"));
    }

    [Test, SetUICulture("ar")]
    public void List_InRightToLeftInterface_IsolatesEveryItem() =>
        Assert.That(Loc.List(new[] { "a.txt", "b.txt" }), Does.StartWith("⁨a.txt⁩").And.EndWith("⁨b.txt⁩"));

    // ---------- Mindmap ----------

    [Test]
    public void MindmapLayout_RightToLeft_IsMirrored()
    {
        var root = new MindmapNode
        {
            Title = "جذر",
            Children = new List<MindmapNode>
            {
                new() { Title = "فرع أ", Children = new List<MindmapNode> { new() { Title = "ورقة" } } },
                new() { Title = "فرع ب" }
            }
        };
        var ltr = MindmapLayout.Calculate(root, _ => true);
        var rtl = MindmapLayout.Calculate(root, _ => true, rightToLeft: true);

        Assert.That(rtl.RightToLeft, Is.True);
        Assert.That(rtl.Outward, Is.EqualTo(-1));
        Assert.That(rtl.Width, Is.EqualTo(ltr.Width));
        Assert.That(rtl.Height, Is.EqualTo(ltr.Height));

        var byTitle = rtl.Nodes.ToDictionary(n => n.Node.Title);
        Assert.That(byTitle["فرع أ"].Right, Is.LessThan(byTitle["جذر"].X), "Kinder links vom Elternknoten");
        Assert.That(byTitle["ورقة"].Right, Is.LessThan(byTitle["فرع أ"].X));
        Assert.That(byTitle["جذر"].Right, Is.EqualTo(rtl.Width - MindmapLayout.Padding).Within(0.001), "Wurzel rechts");

        foreach (var (l, r) in ltr.Nodes.Zip(rtl.Nodes))
        {
            Assert.That(r.X, Is.EqualTo(ltr.Width - l.Right).Within(0.001));
            Assert.That(r.Y, Is.EqualTo(l.Y));
            Assert.That(r.Width, Is.EqualTo(l.Width));
        }

        // Linien: von der äußeren (linken) Kante des Elternknotens zur inneren (rechten) Kante des Kindes
        var rootNode = byTitle["جذر"];
        var edge = rtl.Edges.First(e => Math.Abs(e.FromY - rootNode.CenterY) < 0.001 && Math.Abs(e.ToY - byTitle["فرع أ"].CenterY) < 0.001);
        Assert.That(edge.FromX, Is.EqualTo(rtl.OuterEdge(rootNode)).Within(0.001));
        Assert.That(edge.ToX, Is.EqualTo(byTitle["فرع أ"].Right).Within(0.001));
        Assert.That(rtl.TextStart(rootNode, 14), Is.EqualTo(rootNode.Right - 14).Within(0.001));
        Assert.That(ltr.TextStart(ltr.Nodes[0], 14), Is.EqualTo(ltr.Nodes[0].X + 14).Within(0.001));
    }

    // ---------- Oberfläche (Quelltext) ----------

    [Test]
    public void Components_UseContentDirection_AndLogicalArrowKeys()
    {
        var components = Path.Combine(RepoRoot(), "StudyScope.UI", "Components");
        string Read(string name) => File.ReadAllText(Path.Combine(components, name));

        Assert.That(Read("SlideView.razor"), Does.Contain("dir=\"@TextDirection.Of(Language)\""));
        Assert.That(Read("MindmapView.razor"), Does.Contain("TextDirection.Of(MapVm.Mindmap?.Language)"));
        foreach (var name in new[] { "FlashcardView.razor", "PresentationView.razor", "QuizView.razor" })
            Assert.That(Read(name), Does.Contain("TextDirection.LogicalArrowKey("), name);

        // Mediensteuerung (Audio, Video, exportierter Player) wird nicht gespiegelt
        Assert.That(Read("AudioView.razor"), Does.Contain("<div class=\"au-player\" dir=\"ltr\">"));
        Assert.That(Read("VideoView.razor"), Does.Contain("<div class=\"vd-player\" dir=\"ltr\">"));
        Assert.That(Read("ChatArea.razor"), Does.Contain("<div dir=\"auto\" style=\"white-space: pre-wrap;\">@msg.Content</div>"));
    }

    [Test]
    public void SlidesCss_UsesLogicalProperties()
    {
        var css = File.ReadAllText(Path.Combine(RepoRoot(), "StudyScope.UI", "wwwroot", "css", "studyscope-slides.css"));
        Assert.That(css, Does.Not.Match(@"(margin|padding|border)-(left|right)\s*:|(?<![-\w])(left|right)\s*:|text-align:\s*(left|right)"));
    }

    [Test]
    public void LayoutScript_MirrorsMenuKeysForRightToLeft()
    {
        var js = File.ReadAllText(Path.Combine(RepoRoot(), "StudyScope.UI", "wwwroot", "js", "studyscope-layout.js"));
        var attachMenu = js[js.IndexOf("attachMenu:", StringComparison.Ordinal)..];
        attachMenu = attachMenu[..attachMenu.IndexOf("onPointer", StringComparison.Ordinal)];
        Assert.That(attachMenu, Does.Contain("isRtl(wrapper)"));
    }

    // ---------- Word ----------

    [Test]
    public void Docx_Arabic_ParagraphsBidi_RunsRtl_TablesMirrored()
    {
        var document = XDocument.Parse(ReadZip(WriteDocx(Ar), "word/document.xml"));
        var styles = ReadZip(WriteDocx(Ar), "word/styles.xml");

        var paragraphs = document.Descendants(W + "p").Where(p => p.Elements(W + "r").Any() || p.Elements(W + "hyperlink").Any()).ToList();
        Assert.That(paragraphs, Is.Not.Empty);
        foreach (var p in paragraphs)
            Assert.That(p.Element(W + "pPr")?.Element(W + "bidi"), Is.Not.Null, (string)p);

        foreach (var run in document.Descendants(W + "r").Where(r => r.Element(W + "t") is { } t && t.Value.Trim().Length > 0))
        {
            var text = run.Element(W + "t")!.Value;
            var hasRtl = run.Element(W + "rPr")?.Element(W + "rtl") != null;
            Assert.That(hasRtl, Is.EqualTo(text.Any(c => c is >= '؀' and <= 'ۿ')), text);
        }

        Assert.That(document.Descendants(W + "tblPr").All(t => t.Element(W + "bidiVisual") != null), Is.True);
        Assert.That(styles, Does.Contain("w:bidi=\"ar-SA\"").And.Contain("w:cs=\"Arial\""));
        Assert.That(styles, Does.Contain("w:start=").And.Not.Contain("w:left=\"567\""), "Einzüge logisch");
        Assert.That(SchemaOrderOk(document), Is.True, "w:bidi vor w:spacing, w:rtl nach w:sz");
    }

    [Test]
    public void Docx_German_HasNoRightToLeftMarks()
    {
        var zip = WriteDocx(TestCultures.De);
        var document = ReadZip(zip, "word/document.xml");
        var styles = ReadZip(zip, "word/styles.xml");
        Assert.That(document, Does.Not.Contain("<w:bidi").And.Not.Contain("<w:rtl").And.Not.Contain("bidiVisual"));
        Assert.That(styles, Does.Contain("w:left=\"567\"").And.Not.Contain("w:start="));
    }

    // ---------- PowerPoint ----------

    [Test]
    public void Pptx_Arabic_ParagraphsRtl_AccentAndFooterMirrored()
    {
        var ltr = SlideXml(TestCultures.De);
        var rtl = SlideXml(Ar);

        var paragraphs = rtl.Descendants(A + "p").Where(p => p.Elements(A + "r").Any()).ToList();
        Assert.That(paragraphs, Is.Not.Empty);
        foreach (var p in paragraphs)
            Assert.That((string?)p.Element(A + "pPr")?.Attribute("rtl"), Is.EqualTo("1"));
        Assert.That(ltr.Descendants(A + "pPr").Any(p => p.Attribute("rtl") != null), Is.False);

        // Formen (ohne die Gruppe des Folienbaums): x gespiegelt an der senkrechten Mittelachse
        static List<XElement> Shapes(XDocument slide) =>
            slide.Descendants(P + "sp").Select(sp => sp.Descendants(A + "xfrm").First()).ToList();
        const long slideWidth = 12192000;
        var l = Shapes(ltr);
        var r = Shapes(rtl);
        Assert.That(r, Has.Count.EqualTo(l.Count));
        for (var i = 0; i < l.Count; i++)
        {
            var x = (long)l[i].Element(A + "off")!.Attribute("x")!;
            var cx = (long)l[i].Element(A + "ext")!.Attribute("cx")!;
            Assert.That((long)r[i].Element(A + "off")!.Attribute("x")!, Is.EqualTo(slideWidth - x - cx), $"Form {i} gespiegelt");
        }

        // Titel am Zeilenanfang = rechts, Foliennummer am Ende = links
        var aligns = rtl.Descendants(A + "pPr").Select(p => (string?)p.Attribute("algn")).Where(a => a != null).ToList();
        Assert.That(aligns, Does.Contain("r").And.Contain("l"));
        Assert.That(aligns.First(), Is.EqualTo("r"));
        Assert.That(aligns.Last(), Is.EqualTo("l"));
    }

    // ---------- Excel ----------

    [Test]
    public void Xlsx_Arabic_SheetRightToLeft_GermanNot()
    {
        Assert.That(SheetXml(Ar), Does.Contain("<sheetView rightToLeft=\"1\" workbookViewId=\"0\">"));
        Assert.That(SheetXml(TestCultures.De), Does.Contain("<sheetView workbookViewId=\"0\">"));
    }

    // ---------- HTML ----------

    [Test]
    public void VideoPlayerHtml_ControlsStayLeftToRight()
    {
        var source = File.ReadAllText(Path.Combine(RepoRoot(), "StudyScope.Infrastructure", "Service", "VideoPlayerHtml.cs"));
        Assert.That(source, Does.Contain("<div class=\\\"ssv-bar\\\" dir=\\\"ltr\\\">"));
        var report = File.ReadAllText(Path.Combine(RepoRoot(), "StudyScope.Infrastructure", "Service", "ReportHtmlExporter.cs"));
        Assert.That(report, Does.Contain("getComputedStyle(deck).direction === 'rtl'"));
    }

    // ---------- Hilfen ----------

    private static byte[] WriteDocx(CultureInfo culture)
    {
        var report = new Report
        {
            Title = "علم الخلية",
            Summary = "نظرة عامة على الخلية (Cell) في 3 أقسام.",
            Template = ReportTemplate.StudyGuide,
            CreatedAt = new DateTime(2026, 12, 1, 10, 0, 0),
            Sections = new List<ReportSection>
            {
                new()
                {
                    Heading = "البنية",
                    Paragraphs = new List<string> { "الخلية هي أصغر وحدة في الحياة." },
                    Bullets = new List<string> { "النواة", "Mitochondria" },
                    Terms = new List<ReportTerm> { new() { Term = "الخلية", Definition = "أصغر وحدة" } },
                    Questions = new List<ReportQuestion> { new() { Question = "ما هو الريبوسوم؟", Answer = "مكان تصنيع البروتين" } },
                    Takeaway = "لا حياة بدون خلية."
                }
            }
        };
        using var stream = new MemoryStream();
        DocxWriter.Write(report, new ReportStudioContent(), culture, stream);
        return stream.ToArray();
    }

    private static XDocument SlideXml(CultureInfo culture)
    {
        var presentation = new PresentationDocument
        {
            Title = "عرض",
            Language = "ar",
            Slides = new List<PresentationSlide>
            {
                new() { Kind = SlideKind.Content, Title = "الخلية", Bullets = new List<string> { "النواة", "DNA في النواة" }, Notes = "ملاحظة" }
            }
        };
        using var stream = new MemoryStream();
        PptxWriter.Write(presentation, culture, stream);
        return XDocument.Parse(ReadZip(stream.ToArray(), "ppt/slides/slide1.xml"));
    }

    private static string SheetXml(CultureInfo culture)
    {
        var table = new DataTableDocument { Title = "مصطلحات", Columns = new List<string> { "المصطلح", "التعريف" } };
        table.Rows.Add(new DataTableRow { Cells = new List<string> { "الخلية", "أصغر وحدة" } });
        using var stream = new MemoryStream();
        XlsxWriter.Write(table, table.Rows, culture, stream);
        return ReadZip(stream.ToArray(), "xl/worksheets/sheet1.xml");
    }

    private static string ReadZip(byte[] data, string name)
    {
        using var zip = new ZipArchive(new MemoryStream(data), ZipArchiveMode.Read);
        using var reader = new StreamReader(zip.GetEntry(name)!.Open());
        return reader.ReadToEnd();
    }

    /// <summary>Reihenfolge laut Schema: in w:pPr steht w:bidi vor w:spacing/w:ind, in w:rPr w:rtl nach w:sz/w:color.</summary>
    private static bool SchemaOrderOk(XDocument document)
    {
        foreach (var pPr in document.Descendants(W + "pPr"))
        {
            var names = pPr.Elements().Select(e => e.Name.LocalName).ToList();
            var bidi = names.IndexOf("bidi");
            if (bidi >= 0 && names.Take(bidi).Any(n => n is "spacing" or "ind" or "jc")) return false;
        }
        foreach (var rPr in document.Descendants(W + "rPr"))
        {
            var names = rPr.Elements().Select(e => e.Name.LocalName).ToList();
            var rtl = names.IndexOf("rtl");
            if (rtl >= 0 && names.Skip(rtl + 1).Any(n => n is "b" or "bCs" or "color" or "sz" or "szCs" or "u")) return false;
        }
        return true;
    }

    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "StudyScope.slnx")))
            dir = dir.Parent;
        return dir?.FullName ?? throw new DirectoryNotFoundException("StudyScope.slnx nicht gefunden");
    }
}
