using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Models;
using StudyScope.Infrastructure.AI;
using StudyScope.Infrastructure.Services;
using StudyScope.ViewModels;
using StudyScope.ViewModels.Audio;
using StudyScope.Tests.Services;
using static StudyScope.Tests.ViewModels.SegmentedPlaybackTests;

namespace StudyScope.Tests.ViewModels;

/// <summary>
/// Vorlesen ohne Datei im Video-Reiter (Punkt 12-2): Stückliste mit Szenenpausen und Stille für Folien ohne Sprechtext,
/// Folienwechsel über die Meldungen der Warteschlange, Uhr steht während der Vorbereitung, aktuelles Audio wird wie bisher
/// abgespielt, veraltetes vorgelesen, Sprung zu einer Szene, Ende, „Audio erzeugen“ und Koordinator.
/// </summary>
[TestFixture]
public class VideoSegmentedPlaybackTests
{
    private const string Profile = "Testprofil";
    private string _tempDir = null!;
    private ManualTime _time = null!;

    [SetUp]
    public void SetUp()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "StudyScopeVideoSegmented_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
        _time = new ManualTime();
    }

    private readonly List<VideoViewModel> _vms = new();

    /// <summary>Beendet zuerst jede Wiedergabe (die Attrappe schreibt sonst im Hintergrund weiter, während der Ordner gelöscht wird).</summary>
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

    private static async Task Until(Func<bool> condition, string what)
    {
        var end = DateTime.UtcNow + TimeSpan.FromSeconds(5);
        while (!condition())
        {
            if (DateTime.UtcNow > end) Assert.Fail($"Zeitüberschreitung: {what}");
            await Task.Delay(5);
        }
    }

    private async Task<(VideoViewModel Vm, FakeSegmentService Service, FakeQueuePlayer Player, PlaybackCoordinator Coordinator)> CreateVmAsync(
        bool silentMiddleScene = false)
    {
        var storage = new JsonStorageService(_tempDir);
        await storage.SaveSpeechSettingsAsync(Profile, new SpeechSettings { Provider = SpeechProviderType.Piper });
        var presentationService = new PresentationService(new FakeLlmService(), _tempDir);
        await presentationService.SavePresentationAsync(Profile, VideoScriptServiceTests.SamplePresentation());
        var service = new FakeSegmentService(_tempDir);
        var player = new FakeQueuePlayer();
        var coordinator = new PlaybackCoordinator();
        var vm = new VideoViewModel(new VideoScriptService(new FakeLlmService(), _tempDir), presentationService, new FakeDocuments(), storage,
            new ITextToSpeechService[] { service }, player, coordinator, _time, (_, _) => Task.CompletedTask);
        _vms.Add(vm);
        await vm.LoadForProfileAsync(Profile);
        vm.UseNotesDirectly = true;
        await vm.GenerateAsync(Array.Empty<DocumentItem>());
        Assert.That(vm.IsError, Is.False, vm.StatusMessage);
        Assert.That(vm.SceneCount, Is.EqualTo(3));
        if (silentMiddleScene)
            Assert.That(await vm.SetNarrationAsync(1, ""), Is.True);
        return (vm, service, player, coordinator);
    }

    private static int FirstPieceOf(VideoDocument video, int scene) =>
        SegmentedPlayback.Split(video).Select((p, i) => (p, i)).First(x => x.p.SegmentIndex == scene).i;

    // ---------------- Stückliste ----------------

    [Test]
    public void Split_ScenePauses_SilentSlide_AndNoPauseAtEnd()
    {
        var video = new VideoDocument
        {
            Scenes =
            {
                new VideoScene { Narration = "Willkommen zum Video." },
                new VideoScene { Narration = "   " },
                new VideoScene { Narration = "Zum Schluss." },
            }
        };

        var pieces = SegmentedPlayback.Split(video);

        Assert.That(pieces, Is.EqualTo(new[]
        {
            new SpeechPieceRequest(0, "Willkommen zum Video.", SegmentedPlayback.PauseBetweenScenesSeconds),
            new SpeechPieceRequest(1, "", SegmentedPlayback.SilentSceneSeconds + SegmentedPlayback.PauseBetweenScenesSeconds),
            new SpeechPieceRequest(2, "Zum Schluss.", 0),
        }));
        Assert.That(pieces[1].IsSilence, Is.True);
    }

    [Test]
    public void Split_UsesSamePausesAsAssembledAudio()
    {
        Assert.That(SegmentedPlayback.PauseBetweenScenesSeconds, Is.EqualTo(VideoScriptService.PauseBetweenScenesSeconds));
        Assert.That(SegmentedPlayback.SilentSceneSeconds, Is.EqualTo(VideoScriptService.SilentSceneSeconds));
        Assert.That(SegmentedPlayback.SilentSceneSeconds + SegmentedPlayback.PauseBetweenScenesSeconds,
            Is.LessThanOrEqualTo(PiperPieceSession.MaxSilenceSeconds));
    }

    [Test]
    public void Split_LongNarration_PauseOnlyAfterLastPieceOfScene()
    {
        var longText = string.Join(" ", Enumerable.Range(1, 40).Select(i => $"Das ist Satz Nummer {i}."));
        var video = new VideoDocument { Scenes = { new VideoScene { Narration = longText }, new VideoScene { Narration = "Ende." } } };

        var first = SegmentedPlayback.Split(video).Where(p => p.SegmentIndex == 0).ToList();

        Assert.That(first, Has.Count.GreaterThan(1));
        Assert.That(first.All(p => p.Text.Length <= 280), Is.True);
        Assert.That(first.Take(first.Count - 1).All(p => p.TrailingSilenceSeconds == 0), Is.True);
        Assert.That(first[^1].TrailingSilenceSeconds, Is.EqualTo(SegmentedPlayback.PauseBetweenScenesSeconds));
    }

    // ---------------- Wiedergabe ----------------

    [Test]
    public async Task WithoutAudio_ReadsLive_SlidesFollowQueue_SilentSlideUsesSilence_EndsAndReleases()
    {
        var (vm, service, player, _) = await CreateVmAsync(silentMiddleScene: true);
        var video = vm.SelectedVideo!;

        Assert.That(vm.UsesSegmentedPlayback, Is.True);
        Assert.That(vm.UsesFilePlayback, Is.False);
        Assert.That(vm.CanPlay, Is.True, vm.PlayDisabledReason);

        await vm.PlayAsync();
        Assert.That(vm.IsPlaying, Is.True);
        Assert.That(vm.IsPreparingPiece, Is.True);
        await Until(() => player.EnqueuedCount == 1, "erstes Stück");

        player.Raise(0, AudioQueueEventKind.Started);
        Assert.That(vm.CurrentSceneIndex, Is.Zero);
        Assert.That(vm.IsPreparingPiece, Is.False);

        var silent = FirstPieceOf(video, 1);
        await Until(() => player.EnqueuedCount > silent, "Stille-Stück");
        player.Raise(silent, AudioQueueEventKind.Started);
        Assert.That(vm.CurrentSceneIndex, Is.EqualTo(1), "Folie ohne Sprechtext wird gezeigt");
        Assert.That(service.Sessions[0].Texts, Does.Contain(FakePieceSession.SilenceMarker(SegmentedPlayback.SilentSceneSeconds + SegmentedPlayback.PauseBetweenScenesSeconds)));

        var last = SegmentedPlayback.Split(video).Count - 1;
        await Until(() => player.EnqueuedCount > last, "letztes Stück");
        player.Raise(last, AudioQueueEventKind.Started);
        Assert.That(vm.CurrentSceneIndex, Is.EqualTo(2));
        player.Raise(last, AudioQueueEventKind.Finished);

        Assert.That(vm.IsPlaying, Is.False);
        Assert.That(vm.IsEnded, Is.True);
        Assert.That(vm.Progress, Is.EqualTo(1).Within(0.001));
        await Until(() => service.Sessions[0].Released >= 1, "Programm nach dem Ende beendet");
        Assert.That(service.Sessions[0].Disposed, Is.False, "erzeugte Stücke bleiben für ein erneutes ▶");
    }

    [Test]
    public async Task Clock_StandsWhilePreparing_AndRunsAfterFirstPiece()
    {
        var (vm, _, player, _) = await CreateVmAsync();
        await vm.PlayAsync();
        await Until(() => player.EnqueuedCount == 1, "erstes Stück");

        _time.Advance(2);
        vm.Tick();
        Assert.That(vm.Position, Is.Zero, "vor dem ersten Ton steht die Uhr");

        player.Raise(0, AudioQueueEventKind.Started);
        _time.Advance(1.5);
        vm.Tick();
        Assert.That(vm.Position, Is.EqualTo(1.5).Within(0.01));

        await vm.PauseAsync();
        _time.Advance(10);
        vm.Tick();
        Assert.That(vm.Position, Is.EqualTo(1.5).Within(0.01), "Pause zählt nicht");
        await vm.PlayAsync();
        Assert.That(player.Resumes, Is.EqualTo(1));
        _time.Advance(0.5);
        vm.Tick();
        Assert.That(vm.Position, Is.EqualTo(2.0).Within(0.01));
    }

    [Test]
    public async Task GoToScene_WhilePlaying_RestartsQueueAtThatScene_StaleEventsIgnored()
    {
        var (vm, service, player, _) = await CreateVmAsync();
        await vm.PlayAsync();
        await Until(() => player.EnqueuedCount == 1, "erstes Stück");
        var oldSession = player.Session;

        await vm.GoToSceneAsync(2);

        Assert.That(player.Session, Is.Not.EqualTo(oldSession));
        Assert.That(vm.CurrentSceneIndex, Is.EqualTo(2));
        var start = FirstPieceOf(vm.SelectedVideo!, 2);
        await Until(() => player.Enqueued.Any(e => e.Session == player.Session), "Stück der neuen Szene");
        Assert.That(player.Enqueued.First(e => e.Session == player.Session).Piece, Is.EqualTo(start));

        player.Raise(0, AudioQueueEventKind.Started, oldSession);
        Assert.That(vm.CurrentSceneIndex, Is.EqualTo(2), "Meldung der alten Sitzung");
        Assert.That(service.Sessions, Has.Count.EqualTo(1), "dasselbe Programm");
    }

    [Test]
    public async Task CurrentAudio_IsPlayed_ChangedNarration_ReadsLive()
    {
        var (vm, _, player, _) = await CreateVmAsync();
        await vm.GenerateAudioAsync();
        Assert.That(vm.SelectedVideo!.HasAudioFile, Is.True, vm.StatusMessage);

        Assert.That(vm.UsesFilePlayback, Is.True);
        Assert.That(vm.UsesSegmentedPlayback, Is.False);
        await vm.PlayAsync();
        Assert.That(player.FilesPlayed, Has.Count.EqualTo(1));
        Assert.That(player.EnqueuedCount, Is.Zero);
        await vm.StopAsync();

        Assert.That(await vm.SetNarrationAsync(0, "Geänderter Sprechtext für die neue Fassung."), Is.True);
        Assert.That(vm.SelectedVideo.IsAudioOutdated, Is.True);
        Assert.That(vm.UsesSegmentedPlayback, Is.True);
        Assert.That(vm.CanPlay, Is.True, vm.PlayDisabledReason);
        await vm.PlayAsync();
        await Until(() => player.EnqueuedCount == 1, "live statt veraltetem Audio");
        Assert.That(player.FilesPlayed, Has.Count.EqualTo(1));
    }

    [Test]
    public async Task GenerateAudio_StopsLiveReading_AndReleasesEngineFirst()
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
        Assert.That(vm.SelectedVideo!.HasAudioFile, Is.True, vm.StatusMessage);
        Assert.That(player.EnqueuedCount, Is.Zero);
    }

    [Test]
    public async Task Coordinator_StopAll_StopsVideo_AndDiscardsPieces()
    {
        var (vm, service, player, coordinator) = await CreateVmAsync();
        await vm.PlayAsync();
        await Until(() => player.EnqueuedCount == 1, "erstes Stück");

        await coordinator.StopAllAsync();

        Assert.That(vm.IsPlaying, Is.False);
        Assert.That(service.Sessions[0].Disposed, Is.True, "vor „Stimme entfernen“ ist das Programm beendet");
    }

    [Test]
    public async Task ProfileChange_StopsAndDiscardsPieces()
    {
        var (vm, service, player, _) = await CreateVmAsync();
        service.Hold = true;
        await vm.PlayAsync();
        await Until(() => service.Sessions.Count == 1 && service.Sessions[0].Calls == 1, "Erzeugung läuft");

        await vm.HandleProfileChangedAsync("Anderes Profil");

        Assert.That(vm.IsPlaying, Is.False);
        Assert.That(service.Sessions[0].Cancelled, Is.EqualTo(1));
        Assert.That(service.Sessions[0].Disposed, Is.True);
        Assert.That(player.EnqueuedCount, Is.Zero);
    }

    [Test]
    public async Task Error_StopsWithMessage_Blocked_Pauses()
    {
        var (vm, service, player, _) = await CreateVmAsync();
        await vm.PlayAsync();
        await Until(() => player.EnqueuedCount == 1, "erstes Stück");

        player.Raise(0, AudioQueueEventKind.Blocked);
        Assert.That(vm.IsPaused, Is.True);
        Assert.That(vm.StatusMessage, Does.Contain("Abspielen"));

        service.FailAtCall = service.Sessions[0].Calls + 1;
        service.FailOnPiece = new LlmServiceException("Testfehler der Offline-Stimme.", "Piper");
        await vm.GoToSceneAsync(1);
        await Until(() => vm.IsError, "Fehlermeldung");
        Assert.That(vm.IsPlaying, Is.False);
        Assert.That(vm.StatusMessage, Does.Contain("Testfehler"));
    }

    // ---------------- Hilfsklassen ----------------

    private sealed class FakeDocuments : IDocumentService
    {
        public Task<int> GetChunkCountAsync(string filePath) => Task.FromResult(2);
        public Task<List<string>> ExtractChunksAsync(string filePath, int maxWordsPerChunk = 250) =>
            Task.FromResult(new List<string> { "Die Zelle ist die kleinste Einheit des Lebens." });
    }

    private sealed class ManualTime : TimeProvider
    {
        public long Ticks { get; private set; } = 1_000_000;
        public override long TimestampFrequency => TimeSpan.TicksPerSecond;
        public override long GetTimestamp() => Ticks;
        public void Advance(double seconds) => Ticks += (long)(seconds * TimeSpan.TicksPerSecond);
    }
}
