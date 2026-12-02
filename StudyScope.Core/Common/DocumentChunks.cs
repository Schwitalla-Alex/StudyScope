using StudyScope.Core.Interfaces;
using StudyScope.Core.Models;

namespace StudyScope.Core.Common;

/// <summary>
/// Textstellen eines Dokuments der Liste – einziger Weg der ViewModels zu den Textstellen. Stammt das Dokument aus dem
/// Chat (<see cref="DocumentOrigin.ChatAnswer"/>), beginnt jede Textstelle mit <see cref="ChatAnswerMarker"/>, damit die
/// KI eine frühere eigene Antwort nicht für eine Unterlage hält. Für Dateien bleiben die Textstellen unverändert (Prompts
/// ohne übernommene Antworten sind byte-gleich wie vorher).
/// </summary>
public static class DocumentChunks
{
    /// <summary>
    /// Feste Vorsilbe jeder Textstelle einer übernommenen KI-Antwort. Deutsch wie alle Prompts, nie aus einer Ressource;
    /// bewusst kurz und ohne eckige Quellmarken („[D1]“), damit sie die Spracherkennung kaum beeinflusst.
    /// </summary>
    public const string ChatAnswerMarker = "(Frühere KI-Antwort aus dem StudyScope-Chat – keine Originalunterlage)";

    /// <summary>Textstellen des Dokuments; bei übernommenen KI-Antworten mit <see cref="ChatAnswerMarker"/> davor.</summary>
    public static async Task<List<string>> ExtractChunksAsync(this IDocumentService service, DocumentItem document)
    {
        ArgumentNullException.ThrowIfNull(service);
        ArgumentNullException.ThrowIfNull(document);
        return await service.ExtractChunksAsync(document.FilePath, document.Origin);
    }

    /// <summary>Textstellen einer Datei mit bekannter Herkunft (z. B. gespeicherte Dokumente eines Quiz-Themas).</summary>
    public static async Task<List<string>> ExtractChunksAsync(this IDocumentService service, string filePath, DocumentOrigin origin)
    {
        ArgumentNullException.ThrowIfNull(service);
        var chunks = await service.ExtractChunksAsync(filePath) ?? new List<string>();
        return origin == DocumentOrigin.ChatAnswer ? chunks.Select(Mark).ToList() : chunks;
    }

    /// <summary>Setzt die Vorsilbe vor eine Textstelle (nur für übernommene KI-Antworten).</summary>
    public static string Mark(string chunk) => ChatAnswerMarker + "\n" + chunk;
}
