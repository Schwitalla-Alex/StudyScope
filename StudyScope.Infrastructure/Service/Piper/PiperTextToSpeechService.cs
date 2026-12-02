using System.ComponentModel;
using System.Globalization;
using System.Text;
using System.Text.Json;
using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Localization;
using StudyScope.Core.Models;
using StudyScope.Infrastructure.Resources;

namespace StudyScope.Infrastructure.Services;

/// <summary>
/// Offline-Stimme mit Piper: erzeugt die Audiodatei lokal und kostenlos, nichts geht ins Netz. Das Programm
/// (<c>piper_exe</c>, piper1-gpl) läuft als eigener Prozess – nie als Bibliothek im Prozess von StudyScope (GPL-3.0).
/// <para>
/// Ein Aufruf je Audiodatei mit <c>--json-input</c>: jede Zeile ist ein Abschnitt mit eigener Ausgabedatei, die CLI
/// meldet jede fertige Datei auf der Standardausgabe (Fortschritt). Danach werden die Abschnitte (32-Bit-Float-WAV)
/// in 16-Bit-PCM umgewandelt und mit kurzen Pausen zu einer WAV-Datei zusammengesetzt – mit exakten Startzeiten.
/// Alle Pfade gehen relativ zum Ordner der Offline-Stimme an das Programm (Arbeitsordner), damit Umlaute im
/// Benutzernamen nicht über die Codepage der Kommandozeile verloren gehen.
/// </para>
/// </summary>
public sealed class PiperTextToSpeechService : IAudioFileSpeechService, ISegmentSpeechService
{
    public const string ProviderName = "Piper";

    /// <summary>Pause zwischen zwei Abschnitten desselben Sprechers.</summary>
    public const double PauseBetweenSegmentsSeconds = 0.35;

    /// <summary>Pause bei Sprecherwechsel (Podcast).</summary>
    public const double PauseOnSpeakerChangeSeconds = 0.5;

    private readonly IOfflineVoiceManager _voices;
    private readonly IProcessRunner _runner;
    private readonly IStreamingProcessRunner _streaming;

    public PiperTextToSpeechService(IOfflineVoiceManager voices, IProcessRunner? runner = null, IStreamingProcessRunner? streaming = null)
    {
        _voices = voices;
        _runner = runner ?? new ProcessRunner();
        _streaming = streaming ?? _runner as IStreamingProcessRunner ?? new ProcessRunner();
    }

    public SpeechProviderType Provider => SpeechProviderType.Piper;
    public string DisplayName => InfraStrings.Piper_DisplayName;
    public bool SupportsLivePlayback => false;
    public bool SupportsFileExport => true;
    public bool SendsTextToCloud => false;
    public bool HasCosts => false;

    /// <summary>Zeitlimit eines Programmlaufs: 2 Minuten plus 6 Sekunden je 100 Zeichen (Piper ist etwa zehnmal schneller als Echtzeit).</summary>
    public static TimeSpan TimeoutFor(int characters) => TimeSpan.FromMinutes(2) + TimeSpan.FromSeconds(characters * 0.06);

    // ---------------- Verfügbarkeit ----------------

    public Task<SpeechAvailability> GetAvailabilityAsync(SpeechContext context, CancellationToken cancellationToken = default) =>
        Task.FromResult(AvailabilityFor(context.Language));

