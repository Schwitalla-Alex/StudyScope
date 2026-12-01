using NUnit.Framework;
using StudyScope.Core.Common;

// Kein Test darf die echten Benutzerdaten (%APPDATA%\StudyScope, %LOCALAPPDATA%\StudyScope bzw. ~/.config/StudyScope,
// ~/.local/share/StudyScope-data) lesen oder schreiben. AppPaths bricht außerhalb der App ohne Sandbox ab; der ganze
// Testlauf bekommt deshalb einen eigenen, leeren Sandbox-Ordner (Dienste ohne eigenes Basisverzeichnis landen dort).

/// <summary>Setzt <c>STUDYSCOPE_USER_DATA_DIR</c> für alle Tests auf einen Ordner im Temp-Verzeichnis und räumt ihn danach weg.</summary>
[SetUpFixture]
public sealed class TestDataSandbox
{
    private string? _previous;
    private string _directory = string.Empty;

    /// <summary>Sandbox-Ordner des laufenden Testlaufs.</summary>
    public static string Directory { get; private set; } = string.Empty;

    [OneTimeSetUp]
    public void Create()
    {
        _previous = Environment.GetEnvironmentVariable(AppPaths.UserDataDirectoryVariable);
        _directory = Path.Combine(Path.GetTempPath(), "StudyScope_Testdaten_" + Guid.NewGuid().ToString("N"));
        System.IO.Directory.CreateDirectory(_directory);
        Directory = _directory;
        Environment.SetEnvironmentVariable(AppPaths.UserDataDirectoryVariable, _directory);
    }

    [OneTimeTearDown]
    public void Remove()
    {
        Environment.SetEnvironmentVariable(AppPaths.UserDataDirectoryVariable, _previous);
        try { System.IO.Directory.Delete(_directory, recursive: true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
    }
}
