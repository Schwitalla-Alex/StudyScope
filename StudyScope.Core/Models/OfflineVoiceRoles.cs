namespace StudyScope.Core.Models;

/// <summary>Stimmen der beiden Sprecherplätze (0 = Moderatorin bzw. Sprecherin, 1 = Experte) einer Offline-Wiedergabe.</summary>
public sealed record OfflineVoiceCast(PiperVoiceInfo First, PiperVoiceInfo Second)
{
    /// <summary>Stimme eines Sprecherplatzes (alles außer 1 = erster Platz).</summary>
    public PiperVoiceInfo ForSlot(int slot) => slot == 1 ? Second : First;

    /// <summary>Beide Rollen sprechen mit verschiedenen Stimmen.</summary>
    public bool HasTwoVoices => !string.Equals(First.Key, Second.Key, StringComparison.Ordinal);
}

/// <summary>
/// Welche Offline-Stimme welche Rolle spricht (Punkt 13). Nur der Podcast hat zwei Rollen: automatisch spricht die
/// Moderatorin mit der ersten installierten weiblichen, der Experte mit der ersten installierten männlichen Stimme der
/// Sprache; gibt es nur ein Geschlecht, spricht die Hauptstimme (erste installierte nach <c>piper-voices.txt</c>) die
/// Moderatorin und die nächste installierte den Experten. Eine gewählte Stimme (<see cref="SpeechSettings.GetOfflineVoice"/>)
/// gilt, solange sie installiert ist – sonst still die Automatik. Zusammenfassung, Briefing und Video sprechen immer mit
/// der Hauptstimme; mit nur einer Stimme sprechen beide Rollen mit ihr (wie vor Punkt 13).
/// </summary>
public static class OfflineVoiceRoles
{
    /// <param name="installed">Installierte Stimmen der Sprache in der Reihenfolge von <c>piper-voices.txt</c>.</param>
    /// <param name="settings">Einstellungen mit der Wahl je Rolle (null = automatisch).</param>
    /// <param name="language">Sprache des Inhalts.</param>
    /// <param name="twoSpeakers">Format mit zwei Rollen (Podcast).</param>
    /// <returns>null, wenn keine Stimme installiert ist.</returns>
    public static OfflineVoiceCast? Resolve(IReadOnlyList<PiperLanguageVoice> installed, SpeechSettings? settings, string? language, bool twoSpeakers)
    {
        if (installed.Count == 0)
            return null;
        var main = installed[0].Voice;
        if (!twoSpeakers)
            return new OfflineVoiceCast(main, main);

        var (first, second) = Automatic(installed);
        first = Chosen(installed, settings?.GetOfflineVoice(language, 0)) ?? first;
        second = Chosen(installed, settings?.GetOfflineVoice(language, 1)) ?? second;
        return new OfflineVoiceCast(first, second);
    }

    /// <summary>Automatische Zuordnung für den Podcast (Moderatorin, Experte).</summary>
    public static (PiperVoiceInfo Moderator, PiperVoiceInfo Expert) Automatic(IReadOnlyList<PiperLanguageVoice> installed)
    {
        if (installed.Count == 0)
            throw new ArgumentException("Keine Stimme installiert.", nameof(installed));
        var female = installed.FirstOrDefault(v => v.IsFemale);
        var male = installed.FirstOrDefault(v => !v.IsFemale);
        if (female != null && male != null)
            return (female.Voice, male.Voice);
        return (installed[0].Voice, installed.Count > 1 ? installed[1].Voice : installed[0].Voice);
    }

    private static PiperVoiceInfo? Chosen(IReadOnlyList<PiperLanguageVoice> installed, string? key) =>
        string.IsNullOrWhiteSpace(key) ? null : installed.FirstOrDefault(v => string.Equals(v.Voice.Key, key, StringComparison.Ordinal))?.Voice;
}
