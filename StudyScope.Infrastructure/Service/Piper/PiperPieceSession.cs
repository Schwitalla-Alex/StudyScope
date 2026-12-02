using System.ComponentModel;
using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Localization;
using StudyScope.Core.Models;
using StudyScope.Infrastructure.Resources;

namespace StudyScope.Infrastructure.Services;

/// <summary>
/// Vorlesen ohne Datei mit der Offline-Stimme: Ein <c>piper_exe --json-input</c> je Modell läuft für die ganze
/// Wiedergabe, jedes Stück geht als eigene JSON-Zeile über stdin, die fertige Datei meldet das Programm auf stdout
/// (Vorprüfung 02.12.2026: Zeile für Zeile, Datei bei Meldung vollständig).
/// <para>
/// Regeln: JSON-Zeilen nur über den Serializer (<see cref="PiperTextToSpeechService.JsonLine"/>), leere Stücke werden
/// nie geschickt, jede gemeldete Datei wird geprüft (das Programm meldet auch Dateien, die es nicht schreiben konnte).
/// Endet das Programm während eines Stücks, wird es einmal neu gestartet und dasselbe Stück erneut erzeugt; scheitert
/// auch das, kommt eine klare Meldung. Abbruch beendet das Programm (der Zustand der laufenden Zeile ist unbekannt).
/// Erzeugte Stücke liegen als 16-Bit-PCM im eigenen Arbeitsordner <c>work/&lt;guid&gt;</c> (mit Sperrdatei) und
/// bleiben bis zum Entsorgen der Sitzung erhalten.
/// </para>
/// <para>
/// Podcast mit zwei Stimmen (Punkt 13): Brauchen die Rollen verschiedene Modelle, startet beim ersten Stück auch das
/// Programm der anderen Rolle, damit der erste Rollenwechsel nicht auf das Laden des Modells wartet. Stimmen desselben
/// Modells teilen ein Programm (Sprecher je Zeile über <c>speaker_id</c>). Der Lautstärkefaktor der Stimme
/// (<see cref="PiperVoiceInfo.Gain"/>) wirkt beim Umrechnen in 16 Bit.
/// </para>
/// </summary>
public sealed class PiperPieceSession : ISpeechPieceSession
{
    private readonly IOfflineVoiceManager _voices;
    private readonly IStreamingProcessRunner _runner;
    private readonly OfflineVoiceCast _cast;
    private readonly string _root;
    private readonly string _workName;
    private readonly string _workDirectory;
    private readonly FileStream _workLock;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly Dictionary<string, SpeechPiece> _cache = new(StringComparer.Ordinal);
    private readonly Dictionary<string, IRunningProcess> _processes = new(StringComparer.Ordinal);
    private int _counter;
    private bool _disposed;

    public PiperPieceSession(IOfflineVoiceManager voices, IStreamingProcessRunner runner, PiperVoiceInfo voice, string language)
        : this(voices, runner, new OfflineVoiceCast(voice, voice), language)
    {
    }

    public PiperPieceSession(IOfflineVoiceManager voices, IStreamingProcessRunner runner, OfflineVoiceCast cast, string language)
    {
        _voices = voices;
        _runner = runner;
        _cast = cast;
        Language = language;
        _root = voices.RootDirectory;
        var id = Guid.NewGuid().ToString("N");
        _workName = $"work/{id}";
        _workDirectory = Path.Combine(_root, "work", id);
        Directory.CreateDirectory(_workDirectory);
        // Solange die Sitzung lebt, räumt keine andere Erzeugung bzw. Instanz den Ordner ab
        _workLock = PiperTextToSpeechService.AcquireWorkLock(_workDirectory);
    }

    public string Language { get; }

    /// <summary>Stimmen der Sprecherplätze.</summary>
    public OfflineVoiceCast Cast => _cast;

    /// <summary>Arbeitsordner der Sitzung (für Tests).</summary>
    public string WorkDirectory => _workDirectory;

    /// <summary>Wie oft ein Programm gestartet wurde (alle Modelle zusammen, für Tests).</summary>
    public int EngineStarts { get; private set; }

    public Task<SpeechPiece> SynthesizeAsync(string text, double trailingSilenceSeconds, CancellationToken cancellationToken = default) =>
        SynthesizeAsync(text, trailingSilenceSeconds, 0, cancellationToken);

