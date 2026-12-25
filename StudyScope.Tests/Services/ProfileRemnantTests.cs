using Moq;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Models;
using StudyScope.Infrastructure.Services;
using StudyScope.ViewModels;

namespace StudyScope.Tests.Services;

/// <summary>Reste früherer Profile: genau erkannt, nie still gelöscht, nichts Fremdes angefasst.</summary>
[TestFixture]
public class ProfileRemnantTests
{
    private string _dir = null!;
    private ProfileDataService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _dir = Path.Combine(Path.GetTempPath(), "StudyScope_Remnants_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_dir);
        _service = new ProfileDataService(_dir);
    }

    [TearDown]
    public void TearDown() => Directory.Delete(_dir, recursive: true);

    private string Write(string text, params string[] parts)
    {
        var path = Path.Combine(new[] { _dir }.Concat(parts).ToArray());
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text);
        return path;
    }

    private void Profile(string name) => Write("{}", "Profiles", name + ".json");

    private async Task<DocumentListViewModel> ListAsync()
    {
        var docs = new Mock<IDocumentService>();
        docs.Setup(d => d.GetChunkCountAsync(It.IsAny<string>())).ReturnsAsync(3);
        var vm = new DocumentListViewModel(new JsonStorageService(_dir), docs.Object) { ProfileData = _service };
        await vm.InitializeAsync();
        return vm;
    }

    [Test]
    public void Find_ListsOnlyNamesWithoutProfile_WithAreasAndSize()
    {
        Profile("Standard");
        Profile("Bio");
        foreach (var folder in ProfileDataService.Folders)
        {
            Write("x", folder, "Bio.json");
            Write("x", folder, "Standard.json");
        }
        Write("12345", "Flashcards", "Alt.json");
        Write("123", "Audio", "Alt", "ton.wav");
        Write("fremd", "Audio", "Alt", "notiz.docx");
        Write("fremd", "Reports", "Alt", "bild.png");

        var found = _service.FindRemnants();

        Assert.That(found, Has.Count.EqualTo(1));
        Assert.Multiple(() =>
        {
            Assert.That(found[0].Name, Is.EqualTo("Alt"));
            Assert.That(found[0].Areas, Is.EqualTo(new[] { "Flashcards", "Audio" }));
            Assert.That(found[0].SizeBytes, Is.EqualTo(8));
            Assert.That(_service.FindRemnant("Alt"), Is.Not.Null);
            Assert.That(_service.FindRemnant("Bio"), Is.Null);
            Assert.That(_service.FindRemnant("Standard"), Is.Null);
        });
    }

    [Test]
    public void Find_WithoutProfilesFolder_ReportsNothing()
    {
        Write("x", "Flashcards", "Alt.json");
        Assert.That(_service.FindRemnants(), Is.Empty);
        Assert.That(_service.DeleteRemnant("Alt"), Is.Empty);
        Assert.That(File.Exists(Path.Combine(_dir, "Flashcards", "Alt.json")), Is.True);

        // Vorhanden, aber leer: nur „Standard“ ohne gespeicherte Datei – Reste werden angezeigt
        Directory.CreateDirectory(Path.Combine(_dir, "Profiles"));
        Assert.That(_service.FindRemnants().Select(r => r.Name), Is.EqualTo(new[] { "Alt" }));
    }

    [Test]
    [Platform("Win")]
    public void Find_IgnoresCase_OnWindows()
    {
        Profile("bio");
        Write("x", "Flashcards", "BIO.json");
        Assert.That(_service.FindRemnants(), Is.Empty);
    }

    [Test]
    public void Delete_RemovesOwnFiles_KeepsForeignFilesAndSimilarNames()
    {
        Profile("Standard");
        var own = new[] { Write("x", "Quizzes", "Alt.json"), Write("x", "Videos", "Alt", "v1", "szene_1.wav"), Write("x", "Flashcards", "Alt.json.tmp") };
        var keep = new[] { Write("x", "Videos", "Alt", "notiz.docx"), Write("x", "Quizzes", "Alt 2.json") };

        Assert.That(_service.DeleteRemnant("Alt"), Is.Empty);

        Assert.That(own.Where(File.Exists), Is.Empty);
        Assert.That(keep.All(File.Exists), Is.True);
        Assert.That(Directory.Exists(Path.Combine(_dir, "Videos", "Alt", "v1")), Is.False);
        Assert.That(_service.FindRemnants().Select(r => r.Name), Is.EqualTo(new[] { "Alt 2" }));
    }

    [TestCase("Alt")]
    [TestCase("Standard")]
    [TestCase("..\\Alt")]
    [TestCase("../Alt")]
    [TestCase("")]
    public void Delete_DoesNothing_ForExistingOrInvalidNames(string name)
    {
        Profile("Standard");
        Profile("Alt"); // inzwischen (wieder) angelegt
        var files = new[] { Write("x", "Flashcards", "Alt.json"), Write("x", "Flashcards", "Standard.json"), Write("x", "Alt.json") };

        Assert.That(_service.DeleteRemnant(name), Is.Empty);
        Assert.That(files.All(File.Exists), Is.True);
    }

    [Test]
    public void ChatAnswers_UsedByAnotherProfile_Stay()
    {
        var used = Write("a", "ChatAnswers", "Alt", "benutzt.txt");
        var free = Write("a", "ChatAnswers", "Alt", "frei.txt");
        Write(System.Text.Json.JsonSerializer.Serialize(new UserProfile { Name = "Bio", Documents = { new DocumentItem { FilePath = used } } }), "Profiles", "Bio.json");

        Assert.That(_service.FindRemnants().Single().SharedFiles, Is.EqualTo(1));
        _service.DeleteRemnant("Alt");

        Assert.That(File.Exists(used), Is.True);
        Assert.That(File.Exists(free), Is.False);
        Assert.That(_service.FindRemnants(), Is.Empty, "Nur noch benutzte Dateien sind kein Rest");
    }

    [Test]
    public void ChatAnswers_WithUnreadableProfile_AllStay()
    {
        Write("{ kaputt", "Profiles", "Bio.json");
        var answer = Write("a", "ChatAnswers", "Alt", "antwort.txt");
        _service.DeleteRemnant("Alt");
        Assert.That(File.Exists(answer), Is.True);
    }

    [Test]
    public void LockedFile_IsReported()
    {
        if (!OperatingSystem.IsWindows()) Assert.Ignore("Nur Windows sperrt geöffnete Dateien gegen Löschen.");
        Profile("Standard");
        var file = Write("x", "Audio", "Alt", "ton.wav");
        using (File.Open(file, FileMode.Open, FileAccess.Read, FileShare.Read))
            Assert.That(_service.DeleteRemnant("Alt"), Is.EqualTo(new[] { file }));
    }

    [Test]
    [Platform("Linux")]
    public void Links_AreNeverFollowed()
    {
        Profile("Standard");
        var outside = Write("x", "aussen", "ton.wav");
        Directory.CreateDirectory(Path.Combine(_dir, "Audio"));
        Directory.CreateSymbolicLink(Path.Combine(_dir, "Audio", "Alt"), Path.Combine(_dir, "aussen"));
        Assert.That(_service.FindRemnants(), Is.Empty);
        _service.DeleteRemnant("Alt");
        Assert.That(File.Exists(outside), Is.True);
    }

    [Test]
    public async Task Restore_CreatesProfileWithAnswers_WithoutSwitching()
    {
        var list = await ListAsync();
        await list.CreateNewProfileAsync("Bio");
        Write("k", "Flashcards", "Alt.json");
        var answer = Write("a", "ChatAnswers", "Alt", "antwort.txt");
        var vm = new CleanupViewModel(list);
        await vm.LoadAsync();
        Assert.That(vm.Items.Select(i => i.Name), Is.EqualTo(new[] { "Alt" }));
        Assert.That(vm.CanRestore(vm.Items[0]), Is.True);

        await vm.RestoreAsync(vm.Items[0]);

        Assert.That(vm.Items, Is.Empty);
        Assert.That(vm.StatusMessage, Does.Contain("Alt"));
        Assert.That(list.CurrentProfile, Is.EqualTo("Bio"));
        Assert.That(list.AvailableProfiles, Does.Contain("Alt"));
        var document = (await new JsonStorageService(_dir).LoadDocumentsAsync("Alt")).Single();
        Assert.That(document.FilePath, Is.EqualTo(answer));
        Assert.That(document.IsChatAnswer && !document.IsSelected, Is.True);
        Assert.That(File.ReadAllText(Path.Combine(_dir, "Flashcards", "Alt.json")), Is.EqualTo("k"));
    }

    [Test]
    public async Task DeleteAll_ReportsLeftovers_AndKeepsOpenProfile()
    {
        var list = await ListAsync();
        await list.CreateNewProfileAsync("Bio");
        var open = Write("x", "Flashcards", "Bio.json");
        File.Delete(Path.Combine(_dir, "Profiles", "Bio.json")); // Profildatei fehlt, Profil ist aber geöffnet
        Write("x", "Flashcards", "Alt.json");
        Write("x", "Quizzes", "Neu.json");
        var vm = new CleanupViewModel(list);
        await vm.LoadAsync();
        Assert.That(vm.Items.Select(i => i.Name), Is.EqualTo(new[] { "Alt", "Neu" }));

        await vm.DeleteAllAsync();

        Assert.That(vm.Items, Is.Empty);
        Assert.That(vm.Undeleted, Is.Empty);
        Assert.That(vm.StatusMessage, Is.Not.Empty);
        Assert.That(File.Exists(open), Is.True);
    }

    [TestCase(true, 1)]
    [TestCase(false, 0)]
    public async Task NewProfile_WithRemnants_AsksFirst_ThenAdoptsOrStartsEmpty(bool adopt, int documents)
    {
        var list = await ListAsync();
        var cards = Write("k", "Flashcards", "Alt.json");
        Write("a", "ChatAnswers", "Alt", "antwort.txt");
        Assert.That(await list.FindRemnantAsync(" Alt "), Is.Not.Null);
        Assert.That(await list.FindRemnantAsync("Neu"), Is.Null);

        if (!adopt) await list.DeleteRemnantAsync("Alt");
        Assert.That(await list.CreateNewProfileAsync("Alt", adopt), Is.True);

        Assert.That(File.Exists(cards), Is.EqualTo(adopt));
        Assert.That(list.Documents, Has.Count.EqualTo(documents));
    }

    [Test]
    public void EveryArea_HasAName()
    {
        foreach (var folder in ProfileDataService.Folders)
            Assert.That(CleanupViewModel.AreaName(folder), Is.Not.EqualTo(folder).Or.EqualTo("Audio"));
    }
}
