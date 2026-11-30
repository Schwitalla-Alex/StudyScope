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
/// <c>.part</c>, wird gegen Größe und SHA-256 geprüft und dann verschoben. Das Programmpaket wird in einen leeren
/// Ordner entpackt, Einträge außerhalb des Zielordners werden abgelehnt.
/// </summary>
public sealed class PiperVoiceManager : IOfflineVoiceManager
{
    /// <summary>Datei, die eine vollständige Installation des Programms markiert (mit Version und Prüfsumme).</summary>
    public const string EngineMarkerFileName = "installed.json";

    private readonly HttpClient _http;
    private readonly Func<bool> _runtimeAvailable;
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
    public PiperVoiceManager(string? rootDirectory, HttpClient? httpClient = null, PiperEngineInfo? engine = null,
        IReadOnlyList<PiperVoiceInfo>? voices = null, Func<bool>? runtimeAvailable = null, bool useCatalogEngine = true)
    {
        RootDirectory = rootDirectory ?? AppPaths.PiperDirectory;
        _http = httpClient ?? new HttpClient { Timeout = Timeout.InfiniteTimeSpan };
        Engine = engine ?? (useCatalogEngine ? PiperCatalog.EngineFor(PiperCatalog.CurrentRid) : null);
        _voices = voices ?? PiperCatalog.Voices;
        _runtimeAvailable = runtimeAvailable ?? VcRuntimeCheck.IsAvailable;
    }

    public event Action? Changed;

    public string RootDirectory { get; }

    public PiperEngineInfo? Engine { get; }

    public bool IsRuntimeAvailable => _runtimeAvailable();

    public string RuntimeDownloadUrl => VcRuntimeCheck.DownloadUrl;

    /// <summary>Zeitlimit für den Beginn einer Antwort bzw. zwischen zwei Datenblöcken.</summary>
    public static TimeSpan StallTimeout { get; set; } = TimeSpan.FromSeconds(60);

    private string EngineDirectory => Path.Combine(RootDirectory, "engine", Engine?.Version ?? "none");

    private string EngineProgramDirectory => Path.Combine(EngineDirectory, "piper");

    public string EngineExecutablePath => Path.Combine(EngineProgramDirectory, Engine?.ExecutableName ?? "piper_exe");

    public string EspeakDataPath => Path.Combine(EngineProgramDirectory, "espeak-ng-data");

    private string VoiceDirectory(string key) => Path.Combine(RootDirectory, "voices", key);

    public string VoiceModelPath(PiperVoiceInfo voice) => Path.Combine(VoiceDirectory(voice.Key), voice.Model.FileName);

    /// <summary>Pfad relativ zu <see cref="RootDirectory"/> mit „/“ (für den Prozessaufruf ohne Umlaute im Pfad).</summary>
    public string RelativeToRoot(string path) => Path.GetRelativePath(RootDirectory, path).Replace('\\', '/');

    public bool IsEngineInstalled =>
        Engine != null && File.Exists(EngineExecutablePath) && File.Exists(Path.Combine(EspeakDataPath, "phontab"))
        && File.Exists(Path.Combine(EngineDirectory, EngineMarkerFileName));

    public bool IsVoiceInstalled(string voiceKey) =>
        FindVoice(voiceKey) is { } voice && voice.Files.All(f => FileHasSize(Path.Combine(VoiceDirectory(voice.Key), f.FileName), f.Size));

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

    public OfflineVoiceProblem ProblemFor(string? language)
    {
        if (Engine == null)
            return OfflineVoiceProblem.PlatformNotSupported;
        if (!IsRuntimeAvailable)
            return OfflineVoiceProblem.RuntimeMissing;
        if (!IsEngineInstalled)
            return OfflineVoiceProblem.EngineMissing;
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
                ExtractZipSafely(archivePath, staging);
                var executable = Path.Combine(staging, "piper", engine.ExecutableName);
                if (!File.Exists(executable) || !File.Exists(Path.Combine(staging, "piper", "espeak-ng-data", "phontab")))
                    throw new OfflineVoiceException(InfraStrings.Offline_ArchiveInvalid, engine.ExecutableName);

                await File.WriteAllTextAsync(Path.Combine(staging, EngineMarkerFileName),
                    JsonSerializer.Serialize(new { version = engine.Version, rid = engine.Rid, sha256 = engine.Archive.Sha256 }),
                    CancellationToken.None);

                // Frühere Programmstände entfernen (Stimmen bleiben)
                if (Directory.Exists(engineRoot))
                {
                    foreach (var dir in Directory.GetDirectories(engineRoot))
                    {
                        if (!string.Equals(Path.GetFullPath(dir), Path.GetFullPath(staging), StringComparison.OrdinalIgnoreCase))
                            DeleteDirectory(dir);
                    }
                }
                Directory.Move(staging, EngineDirectory);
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
            var directory = VoiceDirectory(voice.Key);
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

    // ---------------- Entfernen ----------------

    public void RemoveVoice(string voiceKey)
    {
        if (FindVoice(voiceKey) == null) return;
        DeleteDirectory(VoiceDirectory(voiceKey));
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
