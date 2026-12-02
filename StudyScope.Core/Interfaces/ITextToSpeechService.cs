using StudyScope.Core.Localization;
using StudyScope.Core.Models;
using StudyScope.Core.Resources;

namespace StudyScope.Core.Interfaces;

/// <summary>Ergebnis der Verfügbarkeitsprüfung einer Sprachausgabe.</summary>
public enum SpeechAvailabilityStatus
{
    /// <summary>Prüfung läuft noch (z. B. Oberfläche noch nicht geladen).</summary>
    Checking,

    Ready,

    /// <summary>Nutzbar, aber mit Einschränkung (z. B. keine Stimme für die Sprache installiert).</summary>
    ReadyWithWarning,

    Unavailable
}

/// <summary>Status samt deutschem Hinweistext (Grund und was zu tun ist).</summary>
public sealed record SpeechAvailability(SpeechAvailabilityStatus Status, string Message, string? Hint = null)
{
    public bool IsAvailable => Status is SpeechAvailabilityStatus.Ready or SpeechAvailabilityStatus.ReadyWithWarning;

    /// <summary>Nicht verfügbar, weil ein Update nötig ist (Offline-Stimme: älterer Programmstand) – Knopf „aktualisieren“ statt „einrichten“.</summary>
    public bool NeedsUpdate { get; init; }

    public static SpeechAvailability Checking(string? message = null) => new(SpeechAvailabilityStatus.Checking, message ?? CoreStrings.Speech_CheckingDefault);
    public static SpeechAvailability Ready(string message) => new(SpeechAvailabilityStatus.Ready, message);
    public static SpeechAvailability Warning(string message, string? hint = null) => new(SpeechAvailabilityStatus.ReadyWithWarning, message, hint);
    public static SpeechAvailability Unavailable(string message, string? hint = null) => new(SpeechAvailabilityStatus.Unavailable, message, hint);
}

/// <summary>Eine auswählbare Stimme.</summary>
/// <param name="Id">Kennung (bei der Systemstimme die voiceURI).</param>
/// <param name="IsLocal">Läuft offline auf dem Rechner (bei Online-Stimmen geht der Text an den Hersteller).</param>
public sealed record SpeechVoice(string Id, string Name, string Language, bool IsLocal = true, bool IsDefault = false)
{
    /// <summary>Spricht die Stimme diese Sprache? Vergleicht den Sprachteil („en-GB“ passt zu „en“).</summary>
    public bool Matches(string? language) => SpeechLanguage.Matches(Language, language);
}

/// <summary>
/// Was zur Verfügbarkeitsprüfung und Erzeugung gebraucht wird: Einstellungen der Sprachausgabe, Chat-KI des Profils
/// und die Sprache des vorzulesenden Inhalts (Code „de“, „en“; null = Deutsch wie vor 3c-3, siehe <see cref="SpeechLanguage"/>).
/// <paramref name="TwoSpeakers"/>: Inhalt mit zwei Rollen (Podcast) – die Offline-Stimme spricht sie dann mit zwei Stimmen
/// (<see cref="OfflineVoiceRoles"/>); sonst gilt die Hauptstimme der Sprache. <paramref name="OfflineVoiceKey"/>: nur für die
/// Probe einer bestimmten installierten Offline-Stimme (Einstellungen); null = Rollen wie oben.
/// </summary>
public sealed record SpeechContext(SpeechSettings Settings, AiConfig? ChatConfig, string? Language = null, bool TwoSpeakers = false,
    string? OfflineVoiceKey = null);

/// <summary>
/// Sprachausgabe für Audio-Beiträge. Mehrere Anbieter (Systemstimme, Gemini TTS, …); der Reiter wählt je Profil einen aus.
/// Die Verfügbarkeit wird VOR dem Abspielen/Erzeugen geprüft, damit Knöpfe deaktiviert und begründet werden können.
/// </summary>
public interface ITextToSpeechService
{
    SpeechProviderType Provider { get; }

    /// <summary>Anzeigename in der Auswahl, z. B. „Systemstimme (kostenlos, offline)“.</summary>
    string DisplayName { get; }

    /// <summary>Kann direkt abspielen (ohne Datei)?</summary>
    bool SupportsLivePlayback { get; }

    /// <summary>Kann eine Audiodatei erzeugen (Export)?</summary>
    bool SupportsFileExport { get; }

    /// <summary>Der Text geht zum Erzeugen an einen Cloud-Dienst (Datenschutzhinweis, „wird an … übertragen“).</summary>
    bool SendsTextToCloud => false;

    /// <summary>Das Erzeugen kann Kosten verursachen (Kostenschätzung vor dem Erzeugen).</summary>
    bool HasCosts => false;

