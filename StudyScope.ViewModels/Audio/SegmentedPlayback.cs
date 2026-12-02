using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Localization;
using StudyScope.Core.Models;
using StudyScope.ViewModels.Resources;

namespace StudyScope.ViewModels.Audio;

/// <summary>
/// Ein Stück der abschnittsweisen Wiedergabe: zugehöriger Abschnitt (Segment bzw. Szene), Text, Stille am Ende.
/// Leerer Text = Stück nur aus Stille (Folie ohne Sprechtext im Video). <paramref name="SpeakerSlot"/>: Sprecherplatz
/// (0 = Moderatorin bzw. Sprecherin, 1 = Experte) für Stimmen je Rolle.
/// </summary>
public sealed record SpeechPieceRequest(int SegmentIndex, string Text, double TrailingSilenceSeconds, int SpeakerSlot = 0)
{
    public bool IsSilence => string.IsNullOrWhiteSpace(Text);
}

/// <summary>
/// Vorlesen ohne Datei (Offline-Stimme, gemeinsam für Audio und Video): erzeugt Stück für Stück über eine
/// <see cref="ISpeechPieceSession"/> und spielt über die Warteschlange des Players (<see cref="IAudioQueuePlayer"/>).
/// <list type="bullet">
/// <item>Vorlauf: Stück k wird erst erzeugt, wenn höchstens ein Stück davor noch nicht begonnen hat (<see cref="Lookahead"/>).</item>
/// <item>Jede Wiedergabe hat eine eigene Sitzungsnummer (über alle Instanzen eindeutig); Meldungen älterer Sitzungen werden ignoriert.</item>
/// <item><see cref="StopAsync"/> bricht die Erzeugung ab und wartet, bis das Programm beendet ist; erzeugte Stücke bleiben
/// bis <see cref="ResetAsync"/> (Beitrags- bzw. Profilwechsel) erhalten, damit ⏮ sofort klingt.</item>
/// </list>
/// Start, Stopp und Zurücksetzen laufen nacheinander (eigene Sperre), auch wenn sie aus verschiedenen Ereignissen kommen.
/// </summary>
public sealed class SegmentedPlayback : IAsyncDisposable
{
    /// <summary>Wie viele Stücke höchstens im Voraus erzeugt werden (Vorprüfung: 0,3–0,5 s je Stück, ein Stück reicht auch bei Tempo 2).</summary>
    public const int Lookahead = 1;

    /// <summary>Pause zwischen zwei Abschnitten desselben Sprechers – wie in der Audiodatei.</summary>
    public const double PauseBetweenSegmentsSeconds = 0.35;

    /// <summary>Pause bei Sprecherwechsel – wie in der Audiodatei.</summary>
    public const double PauseOnSpeakerChangeSeconds = 0.5;

    /// <summary>Pause zwischen zwei Szenen des Videos – wie beim Zusammensetzen der Audiodatei.</summary>
    public const double PauseBetweenScenesSeconds = 0.6;

    /// <summary>Folie ohne Sprechtext: so lange Stille – wie beim Zusammensetzen der Audiodatei.</summary>
    public const double SilentSceneSeconds = VideoTimeline.MinSceneSeconds;

    private static int s_lastSession;

    private readonly IAudioQueuePlayer _player;
    private readonly SemaphoreSlim _lock = new(1, 1);
    private ISpeechPieceSession? _session;
    private ISegmentSpeechService? _sessionService;
    private string? _sessionVoices;
    private CancellationTokenSource? _cts;
    private Task _pump = Task.CompletedTask;
    private SemaphoreSlim _advanced = new(0);
    private IReadOnlyList<SpeechPieceRequest> _pieces = Array.Empty<SpeechPieceRequest>();
    private volatile int _sessionId;
    private int _playingPiece = -1;

    public SegmentedPlayback(IAudioQueuePlayer player)
    {
        _player = player;
        _player.QueueEvent += OnQueueEvent;
    }

    /// <summary>Ein Stück beginnt (Index in der Stückliste).</summary>
    public event Action<int>? PieceStarted;

    /// <summary>Das letzte Stück ist zu Ende gespielt.</summary>
    public event Action? Completed;

    /// <summary>„Abschnitt wird vorbereitet …“ ein- bzw. ausblenden.</summary>
    public event Action? PreparingChanged;

    /// <summary>Erzeugen oder Abspielen ist gescheitert (Meldung für den Benutzer); die Wiedergabe ist dann beendet.</summary>
    public event Action<string>? Failed;

    /// <summary>Die WebView hat das Abspielen ohne Benutzergeste verweigert – die Warteschlange ist pausiert.</summary>
    public event Action? Blocked;

    public bool IsReady => _player.IsReady;

    /// <summary>Gerade ist nichts zu hören, weil das nächste Stück noch erzeugt wird.</summary>
    public bool IsPreparing { get; private set; }

