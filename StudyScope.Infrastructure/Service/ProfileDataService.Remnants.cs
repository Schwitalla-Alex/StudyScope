using System.Text.Json;
using StudyScope.Core.Models;

namespace StudyScope.Infrastructure.Services;

/// <summary>
/// Reste früher gelöschter Profile (bis 1.16.2 blieben die Ergebnisse beim Löschen liegen). Ein Rest ist eine Datei
/// <c>&lt;Bereich&gt;/&lt;Name&gt;.json</c> oder ein Ordner <c>&lt;Bereich&gt;/&lt;Name&gt;/</c> ohne Profildatei <c>Profiles/&lt;Name&gt;.json</c>.
/// Berücksichtigt werden nur Dateiarten, die StudyScope dort selbst anlegt; alles andere bleibt unerwähnt liegen.
/// </summary>
public sealed partial class ProfileDataService
{
    /// <summary>Bereiche mit einem Ordner je Profil und die Dateiendungen, die StudyScope dort schreibt.</summary>
    private static readonly IReadOnlyDictionary<string, string[]> FolderExtensions = new Dictionary<string, string[]>
    {
        ["Audio"] = [".wav", ".part"],
        ["Videos"] = [".wav", ".part"],
        [ChatAnswerDocumentService.FolderName] = [".txt", ".tmp"]
    };

    private static readonly StringComparer NameComparer = OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;

    public IReadOnlyList<ProfileRemnant> FindRemnants()
    {
        try
        {
            if (ProfileNames() is not { } profiles) return [];

            var names = new HashSet<string>(NameComparer);
            foreach (var folder in Folders)
            {
                var area = new DirectoryInfo(Path.Combine(_baseDirectory, folder));
                if (!area.Exists || IsLink(area)) continue;

                foreach (var file in area.EnumerateFiles("*.json"))
                    names.Add(Path.GetFileNameWithoutExtension(file.Name));
                foreach (var file in area.EnumerateFiles("*.json.tmp"))
                    names.Add(file.Name[..^".json.tmp".Length]);
                if (FolderExtensions.ContainsKey(folder))
                    foreach (var sub in area.EnumerateDirectories())
                        names.Add(sub.Name);
            }

            names.RemoveWhere(n => IsDefault(n) || profiles.Contains(n));
            if (names.Count == 0) return [];

            var used = UsedChatAnswers();
            return names.Select(n => Inspect(n, used)).OfType<ProfileRemnant>()
                .OrderBy(r => r.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return [];
        }
    }

    public ProfileRemnant? FindRemnant(string profileName)
    {
        if (string.IsNullOrWhiteSpace(profileName)) return null;
        var name = JsonStorageService.ToSafeProfileFileName(profileName);
        return FindRemnants().FirstOrDefault(r => NameComparer.Equals(r.Name, name));
    }

    public IReadOnlyList<string> DeleteRemnant(string name)
    {
        var failed = new List<string>();
        // Unmittelbar vorher erneut prüfen: Das Profil kann inzwischen angelegt worden sein, auch in einer zweiten Instanz
        if (string.IsNullOrWhiteSpace(name) || name != JsonStorageService.ToSafeProfileFileName(name) || IsDefault(name)) return failed;
        try
        {
            if (ProfileNames() is not { } profiles || profiles.Contains(name)) return failed;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return failed;
        }

        var used = UsedChatAnswers();
        foreach (var folder in Folders)
        {
            foreach (var file in FilesOf(folder, name, used).Own)
                DeleteFile(file.FullName, failed);

            var directory = new DirectoryInfo(Path.Combine(_baseDirectory, folder, name));
            if (FolderExtensions.ContainsKey(folder) && directory.Exists && !IsLink(directory))
                DeleteEmptyFolders(directory);
        }
        return failed;
    }

    public IReadOnlyList<string> FindChatAnswers(string profileName)
    {
        var folder = new DirectoryInfo(Path.Combine(_baseDirectory, ChatAnswerDocumentService.FolderName, JsonStorageService.ToSafeProfileFileName(profileName)));
        try
        {
            return folder.Exists && !IsLink(folder)
                ? folder.EnumerateFiles("*.txt").Where(f => !IsLink(f)).Select(f => f.FullName).Order(StringComparer.CurrentCultureIgnoreCase).ToList()
                : [];
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return [];
        }
    }

    private static bool IsDefault(string name) => string.Equals(name, "Standard", StringComparison.OrdinalIgnoreCase);

    private static bool IsLink(FileSystemInfo entry) => entry.Attributes.HasFlag(FileAttributes.ReparsePoint);

    /// <summary>Dateinamen der vorhandenen Profile; null, wenn der Profilordner fehlt (dann nichts als Rest werten). Leer ist erlaubt: „Standard“ hat erst eine Datei, wenn etwas gespeichert wurde.</summary>
    private HashSet<string>? ProfileNames()
    {
        var folder = Path.Combine(_baseDirectory, "Profiles");
        if (!Directory.Exists(folder)) return null;
        return Directory.EnumerateFiles(folder, "*.json").Select(f => Path.GetFileNameWithoutExtension(f)!).ToHashSet(NameComparer);
    }

    private ProfileRemnant? Inspect(string name, HashSet<string>? used)
    {
        var areas = new List<string>();
        long size = 0;
        var changed = DateTime.MinValue;
        var shared = 0;
        foreach (var folder in Folders)
        {
            var (own, others) = FilesOf(folder, name, used);
            shared += others;
            if (own.Count == 0) continue;
            areas.Add(folder);
            foreach (var file in own)
            {
                size += file.Length;
                if (file.LastWriteTime > changed) changed = file.LastWriteTime;
            }
        }
        return areas.Count == 0 ? null : new ProfileRemnant(name, areas, size, changed, shared);
    }

    /// <summary>Dateien eines Namens in einem Bereich und die Zahl der Chat-Antworten, die ein anderes Profil benutzt.</summary>
    private (List<FileInfo> Own, int Shared) FilesOf(string folder, string name, HashSet<string>? used)
    {
        var own = new List<FileInfo>();
        var shared = 0;
        var area = Path.Combine(_baseDirectory, folder);
        if (!IsDirectChild(area, name)) return (own, shared);

        foreach (var file in new[] { new FileInfo(Path.Combine(area, $"{name}.json")), new FileInfo(Path.Combine(area, $"{name}.json.tmp")) })
            if (file.Exists && !IsLink(file)) own.Add(file);

        var directory = new DirectoryInfo(Path.Combine(area, name));
        if (FolderExtensions.TryGetValue(folder, out var extensions) && directory.Exists && !IsLink(directory))
        {
            // Verknüpfungen (ReparsePoint) überspringen: nie Dateien außerhalb des Ordners erfassen
            var options = new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true, AttributesToSkip = FileAttributes.ReparsePoint };
            foreach (var file in directory.EnumerateFiles("*", options))
            {
                if (!extensions.Contains(file.Extension, StringComparer.OrdinalIgnoreCase)) continue;
                if (folder == ChatAnswerDocumentService.FolderName && (used == null || used.Contains(file.FullName))) shared++;
                else own.Add(file);
            }
        }
        return (own, shared);
    }

