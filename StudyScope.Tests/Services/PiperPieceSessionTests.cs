using System.Text.Json;
using System.Threading.Channels;
using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Models;
using StudyScope.Infrastructure.Services;

namespace StudyScope.Tests.Services;

/// <summary>
/// Vorlesen ohne Datei mit der Offline-Stimme (Punkt 12-1) ohne echtes Piper: ein Prozess je Wiedergabe, eine JSON-Zeile
/// je Stück (nur über den Serializer), jede gemeldete Datei wird geprüft, ein Neustart bei Absturz, danach eine klare
/// Meldung, Abbruch beendet das Programm, Zwischenspeicher und Aufräumen des Arbeitsordners.
/// </summary>
[TestFixture]
public class PiperPieceSessionTests
{
    private string _root = null!;

    [SetUp]
    public void SetUp()
    {
        _root = Path.Combine(Path.GetTempPath(), "StudyScopePiperLive_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_root);
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_root))
            Directory.Delete(_root, recursive: true);
    }

    private const string SpecialText = "Er sagte: \"Hallo\" – Pfad C:\\Daten\\neu\nzweite Zeile\tmit Tab 😀👩‍🔬 مرحبا بالعالم 你好，世界 こんにちは";

    /// <summary>Wie piper_exe --json-input: liest Zeile für Zeile, schreibt eine Float-WAV und meldet den Pfad.</summary>
    internal sealed class FakeStreaming : IStreamingProcessRunner
    {
        public List<FakeProcess> Processes { get; } = new();
        public List<string> Lines { get; } = new();
        /// <summary>Zeilen (1-basiert über alle Prozesse), bei denen das Programm abstürzt.</summary>
        public HashSet<int> CrashOnLine { get; } = new();
        /// <summary>Zeilen, deren Datei gemeldet, aber nicht geschrieben wird (z. B. Zielordner fehlt).</summary>
        public HashSet<int> ReportWithoutFile { get; } = new();
        /// <summary>Zeilen, auf die das Programm nie antwortet (für Abbruch).</summary>
        public HashSet<int> Hang { get; } = new();
        public int CrashExitCode { get; set; } = 1;
        public IReadOnlyList<string>? Arguments { get; private set; }
        public string? WorkingDirectory { get; private set; }
        /// <summary>Argumente je gestartetem Prozess (gleiche Reihenfolge wie <see cref="Processes"/>).</summary>
        public List<IReadOnlyList<string>> AllArguments { get; } = new();

        public IRunningProcess Start(string executable, IReadOnlyList<string> arguments, string workingDirectory)
        {
            Arguments = arguments;
            AllArguments.Add(arguments);
            WorkingDirectory = workingDirectory;
            var process = new FakeProcess(this, workingDirectory);
            Processes.Add(process);
            return process;
        }
    }

    internal sealed class FakeProcess(FakeStreaming owner, string workingDirectory) : IRunningProcess
    {
        private readonly Channel<string?> _output = Channel.CreateUnbounded<string?>();
        public bool Killed { get; private set; }
        /// <summary>Zeilen, die dieser Prozess bekommen hat.</summary>
        public List<string> Received { get; } = new();
        public int? ExitCode { get; private set; }
        public string ErrorTail { get; private set; } = string.Empty;

        public Task WriteLineAsync(string line, CancellationToken cancellationToken)
        {
            if (ExitCode != null) throw new IOException("Pipe ist geschlossen.");
            Assert.That(line, Does.Not.Contain('\n').And.Not.Contain('\r'), "eine Zeile je Stück");
            owner.Lines.Add(line);
            Received.Add(line);
            var number = owner.Lines.Count;
            if (owner.CrashOnLine.Contains(number))
            {
                ErrorTail = "Absturz (Test)";
                ExitCode = owner.CrashExitCode;
                _output.Writer.TryComplete();
                return Task.CompletedTask;
            }
            if (owner.Hang.Contains(number))
                return Task.CompletedTask;

            using var json = JsonDocument.Parse(line);
            var text = json.RootElement.GetProperty("text").GetString()!;
            var file = json.RootElement.GetProperty("output_file").GetString()!;
            if (!owner.ReportWithoutFile.Contains(number))
            {
                var path = Path.Combine(workingDirectory, file);
                File.WriteAllBytes(path, PiperTextToSpeechServiceTests.FloatWav(text.Length * 50));
            }
            _output.Writer.TryWrite(file);
            return Task.CompletedTask;
        }

        public async Task<string?> ReadLineAsync(CancellationToken cancellationToken)
        {
            try
            {
                return await _output.Reader.ReadAsync(cancellationToken);
            }
            catch (ChannelClosedException)
            {
                return null;
            }
        }

        public Task KillAsync()
        {
            Killed = true;
            ExitCode ??= -1;
            _output.Writer.TryComplete();
            return Task.CompletedTask;
        }

        public void Dispose() { }
    }

    private (PiperTextToSpeechService Service, FakeStreaming Runner, PiperTextToSpeechServiceTests.FakeVoices Voices) Create()
    {
        var voices = new PiperTextToSpeechServiceTests.FakeVoices(_root);
        var runner = new FakeStreaming();
        return (new PiperTextToSpeechService(voices, new PiperTextToSpeechServiceTests.FakeRunner(), runner), runner, voices);
    }

    private static SpeechContext Context(string language = "de") => new(new SpeechSettings { Provider = SpeechProviderType.Piper }, null, language);

    private async Task<PiperPieceSession> OpenAsync(PiperTextToSpeechService service, string language = "de") =>
        (PiperPieceSession)await service.OpenSessionAsync(Context(language));

    [Test]
    public void JsonLine_IsOneLine_AndRoundTripsSpecialCharacters()
    {
        var line = PiperTextToSpeechService.JsonLine(SpecialText, "work/abc/raw_00001.wav");

        Assert.That(line, Does.Not.Contain('\n').And.Not.Contain('\r').And.Not.Contain('\t'));
        using var json = JsonDocument.Parse(line);
        Assert.That(json.RootElement.GetProperty("text").GetString(), Is.EqualTo(SpecialText));
        Assert.That(json.RootElement.GetProperty("output_file").GetString(), Is.EqualTo("work/abc/raw_00001.wav"));
        Assert.That(json.RootElement.EnumerateObject().Select(p => p.Name), Is.EqualTo(new[] { "text", "output_file" }));
    }

    [Test]
    public async Task Synthesize_SendsSerializedLine_AndReturnsPcmPieceWithSilence()
    {
        var (service, runner, _) = Create();
        await using var session = await OpenAsync(service);

        var piece = await session.SynthesizeAsync(SpecialText, 0.5);

        Assert.That(runner.Lines, Has.Count.EqualTo(1));
        using var json = JsonDocument.Parse(runner.Lines[0]);
        var sent = json.RootElement.GetProperty("text").GetString()!;
        Assert.That(sent, Is.EqualTo(PiperTextToSpeechService.CleanForInput(SpecialText)));
        Assert.That(sent, Does.Contain("\"Hallo\"").And.Contain("C:\\Daten\\neu").And.Contain("😀").And.Contain("مرحبا").And.Contain("你好"));
        Assert.That(json.RootElement.GetProperty("output_file").GetString(), Does.StartWith("work/").And.Not.Contain('\\'));
        Assert.That(runner.WorkingDirectory, Is.EqualTo(_root));

        Assert.That(File.Exists(piece.FilePath), Is.True);
        Assert.That(Path.GetDirectoryName(piece.FilePath), Is.EqualTo(session.WorkDirectory));
        var audio = WavAudio.Decode(File.ReadAllBytes(piece.FilePath));
        var expected = PiperTextToSpeechService.CleanForInput(SpecialText).Length * 50 / 22050.0 + 0.5;
        Assert.That(piece.DurationSeconds, Is.EqualTo(expected).Within(0.01));
        Assert.That(audio.Samples.Length, Is.GreaterThan(0));
        Assert.That(Directory.GetFiles(session.WorkDirectory, "raw_*"), Is.Empty, "Rohdatei des Programms wird entfernt");
    }

    [Test]
    public async Task Silence_WritesPcmWithoutProgram_AndIsCached()
    {
        var (service, runner, _) = Create();
        await using var session = await OpenAsync(service);

        var piece = await session.SilenceAsync(3.6);
        var again = await session.SilenceAsync(3.6);

        Assert.That(session.EngineStarts, Is.Zero, "Stille braucht das Programm nicht");
        Assert.That(runner.Lines, Is.Empty);
        Assert.That(again.FilePath, Is.EqualTo(piece.FilePath));
        Assert.That(piece.DurationSeconds, Is.EqualTo(3.6).Within(0.01));
        var audio = WavAudio.Decode(File.ReadAllBytes(piece.FilePath));
        Assert.That(audio.BitsPerSample, Is.EqualTo(16));
        Assert.That(audio.DurationSeconds, Is.EqualTo(3.6).Within(0.01));
        Assert.That(audio.Samples.All(b => b == 0), Is.True);
    }

    [Test]
    public async Task OneProcess_ForAllPieces_AndCacheHitWithoutNewLine()
    {
        var (service, runner, _) = Create();
        await using var session = await OpenAsync(service);

        var first = await session.SynthesizeAsync("Erster Satz.", 0.35);
        await session.SynthesizeAsync("Zweiter Satz.", 0);
        var again = await session.SynthesizeAsync("Erster Satz.", 0.35);

        Assert.That(session.EngineStarts, Is.EqualTo(1));
        Assert.That(runner.Lines, Has.Count.EqualTo(2));
        Assert.That(again.FilePath, Is.EqualTo(first.FilePath));
    }

    [Test]
    public async Task EmptyText_IsNeverSent()
    {
        var (service, runner, _) = Create();
        await using var session = await OpenAsync(service);

        Assert.ThrowsAsync<ArgumentException>(() => session.SynthesizeAsync(" \n\t ", 0));
        Assert.That(runner.Lines, Is.Empty);
    }

    [Test]
    public async Task ReportedButMissingFile_GivesClearMessage()
    {
        var (service, runner, _) = Create();
        runner.ReportWithoutFile.Add(1);
        await using var session = await OpenAsync(service);

        var ex = Assert.ThrowsAsync<LlmServiceException>(() => session.SynthesizeAsync("Ein Satz.", 0));
        Assert.That(ex!.Message, Does.Contain("keine Audiodaten").And.Contain("Probe"));

        // die Sitzung bleibt benutzbar
        var piece = await session.SynthesizeAsync("Ein Satz.", 0);
        Assert.That(File.Exists(piece.FilePath), Is.True);
    }

    [Test]
    public async Task CrashDuringPiece_RestartsOnce_AndContinuesWithSamePiece()
    {
        var (service, runner, _) = Create();
        runner.CrashOnLine.Add(2);
        await using var session = await OpenAsync(service);

        await session.SynthesizeAsync("Erstes Stück.", 0);
        var piece = await session.SynthesizeAsync("Zweites Stück.", 0);

        Assert.That(session.EngineStarts, Is.EqualTo(2));
        Assert.That(runner.Processes[0].Killed, Is.True);
        Assert.That(runner.Lines, Has.Count.EqualTo(3));
        Assert.That(JsonDocument.Parse(runner.Lines[2]).RootElement.GetProperty("text").GetString(), Is.EqualTo("Zweites Stück."));
        Assert.That(File.Exists(piece.FilePath), Is.True);
    }

    [Test]
    public async Task CrashTwice_GivesClearMessage_InsteadOfHanging()
    {
        var (service, runner, _) = Create();
        runner.CrashOnLine.Add(1);
        runner.CrashOnLine.Add(2);
        await using var session = await OpenAsync(service);

        var task = session.SynthesizeAsync("Ein Satz.", 0);
        Assert.That(await Task.WhenAny(task, Task.Delay(TimeSpan.FromSeconds(10))), Is.SameAs(task), "kein Hängen");
        var ex = Assert.ThrowsAsync<LlmServiceException>(() => task);
        Assert.That(ex!.Message, Does.Contain("unerwartet beendet").And.Contain("Neustart"));
        Assert.That(ex.Detail, Does.Contain("Absturz (Test)"));
        Assert.That(session.EngineStarts, Is.EqualTo(2));
    }

    [Test]
    public async Task ProcessEndedBetweenPieces_IsRestartedForNextPiece()
    {
        var (service, runner, _) = Create();
        await using var session = await OpenAsync(service);
        await session.SynthesizeAsync("Erstes Stück.", 0);

        await runner.Processes[0].KillAsync(); // z. B. Speicher voll, von außen beendet
        await session.SynthesizeAsync("Zweites Stück.", 0);

        Assert.That(session.EngineStarts, Is.EqualTo(2));
    }

    [Test]
    public async Task Cancel_KillsProgram_AndNextPieceStartsAgain()
    {
        var (service, runner, _) = Create();
        runner.Hang.Add(1);
        await using var session = await OpenAsync(service);
        using var cts = new CancellationTokenSource();

        var task = session.SynthesizeAsync("Hängt.", 0, cts.Token);
        cts.Cancel();

        Assert.That(async () => await task, Throws.InstanceOf<OperationCanceledException>());
        Assert.That(runner.Processes[0].Killed, Is.True);

        var piece = await session.SynthesizeAsync("Weiter.", 0);
        Assert.That(session.EngineStarts, Is.EqualTo(2));
        Assert.That(File.Exists(piece.FilePath), Is.True);
    }

    [Test]
    public async Task ReleaseEngine_KillsProgram_KeepsPieces()
    {
        var (service, runner, _) = Create();
        await using var session = await OpenAsync(service);
        var piece = await session.SynthesizeAsync("Ein Satz.", 0);

        await session.ReleaseEngineAsync();

        Assert.That(runner.Processes[0].Killed, Is.True);
        Assert.That(File.Exists(piece.FilePath), Is.True);
        var again = await session.SynthesizeAsync("Ein Satz.", 0);
        Assert.That(again.FilePath, Is.EqualTo(piece.FilePath));
        Assert.That(session.EngineStarts, Is.EqualTo(1), "Zwischenspeicher braucht kein Programm");
    }

    [Test]
    public async Task Dispose_KillsProgram_AndDeletesWorkDirectory()
    {
        var (service, runner, _) = Create();
        var session = await OpenAsync(service);
        await session.SynthesizeAsync("Ein Satz.", 0);
        var dir = session.WorkDirectory;
        Assert.That(File.Exists(Path.Combine(dir, ".lock")), Is.True);

        await session.DisposeAsync();

        Assert.That(runner.Processes[0].Killed, Is.True);
        Assert.That(Directory.Exists(dir), Is.False);
        Assert.ThrowsAsync<ObjectDisposedException>(() => session.SynthesizeAsync("Noch einer.", 0));
    }

    [Test]
    public async Task TwoSessions_RunTwoProcesses_WithSeparateWorkDirectories()
    {
        var (service, runner, _) = Create();
        await using var a = await OpenAsync(service);
        await using var b = await OpenAsync(service);

        var pa = a.SynthesizeAsync("Audio-Reiter.", 0);
        var pb = b.SynthesizeAsync("Video-Reiter.", 0);
        await Task.WhenAll(pa, pb);

        Assert.That(runner.Processes, Has.Count.EqualTo(2));
        Assert.That(a.WorkDirectory, Is.Not.EqualTo(b.WorkDirectory));
        Assert.That(File.Exists(pa.Result.FilePath) && File.Exists(pb.Result.FilePath), Is.True);
    }

    [Test]
    public void OpenSession_WithoutVoice_IsRejected_WithoutStartingProgram()
    {
        var (service, runner, voices) = Create();
        voices.Problem = OfflineVoiceProblem.VoiceMissing;

        Assert.ThrowsAsync<LlmServiceException>(() => service.OpenSessionAsync(Context()));
        Assert.That(runner.Processes, Is.Empty);
    }

    [Test]
    public void StartFailure_IsReportedAsMessage()
    {
        var voices = new PiperTextToSpeechServiceTests.FakeVoices(_root);
        var service = new PiperTextToSpeechService(voices, new PiperTextToSpeechServiceTests.FakeRunner(), new ThrowingRunner());

        Assert.ThrowsAsync<LlmServiceException>(async () =>
        {
            await using var session = await service.OpenSessionAsync(Context());
            await session.SynthesizeAsync("Ein Satz.", 0);
        });
    }

    private sealed class ThrowingRunner : IStreamingProcessRunner
    {
        public IRunningProcess Start(string executable, IReadOnlyList<string> arguments, string workingDirectory) =>
            throw new System.ComponentModel.Win32Exception(2, "Datei nicht gefunden");
    }

    [TestCase("work/a/raw_00001.wav", "work/a/raw_00001.wav", true)]
    [TestCase("work\\a\\raw_00001.wav", "work/a/raw_00001.wav", true)]
    [TestCase("./work/a/raw_00001.wav", "work/a/raw_00001.wav", true)]
    [TestCase("C:/Users/x/Piper/work/a/raw_00001.wav", "work/a/raw_00001.wav", true)]
    [TestCase("work/a/raw_00002.wav", "work/a/raw_00001.wav", false)]
    [TestCase("xwork/a/raw_00001.wav", "work/a/raw_00001.wav", false)]
    public void SamePath_ComparesReportedPath(string reported, string expected, bool same) =>
        Assert.That(PiperPieceSession.SamePath(reported, expected), Is.EqualTo(same));
}
