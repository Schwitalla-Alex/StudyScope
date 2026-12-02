using System.IO.Compression;
using System.Net;
using System.Security.Cryptography;
using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Models;
using StudyScope.Infrastructure.Services;

namespace StudyScope.Tests.Services;

/// <summary>
/// Herunterladen und Verwalten der Offline-Stimme ohne Netz (HttpMessageHandler-Attrappe): nur auf Aufruf, Prüfung
/// von Größe und SHA-256, keine <c>.part</c>-Reste, sicheres Entpacken (Zip-Slip), Zustände für die Verfügbarkeit.
/// </summary>
[TestFixture]
public class PiperVoiceManagerTests
{
    private string _root = null!;

    [SetUp]
    public void SetUp()
    {
        _root = Path.Combine(Path.GetTempPath(), "StudyScopePiper_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_root);
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_root))
            Directory.Delete(_root, recursive: true);
    }

    private static string Sha(byte[] data) => Convert.ToHexStringLower(SHA256.HashData(data));

    private static PiperFile FileFor(string name, byte[] data, string? sha = null) =>
        new("https://example.org/" + name, data.Length, sha ?? Sha(data), name);

    /// <summary>ZIP wie das Release: Ordner piper/ mit Programm, Sprachdaten und Lizenz.</summary>
    private static byte[] EngineZip(params (string Name, string Content)[] extra)
    {
        using var memory = new MemoryStream();
        using (var zip = new ZipArchive(memory, ZipArchiveMode.Create, leaveOpen: true))
        {
            void Add(string name, string content)
            {
                using var writer = new StreamWriter(zip.CreateEntry(name).Open());
                writer.Write(content);
            }
            Add("piper/piper_exe.exe", "programm");
            Add("piper/espeak-ng-data/phontab", "daten");
            Add("piper/COPYING", "GPL");
            foreach (var (name, content) in extra) Add(name, content);
        }
        return memory.ToArray();
    }

    private static PiperVoiceInfo TestVoice(string key, string language, byte[] model, byte[] config, byte[] card, string? modelSha = null) =>
        new(key, language, "Testprofil-Stimme", FileFor(key + ".onnx", model, modelSha), FileFor(key + ".onnx.json", config), FileFor("MODEL_CARD", card),
            22050, "CC0", "Test", "https://example.org/", 0.5, 0.333);

    private sealed class FakeHandler(Dictionary<string, byte[]> files) : HttpMessageHandler
    {
        public List<string> Requests { get; } = new();
        public HttpStatusCode Status { get; set; } = HttpStatusCode.OK;
        public Func<string, Task>? BeforeResponse { get; set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var url = request.RequestUri!.ToString();
            Requests.Add(url);
            if (BeforeResponse != null) await BeforeResponse(url);
            if (Status != HttpStatusCode.OK) return new HttpResponseMessage(Status);
            return files.TryGetValue(url, out var data)
                ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(data) }
                : new HttpResponseMessage(HttpStatusCode.NotFound);
        }
    }

    private (PiperVoiceManager Manager, FakeHandler Handler, PiperVoiceInfo Voice) Create(byte[]? zip = null, string? zipSha = null,
        bool runtime = true, string? voiceModelSha = null, byte[]? servedModel = null)
    {
        zip ??= EngineZip();
        var engine = new PiperEngineInfo("9.9.9+test", "win-x64", FileFor("engine.zip", zip, zipSha), "piper_exe.exe");
        var model = new byte[] { 1, 2, 3, 4, 5 };
        var voice = TestVoice("de_DE-test-medium", "de", model, "{}"u8.ToArray(), "card"u8.ToArray(), voiceModelSha);
        var handler = new FakeHandler(new Dictionary<string, byte[]>
        {
            [engine.Archive.Url] = zip,
            [voice.Model.Url] = servedModel ?? model,
            [voice.Config.Url] = "{}"u8.ToArray(),
            [voice.ModelCard.Url] = "card"u8.ToArray()
        });
        var manager = new PiperVoiceManager(_root, new HttpClient(handler), engine, new[] { voice }, () => runtime);
        return (manager, handler, voice);
    }

    [Test]
    public void NothingIsDownloaded_WithoutExplicitCall()
    {
        var (manager, handler, voice) = Create();

        Assert.That(manager.ProblemFor("de"), Is.EqualTo(OfflineVoiceProblem.EngineMissing));
        Assert.That(manager.IsVoiceInstalled(voice.Key), Is.False);
        Assert.That(handler.Requests, Is.Empty);
    }

    [Test]
    public async Task InstallEngineAndVoice_VerifiesAndReportsReady()
    {
        var (manager, _, voice) = Create();
        var reports = new List<OfflineDownloadProgress>();
        var changed = 0;
        manager.Changed += () => changed++;

        await manager.InstallEngineAsync(new SyncProgress<OfflineDownloadProgress>(reports.Add));
        Assert.That(manager.IsEngineInstalled, Is.True);
        Assert.That(manager.ProblemFor("de"), Is.EqualTo(OfflineVoiceProblem.VoiceMissing));
        Assert.That(File.Exists(manager.EngineExecutablePath), Is.True);
        Assert.That(manager.EngineExecutablePath, Does.StartWith(Path.Combine(_root, "engine", "9.9.9+test", "piper")));
        Assert.That(reports.Last().Fraction, Is.EqualTo(1));

        await manager.InstallVoiceAsync(voice.Key);
        Assert.That(manager.ProblemFor("de"), Is.EqualTo(OfflineVoiceProblem.None));
        Assert.That(manager.ProblemFor("de-AT"), Is.EqualTo(OfflineVoiceProblem.None));
        Assert.That(manager.InstalledVoiceFor("de")?.Key, Is.EqualTo(voice.Key));
        Assert.That(changed, Is.EqualTo(2));
        Assert.That(Directory.GetFiles(_root, "*.part", SearchOption.AllDirectories), Is.Empty);
        Assert.That(Directory.Exists(Path.Combine(_root, "downloads")), Is.False, "ZIP wird nach dem Entpacken gelöscht");
    }

    [Test]
    public void WrongChecksum_DeletesFile_AndReportsIt()
    {
        var (manager, _, _) = Create(zipSha: new string('0', 64));

        var ex = Assert.ThrowsAsync<OfflineVoiceException>(() => manager.InstallEngineAsync());

        Assert.That(ex!.Message, Does.Contain("engine.zip").And.Contain("Prüfsumme"));
        Assert.That(manager.IsEngineInstalled, Is.False);
        Assert.That(Directory.GetFiles(_root, "*", SearchOption.AllDirectories), Is.Empty, "keine .part- oder halben Dateien");
    }

    [Test]
    public void LargerThanExpected_IsRejected()
    {
        var (manager, _, voice) = Create(servedModel: new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 });

        Assert.ThrowsAsync<OfflineVoiceException>(() => manager.InstallVoiceAsync(voice.Key));
        Assert.That(manager.IsVoiceInstalled(voice.Key), Is.False);
        Assert.That(Directory.GetFiles(_root, "*.part", SearchOption.AllDirectories), Is.Empty);
    }

    [Test]
    public void HttpError_GivesMessageWithStatus()
    {
        var (manager, handler, _) = Create();
        handler.Status = HttpStatusCode.ServiceUnavailable;

        var ex = Assert.ThrowsAsync<OfflineVoiceException>(() => manager.InstallEngineAsync());

        Assert.That(ex!.Message, Does.Contain("503"));
        Assert.That(manager.IsEngineInstalled, Is.False);
    }

    [Test]
    public void Cancel_LeavesNoPartFiles()
    {
        var (manager, handler, voice) = Create();
        using var cts = new CancellationTokenSource();
        handler.BeforeResponse = _ => { cts.Cancel(); return Task.CompletedTask; };

        Assert.CatchAsync<OperationCanceledException>(() => manager.InstallVoiceAsync(voice.Key, null, cts.Token));
        Assert.That(manager.IsVoiceInstalled(voice.Key), Is.False);
        Assert.That(Directory.GetFiles(_root, "*.part", SearchOption.AllDirectories), Is.Empty);
    }

    [TestCase("../boese.txt")]
    [TestCase("piper/../../boese.txt")]
    public void ZipSlip_IsRejected_AndNothingIsWrittenOutside(string entry)
    {
        var zip = EngineZip((entry, "x"));
        var (manager, _, _) = Create(zip: zip);

        var ex = Assert.ThrowsAsync<OfflineVoiceException>(() => manager.InstallEngineAsync());

        Assert.That(ex!.Detail, Does.Contain("boese.txt"));
        Assert.That(File.Exists(Path.Combine(Path.GetDirectoryName(_root)!, "boese.txt")), Is.False);
        Assert.That(manager.IsEngineInstalled, Is.False);
        Assert.That(Directory.Exists(Path.Combine(_root, "engine", "9.9.9+test.part")), Is.False);
    }

    [Test]
    public void ArchiveWithoutProgram_IsRejected()
    {
        using var memory = new MemoryStream();
        using (var zip = new ZipArchive(memory, ZipArchiveMode.Create, leaveOpen: true))
            zip.CreateEntry("piper/README.txt");
        var (manager, _, _) = Create(zip: memory.ToArray());

        Assert.ThrowsAsync<OfflineVoiceException>(() => manager.InstallEngineAsync());
        Assert.That(manager.IsEngineInstalled, Is.False);
    }

    [Test]
    public async Task AlreadyInstalledFiles_AreNotDownloadedAgain()
    {
        var (manager, handler, voice) = Create();
        await manager.InstallVoiceAsync(voice.Key);
        var first = handler.Requests.Count;

        await manager.InstallVoiceAsync(voice.Key);

        Assert.That(handler.Requests.Count, Is.EqualTo(first));
    }

    [Test]
    public async Task SharedModel_InstalledOnce_RemovedTogether()
    {
        var (_, handler, voice) = Create();
        var second = voice with { Key = "de_DE-test_zwei-medium", ModelKey = voice.Key, SpeakerId = 1 };
        var manager = new PiperVoiceManager(_root, new HttpClient(handler), null, new[] { voice, second }, () => true);

        await manager.InstallVoiceAsync(second.Key);
        Assert.That(manager.IsVoiceInstalled(voice.Key), Is.True, "Dateien liegen im Ordner des Modells");
        Assert.That(manager.VoiceModelPath(second), Is.EqualTo(manager.VoiceModelPath(voice)));
        Assert.That(Directory.Exists(Path.Combine(_root, "voices", second.Key)), Is.False);
        Assert.That(manager.InstalledVoicesFor("de").Select(v => v.Voice.Key), Is.EqualTo(new[] { voice.Key, second.Key }));

        var requests = handler.Requests.Count;
        await manager.InstallVoiceAsync(voice.Key);
        Assert.That(handler.Requests, Has.Count.EqualTo(requests), "kein zweiter Download");

        manager.RemoveVoice(second.Key);
        Assert.That(manager.IsVoiceInstalled(voice.Key), Is.False, "Entfernen gilt für das ganze Modell");
    }

    [Test]
    public async Task Remove_DeletesOnlyTheChosenPart()
    {
        var (manager, _, voice) = Create();
        await manager.InstallEngineAsync();
        await manager.InstallVoiceAsync(voice.Key);

        manager.RemoveVoice(voice.Key);
        Assert.That(manager.IsVoiceInstalled(voice.Key), Is.False);
        Assert.That(manager.IsEngineInstalled, Is.True);

        manager.RemoveEngine();
        Assert.That(manager.IsEngineInstalled, Is.False);
        Assert.That(manager.ProblemFor("de"), Is.EqualTo(OfflineVoiceProblem.EngineMissing));
    }

    [Test]
    public async Task Problems_InOrder_PlatformRuntimeEngineLanguageVoice()
    {
        var unsupported = new PiperVoiceManager(_root, new HttpClient(new FakeHandler(new())), engine: null,
            voices: Array.Empty<PiperVoiceInfo>(), runtimeAvailable: () => true, useCatalogEngine: false);
        Assert.That(unsupported.ProblemFor("de"), Is.EqualTo(OfflineVoiceProblem.PlatformNotSupported));
        Assert.ThrowsAsync<OfflineVoiceException>(() => unsupported.InstallEngineAsync());

        var (noRuntime, _, _) = Create(runtime: false);
        Assert.That(noRuntime.ProblemFor("de"), Is.EqualTo(OfflineVoiceProblem.RuntimeMissing));

        var (manager, _, voice) = Create();
        await manager.InstallEngineAsync();
        Assert.That(manager.ProblemFor("tr"), Is.EqualTo(OfflineVoiceProblem.LanguageNotSupported));
        Assert.That(manager.ProblemFor("de"), Is.EqualTo(OfflineVoiceProblem.VoiceMissing));
        await manager.InstallVoiceAsync(voice.Key);
        Assert.That(manager.ProblemFor("de"), Is.EqualTo(OfflineVoiceProblem.None));
    }

    [Test]
    public void EngineWithoutPublishedChecksum_CannotBeDownloaded()
    {
        var engine = new PiperEngineInfo("9.9.9+test", "win-x64", new PiperFile("https://example.org/engine.zip", 0, "", "engine.zip"), "piper_exe.exe");
        var handler = new FakeHandler(new());
        var manager = new PiperVoiceManager(_root, new HttpClient(handler), engine, Array.Empty<PiperVoiceInfo>(), () => true);

        Assert.ThrowsAsync<OfflineVoiceException>(() => manager.InstallEngineAsync());
        Assert.That(handler.Requests, Is.Empty);
    }

    [Test]
    public void UnknownVoice_IsRejected_WithoutRequest()
    {
        var (manager, handler, _) = Create();

        Assert.ThrowsAsync<OfflineVoiceException>(() => manager.InstallVoiceAsync("xx_XX-unbekannt-medium"));
        Assert.That(handler.Requests, Is.Empty);
    }

    [Test]
    public void OnlyHttpsAddresses_AreFetched()
    {
        var data = new byte[] { 1 };
        var engine = new PiperEngineInfo("9.9.9+test", "win-x64", new PiperFile("http://example.org/engine.zip", 1, Sha(data), "engine.zip"), "piper_exe.exe");
        var handler = new FakeHandler(new() { ["http://example.org/engine.zip"] = data });
        var manager = new PiperVoiceManager(_root, new HttpClient(handler), engine, Array.Empty<PiperVoiceInfo>(), () => true);

        Assert.ThrowsAsync<OfflineVoiceException>(() => manager.InstallEngineAsync());
        Assert.That(handler.Requests, Is.Empty);
    }

    [Test]
    public void RuntimeCheck_PointsToOfficialInstaller()
    {
        var (manager, _, _) = Create();
        Assert.That(manager.RuntimeDownloadUrl, Is.EqualTo("https://aka.ms/vc14/vc_redist.x64.exe"));
        Assert.That(VcRuntimeCheck.RegistryKeyPath, Is.EqualTo(@"SOFTWARE\Microsoft\VisualStudio\14.0\VC\Runtimes\x64"));
        if (!OperatingSystem.IsWindows())
            Assert.That(VcRuntimeCheck.IsAvailable(), Is.True);
    }

    private sealed class SyncProgress<T>(Action<T> report) : IProgress<T>
    {
        public void Report(T value) => report(value);
    }
}
