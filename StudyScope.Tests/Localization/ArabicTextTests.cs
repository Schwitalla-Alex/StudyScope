using System.Globalization;
using StudyScope.Core.Common;
using StudyScope.Infrastructure.Services;
using StudyScope.ViewModels;

namespace StudyScope.Tests.Localization;

/// <summary>
/// Arabisch (Welle 3): Suche ohne Vokalzeichen und mit einheitlichem Alef, Spracherkennung, Stoppwörter und die
/// Vokalisierungsregel für Sprechtexte (Offline-Stimme clartts braucht Taschkil).
/// </summary>
[TestFixture]
public class ArabicTextTests
{
    [Test]
    public void Fold_RemovesTashkilAndTatweel_AndUnifiesAlef()
    {
        Assert.That(SearchText.Fold("الْخَلِيَّةُ"), Is.EqualTo("الخلية"));
        Assert.That(SearchText.Fold("أصغر إلى آخر"), Is.EqualTo("اصغر الي اخر"));
        Assert.That(SearchText.Fold("عـــلم"), Is.EqualTo("علم"));
        Assert.That(SearchText.Fold("Zelle ÄRGER"), Is.EqualTo("zelle ärger"), "andere Schriften nur kleingeschrieben");
        Assert.That(SearchText.Fold(null), Is.Empty);
    }

    [Test]
    public void ChatSearch_FindsVocalizedChunk_AndIgnoresStopWords()
    {
        var words = ChatViewModel.ExtractSearchWords("ما هي الخلية في علم الأحياء؟");
        Assert.That(words, Does.Contain("الخلية").And.Contain("علم").And.Contain("الاحياء"));
        Assert.That(words, Does.Not.Contain("في").And.Not.Contain("هي"));

        var chunks = new List<string> { "النص الأول عن الطقس.", "الْخَلِيَّةُ هِيَ أَصْغَرُ وَحْدَةٍ فِي عِلْمِ الْأَحْيَاءِ." };
        Assert.That(ChatViewModel.GetMostRelevantChunks("ما هي الخلية؟", chunks, 1), Is.EqualTo(new[] { chunks[1] }));
    }

    [Test]
    public void Keywords_SplitAtArabicPunctuation()
    {
        var keywords = ChunkSelector.Keywords("الخلية، النواة؛ الميتوكوندريا؟");
        Assert.That(keywords, Is.EquivalentTo(new[] { "الخلية", "النواة", "الميتوكوندريا" }));
        Assert.That(ChunkSelector.Score("وَالْخَلِيَّةُ وَالنَّوَاةُ", keywords), Is.EqualTo(2), "Vorsilbe و stört den Teilstring-Abgleich nicht");
    }

    [Test]
    public void LanguageGuess_RecognizesArabic_AlsoVocalized()
    {
        Assert.That(LanguageGuess.Guess(new[] { "هذا النص عن الخلية التي هي أصغر وحدة في علم الأحياء، وهي مع النواة من أهم المواضيع." }), Is.EqualTo("ar"));
        Assert.That(LanguageGuess.Guess(new[] { "هَذَا النَّصُّ عَنِ الْخَلِيَّةِ الَّتِي هِيَ أَصْغَرُ وَحْدَةٍ فِي عِلْمِ الْأَحْيَاءِ، وَهِيَ مَعَ النَّوَاةِ مِنْ أَهَمِّ الْمَوَاضِيعِ." }), Is.EqualTo("ar"));
    }

    [Test]
    public void SpokenPrompt_AsksForVocalization_OnlyInArabic()
    {
        var ar = ResultLanguage.ApplyToSpokenPrompt("Erstelle ein Audio-Skript.", CultureInfo.GetCultureInfo("ar"));
        var en = ResultLanguage.ApplyToSpokenPrompt("Erstelle ein Audio-Skript.", CultureInfo.GetCultureInfo("en"));
        Assert.That(ar, Does.Contain(ResultLanguage.ArabicVocalizationRule));
        Assert.That(ar.TrimEnd().Split('\n').Last(), Does.Contain("Taschkil"), "Regel steht nach der Sprachzeile");
        Assert.That(en, Is.EqualTo(ResultLanguage.ApplyToPrompt("Erstelle ein Audio-Skript.", CultureInfo.GetCultureInfo("en"))));
    }
}
