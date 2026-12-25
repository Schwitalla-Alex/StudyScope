using StudyScope.Core.Common;
using StudyScope.ViewModels;
using StudyScope.ViewModels.Menu;

namespace StudyScope.Tests.ViewModels;

/// <summary>Einträge des Hamburger-Menüs, Spendeneintrag und Sperre im Vortrag.</summary>
[TestFixture]
public class AppMenuViewModelTests
{
    private static IEnumerable<string> AllIds(IEnumerable<MenuEntry> items) =>
        items.SelectMany(i => new[] { i.Id }.Concat(i.Children is null ? [] : AllIds(i.Children)));

    [Test]
    public void Items_ContainAllEntriesInOrder()
    {
        var items = AppMenuViewModel.BuildItems(donationAvailable: true, appearanceAvailable: true);
        Assert.That(items.Select(i => i.Id), Is.EqualTo(new[]
        {
            AppMenuViewModel.OpenFile, AppMenuViewModel.NewProfile, AppMenuViewModel.Settings,
            AppMenuViewModel.Help, AppMenuViewModel.Exit
        }));
        Assert.That(items[2].Children!.Select(c => c.Id), Is.EqualTo(new[]
        {
            AppMenuViewModel.SettingsAi, AppMenuViewModel.SettingsSpeech, AppMenuViewModel.SettingsExport,
            AppMenuViewModel.SettingsWebSearch, AppMenuViewModel.SettingsAppearance, AppMenuViewModel.SettingsCleanup
        }));
        Assert.That(items[3].Children!.Select(c => c.Id), Is.EqualTo(new[] { AppMenuViewModel.Manual, AppMenuViewModel.About, AppMenuViewModel.ReportTranslation, AppMenuViewModel.Support }));
        Assert.That(items[4].IsDanger, Is.True);
    }

    [Test]
    public void EmptyDonationUrl_HidesSupportEntry()
    {
        var items = AppMenuViewModel.BuildItems(AppInfo.IsValidDonationUrl(""), appearanceAvailable: false);
        Assert.That(AllIds(items), Does.Not.Contain(AppMenuViewModel.Support));
    }

    [Test]
    public void ValidDonationUrl_ShowsSupportEntry()
    {
        var items = AppMenuViewModel.BuildItems(AppInfo.IsValidDonationUrl("https://example.org/spenden"), appearanceAvailable: false);
        Assert.That(AllIds(items), Does.Contain(AppMenuViewModel.Support));
    }

    [TestCase("http://example.org/spenden")]
    [TestCase("javascript:alert(1)")]
    [TestCase("   ")]
    public void DonationUrl_MustBeHttps(string url) =>
        Assert.That(AppInfo.IsValidDonationUrl(url), Is.False);

    [Test]
    public void HelpMenu_OffersTranslationReport()
    {
        var items = AppMenuViewModel.BuildItems(donationAvailable: false, appearanceAvailable: false);
        Assert.That(AllIds(items), Does.Contain(AppMenuViewModel.ReportTranslation));
    }

    [TestCase("fr-FR", "fr-FR")]
    [TestCase("pt", "pt")]
    [TestCase("", "unknown")]
    [TestCase("fr&x=1 /?", "frx1")]
    public void TranslationIssueUrl_CarriesOnlyLanguageAndVersion(string culture, string expected)
    {
        var url = AppInfo.TranslationIssueUrl(culture);
        Assert.Multiple(() =>
        {
            Assert.That(url, Does.StartWith(AppInfo.RepositoryUrl + "/issues/new?template=translation.yml"));
            Assert.That(url, Does.Contain("&language=" + expected));
            Assert.That(url, Does.Contain("&version=" + Uri.EscapeDataString(AppInfo.Version)));
            Assert.That(ExternalUrl.TryParse(url, out _, httpsOnly: true), Is.True);
            var query = new Uri(url).Query.TrimStart('?').Split('&').Select(p => p.Split('=')[0]);
            Assert.That(query, Is.EquivalentTo(new[] { "template", "labels", "title", "language", "version" }));
        });
    }

    [Test]
    public void TranslationIssueTemplate_HasTheFieldsTheUrlFills()
    {
        var root = TestContext.CurrentContext.TestDirectory;
        while (root != null && !File.Exists(Path.Combine(root, "StudyScope.slnx"))) root = Path.GetDirectoryName(root);
        var template = File.ReadAllText(Path.Combine(root!, ".github", "ISSUE_TEMPLATE", "translation.yml"));
        Assert.That(template, Does.Contain("id: language"));
        Assert.That(template, Does.Contain("id: version"));
        Assert.That(template, Does.Contain("translation"));
    }

    [Test]
    public void ConfiguredDonationUrl_IsValid() =>
        Assert.That(AppInfo.IsValidDonationUrl(AppInfo.DonationUrl), Is.True);

    [Test]
    public void AppearanceEntry_OnlyWhenAvailable()
    {
        var items = AppMenuViewModel.BuildItems(donationAvailable: false, appearanceAvailable: false);
        Assert.That(AllIds(items), Does.Not.Contain(AppMenuViewModel.SettingsAppearance));
    }

    [Test]
    public void SettingsSectionOf_MapsIdsToSections()
    {
        Assert.Multiple(() =>
        {
            Assert.That(AppMenuViewModel.SettingsSectionOf(AppMenuViewModel.SettingsAi), Is.EqualTo("ai"));
            Assert.That(AppMenuViewModel.SettingsSectionOf(AppMenuViewModel.SettingsSpeech), Is.EqualTo("speech"));
            Assert.That(AppMenuViewModel.SettingsSectionOf(AppMenuViewModel.SettingsExport), Is.EqualTo("export"));
            Assert.That(AppMenuViewModel.SettingsSectionOf(AppMenuViewModel.SettingsWebSearch), Is.EqualTo("websearch"));
            Assert.That(AppMenuViewModel.SettingsSectionOf(AppMenuViewModel.About), Is.Null);
        });
    }

    [Test]
    public void NotAvailableWhilePresenting()
    {
        Assert.That(AppMenuViewModel.IsAvailable(isPresenting: true), Is.False);
        Assert.That(AppMenuViewModel.IsAvailable(isPresenting: false), Is.True);
    }

    [Test]
    public void CtrlB_IsIgnoredWhileMenuIsOpen()
    {
        var key = new ShortcutKey("b", Ctrl: true);
        Assert.That(LayoutViewModel.IsToggleShortcut(key, isPresenting: false, menuOpen: true), Is.False);
        Assert.That(LayoutViewModel.IsToggleShortcut(key, isPresenting: false, menuOpen: false), Is.True);
    }

    [Test]
    public void KeyboardPath_OpensSpeechSettings()
    {
        var vm = new AppMenuViewModel();
        var nav = vm.Navigator;
        nav.Open();
        nav.HandleKey("ArrowDown");
        nav.HandleKey("ArrowDown");        // Einstellungen
        nav.HandleKey("ArrowRight");       // KI-Modell
        nav.HandleKey("ArrowDown");        // Sprachausgabe
        var result = nav.HandleKey("Enter");
        Assert.That(result.ActivatedId, Is.EqualTo(AppMenuViewModel.SettingsSpeech));
    }
}
