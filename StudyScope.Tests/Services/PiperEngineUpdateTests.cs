using System.IO.Compression;
using System.Net;
using System.Security.Cryptography;
using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Models;
using StudyScope.Infrastructure.Services;

namespace StudyScope.Tests.Services;

/// <summary>
/// Älterer Programmstand der Offline-Stimme (z. B. „1.8.0+d82a3ca“ aus StudyScope 1.6.0, wenn 1.7.0 „1.8.0+d82a3ca.2“ braucht):
/// wird als Update erkannt statt als „nicht eingerichtet“, das Update ersetzt den alten Stand erst nach Erfolg,
/// Stimmen bleiben immer. Ohne Netz (HttpMessageHandler-Attrappe).
/// </summary>
[TestFixture]
public class PiperEngineUpdateTests
{
    private const string OldVersion = "1.0.0+alt";
    private string _root = null!;

    [SetUp]
    public void SetUp()
    {
        _root = Path.Combine(Path.GetTempPath(), "StudyScopePiperUpdate_" + Guid.NewGuid().ToString("N"));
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

    private static byte[] EngineZip()
    {
        using var memory = new MemoryStream();
        using (var zip = new ZipArchive(memory, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var (name, content) in new[] { ("piper/piper_exe.exe", "neu"), ("piper/espeak-ng-data/phontab", "daten"), ("piper/COPYING", "GPL") })
            {
                using var writer = new StreamWriter(zip.CreateEntry(name).Open());
                writer.Write(content);
            }
        }
        return memory.ToArray();
    }

    private sealed class FakeHandler(Dictionary<string, byte[]> files) : HttpMessageHandler
    {
        public HttpStatusCode Status { get; set; } = HttpStatusCode.OK;
        public Action? BeforeResponse { get; set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            BeforeResponse?.Invoke();
            cancellationToken.ThrowIfCancellationRequested();
            if (Status != HttpStatusCode.OK) return Task.FromResult(new HttpResponseMessage(Status));
            return Task.FromResult(files.TryGetValue(request.RequestUri!.ToString(), out var data)
                ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(data) }
                : new HttpResponseMessage(HttpStatusCode.NotFound));
        }
    }

    private (PiperVoiceManager Manager, FakeHandler Handler, PiperVoiceInfo Voice) Create(string? zipSha = null, string rid = "win-x64")
    {
        var zip = EngineZip();
        var engine = new PiperEngineInfo("9.9.9+test", rid, FileFor("engine.zip", zip, zipSha), "piper_exe.exe");
        var model = new byte[] { 1, 2, 3 };
        var voice = new PiperVoiceInfo("de_DE-test-medium", "de", "Testprofil-Stimme", FileFor("test.onnx", model),
            FileFor("test.onnx.json", "{}"u8.ToArray()), FileFor("MODEL_CARD", "card"u8.ToArray()), 22050, "CC0", "Test", "https://example.org/", 0.5, 0.333);
        var handler = new FakeHandler(new Dictionary<string, byte[]> { [engine.Archive.Url] = zip });
        var manager = new PiperVoiceManager(_root, new HttpClient(handler), engine, new[] { voice }, () => true);
        return (manager, handler, voice);
    }

    /// <summary>Legt einen vollständigen älteren Programmstand an, wie ihn eine frühere StudyScope-Version hinterlässt.</summary>
    private string CreateOldEngine(string rid = "win-x64", bool withMarker = true, string version = OldVersion)
    {
        var dir = Path.Combine(_root, "engine", version);
        Directory.CreateDirectory(Path.Combine(dir, "piper", "espeak-ng-data"));
        File.WriteAllText(Path.Combine(dir, "piper", "piper_exe.exe"), "alt");
        File.WriteAllText(Path.Combine(dir, "piper", "espeak-ng-data", "phontab"), "daten");
        if (withMarker)
            File.WriteAllText(Path.Combine(dir, PiperVoiceManager.EngineMarkerFileName),
                $$"""{"version":"{{version.Replace("+", "\\u002B")}}","rid":"{{rid}}","sha256":"{{new string('a', 64)}}"}""");
        return dir;
    }

    private void CreateVoiceFiles(PiperVoiceInfo voice)
    {
        var dir = Path.Combine(_root, "voices", voice.Key);
        Directory.CreateDirectory(dir);
        File.WriteAllBytes(Path.Combine(dir, voice.Model.FileName), new byte[] { 1, 2, 3 });
        File.WriteAllBytes(Path.Combine(dir, voice.Config.FileName), "{}"u8.ToArray());
        File.WriteAllBytes(Path.Combine(dir, voice.ModelCard.FileName), "card"u8.ToArray());
    }

