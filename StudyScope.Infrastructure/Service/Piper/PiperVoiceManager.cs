using System.ComponentModel;
using System.Formats.Tar;
using System.IO.Compression;
using System.Net;
using System.Security.Cryptography;
using System.Text.Json;
using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Localization;
using StudyScope.Core.Models;
using StudyScope.Infrastructure.Resources;

namespace StudyScope.Infrastructure.Services;

/// <summary>
/// Programm und Stimmen der Offline-Stimme im lokalen Datenordner (<see cref="AppPaths.PiperDirectory"/>):
/// <c>engine/&lt;Version&gt;/piper/…</c> und <c>voices/&lt;Schlüssel&gt;/…</c>. Heruntergeladen wird nur auf
/// ausdrücklichen Wunsch von festen Adressen aus <see cref="PiperCatalog"/>; jede Datei entsteht erst als
/// <c>.part</c>, wird gegen Größe und SHA-256 geprüft und dann verschoben. Das Programmpaket (ZIP unter Windows,
/// tar.gz unter Linux) wird in einen leeren Ordner entpackt, Einträge außerhalb des Zielordners sowie Links und
/// Gerätedateien werden abgelehnt. Unter Linux prüft die Verwaltung vorher die glibc-Version und nach dem Entpacken
/// mit einem Probelauf (<c>piper_exe --version</c>), ob das Programm auf diesem System startet.
/// </summary>
public sealed class PiperVoiceManager : IOfflineVoiceManager
{
    /// <summary>Datei, die eine vollständige Installation des Programms markiert (mit Version und Prüfsumme).</summary>
    public const string EngineMarkerFileName = "installed.json";

    private readonly HttpClient _http;
    private readonly Func<bool> _runtimeAvailable;
    private readonly Func<Version?> _glibcVersion;
    private readonly IProcessRunner _probeRunner;
    private readonly IReadOnlyList<PiperVoiceInfo> _voices;
    private readonly SemaphoreSlim _installLock = new(1, 1);

    public PiperVoiceManager() : this(null)
    {
    }

    /// <param name="rootDirectory">Ordner der Offline-Stimme (Tests: Temp-Ordner).</param>
    /// <param name="httpClient">Für Tests ein Client mit eigenem Handler.</param>
    /// <param name="engine">Programm laut Katalog (Tests: eigener Eintrag); null = Katalog für diese Plattform.</param>
    /// <param name="voices">Stimmen (Tests: eigene Einträge); null = Katalog.</param>
    /// <param name="runtimeAvailable">Prüfung der Visual-C++-Laufzeit (Tests: fest).</param>
    /// <param name="glibcVersion">glibc-Version des Systems (Tests: fest); null = <see cref="PiperProgramErrors.CurrentGlibcVersion"/>.</param>
    /// <param name="probeRunner">Prozess für den Probelauf nach dem Entpacken (Tests: Attrappe).</param>
    public PiperVoiceManager(string? rootDirectory, HttpClient? httpClient = null, PiperEngineInfo? engine = null,
        IReadOnlyList<PiperVoiceInfo>? voices = null, Func<bool>? runtimeAvailable = null, bool useCatalogEngine = true,
        Func<Version?>? glibcVersion = null, IProcessRunner? probeRunner = null)
    {
        RootDirectory = rootDirectory ?? AppPaths.PiperDirectory;
        _http = httpClient ?? new HttpClient { Timeout = Timeout.InfiniteTimeSpan };
        Engine = engine ?? (useCatalogEngine ? PiperCatalog.EngineFor(PiperCatalog.CurrentRid) : null);
        _voices = voices ?? PiperCatalog.Voices;
        _runtimeAvailable = runtimeAvailable ?? VcRuntimeCheck.IsAvailable;
        _glibcVersion = glibcVersion ?? PiperProgramErrors.CurrentGlibcVersion;
        _probeRunner = probeRunner ?? new ProcessRunner();
    }

    public event Action? Changed;

    public string RootDirectory { get; }

    public PiperEngineInfo? Engine { get; }

    public bool IsRuntimeAvailable => _runtimeAvailable();

