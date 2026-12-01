using System.Globalization;
using System.IO.Compression;
using StudyScope.Core.Common;
using StudyScope.Core.Localization;
using StudyScope.Core.Models;
using StudyScope.Infrastructure.Services;
using StudyScope.Tests.Common;
using StudyScope.ViewModels;
using StudyScope.ViewModels.Mindmap;

namespace StudyScope.Tests.Localization;

/// <summary>
/// Chinesisch (vereinfacht) und Japanisch – Text ohne Leerzeichen (Welle 4): Sprecheinheiten, Abschnitte, Suche mit
/// Zeichenpaaren, Spracherkennung über die Schrift, Umbruch mit Kinsoku, Breitenschätzung, Datumsformen, Sprachwahl,
/// Schriften in Word/PowerPoint/MP4. Texte ohne CJK-Zeichen bleiben unverändert (bestehende Tests).
/// </summary>
[TestFixture]
public class CjkTextTests
{
    private const string Zh = "细胞是生命的基本单位。细胞核里有遗传物质，线粒体为细胞提供能量。";
    private const string Ja = "細胞は生命の基本的な単位です。細胞核には遺伝物質があり、ミトコンドリアがエネルギーを作ります。";

    // ---------- Zählen ----------

    [Test]
    public void SpeechUnits_CountCharactersAsHalfWords()
    {
        Assert.That(CjkText.SpeechUnits("细胞是生命的基本单位"), Is.EqualTo(5));
        Assert.That(CjkText.SpeechUnits("DNA是遗传物质"), Is.EqualTo(4), "1 Wort + 6 Zeichen × ½ = 4");
        Assert.That(AudioScriptFormats.CountWords("Die Zelle ist klein."), Is.EqualTo(4), "ohne CJK wie bisher");
        Assert.That(AudioScriptFormats.CountWords(Zh), Is.EqualTo(CjkText.SpeechUnits(Zh)));
        // 270 Zeichen ≈ 1 Minute bei 135 Wörtern je Minute
        Assert.That(AudioScriptFormats.EstimateMinutes(AudioScriptFormats.CountWords(new string('字', 270))), Is.EqualTo(1).Within(0.01));
    }

    [Test]
    public void Chunks_ChineseSplitAtSentencesWithinLimit_TextUnchanged()
    {
        var text = string.Concat(Enumerable.Repeat(Zh, 30)); // ≈ 990 Zeichen ohne Leerzeichen
        var chunks = DocumentService.SplitIntoChunks(text, 100); // 100 Wörter ≈ 200 Zeichen
        Assert.That(chunks.Count, Is.GreaterThan(3));
        Assert.That(string.Concat(chunks), Is.EqualTo(text), "nichts verloren, keine Leerzeichen eingefügt");
        Assert.That(chunks.Take(chunks.Count - 1).All(c => c.EndsWith('。')), Is.True, "Schnitt nach Satzende");
        Assert.That(chunks.All(c => CjkText.SpeechUnits(c) <= 100), Is.True);
    }

    [Test]
    public void Chunks_LongSentenceWithoutPunctuation_IsCutHard()
    {
        var text = new string('字', 1000);
        var chunks = DocumentService.SplitIntoChunks(text, 100);
        Assert.That(string.Concat(chunks), Is.EqualTo(text));
        Assert.That(chunks.All(c => c.Length <= 200), Is.True);
    }

    // ---------- Suche ----------

    [Test]
    public void SearchTerms_ArePairs_HiraganaOnlyPairsDropped()
    {
        Assert.That(CjkText.SearchTerms("细胞核"), Is.EqualTo(new[] { "细胞", "胞核" }));
        Assert.That(CjkText.SearchTerms("核"), Is.EqualTo(new[] { "核" }));
        Assert.That(CjkText.SearchTerms("dna是"), Is.EqualTo(new[] { "dna", "是" }));
        Assert.That(CjkText.SearchTerms("のです"), Is.Empty, "nur Hiragana: Partikeln/Endungen");
        Assert.That(CjkText.SearchTerms("zelle"), Is.EqualTo(new[] { "zelle" }));
    }