    /// <summary>Sitzungsnummer der laufenden Wiedergabe (0 = keine).</summary>
    public int SessionId => _sessionId;

    /// <summary>Für Tests: die laufende Erzeugung (abgeschlossen, wenn alle Stücke übergeben oder abgebrochen).</summary>
    internal Task PumpTask => _pump;

    /// <summary>
    /// Teilt ein Skript in Stücke wie die Systemstimme (<see cref="SystemVoiceRules.SplitForSpeech"/>, ≤ 280 Zeichen). Das
    /// letzte Stück eines Abschnitts bekommt die Pause wie in der Audiodatei (0,35 s, bei Sprecherwechsel 0,5 s), das
    /// letzte des Skripts keine. Leere Stücke entfallen.
    /// </summary>
    public static IReadOnlyList<SpeechPieceRequest> Split(IReadOnlyList<(string Text, int SpeakerSlot)> segments)
    {
        var result = new List<SpeechPieceRequest>();
        var filled = segments.Select((s, i) => (s.Text, s.SpeakerSlot, Index: i)).Where(s => !string.IsNullOrWhiteSpace(s.Text)).ToList();
        for (var n = 0; n < filled.Count; n++)
        {
            var segment = filled[n];
            var parts = SystemVoiceRules.SplitForSpeech(segment.Text).Where(p => !string.IsNullOrWhiteSpace(p)).ToList();
            for (var k = 0; k < parts.Count; k++)
            {
                var silence = 0.0;
                if (k == parts.Count - 1 && n < filled.Count - 1)
                    silence = filled[n + 1].SpeakerSlot == segment.SpeakerSlot ? PauseBetweenSegmentsSeconds : PauseOnSpeakerChangeSeconds;
                result.Add(new SpeechPieceRequest(segment.Index, parts[k], silence, segment.SpeakerSlot));
            }
        }
        return result;
    }

    /// <summary>Stückliste eines Audio-Beitrags.</summary>
    public static IReadOnlyList<SpeechPieceRequest> Split(AudioSummary summary) =>
        Split(summary.Segments.Select(s => (s.Text, AudioScriptFormats.SpeakerSlot(summary, s.Speaker))).ToList());

    /// <summary>
    /// Stückliste eines Videos: je Szene die Stücke ihres Sprechtexts (≤ 280 Zeichen), das letzte mit der Pause zwischen
    /// Szenen (0,6 s); eine Folie ohne Sprechtext wird ein Stück aus Stille (3 s plus Pause). Die letzte Szene endet ohne
    /// Pause. Jede Szene hat mindestens ein Stück – so meldet die Warteschlange jeden Folienwechsel.
    /// </summary>
    public static IReadOnlyList<SpeechPieceRequest> Split(VideoDocument video)
    {
        var result = new List<SpeechPieceRequest>();
        for (var i = 0; i < video.Scenes.Count; i++)
        {
            var pause = i < video.Scenes.Count - 1 ? PauseBetweenScenesSeconds : 0;
            var parts = video.Scenes[i].HasNarration
                ? SystemVoiceRules.SplitForSpeech(video.Scenes[i].Narration).Where(p => !string.IsNullOrWhiteSpace(p)).ToList()
                : new List<string>();
            if (parts.Count == 0)
            {
                result.Add(new SpeechPieceRequest(i, string.Empty, SilentSceneSeconds + pause));
                continue;
            }
            for (var k = 0; k < parts.Count; k++)
                result.Add(new SpeechPieceRequest(i, parts[k], k == parts.Count - 1 ? pause : 0));
        }
        return result;
    }

