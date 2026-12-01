using StudyScope.Core.Models;
using StudyScope.Infrastructure.Services;
using StudyScope.Tests.Common;

namespace StudyScope.Tests.Services;

/// <summary>
/// MP4-Export auf Arabisch: Folien gespiegelt wie in der App, Text mit HarfBuzz geformt (verbundene Buchstaben,
/// gespiegelte Klammern) und in der richtigen Reihenfolge gezeichnet. Layout-Tests ohne Skia, Zeichnen mit echtem Skia
/// (in der CI Pflicht, siehe IntegrationRequirement).
/// </summary>
[TestFixture]
public class RightToLeftMp4Tests
{
    private sealed class FixedMeasurer : ISlideTextMeasurer
    {
        public double Width(string text, double sizePx, bool bold) => (text ?? string.Empty).Length * 0.5 * sizePx;
        public double Ascent(double sizePx, bool bold) => 0.8 * sizePx;
        public double Descent(double sizePx, bool bold) => 0.2 * sizePx;
        public string Clean(string text) => text ?? string.Empty;
    }

    private static readonly FixedMeasurer Fixed = new();

    private static PresentationSlide Content() => new()
    {
        Title = "الخلية",
        Bullets = { "النواة تحتوي على DNA", "الميتوكوندريا (Mitochondria) تنتج الطاقة بنسبة 90%" }
    };

    [Test]
    public void Layout_RightToLeft_IsTheMirrorOfLeftToRight()
    {
        var ltr = SlideFrameLayout.Compute(Content(), 2, 5, "علم الأحياء", Fixed);
        var rtl = SlideFrameLayout.Compute(Content(), 2, 5, "علم الأحياء", Fixed, rightToLeft: true);

        Assert.That(rtl.IsRightToLeft, Is.True);
        Assert.That(ltr.IsRightToLeft, Is.False);
        Assert.That(rtl.Lines, Has.Count.EqualTo(ltr.Lines.Count));
        for (var i = 0; i < ltr.Lines.Count; i++)
        {
            var (l, r) = (ltr.Lines[i], rtl.Lines[i]);
            Assert.That(r.Text, Is.EqualTo(l.Text));
            Assert.That(r.Baseline, Is.EqualTo(l.Baseline));
            Assert.That(r.X, Is.EqualTo(1920 - l.X).Within(1e-9));
            Assert.That(r.AlignRight, Is.EqualTo(!l.AlignRight));
            Assert.That(r.RightToLeft, Is.True);
            Assert.That(l.RightToLeft, Is.False);
        }

        // Akzentbalken rechts, Aufzählungspunkt rechts vom Text, Foliennummer links
        var accent = rtl.Rects.Single();
        Assert.That(accent.X + accent.Width, Is.EqualTo(1920 - 5.6 * 19.2).Within(1e-6));
        var bullet = rtl.Lines.First(l => l.Text == "•");
        var bulletText = rtl.Lines.First(l => l.Bullet == 0 && l.Text != "•");
        Assert.That(bullet.X, Is.GreaterThan(bulletText.X), "Punkt rechts vom (rechtsbündigen) Text");
        var number = rtl.Lines.Single(l => l.Text == "2 / 5");
        Assert.That(number.AlignRight, Is.False);
        Assert.That(number.X, Is.EqualTo(5.6 * 19.2).Within(1e-6));
    }

    [Test]
    public void TitleSlide_RightToLeft_Mirrored()
    {
        var slide = new PresentationSlide { Kind = SlideKind.Title, Title = "علم الخلية", Subtitle = "مقدمة" };
        var rtl = SlideFrameLayout.Compute(slide, 1, 1, null, Fixed, rightToLeft: true);
        Assert.That(rtl.Lines.All(l => l.AlignRight && l.RightToLeft), Is.True);
        Assert.That(rtl.Rects.Single().X + rtl.Rects.Single().Width, Is.EqualTo(1920 - 5.6 * 19.2).Within(1e-6));
    }

