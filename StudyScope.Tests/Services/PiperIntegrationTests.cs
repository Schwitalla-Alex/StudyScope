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
            Task.FromResult(files.TryGetValue(request.RequestUri!.AbsoluteUri, out var path)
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

    /// <summary>
    /// Sprachen der Welle 1 (Punkt 11): Jede Stimme spricht über den echten Dienst einen Satz mit 11–18 Wörtern.
    /// Fehlt das espeak-Wörterbuch im Programmpaket, liefert piper_exe still fast nichts (Paket .2: 0,1–0,4 s statt
    /// 4,7–6,4 s mit Paket .3, gemessen 01.12.2026) – daher die Untergrenze 270 Wörter/Min., Obergrenze 90 Wörter/Min. Die WAV-Dateien bleiben unter
    /// STUDYSCOPE_PIPER_SAMPLES_DIR zum Anhören, falls gesetzt.
    /// </summary>
    [TestCase("fr", "La photosynthèse transforme l’énergie lumineuse en énergie chimique dans les chloroplastes des plantes vertes.")]
    [TestCase("es", "La fotosíntesis transforma la energía de la luz en energía química dentro de los cloroplastos de las plantas.")]
    [TestCase("it", "La fotosintesi trasforma l’energia luminosa in energia chimica nei cloroplasti delle piante verdi.")]
    [TestCase("pt", "A fotossíntese transforma a energia luminosa em energia química nos cloroplastos das plantas verdes.")]
    [TestCase("nl", "Fotosynthese zet lichtenergie om in chemische energie in de bladgroenkorrels van groene planten.")]
    [TestCase("pl", "Fotosynteza przekształca energię świetlną w energię chemiczną w chloroplastach zielonych roślin.")]
    public async Task RealPiper_WaveOneLanguages_SpeakPlausibly(string language, string sentence)
    {
        var manager = await InstallAsync();
        Assert.That(manager.ProblemFor(language), Is.EqualTo(OfflineVoiceProblem.None));
        var service = new PiperTextToSpeechService(manager);
        var summary = new AudioSummary
        {
            Language = language,
            Format = AudioScriptFormat.Summary,
            Segments = { new AudioSegment { Speaker = "Sprecherin", Text = sentence } }
        };
        var target = Path.Combine(_root, "Beiträge", language + ".wav");

        var result = await service.SynthesizeToFileAsync(summary, new SpeechContext(new SpeechSettings(), null, language), target, null);

        var audio = WavAudio.Decode(await File.ReadAllBytesAsync(target));
        var words = sentence.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
        Assert.That(audio.SampleRate, Is.EqualTo(22050));
        Assert.That(result.DurationSeconds, Is.InRange(words * 60.0 / 270, words * 60.0 / 90), $"{language}: {result.DurationSeconds} s");
        TestContext.Out.WriteLine($"{language}: {result.DurationSeconds} s für {words} Wörter ({PiperCatalog.VoicesFor(language)[0].Voice.Key})");
        if (Environment.GetEnvironmentVariable("STUDYSCOPE_PIPER_SAMPLES_DIR") is { Length: > 0 } samples)
        {
            Directory.CreateDirectory(samples);
            File.Copy(target, Path.Combine(samples, language + ".wav"), overwrite: true);
        }
    }

    private sealed class Progress(Action<SpeechSynthesisProgress> report) : IProgress<SpeechSynthesisProgress>
    {
        public void Report(SpeechSynthesisProgress value) => report(value);
    }
}
