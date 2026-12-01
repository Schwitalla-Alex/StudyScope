using StudyScope.Core.Common;
using StudyScope.Core.Localization;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Models;
using StudyScope.ViewModels;
using StudyScope.ViewModels.Audio;
using StudyScope.ViewModels.Mindmap;
using StudyScope.Infrastructure.Services;
using System.Globalization;
using System.IO.Compression;

namespace StudyScope.Tests.Localization;

/// <summary>Sprachdaten Chinesisch/Japanisch (Welle 4): Stoppwörter, Systemstimmen, Abkürzungen, Spaltentrenner, keine Offline-Stimme.</summary>
[TestFixture]
public class CjkLanguageDataTests
{
    [Test]
    public void StopWords_RemoveFunctionPairsFromChineseSearch()
    {
        var words = ChatViewModel.ExtractSearchWords("我们可以通过线粒体了解能量");
        Assert.That(words, Does.Contain("线粒").And.Contain("能量"));
        Assert.That(words, Does.Not.Contain("我们").And.Not.Contain("可以").And.Not.Contain("通过"));
    }

    [Test]
    public void StopWords_JapaneseKanjiFunctionWords()
    {
        Assert.That(ChatViewModel.ExtractSearchWords("この場合の細胞"), Does.Contain("細胞").And.Not.Contain("場合"));
    }

    [TestCase("Microsoft Huihui - Chinese (Simplified, PRC)", "zh", "female")]
    [TestCase("Microsoft Kangkang - Chinese (Simplified, PRC)", "zh", "male")]
    [TestCase("Microsoft Haruka - Japanese (Japan)", "ja", "female")]
    [TestCase("Microsoft Ichiro - Japanese (Japan)", "ja", "male")]
    public void Voices_KnownWithGender(string voice, string language, string gender)
    {
        Assert.That(VoiceNames.Entries(language), Is.Not.Empty);
        Assert.That(SystemVoiceRules.GuessGender(new SpeechVoice(voice, voice, language)),
            Is.EqualTo(gender == "female" ? VoiceGender.Female : VoiceGender.Male));
    }

    [Test]
    public void Abbreviations_UnitsSpokenInLanguage()
    {
        Assert.That(SpokenAbbreviations.Entries("zh"), Is.Not.Empty);
        Assert.That(SpokenAbbreviations.Entries("ja"), Is.Not.Empty);
    }

    [Test]
    public void DataTable_CustomColumns_SplitAtIdeographicComma()
    {
        Assert.That(DataTableViewModel.ParseColumns("税の種類、税率、例"), Is.EqualTo(new[] { "税の種類", "税率", "例" }));
        Assert.That(DataTableViewModel.ParseColumns("名称，定义；例子"), Is.EqualTo(new[] { "名称", "定义", "例子" }));
    }

    [TestCase("zh")]
    [TestCase("ja")]
    public void NoOfflineVoice_ForChineseAndJapanese(string language) =>
        Assert.That(PiperCatalog.VoicesFor(language), Is.Empty, "zh: Qualitätsprobe 01.12.2026 nicht bestanden; ja: keine zulässige Stimme");

    [TestCase("zh", "Chinesisch")]
    [TestCase("ja", "Japanisch")]
    public void PromptLanguageName(string code, string german) =>
        Assert.That(LanguageData.Info(code, "german"), Is.EqualTo(german));

    // ---------- Befunde der Sichtprüfung ----------

    [TestCase("卡尔文循环")]
    [TestCase("カルビン回路")]
    public void Mindmap_CjkTitleSizedForItself_IsNotTruncated(string title) =>
        Assert.That(MindmapLayout.Truncate(title, MindmapLayout.EstimateWidth(title)), Is.EqualTo(title));

    [TestCase("zh")]
    [TestCase("ja")]
    public void OfflineVoice_LanguageWithoutVoice_SaidFirst_NotDownload(string language)
    {
        var manager = new PiperVoiceManager(Path.Combine(TestDataSandbox.Directory, "piper-" + language));
        if (manager.Engine == null) Assert.Ignore("Plattform ohne Offline-Stimme");
        Assert.That(manager.ProblemFor(language), Is.EqualTo(OfflineVoiceProblem.LanguageNotSupported));
    }

    [TestCase("zh", "Microsoft YaHei")]
    [TestCase("ja", "Yu Gothic")]
    [TestCase("de", "Calibri")]
    public void Xlsx_FontFollowsLanguage_AndCjkColumnsWider(string culture, string font)
    {
        var table = new DataTableDocument { Title = "T", Columns = new List<string> { "名称", "Name" } };
        table.Rows.Add(new DataTableRow { Cells = new List<string> { "二〇二六年十二月一日的细胞核", "abcdefghijklmn" } });
        using var stream = new MemoryStream();
        XlsxWriter.Write(table, table.Rows, CultureInfo.GetCultureInfo(culture), stream);
        using var zip = new ZipArchive(new MemoryStream(stream.ToArray()));
        string Read(string n) { using var r = new StreamReader(zip.GetEntry(n)!.Open()); return r.ReadToEnd(); }
        Assert.That(Read("xl/styles.xml"), Does.Contain($"<name val=\"{font}\"/>"));
        var widths = System.Text.RegularExpressions.Regex.Matches(Read("xl/worksheets/sheet1.xml"), "width=\"([0-9.]+)\"").Select(m => double.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture)).ToList();
        Assert.That(widths[0], Is.GreaterThan(widths[1]), "14 CJK-Zeichen breiter als 14 lateinische");
    }

    [Test, SetUICulture("zh")]
    public void ExportSources_UseLanguageListSeparator() =>
        Assert.That(ExportNames.Sources(new[] { "细胞.txt", "光合作用.txt" }), Does.Contain("细胞.txt、光合作用.txt"));
}
