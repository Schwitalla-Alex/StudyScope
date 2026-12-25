using StudyScope.Core.Models;

namespace StudyScope.Core.Interfaces;

/// <summary>
/// Löscht alles, was StudyScope zu einem Profil erzeugt und außerhalb der Profildatei gespeichert hat
/// (Karteikarten, Mindmap, Präsentation, Quiz, Tabellen, Berichte, Audio, Video, übernommene Chat-Antworten).
/// </summary>
public interface IProfileDataService
{
    /// <summary>
    /// Löscht die Daten genau dieses Profils. Eine gesperrte Datei hält die übrigen nicht auf.
    /// Liefert die vollständigen Pfade der Dateien, die liegen geblieben sind (leer = alles gelöscht).
    /// Das Standardprofil wird nie gelöscht; Dokumente des Benutzers werden nie angefasst.
    /// </summary>
    IReadOnlyList<string> DeleteProfileData(string profileName);

    /// <summary>
    /// Sucht Ergebnisse früherer Profile (nur lesend). Leer, wenn der Profilordner fehlt oder nicht lesbar ist –
    /// dann ließe sich nicht unterscheiden, was noch gebraucht wird. „Standard“ ist nie ein Rest.
    /// </summary>
    IReadOnlyList<ProfileRemnant> FindRemnants();

    /// <summary>Reste zu einem Profilnamen (für das Anlegen eines neuen Profils), sonst null.</summary>
    ProfileRemnant? FindRemnant(string profileName);

    /// <summary>
    /// Löscht die Reste zu einem Namen. Gibt es das Profil inzwischen (wieder), geschieht nichts. Unbekannte Dateien,
    /// Verknüpfungen und Chat-Antworten, die ein anderes Profil benutzt, bleiben liegen.
    /// Liefert die Pfade der Dateien, die sich nicht löschen ließen.
    /// </summary>
    IReadOnlyList<string> DeleteRemnant(string name);

    /// <summary>Übernommene Chat-Antworten im Ordner des Namens (für „Als Profil wiederherstellen“ und „Übernehmen“).</summary>
    IReadOnlyList<string> FindChatAnswers(string profileName);
}
