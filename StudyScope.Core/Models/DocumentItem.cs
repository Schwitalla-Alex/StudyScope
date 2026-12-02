using System.Text.Json.Serialization;

namespace StudyScope.Core.Models
{
    /// <summary>Herkunft eines Dokuments in der Liste. Gespeichert als Text; fehlt die Angabe (ältere Profile), ist es eine Datei.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<DocumentOrigin>))]
    public enum DocumentOrigin
    {
        /// <summary>Vom Benutzer hinzugefügte Datei (Unterlage).</summary>
        File,

        /// <summary>Aus dem Chat übernommene KI-Antwort („📄 Als Dokument übernehmen“) – keine Originalunterlage.</summary>
        ChatAnswer
    }

    /// <summary>
    /// Repräsentiert ein geladenes Dokument (PDF, TXT oder CSV) inklusive Status (ob die Datei noch auf der Festplatte existiert oder durchgestrichen werden soll)
    /// </summary>
    public class DocumentItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public bool IsSelected { get; set; } = true;
        public bool IsMissing { get; set; } = false; // Steuert die durchgestrichene Anzeige
        public int ExtractedChunkCount { get; set; } = 0; // Für die Statusleiste

        /// <summary>Herkunft (Datei bzw. übernommene KI-Antwort).</summary>
        public DocumentOrigin Origin { get; set; } = DocumentOrigin.File;

        /// <summary>Nur bei <see cref="DocumentOrigin.ChatAnswer"/>: Prüfsumme des Antworttexts (erkennt eine doppelte Übernahme).</summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? ContentHash { get; set; }

        /// <summary>Aus dem Chat übernommene KI-Antwort.</summary>
        [JsonIgnore]
        public bool IsChatAnswer => Origin == DocumentOrigin.ChatAnswer;
    }
}