    public async Task<SpeechPiece> SynthesizeAsync(string text, double trailingSilenceSeconds, int speakerSlot, CancellationToken cancellationToken = default)
    {
        var clean = PiperTextToSpeechService.CleanForInput(text);
        if (clean.Length == 0)
            throw new ArgumentException("Leere Stücke werden nicht erzeugt.", nameof(text));
        var silence = Math.Clamp(trailingSilenceSeconds, 0, 5);
        var voice = _cast.ForSlot(speakerSlot);
        var key = $"{voice.Key}\u001f{silence:R}\u001f{clean}";

        await _gate.WaitAsync(cancellationToken);
        try
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_cache.TryGetValue(key, out var cached) && File.Exists(cached.FilePath))
                return cached;

            for (var attempt = 0; ; attempt++)
            {
                var number = ++_counter;
                var rawName = $"{_workName}/raw_{number:D5}.wav";
                var outcome = await RunOneAsync(voice, clean, rawName, cancellationToken);
                if (outcome is { } crash)
                {
                    // Programm unerwartet beendet: einmal neu starten und dasselbe Stück erneut erzeugen
                    if (attempt == 0)
                        continue;
                    var error = PiperProgramErrors.ForExitCode(crash);
                    throw new LlmServiceException(Loc.Format(InfraStrings.Piper_LiveStopped, ("reason", error.Message)),
                        PiperTextToSpeechService.ProviderName, null, error.Detail);
                }

                var piece = ConvertPiece(Path.Combine(_root, rawName), Path.Combine(_workDirectory, $"piece_{number:D5}.wav"), silence, voice.Gain);
                _cache[key] = piece;
                return piece;
            }
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<SpeechPiece> SilenceAsync(double seconds, CancellationToken cancellationToken = default)
    {
        var duration = Math.Clamp(seconds, 0.1, MaxSilenceSeconds);
        var key = $"{duration:R}<stille>";

        await _gate.WaitAsync(cancellationToken);
        try
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_cache.TryGetValue(key, out var cached) && File.Exists(cached.FilePath))
                return cached;

            var piecePath = Path.Combine(_workDirectory, $"piece_{++_counter:D5}.wav");
            var temp = piecePath + ".part";
            double length;
            using (var writer = new WavFileWriter(temp))
            {
                writer.Append(new PcmAudio(Array.Empty<byte>(), _cast.First.SampleRate, 1, 16));
                writer.AppendSilence(duration);
                length = writer.DurationSeconds;
                writer.Complete();
            }
            File.Move(temp, piecePath, overwrite: true);
            var piece = new SpeechPiece(piecePath, Math.Round(length, 3));
            _cache[key] = piece;
            return piece;
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>Längste Stille eines Stücks (Folie ohne Sprechtext: 3 s plus Pause zwischen Szenen).</summary>
    public const double MaxSilenceSeconds = 10;

    /// <summary>
    /// Schickt eine Zeile und wartet auf die Meldung der Datei. Rückgabe null = gemeldet; sonst das Ergebnis des
    /// beendeten Programms (Rückgabewert, Fehlerausgabe) für Neustart bzw. Meldung.
    /// </summary>
    private async Task<ProcessRunResult?> RunOneAsync(PiperVoiceInfo voice, string text, string rawName, CancellationToken cancellationToken)
    {
        var engine = PiperTextToSpeechService.EngineKey(voice);
        var process = EnsureProcess(voice);
        StartOtherEngines(engine);
        var timeout = PiperTextToSpeechService.TimeoutFor(text.Length);
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        limit.CancelAfter(timeout);
        try
        {
            try
            {
                await process.WriteLineAsync(PiperTextToSpeechService.JsonLine(text, rawName, voice.SpeakerId), limit.Token);
            }
            catch (IOException)
            {
                return await CrashedAsync(engine, process);
            }

            while (true)
            {
                var line = await process.ReadLineAsync(limit.Token);
                if (line == null)
                    return await CrashedAsync(engine, process);
                if (SamePath(line, rawName))
                    return null;
            }
        }
        catch (OperationCanceledException)
        {
            // Zustand der laufenden Zeile unbekannt → Programm beenden, die nächste Erzeugung startet es neu
            await StopProcessAsync(engine);
            if (cancellationToken.IsCancellationRequested)
                throw;
            var minutes = (int)Math.Ceiling(timeout.TotalMinutes);
            throw new LlmServiceException(Loc.Format(InfraStrings.Piper_Timeout, ("minutes", minutes)), PiperTextToSpeechService.ProviderName);
        }
    }

