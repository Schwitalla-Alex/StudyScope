using System.Globalization;
using StudyScope.Core.Common;
using StudyScope.Core.Localization;
using StudyScope.Infrastructure.AI;

namespace StudyScope.Tests.Localization;

/// <summary>
/// Grundlagen für weitere Sprachen (Punkt 11, Welle 0): deutscher Sprachname aus <c>Languages/&lt;sprache&gt;/language.txt</c>,
/// Fake-KI englisch für jede Sprache außer Deutsch, Datumsangaben der Datentabelle aus Kulturdaten und <c>dates.txt</c>.
/// </summary>
[TestFixture]
public class LanguageGroundworkTests
{
    private static CultureInfo C(string name) => CultureInfo.GetCultureInfo(name);

    // ------------------------------------------------------------------ language.txt

    [Test]
    public void EveryLanguageFile_NamesTheLanguageInGerman()
    {
        var languages = LanguageData.Languages(LanguageData.InfoFileName);
        Assert.That(languages, Is.SupersetOf(new[] { "de", "en" }));
        foreach (var language in languages)
        {
            var name = LanguageData.Info(language, "german");
            Assert.That(name, Is.Not.Null.And.Not.Empty, $"{language}/language.txt ohne „german = …“");
            Assert.That(char.IsUpper(name![0]), Is.True, $"{language}: „{name}“ – Sprachnamen beginnen groß");
        }
    }

    [Test]
    public void EveryLanguageWithTexts_HasALanguageFile()
    {
        // Oberflächensprachen = Sprachen mit Übersetzungen; jede braucht ihren deutschen Namen für die Prompt-Zeile.
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root is not null && !File.Exists(Path.Combine(root.FullName, "StudyScope.slnx"))) root = root.Parent;
        var cultures = Directory.EnumerateFiles(Path.Combine(root!.FullName, "StudyScope.UI", "Resources"), "UiStrings.*.resx")
            .Select(f => Path.GetFileNameWithoutExtension(f).Split('.')[1])
            .Append(UiLanguage.NeutralLanguage)
            .Select(c => C(c).TwoLetterISOLanguageName);
        foreach (var language in cultures)
            Assert.That(LanguageData.Info(language, "german"), Is.Not.Null, $"Languages/{language}/language.txt fehlt");
    }

    [TestCase("en", "Sprache der Antwort: Englisch (English).")]
    [TestCase("fr", "Sprache der Antwort: Französisch (Français).")]
    [TestCase("pl-PL", "Sprache der Antwort: Polnisch (Polski).")]
    [TestCase("ja", "Sprache der Antwort: Japanisch (日本語).")]
    [TestCase("de", "Sprache der Antwort: Deutsch (de).")]
    public void PromptLine_UsesTheGermanNameFromTheLanguageFile(string culture, string expectedStart)
    {
        Assert.That(OutputLanguage.PromptLine(C(culture)), Does.StartWith(expectedStart));
    }

    [Test]
    public void Info_IsNull_WithoutFileOrKey()
    {
        Assert.Multiple(() =>
        {
            Assert.That(LanguageData.Info("xx", "german"), Is.Null);
            Assert.That(LanguageData.Info("de", "gibt-es-nicht"), Is.Null);
        });
    }

    // ------------------------------------------------------------------ Fake-KI

    [TestCase("de", false)]
    [TestCase("de-AT", false)]
    [TestCase("en", true)]
    [TestCase("fr", true)]
    [TestCase("ar", true)]
    public void FakeAi_AnswersEnglish_ForEveryLanguageButGerman(string culture, bool english)
    {
        Assert.That(FakeLanguage.IsEnglish(C(culture)), Is.EqualTo(english));
    }

    [Test]
    public void FakeAi_AnswersGerman_WithoutLanguage()
    {
        Assert.Multiple(() =>
        {
            Assert.That(FakeLanguage.IsEnglish(null), Is.False);
            Assert.That(FakeLanguage.IsEnglish(CultureInfo.InvariantCulture), Is.False);
        });
    }

    // ------------------------------------------------------------------ Datumsangaben und Zahlen

    [TestCase("14 juillet 1789", 1789)]
    [TestCase("14 lipca 1789", 1789)]
    [TestCase("juli 1789", 1789)]
    [TestCase("14 Juli 1789", 1789)]
    [TestCase("19th century", 1800)]
    [TestCase("c. 1800", 1800)]
    [TestCase("1914 to 1918", 1914)]
    [TestCase("500 BC", -500)]
    [TestCase("500 v. Chr.", -500)]
    [TestCase("19. Jh.", 1800)]
    public void Dates_InFurtherLanguagesAndWords_AreRecognised(string text, int year)
    {
        Assert.That(DataTableValues.TryParseDateKey(text, out var key), Is.True, text);
        // Schlüssel = Jahr + Bruchteil für Monat/Tag (vor Christus: −Jahr + Bruchteil)
        Assert.That(Math.Floor(key), Is.EqualTo(year), text);
    }

    [Test]
    public void MonthNameMeaningDifferentMonths_IsNotRecognised()
    {
        // „listopad“ ist tschechisch November, kroatisch Oktober → mehrdeutig, kein Datum
        Assert.That(DataTableValues.TryParseDateKey("listopad 1918", out _), Is.False);
    }

    [Test]
    public void Month_IsOrderedWithinTheYear()
    {
        Assert.That(DataTableValues.TryParseDateKey("14 juillet 1789", out var july), Is.True);
        Assert.That(DataTableValues.TryParseDateKey("1 mars 1789", out var march), Is.True);
        Assert.That(march, Is.LessThan(july));
    }

    [Test]
    public void Number_WithNarrowNoBreakSpace_IsANumber()
    {
        // .NET formatiert französische Tausender mit schmalem geschütztem Leerzeichen (U+202F)
        Assert.That(DataTableValues.TryParseSortNumber("1 234,5", out var value), Is.True);
        Assert.That(value, Is.EqualTo(1234.5));
    }
}