    [Test]
    public void OlderEngine_IsReportedAsOutdated_NotAsMissing()
    {
        var (manager, _, voice) = Create();
        CreateOldEngine();
        CreateVoiceFiles(voice);

        Assert.That(manager.IsEngineInstalled, Is.False);
        Assert.That(manager.OutdatedEngineVersion, Is.EqualTo(OldVersion), "Version aus installed.json (\\u002B → +)");
        Assert.That(manager.ProblemFor("de"), Is.EqualTo(OfflineVoiceProblem.EngineOutdated));
        Assert.That(manager.IsVoiceInstalled(voice.Key), Is.True);
    }

    [Test]
    public void EngineOfOtherPlatform_OrWithoutMarker_IsNotAnUpdate()
    {
        var (manager, _, _) = Create();
        CreateOldEngine(rid: "linux-x64");
        CreateOldEngine(withMarker: false, version: "0.9.0+ohne");

        Assert.That(manager.OutdatedEngineVersion, Is.Null);
        Assert.That(manager.ProblemFor("de"), Is.EqualTo(OfflineVoiceProblem.EngineMissing));
    }

    [Test]
    public async Task CurrentEngineInstalled_NoUpdateReported()
    {
        var (manager, _, _) = Create();
        await manager.InstallEngineAsync();

        Assert.That(manager.IsEngineInstalled, Is.True);
        Assert.That(manager.OutdatedEngineVersion, Is.Null);
    }

    [Test]
    public async Task Update_ReplacesOldEngine_KeepsVoices()
    {
        var (manager, _, voice) = Create();
        var old = CreateOldEngine();
        CreateVoiceFiles(voice);

        await manager.InstallEngineAsync();

        Assert.That(manager.IsEngineInstalled, Is.True);
        Assert.That(File.ReadAllText(manager.EngineExecutablePath), Is.EqualTo("neu"));
        Assert.That(Directory.Exists(old), Is.False, "alter Stand nach Erfolg entfernt");
        Assert.That(manager.OutdatedEngineVersion, Is.Null);
        Assert.That(manager.IsVoiceInstalled(voice.Key), Is.True, "Stimmen bleiben");
        Assert.That(manager.ProblemFor("de"), Is.EqualTo(OfflineVoiceProblem.None));
        Assert.That(Directory.GetDirectories(Path.Combine(_root, "engine")).Select(Path.GetFileName), Is.EqualTo(new[] { "9.9.9+test" }));
    }

    [Test]
    public void FailedUpdate_WrongChecksum_KeepsOldEngine()
    {
        var (manager, _, voice) = Create(zipSha: new string('0', 64));
        var old = CreateOldEngine();
        CreateVoiceFiles(voice);

        Assert.ThrowsAsync<OfflineVoiceException>(() => manager.InstallEngineAsync());

        Assert.That(File.ReadAllText(Path.Combine(old, "piper", "piper_exe.exe")), Is.EqualTo("alt"));
        Assert.That(manager.ProblemFor("de"), Is.EqualTo(OfflineVoiceProblem.EngineOutdated));
        Assert.That(manager.IsVoiceInstalled(voice.Key), Is.True);
        Assert.That(Directory.GetFiles(_root, "*.part", SearchOption.AllDirectories), Is.Empty);
    }

    [Test]
    public void FailedUpdate_HttpError_KeepsOldEngine()
    {
        var (manager, handler, _) = Create();
        var old = CreateOldEngine();
        handler.Status = HttpStatusCode.ServiceUnavailable;

        Assert.ThrowsAsync<OfflineVoiceException>(() => manager.InstallEngineAsync());

        Assert.That(Directory.Exists(old), Is.True);
        Assert.That(manager.OutdatedEngineVersion, Is.EqualTo(OldVersion));
    }

    [Test]
    public void CancelledUpdate_KeepsOldEngine()
    {
        var (manager, handler, _) = Create();
        var old = CreateOldEngine();
        using var cts = new CancellationTokenSource();
        handler.BeforeResponse = cts.Cancel;

        Assert.CatchAsync<OperationCanceledException>(() => manager.InstallEngineAsync(null, cts.Token));

        Assert.That(Directory.Exists(old), Is.True);
        Assert.That(manager.ProblemFor("de"), Is.EqualTo(OfflineVoiceProblem.EngineOutdated));
    }

    [Test]
    public async Task LeftoverOfCurrentVersion_IsReplaced()
    {
        var (manager, _, _) = Create();
        var leftover = Path.Combine(_root, "engine", "9.9.9+test");
        Directory.CreateDirectory(leftover);
        File.WriteAllText(Path.Combine(leftover, "rest.txt"), "unvollständig");

        await manager.InstallEngineAsync();

        Assert.That(manager.IsEngineInstalled, Is.True);
        Assert.That(File.Exists(Path.Combine(leftover, "rest.txt")), Is.False);
    }
}