    /// <summary>
    /// Startet die Programme der anderen Rolle schon jetzt (das Modell lädt im Hintergrund, während das erste Stück
    /// erzeugt und abgespielt wird). Scheitert der Start, meldet sich das erst beim Stück dieser Rolle.
    /// </summary>
    private void StartOtherEngines(string current)
    {
        foreach (var voice in new[] { _cast.First, _cast.Second })
        {
            if (PiperTextToSpeechService.EngineKey(voice) == current)
                continue;
            try
            {
                EnsureProcess(voice);
            }
            catch (LlmServiceException) { }
        }
    }

    private IRunningProcess EnsureProcess(PiperVoiceInfo voice)
    {
        var engine = PiperTextToSpeechService.EngineKey(voice);
        if (_processes.TryGetValue(engine, out var running))
        {
            if (running.ExitCode == null)
                return running;
            running.Dispose();
            _processes.Remove(engine);
        }

        try
        {
            var process = _runner.Start(_voices.EngineExecutablePath, PiperTextToSpeechService.EngineArguments(_voices, voice), _root);
            _processes[engine] = process;
            EngineStarts++;
            return process;
        }
        catch (Win32Exception ex)
        {
            var error = PiperProgramErrors.ForStartFailure(ex, _voices.EngineExecutablePath);
            throw new LlmServiceException(error.Message, PiperTextToSpeechService.ProviderName, null, error.Detail, ex);
        }
    }

    private async Task<ProcessRunResult> CrashedAsync(string engine, IRunningProcess process)
    {
        await process.KillAsync();
        var result = new ProcessRunResult(process.ExitCode ?? -1, process.ErrorTail);
        process.Dispose();
        if (_processes.TryGetValue(engine, out var current) && ReferenceEquals(current, process))
            _processes.Remove(engine);
        return result;
    }

    /// <summary>Gemeldeter Pfad = erwartete Datei (Trennzeichen und ein führendes „./“ egal).</summary>
    internal static bool SamePath(string reported, string expected)
    {
        static string Normalize(string path)
        {
            var p = path.Trim().Replace('\\', '/');
            return p.StartsWith("./", StringComparison.Ordinal) ? p[2..] : p;
        }

        var a = Normalize(reported);
        var b = Normalize(expected);
        return a == b || a.EndsWith("/" + b, StringComparison.Ordinal);
    }

    /// <summary>Prüft die gemeldete Datei und schreibt sie als 16-Bit-PCM (mit Lautstärkefaktor) mit Stille am Ende.</summary>
    private static SpeechPiece ConvertPiece(string rawPath, string piecePath, double silence, double gain)
    {
        PcmAudio audio;
        try
        {
            var info = new FileInfo(rawPath);
            if (!info.Exists || info.Length <= 44)
                throw new LlmServiceException(InfraStrings.Piper_LivePieceMissing, PiperTextToSpeechService.ProviderName, null,
                    info.Exists ? $"{rawPath}: {info.Length} B" : $"{rawPath}: fehlt");
            audio = WavAudio.Decode(File.ReadAllBytes(rawPath), gain: gain);
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException)
        {
            throw new LlmServiceException(InfraStrings.Piper_LivePieceMissing, PiperTextToSpeechService.ProviderName, null, ex.Message, ex);
        }
        finally
        {
            PiperTextToSpeechService.TryDelete(rawPath);
        }

        if (audio.Samples.Length == 0)
            throw new LlmServiceException(InfraStrings.Piper_LivePieceMissing, PiperTextToSpeechService.ProviderName);

        var temp = piecePath + ".part";
        double duration;
        using (var writer = new WavFileWriter(temp))
        {
            writer.Append(audio);
            if (silence > 0)
                writer.AppendSilence(silence);
            duration = writer.DurationSeconds;
            writer.Complete();
        }
        File.Move(temp, piecePath, overwrite: true);
        return new SpeechPiece(piecePath, Math.Round(duration, 3));
    }

    public async Task ReleaseEngineAsync()
    {
        await _gate.WaitAsync();
        try
        {
            await StopAllProcessesAsync();
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task StopProcessAsync(string engine)
    {
        if (!_processes.Remove(engine, out var process)) return;
        await process.KillAsync();
        process.Dispose();
    }

    private async Task StopAllProcessesAsync()
    {
        foreach (var engine in _processes.Keys.ToList())
            await StopProcessAsync(engine);
    }

    public async ValueTask DisposeAsync()
    {
        await _gate.WaitAsync();
        try
        {
            if (_disposed) return;
            _disposed = true;
            await StopAllProcessesAsync();
            _cache.Clear();
            _workLock.Dispose();
            PiperTextToSpeechService.TryDeleteDirectory(_workDirectory);
        }
        finally
        {
            _gate.Release();
        }
    }
}
