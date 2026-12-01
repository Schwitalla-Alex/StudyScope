using System.Globalization;
using System.Resources;
using StudyScope.Core.Localization;

namespace StudyScope.Tests.Localization;

/// <summary>
/// Englisch als Rückfall für fehlende Texte (Directory.Build.targets, build/i18n/FillTranslationGaps.cs): Der Prüfsatz
/// <c>Localization/Fallback/FallbackStrings</c> hat eine französische Übersetzung mit Lücken. Geprüft wird die beim
/// Build erzeugte Satellitenassembly – also genau das, was die App zur Laufzeit liest.
/// </summary>
[TestFixture]
public class FallbackResourceTests
{
    private static readonly ResourceManager Strings =
        new("StudyScope.Tests.Localization.Fallback.FallbackStrings", typeof(FallbackResourceTests).Assembly);

    private static readonly CultureInfo French = CultureInfo.GetCultureInfo("fr-FR");

    [Test]
    public void TranslatedText_StaysTranslated()
    {
        Assert.That(Strings.GetString("Greeting", French), Is.EqualTo("Bonjour"));
    }

    [Test]
    public void MissingText_FallsBackToEnglish_NotToGerman()
    {
        Assert.That(Strings.GetString("OnlyEnglish", French), Is.EqualTo("Only in English"));
    }

    [Test]
    public void EmptyText_FallsBackToEnglish()
    {
        Assert.That(Strings.GetString("EmptyInFrench", French), Is.EqualTo("Empty in French"));
    }

    [Test]
    public void GermanAndEnglish_AreUnchanged()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Strings.GetString("OnlyEnglish", CultureInfo.GetCultureInfo("de-DE")), Is.EqualTo("Nur auf Deutsch"));
            Assert.That(Strings.GetString("Slides", CultureInfo.GetCultureInfo("en-US")),
                Is.EqualTo("{count, plural, one {# slide} other {# slides}}"));
        });
    }

    [Test]
    public void EnglishPlural_UsesExactlyOne_UnderFrenchRules()
    {
        var pattern = Strings.GetString("Slides", French)!;
        Assert.That(pattern, Is.EqualTo("{count, plural, =1 {# slide} other {# slides}}"));

        // Französisch wählt „one“ auch für 0 – mit „=1“ bleibt die englische Mehrzahl richtig.
        using var scope = CultureScope.Use(French);
        Assert.Multiple(() =>
        {
            Assert.That(Loc.Format(pattern, ("count", 0)), Is.EqualTo("0 slides"));
            Assert.That(Loc.Format(pattern, ("count", 1)), Is.EqualTo("1 slide"));
            Assert.That(Loc.Format(pattern, ("count", 2)), Is.EqualTo("2 slides"));
        });
    }

    [Test]
    public void ExportInLanguageWithoutTranslation_UsesEnglishTexts_ButKeepsItsFormat()
    {
        // Die App hat keine türkischen Texte: Export eines türkischen Ergebnisses → englische feste Texte,
        // Datum/Zahlen und lang bleiben türkisch.
        var turkish = CultureInfo.GetCultureInfo("tr-TR");
        using var scope = CultureScope.Use(turkish);
        Assert.Multiple(() =>
        {
            Assert.That(CultureInfo.CurrentUICulture.Name, Is.EqualTo("en"));
            Assert.That(CultureInfo.CurrentCulture.Name, Is.EqualTo("tr-TR"));
            Assert.That(CultureScope.HtmlLanguageTag(turkish), Is.EqualTo("tr-TR"));
        });
    }

    [TestCase("de-CH", "de-CH")]
    [TestCase("en-GB", "en-GB")]
    [TestCase("fr-FR", "fr-FR")]
    [TestCase("tr-TR", "en")]
    [TestCase("ar-SA", "ar-SA")]
    [TestCase("he-IL", "en")]
    public void TextCulture_IsTheLanguageItself_OnlyWithTranslations(string culture, string expected)
    {
        Assert.That(CultureScope.TextCultureFor(CultureInfo.GetCultureInfo(culture)).Name, Is.EqualTo(expected));
    }

    [Test]
    public void Ordinal_NestedPlural_AndQuotedText_AreHandled()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Strings.GetString("Rank", French), Is.EqualTo("{n, selectordinal, one {#st} two {#nd} few {#rd} other {#th}}"));
            Assert.That(Strings.GetString("Nested", French),
                Is.EqualTo("{who, select, a {{count, plural, =1 {one file} other {# files}}} other {nothing}}"));
            Assert.That(Strings.GetString("Quoted", French),
                Is.EqualTo("Word '{one}' stays: {count, plural, =1 {# entry} other {# entries}}"));
        });
    }
}