    [Test]
    public void ChatSearch_FindsChineseAndJapaneseChunks()
    {
        var words = ChatViewModel.ExtractSearchWords("细胞核里有什么？");
        Assert.That(words, Does.Contain("细胞").And.Contain("胞核"));

        var chunks = new List<string> { "天气很好，我们去公园。", Zh, Ja };
        Assert.That(ChatViewModel.GetMostRelevantChunks("线粒体提供能量", chunks, 1), Is.EqualTo(new[] { Zh }));
        Assert.That(ChatViewModel.GetMostRelevantChunks("ミトコンドリアのエネルギー", chunks, 1), Is.EqualTo(new[] { Ja }));
    }

    [Test]
    public void Keywords_ForChunkSelection_IncludeCjkPairs()
    {
        var keywords = ChunkSelector.Keywords("线粒体，能量");
        Assert.That(keywords, Does.Contain("线粒").And.Contain("能量"));
        Assert.That(ChunkSelector.Score(Zh, keywords), Is.GreaterThan(0));
    }

    // ---------- Spracherkennung ----------

    [Test]
    public void LanguageGuess_ByScript()
    {
        Assert.That(LanguageGuess.Guess(new[] { Zh }), Is.EqualTo("zh"));
        Assert.That(LanguageGuess.Guess(new[] { Ja }), Is.EqualTo("ja"));
        Assert.That(LanguageGuess.GuessByScript(new[] { "Die Zelle ist die kleinste Einheit des Lebens, sagt man." }), Is.Null);
        Assert.That(LanguageGuess.GuessByScript(new[] { "短" }), Is.Null, "zu wenig Zeichen");
        Assert.That(LanguageGuess.GuessByScript(new[] { "Eine lange deutsche Erklärung über Zellen mit einem Wort 细胞 dazwischen und noch mehr Text." }), Is.Null,
            "einzelne Schriftzeichen in lateinischem Text entscheiden nicht");
    }

    // ---------- Umbruch ----------

    [Test]
    public void Kinsoku_NoBreakBeforeClosingOrAfterOpening()
    {
        var pieces = CjkText.BreakablePieces("他说：「你好。」然后（笑）走了。");
        Assert.That(string.Concat(pieces), Is.EqualTo("他说：「你好。」然后（笑）走了。"));
        Assert.That(pieces.Any(p => p.Length > 0 && CjkText.NoBreakBefore.Contains(p[0])), Is.False, "kein Stück beginnt mit 。」）：");
        Assert.That(pieces.Any(p => p.Length > 0 && CjkText.NoBreakAfter.Contains(p[^1])), Is.False, "kein Stück endet mit 「（");
        Assert.That(CjkText.BreakablePieces("DNA 是 genetic material"), Is.EqualTo(new[] { "DNA ", "是 ", "genetic ", "material" }));
    }

    [Test]
    public void SlideWrap_BreaksBetweenCharacters_RespectingKinsoku()
    {
        var m = new FixedWidth(10);
        var text = "细胞是生命的基本单位，细胞核里有遗传物质。";
        var lines = SlideFrameLayout.Wrap(text, 100, 20, false, m);
        Assert.That(lines.Count, Is.GreaterThan(1));
        Assert.That(string.Concat(lines), Is.EqualTo(text));
        Assert.That(lines.All(l => l.Length <= 10 || CjkText.NoBreakBefore.Contains(l[^1])), Is.True);
        Assert.That(lines.Skip(1).Any(l => "，。".Contains(l[0])), Is.False, "keine Zeile beginnt mit Satzzeichen");
        // lateinische Wörter bleiben auch im gemischten Text ganz
        var mixed = SlideFrameLayout.Wrap("细胞核含有 Desoxyribonukleinsäure 和蛋白质", 120, 20, false, m);
        Assert.That(mixed, Has.Some.Contains("Desoxyribon"));
    }

