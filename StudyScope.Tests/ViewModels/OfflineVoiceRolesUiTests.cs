using StudyScope.Core.Interfaces;
using StudyScope.Core.Models;
using StudyScope.Infrastructure.AI;
using StudyScope.Infrastructure.Services;
using StudyScope.Tests.Services;
using StudyScope.ViewModels;
using StudyScope.ViewModels.Audio;

namespace StudyScope.Tests.ViewModels;

/// <summary>
/// Oberfläche der zweiten Offline-Stimme (Punkt 13-2): Auswahl je Rolle im Audio-Reiter (automatisch, gewählt,
/// gespeichert je Sprache), Hinweis auf eine fehlende zweite Stimme bzw. auf Sprachen mit nur einer Stimme, und in den
/// Einstellungen Akzent, gemeinsames Paket, „zweite Stimme für den Podcast“ und Rückfrage beim Entfernen.
/// </summary>
[TestFixture]
public class OfflineVoiceRolesUiTests
{
    private const string Profile = "Testprofil";
    private const string Thorsten = "de_DE-thorsten-medium";
    private const string Kerstin = "de_DE-kerstin-medium";
    private const string Tetiana = "uk_UA-ukrainian_tts-medium";
    private const string Mykyta = "uk_UA-ukrainian_tts_mykyta-medium";
    private const string Nathalie = "nl_BE-nathalie-medium";

    private string _tempDir = null!;

