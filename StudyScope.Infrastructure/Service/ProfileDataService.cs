using StudyScope.Core.Interfaces;

namespace StudyScope.Infrastructure.Services;

/// <summary>
/// Löscht die Ergebnisse eines Profils aus dem Benutzerdaten-Ordner. Je Bereich gibt es höchstens die Datei
/// <c>&lt;Bereich&gt;/&lt;Profil&gt;.json</c> und den Ordner <c>&lt;Bereich&gt;/&lt;Profil&gt;/</c>; der Name läuft über
/// dieselbe Absicherung wie beim Speichern (<see cref="JsonStorageService.ToSafeProfileFileName"/>).
/// Ein neuer Dienst, der je Profil speichert, muss seinen Ordner hier eintragen (Test <c>ProfileDataServiceTests</c>).
/// </summary>
public sealed partial class ProfileDataService : IProfileDataService
{
    /// <summary>Alle Unterordner mit Daten je Profil (ohne <c>Profiles</c>, die Profildatei löscht der Speicherdienst).</summary>
    public static readonly IReadOnlyList<string> Folders = new[]
    {
        "Flashcards", "Mindmaps", "Presentations", "Quizzes", "DataTables", "Reports", "Audio", "Videos",
        ChatAnswerDocumentService.FolderName
    };

    private readonly string _baseDirectory;

    public ProfileDataService(string userDataDirectory) => _baseDirectory = Path.GetFullPath(userDataDirectory);

    public IReadOnlyList<string> DeleteProfileData(string profileName)
    {
        var failed = new List<string>();
        if (string.IsNullOrWhiteSpace(profileName)) return failed;

        var name = JsonStorageService.ToSafeProfileFileName(profileName);
        if (string.Equals(name, "Standard", StringComparison.OrdinalIgnoreCase)) return failed;

        foreach (var folder in Folders)
        {
            var area = Path.Combine(_baseDirectory, folder);
            // Letzte Absicherung: nur direkt im Ordner des Bereichs
            if (!IsDirectChild(area, name)) continue;

            var file = Path.Combine(area, $"{name}.json");
            DeleteFile(file, failed);
            DeleteFile(file + ".tmp", failed); // Rest eines abgebrochenen Speicherns
            DeleteFolder(Path.Combine(area, name), failed);
        }
        return failed;
    }

    private static bool IsDirectChild(string area, string name) =>
        string.Equals(Path.GetDirectoryName(Path.GetFullPath(Path.Combine(area, name))), area, StringComparison.Ordinal);

    private static void DeleteFolder(string path, List<string> failed)
    {
        var folder = new DirectoryInfo(path);
        if (!folder.Exists) return;

        // Verknüpfungen (Junction, Symlink) nie folgen: nur den Verweis entfernen, nicht das Ziel leeren
        if (!folder.Attributes.HasFlag(FileAttributes.ReparsePoint))
        {
            try
            {
                foreach (var file in folder.GetFiles()) DeleteFile(file.FullName, failed);
                foreach (var sub in folder.GetDirectories()) DeleteFolder(sub.FullName, failed);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                failed.Add(path);
                return;
            }
        }

        try
        {
            folder.Delete(recursive: false);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Liegt darin noch eine gesperrte Datei, ist sie schon gemeldet
            if (!failed.Any(f => f.StartsWith(path + Path.DirectorySeparatorChar, StringComparison.Ordinal)))
                failed.Add(path);
        }
    }

    private static void DeleteFile(string path, List<string> failed)
    {
        try
        {
            File.Delete(path); // fehlende Datei ist kein Fehler
        }
        catch (DirectoryNotFoundException)
        {
            // Bereich wurde nie benutzt
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            failed.Add(path);
        }
    }
}