    [TestCase("ar", true)]
    [TestCase("de", false)]
    [TestCase("en", false)]
    public void VideoLanguage_DecidesDirection(string language, bool expected) =>
        Assert.That(VideoMp4Exporter.IsRightToLeft(language), Is.EqualTo(expected));

    // ---------- mit echtem Skia/HarfBuzz ----------

    private static void RequireSkia()
    {
        var (ok, error) = SlideRasterizerLoader.Probe();
        if (!ok) IntegrationRequirement.Unavailable($"SkiaSharp/HarfBuzz ist hier nicht lauffähig: {error}");
    }

    [Test]
    public void Shaping_ConnectsArabicLetters()
    {
        RequireSkia();
        using var renderer = SlideRasterizerLoader.Create();
        var alone = renderer.Glyphs("ب", rightToLeft: true);
        var three = renderer.Glyphs("ببب", rightToLeft: true);
        Assert.That(alone, Has.Length.EqualTo(1));
        Assert.That(three, Has.Length.EqualTo(3));
        // Anfangs-, Mittel- und Endform unterscheiden sich von der allein stehenden Form
        Assert.That(three.Distinct().Count(), Is.EqualTo(3), "drei verschiedene Kontextformen");
        Assert.That(three, Has.None.EqualTo(alone[0]));
    }

    [Test]
    public void Shaping_MirrorsBracketsInRightToLeftRuns()
    {
        RequireSkia();
        using var renderer = SlideRasterizerLoader.Create();
        var open = renderer.Glyphs("(", rightToLeft: false).Single();
        var close = renderer.Glyphs(")", rightToLeft: false).Single();
        // „الخلية (Cell)“ – die Klammern liegen auf der arabischen Ebene und erscheinen gespiegelt
        var glyphs = renderer.Glyphs("الخلية (Cell)", rightToLeft: true);
        var cell = renderer.Glyphs("Cell", rightToLeft: false);
        var index = IndexOf(glyphs, cell);
        Assert.That(index, Is.GreaterThan(0), "„Cell“ als zusammenhängende Glyphenfolge in Leserichtung");
        Assert.That(glyphs[index - 1], Is.EqualTo(open), "links von „Cell“ steht „(“ (logisch die schließende Klammer)");
        Assert.That(glyphs[index + cell.Length], Is.EqualTo(close));
        Assert.That(index, Is.EqualTo(1), "„)“ … ganz links, Arabisch rechts");
    }

    [Test]
    public void Render_RightToLeftSlide_TextIsRightAligned()
    {
        RequireSkia();
        using var renderer = SlideRasterizerLoader.Create();
        var slide = new PresentationSlide { Title = "الخلية", Bullets = { "النواة" } };
        var layout = SlideFrameLayout.Compute(slide, 1, 2, "عرض", renderer, rightToLeft: true);
        using var bitmap = renderer.Render(new VideoFrameState(0, new[] { 1.0 }, -1, Array.Empty<double>(), 1), _ => layout, 1920, 1080);

        var line = layout.Lines.First(l => l.Bullet == 0 && l.Text != "•");
        var y = (int)Math.Round(line.Baseline - line.Size * 0.3);
        var inked = Enumerable.Range(0, 1920).Where(x => bitmap.GetPixel(x, y).Red < 160).ToList();
        Assert.That(inked, Is.Not.Empty);
        Assert.That(inked.Max(), Is.GreaterThan(1920 - 6 * 19.2 - 4 * 19.2), "Text endet rechts beim Einzug");
        Assert.That(inked.Min(), Is.GreaterThan(1920 / 2), "linke Hälfte der Zeile bleibt frei");
    }

    private static int IndexOf(uint[] haystack, uint[] needle)
    {
        for (var i = 0; i + needle.Length <= haystack.Length; i++)
            if (haystack.AsSpan(i, needle.Length).SequenceEqual(needle)) return i;
        return -1;
    }
}
