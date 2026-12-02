namespace StudyScope.Infrastructure.Services;

/// <summary>
/// Eigener Speichern-Dialog mit Namensvorschlag (Windows <see cref="WindowsSaveFileDialog"/>,
/// Linux <see cref="GtkSaveFileDialog"/>). Aufruf auf dem UI-Thread des Fensters.
/// </summary>
public static class NativeSaveFileDialog
{
    /// <summary>
    /// Zeigt den Dialog. true = angezeigt (<paramref name="path"/> null bei Abbruch); false = auf diesem System
    /// nicht verfügbar oder fehlgeschlagen (Grund in <paramref name="error"/>) – dann zeigt der Aufrufer den
    /// Photino-Dialog ohne Namensvorschlag.
    /// </summary>
    public static bool TryShow(SaveFileRequest request, IntPtr owner, out string? path, out Exception? error)
    {
        path = null;
        error = null;
        try
        {
            if (OperatingSystem.IsWindows())
                path = WindowsSaveFileDialog.Show(request, owner);
            else if (OperatingSystem.IsLinux())
                path = GtkSaveFileDialog.Show(request);
            else
                return false;

            if (path != null)
                path = SaveFileRequest.EnsureExtension(path, request.Extension);
            return true;
        }
        catch (Exception ex)
        {
            error = ex;
            path = null;
            return false;
        }
    }
}
