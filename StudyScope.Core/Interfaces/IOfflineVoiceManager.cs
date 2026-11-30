using StudyScope.Core.Models;

namespace StudyScope.Core.Interfaces;

/// <summary>Fortschritt eines Downloads der Offline-Stimme (Bytes gesamt über alle Dateien des Vorgangs).</summary>
public sealed record OfflineDownloadProgress(long Received, long Total)
{
    public double Fraction => Total <= 0 ? 0 : Math.Clamp(Received / (double)Total, 0, 1);
}

/// <summary>Was der Offline-Stimme auf diesem Rechner fehlt (für Meldungen und Knöpfe).</summary>
public enum OfflineVoiceProblem
{
    None,

    /// <summary>Für diese Plattform gibt es kein Programm (z. B. ARM, macOS).</summary>
    PlatformNotSupported,

    /// <summary>Linux: die glibc ist älter als das Programm verlangt (<see cref="PiperEngineInfo.MinimumGlibc"/>).</summary>
    SystemTooOld,

    /// <summary>Windows: Microsoft-Visual-C++-Laufzeit (x64) fehlt.</summary>
    RuntimeMissing,

    /// <summary>Das Programm ist nicht heruntergeladen (oder unvollständig).</summary>
    EngineMissing,

    /// <summary>Für die Sprache gibt es keine Offline-Stimme im Katalog.</summary>
    LanguageNotSupported,

    /// <summary>Die Stimme der Sprache ist nicht heruntergeladen.</summary>
    VoiceMissing
}

/// <summary>
/// Programm und Stimmen der Offline-Stimme (Piper) im lokalen Datenordner: Zustand prüfen, nur auf ausdrücklichen
/// Wunsch herunterladen (feste Adresse, SHA-256, erst in <c>.part</c>, dann verschieben) und entfernen.
/// Herunterladen schickt keine Texte ins Netz – nur den Abruf der Dateien.
/// </summary>
public interface IOfflineVoiceManager
{
    /// <summary>Ordner der Offline-Stimme (<c>…\StudyScope\Piper</c>).</summary>
    string RootDirectory { get; }

    /// <summary>Programm dieser Plattform laut Katalog (null = keine Offline-Stimme auf dieser Plattform).</summary>
    PiperEngineInfo? Engine { get; }

    /// <summary>Windows: Visual-C++-Laufzeit vorhanden (sonst immer true).</summary>
    bool IsRuntimeAvailable { get; }

    /// <summary>Offizieller Installer der Visual-C++-Laufzeit (Windows).</summary>
    string RuntimeDownloadUrl { get; }

    /// <summary>Linux: glibc-Version dieses Systems (null = unbekannt bzw. anderes System).</summary>
    Version? SystemGlibcVersion { get; }

    bool IsEngineInstalled { get; }

    bool IsVoiceInstalled(string voiceKey);

    /// <summary>Erste installierte Stimme der Sprache (Reihenfolge aus <c>piper-voices.txt</c>), sonst null.</summary>
    PiperVoiceInfo? InstalledVoiceFor(string? language);

    /// <summary>Was zum Sprechen in <paramref name="language"/> fehlt (<see cref="OfflineVoiceProblem.None"/> = bereit).</summary>
    OfflineVoiceProblem ProblemFor(string? language);

    /// <summary>Pfad des Programms (nur gültig, wenn <see cref="IsEngineInstalled"/>).</summary>
    string EngineExecutablePath { get; }

    /// <summary>Pfad der Sprachdaten von espeak-ng neben dem Programm.</summary>
    string EspeakDataPath { get; }

    string VoiceModelPath(PiperVoiceInfo voice);

    /// <summary>Lädt das Programm herunter und entpackt es. Fehler als <see cref="Common.OfflineVoiceException"/>.</summary>
    Task InstallEngineAsync(IProgress<OfflineDownloadProgress>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>Lädt eine Stimme herunter (Modell, Konfiguration, Modellkarte). Fehler als <see cref="Common.OfflineVoiceException"/>.</summary>
    Task InstallVoiceAsync(string voiceKey, IProgress<OfflineDownloadProgress>? progress = null, CancellationToken cancellationToken = default);

    void RemoveVoice(string voiceKey);

    void RemoveEngine();

    /// <summary>Etwas wurde installiert oder entfernt.</summary>
    event Action? Changed;
}
