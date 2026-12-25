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
}
