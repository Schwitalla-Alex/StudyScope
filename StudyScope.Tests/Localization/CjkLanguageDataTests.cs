using StudyScope.Core.Common;
using StudyScope.Core.Localization;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Models;
using StudyScope.ViewModels;
using StudyScope.ViewModels.Audio;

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
}
