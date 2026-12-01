using NUnit.Framework;
using StudyScope.Core.Common;

namespace StudyScope.Tests.Common;

/// <summary>
/// Testschalter STUDYSCOPE_USER_DATA_DIR für den Benutzerdaten-Ordner und Schutz der echten Daten: Außerhalb der App
/// (hier: testhost) gibt es die Ordner nur mit Sandbox, nie die echten. Die Umgebungsvariable gilt prozessweit,
/// daher nicht parallel ausführen; danach gilt wieder die Sandbox des Testlaufs (<see cref="TestDataSandbox"/>).
/// </summary>
[TestFixture]
[NonParallelizable]
public class AppPathsTests
{
    private string? _previousValue;
    private string? _previousRequire;

    [SetUp]
    public void SetUp()
    {
        _previousValue = Environment.GetEnvironmentVariable(AppPaths.UserDataDirectoryVariable);
        _previousRequire = Environment.GetEnvironmentVariable(AppPaths.RequireSandboxVariable);
    }

    [TearDown]
    public void TearDown()
    {
        Environment.SetEnvironmentVariable(AppPaths.UserDataDirectoryVariable, _previousValue);
        Environment.SetEnvironmentVariable(AppPaths.RequireSandboxVariable, _previousRequire);
    }

    [Test]
    public void TestRun_HasItsOwnSandbox_NotTheRealData()
    {
        Assert.That(TestDataSandbox.Directory, Is.Not.Empty);
        Assert.That(AppPaths.UserDataDirectory, Is.EqualTo(Path.GetFullPath(TestDataSandbox.Directory)));
        Assert.That(AppPaths.UserDataDirectory, Is.Not.EqualTo(AppPaths.RealUserDataDirectory));
        Assert.That(AppPaths.LocalDataDirectory, Does.StartWith(Path.GetFullPath(TestDataSandbox.Directory)));
    }

    [Test]
    public void OutsideTheApp_SandboxIsRequired()
    {
        Assert.That(AppPaths.RequiresSandbox(), Is.True, "Einstiegs-Assembly testhost ist nicht die App");
    }

    [Test]
    public void WithoutVariable_OutsideTheApp_Throws()
    {
        Environment.SetEnvironmentVariable(AppPaths.UserDataDirectoryVariable, null);

        Assert.That(() => AppPaths.UserDataDirectory, Throws.InvalidOperationException.With.Message.Contains(AppPaths.UserDataDirectoryVariable));
        Assert.That(() => AppPaths.LocalDataDirectory, Throws.InvalidOperationException);
        Assert.That(() => AppPaths.PiperDirectory, Throws.InvalidOperationException);
    }

    [Test]
    public void WithBlankVariable_OutsideTheApp_Throws()
    {
        Environment.SetEnvironmentVariable(AppPaths.UserDataDirectoryVariable, "   ");
        Assert.That(() => AppPaths.UserDataDirectory, Throws.InvalidOperationException);
    }

    [Test]
    public void VariablePointingToRealData_Throws()
    {
        foreach (var real in new[]
                 {
                     AppPaths.RealUserDataDirectory,
                     Path.Combine(AppPaths.RealUserDataDirectory, "Profiles"),
                     AppPaths.RealLocalDataDirectory,
                     AppPaths.RealLocalDataDirectory + Path.DirectorySeparatorChar
                 })
        {
            Environment.SetEnvironmentVariable(AppPaths.UserDataDirectoryVariable, real);
            Assert.That(() => AppPaths.UserDataDirectory, Throws.InvalidOperationException.With.Message.Contains("echten"), real);
        }
    }

    [Test]
    public void EnsureSandbox_InsideTheApp()
    {
        Assert.That(AppPaths.EnsureSandbox(null, sandboxRequired: false), Is.Null, "App ohne Sandbox: echte Ordner");
        Assert.That(() => AppPaths.EnsureSandbox(null, sandboxRequired: true), Throws.InvalidOperationException);
        Assert.That(() => AppPaths.EnsureSandbox(AppPaths.RealUserDataDirectory, sandboxRequired: false), Throws.InvalidOperationException,
            "auch die App darf nicht über die Variable auf die echten Daten zeigen");
        var sibling = AppPaths.RealUserDataDirectory + "-Sandbox";
        Assert.That(AppPaths.EnsureSandbox(sibling, sandboxRequired: true), Is.EqualTo(Path.GetFullPath(sibling)),
            "Ordner neben den echten Daten ist erlaubt (kein Präfix-Fehler)");
    }

    [Test]
    public void RequireSandboxVariable_ForcesSandbox()
    {
        Environment.SetEnvironmentVariable(AppPaths.RequireSandboxVariable, "1");
        Assert.That(AppPaths.RequiresSandbox(), Is.True);
    }

    [Test]
    public void UserDataDirectory_MitVariable_LiefertDiesenOrdnerAlsVollstaendigenPfad()
    {
        var sandbox = Path.Combine(Path.GetTempPath(), "StudyScope_Testschalter", "data");
        Environment.SetEnvironmentVariable(AppPaths.UserDataDirectoryVariable, sandbox);

        Assert.That(AppPaths.UserDataDirectory, Is.EqualTo(Path.GetFullPath(sandbox)));
    }

    [Test]
    public void UserDataDirectory_MitRelativerVariable_WirdZuVollstaendigemPfad()
    {
        Environment.SetEnvironmentVariable(AppPaths.UserDataDirectoryVariable, "sandbox_data");

        Assert.That(Path.IsPathFullyQualified(AppPaths.UserDataDirectory), Is.True);
        Assert.That(AppPaths.UserDataDirectory, Does.EndWith("sandbox_data"));
    }

    [Test]
    public void RealUserDataDirectory_LiegtImBenutzerdatenOrdner()
    {
        var expected = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), AppPaths.AppFolderName);
        Assert.That(AppPaths.RealUserDataDirectory, Is.EqualTo(expected));
    }

    [Test]
    public void LocalDataDirectory_MitVariable_LiegtImSandboxOrdner()
    {
        var sandbox = Path.Combine(Path.GetTempPath(), "StudyScope_Testschalter", "data");
        Environment.SetEnvironmentVariable(AppPaths.UserDataDirectoryVariable, sandbox);

        Assert.That(AppPaths.LocalDataDirectory, Is.EqualTo(Path.Combine(Path.GetFullPath(sandbox), "local")));
        Assert.That(AppPaths.PiperDirectory, Is.EqualTo(Path.Combine(Path.GetFullPath(sandbox), "local", "Piper")));
    }

    [Test]
    public void RealLocalDataDirectory_NichtImRoamingProfilUndNichtImInstallationsordner()
    {
        Assert.That(AppPaths.RealLocalDataDirectory, Is.Not.EqualTo(AppPaths.RealUserDataDirectory));
        if (OperatingSystem.IsWindows())
        {
            Assert.That(AppPaths.RealLocalDataDirectory, Is.EqualTo(Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), AppPaths.AppFolderName)));
        }
        else
        {
            // Unter Linux installiert das Setup nach ~/.local/share/StudyScope – die Daten liegen daneben
            Assert.That(Path.GetFileName(AppPaths.RealLocalDataDirectory), Is.EqualTo("StudyScope-data"));
        }
    }
}
