namespace StudyScope.ViewModels;

/// <summary>
/// Sorgt dafür, dass immer nur eine Wiedergabe läuft: Audio-Player und Systemstimme gibt es nur einmal. Startet der
/// Audio-Reiter, wird ein laufendes Video beendet und umgekehrt.
/// </summary>
public sealed class PlaybackCoordinator
{
    public const string AudioParticipant = "audio";
    public const string VideoParticipant = "video";

    private readonly Dictionary<string, (Func<bool> IsPlaying, Func<Task> Stop, Func<Task>? Release)> _participants = new();

    /// <summary>
    /// Meldet einen Teilnehmer an (gleicher Name ersetzt die alte Anmeldung). <paramref name="release"/> beendet zusätzlich
    /// alles, was Dateien der Offline-Stimme offen hält (laufendes Programm, erzeugte Stücke).
    /// </summary>
    public void Register(string name, Func<bool> isPlaying, Func<Task> stop, Func<Task>? release = null) =>
        _participants[name] = (isPlaying, stop, release);

    /// <summary>
    /// Beendet alle Wiedergaben und gibt die Offline-Stimme frei – vor „Stimme entfernen“ bzw. „Programm aktualisieren“,
    /// damit kein laufendes Programm Dateien sperrt und keine Wiedergabe auf eine gelöschte Stimme zugreift.
    /// </summary>
    public async Task StopAllAsync()
    {
        foreach (var (_, participant) in _participants.ToList())
        {
            try
            {
                if (participant.Release != null) await participant.Release();
                else if (participant.IsPlaying()) await participant.Stop();
            }
            catch { /* Stopp ist immer erlaubt */ }
        }
    }

    /// <summary>Beendet die Wiedergabe aller anderen Teilnehmer, die gerade spielen.</summary>
    public async Task StopOthersAsync(string name)
    {
        foreach (var (other, participant) in _participants.ToList())
        {
            if (other == name || !participant.IsPlaying()) continue;
            try { await participant.Stop(); }
            catch { /* Stopp ist immer erlaubt */ }
        }
    }
}
