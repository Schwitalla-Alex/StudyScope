using Moq;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Models;
using StudyScope.Infrastructure.Services;
using StudyScope.ViewModels;

namespace StudyScope.Tests.ViewModels;

/// <summary>Profil löschen: nichts bleibt liegen, nichts entsteht danach neu, ein gleichnamiges Profil beginnt leer.</summary>
[TestFixture]
public class ProfileDeletionTests
{
    private const string Profile = "Testprofil";
    private string _dir = null!;

    [SetUp]
    public void SetUp()
    {
        _dir = Path.Combine(Path.GetTempPath(), "StudyScope_ProfileDeletion_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_dir);
    }

    [TearDown]
    public void TearDown() => Directory.Delete(_dir, recursive: true);

    private static Mock<IDocumentService> Documents()
    {
        var docs = new Mock<IDocumentService>();
        docs.Setup(d => d.ExtractChunksAsync(It.IsAny<string>())).ReturnsAsync(new List<string> { "Textstelle" });
        return docs;
    }

    private static List<DocumentItem> Selected() => new() { new DocumentItem { FileName = "a.txt", FilePath = "a.txt", IsSelected = true } };

    private async Task<DocumentListViewModel> ListAsync(IStorageService? storage = null)
    {
        var vm = new DocumentListViewModel(storage ?? new JsonStorageService(_dir), Documents().Object) { ProfileData = new ProfileDataService(_dir) };
        await vm.InitializeAsync();
        return vm;
    }

    [Test]
    public async Task RecreatedProfile_StartsEmpty()
    {
        var quiz = new QuizService(Mock.Of<ILlmService>(), _dir);
        var list = await ListAsync();
        await list.CreateNewProfileAsync(Profile);
        await quiz.SaveLibraryAsync(Profile, new QuizLibrary { Topics = { new QuizTopic { Name = "Alt" } } });

        Assert.That(await list.DeleteProfileAsync(Profile), Is.Empty);
        Assert.That(list.CurrentProfile, Is.EqualTo("Standard"));

        await list.CreateNewProfileAsync(Profile);
        Assert.That((await quiz.LoadLibraryAsync(Profile)).Topics, Is.Empty);
    }

    [Test]
    public async Task ProfileFileLocked_NothingElseIsDeleted_ProfileStays()
    {
        var storage = new Mock<IStorageService>();
        storage.Setup(s => s.DeleteProfileAsync(Profile)).ThrowsAsync(new IOException("gesperrt"));
        var data = new Mock<IProfileDataService>(MockBehavior.Strict);
        var list = new DocumentListViewModel(storage.Object, Documents().Object) { ProfileData = data.Object };
        list.AvailableProfiles.Add(Profile);

        Assert.That(await list.DeleteProfileAsync(Profile), Has.Count.EqualTo(1));
        Assert.That(list.AvailableProfiles, Does.Contain(Profile));
    }

    [Test]
    public async Task ReleasesAreAwaitedBeforeDeleting_AFailingOneDoesNotStopIt()
    {
        var steps = new List<string>();
        var storage = new Mock<IStorageService>();
        storage.Setup(s => s.DeleteProfileAsync(Profile)).Callback(() => steps.Add("Datei")).Returns(Task.CompletedTask);
        var list = new DocumentListViewModel(storage.Object, Documents().Object)
        {
            ProfileDeleting = new Func<string, Task>[]
            {
                _ => throw new InvalidOperationException(),
                async p => { await Task.Delay(30); steps.Add("frei " + p); }
            },
            ProfileDeleted = p => steps.Add("weg " + p)
        };
        await list.DeleteProfileAsync(Profile);
        Assert.That(steps, Is.EqualTo(new[] { "frei " + Profile, "Datei", "weg " + Profile }));
    }

    [Test]
    public async Task Mindmap_RunningGeneration_IsCancelled_AndNeverSaved()
    {
        var service = new Mock<IMindmapService>();
        service.Setup(s => s.GenerateMindmapAsync(It.IsAny<IEnumerable<string>>(), It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .Returns(async (IEnumerable<string> _, string _, string? _, CancellationToken ct) => { await Task.Delay(Timeout.Infinite, ct); return new MindmapGenerationResult(); });
        var vm = new MindmapViewModel(service.Object, Documents().Object);
        var running = vm.GenerateAsync(Profile, Selected());

        await vm.ReleaseProfileAsync("Anderes Profil");
        Assert.That(vm.IsGenerating, Is.True);

        await vm.ReleaseProfileAsync(Profile);
        Assert.That(vm.IsGenerating, Is.False);
        await running;
        service.Verify(s => s.SaveMindmapAsync(It.IsAny<string>(), It.IsAny<MindmapDocument>()), Times.Never);
    }

    [Test]
    public async Task Flashcards_ResultAfterDeletion_IsDiscarded()
    {
        var pending = new TaskCompletionSource<List<Flashcard>>();
        var service = new Mock<IFlashcardService>();
        service.Setup(s => s.GenerateFlashcardsAsync(It.IsAny<IEnumerable<string>>(), It.IsAny<int>(), It.IsAny<string?>())).Returns(pending.Task);
        var vm = new FlashcardViewModel(service.Object, Documents().Object, new JsonStorageService(_dir));
        var running = vm.GenerateCardsFromDocumentsAsync(Profile, Selected());

        await vm.ReleaseProfileAsync(Profile);
        pending.SetResult(new List<Flashcard> { new() { Question = "F", Answer = "A" } });

        Assert.That((await running).Added, Is.Zero);
        service.Verify(s => s.SaveFlashcardsAsync(It.IsAny<string>(), It.IsAny<IEnumerable<Flashcard>>()), Times.Never);
    }

    [Test]
    public async Task Audio_LoadedItems_AreNotShownForNewProfileOfSameName()
    {
        var audio = new AudioScriptService(Mock.Of<ILlmService>(), _dir);
        await audio.SaveLibraryAsync(Profile, new AudioLibrary { Items = { new AudioSummary { Title = "Alt" } } });
        var vm = new AudioViewModel(audio, Documents().Object, new JsonStorageService(_dir), Array.Empty<ITextToSpeechService>(), Mock.Of<IAudioFilePlayer>());
        await vm.LoadForProfileAsync(Profile);
        Assert.That(vm.Items, Has.Exactly(1).Items);

        await vm.ReleaseProfileAsync(Profile);
        new ProfileDataService(_dir).DeleteProfileData(Profile);
        await vm.EnsureLoadedForProfileAsync(Profile);
        Assert.That(vm.Items, Is.Empty);
    }

    [Test]
    public async Task Chat_HistoryOfDeletedProfile_IsForgotten()
    {
        var list = await ListAsync();
        await list.CreateNewProfileAsync(Profile);
        var chat = new ChatViewModel(Mock.Of<ILlmService>(), Documents().Object, list);
        list.ProfileDeleting = new Func<string, Task>[] { chat.ReleaseProfileAsync };
        list.ProfileDeleted = chat.ForgetProfile;
        chat.Messages.Add(new ChatMessage { Role = MessageRole.User, Content = "Alte Frage" });

        await list.DeleteProfileAsync(Profile);
        await list.CreateNewProfileAsync(Profile);

        Assert.That(chat.Messages.Any(m => m.Content == "Alte Frage"), Is.False);
    }
}