    Task<SpeechAvailability> GetAvailabilityAsync(SpeechContext context, CancellationToken cancellationToken = default);

    /// <summary>Verfügbare Stimmen (alle Sprachen; die Reihenfolge je Sprache bestimmt <c>SystemVoiceRules.Order</c>).</summary>
    Task<IReadOnlyList<SpeechVoice>> GetVoicesAsync(CancellationToken cancellationToken = default);
}

/// <summary>Sprachausgabe, die Text direkt vorliest (Systemstimme); ein Segment nach dem anderen.</summary>
public interface ILiveSpeechService : ITextToSpeechService
{
    /// <summary>
    /// Spricht einen Text und kehrt zurück, wenn er zu Ende gesprochen ist (true) oder durch <see cref="StopAsync"/>
    /// bzw. ein neues <see cref="SpeakAsync"/> abgebrochen wurde (false). Fehler kommen als Ausnahme mit deutscher Meldung.
    /// </summary>
    /// <param name="voiceId">Kennung der Stimme; leer = Standardstimme der Sprache.</param>
    /// <param name="rate">Geschwindigkeit, 1 = normal.</param>
    /// <param name="language">Sprache des Textes (Code „de“, „en“); bestimmt die Standardstimme und die Aussprache.</param>
    Task<bool> SpeakAsync(string text, string voiceId, double rate, string? language, CancellationToken cancellationToken = default);

    Task PauseAsync();
    Task ResumeAsync();
    Task StopAsync();
}

/// <summary>Fortschritt beim Erzeugen einer Audiodatei (Teil x von y).</summary>
public sealed record SpeechSynthesisProgress(int CompletedParts, int TotalParts)
{
    public double Fraction => TotalParts <= 0 ? 0 : Math.Clamp(CompletedParts / (double)TotalParts, 0, 1);
}

/// <summary>Ergebnis einer erzeugten Audiodatei: Dauer und Startzeit je Segment (für Hervorhebung und Springen).</summary>
public sealed record AudioFileResult(double DurationSeconds, IReadOnlyList<double> SegmentStartSeconds, string CreatedWith);

/// <summary>Sprachausgabe, die eine Audiodatei erzeugt (Gemini TTS, später weitere).</summary>
public interface IAudioFileSpeechService : ITextToSpeechService
{
    /// <summary>
    /// Erzeugt die Audiodatei (WAV) für das ganze Skript. Die Datei entsteht erst am Ende vollständig (über eine
    /// temporäre Datei); bei Abbruch oder Fehler bleibt keine halbe Datei zurück und eine vorhandene Datei unverändert.
    /// Fehler kommen als <see cref="Common.LlmServiceException"/> mit deutscher Meldung samt Handlungsempfehlung.
    /// </summary>
    Task<AudioFileResult> SynthesizeToFileAsync(AudioSummary summary, SpeechContext context, string filePath,
        IProgress<SpeechSynthesisProgress>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>Prüft Schlüssel und Modell ohne kostenpflichtigen Aufruf; liefert eine Erfolgsmeldung, sonst Ausnahme.</summary>
    Task<string> TestConnectionAsync(SpeechContext context, CancellationToken cancellationToken = default);
}

/// <summary>
/// Sprachausgabe ohne eigene Live-Stimme, die trotzdem ohne Audiodatei vorlesen kann: Sie erzeugt das Skript Stück für
/// Stück als kurze WAV-Dateien, die nacheinander über <see cref="IAudioQueuePlayer"/> abgespielt werden (Offline-Stimme).
/// </summary>
public interface ISegmentSpeechService : ITextToSpeechService
{
    /// <summary>
    /// Öffnet eine Sitzung für die Sprache des Inhalts. Fehlt Programm oder Stimme, kommt eine
    /// <see cref="Common.LlmServiceException"/> mit Meldung und Handlungsempfehlung.
    /// </summary>
    Task<ISpeechPieceSession> OpenSessionAsync(SpeechContext context, CancellationToken cancellationToken = default);
}

/// <summary>Ein erzeugtes Stück: 16-Bit-PCM-WAV (vollständige Größenangaben) und seine Dauer.</summary>
public sealed record SpeechPiece(string FilePath, double DurationSeconds);

/// <summary>
/// Sitzung einer abschnittsweisen Wiedergabe. Erzeugte Stücke bleiben bis <see cref="IAsyncDisposable.DisposeAsync"/>
/// erhalten (gleicher Text und gleiche Pause → dieselbe Datei, ohne neue Erzeugung). Aufrufe nacheinander, nicht parallel.
/// </summary>
public interface ISpeechPieceSession : IAsyncDisposable
{
    /// <summary>Sprache der Sitzung (Code wie „de“).</summary>
    string Language { get; }

