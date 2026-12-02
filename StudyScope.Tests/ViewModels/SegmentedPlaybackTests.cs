using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Localization;
using StudyScope.Core.Models;
using StudyScope.Infrastructure.AI;
using StudyScope.Infrastructure.Services;
using StudyScope.ViewModels;
using StudyScope.ViewModels.Audio;

namespace StudyScope.Tests.ViewModels;

/// <summary>
/// Vorlesen ohne Datei mit der Offline-Stimme (Punkt 12-1): Stückliste, Vorlauf von höchstens einem Stück, Stopp und
/// Profilwechsel während der Erzeugung, Meldungen älterer Sitzungen, Fehler, verweigertes Abspielen, und im
/// AudioViewModel die Regel „aktuelle Datei abspielen, sonst live“, „Audiodatei erzeugen“ beendet das Vorlesen sowie
/// der Koordinator (alle Wiedergaben beenden, bevor Stimme oder Programm entfernt werden).
/// </summary>
[TestFixture]
public class SegmentedPlaybackTests
{
    private const string Profile = "Testprofil";
    private string _tempDir = null!;

    [SetUp]
    public void SetUp()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "StudyScopeSegmented_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
    }

    private readonly List<AudioViewModel> _vms = new();

    /// <summary>
    /// Beendet zuerst jede Wiedergabe der Tests (sonst schreibt die Attrappe im Hintergrund noch Stücke, während der
    /// Ordner gelöscht wird – „Directory not empty“ unter Linux).
    /// </summary>
    [TearDown]
    public async Task TearDown()
    {
        foreach (var vm in _vms)
        {
            try { await vm.StopAsync(); }
            catch { /* Aufräumen */ }
        }
        _vms.Clear();
        if (Directory.Exists(_tempDir))
            Directory.Delete(_tempDir, recursive: true);
    }

    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(5);

    private static async Task Until(Func<bool> condition, string what)
    {
        var end = DateTime.UtcNow + Wait;
        while (!condition())
        {
            if (DateTime.UtcNow > end) Assert.Fail($"Zeitüberschreitung: {what}");
            await Task.Delay(5);
        }
    }

    // ---------------- Hilfsklassen ----------------

    /// <summary>Offline-Stimme als Attrappe: Sitzungen mit steuerbarer Erzeugung; schreibt auf Wunsch auch eine Audiodatei.</summary>
    internal sealed class FakeSegmentService(string dir) : ISegmentSpeechService, IAudioFileSpeechService
    {
        public List<FakePieceSession> Sessions { get; } = new();
        public bool Hold { get; set; }
        public Exception? FailOnPiece { get; set; }
        public int FailAtCall { get; set; } = -1;

        public SpeechProviderType Provider => SpeechProviderType.Piper;
        public string DisplayName => "Offline-Stimme (Test)";
        public bool SupportsLivePlayback => false;
        public bool SupportsFileExport => true;

        public Task<SpeechAvailability> GetAvailabilityAsync(SpeechContext context, CancellationToken cancellationToken = default) =>
            Task.FromResult(SpeechAvailability.Ready("Bereit."));

        public Task<IReadOnlyList<SpeechVoice>> GetVoicesAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<SpeechVoice>>(Array.Empty<SpeechVoice>());

        public Task<ISpeechPieceSession> OpenSessionAsync(SpeechContext context, CancellationToken cancellationToken = default)
        {
            var session = new FakePieceSession(this, dir, SpeechLanguage.Code(context.Language) ?? "de");
            Sessions.Add(session);
            return Task.FromResult<ISpeechPieceSession>(session);
        }

        public async Task<AudioFileResult> SynthesizeToFileAsync(AudioSummary summary, SpeechContext context, string filePath,
            IProgress<SpeechSynthesisProgress>? progress = null, CancellationToken cancellationToken = default)
        {
            await File.WriteAllBytesAsync(filePath, new byte[100], cancellationToken);
            return new AudioFileResult(summary.Segments.Count * 2.0, summary.Segments.Select((_, i) => i * 2.0).ToList(), "Piper (Test)");
        }

        public Task<string> TestConnectionAsync(SpeechContext context, CancellationToken cancellationToken = default) => Task.FromResult("✓");
    }

    internal sealed class FakePieceSession(FakeSegmentService owner, string dir, string language) : ISpeechPieceSession
    {
        private readonly object _sync = new();
        private TaskCompletionSource _release = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly List<string> _texts = new();
        /// <summary>Kopie der bisher erzeugten Texte; die Erzeugung läuft im Hintergrund weiter,
        /// daher nie die Liste selbst herausgeben (sonst „Collection was modified“ beim Prüfen).</summary>
        public IReadOnlyList<string> Texts { get { lock (_sync) return _texts.ToArray(); } }
        public int Calls;
        public int Cancelled;
        public int Released;
        public bool Disposed;
        public string Language { get; } = language;

        /// <summary>Gibt eine angehaltene Erzeugung frei.</summary>
        public void Continue()
        {
            lock (_sync)
            {
                _release.TrySetResult();
                _release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            }
        }

        public async Task<SpeechPiece> SynthesizeAsync(string text, double trailingSilenceSeconds, CancellationToken cancellationToken = default)
        {
            var call = Interlocked.Increment(ref Calls);
            lock (_sync) _texts.Add(text);
            if (owner.Hold)
            {
                Task wait;
                lock (_sync) wait = _release.Task;
                try { await wait.WaitAsync(cancellationToken); }
                catch (OperationCanceledException) { Interlocked.Increment(ref Cancelled); throw; }
            }
            if (call == owner.FailAtCall && owner.FailOnPiece != null)
                throw owner.FailOnPiece;
            var path = Path.Combine(dir, $"piece_{Guid.NewGuid():N}.wav");
            await File.WriteAllBytesAsync(path, new byte[10], CancellationToken.None);
            return new SpeechPiece(path, 1);
        }

        public async Task<SpeechPiece> SilenceAsync(double seconds, CancellationToken cancellationToken = default)
        {
            lock (_sync) _texts.Add(SilenceMarker(seconds));
            var path = Path.Combine(dir, $"silence_{Guid.NewGuid():N}.wav");
            await File.WriteAllBytesAsync(path, new byte[10], CancellationToken.None);
            return new SpeechPiece(path, seconds);
        }

        public static string SilenceMarker(double seconds) => $"<stille {seconds.ToString(System.Globalization.CultureInfo.InvariantCulture)}>";

        public Task ReleaseEngineAsync() { Interlocked.Increment(ref Released); return Task.CompletedTask; }
        public ValueTask DisposeAsync() { Disposed = true; return ValueTask.CompletedTask; }
    }

    internal sealed class FakeQueuePlayer : IAudioFilePlayer, IAudioQueuePlayer
    {
        private readonly object _sync = new();
        public List<(int Session, int Piece, string Path)> Enqueued { get; } = new();
        public List<string> FilesPlayed { get; } = new();
        public int Session { get; private set; }
        public int Stops;
        public int Pauses;
        public int Resumes;
        public double Rate { get; private set; } = 1;
        public bool IsReady { get; set; } = true;
        public event Action<double, bool>? PositionChanged { add { } remove { } }
        public event Action<AudioQueueEvent>? QueueEvent;

        public int EnqueuedCount { get { lock (_sync) return Enqueued.Count; } }

        public Task PlayAsync(string filePath, double startSeconds, double rate) { FilesPlayed.Add(filePath); return Task.CompletedTask; }
        public Task BeginQueueAsync(int session, double rate) { Session = session; Rate = rate; return Task.CompletedTask; }
        public Task EnqueueAsync(int session, int piece, string filePath)
        {
            lock (_sync) Enqueued.Add((session, piece, filePath));
            return Task.CompletedTask;
        }
        public Task PauseAsync() { Pauses++; return Task.CompletedTask; }
        public Task ResumeAsync() { Resumes++; return Task.CompletedTask; }
        public Task StopAsync() { Interlocked.Increment(ref Stops); return Task.CompletedTask; }
        public Task SetRateAsync(double rate) { Rate = rate; return Task.CompletedTask; }

        public void Raise(int piece, AudioQueueEventKind kind, int? session = null) =>
            QueueEvent?.Invoke(new AudioQueueEvent(session ?? Session, piece, kind));
    }

    private static SpeechContext Context() => new(new SpeechSettings { Provider = SpeechProviderType.Piper }, null, "de");

    private static IReadOnlyList<SpeechPieceRequest> Pieces(int count) =>
        Enumerable.Range(0, count).Select(i => new SpeechPieceRequest(i, $"Satz {i + 1}.", 0.35)).ToList();

    // ---------------- Stückliste ----------------

    [Test]
    public void Split_PausesLikeAudioFile_SkipsEmptySegments_AndSplitsLongText()
    {
        var longText = string.Join(" ", Enumerable.Range(1, 60).Select(i => $"Das ist Satz Nummer {i}."));
        var pieces = SegmentedPlayback.Split(new List<(string, int)>
        {
            ("Hallo zusammen.", 0),
            ("   ", 0),
            ("Willkommen.", 0),
            (longText, 1),
            ("Danke.", 0),
        });

        Assert.That(pieces[0], Is.EqualTo(new SpeechPieceRequest(0, "Hallo zusammen.", SegmentedPlayback.PauseBetweenSegmentsSeconds)));
        Assert.That(pieces[1], Is.EqualTo(new SpeechPieceRequest(2, "Willkommen.", SegmentedPlayback.PauseOnSpeakerChangeSeconds)));
        var longPieces = pieces.Where(p => p.SegmentIndex == 3).ToList();
        Assert.That(longPieces, Has.Count.GreaterThan(1));
        Assert.That(longPieces.All(p => p.Text.Length <= 280), Is.True);
        Assert.That(longPieces.Take(longPieces.Count - 1).All(p => p.TrailingSilenceSeconds == 0), Is.True);
        Assert.That(longPieces[^1].TrailingSilenceSeconds, Is.EqualTo(SegmentedPlayback.PauseOnSpeakerChangeSeconds));
        Assert.That(pieces[^1], Is.EqualTo(new SpeechPieceRequest(4, "Danke.", 0)));
    }

    // ---------------- Ablauf ----------------

    [Test]
    public async Task Lookahead_IsAtMostOnePiece_AndOrderIsKept()
    {
        var service = new FakeSegmentService(_tempDir);
        var player = new FakeQueuePlayer();
        await using var playback = new SegmentedPlayback(player);
        var started = new List<int>();
        playback.PieceStarted += started.Add;

        await playback.StartAsync(service, Context(), Pieces(4), 0, 1.25);
        await Until(() => player.EnqueuedCount == 1, "erstes Stück");
        await Task.Delay(50);
        Assert.That(player.EnqueuedCount, Is.EqualTo(1), "vor dem Start des ersten Stücks kein zweites");
        Assert.That(player.Rate, Is.EqualTo(1.25));

        player.Raise(0, AudioQueueEventKind.Started);
        await Until(() => player.EnqueuedCount == 2, "zweites Stück");
        await Task.Delay(50);
        Assert.That(player.EnqueuedCount, Is.EqualTo(2), "höchstens ein Stück im Voraus");

        player.Raise(1, AudioQueueEventKind.Started);
        player.Raise(2, AudioQueueEventKind.Started);
        await Until(() => player.EnqueuedCount == 4, "alle Stücke");

        Assert.That(player.Enqueued.Select(e => e.Piece), Is.EqualTo(new[] { 0, 1, 2, 3 }));
        Assert.That(player.Enqueued.Select(e => e.Session).Distinct(), Is.EqualTo(new[] { playback.SessionId }));
        Assert.That(service.Sessions[0].Texts, Is.EqualTo(new[] { "Satz 1.", "Satz 2.", "Satz 3.", "Satz 4." }));
        Assert.That(started, Is.EqualTo(new[] { 0, 1, 2 }));
    }

    [Test]
    public async Task Stop_DuringSynthesis_CancelsAndReleasesEngine_NothingEnqueuedLater()
    {
        var service = new FakeSegmentService(_tempDir) { Hold = true };
        var player = new FakeQueuePlayer();
        await using var playback = new SegmentedPlayback(player);

        await playback.StartAsync(service, Context(), Pieces(3), 0, 1);
        await Until(() => service.Sessions.Count == 1 && service.Sessions[0].Calls == 1, "Erzeugung läuft");

        await playback.StopAsync();

        var session = service.Sessions[0];
        Assert.That(session.Cancelled, Is.EqualTo(1));
        Assert.That(session.Released, Is.EqualTo(1), "Programm beendet, bevor StopAsync zurückkehrt");
        Assert.That(session.Disposed, Is.False, "erzeugte Stücke bleiben bis zum Zurücksetzen");
        Assert.That(player.Stops, Is.EqualTo(1));
        Assert.That(playback.SessionId, Is.Zero);
        session.Continue();
        await Task.Delay(50);
        Assert.That(player.EnqueuedCount, Is.Zero);
    }

    [Test]
    public async Task Restart_ReusesSession_OldEventsAreIgnored()
    {
        var service = new FakeSegmentService(_tempDir);
        var player = new FakeQueuePlayer();
        await using var playback = new SegmentedPlayback(player);
        var started = new List<int>();
        playback.PieceStarted += started.Add;

        await playback.StartAsync(service, Context(), Pieces(3), 0, 1);
        var first = playback.SessionId;
        await playback.StartAsync(service, Context(), Pieces(3), 2, 1);

        Assert.That(playback.SessionId, Is.Not.EqualTo(first));
        player.Raise(0, AudioQueueEventKind.Started, first);
        player.Raise(0, AudioQueueEventKind.Finished, first);
        Assert.That(started, Is.Empty, "Meldungen der alten Sitzung");
        Assert.That(service.Sessions, Has.Count.EqualTo(1), "ein Programm für beide Starts");
        await Until(() => player.Enqueued.Any(e => e.Session == playback.SessionId && e.Piece == 2), "Start bei Stück 3");
    }

    [Test]
    public async Task Reset_DisposesSession_NextStartOpensNewOne()
    {
        var service = new FakeSegmentService(_tempDir);
        var player = new FakeQueuePlayer();
        await using var playback = new SegmentedPlayback(player);

        await playback.StartAsync(service, Context(), Pieces(2), 0, 1);
        await Until(() => player.EnqueuedCount == 1, "erstes Stück");
        await playback.ResetAsync();
        Assert.That(service.Sessions[0].Disposed, Is.True);

        await playback.StartAsync(service, Context(), Pieces(2), 0, 1);
        await Until(() => service.Sessions.Count == 2, "neue Sitzung");
    }

    [Test]
    public async Task LastPieceFinished_Completes_StarvedShowsPreparing()
    {
        var service = new FakeSegmentService(_tempDir);
        var player = new FakeQueuePlayer();
        await using var playback = new SegmentedPlayback(player);
        var completed = 0;
        playback.Completed += () => completed++;

        await playback.StartAsync(service, Context(), Pieces(2), 0, 1);
        Assert.That(playback.IsPreparing, Is.True, "vor dem ersten Ton");
        player.Raise(0, AudioQueueEventKind.Started);
        Assert.That(playback.IsPreparing, Is.False);
        player.Raise(0, AudioQueueEventKind.Finished);
        player.Raise(0, AudioQueueEventKind.Starved);
        Assert.That(playback.IsPreparing, Is.True, "nächstes Stück noch nicht fertig");
        player.Raise(1, AudioQueueEventKind.Started);
        player.Raise(1, AudioQueueEventKind.Finished);

        Assert.That(completed, Is.EqualTo(1));
        Assert.That(playback.IsPreparing, Is.False);
        Assert.That(playback.SessionId, Is.Zero);
    }

    [Test]
    public async Task SynthesisError_IsReported()
    {
        var service = new FakeSegmentService(_tempDir) { FailAtCall = 1, FailOnPiece = new LlmServiceException("Die Offline-Stimme wurde beendet (Test).", "Piper") };
        var player = new FakeQueuePlayer();
        await using var playback = new SegmentedPlayback(player);
        string? failed = null;
        playback.Failed += m => failed = m;

        await playback.StartAsync(service, Context(), Pieces(2), 0, 1);
        await Until(() => failed != null, "Fehlermeldung");

        Assert.That(failed, Is.EqualTo("Die Offline-Stimme wurde beendet (Test)."));
    }

    // ---------------- AudioViewModel ----------------

    internal sealed class FakeDocuments : IDocumentService
    {
        public Task<int> GetChunkCountAsync(string filePath) => Task.FromResult(2);
        public Task<List<string>> ExtractChunksAsync(string filePath, int maxWordsPerChunk = 250) =>
            Task.FromResult(new List<string> { "Die Zelle ist die kleinste Einheit des Lebens.", "Mitochondrien erzeugen Energie." });
    }

    private async Task<(AudioViewModel Vm, FakeSegmentService Service, FakeQueuePlayer Player, PlaybackCoordinator Coordinator)> CreateVmAsync()
    {
        var storage = new JsonStorageService(_tempDir);
        await storage.SaveSpeechSettingsAsync(Profile, new SpeechSettings { Provider = SpeechProviderType.Piper });
        var service = new FakeSegmentService(_tempDir);
        var player = new FakeQueuePlayer();
        var coordinator = new PlaybackCoordinator();
        var vm = new AudioViewModel(new AudioScriptService(new FakeLlmService(), _tempDir), new FakeDocuments(), storage,
            new ITextToSpeechService[] { service }, player, coordinator);
        _vms.Add(vm);
        await vm.LoadForProfileAsync(Profile);
        vm.Format = AudioScriptFormat.Podcast;
        await vm.GenerateAsync(new[] { new DocumentItem { FileName = "skript.txt", FilePath = "skript.txt", IsSelected = true } });
        Assert.That(vm.IsError, Is.False, vm.StatusMessage);
        Assert.That(vm.SegmentCount, Is.GreaterThan(1));
        return (vm, service, player, coordinator);
    }

    [Test]
    public async Task Vm_WithoutFile_ReadsLive_AndHighlightsSegment()
    {
        var (vm, service, player, _) = await CreateVmAsync();

        Assert.That(vm.UsesSegmentedPlayback, Is.True);
        Assert.That(vm.UsesFilePlayback, Is.False);
        Assert.That(vm.CanPlay, Is.True, vm.PlayDisabledReason);

        await vm.PlayAsync();
        Assert.That(vm.IsPlaying, Is.True);
        Assert.That(vm.IsPreparingPiece, Is.True);
        await Until(() => player.EnqueuedCount == 1, "erstes Stück");

        var pieces = SegmentedPlayback.Split(vm.SelectedSummary!);
        var firstOfSecond = pieces.Select((p, i) => (p, i)).First(x => x.p.SegmentIndex == 1).i;
        player.Raise(firstOfSecond, AudioQueueEventKind.Started);
        Assert.That(vm.CurrentSegmentIndex, Is.EqualTo(1));
        Assert.That(vm.IsPreparingPiece, Is.False);

        await vm.PauseAsync();
        Assert.That(player.Pauses, Is.EqualTo(1));
        await vm.PlayAsync();
        Assert.That(player.Resumes, Is.EqualTo(1));
        Assert.That(service.Sessions, Has.Count.EqualTo(1));
    }

    [Test]
    public async Task Vm_CurrentFile_IsPlayed_OutdatedFile_ReadsLive()
    {
        var (vm, _, player, _) = await CreateVmAsync();
        await vm.GenerateAudioAsync();
        Assert.That(vm.SelectedSummary!.HasAudioFile, Is.True, vm.StatusMessage);

        Assert.That(vm.UsesFilePlayback, Is.True);
        Assert.That(vm.UsesSegmentedPlayback, Is.False);
        await vm.PlayAsync();
        Assert.That(player.FilesPlayed, Has.Count.EqualTo(1));
        Assert.That(player.EnqueuedCount, Is.Zero);
        await vm.StopAsync();

        Assert.That(await vm.SetSegmentTextAsync(0, "Geänderter Text für die neue Fassung."), Is.True);
        Assert.That(vm.SelectedSummary.IsAudioOutdated, Is.True);
        Assert.That(vm.UsesFilePlayback, Is.False);
        Assert.That(vm.UsesSegmentedPlayback, Is.True);
        await vm.PlayAsync();
        await Until(() => player.EnqueuedCount == 1, "live statt veralteter Datei");
        Assert.That(player.FilesPlayed, Has.Count.EqualTo(1));
    }

    [Test]
    public async Task Vm_GenerateAudio_StopsLiveReading_AndReleasesEngineFirst()
    {
        var (vm, service, player, _) = await CreateVmAsync();
        service.Hold = true;
        await vm.PlayAsync();
        await Until(() => service.Sessions.Count == 1 && service.Sessions[0].Calls == 1, "Erzeugung läuft");

        await vm.GenerateAudioAsync();

        var session = service.Sessions[0];
        Assert.That(session.Cancelled, Is.EqualTo(1));
        Assert.That(session.Released, Is.GreaterThanOrEqualTo(1));
        Assert.That(vm.IsPlaying, Is.False);
        Assert.That(vm.SelectedSummary!.HasAudioFile, Is.True, vm.StatusMessage);
        Assert.That(player.EnqueuedCount, Is.Zero);
    }

    [Test]
    public async Task Vm_ProfileChange_DuringSynthesis_StopsAndDiscardsPieces()
    {
        var (vm, service, player, _) = await CreateVmAsync();
        service.Hold = true;
        await vm.PlayAsync();
        await Until(() => service.Sessions.Count == 1 && service.Sessions[0].Calls == 1, "Erzeugung läuft");

        await vm.HandleProfileChangedAsync("Anderes Profil");

        var session = service.Sessions[0];
        Assert.That(session.Cancelled, Is.EqualTo(1));
        Assert.That(session.Disposed, Is.True, "Stücke des alten Profils werden verworfen");
        Assert.That(vm.IsPlaying, Is.False);
        session.Continue();
        await Task.Delay(50);
        Assert.That(player.EnqueuedCount, Is.Zero);
    }

    [Test]
    public async Task Vm_Coordinator_StopAll_ReleasesOfflineVoice()
    {
        var (vm, service, player, coordinator) = await CreateVmAsync();
        var videoStopped = 0;
        coordinator.Register(PlaybackCoordinator.VideoParticipant, () => true, () => { videoStopped++; return Task.CompletedTask; });
        await vm.PlayAsync();
        Assert.That(videoStopped, Is.EqualTo(1), "Audio beendet ein laufendes Video");
        await Until(() => player.EnqueuedCount == 1, "erstes Stück");

        await coordinator.StopAllAsync();

        Assert.That(vm.IsPlaying, Is.False);
        Assert.That(service.Sessions[0].Disposed, Is.True, "kein Programm hält Stimme oder Programmdateien offen");
        Assert.That(videoStopped, Is.EqualTo(2));
    }

    [Test]
    public async Task Vm_Blocked_PausesWithHint_PieceError_StopsWithMessage()
    {
        var (vm, _, player, _) = await CreateVmAsync();
        await vm.PlayAsync();
        await Until(() => player.EnqueuedCount == 1, "erstes Stück");

        player.Raise(0, AudioQueueEventKind.Blocked);
        Assert.That(vm.IsPlaying && vm.IsPaused, Is.True);
        Assert.That(vm.StatusMessage, Does.Contain("Klicken Sie auf ▶"));

        await vm.PlayAsync();
        Assert.That(player.Resumes, Is.EqualTo(1));

        player.Raise(0, AudioQueueEventKind.Error);
        await Until(() => vm.IsError, "Fehlermeldung");
        Assert.That(vm.IsPlaying, Is.False);
        Assert.That(vm.StatusMessage, Does.Contain("Stück ließ sich nicht abspielen"));
    }

    [Test]
    public async Task Vm_NextSegment_WhilePlaying_RestartsAtThatSegment()
    {
        var (vm, service, player, _) = await CreateVmAsync();
        await vm.PlayAsync();
        await Until(() => player.EnqueuedCount == 1, "erstes Stück");

        await vm.NextAsync();

        Assert.That(vm.CurrentSegmentIndex, Is.EqualTo(1));
        await Until(() => player.Enqueued.Any(e => e.Session == player.Session), "neue Sitzung");
        var pieces = SegmentedPlayback.Split(vm.SelectedSummary!);
        Assert.That(pieces[player.Enqueued.Last().Piece].SegmentIndex, Is.EqualTo(1));
        Assert.That(service.Sessions, Has.Count.EqualTo(1), "Programm läuft weiter");
    }
}
