namespace StudyScope.Core.Models;

/// <summary>
/// Ergebnisse eines Profils, das es nicht mehr gibt (Dateien in den Ergebnisordnern ohne Profildatei).
/// </summary>
/// <param name="Name">Dateiname des früheren Profils (bei Sonderzeichen nicht unbedingt der angezeigte Profilname).</param>
/// <param name="Areas">Ordner mit Resten, z. B. „Flashcards“, in fester Reihenfolge.</param>
/// <param name="SizeBytes">Größe der Dateien, die beim Löschen verschwinden.</param>
/// <param name="LastChanged">Jüngste Änderung dieser Dateien.</param>
/// <param name="SharedFiles">Übernommene Chat-Antworten, die ein anderes Profil benutzt – sie bleiben liegen.</param>
public sealed record ProfileRemnant(string Name, IReadOnlyList<string> Areas, long SizeBytes, DateTime LastChanged, int SharedFiles);