    private SpeechAvailability AvailabilityFor(string? language)
    {
        var code = SpeechLanguage.Code(language) ?? SpeechLanguage.Default;
        return _voices.ProblemFor(code) switch
        {
            OfflineVoiceProblem.None => SpeechAvailability.Ready(Loc.Format(InfraStrings.Piper_Ready, ("voice", _voices.InstalledVoiceFor(code)!.Name))),
            OfflineVoiceProblem.PlatformNotSupported => SpeechAvailability.Unavailable(InfraStrings.Piper_PlatformNotSupported, InfraStrings.Piper_PlatformHint),
            OfflineVoiceProblem.SystemTooOld => SpeechAvailability.Unavailable(
                PiperVoiceManager.SystemTooOldMessage(_voices.SystemGlibcVersion, _voices.Engine?.MinimumGlibc ?? PiperCatalog.LinuxMinimumGlibc),
                InfraStrings.Piper_SystemTooOldHint),
            OfflineVoiceProblem.RuntimeMissing => SpeechAvailability.Unavailable(InfraStrings.Piper_RuntimeMissing, InfraStrings.Piper_RuntimeHint),
            OfflineVoiceProblem.EngineMissing => SpeechAvailability.Unavailable(InfraStrings.Piper_EngineMissing, InfraStrings.Piper_SetupHint),
            OfflineVoiceProblem.EngineOutdated => SpeechAvailability.Unavailable(
                Loc.Format(InfraStrings.Piper_EngineOutdated, ("size", MediaFormat.MegabyteNumber((_voices.Engine?.Archive.Size ?? 0) / 1_000_000.0))),
                InfraStrings.Piper_UpdateHint) with { NeedsUpdate = true },
            OfflineVoiceProblem.LanguageNotSupported => SpeechAvailability.Unavailable(
                Loc.Format(InfraStrings.Piper_LanguageNotSupported, ("language", UiLanguage.NativeName(code))),
                Loc.Format(InfraStrings.Piper_LanguageAlternative, ("language", UiLanguage.NativeName(code)))),
            _ => SpeechAvailability.Unavailable(
                Loc.Format(InfraStrings.Piper_VoiceMissing, ("language", UiLanguage.NativeName(code))), InfraStrings.Piper_SetupHint)
        };
    }

    public Task<IReadOnlyList<SpeechVoice>> GetVoicesAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<SpeechVoice>>(PiperCatalog.Voices
            .Where(v => _voices.IsVoiceInstalled(v.Key))
            .Select(v => new SpeechVoice(v.Key, v.Name, v.Language, IsLocal: true))
            .ToList());

    // ---------------- Probe ----------------

    /// <summary>Spricht einen kurzen Probesatz in der Sprache des Inhalts (ohne Netz) und meldet die Länge.</summary>
    public async Task<string> TestConnectionAsync(SpeechContext context, CancellationToken cancellationToken = default)
    {
        var code = SpeechLanguage.Code(context.Language) ?? SpeechLanguage.Default;
        var sentence = ResultLanguage.Content(CultureInfo.GetCultureInfo(code), () => ContentStrings.Content_OfflineVoiceTest);
        var summary = new AudioSummary { Language = code, Segments = { new AudioSegment { Speaker = AudioScriptFormats.NarratorName, Text = sentence } } };
        var path = Path.Combine(Path.GetTempPath(), $"StudyScope_piper_probe_{Guid.NewGuid():N}.wav");
        try
        {
            var result = await SynthesizeToFileAsync(summary, context, path, null, cancellationToken);
            var voice = CastFor(code, context).First;
            return Loc.Format(InfraStrings.Piper_TestSuccess, ("voice", voice.Name),
                ("seconds", result.DurationSeconds.ToString("0.0", CultureInfo.CurrentCulture)));
        }
        finally
        {
            TryDelete(path);
        }
    }

    // ---------------- Audiodatei erzeugen ----------------

    /// <summary>
    /// Eine Zeile für <c>--json-input</c>: Text, relative Ausgabedatei und ggf. Sprecher eines Modells mit mehreren
    /// Sprechern (<c>speaker_id</c>, gilt nur für diese Zeile); Sonderzeichen als JSON maskiert.
    /// </summary>
    public static string JsonLine(string text, string outputFile, int? speakerId = null)
    {
        var buffer = new MemoryStream();
        using (var writer = new Utf8JsonWriter(buffer))
        {
            writer.WriteStartObject();
            writer.WriteString("text", text);
            writer.WriteString("output_file", outputFile);
            if (speakerId is { } speaker)
                writer.WriteNumber("speaker_id", speaker);
            writer.WriteEndObject();
        }
        return Encoding.UTF8.GetString(buffer.ToArray());
    }

