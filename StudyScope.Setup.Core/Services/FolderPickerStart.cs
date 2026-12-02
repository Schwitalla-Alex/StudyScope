namespace StudyScope.Setup.Core.Services;

/// <summary>
/// Startordner für die Ordnerauswahl: Der vorgeschlagene Installationsordner existiert vor der Installation
/// meist noch nicht – der Dialog soll dann im nächsten vorhandenen übergeordneten Ordner starten
/// (z. B. „…\AppData\Local\Programs“) statt im Benutzerordner.
/// </summary>
public static class FolderPickerStart
{
    /// <summary>Der Ordner selbst oder sein nächster vorhandener Vorfahr; null, wenn keiner existiert.</summary>
    public static string? NearestExisting(string? directory)
    {
        if (string.IsNullOrWhiteSpace(directory))
            return null;

        string? current;
        try { current = Path.GetFullPath(directory.Trim()); }
        catch (Exception) { return null; }

        while (!string.IsNullOrEmpty(current))
        {
            if (Directory.Exists(current))
                return current;
            current = Path.GetDirectoryName(current);
        }
        return null;
    }
}
