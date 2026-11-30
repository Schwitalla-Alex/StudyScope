using System.ComponentModel;
using System.Formats.Tar;
using System.IO.Compression;
using System.Net;
using System.Security.Cryptography;
using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Models;
using StudyScope.Infrastructure.Services;

namespace StudyScope.Tests.Services;

/// <summary>
/// Offline-Stimme unter Linux (7-2) ohne Netz und ohne echtes Piper: sicheres Entpacken des tar.gz (keine Links,
/// Gerätedateien, Pfade außerhalb des Ziels; nur <c>piper_exe</c> ausführbar), glibc-Prüfung vor dem Download,
/// Probelauf nach dem Entpacken und Meldungen für typische Linux-Fehler.
/// </summary>
[TestFixture]
public class PiperLinuxTests
{
    private string _root = null!;

    [SetUp]
    public void SetUp()
    {
        _root = Path.Combine(Path.GetTempPath(), "StudyScopePiperLinux_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_root);
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_root))
            Directory.Delete(_root, recursive: true);
    }

    private static string Sha(byte[] data) => Convert.ToHexStringLower(SHA256.HashData(data));

    /// <summary>tar.gz wie das Release (<c>tar -czf … -C out piper</c>) plus zusätzliche Einträge.</summary>
    private static byte[] EngineTarGz(params TarEntry[] extra)
    {
        using var memory = new MemoryStream();
        using (var gzip = new GZipStream(memory, CompressionLevel.Fastest, leaveOpen: true))
        using (var tar = new TarWriter(gzip, TarEntryFormat.Gnu, leaveOpen: true))
        {
            tar.WriteEntry(new GnuTarEntry(TarEntryType.Directory, "piper/") { Mode = Mode(0x1ED) });
            tar.WriteEntry(File("piper/piper_exe", "programm", 0x1ED));
            // Absichtlich ausführbar und für alle schreibbar im Archiv – die App übernimmt das nicht
            tar.WriteEntry(File("piper/libpiper.so", "bibliothek", 0x1FF));
            tar.WriteEntry(new GnuTarEntry(TarEntryType.Directory, "piper/espeak-ng-data/") { Mode = Mode(0x1ED) });
            tar.WriteEntry(File("piper/espeak-ng-data/phontab", "daten", 0x1A4));
            tar.WriteEntry(File("piper/COPYING", "GPL", 0x1A4));
            foreach (var entry in extra) tar.WriteEntry(entry);
        }
        return memory.ToArray();
    }

    private static UnixFileMode Mode(int value) => (UnixFileMode)value;

    private static GnuTarEntry File(string name, string content, int mode = 0x1A4) =>
        new(TarEntryType.RegularFile, name) { DataStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(content)), Mode = Mode(mode) };

    private static GnuTarEntry Link(TarEntryType type, string name, string target) => new(type, name) { LinkName = target };

    private sealed class FakeHandler(Dictionary<string, byte[]> files) : HttpMessageHandler
    {
        public List<string> Requests { get; } = new();

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var url = request.RequestUri!.ToString();
            Requests.Add(url);
            return Task.FromResult(files.TryGetValue(url, out var data)
                ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(data) }
                : new HttpResponseMessage(HttpStatusCode.NotFound));
        }
    }

    /// <summary>Probelauf ohne echtes Programm: Rückgabewert und Fehlerausgabe fest.</summary>
    private sealed class ProbeRunner : IProcessRunner
    {
        public List<(string Executable, IReadOnlyList<string> Arguments, string WorkingDirectory)> Calls { get; } = new();
        public int ExitCode { get; set; }
        public string ErrorTail { get; set; } = string.Empty;
        public Exception? Throw { get; set; }

        public Task<ProcessRunResult> RunAsync(string executable, IReadOnlyList<string> arguments, string workingDirectory, string standardInput,
            Action<string>? onOutputLine, TimeSpan timeout, CancellationToken cancellationToken)
        {
            Calls.Add((executable, arguments, workingDirectory));
            Assert.That(System.IO.File.Exists(executable), Is.True, "Probelauf mit dem entpackten Programm");
            if (Throw != null) throw Throw;
            return Task.FromResult(new ProcessRunResult(ExitCode, ErrorTail));
        }
    }

    private (PiperVoiceManager Manager, FakeHandler Handler, ProbeRunner Probe) Create(byte[]? archive = null, Version? glibc = null,
        string rid = "linux-x64")
    {
        archive ??= EngineTarGz();
        var isTar = rid.StartsWith("linux", StringComparison.Ordinal);
        var name = isTar ? "engine.tar.gz" : "engine.zip";
        var engine = new PiperEngineInfo("9.9.9+test", rid, new PiperFile("https://example.org/" + name, archive.Length, Sha(archive), name),
            isTar ? "piper_exe" : "piper_exe.exe", isTar ? new Version(2, 34) : null);
        var handler = new FakeHandler(new() { [engine.Archive.Url] = archive });
        var probe = new ProbeRunner();
        var manager = new PiperVoiceManager(_root, new HttpClient(handler), engine, Array.Empty<PiperVoiceInfo>(), () => true,
            glibcVersion: () => glibc, probeRunner: probe);
        return (manager, handler, probe);
    }

    // ---------------- Katalog ----------------

    [Test]
    public void Catalog_LinuxPackage_IsTarGzWithMinimumGlibc()
    {
        var linux = PiperCatalog.EngineFor("linux-x64");
        Assert.That(linux, Is.Not.Null);
        Assert.That(linux!.ExecutableName, Is.EqualTo("piper_exe"));
        Assert.That(linux.IsTarGz, Is.True);
        Assert.That(linux.MinimumGlibc, Is.EqualTo(new Version(2, 34)), "piper_exe verlangt GLIBC_2.34 (Wächter im Workflow: höchstens 2.35)");
        Assert.That(linux.Archive.Url, Is.EqualTo(
            "https://github.com/Schwitalla-Alex/StudyScope/releases/download/piper-engine-" + Uri.EscapeDataString(PiperCatalog.EngineVersion)
            + "/piper-engine-" + PiperCatalog.EngineFileVersion + "-linux-x64.tar.gz"));
        Assert.That(PiperCatalog.EngineFor("win-x64")!.IsTarGz, Is.False);
        Assert.That(PiperCatalog.EngineFor("win-x64")!.MinimumGlibc, Is.Null);
    }

    // ---------------- Entpacken ----------------

    [Test]
    public async Task TarGz_IsExtracted_ProbeRuns_AndEngineIsReady()
    {
        var (manager, _, probe) = Create(glibc: new Version(2, 39));

        await manager.InstallEngineAsync();

        Assert.That(manager.IsEngineInstalled, Is.True);
        Assert.That(System.IO.File.ReadAllText(manager.EngineExecutablePath), Is.EqualTo("programm"));
        Assert.That(probe.Calls, Has.Count.EqualTo(1));
        Assert.That(probe.Calls[0].Arguments, Is.EqualTo(new[] { "--version" }));
        Assert.That(Directory.GetFiles(_root, "*.part", SearchOption.AllDirectories), Is.Empty);
        Assert.That(Directory.Exists(Path.Combine(_root, "downloads")), Is.False);
    }

    [Test, Platform("Linux"), System.Runtime.Versioning.SupportedOSPlatform("linux")]
    public async Task TarGz_OnlyTheProgramIsExecutable()
    {
        var (manager, _, _) = Create();

        await manager.InstallEngineAsync();

        var program = Path.GetDirectoryName(manager.EngineExecutablePath)!;
        const UnixFileMode executable = UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute
            | UnixFileMode.GroupRead | UnixFileMode.GroupExecute | UnixFileMode.OtherRead | UnixFileMode.OtherExecute;
        const UnixFileMode plain = UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.GroupRead | UnixFileMode.OtherRead;
        Assert.That(System.IO.File.GetUnixFileMode(manager.EngineExecutablePath), Is.EqualTo(executable));
        Assert.That(System.IO.File.GetUnixFileMode(Path.Combine(program, "libpiper.so")), Is.EqualTo(plain), "Rechte aus dem Archiv (0777) nicht übernommen");
        Assert.That(System.IO.File.GetUnixFileMode(Path.Combine(program, "espeak-ng-data", "phontab")), Is.EqualTo(plain));
        Assert.That(new DirectoryInfo(Path.Combine(program, "espeak-ng-data")).UnixFileMode, Is.EqualTo(executable));
    }

    private static IEnumerable<TestCaseData> UnsafeEntries()
    {
        yield return new TestCaseData(Link(TarEntryType.SymbolicLink, "piper/link", "/etc/passwd")).SetName("Symlink");
        yield return new TestCaseData(Link(TarEntryType.SymbolicLink, "piper/libonnxruntime.so", "libonnxruntime.so.1")).SetName("Symlink_innerhalb");
        yield return new TestCaseData(Link(TarEntryType.HardLink, "piper/hart", "piper/COPYING")).SetName("Hardlink");
        yield return new TestCaseData(new GnuTarEntry(TarEntryType.CharacterDevice, "piper/null")).SetName("Geraetedatei");
        yield return new TestCaseData(new GnuTarEntry(TarEntryType.BlockDevice, "piper/sda")).SetName("Blockgeraet");
        yield return new TestCaseData(new GnuTarEntry(TarEntryType.Fifo, "piper/fifo")).SetName("Fifo");
        yield return new TestCaseData(File("../boese.txt", "x")).SetName("Ausbruch");
        yield return new TestCaseData(File("piper/../../boese.txt", "x")).SetName("Ausbruch_verschachtelt");
        yield return new TestCaseData(File("/tmp/boese.txt", "x")).SetName("Absoluter_Pfad");
        yield return new TestCaseData(File("piper\\..\\..\\boese.txt", "x")).SetName("Rueckstrich");
        yield return new TestCaseData(File("piper/COPYING", "zweimal")).SetName("Doppelter_Eintrag");
    }

    [TestCaseSource(nameof(UnsafeEntries))]
    public void TarGz_UnsafeEntry_IsRejected_AndNothingIsInstalled(TarEntry entry)
    {
        var (manager, _, probe) = Create(EngineTarGz(entry));

        Assert.ThrowsAsync<OfflineVoiceException>(() => manager.InstallEngineAsync());

        Assert.That(manager.IsEngineInstalled, Is.False);
        Assert.That(probe.Calls, Is.Empty, "kein Probelauf mit einem abgelehnten Paket");
        var engineRoot = Path.Combine(_root, "engine");
        Assert.That(!Directory.Exists(engineRoot) || !Directory.EnumerateFileSystemEntries(engineRoot).Any(), Is.True, "keine halben Programmordner");
        Assert.That(System.IO.File.Exists(Path.Combine(Path.GetDirectoryName(_root)!, "boese.txt")), Is.False);
        Assert.That(System.IO.File.Exists("/tmp/boese.txt"), Is.False);
        Assert.That(Directory.Exists(Path.Combine(_root, "downloads")), Is.False);
    }

    [Test]
    public void TarGz_WithoutProgram_IsRejected()
    {
        using var memory = new MemoryStream();
        using (var gzip = new GZipStream(memory, CompressionLevel.Fastest, leaveOpen: true))
        using (var tar = new TarWriter(gzip, TarEntryFormat.Gnu, leaveOpen: true))
            tar.WriteEntry(File("piper/README.txt", "nur Text"));
        var (manager, _, probe) = Create(memory.ToArray());

        Assert.ThrowsAsync<OfflineVoiceException>(() => manager.InstallEngineAsync());
        Assert.That(manager.IsEngineInstalled, Is.False);
        Assert.That(probe.Calls, Is.Empty);
    }

    [Test]
    public void TarGz_Corrupt_IsRejected()
    {
        var archive = EngineTarGz();
        var corrupt = archive.Take(archive.Length / 2).ToArray();
        var (manager, _, _) = Create(corrupt);

        var ex = Assert.ThrowsAsync<OfflineVoiceException>(() => manager.InstallEngineAsync());
        Assert.That(ex!.Message, Does.Contain("ungültig"));
        Assert.That(manager.IsEngineInstalled, Is.False);
    }

    [Test]
    public async Task TarGz_PaxFormat_WithLongNames_IsExtracted()
    {
        var longName = "piper/espeak-ng-data/" + new string('a', 150) + ".txt";
        using var memory = new MemoryStream();
        using (var gzip = new GZipStream(memory, CompressionLevel.Fastest, leaveOpen: true))
        using (var tar = new TarWriter(gzip, TarEntryFormat.Pax, leaveOpen: true))
        {
            tar.WriteEntry(new PaxGlobalExtendedAttributesTarEntry(new Dictionary<string, string> { ["comment"] = "test" }));
            foreach (var (name, content) in new[] { ("piper/piper_exe", "programm"), ("piper/espeak-ng-data/phontab", "daten"), (longName, "lang") })
                tar.WriteEntry(new PaxTarEntry(TarEntryType.RegularFile, "./" + name) { DataStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(content)) });
        }
        var (manager, _, _) = Create(memory.ToArray());

        await manager.InstallEngineAsync();

        Assert.That(manager.IsEngineInstalled, Is.True);
        Assert.That(System.IO.File.Exists(Path.Combine(_root, "engine", "9.9.9+test", longName)), Is.True);
    }

    [Test]
    public async Task WindowsZip_HasNoProbe()
    {
        using var memory = new MemoryStream();
        using (var zip = new ZipArchive(memory, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var name in new[] { "piper/piper_exe.exe", "piper/espeak-ng-data/phontab" })
            {
                using var writer = new StreamWriter(zip.CreateEntry(name).Open());
                writer.Write("x");
            }
        }
        var (manager, _, probe) = Create(memory.ToArray(), rid: "win-x64");

        await manager.InstallEngineAsync();

        Assert.That(manager.IsEngineInstalled, Is.True);
        Assert.That(probe.Calls, Is.Empty, "Windows prüft die Visual-C++-Laufzeit vor dem Download");
    }

    // ---------------- glibc ----------------

    [Test]
    public void SystemTooOld_NoDownload_AndClearMessage()
    {
        var (manager, handler, probe) = Create(glibc: new Version(2, 31));

        Assert.That(manager.ProblemFor("de"), Is.EqualTo(OfflineVoiceProblem.SystemTooOld));
        var ex = Assert.ThrowsAsync<OfflineVoiceException>(() => manager.InstallEngineAsync());

        Assert.That(ex!.Message, Does.Contain("zu alt").And.Contain("2.31").And.Contain("2.34"));
        Assert.That(handler.Requests, Is.Empty, "kein Download auf zu altem System");
        Assert.That(probe.Calls, Is.Empty);
    }

    [TestCase("2.34")]
    [TestCase("2.39")]
    [TestCase("3.0")]
    public void SystemNewEnough_NotTooOld(string version)
    {
        var (manager, _, _) = Create(glibc: Version.Parse(version));
        Assert.That(manager.ProblemFor("de"), Is.EqualTo(OfflineVoiceProblem.EngineMissing));
    }

    [Test]
    public async Task UnknownGlibc_DecidesTheProbe()
    {
        var (manager, _, probe) = Create(glibc: null);
        Assert.That(manager.ProblemFor("de"), Is.EqualTo(OfflineVoiceProblem.EngineMissing));
        probe.ExitCode = 1;
        probe.ErrorTail = "./piper_exe: /lib/x86_64-linux-gnu/libc.so.6: version `GLIBC_2.34' not found (required by ./piper_exe)";

        var ex = Assert.ThrowsAsync<OfflineVoiceException>(() => manager.InstallEngineAsync());

        Assert.That(ex!.Message, Does.Contain("zu alt").And.Contain("GLIBC_2.34"));
        Assert.That(ex.Detail, Does.Contain("not found"));
        Assert.That(manager.IsEngineInstalled, Is.False, "fehlgeschlagener Probelauf installiert nichts");
        Assert.That(Directory.Exists(Path.Combine(_root, "engine", "9.9.9+test.part")), Is.False);
        await Task.CompletedTask;
    }

    [Test]
    public void ProbeCannotStart_GivesLinuxMessage()
    {
        var (manager, _, probe) = Create(glibc: new Version(2, 39));
        probe.Throw = new Win32Exception(13, "Permission denied");

        var ex = Assert.ThrowsAsync<OfflineVoiceException>(() => manager.InstallEngineAsync());

        if (!OperatingSystem.IsWindows())
            Assert.That(ex!.Message, Does.Contain("noexec"));
        Assert.That(manager.IsEngineInstalled, Is.False);
    }

    [TestCase("2.39", 2, 39)]
    [TestCase("2.35-0ubuntu3.8", 2, 35)]
    [TestCase(" 2.17 ", 2, 17)]
    public void ParseGlibcVersion_ReadsMajorMinor(string text, int major, int minor) =>
        Assert.That(PiperProgramErrors.ParseGlibcVersion(text), Is.EqualTo(new Version(major, minor)));

    [TestCase(null)]
    [TestCase("")]
    [TestCase("musl")]
    public void ParseGlibcVersion_InvalidIsNull(string? text) =>
        Assert.That(PiperProgramErrors.ParseGlibcVersion(text), Is.Null);

    [Test]
    public void CurrentGlibcVersion_OnlyOnLinux()
    {
        var version = PiperProgramErrors.CurrentGlibcVersion();
        if (OperatingSystem.IsLinux())
            Assert.That(version, Is.GreaterThanOrEqualTo(new Version(2, 17)), "CI-Runner haben glibc");
        else
            Assert.That(version, Is.Null);
    }

    // ---------------- Meldungen ----------------

    [Test]
    public void Error_GlibcxxTooOld_NamesTheRequirement()
    {
        var error = PiperProgramErrors.ForExitCode(new ProcessRunResult(1,
            "./piper_exe: /lib/x86_64-linux-gnu/libstdc++.so.6: version `GLIBCXX_3.4.29' not found (required by ./libpiper.so)"));
        Assert.That(error.Message, Does.Contain("zu alt").And.Contain("GLIBCXX_3.4.29").And.Contain("Ubuntu 22.04"));
        Assert.That(error.Detail, Does.StartWith("1 "));
    }

    [Test]
    public void Error_MissingLibrary_NamesTheLibrary()
    {
        var error = PiperProgramErrors.ForExitCode(new ProcessRunResult(127,
            "./piper_exe: error while loading shared libraries: libonnxruntime.so.1: cannot open shared object file: No such file or directory"));
        Assert.That(error.Message, Does.Contain("libonnxruntime.so.1").And.Contain("Bibliothek"));
    }

    [Test, Platform(Exclude = "Win")]
    public void Error_ExitCodes_OnLinux()
    {
        Assert.That(PiperProgramErrors.ForExitCode(new ProcessRunResult(127, "")).Message, Does.Contain("Bibliothek"));
        Assert.That(PiperProgramErrors.ForExitCode(new ProcessRunResult(126, "")).Message, Does.Contain("noexec"));
        Assert.That(PiperProgramErrors.ForExitCode(new ProcessRunResult(137, "")).Message, Does.Contain("Signal 9").And.Contain("Arbeitsspeicher"));
        Assert.That(PiperProgramErrors.ForExitCode(new ProcessRunResult(1, "irgendwas")).Message, Does.Contain("Fehlercode 1"));
    }

    [Test, Platform(Exclude = "Win")]
    public void Error_StartFailures_OnLinux()
    {
        var existing = Path.Combine(_root, "piper_exe");
        System.IO.File.WriteAllText(existing, "x");

        Assert.That(PiperProgramErrors.ForStartFailure(new Win32Exception(13), existing).Message, Does.Contain("noexec"));
        Assert.That(PiperProgramErrors.ForStartFailure(new Win32Exception(8), existing).Message, Does.Contain("passt nicht"));
        Assert.That(PiperProgramErrors.ForStartFailure(new Win32Exception(2), existing).Message, Does.Contain("passt nicht"), "Lader fehlt");
        Assert.That(PiperProgramErrors.ForStartFailure(new Win32Exception(2), Path.Combine(_root, "fehlt")).Message,
            Does.Contain("ließ sich nicht starten"), "Datei fehlt wirklich");
    }

    [Test]
    public void Error_WindowsCodes_Unchanged()
    {
        Assert.That(PiperProgramErrors.ForExitCode(new ProcessRunResult(unchecked((int)0xC0000135), "")).Message, Does.Contain("Visual-C++-Laufzeit"));
        Assert.That(PiperProgramErrors.ForExitCode(new ProcessRunResult(unchecked((int)0xC0000005), "crash")).Message, Does.Contain("0xC0000005"));
    }

    [Test, SetUICulture("en")]
    public void Errors_InEnglish()
    {
        Assert.That(PiperProgramErrors.ForExitCode(new ProcessRunResult(1, "version `GLIBC_2.34' not found")).Message, Does.Contain("too old"));
        Assert.That(PiperVoiceManager.SystemTooOldMessage(new Version(2, 31), new Version(2, 34)), Does.Contain("too old").And.Contain("2.31"));
    }
}
