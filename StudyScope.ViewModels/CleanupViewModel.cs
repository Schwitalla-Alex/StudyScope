using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using StudyScope.Core.Localization;
using StudyScope.Core.Models;
using StudyScope.ViewModels.Resources;

namespace StudyScope.ViewModels;

/// <summary>
/// Einstellungen › „🧹 Aufräumen“: Ergebnisse früherer Profile anzeigen, wiederherstellen oder löschen. Gesucht wird nur
/// beim Öffnen des Abschnitts, gelöscht nur auf ausdrücklichen Wunsch (die Rückfrage zeigt die Oberfläche).
/// </summary>
public class CleanupViewModel : INotifyPropertyChanged
{
    private readonly DocumentListViewModel _documents;

    public CleanupViewModel(DocumentListViewModel documents) => _documents = documents;

    public event PropertyChangedEventHandler? PropertyChanged;

    public IReadOnlyList<ProfileRemnant> Items { get; private set; } = Array.Empty<ProfileRemnant>();

    /// <summary>Suche, Löschen oder Wiederherstellen läuft – Knöpfe gesperrt.</summary>
    public bool IsBusy { get; private set; }

    public string? StatusMessage { get; private set; }

    /// <summary>Dateien, die sich beim letzten Löschen nicht entfernen ließen.</summary>
    public IReadOnlyList<string> Undeleted { get; private set; } = Array.Empty<string>();

    public long TotalBytes => Items.Sum(i => i.SizeBytes);

    public Task LoadAsync()
    {
        StatusMessage = null;
        Undeleted = Array.Empty<string>();
        return RunAsync(() => Task.CompletedTask);
    }

    public Task DeleteAsync(ProfileRemnant item) => DeleteAsync(new[] { item }, Loc.Format(VmStrings.Cleanup_Deleted, ("name", item.Name)));

    public Task DeleteAllAsync() => DeleteAsync(Items, VmStrings.Cleanup_DeletedAll);

    private Task DeleteAsync(IReadOnlyList<ProfileRemnant> items, string success) => RunAsync(async () =>
    {
        var failed = new List<string>();
        foreach (var item in items)
            failed.AddRange(await _documents.DeleteRemnantAsync(item.Name));
        Undeleted = failed;
        StatusMessage = failed.Count == 0 ? success : null;
    });

    /// <summary>Als Profil anbieten nur, wenn der Name erlaubt und noch frei ist.</summary>
    public bool CanRestore(ProfileRemnant item) => _documents.ValidateProfileName(item.Name) == null;

    public Task RestoreAsync(ProfileRemnant item) => RunAsync(async () =>
    {
        Undeleted = Array.Empty<string>();
        try
        {
            StatusMessage = await _documents.RestoreProfileAsync(item.Name) ? Loc.Format(VmStrings.Cleanup_Restored, ("name", item.Name)) : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            StatusMessage = Loc.Format(VmStrings.Common_SaveFailed, ("error", ex.Message));
        }
    });

    /// <summary>„Lernkarteikarten, Quiz“ – dieselben Namen wie an den Reitern.</summary>
    public static string AreasText(ProfileRemnant item) => string.Join(" · ", item.Areas.Select(AreaName));

    public static string SizeText(long bytes) => MediaFormat.Size(bytes / 1_000_000d);

    public static string DateText(ProfileRemnant item) => item.LastChanged.ToString("d", CultureInfo.CurrentCulture);

    public static string AreaName(string folder) => folder switch
    {
        "Flashcards" => VmStrings.Tab_Cards,
        "Mindmaps" => VmStrings.Tab_Mindmap,
        "Presentations" => VmStrings.Tab_Presentation,
        "Quizzes" => VmStrings.Tab_Quiz,
        "DataTables" => VmStrings.Tab_Tables,
        "Reports" => VmStrings.Tab_Reports,
        "Audio" => VmStrings.Tab_Audio,
        "Videos" => VmStrings.Tab_Video,
        "ChatAnswers" => VmStrings.Tab_Chat,
        _ => folder
    };

    private async Task RunAsync(Func<Task> action)
    {
        if (IsBusy) return;
        IsBusy = true;
        Notify(string.Empty);
        try
        {
            await action();
            Items = await _documents.FindRemnantsAsync();
        }
        finally
        {
            IsBusy = false;
            Notify(string.Empty);
        }
    }

    private void Notify([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