    // ---------- Breiten ----------

    [Test]
    public void MindmapAndPowerPoint_CountCjkWider()
    {
        Assert.That(MindmapLayout.EstimateWidth("细胞核遗传"), Is.GreaterThan(MindmapLayout.EstimateWidth("Zelle")));
        var title = new string('长', 40);
        var truncated = MindmapLayout.Truncate(title, MindmapLayout.MaxNodeWidth);
        Assert.That(truncated, Does.EndWith("…"));
        Assert.That(MindmapLayout.EstimateWidth(truncated), Is.LessThanOrEqualTo(MindmapLayout.MaxNodeWidth));

        var latin = PptxWriter.FitBulletSize(Enumerable.Repeat(new string('a', 60), 6).ToList());
        var cjk = PptxWriter.FitBulletSize(Enumerable.Repeat(new string('字', 60), 6).ToList());
        Assert.That(cjk, Is.LessThan(latin));
    }

    // ---------- Datum ----------

    [TestCase("2026年12月1日", 2026.9)]
    [TestCase("1789年7月14日", 1789.5)]
    [TestCase("1789年7月", 1789.5)]
    [TestCase("1789年", 1789)]
    [TestCase("1980年代", 1980)]
    [TestCase("约1800年", 1800)]
    [TestCase("1800年頃", 1800)]
    [TestCase("19世纪", 1800)]
    [TestCase("19世紀", 1800)]
    [TestCase("公元前500年", -500)]
    [TestCase("紀元前500年", -500)]
    [TestCase("公元1066年", 1066)]
    [TestCase("西暦2026年", 2026)]
    public void DataTable_CjkDates(string text, double approx)
    {
        Assert.That(DataTableValues.TryParseDateKey(text, out var key), Is.True, text);
        Assert.That(key, Is.EqualTo(approx).Within(0.5), text);
    }

    // ---------- Sprache, Kennungen ----------

    [TestCase("zh-TW")]
    [TestCase("zh-HK")]
    [TestCase("zh-Hant")]
    public void TraditionalChineseSystem_GetsEnglish(string installed) =>
        Assert.That(UiLanguage.Resolve(null, CultureInfo.GetCultureInfo(installed), new[] { "de", "en", "zh", "ja" }).Name, Is.EqualTo("en"));

    [Test]
    public void SimplifiedChineseAndJapanese_AreResolved()
    {
        Assert.That(UiLanguage.Resolve(null, CultureInfo.GetCultureInfo("zh-CN"), new[] { "de", "en", "zh" }).Name, Is.EqualTo("zh-CN"));
        Assert.That(UiLanguage.Resolve(null, CultureInfo.GetCultureInfo("ja-JP"), new[] { "de", "en", "ja" }).Name, Is.EqualTo("ja-JP"));
        Assert.That(UiLanguage.Resolve("zh", CultureInfo.GetCultureInfo("zh-TW"), new[] { "de", "en", "zh" }).Name, Is.EqualTo("zh"),
            "von Hand gewählt geht es auch auf traditionellen Systemen");
        Assert.That(UiLanguage.NativeName("zh"), Is.EqualTo("中文（简体）"));
        Assert.That(UiLanguage.NativeName("ja"), Is.EqualTo("日本語"));
        Assert.That(CultureScope.HtmlLanguageTag(CultureInfo.GetCultureInfo("zh")), Is.EqualTo("zh-Hans"));
        Assert.That(CultureScope.SpecificLanguageTag(CultureInfo.GetCultureInfo("zh")), Is.EqualTo("zh-CN"));
    }