    /// <summary>
    /// Erzeugt ein Stück (bzw. liefert es aus dem Zwischenspeicher) mit <paramref name="trailingSilenceSeconds"/> Stille
    /// am Ende. Abbruch beendet die laufende Erzeugung (<see cref="OperationCanceledException"/>); Fehler kommen als
    /// <see cref="Common.LlmServiceException"/>.
    /// </summary>
    Task<SpeechPiece> SynthesizeAsync(string text, double trailingSilenceSeconds, CancellationToken cancellationToken = default);

    /// <summary>
    /// Wie <see cref="SynthesizeAsync(string, double, CancellationToken)"/> für einen Sprecherplatz (0 = Moderatorin bzw.
    /// Sprecherin, 1 = Experte). Sitzungen mit nur einer Stimme sprechen jeden Platz mit ihr.
    /// </summary>
    Task<SpeechPiece> SynthesizeAsync(string text, double trailingSilenceSeconds, int speakerSlot, CancellationToken cancellationToken = default) =>
        SynthesizeAsync(text, trailingSilenceSeconds, cancellationToken);

    /// <summary>
    /// Ein Stück nur aus Stille (Folie ohne Sprechtext im Video), im Format der Stimme – ohne Aufruf des Programms.
    /// Gleiche Dauer → dieselbe Datei.
    /// </summary>
    Task<SpeechPiece> SilenceAsync(double seconds, CancellationToken cancellationToken = default);

    /// <summary>Beendet das Programm im Hintergrund (Speicher frei); erzeugte Stücke bleiben, die nächste Erzeugung startet es neu.</summary>
    Task ReleaseEngineAsync();
}

/// <summary>Meldungen der Warteschlange des Players.</summary>
public enum AudioQueueEventKind
{
    /// <summary>Ein Stück beginnt zu spielen.</summary>
    Started,

    /// <summary>Ein Stück ist zu Ende gespielt.</summary>
    Finished,

    /// <summary>Das vorige Stück ist zu Ende, das nächste ist noch nicht da – die Warteschlange wartet.</summary>
    Starved,

    /// <summary>Die WebView verweigert das Abspielen ohne Benutzergeste.</summary>
    Blocked,

    /// <summary>Das Stück ließ sich nicht abspielen.</summary>
    Error
}

/// <summary>Meldung der Warteschlange: Sitzung (verspätete Meldungen älterer Sitzungen werden ignoriert) und Stück.</summary>
public sealed record AudioQueueEvent(int Session, int Piece, AudioQueueEventKind Kind);

/// <summary>
/// Spielt Stücke lückenlos nacheinander: Das nächste Stück wird während des aktuellen übergeben und vorgeladen, beim Ende
/// wechselt der Player selbst (ohne Umweg über .NET). Pause, Weiter, Stopp und Tempo wie bei <see cref="IAudioFilePlayer"/>.
/// </summary>
public interface IAudioQueuePlayer
{
    bool IsReady { get; }

    /// <summary>Beginnt eine neue Warteschlange (eine laufende Wiedergabe oder Warteschlange endet).</summary>
    Task BeginQueueAsync(int session, double rate);

    /// <summary>Hängt ein Stück an; wartet die Warteschlange gerade, spielt es sofort.</summary>
    Task EnqueueAsync(int session, int piece, string filePath);

    Task PauseAsync();
    Task ResumeAsync();
    Task StopAsync();
    Task SetRateAsync(double rate);

    event Action<AudioQueueEvent>? QueueEvent;
}

/// <summary>
/// Spielt eine Audiodatei ab (in der Oberfläche über ein HTML-Audio-Element). Die Position meldet der Player über
/// <see cref="PositionChanged"/>; so kann das ViewModel den gerade gesprochenen Abschnitt hervorheben.
/// </summary>
public interface IAudioFilePlayer
{
    /// <summary>Ob der Player einsatzbereit ist (Oberfläche geladen).</summary>
    bool IsReady { get; }

    /// <summary>Lädt die Datei (falls nicht schon geladen) und spielt ab der Position <paramref name="startSeconds"/>.</summary>
    Task PlayAsync(string filePath, double startSeconds, double rate);

    Task PauseAsync();
    Task ResumeAsync();
    Task StopAsync();
    Task SetRateAsync(double rate);

    /// <summary>Position in Sekunden; <c>Ended</c> = Datei zu Ende gespielt.</summary>
    event Action<double, bool>? PositionChanged;
}
