using System.Buffers.Binary;
using System.ComponentModel;
using System.Text;
using System.Text.Json;
using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Models;
using StudyScope.Infrastructure.Services;

namespace StudyScope.Tests.Services;

/// <summary>
/// Offline-Stimme ohne echtes Piper (Prozess-Attrappe, die für jede JSON-Zeile eine Float-WAV schreibt wie
/// <c>piper_exe</c>): Aufruf nur mit relativen Pfaden und <c>ArgumentList</c>, JSON-Eingabe, exakte Startzeiten,
/// 16-Bit-Ausgabe, Fortschritt, Fehlerfälle und keine halbe Datei. Verfügbarkeit je Zustand der Installation.
/// </summary>
[TestFixture]
public class PiperTextToSpeechServiceTests
{
    private string _root = null!;
    private string _output = null!;

    [SetUp]
    public void SetUp()
    {
        _root = Path.Combine(Path.GetTempPath(), "StudyScopePiperTts_" + Guid.NewGuid().ToString("N"));
        _output = Path.Combine(_root, "Ausgabe mit Ümläuten", "beitrag.wav");
        Directory.CreateDirectory(_root);
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_root))
            Directory.Delete(_root, recursive: true);
    }

    /// <summary>
    /// Verwaltung mit festem Zustand (ohne Dateien): installiert ist je Sprache die erste Stimme des Katalogs (thorsten),
    /// mit <see cref="InstalledKeys"/> eine eigene Auswahl.
    /// </summary>
    internal sealed class FakeVoices(string root) : IOfflineVoiceManager
    {
        public OfflineVoiceProblem Problem { get; set; } = OfflineVoiceProblem.None;
        public string RootDirectory { get; } = root;
        public PiperEngineInfo? Engine => PiperCatalog.EngineFor("win-x64");
        public bool IsRuntimeAvailable => Problem != OfflineVoiceProblem.RuntimeMissing;
        public string RuntimeDownloadUrl => VcRuntimeCheck.DownloadUrl;
        public Version? SystemGlibcVersion { get; set; }
        public bool IsEngineInstalled => Problem is OfflineVoiceProblem.None or OfflineVoiceProblem.VoiceMissing or OfflineVoiceProblem.LanguageNotSupported;
        public string? OutdatedEngineVersion => Problem == OfflineVoiceProblem.EngineOutdated ? "1.8.0+d82a3ca" : null;
        public HashSet<string>? InstalledKeys { get; set; }
        public bool IsVoiceInstalled(string voiceKey) => Problem == OfflineVoiceProblem.None && (InstalledKeys?.Contains(voiceKey)
            ?? (PiperCatalog.Voice(voiceKey) is { } voice && PiperCatalog.VoicesFor(voice.Language).FirstOrDefault()?.Voice.Key == voiceKey));
        public PiperVoiceInfo? InstalledVoiceFor(string? language) =>
            Problem == OfflineVoiceProblem.None ? PiperCatalog.VoicesFor(language).FirstOrDefault(v => IsVoiceInstalled(v.Voice.Key))?.Voice : null;
        public OfflineVoiceProblem ProblemFor(string? language) =>
            Problem == OfflineVoiceProblem.None && PiperCatalog.VoicesFor(language).Count == 0 ? OfflineVoiceProblem.LanguageNotSupported : Problem;
        public string EngineExecutablePath => Path.Combine(RootDirectory, "engine", "1.8.0+d82a3ca", "piper", "piper_exe.exe");
        public string EspeakDataPath => Path.Combine(RootDirectory, "engine", "1.8.0+d82a3ca", "piper", "espeak-ng-data");
        public string VoiceModelPath(PiperVoiceInfo voice) => Path.Combine(RootDirectory, "voices", voice.ModelFolder, voice.Model.FileName);
        public Task InstallEngineAsync(IProgress<OfflineDownloadProgress>? progress = null, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task InstallVoiceAsync(string voiceKey, IProgress<OfflineDownloadProgress>? progress = null, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public void RemoveVoice(string voiceKey) { }
        public void RemoveEngine() { }
        public event Action? Changed { add { } remove { } }
    }

    /// <summary>Wie piper_exe mit --json-input: je Zeile eine Float-WAV (Platzhalter-Größen im Kopf), Pfad auf stdout.</summary>
    internal sealed class FakeRunner : IProcessRunner
    {
        public string? Executable { get; private set; }
        public IReadOnlyList<string> Arguments { get; private set; } = Array.Empty<string>();
        public string? WorkingDirectory { get; private set; }
        public string Input { get; private set; } = string.Empty;
        public int ExitCode { get; set; }
        public string ErrorTail { get; set; } = string.Empty;
        public Exception? Throw { get; set; }
        public int SamplesPerCharacter { get; set; } = 100;
        public Action? DuringRun { get; set; }
        /// <summary>Alle Läufe (Argumente, Eingabe) in Reihenfolge – je Modell ein Lauf.</summary>
        public List<(IReadOnlyList<string> Arguments, string Input)> Runs { get; } = new();

        public Task<ProcessRunResult> RunAsync(string executable, IReadOnlyList<string> arguments, string workingDirectory, string standardInput,
            Action<string>? onOutputLine, TimeSpan timeout, CancellationToken cancellationToken)
        {
            Executable = executable;
            Arguments = arguments;
            WorkingDirectory = workingDirectory;
            Input = standardInput;
            Runs.Add((arguments, standardInput));
            if (Throw != null) throw Throw;
            DuringRun?.Invoke();
            cancellationToken.ThrowIfCancellationRequested();
            if (ExitCode == 0)
            {
                foreach (var line in standardInput.Split('\n', StringSplitOptions.RemoveEmptyEntries))
                {
                    using var json = JsonDocument.Parse(line);
                    var text = json.RootElement.GetProperty("text").GetString()!;
                    var file = json.RootElement.GetProperty("output_file").GetString()!;
                    var path = Path.Combine(workingDirectory, file);
                    Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                    File.WriteAllBytes(path, FloatWav(text.Length * SamplesPerCharacter));
                    onOutputLine?.Invoke(path);
                }
            }
            return Task.FromResult(new ProcessRunResult(ExitCode, ErrorTail));
        }
    }

    /// <summary>32-Bit-Float-WAV, 22.050 Hz mono, mit Platzhalter-Größen wie piper_exe beim Streamen.</summary>
    public static byte[] FloatWav(int samples, float value = 0.5f)
    {
        var data = new byte[44 + samples * 4];
        Encoding.ASCII.GetBytes("RIFF").CopyTo(data, 0);
        BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(4), 2147479588);
        Encoding.ASCII.GetBytes("WAVEfmt ").CopyTo(data, 8);
        BinaryPrimitives.WriteInt32LittleEndian(data.AsSpan(16), 16);
        BinaryPrimitives.WriteInt16LittleEndian(data.AsSpan(20), 3);
        BinaryPrimitives.WriteInt16LittleEndian(data.AsSpan(22), 1);
        BinaryPrimitives.WriteInt32LittleEndian(data.AsSpan(24), 22050);
        BinaryPrimitives.WriteInt32LittleEndian(data.AsSpan(28), 22050 * 4);
        BinaryPrimitives.WriteInt16LittleEndian(data.AsSpan(32), 4);
        BinaryPrimitives.WriteInt16LittleEndian(data.AsSpan(34), 32);
        Encoding.ASCII.GetBytes("data").CopyTo(data, 36);
        BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(40), 2147479552);
        for (var i = 0; i < samples; i++)
            BinaryPrimitives.WriteSingleLittleEndian(data.AsSpan(44 + i * 4), value);
        return data;
    }

    private (PiperTextToSpeechService Service, FakeRunner Runner, FakeVoices Voices) Create()
    {
        var voices = new FakeVoices(_root);
        var runner = new FakeRunner();
        return (new PiperTextToSpeechService(voices, runner), runner, voices);
    }

    private static SpeechContext Context(string? language = "de") => new(new SpeechSettings { Provider = SpeechProviderType.Piper }, null, language);

    private static AudioSummary Podcast(string? language, params (string Speaker, string Text)[] segments) => new()
    {
        Language = language,
        Format = AudioScriptFormat.Podcast,
        Segments = segments.Select(s => new AudioSegment { Speaker = s.Speaker, Text = s.Text }).ToList()
    };

    [Test]
    public void Properties_LocalFreeFileOnly()
    {
        var (service, _, _) = Create();
        ITextToSpeechService asInterface = service;

        Assert.That(service.Provider, Is.EqualTo(SpeechProviderType.Piper));
        Assert.That(service.SupportsLivePlayback, Is.False);
        Assert.That(service.SupportsFileExport, Is.True);
        Assert.That(asInterface.SendsTextToCloud, Is.False);
        Assert.That(asInterface.HasCosts, Is.False);
    }

    [Test]
    public async Task Synthesize_CallsProgramWithRelativePathsOnly_AndJsonLines()
    {
        var (service, runner, _) = Create();
        var summary = Podcast("de", ("Moderatorin", "Hallo \"Welt\"\nmit Umbruch."), ("Experte", "Grüße, 1779!"));

        await service.SynthesizeToFileAsync(summary, Context(), _output);

        Assert.That(runner.WorkingDirectory, Is.EqualTo(_root));
        Assert.That(runner.Executable, Does.EndWith("piper_exe.exe"));
        Assert.That(runner.Arguments, Is.EqualTo(new[]
        {
            "--espeak_data", "engine/1.8.0+d82a3ca/piper/espeak-ng-data",
            "-m", "voices/de_DE-thorsten-medium/de_DE-thorsten-medium.onnx",
            "--noise_scale", "0.5", "--noise_w", "0.333", "--json-input"
        }));
        Assert.That(runner.Arguments.Any(a => Path.IsPathRooted(a)), Is.False, "keine absoluten Pfade (Umlaute im Benutzerordner)");

        var lines = runner.Input.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        Assert.That(lines, Has.Length.EqualTo(2));
        using var first = JsonDocument.Parse(lines[0]);
        Assert.That(first.RootElement.GetProperty("text").GetString(), Is.EqualTo("Hallo \"Welt\" mit Umbruch."));
        Assert.That(first.RootElement.GetProperty("output_file").GetString(), Does.Match(@"^work/[0-9a-f]{32}/seg_0000\.wav$"));
        Assert.That(runner.Input, Does.Not.Contain(_root), "keine absoluten Pfade in der Eingabe");
        Assert.That(Encoding.UTF8.GetByteCount(runner.Input), Is.EqualTo(Encoding.ASCII.GetByteCount(runner.Input)), "Umlaute als JSON-Escape, nur ASCII");
    }

    [Test]
    public async Task Synthesize_WritesPcm16_WithExactStartsAndPauses()
    {
        var (service, runner, _) = Create();
        runner.SamplesPerCharacter = 2205; // 0,1 s je Zeichen
        var summary = Podcast("de", ("Moderatorin", "Eins."), ("Moderatorin", "Zwei."), ("Experte", ""), ("Experte", "Drei."));

        var result = await service.SynthesizeToFileAsync(summary, Context(), _output);

        var audio = WavAudio.Decode(await File.ReadAllBytesAsync(_output));
        Assert.That(audio.BitsPerSample, Is.EqualTo(16));
        Assert.That(audio.SampleRate, Is.EqualTo(22050));
        // 0,5 s + 0,35 s Pause (gleicher Sprecher) + 0,5 s + 0,5 s Pause (Sprecherwechsel) + 0,5 s
        Assert.That(result.SegmentStartSeconds, Is.EqualTo(new[] { 0.0, 0.85, 0.85, 1.85 }).Within(0.011));
        Assert.That(result.DurationSeconds, Is.EqualTo(2.35).Within(0.011));
        Assert.That(audio.DurationSeconds, Is.EqualTo(result.DurationSeconds).Within(0.011));
        Assert.That(result.CreatedWith, Is.EqualTo("Piper (de_DE-thorsten-medium)"));
        Assert.That(BinaryPrimitives.ReadInt16LittleEndian(audio.Samples.AsSpan(0, 2)), Is.EqualTo((short)Math.Round(0.5 * short.MaxValue)));
        Assert.That(Directory.Exists(Path.Combine(_root, "work")), Is.False, "Arbeitsordner wird entfernt");
        Assert.That(File.Exists(_output + ".part"), Is.False);
    }

    [Test]
    public async Task Synthesize_UsesLanguageOfContent_English()
    {
        var (service, runner, _) = Create();

        await service.SynthesizeToFileAsync(Podcast("en", ("Moderatorin", "Hello.")), Context("de"), _output);

        Assert.That(runner.Arguments, Does.Contain("voices/en_US-joe-medium/en_US-joe-medium.onnx"));
    }

    [Test]
    public async Task Synthesize_MultiSpeakerModel_PassesSpeakerId()
    {
        var (service, runner, _) = Create();

        await service.SynthesizeToFileAsync(Podcast("uk", ("Moderatorin", "Привіт.")), Context("uk"), _output);

        Assert.That(runner.Arguments, Does.Contain("voices/uk_UA-ukrainian_tts-medium/uk_UA-ukrainian_tts-medium.onnx"));
        var index = runner.Arguments.ToList().IndexOf("--speaker");
        Assert.That(index, Is.GreaterThan(0), "Modell mit drei Sprechern: Sprecherin „tetiana“ ausdrücklich wählen");
        Assert.That(runner.Arguments[index + 1], Is.EqualTo("2"));
        Assert.That(runner.Arguments, Does.Contain("0.667").And.Contain("0.8"), "Einstellungen aus der Stimmkonfiguration");
    }

    [Test]
    public async Task Synthesize_SingleSpeakerModel_NoSpeakerArgument()
    {
        var (service, runner, _) = Create();

        await service.SynthesizeToFileAsync(Podcast("ru", ("Moderatorin", "Привет.")), Context("ru"), _output);

        Assert.That(runner.Arguments, Does.Not.Contain("--speaker"));
    }

    [Test]
    public async Task Synthesize_ReportsProgressPerSegment()
    {
        var (service, _, _) = Create();
        var reports = new List<SpeechSynthesisProgress>();

        await service.SynthesizeToFileAsync(Podcast("de", ("Moderatorin", "A."), ("Experte", "B.")), Context(), _output,
            new SyncProgress<SpeechSynthesisProgress>(reports.Add));

        Assert.That(reports.Select(r => r.CompletedParts), Is.EqualTo(new[] { 0, 1, 2, 3 }));
        Assert.That(reports.Last().Fraction, Is.EqualTo(1));
    }

    [Test]
    public async Task Failure_KeepsExistingFile_AndGivesMessage()
    {
        var (service, runner, _) = Create();
        Directory.CreateDirectory(Path.GetDirectoryName(_output)!);
        await File.WriteAllTextAsync(_output, "alt");
        runner.ExitCode = 3;
        runner.ErrorTail = "Model file not found";

        var ex = Assert.ThrowsAsync<LlmServiceException>(() => service.SynthesizeToFileAsync(Podcast("de", ("Moderatorin", "A.")), Context(), _output));

        Assert.That(ex!.Message, Does.Contain("(Fehlercode 3)"));
        Assert.That(ex.Detail, Is.EqualTo("Model file not found"));
        Assert.That(await File.ReadAllTextAsync(_output), Is.EqualTo("alt"));
        Assert.That(File.Exists(_output + ".part"), Is.False);
        Assert.That(Directory.Exists(Path.Combine(_root, "work")), Is.False);
    }

    [TestCase(unchecked((int)0xC0000135))]
    [TestCase(unchecked((int)0xC000007B))]
    public void MissingDll_PointsToVisualCppRuntime(int exitCode)
    {
        var (service, runner, _) = Create();
        runner.ExitCode = exitCode;

        var ex = Assert.ThrowsAsync<LlmServiceException>(() => service.SynthesizeToFileAsync(Podcast("de", ("Moderatorin", "A.")), Context(), _output));

        Assert.That(ex!.Message, Does.Contain("Visual-C++-Laufzeit"));
    }

    [Test]
    public void ProgramDoesNotStart_GivesMessage()
    {
        var (service, runner, _) = Create();
        runner.Throw = new Win32Exception(2, "Datei nicht gefunden");

        var ex = Assert.ThrowsAsync<LlmServiceException>(() => service.SynthesizeToFileAsync(Podcast("de", ("Moderatorin", "A.")), Context(), _output));

        Assert.That(ex!.Message, Does.Contain("ließ sich nicht starten"));
    }

    [Test]
    public void Timeout_GivesMessage()
    {
        var (service, runner, _) = Create();
        runner.Throw = new TimeoutException();

        var ex = Assert.ThrowsAsync<LlmServiceException>(() => service.SynthesizeToFileAsync(Podcast("de", ("Moderatorin", "A.")), Context(), _output));

        Assert.That(ex!.Message, Does.Contain("nicht fertig geworden").And.Contain("Minuten"));
        Assert.That(PiperTextToSpeechService.TimeoutFor(1000), Is.EqualTo(TimeSpan.FromMinutes(2) + TimeSpan.FromSeconds(60)));
    }

    [Test]
    public void Cancel_LeavesNoFiles()
    {
        var (service, runner, _) = Create();
        using var cts = new CancellationTokenSource();
        runner.DuringRun = cts.Cancel;

        Assert.CatchAsync<OperationCanceledException>(() =>
            service.SynthesizeToFileAsync(Podcast("de", ("Moderatorin", "A.")), Context(), _output, null, cts.Token));
        Assert.That(File.Exists(_output), Is.False);
        Assert.That(File.Exists(_output + ".part"), Is.False);
        Assert.That(Directory.Exists(Path.Combine(_root, "work")), Is.False);
    }

    [Test]
    public void EmptyScript_IsRejected_WithoutStartingProgram()
    {
        var (service, runner, _) = Create();

        Assert.ThrowsAsync<LlmServiceException>(() => service.SynthesizeToFileAsync(Podcast("de", ("Moderatorin", "  \n ")), Context(), _output));
        Assert.That(runner.Executable, Is.Null);
    }

    [Test]
    [SetCulture("de-DE")]
    public async Task OutdatedProgram_NeedsUpdate_OnlyForThatState()
    {
        var (service, runner, voices) = Create();
        voices.Problem = OfflineVoiceProblem.EngineOutdated;

        var availability = await service.GetAvailabilityAsync(Context("de"));
        Assert.That(availability.NeedsUpdate, Is.True);
        Assert.That(availability.Message, Is.EqualTo("Programm-Update verfügbar (ca. 11 MB)."));
        var ex = Assert.ThrowsAsync<LlmServiceException>(() => service.SynthesizeToFileAsync(Podcast("de", ("Moderatorin", "A.")), Context(), _output));
        Assert.That(ex!.Message, Does.Contain("Programm-Update verfügbar"));
        Assert.That(runner.Executable, Is.Null);

        voices.Problem = OfflineVoiceProblem.EngineMissing;
        Assert.That((await service.GetAvailabilityAsync(Context("de"))).NeedsUpdate, Is.False);
    }

    [Test]
    public void NotSetUp_IsRejected_WithoutStartingProgram()
    {
        var (service, runner, voices) = Create();
        voices.Problem = OfflineVoiceProblem.EngineMissing;

        var ex = Assert.ThrowsAsync<LlmServiceException>(() => service.SynthesizeToFileAsync(Podcast("de", ("Moderatorin", "A.")), Context(), _output));

        Assert.That(ex!.Message, Does.Contain("Noch nicht eingerichtet").And.Contain("Einstellungen › Sprachausgabe"));
        Assert.That(runner.Executable, Is.Null);
    }

    [TestCase(OfflineVoiceProblem.None, "de", SpeechAvailabilityStatus.Ready, "Thorsten")]
    [TestCase(OfflineVoiceProblem.PlatformNotSupported, "de", SpeechAvailabilityStatus.Unavailable, "Windows und Linux")]
    [TestCase(OfflineVoiceProblem.SystemTooOld, "de", SpeechAvailabilityStatus.Unavailable, "Ubuntu 22.04")]
    [TestCase(OfflineVoiceProblem.RuntimeMissing, "de", SpeechAvailabilityStatus.Unavailable, "Visual-C++-Laufzeit")]
    [TestCase(OfflineVoiceProblem.EngineMissing, "de", SpeechAvailabilityStatus.Unavailable, "Noch nicht eingerichtet")]
    [TestCase(OfflineVoiceProblem.EngineOutdated, "de", SpeechAvailabilityStatus.Unavailable, "Programm-Update verfügbar")]
    [TestCase(OfflineVoiceProblem.VoiceMissing, "en", SpeechAvailabilityStatus.Unavailable, "English")]
    [TestCase(OfflineVoiceProblem.None, "tr", SpeechAvailabilityStatus.Unavailable, "Türkçe")]
    public async Task Availability_PerState(OfflineVoiceProblem problem, string language, SpeechAvailabilityStatus status, string text)
    {
        var (service, _, voices) = Create();
        voices.Problem = problem;

        var availability = await service.GetAvailabilityAsync(Context(language));

        Assert.That(availability.Status, Is.EqualTo(status));
        Assert.That(availability.Message + " " + availability.Hint, Does.Contain(text));
    }

    [Test]
    public void ErrorForExitCode_NegativeCodesAsHex()
    {
        var ex = PiperTextToSpeechService.ErrorForExitCode(new ProcessRunResult(unchecked((int)0xC0000005), "crash"));
        Assert.That(ex.Message, Does.Contain("0xC0000005"));
        Assert.That(ex.Detail, Is.EqualTo("crash"));
    }

    [Test]
    public async Task StaleWorkFolders_AreRemoved_RecentOnesStay()
    {
        var stale = Path.Combine(_root, "work", "alt");
        var recent = Path.Combine(_root, "work", "laufend");
        Directory.CreateDirectory(stale);
        Directory.CreateDirectory(recent);
        await File.WriteAllTextAsync(Path.Combine(stale, "seg_0000.wav"), "x");
        await File.WriteAllTextAsync(Path.Combine(recent, "seg_0000.wav"), "x");
        var old = DateTime.UtcNow - TimeSpan.FromHours(2);
        File.SetLastWriteTimeUtc(Path.Combine(stale, "seg_0000.wav"), old);
        Directory.SetLastWriteTimeUtc(stale, old);

        PiperTextToSpeechService.CleanupStaleWork(_root, PiperTextToSpeechService.StaleWorkAge);

        Assert.That(Directory.Exists(stale), Is.False, "verwaist (z. B. App während der Erzeugung geschlossen)");
        Assert.That(Directory.Exists(recent), Is.True, "eine laufende Erzeugung bleibt unberührt");
    }

    [Test]
    public void LockedWorkFolder_IsNeverRemoved_EvenWhenOld()
    {
        var running = Path.Combine(_root, "work", "lange-erzeugung");
        Directory.CreateDirectory(running);
        var old = DateTime.UtcNow - TimeSpan.FromHours(5);
        using (PiperTextToSpeechService.AcquireWorkLock(running))
        {
            File.WriteAllText(Path.Combine(running, "seg_0000.wav"), "x");
            File.SetLastWriteTimeUtc(Path.Combine(running, "seg_0000.wav"), old);
            Directory.SetLastWriteTimeUtc(running, old);

            // wie eine zweite App-Instanz bzw. eine Erzeugung nach über 30 Minuten
            PiperTextToSpeechService.CleanupStaleWork(_root, PiperTextToSpeechService.StaleWorkAge);
            Assert.That(Directory.Exists(running), Is.True, "Sperre gehalten → Ordner bleibt");
            Assert.That(File.Exists(Path.Combine(running, "seg_0000.wav")), Is.True);
        }

        // Sperre freigegeben (Erzeugung beendet bzw. App abgestürzt) → sofort entfernbar, auch wenn jung
        Directory.SetLastWriteTimeUtc(running, DateTime.UtcNow);
        PiperTextToSpeechService.CleanupStaleWork(_root, PiperTextToSpeechService.StaleWorkAge);
        Assert.That(Directory.Exists(running), Is.False);
    }

    [Test]
    public async Task Synthesize_HoldsLockWhileProgramRuns_AndRemovesFolderAfterwards()
    {
        var (service, runner, _) = Create();
        var lockHeld = false;
        var survived = false;
        runner.DuringRun = () =>
        {
            var dir = Directory.GetDirectories(Path.Combine(_root, "work")).Single();
            try
            {
                using (new FileStream(Path.Combine(dir, PiperTextToSpeechService.WorkLockFileName), FileMode.Open, FileAccess.ReadWrite, FileShare.None)) { }
            }
            catch (IOException)
            {
                lockHeld = true;
            }
            PiperTextToSpeechService.CleanupStaleWork(_root, TimeSpan.Zero);
            survived = Directory.Exists(dir);
        };

        await service.SynthesizeToFileAsync(Podcast("de", ("Moderatorin", "A.")), Context(), _output);

        Assert.That(lockHeld, Is.True, "Sperre ist während der Erzeugung gehalten");
        Assert.That(survived, Is.True, "laufende Erzeugung wird auch bei Alter 0 nicht abgeräumt");
        Assert.That(Directory.Exists(Path.Combine(_root, "work")), Is.False);
    }

    [Test]
    public void CleanForInput_RemovesLineBreaksAndControlCharacters()
    {
        Assert.That(PiperTextToSpeechService.CleanForInput("  Eins\r\nZwei\tDrei\u0007  "), Is.EqualTo("Eins Zwei Drei"));
        Assert.That(PiperTextToSpeechService.CleanForInput(null), Is.Empty);
    }

    [Test]
    public void WavDecode_FloatWithPlaceholderSizes_BecomesPcm16()
    {
        var audio = WavAudio.Decode(FloatWav(22050, 2.0f));

        Assert.That(audio.BitsPerSample, Is.EqualTo(16));
        Assert.That(audio.DurationSeconds, Is.EqualTo(1.0).Within(0.001));
        Assert.That(BinaryPrimitives.ReadInt16LittleEndian(audio.Samples.AsSpan(0, 2)), Is.EqualTo(short.MaxValue), "über 1,0 wird begrenzt");
    }

    private sealed class SyncProgress<T>(Action<T> report) : IProgress<T>
    {
        public void Report(T value) => report(value);
    }
}