    /// <summary>Text eines Abschnitts für das Programm: Zeilenumbrüche und Steuerzeichen werden zu Leerzeichen (eine Zeile je Abschnitt).</summary>
    public static string CleanForInput(string? text)
    {
        var builder = new StringBuilder((text ?? string.Empty).Length);
        foreach (var c in text ?? string.Empty)
            builder.Append(char.IsControl(c) ? ' ' : c);
        return string.Join(' ', builder.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }

    public async Task<AudioFileResult> SynthesizeToFileAsync(AudioSummary summary, SpeechContext context, string filePath,
        IProgress<SpeechSynthesisProgress>? progress = null, CancellationToken cancellationToken = default)
    {
        var language = SpeechLanguage.Code(summary.Language) ?? SpeechLanguage.Code(context.Language) ?? SpeechLanguage.Default;
        if (_voices.ProblemFor(language) != OfflineVoiceProblem.None)
        {
            var availability = AvailabilityFor(language);
            throw new LlmServiceException($"{availability.Message} {availability.Hint}".Trim(), ProviderName);
        }

        var cast = CastFor(language, context with { TwoSpeakers = AudioScriptFormats.HasTwoSpeakers(summary) });
        var segments = summary.Segments
            .Select((s, i) => (Index: i, Text: CleanForInput(s.Text), Slot: AudioScriptFormats.SpeakerSlot(summary, s.Speaker)))
            .Where(s => s.Text.Length > 0)
            .Select(s => (s.Index, s.Text, s.Slot, Voice: cast.ForSlot(s.Slot)))
            .ToList();
        if (segments.Count == 0)
            throw new LlmServiceException(InfraStrings.Tts_EmptyScript, ProviderName);

        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);
        var tempPath = filePath + ".part";
        TryDelete(tempPath);

        var root = _voices.RootDirectory;
        CleanupStaleWork(root, StaleWorkAge);
        var workName = $"work/{Guid.NewGuid():N}";
        var workDirectory = Path.Combine(root, "work", Path.GetFileName(workName));
        Directory.CreateDirectory(workDirectory);
        // Sperre für die ganze Erzeugung: solange sie offen ist, räumt keine andere Instanz den Ordner ab
        var workLock = AcquireWorkLock(workDirectory);

        try
        {
            // Ein Programmlauf je Modell (nacheinander, damit nur ein Modell im Speicher ist); Sprecher eines Modells
            // mit mehreren Sprechern über speaker_id je Zeile
            var finished = 0;
            progress?.Report(new SpeechSynthesisProgress(0, segments.Count + 1));
            foreach (var group in segments.Select((s, i) => (Segment: s, Number: i)).GroupBy(x => EngineKey(x.Segment.Voice)))
            {
                var input = new StringBuilder();
                foreach (var (segment, number) in group)
                    input.Append(JsonLine(segment.Text, $"{workName}/seg_{number:D4}.wav", segment.Voice.SpeakerId)).Append('\n');
                var characters = group.Sum(x => x.Segment.Text.Length);

                ProcessRunResult run;
                try
                {
                    run = await _runner.RunAsync(_voices.EngineExecutablePath, EngineArguments(_voices, group.First().Segment.Voice), root, input.ToString(),
                        _ => progress?.Report(new SpeechSynthesisProgress(Math.Min(Interlocked.Increment(ref finished), segments.Count), segments.Count + 1)),
                        TimeoutFor(characters), cancellationToken);
                }
                catch (Win32Exception ex)
                {
                    var error = PiperProgramErrors.ForStartFailure(ex, _voices.EngineExecutablePath);
                    throw new LlmServiceException(error.Message, ProviderName, null, error.Detail, ex);
                }
                catch (TimeoutException)
                {
                    var minutes = (int)Math.Ceiling(TimeoutFor(characters).TotalMinutes);
                    throw new LlmServiceException(Loc.Format(InfraStrings.Piper_Timeout, ("minutes", minutes)), ProviderName);
                }

                if (run.ExitCode != 0)
                    throw ErrorForExitCode(run);
            }

            var starts = Enumerable.Repeat(double.NaN, summary.Segments.Count).ToArray();
            double duration;
            using (var writer = new WavFileWriter(tempPath))
            {
                for (var i = 0; i < segments.Count; i++)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var segmentFile = Path.Combine(workDirectory, $"seg_{i:D4}.wav");
                    PcmAudio audio;
                    try
                    {
                        audio = WavAudio.Decode(await File.ReadAllBytesAsync(segmentFile, cancellationToken), gain: segments[i].Voice.Gain);
                    }
                    catch (Exception ex) when (ex is IOException or InvalidDataException)
                    {
                        throw new LlmServiceException(Loc.Format(InfraStrings.Piper_NoAudio, ("number", segments[i].Index + 1)),
                            ProviderName, null, ex.Message, ex);
                    }
                    if (audio.Samples.Length == 0)
                        throw new LlmServiceException(Loc.Format(InfraStrings.Piper_NoAudio, ("number", segments[i].Index + 1)), ProviderName);

                    if (i > 0)
                        writer.AppendSilence(segments[i].Slot == segments[i - 1].Slot ? PauseBetweenSegmentsSeconds : PauseOnSpeakerChangeSeconds);
                    starts[segments[i].Index] = Math.Round(writer.DurationSeconds, 2);
                    writer.Append(audio);
                }

                duration = writer.DurationSeconds;
                writer.Complete();
            }

            cancellationToken.ThrowIfCancellationRequested();
            File.Move(tempPath, filePath, overwrite: true);
            progress?.Report(new SpeechSynthesisProgress(segments.Count + 1, segments.Count + 1));

            // Leere Abschnitte bekommen die Startzeit des vorherigen
            var last = 0.0;
            for (var i = 0; i < starts.Length; i++)
            {
                if (double.IsNaN(starts[i])) starts[i] = last;
                last = starts[i];
            }

            return new AudioFileResult(Math.Round(duration, 2), starts, CreatedWith(segments.Select(s => s.Voice)));
        }
        catch
        {
            TryDelete(tempPath);
            throw;
        }
        finally
        {
            workLock.Dispose();
            TryDeleteDirectory(workDirectory);
        }
    }

    /// <summary>
    /// Argumente für <c>piper_exe</c> mit <c>--json-input</c>: espeak-Daten und Modell relativ zum Ordner der
    /// Offline-Stimme (Arbeitsordner), Rauschwerte und ggf. Sprecher aus dem Katalog.
    /// </summary>
    internal static List<string> EngineArguments(IOfflineVoiceManager voices, PiperVoiceInfo voice)
    {
        var root = voices.RootDirectory;
        var arguments = new List<string>
        {
            "--espeak_data", Relative(root, voices.EspeakDataPath),
            "-m", Relative(root, voices.VoiceModelPath(voice)),
            "--noise_scale", voice.NoiseScale.ToString(CultureInfo.InvariantCulture),
            "--noise_w", voice.NoiseW.ToString(CultureInfo.InvariantCulture),
            "--json-input"
        };
        // piper_exe nimmt ohne Angabe immer 1,0 – auch wenn die Stimmkonfiguration ein anderes Tempo empfiehlt
        if (voice.LengthScale != 1.0)
            arguments.AddRange(new[] { "--length_scale", voice.LengthScale.ToString(CultureInfo.InvariantCulture) });
        if (voice.SpeakerId is { } speaker)
            arguments.AddRange(new[] { "--speaker", speaker.ToString(CultureInfo.InvariantCulture) });
        return arguments;
    }

    /// <summary>
    /// Stimmen, die dasselbe Programm mit denselben Einstellungen nutzen können (gleiches Modell, gleiche Rausch- und
    /// Tempowerte) – sie unterscheiden sich nur im Sprecher je Zeile.
    /// </summary>
    internal static string EngineKey(PiperVoiceInfo voice) => string.Join('|', voice.ModelFolder,
        voice.NoiseScale.ToString("R", CultureInfo.InvariantCulture), voice.NoiseW.ToString("R", CultureInfo.InvariantCulture),
        voice.LengthScale.ToString("R", CultureInfo.InvariantCulture));

    /// <summary>„Piper (Schlüssel)“ bzw. bei zwei Stimmen „Piper (Schlüssel 1, Schlüssel 2)“ in der Reihenfolge des ersten Auftretens.</summary>
    internal static string CreatedWith(IEnumerable<PiperVoiceInfo> voices) =>
        $"Piper ({string.Join(", ", voices.Select(v => v.Key).Distinct(StringComparer.Ordinal))})";

    /// <summary>Stimmen der Sprecherplätze für die Sprache (Hauptstimme bzw. beim Podcast zwei Rollen, <see cref="OfflineVoiceRoles"/>).</summary>
    private OfflineVoiceCast CastFor(string language, SpeechContext context)
    {
        if (context.OfflineVoiceKey is { } key
            && _voices.InstalledVoicesFor(language).FirstOrDefault(v => string.Equals(v.Voice.Key, key, StringComparison.Ordinal)) is { } probe)
            return new OfflineVoiceCast(probe.Voice, probe.Voice);
        if (OfflineVoiceRoles.Resolve(_voices.InstalledVoicesFor(language), context.Settings, language, context.TwoSpeakers) is { } cast)
            return cast;
        var voice = _voices.InstalledVoiceFor(language)!;
        return new OfflineVoiceCast(voice, voice);
    }

    // ---------------- Vorlesen ohne Datei ----------------

    /// <summary>
    /// Sitzung für das Vorlesen ohne Datei: ein <c>piper_exe</c> je Modell für die ganze Wiedergabe (Modell einmal geladen),
    /// jedes Stück als eigene Zeile über stdin, eigener Arbeitsordner mit Sperrdatei (siehe <see cref="PiperPieceSession"/>).
    /// </summary>
    public Task<ISpeechPieceSession> OpenSessionAsync(SpeechContext context, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var language = SpeechLanguage.Code(context.Language) ?? SpeechLanguage.Default;
        if (_voices.ProblemFor(language) != OfflineVoiceProblem.None)
        {
            var availability = AvailabilityFor(language);
            throw new LlmServiceException($"{availability.Message} {availability.Hint}".Trim(), ProviderName);
        }

        var cast = CastFor(language, context);
        CleanupStaleWork(_voices.RootDirectory, StaleWorkAge);
        return Task.FromResult<ISpeechPieceSession>(new PiperPieceSession(_voices, _streaming, cast, language));
    }

    /// <summary>
    /// Fehler des Programms als Meldung mit Handlungsempfehlung (Visual-C++-Laufzeit, Linux: System zu alt, Bibliothek
    /// fehlt, nicht ausführbar, Signal – siehe <see cref="PiperProgramErrors"/>), Fehlerausgabe in <c>Detail</c>.
    /// </summary>
    public static LlmServiceException ErrorForExitCode(ProcessRunResult run)
    {
        var error = PiperProgramErrors.ForExitCode(run);
        return new LlmServiceException(error.Message, ProviderName, null, error.Detail);
    }

    /// <summary>Ab diesem Alter gilt ein Arbeitsordner als verwaist (z. B. App während der Erzeugung geschlossen).</summary>
    public static readonly TimeSpan StaleWorkAge = TimeSpan.FromMinutes(30);

    /// <summary>Sperrdatei im Arbeitsordner, solange eine Erzeugung läuft.</summary>
    public const string WorkLockFileName = ".lock";

    /// <summary>
    /// Öffnet die Sperrdatei exklusiv (<see cref="FileShare.None"/>) und hält sie bis zum Ende der Erzeugung offen.
    /// Windows verweigert dann jedes weitere Öffnen und das Löschen; unter Linux setzt .NET dafür eine
    /// <c>flock</c>-Sperre. Endet die App unerwartet, gibt das Betriebssystem die Sperre frei.
    /// </summary>
    public static FileStream AcquireWorkLock(string workDirectory) =>
        new(Path.Combine(workDirectory, WorkLockFileName), FileMode.Create, FileAccess.ReadWrite, FileShare.None);

    /// <summary>
    /// Entfernt verwaiste Arbeitsordner unter <c>work/</c>: Ordner mit Sperrdatei nur, wenn sich die Sperre öffnen
    /// lässt (keine Erzeugung hält sie – auch nicht in einer zweiten App-Instanz), dann sofort; Ordner ohne
    /// Sperrdatei (gerade angelegt bzw. ältere Fassung) erst, wenn sie länger als <paramref name="maxAge"/> nicht
    /// geändert wurden.
    /// </summary>
    public static void CleanupStaleWork(string root, TimeSpan maxAge)
    {
        var work = Path.Combine(root, "work");
        if (!Directory.Exists(work)) return;
        var limit = DateTime.UtcNow - maxAge;
        foreach (var dir in Directory.EnumerateDirectories(work))
        {
            try
            {
                var lockPath = Path.Combine(dir, WorkLockFileName);
                if (File.Exists(lockPath))
                {
                    // Gelingt das exklusive Öffnen nicht, läuft dort noch eine Erzeugung → Ordner bleibt
                    using (new FileStream(lockPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) { }
                }
                else
                {
                    var newest = Directory.EnumerateFiles(dir).Select(File.GetLastWriteTimeUtc)
                        .Append(Directory.GetLastWriteTimeUtc(dir)).Max();
                    if (newest >= limit)
                        continue;
                }
                Directory.Delete(dir, recursive: true);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    internal static string Relative(string root, string path) => Path.GetRelativePath(root, path).Replace('\\', '/');

    internal static void TryDelete(string path)
    {
        try
        {
            if (File.Exists(path)) File.Delete(path);
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    internal static void TryDeleteDirectory(string path)
    {
        try
        {
            if (Directory.Exists(path)) Directory.Delete(path, recursive: true);
            var parent = Path.GetDirectoryName(path);
            if (parent != null && Directory.Exists(parent) && !Directory.EnumerateFileSystemEntries(parent).Any())
                Directory.Delete(parent);
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}
