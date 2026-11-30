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
    /// Ordner für Benutzerdaten (Profile, KI-Konfiguration):
    /// Windows %APPDATA%\StudyScope, Linux ~/.config/StudyScope.
    /// Mit gesetzter Umgebungsvariable <see cref="UserDataDirectoryVariable"/> deren Ordner (als vollständiger Pfad).
    /// Wird bei Installation und Update nie angefasst.
    /// </summary>
    public static string UserDataDirectory
    {
        get
        {
            var overrideDirectory = Environment.GetEnvironmentVariable(UserDataDirectoryVariable);
            if (!string.IsNullOrWhiteSpace(overrideDirectory))
                return Path.GetFullPath(overrideDirectory);

            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), AppFolderName);
        }
    }

    /// <summary>
    /// Ordner für große, wiederherstellbare Daten, die nicht mit dem Benutzerprofil wandern sollen (z. B. die Offline-Stimme):
    /// Windows %LOCALAPPDATA%\StudyScope, Linux $XDG_DATA_HOME/StudyScope-data bzw. ~/.local/share/StudyScope-data
    /// (nicht „StudyScope“: dort installiert das Setup unter Linux das Programm).
    /// Mit gesetzter Umgebungsvariable <see cref="UserDataDirectoryVariable"/> deren Unterordner „local“ (Sandbox).
    /// Wird bei Installation und Update nie angefasst.
    /// </summary>
    public static string LocalDataDirectory
    {
        get
        {
            var overrideDirectory = Environment.GetEnvironmentVariable(UserDataDirectoryVariable);
            if (!string.IsNullOrWhiteSpace(overrideDirectory))
                return Path.Combine(Path.GetFullPath(overrideDirectory), "local");

            if (OperatingSystem.IsWindows())
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), AppFolderName);

            var dataHome = Environment.GetEnvironmentVariable("XDG_DATA_HOME");
            if (string.IsNullOrWhiteSpace(dataHome) || !Path.IsPathRooted(dataHome))
                dataHome = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".local", "share");
            return Path.Combine(dataHome, AppFolderName + "-data");
        }
    }

    /// <summary>Ordner der Offline-Stimme (Programm und Stimmen) unter <see cref="LocalDataDirectory"/>.</summary>
    public static string PiperDirectory => Path.Combine(LocalDataDirectory, "Piper");
}