    /// <summary>Beginnt die Wiedergabe bei Stück <paramref name="startPiece"/>; eine laufende endet vorher.</summary>
    public async Task StartAsync(ISegmentSpeechService service, SpeechContext context, IReadOnlyList<SpeechPieceRequest> pieces,
        int startPiece, double rate)
    {
        await _lock.WaitAsync();
        try
        {
            await StopCoreAsync(releaseEngine: false);
            if (startPiece < 0 || startPiece >= pieces.Count)
                return;

            var id = Interlocked.Increment(ref s_lastSession);
            _sessionId = id;
            _pieces = pieces;
            _playingPiece = startPiece - 1;
            _advanced = new SemaphoreSlim(0);
            _cts = new CancellationTokenSource();
            SetPreparing(true);
            await _player.BeginQueueAsync(id, rate);
            var token = _cts.Token;
            var advanced = _advanced;
            _pump = Task.Run(() => PumpAsync(id, service, context, pieces, startPiece, advanced, token));
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task PumpAsync(int id, ISegmentSpeechService service, SpeechContext context, IReadOnlyList<SpeechPieceRequest> pieces,
        int startPiece, SemaphoreSlim advanced, CancellationToken token)
    {
        try
        {
            var session = await EnsureSessionAsync(service, context, token);
            for (var k = startPiece; k < pieces.Count; k++)
            {
                while (k > Volatile.Read(ref _playingPiece) + Lookahead)
                    await advanced.WaitAsync(token);

                var piece = pieces[k].IsSilence
                    ? await session.SilenceAsync(pieces[k].TrailingSilenceSeconds, token)
                    : await session.SynthesizeAsync(pieces[k].Text, pieces[k].TrailingSilenceSeconds, pieces[k].SpeakerSlot, token);
                token.ThrowIfCancellationRequested();
                await _player.EnqueueAsync(id, k, piece.FilePath);
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            // gestoppt
        }
        catch (Exception ex)
        {
            if (_sessionId == id && !token.IsCancellationRequested)
                Failed?.Invoke(ex is LlmServiceException ? ex.Message : Loc.Format(VmStrings.Media_FilePlaybackFailed, ("error", ex.Message)));
        }
    }

    private async Task<ISpeechPieceSession> EnsureSessionAsync(ISegmentSpeechService service, SpeechContext context, CancellationToken token)
    {
        var language = SpeechLanguage.Code(context.Language) ?? SpeechLanguage.Default;
        // Stimmen je Rolle gehören zur Sitzung: anderes Format (Podcast) oder andere Wahl → neue Sitzung
        var voices = $"{context.TwoSpeakers}|{context.Settings.GetOfflineVoice(language, 0)}|{context.Settings.GetOfflineVoice(language, 1)}";
        var current = _session;
        if (current != null && ReferenceEquals(_sessionService, service) && current.Language == language && _sessionVoices == voices)
            return current;

        _session = null;
        _sessionService = null;
        _sessionVoices = voices;
        if (current != null)
            await current.DisposeAsync();

        // auch bei Abbruch behalten: der nächste Start (z. B. ⏭ gleich nach ▶) nutzt dasselbe Programm
        var session = await service.OpenSessionAsync(context, token);
        _session = session;
        _sessionService = service;
        token.ThrowIfCancellationRequested();
        return session;
    }

    private void OnQueueEvent(AudioQueueEvent e)
    {
        if (e.Session == 0 || e.Session != _sessionId)
            return;

        switch (e.Kind)
        {
            case AudioQueueEventKind.Started:
                Volatile.Write(ref _playingPiece, e.Piece);
                SetPreparing(false);
                PieceStarted?.Invoke(e.Piece);
                _advanced.Release();
                break;
            case AudioQueueEventKind.Finished when e.Piece >= _pieces.Count - 1:
                _sessionId = 0;
                SetPreparing(false);
                try { _cts?.Cancel(); } catch (ObjectDisposedException) { }
                Completed?.Invoke();
                break;
            case AudioQueueEventKind.Starved when e.Piece < _pieces.Count - 1:
                SetPreparing(true);
                break;
            case AudioQueueEventKind.Blocked:
                SetPreparing(false);
                Blocked?.Invoke();
                break;
            case AudioQueueEventKind.Error:
                SetPreparing(false);
                Failed?.Invoke(VmStrings.Media_PiecePlaybackFailed);
                break;
        }
    }

    public Task PauseAsync() => _player.PauseAsync();
    public Task ResumeAsync() => _player.ResumeAsync();
    public Task SetRateAsync(double rate) => _player.SetRateAsync(rate);

    /// <summary>Beendet Wiedergabe und Erzeugung und wartet, bis das Programm beendet ist; erzeugte Stücke bleiben.</summary>
    public async Task StopAsync()
    {
        await _lock.WaitAsync();
        try
        {
            await StopCoreAsync(releaseEngine: true);
        }
        finally
        {
            _lock.Release();
        }
    }

    /// <summary>Wie <see cref="StopAsync"/>, entsorgt zusätzlich die Sitzung samt erzeugten Stücken.</summary>
    public async Task ResetAsync()
    {
        await _lock.WaitAsync();
        try
        {
            await StopCoreAsync(releaseEngine: true);
            var session = _session;
            _session = null;
            _sessionService = null;
            if (session != null)
                await session.DisposeAsync();
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task StopCoreAsync(bool releaseEngine)
    {
        var wasActive = _cts != null || _sessionId != 0;
        _sessionId = 0;
        var cts = _cts;
        _cts = null;
        cts?.Cancel();
        try { await _pump; } catch { /* Fehler meldet die Erzeugung selbst */ }
        _pump = Task.CompletedTask;
        cts?.Dispose();
        SetPreparing(false);
        if (wasActive)
        {
            try { await _player.StopAsync(); }
            catch { /* Stopp ist immer erlaubt */ }
        }
        if (releaseEngine && _session != null)
            await _session.ReleaseEngineAsync();
    }

    private void SetPreparing(bool value)
    {
        if (IsPreparing == value) return;
        IsPreparing = value;
        PreparingChanged?.Invoke();
    }

    public async ValueTask DisposeAsync()
    {
        _player.QueueEvent -= OnQueueEvent;
        await ResetAsync();
    }
}
