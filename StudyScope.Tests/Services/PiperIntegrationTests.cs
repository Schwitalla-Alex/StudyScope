using System.Net;
using System.Security.Cryptography;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Models;
using StudyScope.Infrastructure.Services;

namespace StudyScope.Tests.Services;

/// <summary>
/// Offline-Stimme mit dem echten Piper-Programm (nur lokal, nicht in der CI – Download über 120 MB, Entscheidung H):
/// Installation über den echten Download-Weg (lokale Dateien hinter einer HTTP-Attrappe, echte SHA-256 der
/// Katalog-Stimmen), danach Sprechen auf Deutsch und Englisch mit exakten Startzeiten.
/// Voraussetzung: <c>STUDYSCOPE_PIPER_ENGINE_ZIP</c> = Pfad zu <c>piper-engine-…-win-x64.zip</c> (Linux:
/// <c>…-linux-x64.tar.gz</c>, dann mit Probelauf und Rechteprüfung) und
/// <c>STUDYSCOPE_PIPER_VOICES_DIR</c> = Ordner mit den Dateien der Katalog-Stimmen
/// (<c>&lt;Schlüssel&gt;.onnx</c>, <c>.onnx.json</c>, <c>&lt;Schlüssel&gt;.MODEL_CARD</c>); sonst übersprungen.
/// </summary>
[TestFixture]
[Category("Integration")]
[Platform("Win,Linux")]
public class PiperIntegrationTests
{
    private string _root = null!;

    [SetUp]
    public void SetUp()
    {
        _root = Path.Combine(Path.GetTempPath(), "StudyScope Piper Ümlaut " + Guid.NewGuid().ToString("N")[..8]);
        Directory.CreateDirectory(_root);
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_root))
            Directory.Delete(_root, recursive: true);
    }

    private sealed class LocalFiles(Dictionary<string, string> files) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(files.TryGetValue(request.RequestUri!.ToString(), out var path)
                ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new StreamContent(File.OpenRead(path)) }
                : new HttpResponseMessage(HttpStatusCode.NotFound));
    }

    private async Task<PiperVoiceManager> InstallAsync()
    {
        var zip = Environment.GetEnvironmentVariable("STUDYSCOPE_PIPER_ENGINE_ZIP");
        var voicesDir = Environment.GetEnvironmentVariable("STUDYSCOPE_PIPER_VOICES_DIR");
        if (string.IsNullOrWhiteSpace(zip) || !File.Exists(zip) || string.IsNullOrWhiteSpace(voicesDir) || !Directory.Exists(voicesDir))
            Assert.Ignore("Echtes Piper nicht bereitgestellt (STUDYSCOPE_PIPER_ENGINE_ZIP, STUDYSCOPE_PIPER_VOICES_DIR).");

        var zipBytes = await File.ReadAllBytesAsync(zip!);
        var linux = OperatingSystem.IsLinux();
        Assert.That(zip!.EndsWith(".tar.gz", StringComparison.OrdinalIgnoreCase), Is.EqualTo(linux), "Paket passend zum System angeben");
        var engine = new PiperEngineInfo(PiperCatalog.EngineVersion, linux ? "linux-x64" : "win-x64",
            new PiperFile("https://example.org/" + Path.GetFileName(zip), zipBytes.Length, Convert.ToHexStringLower(SHA256.HashData(zipBytes)), Path.GetFileName(zip!)),
            linux ? "piper_exe" : "piper_exe.exe", linux ? PiperCatalog.LinuxMinimumGlibc : null);
        var files = new Dictionary<string, string> { [engine.Archive.Url] = zip! };
        foreach (var voice in PiperCatalog.Voices)
        {
            files[voice.Model.Url] = Path.Combine(voicesDir!, voice.Key + ".onnx");
            files[voice.Config.Url] = Path.Combine(voicesDir!, voice.Key + ".onnx.json");
            files[voice.ModelCard.Url] = Path.Combine(voicesDir!, voice.Key + ".MODEL_CARD");
        }

        var manager = new PiperVoiceManager(_root, new HttpClient(new LocalFiles(files)), engine);
        if (!manager.IsRuntimeAvailable)
            Assert.Ignore("Visual-C++-Laufzeit fehlt auf diesem Rechner.");
        await manager.InstallEngineAsync();
        foreach (var voice in PiperCatalog.Voices)
            await manager.InstallVoiceAsync(voice.Key);
        Assert.That(manager.ProblemFor("de"), Is.EqualTo(OfflineVoiceProblem.None));
        Assert.That(manager.ProblemFor("en"), Is.EqualTo(OfflineVoiceProblem.None));
        return manager;
    }

    [Test]
    public async Task RealPiper_GermanPodcastAndEnglish_WithExactStarts()
    {
        var manager = await InstallAsync();
        var service = new PiperTextToSpeechService(manager);

        var german = new AudioSummary
        {
            Language = "de",
            Format = AudioScriptFormat.Podcast,
            Segments =
            {
                new AudioSegment { Speaker = "Moderatorin", Text = "Was versteht man unter Photosynthese?" },
                new AudioSegment { Speaker = "Experte", Text = "Grüne Pflanzen wandeln mithilfe von Lichtenergie Kohlenstoffdioxid und Wasser in Traubenzucker und Sauerstoff um." },
                new AudioSegment { Speaker = "Moderatorin", Text = "Und wo geschieht das?" }
            }
        };
        var target = Path.Combine(_root, "Beiträge", "photosynthese.wav");
        var reports = new List<SpeechSynthesisProgress>();

        var result = await service.SynthesizeToFileAsync(german, new SpeechContext(new SpeechSettings(), null, "de"), target,
            new Progress(reports.Add));

        var audio = WavAudio.Decode(await File.ReadAllBytesAsync(target));
        Assert.That(audio.SampleRate, Is.EqualTo(22050));
        Assert.That(audio.BitsPerSample, Is.EqualTo(16));
        Assert.That(result.DurationSeconds, Is.InRange(7.0, 16.0));
        Assert.That(result.SegmentStartSeconds[0], Is.EqualTo(0));
        Assert.That(result.SegmentStartSeconds[1], Is.InRange(1.0, 5.0));
        Assert.That(result.SegmentStartSeconds[2], Is.GreaterThan(result.SegmentStartSeconds[1] + 4));
        Assert.That(reports.Last().Fraction, Is.EqualTo(1));
        Assert.That(Directory.Exists(Path.Combine(_root, "work")), Is.False);

        var message = await service.TestConnectionAsync(new SpeechContext(new SpeechSettings(), null, "en"));
        Assert.That(message, Does.Contain("Joe"));
        TestContext.Out.WriteLine($"de: {result.DurationSeconds} s, Starts {string.Join(", ", result.SegmentStartSeconds)}; {message}");
    }

    private sealed class Progress(Action<SpeechSynthesisProgress> report) : IProgress<SpeechSynthesisProgress>
    {
        public void Report(SpeechSynthesisProgress value) => report(value);
    }
}