    [Test]
    public void SpokenPrompt_LengthInCharacters_ForChineseAndJapanese()
    {
        Assert.That(ResultLanguage.WordsToCharacters("Länge: etwa 400 Wörter (ca. 3 Minuten Sprechzeit)."), Does.Contain("etwa 800 Zeichen"));
        var de = ResultLanguage.ApplyToSpokenPrompt("Länge: etwa 400 Wörter.", CultureInfo.GetCultureInfo("de"));
        Assert.That(de, Does.Contain("400 Wörter"));
        Assert.That(ResultLanguage.ApplyToSpokenPrompt("Länge: etwa 400 Wörter.", CultureInfo.GetCultureInfo("ja")), Does.Contain("800 Zeichen"));
    }

    // ---------- Schriften in Exporten ----------

    [Test]
    public void Word_EastAsiaFontAndLanguage()
    {
        string Styles(string culture)
        {
            using var stream = new MemoryStream();
            DocxWriter.Write(new Report { Title = "T", CreatedAt = new DateTime(2026, 12, 1) }, new ReportStudioContent(), CultureInfo.GetCultureInfo(culture), stream);
            using var zip = new ZipArchive(new MemoryStream(stream.ToArray()));
            using var r = new StreamReader(zip.GetEntry("word/styles.xml")!.Open());
            return r.ReadToEnd();
        }
        Assert.That(Styles("zh"), Does.Contain("w:eastAsia=\"Microsoft YaHei\"").And.Contain("w:eastAsia=\"zh-CN\""));
        Assert.That(Styles("ja"), Does.Contain("w:eastAsia=\"Yu Gothic\"").And.Contain("w:eastAsia=\"ja-JP\""));
        Assert.That(Styles("de"), Does.Contain("w:eastAsia=\"Calibri\"").And.Not.Contain("w:eastAsia=\"de"));
    }

    [Test]
    public void PowerPoint_EastAsiaFont()
    {
        string Slide(string culture)
        {
            var p = new PresentationDocument { Title = "T", Slides = { new PresentationSlide { Title = "细胞", Bullets = { "细胞核" } } } };
            using var stream = new MemoryStream();
            PptxWriter.Write(p, CultureInfo.GetCultureInfo(culture), stream);
            using var zip = new ZipArchive(new MemoryStream(stream.ToArray()));
            using var r = new StreamReader(zip.GetEntry("ppt/slides/slide1.xml")!.Open());
            return r.ReadToEnd();
        }
        Assert.That(Slide("zh"), Does.Contain("<a:ea typeface=\"Microsoft YaHei\"/>"));
        Assert.That(Slide("ja"), Does.Contain("<a:ea typeface=\"Yu Gothic\"/>"));
        Assert.That(Slide("de"), Does.Not.Contain("<a:ea "));
    }

    [Test]
    public void Mp4_FallbackFontFollowsLanguage()
    {
        var (ok, error) = SlideRasterizerLoader.Probe();
        if (!ok) IntegrationRequirement.Unavailable($"SkiaSharp ist hier nicht lauffähig: {error}");
        using var zh = SlideRasterizerLoader.Create("zh");
        using var ja = SlideRasterizerLoader.Create("ja");
        var zhFont = zh.FamilyFor('骨');
        var jaFont = ja.FamilyFor('骨');
        if (zhFont == null || jaFont == null)
            Assert.Ignore("Keine CJK-Schrift auf diesem System (Linux: fonts-noto-cjk).");
        TestContext.Out.WriteLine($"zh: {zhFont}, ja: {jaFont}");
        Assert.That(zhFont, Is.Not.EqualTo(jaFont), "chinesische und japanische Zeichenformen aus verschiedenen Schriften");
    }

    private sealed class FixedWidth(double charWidth) : ISlideTextMeasurer
    {
        public double Width(string text, double sizePx, bool bold) => (text ?? string.Empty).Length * charWidth;
        public double Ascent(double sizePx, bool bold) => sizePx * 0.8;
        public double Descent(double sizePx, bool bold) => sizePx * 0.2;
        public string Clean(string text) => text;
    }
}