    [SetUp]
    public void SetUp()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "StudyScopeRolesUi_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_tempDir))
            Directory.Delete(_tempDir, recursive: true);
    }

    private async Task<(AudioViewModel Vm, JsonStorageService Storage)> CreateVmAsync(params string[] installed)
    {
        var storage = new JsonStorageService(_tempDir);
        await storage.SaveSpeechSettingsAsync(Profile, new SpeechSettings { Provider = SpeechProviderType.Piper });
        var service = new SegmentedPlaybackTests.FakeSegmentService(_tempDir);
        var vm = new AudioViewModel(new AudioScriptService(new FakeLlmService(), _tempDir), new SegmentedPlaybackTests.FakeDocuments(), storage,
            new ITextToSpeechService[] { service })
        {
            OfflineVoiceManager = new PiperTextToSpeechServiceTests.FakeVoices(_tempDir) { InstalledKeys = installed.ToHashSet() }
        };
        await vm.LoadForProfileAsync(Profile);
        await vm.RefreshAvailabilityAsync();
        vm.Format = AudioScriptFormat.Podcast;
        return (vm, storage);
    }

    [Test]
    public async Task Podcast_TwoVoices_AutomaticByGender_ChoicePerRole_Saved()
    {
        var (vm, storage) = await CreateVmAsync(Thorsten, Kerstin);

        Assert.That(vm.IsTwoSpeakerFormat, Is.True);
        Assert.That(vm.OfflineVoices.Select(v => v.Voice.Key), Is.EqualTo(new[] { Thorsten, Kerstin }));
        Assert.That(vm.ChosenOfflineVoice(0), Is.Empty, "automatisch");
        Assert.That(vm.OfflineVoiceFor(0)!.Key, Is.EqualTo(Kerstin), "Moderatorin weiblich");
        Assert.That(vm.OfflineVoiceFor(1)!.Key, Is.EqualTo(Thorsten), "Experte männlich");
        Assert.That(vm.OfflineSecondVoiceHint, Is.Null);
        Assert.That(vm.OfflineOneVoiceHint, Is.Null);

        await vm.SetOfflineVoiceAsync(0, Thorsten);

        Assert.That(vm.ChosenOfflineVoice(0), Is.EqualTo(Thorsten));
        Assert.That(vm.OfflineVoiceFor(0)!.Key, Is.EqualTo(Thorsten));
        var saved = await storage.LoadSpeechSettingsAsync(Profile);
        Assert.That(saved!.GetOfflineVoice("de", 0), Is.EqualTo(Thorsten), "je Sprache gespeichert");

        await vm.SetOfflineVoiceAsync(0, string.Empty);
        Assert.That(vm.OfflineVoiceFor(0)!.Key, Is.EqualTo(Kerstin), "zurück auf automatisch");
    }

    [Test]
    public async Task Podcast_OnlyMainVoice_HintNamesTheSecondVoice()
    {
        var (vm, _) = await CreateVmAsync(Thorsten);

        Assert.That(vm.OfflineVoices, Has.Count.EqualTo(1));
        Assert.That(vm.OfflineSecondVoiceHint, Does.Contain("Kerstin").And.Contain("weiblich").And.Contain("MB"));
        Assert.That(vm.OfflineOneVoiceHint, Is.Null);

        vm.Format = AudioScriptFormat.Summary;
        Assert.That(vm.OfflineSecondVoiceHint, Is.Null, "nur beim Podcast");
    }

    [Test]
    public async Task ChosenVoice_NotInstalled_CountsAsAutomatic()
    {
        var (vm, _) = await CreateVmAsync(Thorsten, Kerstin);
        await vm.SetOfflineVoiceAsync(1, Kerstin);
        var (other, _) = await CreateVmAsync(Thorsten);

        Assert.That(other.ChosenOfflineVoice(1), Is.Empty);
        Assert.That(other.OfflineVoiceFor(1)!.Key, Is.EqualTo(Thorsten));
    }

    [Test]
    public async Task State_LanguageWithOneVoice_NeutralHint_NoSecondVoice()
    {
        var storage = new JsonStorageService(_tempDir);
        var state = new SpeechProviderState(storage, Array.Empty<ITextToSpeechService>())
        {
            OfflineVoices = new PiperTextToSpeechServiceTests.FakeVoices(_tempDir) { InstalledKeys = new HashSet<string> { "it_IT-paola-medium" } }
        };
        await state.LoadAsync(Profile);
        await state.SetContentAsync("it", Array.Empty<string>());

        Assert.That(state.HasOnlyOneOfflineVoice, Is.True);
        Assert.That(state.MissingSecondOfflineVoice, Is.Null);

        await state.SetContentAsync("de", Array.Empty<string>());
        Assert.That(state.HasOnlyOneOfflineVoice, Is.False);
        Assert.That(state.MissingSecondOfflineVoice, Is.Null, "ohne installierte Stimme kein Hinweis auf die zweite");
    }

    [Test]
    public void VoiceLabel_WithGenderAndAccent()
    {
        Assert.That(AudioViewModel.OfflineVoiceLabel(PiperCatalog.Voice(Kerstin)!, isFemale: true), Is.EqualTo("Kerstin (weiblich)"));
        var nathalie = PiperCatalog.Voice(Nathalie)!;
        Assert.That(AudioViewModel.OfflineVoiceLabel(nathalie, isFemale: true), Is.EqualTo($"{nathalie.Name} (weiblich, Flämisch)"));
    }

    [Test]
    [SetUICulture("en")]
    public void VoiceLabel_English()
    {
        var nathalie = PiperCatalog.Voice(Nathalie)!;
        Assert.That(AudioViewModel.OfflineVoiceLabel(nathalie, isFemale: true), Is.EqualTo($"{nathalie.Name} (female, Flemish)"));
    }

    [Test]
    public void Settings_AccentSharedModelAndPodcastVoice()
    {
        var vm = new OfflineVoiceSettingsViewModel(new PiperTextToSpeechServiceTests.FakeVoices(_tempDir));
        var items = vm.Voices.ToDictionary(v => v.Key);

        Assert.That(items[Nathalie].Accent, Is.EqualTo("Flämisch"));
        Assert.That(items[Thorsten].Accent, Is.Null);
        Assert.That(items[Thorsten].IsPodcastVoice, Is.False, "Hauptstimme");
        Assert.That(items[Kerstin].IsPodcastVoice, Is.True);
        Assert.That(items[Mykyta].SharedNote, Does.Contain(PiperCatalog.Voice(Tetiana)!.Name));
        Assert.That(items[Tetiana].SharedNote, Does.Contain(PiperCatalog.Voice(Mykyta)!.Name));
        Assert.That(items[Thorsten].SharedNote, Is.Null);
    }

    [Test]
    public void Settings_RemoveSharedVoice_NamesTheOtherVoice()
    {
        var manager = new PiperTextToSpeechServiceTests.FakeVoices(_tempDir) { InstalledKeys = new HashSet<string> { Tetiana, Mykyta, Thorsten } };
        var vm = new OfflineVoiceSettingsViewModel(manager);

        vm.AskRemove(Mykyta);
        Assert.That(vm.RemoveNote, Does.Contain(PiperCatalog.Voice(Tetiana)!.Name));

        vm.AskRemove(Thorsten);
        Assert.That(vm.RemoveNote, Is.Null);
    }
}
