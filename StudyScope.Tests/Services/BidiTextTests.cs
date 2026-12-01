using StudyScope.Infrastructure.Services;

namespace StudyScope.Tests.Services;

/// <summary>
/// Anzeigereihenfolge gemischter Texte im MP4-Export (UAX #9 über den Bidi-Kern aus RichTextKit). <c>VisualString</c>
/// zeigt die Zeichen von links nach rechts; rechts-nach-links-Abschnitte erscheinen dabei zeichenweise umgekehrt
/// (unverbunden – die Buchstabenformen und die Spiegelung der Klammern macht danach HarfBuzz).
/// Erwartungen wie in Browsern (WebView2/Chromium), damit Video und App gleich aussehen.
/// </summary>
[TestFixture]
public class BidiTextTests
{
    [Test]
    public void Brackets_AroundLatinTerm_BelongToTheArabicRun_AndAreMirroredByShaping()
    {
        const string text = "الخلية (Cell) مهمة";
        var levels = BidiText.Levels(text, rightToLeft: true);
        Assert.That(levels[text.IndexOf('(')], Is.EqualTo(1), "„(“ auf rechts-nach-links-Ebene → HarfBuzz spiegelt");
        Assert.That(levels[text.IndexOf(')')], Is.EqualTo(1));
        Assert.That(levels[text.IndexOf('C')], Is.EqualTo(2));
        // logisch „(“ … „)“ erscheint visuell als „)Cell(“, nach der Spiegelung also „(Cell)“
        Assert.That(BidiText.VisualString(text, true), Is.EqualTo("ةمهم )Cell( ةيلخلا"));
    }

    [Test]
    public void Brackets_InLeftToRightText_StayUnmirrored()
    {
        const string text = "Die Zelle (الخلية) lebt";
        var levels = BidiText.Levels(text, rightToLeft: false);
        Assert.That(levels[text.IndexOf('(')], Is.EqualTo(0));
        Assert.That(levels[text.IndexOf(')')], Is.EqualTo(0));
        Assert.That(BidiText.VisualString(text, false), Is.EqualTo("Die Zelle (ةيلخلا) lebt"));
    }

    [Test]
    public void Punctuation_AtDirectionChange_FollowsTheParagraph()
    {
        // Satzpunkt nach einem lateinischen Begriff am Ende eines arabischen Satzes steht ganz links
        Assert.That(BidiText.VisualString("يحتوي على DNA.", true), Is.EqualTo(".DNA ىلع يوتحي"));
        // umgekehrt: arabisches Wort am Ende eines deutschen Satzes, Punkt bleibt rechts
        Assert.That(BidiText.VisualString("Das Wort الخلية.", false), Is.EqualTo("Das Wort ةيلخلا."));
        // Doppelpunkt und Komma zwischen arabischen Wörtern bleiben im arabischen Abschnitt
        Assert.That(BidiText.VisualRuns("النواة: مركز، تحكم", true), Has.Count.EqualTo(1));
    }

    [Test]
    public void Numbers_WithPercentAndUnits_StayReadable()
    {
        // Zahl nach arabischen Buchstaben ist eine „arabische Zahl“ (W2); das Prozentzeichen steht dann wie im Arabischen
        // üblich (und im Browser) links von der Zahl: „%25“. Die Ziffern selbst bleiben in Leserichtung „25“.
        Assert.That(BidiText.VisualString("بنسبة 25% تقريبا", true), Is.EqualTo("ابيرقت %25 ةبسنب"));
        // in deutschem Text bleibt „25 %“ unverändert
        Assert.That(BidiText.VisualString("etwa 25% der Zellen", false), Is.EqualTo("etwa 25% der Zellen"));
        Assert.That(BidiText.VisualString("القيمة 3.5 فقط", true), Is.EqualTo("طقف 3.5 ةميقلا"));
        Assert.That(BidiText.VisualString("العدد 1,250 خلية", true), Is.EqualTo("ةيلخ 1,250 ددعلا"));
        // Zahl + lateinische Einheit in arabischem Satz: wie im Browser „kg 5“ (Zahl und Einheit sind getrennte Abschnitte)
        Assert.That(BidiText.VisualString("الكتلة 5 kg", true), Is.EqualTo("kg 5 ةلتكلا"));
        var runs = BidiText.VisualRuns("بنسبة 25% تقريبا", true);
        Assert.That(runs.Single(r => !r.RightToLeft).Length, Is.EqualTo(2), "„25“ als ein Abschnitt, Ziffern nicht umgekehrt");
    }

    [Test]
    public void LatinTerm_AtLineStartAndEnd()
    {
        // logisch am Anfang → rechts außen; logisch am Ende → links außen
        Assert.That(BidiText.VisualString("DNA في النواة", true), Is.EqualTo("ةاونلا يف DNA"));
        Assert.That(BidiText.VisualString("النواة تحتوي DNA", true), Is.EqualTo("DNA يوتحت ةاونلا"));
        var runs = BidiText.VisualRuns("DNA في النواة", true);
        Assert.That(runs.Last().RightToLeft, Is.False, "DNA steht rechts (letzter Abschnitt von links)");
    }

    [Test]
    public void LineBreak_InsideLatinIsland_EachLineOrderedOnItsOwn()
    {
        var measurer = new FixedWidth(10);
        const string text = "الخلية تحتوي Mitochondrial DNA Ribosome";
        var lines = SlideFrameLayout.Wrap(text, 200, 20, false, measurer);
        Assert.That(lines, Is.EqualTo(new[] { "الخلية تحتوي", "Mitochondrial DNA", "Ribosome" }));

        Assert.That(BidiText.VisualString(lines[0], true), Is.EqualTo("يوتحت ةيلخلا"));
        Assert.That(BidiText.VisualString(lines[1], true), Is.EqualTo("Mitochondrial DNA"), "Insel bleibt links nach rechts lesbar");
        Assert.That(BidiText.VisualRuns(lines[1], true).All(r => r.Level == 2), Is.True);
    }

    [Test]
    public void TrailingSpace_GoesToParagraphLevel_AndEmptyTextHasNoRuns()
    {
        var levels = BidiText.Levels("DNA ", true);
        Assert.That(levels[3], Is.EqualTo(1));
        Assert.That(BidiText.VisualRuns(string.Empty, true), Is.Empty);
        Assert.That(BidiText.VisualRuns("Zelle und Kern", false), Has.Count.EqualTo(1));
        Assert.That(BidiText.VisualRuns("Zelle und Kern", false)[0].Level, Is.EqualTo(0));
    }

    [Test]
    public void Emoji_AndSurrogates_KeepTheirPosition()
    {
        Assert.That(BidiText.VisualString("الخلية 🧬", true), Is.EqualTo("🧬 ةيلخلا"));
        Assert.That(BidiText.Levels("🧬", true), Has.Length.EqualTo(2));
    }

    private sealed class FixedWidth(double charWidth) : ISlideTextMeasurer
    {
        public double Width(string text, double sizePx, bool bold) => text.Length * charWidth;
        public double Ascent(double sizePx, bool bold) => sizePx * 0.8;
        public double Descent(double sizePx, bool bold) => sizePx * 0.2;
        public string Clean(string text) => text;
    }
}
