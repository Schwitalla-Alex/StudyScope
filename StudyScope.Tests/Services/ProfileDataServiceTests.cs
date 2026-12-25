using System.Text.RegularExpressions;
using StudyScope.Infrastructure.Services;

namespace StudyScope.Tests.Services;

/// <summary>Löschen eines Profils entfernt genau seine Dateien – nichts von ähnlich heißenden Profilen, nichts außerhalb.</summary>
[TestFixture]
public class ProfileDataServiceTests
{
    private string _dir = null!;
    private ProfileDataService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _dir = Path.Combine(Path.GetTempPath(), "StudyScope_ProfileData_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_dir);
        _service = new ProfileDataService(_dir);
    }

    [TearDown]
    public void TearDown() => Directory.Delete(_dir, recursive: true);

    private string Write(params string[] parts)
    {
        var path = Path.Combine(new[] { _dir }.Concat(parts).ToArray());
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, "x");
        return path;
    }

    private string[] Remaining() => Directory.GetFiles(_dir, "*", SearchOption.AllDirectories);

    [Test]
    public void DeletesEveryArea_AndKeepsSimilarNames()
    {
        var keep = new List<string>();
        foreach (var folder in ProfileDataService.Folders)
        {
            Write(folder, "Bio.json");
            Write(folder, "Bio.json.tmp");
            Write(folder, "Bio", "ton.wav");
            Write(folder, "Bio", "unterordner", "szene.wav");
            keep.Add(Write(folder, "Biologie.json"));
            keep.Add(Write(folder, "Bio 2.json"));
            keep.Add(Write(folder, "Biologie", "ton.wav"));
        }
        keep.Add(Write("config.json"));

        Assert.That(_service.DeleteProfileData("Bio"), Is.Empty);

        Assert.That(Remaining(), Is.EquivalentTo(keep));
        Assert.That(ProfileDataService.Folders.Any(f => Directory.Exists(Path.Combine(_dir, f, "Bio"))), Is.False);
    }

    [Test]
    public void NothingStored_IsNoError() => Assert.That(_service.DeleteProfileData("Leer"), Is.Empty);

    [TestCase("Standard")]
    [TestCase("standard")]
    [TestCase("")]
    [TestCase("   ")]
    public void DefaultProfile_IsNeverDeleted(string name)
    {
        var file = Write("Quizzes", "Standard.json");
        Assert.That(_service.DeleteProfileData(name), Is.Empty);
        Assert.That(File.Exists(file), Is.True);
    }

    [TestCase("..")]
    [TestCase(".")]
    [TestCase("../Quizzes")]
    [TestCase("..\\Quizzes")]
    [TestCase("../../fremd")]
    public void NamesWithPathParts_NeverLeaveTheArea(string name)
    {
        var files = new[] { Write("Quizzes", "Bio.json"), Write("Audio", "Bio", "ton.wav"), Write("fremd", "wichtig.txt"), Write("config.json") };
        _service.DeleteProfileData(name);
        Assert.That(files.All(File.Exists), Is.True);
    }

    [Test, Platform("Win")]
    public void LockedFile_IsReported_TheRestIsDeleted()
    {
        var locked = Write("Audio", "Bio", "ton.wav");
        Write("Audio", "Bio", "zweite.wav");
        Write("Videos", "Bio.json");

        using (File.Open(locked, FileMode.Open, FileAccess.Read, FileShare.None))
            Assert.That(_service.DeleteProfileData("Bio"), Is.EqualTo(new[] { locked }));

        Assert.That(Remaining(), Is.EqualTo(new[] { locked }));
    }

    [Test, Platform("Linux")]
    public void LinkedFolder_IsNotFollowed()
    {
        var target = Write("fremd", "wichtig.txt");
        Directory.CreateDirectory(Path.Combine(_dir, "Audio"));
        var link = Path.Combine(_dir, "Audio", "Bio");
        Directory.CreateSymbolicLink(link, Path.GetDirectoryName(target)!);

        Assert.That(_service.DeleteProfileData("Bio"), Is.Empty);
        Assert.That(File.Exists(target), Is.True);
        Assert.That(Directory.Exists(link), Is.False);
    }

    /// <summary>Speichert ein neuer Dienst je Profil, muss sein Ordner beim Löschen dabei sein.</summary>
    [Test]
    public void EveryFolderWithProfileData_IsCovered()
    {
        var root = TestContext.CurrentContext.TestDirectory;
        while (!File.Exists(Path.Combine(root, "StudyScope.slnx"))) root = Path.GetDirectoryName(root)!;

        var used = Directory.GetFiles(Path.Combine(root, "StudyScope.Infrastructure", "Service"), "*.cs", SearchOption.AllDirectories)
            .SelectMany(f => Regex.Matches(File.ReadAllText(f), "Path\\.Combine\\((?:_baseDirectory|AppPaths\\.UserDataDirectory), \"([A-Za-z]+)\""))
            .Select(m => m.Groups[1].Value).Distinct().Where(n => n != "Profiles").ToList();

        Assert.That(used, Has.Count.GreaterThanOrEqualTo(8));
        Assert.That(used, Is.SubsetOf(ProfileDataService.Folders));
    }
}
