using System.Reflection;

namespace StudyScope.Core.Common;

/// <summary>
/// Zentrale Pfade von StudyScope, gemeinsam genutzt von App und Setup.
/// </summary>
public static class AppPaths
{
    public const string AppFolderName = "StudyScope";

    /// <summary>
    /// Umgebungsvariable für Tests: Ist sie gesetzt und nicht leer, liegen alle
    /// Benutzerdaten in diesem Ordner statt im üblichen Benutzerdaten-Ordner
    /// (z. B. für automatische Oberflächentests in einer Sandbox).
    /// </summary>
    public const string UserDataDirectoryVariable = "STUDYSCOPE_USER_DATA_DIR";

    /// <summary>
    /// „1“ verlangt auch in der App selbst einen Sandbox-Ordner (<see cref="UserDataDirectoryVariable"/>), z. B. für
    /// Oberflächentests: Fehlt er oder zeigt er auf die echten Daten, bricht der Zugriff ab, statt echte Daten zu ändern.
    /// </summary>
    public const string RequireSandboxVariable = "STUDYSCOPE_REQUIRE_SANDBOX";

    /// <summary>
    /// Programme, die mit den echten Benutzerdaten arbeiten dürfen (Name der Einstiegs-Assembly). Jeder andere Prozess –
    /// Testlauf (testhost), Prüfwerkzeug (<c>dotnet run make.cs</c>), Skript – braucht einen Sandbox-Ordner.
    /// </summary>
    private static readonly HashSet<string> AppEntryAssemblies = new(StringComparer.OrdinalIgnoreCase)
    {
        "StudyScope", "StudyScope.UI", "StudyScope.Setup"
    };

    /// <summary>
    /// Ordner für Benutzerdaten (Profile, KI-Konfiguration):
    /// Windows %APPDATA%\StudyScope, Linux ~/.config/StudyScope.
    /// Mit gesetzter Umgebungsvariable <see cref="UserDataDirectoryVariable"/> deren Ordner (als vollständiger Pfad).
    /// Wird bei Installation und Update nie angefasst. Außerhalb der App nur mit Sandbox (<see cref="EnsureSandbox"/>).
    /// </summary>
    public static string UserDataDirectory
    {
        get
        {
            var overrideDirectory = SandboxDirectory();
            return overrideDirectory ?? RealUserDataDirectory;
        }
    }

    /// <summary>
    /// Ordner für große, wiederherstellbare Daten, die nicht mit dem Benutzerprofil wandern sollen (z. B. die Offline-Stimme):
    /// Windows %LOCALAPPDATA%\StudyScope, Linux $XDG_DATA_HOME/StudyScope-data bzw. ~/.local/share/StudyScope-data
    /// (nicht „StudyScope“: dort installiert das Setup unter Linux das Programm).
    /// Mit gesetzter Umgebungsvariable <see cref="UserDataDirectoryVariable"/> deren Unterordner „local“ (Sandbox).
    /// Wird bei Installation und Update nie angefasst. Außerhalb der App nur mit Sandbox (<see cref="EnsureSandbox"/>).
    /// </summary>
    public static string LocalDataDirectory
    {
        get
        {
            var overrideDirectory = SandboxDirectory();
            return overrideDirectory != null ? Path.Combine(overrideDirectory, "local") : RealLocalDataDirectory;
        }
    }

    /// <summary>Ordner der Offline-Stimme (Programm und Stimmen) unter <see cref="LocalDataDirectory"/>.</summary>
    public static string PiperDirectory => Path.Combine(LocalDataDirectory, "Piper");

    /// <summary>Echter Benutzerdaten-Ordner ohne Sandbox (nur zum Vergleichen und für die App; nie in Tests beschreiben).</summary>
    public static string RealUserDataDirectory =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), AppFolderName);

    /// <summary>Echter Ordner für lokale Daten ohne Sandbox (nur zum Vergleichen und für die App; nie in Tests beschreiben).</summary>
    public static string RealLocalDataDirectory
    {
        get
        {
            if (OperatingSystem.IsWindows())
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), AppFolderName);

            var dataHome = Environment.GetEnvironmentVariable("XDG_DATA_HOME");
            if (string.IsNullOrWhiteSpace(dataHome) || !Path.IsPathRooted(dataHome))
                dataHome = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".local", "share");
            return Path.Combine(dataHome, AppFolderName + "-data");
        }
    }

    /// <summary>
    /// Schutz der echten Daten: In der App (und im Setup) ohne Sandbox-Variable die echten Ordner. Jeder andere Prozess
    /// (Tests, Prüfwerkzeuge) und jede App mit <see cref="RequireSandboxVariable"/> = „1“ braucht einen Sandbox-Ordner,
    /// der weder einer der echten Ordner ist noch darin liegt – sonst <see cref="InvalidOperationException"/>, bevor
    /// irgendetwas gelesen oder geschrieben wird.
    /// </summary>
    /// <returns>Vollständiger Sandbox-Pfad oder null (App ohne Sandbox).</returns>
    private static string? SandboxDirectory() =>
        EnsureSandbox(Environment.GetEnvironmentVariable(UserDataDirectoryVariable), RequiresSandbox());

    /// <summary>Prüft einen Sandbox-Pfad gegen die echten Ordner (testbar ohne Umgebungsvariablen).</summary>
    public static string? EnsureSandbox(string? overrideDirectory, bool sandboxRequired)
    {
        if (string.IsNullOrWhiteSpace(overrideDirectory))
        {
            if (sandboxRequired)
                throw new InvalidOperationException(
                    $"StudyScope-Daten nur in einer Sandbox: {UserDataDirectoryVariable} ist nicht gesetzt. " +
                    "Tests und Prüfwerkzeuge dürfen die echten Benutzerdaten nie lesen oder schreiben.");
            return null;
        }

        var full = Path.GetFullPath(overrideDirectory);
        foreach (var real in new[] { RealUserDataDirectory, RealLocalDataDirectory })
        {
            if (IsSameOrInside(full, real))
                throw new InvalidOperationException(
                    $"{UserDataDirectoryVariable} zeigt auf die echten StudyScope-Daten ({real}). Bitte einen eigenen Sandbox-Ordner angeben.");
        }
        return full;
    }

    /// <summary>Außerhalb der App (Einstiegs-Assembly nicht StudyScope) oder mit <see cref="RequireSandboxVariable"/> = „1“.</summary>
    public static bool RequiresSandbox()
    {
        if (Environment.GetEnvironmentVariable(RequireSandboxVariable) == "1")
            return true;
        var entry = Assembly.GetEntryAssembly()?.GetName().Name;
        return entry == null || !AppEntryAssemblies.Contains(entry);
    }

    private static bool IsSameOrInside(string path, string root)
    {
        var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        var p = Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
        var r = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root));
        return string.Equals(p, r, comparison) || p.StartsWith(r + Path.DirectorySeparatorChar, comparison);
    }
}
