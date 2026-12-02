namespace StudyScope.Infrastructure.Services;

/// <summary>
/// Alles, was ein Speichern-Dialog braucht: Titel, Startordner, vorgeschlagener Dateiname, Endung und Filter.
///
/// Hintergrund (Photino.NET 4.0.16 / Photino.Native 4.0.22): <c>PhotinoWindow.ShowSaveFile</c> setzt nur den
/// Startordner (Windows <c>IFileDialog.SetFolder</c>, Linux <c>gtk_file_chooser_set_current_folder</c>) – einen
/// Dateinamen kann man nicht übergeben, das Namensfeld blieb leer. Deshalb zeigt StudyScope den Dialog selbst an
/// (<see cref="NativeSaveFileDialog"/>) und nutzt Photino nur noch als Rückfall.
/// </summary>
public sealed record SaveFileRequest(
    string Title,
    string Folder,
    string FileName,
    string Extension,
    IReadOnlyList<(string Name, string[] Patterns)> Filters)
{
    /// <summary>Höchstlänge des Dateinamens ohne Endung (Windows erlaubt 255 Zeichen je Pfadteil).</summary>
    public const int MaxBaseNameLength = 120;

    /// <summary>Name, wenn der Vorschlag leer ist oder nur aus ungültigen Zeichen besteht.</summary>
    public const string FallbackBaseName = "StudyScope";

    // Ungültig unter Windows (und „/“ unter Linux) – fest statt Path.GetInvalidFileNameChars(),
    // das unter Linux nur „/“ und NUL kennt; der Vorschlag soll auf beiden Systemen gleich aussehen.
    private static readonly char[] InvalidChars = { '\\', '/', ':', '*', '?', '"', '<', '>', '|' };

    private static readonly HashSet<string> ReservedWindowsNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "CON", "PRN", "AUX", "NUL",
        "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
        "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9"
    };

    public static SaveFileRequest Create(
        string title,
        string? suggestedName,
        string extension,
        string folder,
        IEnumerable<(string Name, string[] Patterns)> filters)
    {
        var ext = NormalizeExtension(extension);
        return new SaveFileRequest(title, folder, SuggestFileName(suggestedName, ext), ext, filters.ToArray());
    }

    /// <summary>Endung ohne führenden Punkt und Leerraum („.md“ → „md“).</summary>
    public static string NormalizeExtension(string? extension) =>
        (extension ?? string.Empty).Trim().TrimStart('.');

    /// <summary>
    /// Macht aus dem Vorschlag einen auf Windows und Linux gültigen Dateinamen mit der gewünschten Endung:
    /// ungültige Zeichen und Steuerzeichen → „_“, keine Punkte/Leerzeichen am Ende, reservierte Windows-Namen
    /// mit „_“ davor, Länge begrenzt (an einer Zeichengrenze, Ersatzpaare bleiben ganz).
    /// </summary>
    public static string SuggestFileName(string? suggestedName, string extension)
    {
        var ext = NormalizeExtension(extension);
        var name = (suggestedName ?? string.Empty).Trim();

        // Vorhandene passende Endung abtrennen, damit sie nicht doppelt angehängt oder abgeschnitten wird
        if (ext.Length > 0 && name.EndsWith("." + ext, StringComparison.OrdinalIgnoreCase))
            name = name[..^(ext.Length + 1)];

        var chars = name.Select(c => char.IsControl(c) || Array.IndexOf(InvalidChars, c) >= 0 ? '_' : c).ToArray();
        name = new string(chars).Trim().TrimEnd('.', ' ');

        if (name.Length > MaxBaseNameLength)
        {
            var cut = MaxBaseNameLength;
            if (char.IsHighSurrogate(name[cut - 1])) cut--;
            name = name[..cut].TrimEnd('.', ' ');
        }

        if (name.Length == 0 || name.All(c => c == '_'))
            name = FallbackBaseName;

        var stem = name.Split('.')[0];
        if (ReservedWindowsNames.Contains(stem))
            name = "_" + name;

        return ext.Length == 0 ? name : $"{name}.{ext}";
    }

    /// <summary>Hängt die Endung an, wenn der gewählte Pfad keine hat (der Benutzer hat sie gelöscht).</summary>
    public static string EnsureExtension(string path, string extension)
    {
        var ext = NormalizeExtension(extension);
        return ext.Length == 0 || Path.HasExtension(path) ? path : $"{path}.{ext}";
    }

    /// <summary>Filter für <c>IFileDialog.SetFileTypes</c>: Muster mit „;“ verbunden.</summary>
    public IReadOnlyList<(string Name, string Spec)> WindowsFilterSpecs() =>
        Filters.Select(f => (f.Name, string.Join(";", f.Patterns))).ToArray();

    /// <summary>
    /// Filter für GTK: jedes Muster einzeln, dazu die Großbuchstaben-Variante (GTK-3-Muster beachten
    /// Groß-/Kleinschreibung; „*.*“ bleibt unverändert).
    /// </summary>
    public IReadOnlyList<(string Name, string[] Patterns)> GtkFilters() =>
        Filters.Select(f => (f.Name, f.Patterns
            .SelectMany(p => new[] { p, p.ToUpperInvariant() })
            .Distinct(StringComparer.Ordinal)
            .ToArray())).ToArray();
}
