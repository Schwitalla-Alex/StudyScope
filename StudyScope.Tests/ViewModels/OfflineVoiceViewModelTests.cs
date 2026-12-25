using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Models;
using StudyScope.Infrastructure.AI;
using StudyScope.Infrastructure.Services;
using StudyScope.Tests.Services;
using StudyScope.ViewModels;

namespace StudyScope.Tests.ViewModels;

/// <summary>
/// Offline-Stimme in den ViewModels: Audio-Reiter (Schätzung ohne Kosten, Hinweis „bleibt auf diesem Computer“,
/// kein Datenschutzhinweis, Erzeugen über den echten Dienst mit Prozess-Attrappe) und Einstellungsbereich
/// (Download nur nach Bestätigung, Programm wird mitgeladen, Fortschritt, Abbruch, Fehler, Entfernen, Laufzeit-Link).
/// </summary>
[TestFixture]
public class OfflineVoiceViewModelTests
{
    private const string Profile = "Testprofil";
    private string _tempDir = null!;

    [SetUp]
    public void SetUp()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "StudyScopeOfflineVm_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_tempDir))
            Directory.Delete(_tempDir, recursive: true);
    }

    // ---------------- Audio-Reiter ----------------

    private async Task<(AudioViewModel Vm, PiperTextToSpeechServiceTests.FakeVoices Voices)> AudioWithPiperAsync(OfflineVoiceProblem problem)
    {
        var storage = new JsonStorageService(_tempDir);
        var voices = new PiperTextToSpeechServiceTests.FakeVoices(Path.Combine(_tempDir, "Piper")) { Problem = problem };
        var piper = new PiperTextToSpeechService(voices, new PiperTextToSpeechServiceTests.FakeRunner());
        var audioService = new AudioScriptService(new FakeLlmService(), _tempDir);
        var vm = new AudioViewModel(audioService, new FakeDocuments(), storage, new ITextToSpeechService[] { piper, new GeminiTextToSpeechService() },
            new FakePlayer());
        await storage.SaveSpeechSettingsAsync(Profile, new SpeechSettings { Provider = SpeechProviderType.Piper });
        await vm.LoadForProfileAsync(Profile);
        await vm.GenerateAsync(new[] { new DocumentItem { FileName = "skript.txt", FilePath = "skript.txt", IsSelected = true } });
        Assert.That(vm.IsError, Is.False, vm.StatusMessage);
        await vm.RefreshAvailabilityAsync();
        return (vm, voices);
    }

    [Test]
    public async Task Audio_OfflineVoice_FreeEstimate_TextStaysLocal_NoPrivacyHint()
    {
        var (vm, _) = await AudioWithPiperAsync(OfflineVoiceProblem.None);

        Assert.That(vm.SelectedProvider, Is.EqualTo(SpeechProviderType.Piper));
        Assert.That(vm.AudioEstimate, Is.Null, "keine Kostenschätzung");
        Assert.That(vm.AudioEstimateText, Does.Contain("kostenlos, ohne Internet").And.Contain("MB (WAV)"));
        Assert.That(vm.TextStaysLocal, Is.True);
        Assert.That(vm.ShowPrivacyHint, Is.False);
        Assert.That(vm.CanGenerateAudio, Is.True, vm.GenerateAudioDisabledReason);
    }

    [Test]
    public async Task Audio_OfflineVoice_GeneratesFile()
    {
        var (vm, _) = await AudioWithPiperAsync(OfflineVoiceProblem.None);

        await vm.GenerateAudioAsync();

        Assert.That(vm.IsError, Is.False, vm.StatusMessage);
        Assert.That(vm.SelectedSummary!.AudioCreatedWith, Is.EqualTo("Piper (de_DE-thorsten-medium)"));
        Assert.That(vm.SelectedAudioFilePath, Is.Not.Null);
        Assert.That(vm.SelectedSummary.AudioSegmentStarts, Has.Count.EqualTo(vm.SelectedSummary.Segments.Count));
        Assert.That(vm.UsesFilePlayback, Is.True);
    }

    [Test]
    public async Task Audio_OfflineVoiceNotSetUp_DisabledWithReason_ProviderNotSelectable()
    {
        var (vm, _) = await AudioWithPiperAsync(OfflineVoiceProblem.EngineMissing);

        Assert.That(vm.CanGenerateAudio, Is.False);
        Assert.That(vm.GenerateAudioDisabledReason, Does.Contain("Noch nicht eingerichtet"));
        Assert.That(vm.AvailabilityOf(SpeechProviderType.Piper).Status, Is.EqualTo(SpeechAvailabilityStatus.Unavailable));
        Assert.That(vm.AvailabilityOf(SpeechProviderType.Piper).Hint, Does.Contain("Einstellungen › Sprachausgabe"));
    }

    /// <summary>
    /// „Kein Dateiexport mit der Systemstimme“ nennt die Offline-Stimme nur, wenn sie registriert ist (Program.cs
    /// registriert sie nur bei einem Programm für das System) – sonst nur Gemini TTS. Gilt für Audio und Video.
    /// </summary>
    [TestCase(true)]
    [TestCase(false)]
    public async Task NoFileExportHint_NamesOfflineVoice_OnlyWhenOffered(bool offered)
    {
        var storage = new JsonStorageService(_tempDir);
        var voices = new PiperTextToSpeechServiceTests.FakeVoices(Path.Combine(_tempDir, "Piper"));
        var services = offered
            ? new ITextToSpeechService[] { new PiperTextToSpeechService(voices, new PiperTextToSpeechServiceTests.FakeRunner()), new GeminiTextToSpeechService() }
            : new ITextToSpeechService[] { new GeminiTextToSpeechService() };
        var state = new StudyScope.ViewModels.Audio.SpeechProviderState(storage, services);
        var audio = new AudioViewModel(new AudioScriptService(new FakeLlmService(), _tempDir), new FakeDocuments(), storage, services, new FakePlayer());
        await audio.LoadForProfileAsync(Profile);

        Assert.That(state.OffersOfflineVoice, Is.EqualTo(offered));
        foreach (var hint in new[] { state.NoFileExportHint, audio.NoFileExportHint })
        {
            Assert.That(hint, Does.Contain("Gemini TTS"));
            Assert.That(hint.Contains("Offline-Stimme"), Is.EqualTo(offered), hint);
        }
    }

    [Test, SetUICulture("en")]
    public void NoFileExportHint_InEnglish()
    {
        Assert.That(StudyScope.ViewModels.Audio.SpeechProviderState.NoFileExportHintFor(true), Does.Contain("offline voice"));
        Assert.That(StudyScope.ViewModels.Audio.SpeechProviderState.NoFileExportHintFor(false), Does.Not.Contain("offline"));
    }

    [Test]
    public async Task Audio_Gemini_ShowsPrivacyHint_AndCosts()
    {
        var storage = new JsonStorageService(_tempDir);
        var vm = new AudioViewModel(new AudioScriptService(new FakeLlmService(), _tempDir), new FakeDocuments(), storage,
            new ITextToSpeechService[] { new GeminiTextToSpeechService() }, new FakePlayer());
        await storage.SaveSpeechSettingsAsync(Profile, new SpeechSettings { Provider = SpeechProviderType.GeminiTts, GeminiApiKey = "DUMMY_TEST_KEY_GEMINI" });
        await vm.LoadForProfileAsync(Profile);
        await vm.GenerateAsync(new[] { new DocumentItem { FileName = "skript.txt", FilePath = "skript.txt", IsSelected = true } });

        Assert.That(vm.ShowPrivacyHint, Is.True);
        Assert.That(vm.TextStaysLocal, Is.False);
        Assert.That(vm.AudioEstimateText, Does.Contain("US-Dollar"));
    }

    [Test]
    public void ProviderName_OfflineVoice() =>
        Assert.That(MediaTexts.ProviderName(SpeechProviderType.Piper), Is.EqualTo("Offline-Stimme (kostenlos, lokal)"));

    // ---------------- Einstellungsbereich ----------------

    private sealed class FakeManager : IOfflineVoiceManager
    {
        public bool Runtime { get; set; } = true;
        public bool EngineInstalled { get; set; }
        public string? Outdated { get; set; }
        public string? OutdatedEngineVersion => EngineInstalled ? null : Outdated;
        public HashSet<string> InstalledVoices { get; } = new();
        public List<string> Calls { get; } = new();
        public Exception? Fail { get; set; }
        public bool WaitForCancel { get; set; }
        public PiperEngineInfo? EngineInfo { get; set; } = new("1.8.0+d82a3ca", "win-x64",
            new PiperFile("https://example.org/engine.zip", 6_000_000, new string('a', 64), "engine.zip"), "piper_exe.exe");

        public string RootDirectory => "C:/Piper";
        public PiperEngineInfo? Engine => EngineInfo;
        public bool IsRuntimeAvailable => Runtime;
        public string RuntimeDownloadUrl => VcRuntimeCheck.DownloadUrl;
        public Version? SystemGlibcVersion { get; set; }
        public bool IsEngineInstalled => EngineInstalled;
        public bool IsVoiceInstalled(string voiceKey) => InstalledVoices.Contains(voiceKey);
        public PiperVoiceInfo? InstalledVoiceFor(string? language) =>
            PiperCatalog.VoicesFor(language).Select(v => v.Voice).FirstOrDefault(v => InstalledVoices.Contains(v.Key));
        public OfflineVoiceProblem ProblemFor(string? language) =>
            !Runtime ? OfflineVoiceProblem.RuntimeMissing
            : !EngineInstalled ? (Outdated != null ? OfflineVoiceProblem.EngineOutdated : OfflineVoiceProblem.EngineMissing)
            : InstalledVoiceFor(language) == null ? OfflineVoiceProblem.VoiceMissing : OfflineVoiceProblem.None;
        public string EngineExecutablePath => "C:/Piper/piper_exe.exe";
        public string EspeakDataPath => "C:/Piper/espeak-ng-data";
        public string VoiceModelPath(PiperVoiceInfo voice) => "C:/Piper/" + voice.Key;

        public async Task InstallEngineAsync(IProgress<OfflineDownloadProgress>? progress = null, CancellationToken cancellationToken = default)
        {
            Calls.Add("engine");
            if (WaitForCancel) await Task.Delay(Timeout.Infinite, cancellationToken);
            if (Fail != null) throw Fail;
            progress?.Report(new OfflineDownloadProgress(3_000_000, 6_000_000));
            EngineInstalled = true;
            Outdated = null;
        }

        public Task InstallVoiceAsync(string voiceKey, IProgress<OfflineDownloadProgress>? progress = null, CancellationToken cancellationToken = default)
        {
            Calls.Add(voiceKey);
            InstalledVoices.Add(voiceKey);
            return Task.CompletedTask;
        }

        public void RemoveVoice(string voiceKey) { Calls.Add("remove " + voiceKey); InstalledVoices.Remove(voiceKey); }
        public void RemoveEngine() { Calls.Add("remove engine"); EngineInstalled = false; }
        public event Action? Changed { add { } remove { } }
    }

    private sealed class FakeLinks : IExternalLinkOpener
    {
        public List<string> Opened { get; } = new();
        public bool OpenUrl(string url) { Opened.Add(url); return true; }
    }

    [Test]
    public async Task Settings_DownloadOnlyAfterConfirmation_ProgramComesAlong()
    {
        var manager = new FakeManager();
        var vm = new OfflineVoiceSettingsViewModel(manager);
        var changed = 0;
        vm.Changed += () => changed++;

        vm.AskDownload("de_DE-thorsten-medium");
        Assert.That(manager.Calls, Is.Empty, "erst nach Bestätigung");
        Assert.That(vm.ConfirmText, Does.Contain("Programm und Stimme „Thorsten“").And.Contain("GitHub und Hugging Face")
            .And.Contain("keine Texte ins Netz"));

        await vm.ConfirmDownloadAsync();

        Assert.That(manager.Calls, Is.EqualTo(new[] { "engine", "de_DE-thorsten-medium" }));
        Assert.That(vm.IsError, Is.False);
        Assert.That(vm.StatusMessage, Is.EqualTo("Programm und Stimme „Thorsten“ wurden heruntergeladen und geprüft."));
        Assert.That(vm.Voices.Single(v => v.Key == "de_DE-thorsten-medium").IsInstalled, Is.True);
        Assert.That(vm.Downloading, Is.Null);
        Assert.That(changed, Is.EqualTo(1));
    }

    // ---------------- Älterer Programmstand (Update 1.6.0 → 1.7.0) ----------------

    [Test]
    [SetCulture("de-DE")]
    public async Task Settings_OutdatedProgram_ShowsUpdate_ConfirmsAndKeepsVoices()
    {
        var manager = new FakeManager { Outdated = "1.0.0+alt" };
        manager.InstalledVoices.Add("de_DE-thorsten-medium");
        var vm = new OfflineVoiceSettingsViewModel(manager);

        Assert.That(vm.IsEngineOutdated, Is.True);
        Assert.That(vm.EngineStateText, Is.EqualTo("Programm-Update verfügbar (ca. 6,0 MB)"));
        Assert.That(vm.CanDownload(OfflineVoiceSettingsViewModel.EngineKey), Is.True);

        vm.AskDownload(OfflineVoiceSettingsViewModel.EngineKey);
        Assert.That(manager.Calls, Is.Empty, "erst nach Bestätigung");
        Assert.That(vm.ConfirmText, Does.StartWith("Programm-Update (Piper " + PiperCatalog.EngineVersion + ") herunterladen?")
            .And.Contain("Prüfsumme").And.Contain("keine Texte ins Netz")
            .And.Contain("Der bisherige Stand (Piper 1.0.0+alt) wird erst nach erfolgreichem Abschluss entfernt")
            .And.Contain("Stimmen bleiben erhalten"));

        await vm.ConfirmDownloadAsync();

        Assert.That(manager.Calls, Is.EqualTo(new[] { "engine" }), "nur das Programm, keine Stimme");
        Assert.That(vm.IsError, Is.False);
        Assert.That(vm.StatusMessage, Is.EqualTo("Das Programm wurde aktualisiert (Piper " + PiperCatalog.EngineVersion + ") und geprüft. Ihre Stimmen bleiben erhalten."));
        Assert.That(vm.IsEngineOutdated, Is.False);
        Assert.That(vm.EngineStateText, Is.EqualTo("Heruntergeladen"));
        Assert.That(manager.InstalledVoices, Does.Contain("de_DE-thorsten-medium"));
    }

    [Test]
    public async Task Settings_OutdatedProgram_FailedUpdate_StaysOutdated()
    {
        var manager = new FakeManager { Outdated = "1.0.0+alt", Fail = new OfflineVoiceException("Der Download ist fehlgeschlagen (HTTP 503).") };
        var vm = new OfflineVoiceSettingsViewModel(manager);
        vm.AskDownload(OfflineVoiceSettingsViewModel.EngineKey);

        await vm.ConfirmDownloadAsync();

        Assert.That(vm.IsError, Is.True);
        Assert.That(vm.IsEngineOutdated, Is.True);
        Assert.That(vm.EngineStateText, Does.StartWith("Programm-Update verfügbar"));
    }

    [Test]
    [SetUICulture("en")]
    public void Settings_OutdatedProgram_English()
    {
        var vm = new OfflineVoiceSettingsViewModel(new FakeManager { Outdated = "1.0.0+alt" });
        vm.AskDownload(OfflineVoiceSettingsViewModel.EngineKey);

        Assert.That(vm.EngineStateText, Does.StartWith("Program update available (approx."));
        Assert.That(vm.ConfirmText, Does.StartWith("Download Program update (Piper").And.Contain("your voices are kept"));
    }

    [Test]
    [SetCulture("de-DE")]
    public async Task Audio_OutdatedProgram_ClearHint_NotSilentlyBlocked()
    {
        var (vm, _) = await AudioWithPiperAsync(OfflineVoiceProblem.EngineOutdated);

        var availability = vm.AvailabilityOf(SpeechProviderType.Piper);
        Assert.That(availability.Status, Is.EqualTo(SpeechAvailabilityStatus.Unavailable));
        Assert.That(availability.NeedsUpdate, Is.True);
        Assert.That(availability.Message, Does.StartWith("Programm-Update verfügbar (ca. 11 MB)"));
        Assert.That(availability.Hint, Does.Contain("Einstellungen › Sprachausgabe › Offline-Stimme").And.Contain("Stimmen bleiben erhalten"));
        Assert.That(vm.CanGenerateAudio, Is.False);
        Assert.That(vm.GenerateAudioDisabledReason, Does.Contain("Programm-Update verfügbar").And.Contain("Aktualisieren Sie"));
    }

    [Test]
    public async Task Settings_VoiceWithInstalledProgram_OnlyVoice()
    {
        var manager = new FakeManager { EngineInstalled = true };
        var vm = new OfflineVoiceSettingsViewModel(manager);

        vm.AskDownload("en_US-joe-medium");
        Assert.That(vm.ConfirmText, Does.StartWith("Stimme „Joe“").And.Contain("Hugging Face"));
        await vm.ConfirmDownloadAsync();

        Assert.That(manager.Calls, Is.EqualTo(new[] { "en_US-joe-medium" }));
    }

    [Test]
    public async Task Settings_CancelConfirmation_DownloadsNothing()
    {
        var manager = new FakeManager();
        var vm = new OfflineVoiceSettingsViewModel(manager);

        vm.AskDownload(OfflineVoiceSettingsViewModel.EngineKey);
        vm.CancelConfirmation();
        await vm.ConfirmDownloadAsync();

        Assert.That(manager.Calls, Is.Empty);
    }

    [Test]
    public async Task Settings_CancelRunningDownload()
    {
        var manager = new FakeManager { WaitForCancel = true };
        var vm = new OfflineVoiceSettingsViewModel(manager);
        vm.AskDownload(OfflineVoiceSettingsViewModel.EngineKey);

        var running = vm.ConfirmDownloadAsync();
        Assert.That(vm.Downloading, Is.EqualTo(OfflineVoiceSettingsViewModel.EngineKey));
        Assert.That(vm.IsBusy, Is.True);
        Assert.That(vm.CanDownload("de_DE-thorsten-medium"), Is.False, "nur ein Download gleichzeitig");
        vm.CancelDownload();
        await running;

        Assert.That(vm.StatusMessage, Does.Contain("abgebrochen"));
        Assert.That(vm.IsError, Is.False);
        Assert.That(vm.IsEngineInstalled, Is.False);
        Assert.That(vm.IsBusy, Is.False);
    }

    [Test]
    public async Task Settings_DownloadError_ShowsMessageAndDetail()
    {
        var manager = new FakeManager { Fail = new OfflineVoiceException("Der Download ist fehlgeschlagen (HTTP 503).", "https://example.org/engine.zip: 503") };
        var vm = new OfflineVoiceSettingsViewModel(manager);
        vm.AskDownload(OfflineVoiceSettingsViewModel.EngineKey);

        await vm.ConfirmDownloadAsync();

        Assert.That(vm.IsError, Is.True);
        Assert.That(vm.StatusMessage, Does.Contain("HTTP 503"));
        Assert.That(vm.StatusDetail, Does.Contain("engine.zip"));
    }

    [Test]
    public async Task Settings_RemoveOnlyAfterConfirmation()
    {
        var manager = new FakeManager { EngineInstalled = true };
        manager.InstalledVoices.Add("de_DE-thorsten-medium");
        var vm = new OfflineVoiceSettingsViewModel(manager);

        vm.AskRemove("de_DE-thorsten-medium");
        Assert.That(manager.Calls, Is.Empty);
        await vm.ConfirmRemoveAsync();

        Assert.That(manager.Calls, Is.EqualTo(new[] { "remove de_DE-thorsten-medium" }));
        Assert.That(vm.StatusMessage, Does.Contain("Stimme „Thorsten“ wurde entfernt"));
    }

    [Test]
    public void Settings_RuntimeMissing_LinkToOfficialInstaller()
    {
        var links = new FakeLinks();
        var vm = new OfflineVoiceSettingsViewModel(new FakeManager { Runtime = false }, links);

        Assert.That(vm.IsRuntimeAvailable, Is.False);
        vm.OpenRuntimeDownload();

        Assert.That(links.Opened, Is.EqualTo(new[] { "https://aka.ms/vc14/vc_redist.x64.exe" }));
    }

    [Test]
    public void Settings_BlockedWithoutPlatformOrPublishedProgram()
    {
        var none = new OfflineVoiceSettingsViewModel(new FakeManager { EngineInfo = null });
        Assert.That(none.BlockingHint, Does.Contain("Windows und Linux").And.Not.Contain("bald"));
        Assert.That(none.IsPlatformSupported, Is.False);
        Assert.That(none.CanDownload("de_DE-thorsten-medium"), Is.False);

        var unpublished = new OfflineVoiceSettingsViewModel(new FakeManager
        {
            EngineInfo = new PiperEngineInfo("1.8.0+d82a3ca", "win-x64", new PiperFile("https://example.org/engine.zip", 0, "", "engine.zip"), "piper_exe.exe")
        });
        Assert.That(unpublished.BlockingHint, Does.Contain("noch nicht hinterlegt"));
        Assert.That(unpublished.CanDownload(OfflineVoiceSettingsViewModel.EngineKey), Is.False);
        Assert.That(unpublished.CanDownload("de_DE-thorsten-medium"), Is.False);

        // Programm schon vorhanden: Stimmen lassen sich trotzdem laden
        var installed = new OfflineVoiceSettingsViewModel(new FakeManager
        {
            EngineInstalled = true,
            EngineInfo = new PiperEngineInfo("1.8.0+d82a3ca", "win-x64", new PiperFile("https://example.org/engine.zip", 0, "", "engine.zip"), "piper_exe.exe")
        });
        Assert.That(installed.BlockingHint, Is.Null);
        Assert.That(installed.CanDownload("de_DE-thorsten-medium"), Is.True);
    }

    [Test]
    public void Settings_LinuxTooOld_BlocksDownload_WithVersions()
    {
        var linux = new PiperEngineInfo("1.8.0+d82a3ca.2", "linux-x64",
            new PiperFile("https://example.org/engine.tar.gz", 9_000_000, new string('a', 64), "engine.tar.gz"), "piper_exe", new Version(2, 34));

        var old = new OfflineVoiceSettingsViewModel(new FakeManager { EngineInfo = linux, SystemGlibcVersion = new Version(2, 31) });
        Assert.That(old.IsSystemTooOld, Is.True);
        Assert.That(old.BlockingHint, Does.Contain("zu alt").And.Contain("2.31").And.Contain("2.34").And.Contain("Ubuntu 22.04"));
        Assert.That(old.CanDownload(OfflineVoiceSettingsViewModel.EngineKey), Is.False);
        Assert.That(old.CanDownload("de_DE-thorsten-medium"), Is.False);

        var current = new OfflineVoiceSettingsViewModel(new FakeManager { EngineInfo = linux, SystemGlibcVersion = new Version(2, 39) });
        Assert.That(current.BlockingHint, Is.Null);
        Assert.That(current.CanDownload("de_DE-thorsten-medium"), Is.True);

        var unknown = new OfflineVoiceSettingsViewModel(new FakeManager { EngineInfo = linux, SystemGlibcVersion = null });
        Assert.That(unknown.IsSystemTooOld, Is.False, "unbekannt → der Probelauf entscheidet");
    }

    [Test]
    public void Settings_ListsCatalogVoicesWithLicense()
    {
        var vm = new OfflineVoiceSettingsViewModel(new FakeManager());

        Assert.That(vm.Voices.Select(v => (v.Key, v.LanguageName, v.GenderText, v.License)), Is.EqualTo(new[]
        {
            ("ar_JO-clartts-medium", "العربية", "männlich", "CC-BY-4.0"),
            ("bg_BG-dimitar-medium", "Български", "männlich", "CC0"),
            ("cs_CZ-jirka-medium", "Čeština", "männlich", "CC-BY-4.0"),
            ("cs_CZ-kasandra-medium", "Čeština", "weiblich", "CC-BY-4.0"),
            ("de_DE-thorsten-medium", "Deutsch", "männlich", "CC0"),
            ("de_DE-kerstin-medium", "Deutsch", "weiblich", "CC-BY-4.0"),
            ("el_GR-rapunzelina-medium", "Ελληνικά", "weiblich", "CC0"),
            ("en_US-joe-medium", "English", "männlich", "CC0"),
            ("en_US-kristin-medium", "English", "weiblich", "Public Domain"),
            ("es_ES-davefx-medium", "Español", "männlich", "CC0"),
            ("es_ES-sharvard_f-medium", "Español", "weiblich", "CC-BY-3.0"),
            ("fi_FI-harri-medium", "Suomi", "männlich", "CC0"),
            ("fr_FR-siwis-medium", "Français", "weiblich", "CC-BY-4.0"),
            ("fr_FR-mls_6856-medium", "Français", "männlich", "CC-BY-4.0"),
            ("hu_HU-anna-medium", "Magyar", "weiblich", "CC-BY-4.0"),
            ("hu_HU-imre-medium", "Magyar", "männlich", "CC0"),
            ("it_IT-paola-medium", "Italiano", "weiblich", "CC-BY-4.0"),
            ("no_NO-talesyntese-medium", "Norsk bokmål", "männlich", "CC0"),
            ("no_NO-nvcc_kon-medium", "Norsk bokmål", "weiblich", "CC0"),
            ("nl_NL-pim-medium", "Nederlands", "männlich", "CC0"),
            ("nl_BE-nathalie-medium", "Nederlands", "weiblich", "CC-BY-4.0"),
            ("pl_PL-gosia-medium", "Polski", "weiblich", "CC-BY-4.0"),
            ("pl_PL-darkman-medium", "Polski", "männlich", "CC0"),
            ("pt_PT-tugao-medium", "Português", "männlich", "CC-BY-4.0"),
            ("ro_RO-mihai-medium", "Română", "männlich", "CC0"),
            ("ru_RU-dmitri-medium", "Русский", "männlich", "CC-BY-4.0"),
            ("ru_RU-denis-medium", "Русский", "männlich", "CC0"),
            ("sk_SK-lili-medium", "Slovenčina", "weiblich", "CC-BY-4.0"),
            ("sl_SI-artur-medium", "Slovenščina", "männlich", "CC-BY-4.0"),
            ("sv_SE-nst-medium", "Svenska", "männlich", "CC0"),
            ("sv_SE-alma-medium", "Svenska", "weiblich", "CC-BY-4.0"),
            ("uk_UA-ukrainian_tts-medium", "Українська", "weiblich", "CC0"),
            ("uk_UA-ukrainian_tts_mykyta-medium", "Українська", "männlich", "CC0")
        }));
        foreach (var item in vm.Voices)
        {
            var voice = PiperCatalog.Voice(item.Key)!;
            Assert.That(item.SizeText, Does.Match(voice.Model.Size > 70_000_000 ? @"^ca\. 77 " : @"^ca\. 6[34] "), item.Key);
        }
        Assert.That(vm.Voices.Single(v => v.Key == "uk_UA-ukrainian_tts-medium").SizeText, Does.StartWith("ca. 77"), "Modell mit drei Sprechern");
    }

    // ---------------- Hilfsklassen ----------------

    private sealed class FakeDocuments : IDocumentService
    {
        public Task<int> GetChunkCountAsync(string filePath) => Task.FromResult(2);
        public Task<List<string>> ExtractChunksAsync(string filePath, int maxWordsPerChunk = 250) =>
            Task.FromResult(new List<string> { "Die Zelle ist die kleinste Einheit des Lebens.", "Mitochondrien erzeugen Energie." });
    }

    private sealed class FakePlayer : IAudioFilePlayer
    {
        public bool IsReady => true;
        public Task PlayAsync(string filePath, double startSeconds, double rate) => Task.CompletedTask;
        public Task PauseAsync() => Task.CompletedTask;
        public Task ResumeAsync() => Task.CompletedTask;
        public Task StopAsync() => Task.CompletedTask;
        public Task SetRateAsync(double rate) => Task.CompletedTask;
        public event Action<double, bool>? PositionChanged { add { } remove { } }
    }

    /// <summary>Herkunftsangabe ohne die Isolierzeichen U+2066/U+2069.</summary>
    private static string Plain(PiperVoiceInfo voice) => OfflineVoiceAttribution.For(voice).Replace("⁦", "").Replace("⁩", "");

    [Test]
    [SetUICulture("ar")]
    public void Attribution_IsolatesOnlyTheNeutralValues()
    {
        // Eigennamen und Adressen je in einer eigenen LTR-Isolierung, die arabischen Zusätze außerhalb
        var text = OfflineVoiceAttribution.For(PiperCatalog.Voice("fr_FR-siwis-medium")!);
        Assert.That(text, Does.StartWith("⁦SIWIS French Speech Synthesis Database"));
        Assert.That(text, Does.Contain("⁦https://www.openslr.org/109/⁩"));
        Assert.That(text, Does.Contain("⁩؛ النموذج الأساسي ⁦hifi_tts_92⁩"));
        Assert.That(text.Count(c => c == '⁦'), Is.EqualTo(text.Count(c => c == '⁩')), "jede Isolierung geschlossen");
    }

    [Test]
    public void Attribution_German_MatchesTheFormerCatalogText()
    {
        // Die deutsche Anzeige entspricht wörtlich dem früheren Katalogtext (bis auf die Hörbuch-Angabe)
        Assert.That(Plain(PiperCatalog.Voice("fr_FR-siwis-medium")!), Is.EqualTo(
            "SIWIS French Speech Synthesis Database (University of Edinburgh), CC BY 4.0, https://datashare.is.ed.ac.uk/handle/10283/2353; " +
            "Basismodell hifi_tts_92: Hi-Fi TTS (Sprecherin Cori Samuel), CC BY 4.0, https://www.openslr.org/109/"));
        Assert.That(Plain(PiperCatalog.Voice("uk_UA-ukrainian_tts-medium")!), Is.EqualTo(
            "OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets; Sprecherin „tetiana“ des Modells ukrainian_tts"));
        Assert.That(Plain(PiperCatalog.Voice("sv_SE-nst-medium")!), Does.EndWith("; trainiert von KBLab (Kungliga biblioteket)"));
        Assert.That(Plain(PiperCatalog.Voice("ar_JO-clartts-medium")!), Is.EqualTo(
            "ClArTTS – Classical Arabic Text-to-Speech Corpus, CC BY 4.0, https://huggingface.co/datasets/MBZUAI/ClArTTS; Hörbuch mit einem Sprecher; Basismodell rdh (CC0)"));
        Assert.That(Plain(PiperCatalog.Voice("de_DE-thorsten-medium")!),
            Is.EqualTo("Thorsten-Voice (Thorsten Müller), https://github.com/thorstenMueller/Thorsten-Voice"));
    }

    [Test]
    [SetUICulture("en")]
    public void Attribution_English_HasNoGermanWords()
    {
        foreach (var voice in PiperCatalog.Voices)
            Assert.That(Plain(voice), Does.Not.Match("Basismodell|Sprecher|Hörbuch|trainiert"), voice.Key);
        Assert.That(Plain(PiperCatalog.Voice("ar_JO-clartts-medium")!), Is.EqualTo(
            "ClArTTS – Classical Arabic Text-to-Speech Corpus, CC BY 4.0, https://huggingface.co/datasets/MBZUAI/ClArTTS; audiobook with a single speaker; Base model rdh (CC0)"));
    }

    [TestCase("ar", "؛ ")]
    [TestCase("zh", "；")]
    [TestCase("ja", "；")]
    [TestCase("fr", " ; ")]
    public void Attribution_UsesTheListSeparatorOfTheLanguage(string culture, string separator)
    {
        using var scope = StudyScope.Core.Localization.CultureScope.Use(new System.Globalization.CultureInfo(culture));
        var text = Plain(PiperCatalog.Voice("fi_FI-harri-medium")!);
        Assert.That(text, Does.Contain(System.Text.RegularExpressions.Regex.Unescape(separator)));
        Assert.That(text, Does.StartWith("Finnish Single Speaker Speech Dataset (CC0)").And.Contain("rdh").And.Contain("CC0"));
        Assert.That(text, Does.Not.Contain("Basismodell").And.Not.Contain("Base model"), "übersetzt, nicht Rückfall");
    }

    [Test]
    public void Settings_ShowTheTranslatedAttribution()
    {
        var item = new OfflineVoiceSettingsViewModel(new PiperVoiceManager(_tempDir))
            .Voices.Single(v => v.Key == "fr_FR-siwis-medium");
        Assert.That(item.Attribution, Does.Contain("Basismodell hifi_tts_92"));
    }
}