    public string RuntimeDownloadUrl => VcRuntimeCheck.DownloadUrl;

    public Version? SystemGlibcVersion => _glibcVersion();

    /// <summary>Zeitlimit des Probelaufs nach dem Entpacken.</summary>
    public static TimeSpan ProbeTimeout { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>Die glibc des Systems ist bekannt und älter als vom Programm verlangt.</summary>
    private bool IsSystemTooOld =>
        Engine?.MinimumGlibc is { } minimum && SystemGlibcVersion is { } actual && actual < minimum;

    /// <summary>Meldung „System zu alt“ mit gefundener und verlangter Version.</summary>
    public static string SystemTooOldMessage(Version? actual, Version minimum) =>
        Loc.Format(InfraStrings.Piper_SystemTooOld, ("found", actual?.ToString(2) ?? "?"), ("required", minimum.ToString(2)));

    /// <summary>Zeitlimit für den Beginn einer Antwort bzw. zwischen zwei Datenblöcken.</summary>
    public static TimeSpan StallTimeout { get; set; } = TimeSpan.FromSeconds(60);

    private string EngineDirectory => Path.Combine(RootDirectory, "engine", Engine?.Version ?? "none");

    private string EngineProgramDirectory => Path.Combine(EngineDirectory, "piper");

    public string EngineExecutablePath => Path.Combine(EngineProgramDirectory, Engine?.ExecutableName ?? "piper_exe");

    public string EspeakDataPath => Path.Combine(EngineProgramDirectory, "espeak-ng-data");

    private string VoiceDirectory(string key) => Path.Combine(RootDirectory, "voices", key);

    /// <summary>Ordner der Dateien einer Stimme – Stimmen eines Modells mit mehreren Sprechern teilen ihn (<see cref="PiperVoiceInfo.ModelFolder"/>).</summary>
    private string VoiceDirectory(PiperVoiceInfo voice) => VoiceDirectory(voice.ModelFolder);

    public string VoiceModelPath(PiperVoiceInfo voice) => Path.Combine(VoiceDirectory(voice), voice.Model.FileName);

    /// <summary>Pfad relativ zu <see cref="RootDirectory"/> mit „/“ (für den Prozessaufruf ohne Umlaute im Pfad).</summary>
    public string RelativeToRoot(string path) => Path.GetRelativePath(RootDirectory, path).Replace('\\', '/');

    public bool IsEngineInstalled =>
        Engine != null && File.Exists(EngineExecutablePath) && File.Exists(Path.Combine(EspeakDataPath, "phontab"))
        && File.Exists(Path.Combine(EngineDirectory, EngineMarkerFileName));

    /// <summary>
    /// Ein anderer, vollständig installierter Programmstand derselben Plattform (Markierung <c>installed.json</c> mit
    /// passender <c>rid</c> und vorhandenem Programm), solange der Stand aus dem Katalog fehlt – z. B. nach dem Update
    /// von StudyScope 1.6.0 („1.8.0+d82a3ca“) auf 1.7.0 („1.8.0+d82a3ca.2“).
    /// </summary>
    public string? OutdatedEngineVersion
    {
        get
        {
            if (Engine is not { } engine || IsEngineInstalled)
                return null;
            var engineRoot = Path.Combine(RootDirectory, "engine");
            if (!Directory.Exists(engineRoot))
                return null;
            foreach (var dir in Directory.GetDirectories(engineRoot).Order(StringComparer.Ordinal))
            {
                var name = Path.GetFileName(dir);
                if (name.EndsWith(".part", StringComparison.OrdinalIgnoreCase) || string.Equals(name, engine.Version, StringComparison.Ordinal))
                    continue;
                if (ReadEngineMarker(dir) is { } marker && string.Equals(marker.Rid, engine.Rid, StringComparison.Ordinal)
                    && File.Exists(Path.Combine(dir, "piper", engine.ExecutableName)))
                    return string.IsNullOrWhiteSpace(marker.Version) ? name : marker.Version;
            }
            return null;
        }
    }

    private sealed record EngineMarker(string? Version, string? Rid);

    private static EngineMarker? ReadEngineMarker(string engineDirectory)
    {
        try
        {
            var path = Path.Combine(engineDirectory, EngineMarkerFileName);
            if (!File.Exists(path))
                return null;
            using var doc = JsonDocument.Parse(File.ReadAllText(path));
            var root = doc.RootElement;
            string? Read(string key) => root.ValueKind == JsonValueKind.Object && root.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
            return new EngineMarker(Read("version"), Read("rid"));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return null;
        }
    }

    public bool IsVoiceInstalled(string voiceKey) =>
        FindVoice(voiceKey) is { } voice && voice.Files.All(f => FileHasSize(Path.Combine(VoiceDirectory(voice), f.FileName), f.Size));

    private PiperVoiceInfo? FindVoice(string? key) => _voices.FirstOrDefault(v => string.Equals(v.Key, key, StringComparison.Ordinal));

    /// <summary>Stimmen der Sprache in der Reihenfolge von <c>piper-voices.txt</c> (nur solche, die dieser Verwaltung bekannt sind).</summary>
    public IReadOnlyList<PiperVoiceInfo> VoicesFor(string? language)
    {
        var ordered = PiperCatalog.VoicesFor(language).Select(v => FindVoice(v.Voice.Key)).OfType<PiperVoiceInfo>().ToList();
        if (ordered.Count > 0)
            return ordered;
        // Testkataloge ohne Sprachdatei: nach Sprachcode
        var code = SpeechLanguage.Code(language);
        return _voices.Where(v => string.Equals(v.Language, code, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public PiperVoiceInfo? InstalledVoiceFor(string? language) =>
        VoicesFor(language).FirstOrDefault(v => IsVoiceInstalled(v.Key));

    public IReadOnlyList<PiperLanguageVoice> InstalledVoicesFor(string? language)
    {
        var listed = PiperCatalog.VoicesFor(language);
        return VoicesFor(language).Where(v => IsVoiceInstalled(v.Key))
            .Select(v => new PiperLanguageVoice(v, listed.FirstOrDefault(l => l.Voice.Key == v.Key)?.IsFemale ?? false))
            .ToList();
    }

    public OfflineVoiceProblem ProblemFor(string? language)
    {
        if (Engine == null)
            return OfflineVoiceProblem.PlatformNotSupported;
        // Gibt es für die Sprache gar keine Stimme (ja, zh, da, hr), hilft kein Download – zuerst das sagen
        if (VoicesFor(language).Count == 0 && PiperCatalog.VoicesFor(language).Count == 0)
            return OfflineVoiceProblem.LanguageNotSupported;
        if (IsSystemTooOld)
            return OfflineVoiceProblem.SystemTooOld;
        if (!IsRuntimeAvailable)
            return OfflineVoiceProblem.RuntimeMissing;
        if (!IsEngineInstalled)
            return OutdatedEngineVersion != null ? OfflineVoiceProblem.EngineOutdated : OfflineVoiceProblem.EngineMissing;
        if (VoicesFor(language).Count == 0)
            return OfflineVoiceProblem.LanguageNotSupported;
        return InstalledVoiceFor(language) == null ? OfflineVoiceProblem.VoiceMissing : OfflineVoiceProblem.None;
    }

    // ---------------- Herunterladen ----------------

    public async Task InstallEngineAsync(IProgress<OfflineDownloadProgress>? progress = null, CancellationToken cancellationToken = default)
    {
        var engine = Engine ?? throw new OfflineVoiceException(InfraStrings.Piper_PlatformNotSupported);
        if (engine.Archive.Size <= 0 || !IsSha256(engine.Archive.Sha256))
            throw new OfflineVoiceException(InfraStrings.Offline_EngineNotPublished);
        // Zu altes Linux: gar nicht erst herunterladen
        if (IsSystemTooOld)
            throw new OfflineVoiceException(SystemTooOldMessage(SystemGlibcVersion, engine.MinimumGlibc!),
                $"glibc {SystemGlibcVersion} < {engine.MinimumGlibc}");

        await _installLock.WaitAsync(cancellationToken);
        try
        {
            var engineRoot = Path.Combine(RootDirectory, "engine");
            var downloads = Path.Combine(RootDirectory, "downloads");
            var archivePath = Path.Combine(downloads, engine.Archive.FileName);
            var staging = EngineDirectory + ".part";
            try
            {
                Directory.CreateDirectory(downloads);
                await DownloadAsync(new[] { (engine.Archive, archivePath) }, progress, cancellationToken);

                DeleteDirectory(staging);
                Directory.CreateDirectory(staging);
                var executableEntry = "piper/" + engine.ExecutableName;
                if (engine.IsTarGz)
                    ExtractTarGzSafely(archivePath, staging, executableEntry);
                else
                    ExtractZipSafely(archivePath, staging);
                var executable = Path.Combine(staging, "piper", engine.ExecutableName);
                if (!File.Exists(executable) || !File.Exists(Path.Combine(staging, "piper", "espeak-ng-data", "phontab")))
                    throw new OfflineVoiceException(InfraStrings.Offline_ArchiveInvalid, engine.ExecutableName);

                if (NeedsProbe(engine))
                    await ProbeAsync(executable, Path.Combine(staging, "piper"), cancellationToken);

                await File.WriteAllTextAsync(Path.Combine(staging, EngineMarkerFileName),
                    JsonSerializer.Serialize(new { version = engine.Version, rid = engine.Rid, sha256 = engine.Archive.Sha256 }),
                    CancellationToken.None);

                // Erst den neuen Stand an seinen Platz bringen (ein unvollständiger Rest desselben Stands wird ersetzt),
                // danach frühere Programmstände entfernen – scheitert etwas vorher, bleibt der alte Stand nutzbar.
                // Stimmen bleiben immer.
                DeleteDirectory(EngineDirectory);
                Directory.Move(staging, EngineDirectory);
                foreach (var dir in Directory.GetDirectories(engineRoot))
                {
                    if (!string.Equals(Path.GetFullPath(dir), Path.GetFullPath(EngineDirectory), StringComparison.OrdinalIgnoreCase))
                        DeleteDirectory(dir);
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new OfflineVoiceException(Loc.Format(InfraStrings.Offline_WriteFailed, ("error", ex.Message)), ex.Message, ex);
            }
            finally
            {
                DeleteDirectory(staging);
                TryDeleteFile(archivePath);
                TryDeleteDirectoryIfEmpty(downloads);
            }
        }
        finally
        {
            _installLock.Release();
        }
        Changed?.Invoke();
    }

    public async Task InstallVoiceAsync(string voiceKey, IProgress<OfflineDownloadProgress>? progress = null, CancellationToken cancellationToken = default)
    {
        var voice = FindVoice(voiceKey) ?? throw new OfflineVoiceException(InfraStrings.Offline_UnknownVoice, voiceKey);
        await _installLock.WaitAsync(cancellationToken);
        try
        {
            var directory = VoiceDirectory(voice);
            try
            {
                Directory.CreateDirectory(directory);
                await DownloadAsync(voice.Files.Select(f => (f, Path.Combine(directory, f.FileName))).ToList(), progress, cancellationToken);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new OfflineVoiceException(Loc.Format(InfraStrings.Offline_WriteFailed, ("error", ex.Message)), ex.Message, ex);
            }
        }
        finally
        {
            _installLock.Release();
        }
        Changed?.Invoke();
    }

    /// <summary>
    /// Lädt die Dateien nacheinander (vorhandene mit passender Größe und Prüfsumme werden übersprungen). Jede Datei
    /// entsteht als <c>.part</c> und wird erst nach bestandener Prüfung verschoben; bei Fehler oder Abbruch bleibt
    /// keine <c>.part</c>-Datei zurück.
    /// </summary>
    private async Task DownloadAsync(IReadOnlyList<(PiperFile File, string Target)> files, IProgress<OfflineDownloadProgress>? progress,
        CancellationToken cancellationToken)
    {
        var total = files.Sum(f => f.File.Size);
        long done = 0;
        progress?.Report(new OfflineDownloadProgress(0, total));

        foreach (var (file, target) in files)
        {
            if (FileHasSize(target, file.Size) && await Sha256OfFileAsync(target, cancellationToken) == file.Sha256)
            {
                done += file.Size;
                progress?.Report(new OfflineDownloadProgress(done, total));
                continue;
            }

            var part = target + ".part";
            TryDeleteFile(part);
            try
            {
                var offset = done;
                await DownloadFileAsync(file, part, received => progress?.Report(new OfflineDownloadProgress(offset + received, total)), cancellationToken);
                File.Move(part, target, overwrite: true);
            }
            finally
            {
                TryDeleteFile(part);
            }

            done += file.Size;
            progress?.Report(new OfflineDownloadProgress(done, total));
        }
    }

    private async Task DownloadFileAsync(PiperFile file, string partPath, Action<long> report, CancellationToken cancellationToken)
    {
        if (!ExternalUrl.TryParse(file.Url, out _, httpsOnly: true))
            throw new OfflineVoiceException(InfraStrings.Offline_ArchiveInvalid, file.Url);

        using var stall = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        stall.CancelAfter(StallTimeout);
        HttpResponseMessage response;
        try
        {
            response = await _http.GetAsync(file.Url, HttpCompletionOption.ResponseHeadersRead, stall.Token);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new OfflineVoiceException(InfraStrings.Offline_DownloadNetwork, file.Url);
        }
        catch (HttpRequestException ex)
        {
            throw new OfflineVoiceException(InfraStrings.Offline_DownloadNetwork, $"{file.Url}: {ex.Message}", ex);
        }

        using (response)
        {
            if (!response.IsSuccessStatusCode)
            {
                var status = ((int)response.StatusCode).ToString(System.Globalization.CultureInfo.InvariantCulture);
                throw new OfflineVoiceException(Loc.Format(InfraStrings.Offline_DownloadFailed, ("status", status)), $"{file.Url}: {status}");
            }

            using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            long received = 0;
            var buffer = new byte[81920];
            await using (var input = await response.Content.ReadAsStreamAsync(cancellationToken))
            await using (var output = new FileStream(partPath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true))
            {
                while (true)
                {
                    stall.CancelAfter(StallTimeout);
                    int read;
                    try
                    {
                        read = await input.ReadAsync(buffer, stall.Token);
                    }
                    catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
                    {
                        throw new OfflineVoiceException(InfraStrings.Offline_DownloadNetwork, file.Url);
                    }
                    catch (Exception ex) when (ex is HttpRequestException or IOException && !cancellationToken.IsCancellationRequested)
                    {
                        throw new OfflineVoiceException(InfraStrings.Offline_DownloadNetwork, $"{file.Url}: {ex.Message}", ex);
                    }
                    if (read == 0) break;

                    received += read;
                    // Mehr als erwartet: sofort abbrechen (keine beliebig großen Dateien schreiben)
                    if (received > file.Size)
                        throw Mismatch(file);
                    hash.AppendData(buffer, 0, read);
                    await output.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
                    report(received);
                }
            }

            if (received != file.Size || Convert.ToHexStringLower(hash.GetHashAndReset()) != file.Sha256)
                throw Mismatch(file);
        }
    }

    private static OfflineVoiceException Mismatch(PiperFile file) =>
        new(Loc.Format(InfraStrings.Offline_ChecksumMismatch, ("file", file.FileName)), file.Url);

    /// <summary>
    /// Entpackt ein ZIP in <paramref name="destination"/>; Einträge mit absolutem Pfad oder außerhalb des Zielordners
    /// (z. B. „../“) führen zum Abbruch (Zip-Slip).
    /// </summary>
    public static void ExtractZipSafely(string zipPath, string destination)
    {
        var root = Path.GetFullPath(destination);
        if (!root.EndsWith(Path.DirectorySeparatorChar))
            root += Path.DirectorySeparatorChar;

        try
        {
            using var archive = ZipFile.OpenRead(zipPath);
            foreach (var entry in archive.Entries)
            {
                var name = entry.FullName.Replace('\\', '/');
                if (name.Length == 0 || name.StartsWith('/') || Path.IsPathRooted(name) || name.Split('/').Any(p => p == ".."))
                    throw new OfflineVoiceException(InfraStrings.Offline_ArchiveInvalid, entry.FullName);

                var target = Path.GetFullPath(Path.Combine(root, name));
                if (!target.StartsWith(root, StringComparison.Ordinal))
                    throw new OfflineVoiceException(InfraStrings.Offline_ArchiveInvalid, entry.FullName);

                if (name.EndsWith('/'))
                {
                    Directory.CreateDirectory(target);
                    continue;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                entry.ExtractToFile(target, overwrite: false);
            }
        }
        catch (InvalidDataException ex)
        {
            throw new OfflineVoiceException(InfraStrings.Offline_ArchiveInvalid, ex.Message, ex);
        }
    }

    /// <summary>
    /// Probelauf nur für Linux-Pakete: dort scheitert ein Programm an zu alter glibc/libstdc++ oder fehlenden
    /// Bibliotheken erst beim Start. Unter Windows prüft die App die Visual-C++-Laufzeit schon vor dem Download.
    /// </summary>
    private static bool NeedsProbe(PiperEngineInfo engine) => engine.Rid.StartsWith("linux-", StringComparison.Ordinal);

    /// <summary>
    /// Startet das frisch entpackte Programm mit <c>--version</c> (lädt alle Bibliotheken, spricht nichts). Scheitert
    /// das, wird nichts installiert und die Meldung nennt die Ursache (System zu alt, Bibliothek fehlt, nicht
    /// ausführbar …).
    /// </summary>
    private async Task ProbeAsync(string executable, string workingDirectory, CancellationToken cancellationToken)
    {
        ProcessRunResult run;
        try
        {
            run = await _probeRunner.RunAsync(executable, new[] { "--version" }, workingDirectory, string.Empty, null, ProbeTimeout, cancellationToken);
        }
        catch (Win32Exception ex)
        {
            var error = PiperProgramErrors.ForStartFailure(ex, executable);
            throw new OfflineVoiceException(error.Message, error.Detail, ex);
        }
        catch (TimeoutException)
        {
            throw new OfflineVoiceException(InfraStrings.Piper_ProbeTimeout, "--version: timeout");
        }

        if (run.ExitCode != 0)
        {
            var error = PiperProgramErrors.ForExitCode(run);
            throw new OfflineVoiceException(error.Message, error.Detail);
        }
    }

    /// <summary>
    /// Entpackt ein tar.gz in <paramref name="destination"/>. Erlaubt sind nur Ordner und reguläre Dateien –
    /// symbolische und harte Links, Geräte- und FIFO-Dateien, absolute Pfade, „..“ und doppelte Einträge führen zum
    /// Abbruch. Unter Linux bekommt nur <paramref name="executableEntry"/> (z. B. „piper/piper_exe“) das
    /// Ausführungsrecht (0755), alle anderen Dateien 0644, Ordner 0755 – Rechte aus dem Archiv werden nicht übernommen.
    /// </summary>
    public static void ExtractTarGzSafely(string archivePath, string destination, string executableEntry)
    {
        var root = Path.GetFullPath(destination);
        if (!root.EndsWith(Path.DirectorySeparatorChar))
            root += Path.DirectorySeparatorChar;
        var written = new HashSet<string>(StringComparer.Ordinal);

        try
        {
            using var file = File.OpenRead(archivePath);
            using var gzip = new GZipStream(file, CompressionMode.Decompress);
            using var reader = new TarReader(gzip);
            while (reader.GetNextEntry() is { } entry)
            {
                // Globale Metadaten (pax) enthalten keine Datei
                if (entry.EntryType == TarEntryType.GlobalExtendedAttributes)
                    continue;

                var name = entry.Name;
                while (name.StartsWith("./", StringComparison.Ordinal))
                    name = name[2..];
                var isDirectory = entry.EntryType == TarEntryType.Directory;
                var isFile = entry.EntryType is TarEntryType.RegularFile or TarEntryType.V7RegularFile or TarEntryType.ContiguousFile;
                if (!isDirectory && !isFile)
                    throw new OfflineVoiceException(InfraStrings.Offline_ArchiveInvalid, $"{entry.EntryType}: {entry.Name}");

                var trimmed = name.TrimEnd('/');
                if (trimmed.Length == 0 && isDirectory)
                    continue;
                if (trimmed.Length == 0 || name.StartsWith('/') || Path.IsPathRooted(name) || name.Contains('\\')
                    || name.Any(char.IsControl) || trimmed.Split('/').Any(p => p is ".." or "." or ""))
                    throw new OfflineVoiceException(InfraStrings.Offline_ArchiveInvalid, entry.Name);

                var target = Path.GetFullPath(Path.Combine(root, trimmed));
                if (!target.StartsWith(root, StringComparison.Ordinal))
                    throw new OfflineVoiceException(InfraStrings.Offline_ArchiveInvalid, entry.Name);

                if (isDirectory)
                {
                    if (File.Exists(target))
                        throw new OfflineVoiceException(InfraStrings.Offline_ArchiveInvalid, entry.Name);
                    Directory.CreateDirectory(target);
                    SetMode(target, directory: true, executable: false);
                    continue;
                }

                if (!written.Add(trimmed) || File.Exists(target) || Directory.Exists(target))
                    throw new OfflineVoiceException(InfraStrings.Offline_ArchiveInvalid, entry.Name);
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                using (var output = new FileStream(target, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    entry.DataStream?.CopyTo(output);
                SetMode(target, directory: false, executable: string.Equals(trimmed, executableEntry, StringComparison.Ordinal));
            }
        }
        catch (Exception ex) when (ex is InvalidDataException or FormatException or EndOfStreamException)
        {
            throw new OfflineVoiceException(InfraStrings.Offline_ArchiveInvalid, ex.Message, ex);
        }
    }

    /// <summary>Rechte unter Linux: Ordner und Programm 0755, sonst 0644 (Windows: nichts zu tun).</summary>
    private static void SetMode(string path, bool directory, bool executable)
    {
        if (OperatingSystem.IsWindows())
            return;
        const UnixFileMode readWrite = UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.GroupRead | UnixFileMode.OtherRead;
        const UnixFileMode execute = UnixFileMode.UserExecute | UnixFileMode.GroupExecute | UnixFileMode.OtherExecute;
        var mode = directory || executable ? readWrite | execute : readWrite;
        if (directory)
            Directory.CreateDirectory(path).UnixFileMode = mode;
        else
            File.SetUnixFileMode(path, mode);
    }

    // ---------------- Entfernen ----------------

    /// <summary>Entfernt die Dateien der Stimme – bei einem geteilten Modell damit auch die anderen Sprecher dieses Modells.</summary>
    public void RemoveVoice(string voiceKey)
    {
        if (FindVoice(voiceKey) is not { } voice) return;
        DeleteDirectory(VoiceDirectory(voice));
        TryDeleteDirectoryIfEmpty(Path.Combine(RootDirectory, "voices"));
        Changed?.Invoke();
    }

    public void RemoveEngine()
    {
        DeleteDirectory(Path.Combine(RootDirectory, "engine"));
        Changed?.Invoke();
    }

    // ---------------- Hilfen ----------------

    public static bool IsSha256(string? value) =>
        value is { Length: 64 } && value.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');

    private static bool FileHasSize(string path, long size) => File.Exists(path) && new FileInfo(path).Length == size;

    private static async Task<string> Sha256OfFileAsync(string path, CancellationToken cancellationToken)
    {
        await using var stream = File.OpenRead(path);
        return Convert.ToHexStringLower(await SHA256.HashDataAsync(stream, cancellationToken));
    }

    private static void DeleteDirectory(string path)
    {
        try
        {
            if (Directory.Exists(path)) Directory.Delete(path, recursive: true);
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    private static void TryDeleteDirectoryIfEmpty(string path)
    {
        try
        {
            if (Directory.Exists(path) && !Directory.EnumerateFileSystemEntries(path).Any()) Directory.Delete(path);
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    private static void TryDeleteFile(string path)
    {
        try
        {
            if (File.Exists(path)) File.Delete(path);
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}