    /// <summary>
    /// Pfade aller Dokumente, die in Profilen eingetragen sind. Ist ein Profil nicht lesbar, null: Dann gilt vorsichtshalber
    /// jede übernommene Antwort als benutzt.
    /// </summary>
    private HashSet<string>? UsedChatAnswers()
    {
        var used = new HashSet<string>(NameComparer);
        try
        {
            foreach (var file in Directory.EnumerateFiles(Path.Combine(_baseDirectory, "Profiles"), "*.json"))
            {
                using var json = JsonDocument.Parse(File.ReadAllText(file));
                if (json.RootElement.ValueKind != JsonValueKind.Object ||
                    !json.RootElement.TryGetProperty(nameof(UserProfile.Documents), out var documents) ||
                    documents.ValueKind != JsonValueKind.Array) continue;
                foreach (var document in documents.EnumerateArray())
                    if (document.ValueKind == JsonValueKind.Object && document.TryGetProperty(nameof(DocumentItem.FilePath), out var path) &&
                        path.ValueKind == JsonValueKind.String && path.GetString() is { Length: > 0 } value)
                        used.Add(Path.GetFullPath(value));
            }
            return used;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or ArgumentException or NotSupportedException)
        {
            return null;
        }
    }

    /// <summary>Entfernt leere Ordner von innen nach außen; Ordner mit Inhalt bleiben stehen.</summary>
    private static void DeleteEmptyFolders(DirectoryInfo folder)
    {
        try
        {
            foreach (var sub in folder.GetDirectories())
                if (!IsLink(sub)) DeleteEmptyFolders(sub);
            if (!folder.EnumerateFileSystemInfos().Any()) folder.Delete();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Ein leerer Ordner stört nicht und gilt nicht als Rest
        }
    }
}
