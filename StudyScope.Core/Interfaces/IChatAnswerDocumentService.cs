using System.Globalization;
using StudyScope.Core.Models;

namespace StudyScope.Core.Interfaces;

/// <summary>
/// „📄 Als Dokument übernehmen“: schreibt eine KI-Antwort aus dem Chat als Textdatei in den Ordner des Profils
/// (<c>ChatAnswers/&lt;Profil&gt;/</c> im Benutzerdaten-Ordner) – mit Kopfvermerk „KI-generiert“, der Antwort und den
/// Quellen (Unterlagen; Web-Quellen nur mit Titel und Adresse, nie Ausschnitte der Webseiten).
/// </summary>
public interface IChatAnswerDocumentService
{
    /// <summary>Namensvorschlag „JJJJ-MM-TT &lt;Frage gekürzt&gt;.txt“ (gültiger Dateiname, Frage an einer Wortgrenze gekürzt).</summary>
    string SuggestFileName(string? question, DateTime date);

    /// <summary>
    /// Bereinigt einen vom Benutzer geänderten Namen zu einem gültigen Dateinamen mit „.txt“; leer → null.
    /// </summary>
    string? NormalizeFileName(string? fileName);

    /// <summary>Inhalt der Datei (Kopfvermerk in <paramref name="culture"/>, Antwort unverändert, Quellen).</summary>
    string BuildText(ChatAnswerContent content, CultureInfo culture);

    /// <summary>
    /// Schreibt die Datei (atomar über „.tmp“) in den Ordner des Profils; gibt es den Namen schon, wird „ (2)“, „ (3)“ …
    /// angehängt. Liefert den vollständigen Pfad.
    /// </summary>
    Task<string> SaveAsync(string profileName, string fileName, ChatAnswerContent content, CultureInfo culture, CancellationToken cancellationToken = default);

    /// <summary>Liegt die Datei im Ordner der übernommenen Antworten (nur solche Dateien löscht StudyScope selbst)?</summary>
    bool IsOwnFile(string? filePath);

    /// <summary>Löscht eine übernommene Antwort (nur Dateien aus dem eigenen Ordner); true = gelöscht oder schon weg.</summary>
    bool DeleteFile(string? filePath);

    /// <summary>Löscht den Ordner eines Profils (beim Löschen des Profils).</summary>
    void DeleteProfileFolder(string profileName);
}

/// <summary>Was in die Datei einer übernommenen Antwort geschrieben wird.</summary>
public sealed record ChatAnswerContent(
    string Question,
    string Answer,
    DateTime CreatedAt,
    string? ModelName,
    IReadOnlyList<string> UsedDocuments,
    IReadOnlyList<ChatSource> Sources)
{
    /// <summary>Prüfsumme des Antworttexts (SHA-256, Zeilenenden vereinheitlicht) – erkennt eine doppelte Übernahme.</summary>
    public static string HashOf(string? answer)
    {
        var normalized = (answer ?? string.Empty).Replace("\r\n", "\n").Trim();
        var bytes = System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(normalized));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
