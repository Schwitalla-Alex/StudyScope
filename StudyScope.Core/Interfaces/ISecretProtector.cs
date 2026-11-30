namespace StudyScope.Core.Interfaces;

/// <summary>Wie gespeicherte API-Schlüssel geschützt werden.</summary>
public enum SecretProtectionMethod
{
    /// <summary>Rückfall: bisheriges Verfahren mit fest abgeleitetem Schlüssel (nur verschleiert, Format wie 1.2.0).</summary>
    Fallback,

    /// <summary>Windows DPAPI (CurrentUser): an das Windows-Konto gebunden.</summary>
    WindowsAccount,

    /// <summary>Linux: Datenschlüssel im Schlüsselbund (Secret Service), Werte AES-GCM in den Dateien.</summary>
    Keyring
}

/// <summary>Zustand des Linux-Schlüsselbunds für StudyScope.</summary>
public enum KeyringState
{
    /// <summary>Kein Schlüsselbund im Spiel (Windows, Rückfall, Tests).</summary>
    NotUsed,

    /// <summary>Kein Secret Service, keine Standard-Sammlung oder keine Antwort – Rückfall.</summary>
    NotAvailable,

    /// <summary>Standard-Sammlung gesperrt bzw. Datenschlüssel noch nicht geladen; entsperrt wird nur bei einer aktiven Aktion.</summary>
    Locked,

    /// <summary>Datenschlüssel geladen.</summary>
    Ready
}

/// <summary>
/// Zugang zu den gespeicherten Schlüsseln vor einer aktiven Aktion (Speichern, Chatfrage bzw. KI-Erzeugung,
/// „Verbindung testen“). Nur hier darf der Linux-Schlüsselbund zum Entsperren auffordern – beim Start und bei
/// passiven Anzeigen nie.
/// </summary>
public interface IKeyAccess
{
    KeyringState State { get; }

    /// <summary>
    /// Stellt sicher, dass gespeicherte Schlüssel gelesen und neue gespeichert werden können; fordert bei gesperrtem
    /// Schlüsselbund zum Entsperren auf. false = gesperrt geblieben (abgebrochen oder Fehler). Ohne Schlüsselbund
    /// (Windows, Rückfall) sofort true.
    /// </summary>
    Task<bool> EnsureUnlockedAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Wie <see cref="EnsureUnlockedAsync"/> und legt bei Bedarf den Datenschlüssel im Schlüsselbund an – vor dem
    /// Speichern eines neuen Schlüssels. false = neuer Schlüssel kann nicht geschützt gespeichert werden.
    /// </summary>
    Task<bool> EnsureCanStoreAsync(CancellationToken cancellationToken = default);

    /// <summary>Wartet gerade auf das Entsperren (Abfrage des Schlüsselbunds offen) – für die Anzeige mit „Abbrechen“.</summary>
    bool IsWaitingForUnlock => false;

    /// <summary>Wird ausgelöst, wenn <see cref="IsWaitingForUnlock"/> wechselt (aus einem beliebigen Thread).</summary>
    event Action? WaitingChanged { add { } remove { } }

    /// <summary>Bricht das Warten ab: Die Abfrage wird zurückgezogen, Folgen wie beim Zeitlimit (gesperrt geblieben).</summary>
    void CancelUnlock() { }
}

/// <summary>Ohne Schlüsselbund (Windows, Rückfall, Tests): immer bereit.</summary>
public sealed class NoKeyring : IKeyAccess
{
    public static readonly NoKeyring Instance = new();

    public KeyringState State => KeyringState.NotUsed;

    public Task<bool> EnsureUnlockedAsync(CancellationToken cancellationToken = default) => Task.FromResult(true);

    public Task<bool> EnsureCanStoreAsync(CancellationToken cancellationToken = default) => Task.FromResult(true);
}

/// <summary>Ergebnis beim Lesen eines gespeicherten Schlüssels.</summary>
public enum SecretReadStatus
{
    /// <summary>Kein Schlüssel gespeichert.</summary>
    Empty,

    /// <summary>Gelesen, bereits im aktuellen Verfahren gespeichert.</summary>
    Ok,

    /// <summary>Gelesen, aber in einem älteren bzw. schwächeren Format gespeichert (beim nächsten Speichern neu schützen).</summary>
    NeedsUpgrade,

    /// <summary>Nicht lesbar (anderes Konto oder anderer Computer, unbekanntes Format, beschädigt). Der Wert ist leer.</summary>
    Unreadable,

    /// <summary>
    /// Im Linux-Schlüsselbund geschützt, der Schlüsselbund ist aber gesperrt bzw. nicht erreichbar. Der Wert ist leer;
    /// der gespeicherte Wert bleibt erhalten (nicht verloren, nur zurzeit nicht verfügbar).
    /// </summary>
    Locked
}

/// <summary>Gelesener Schlüssel: <see cref="Value"/> ist Klartext bzw. bei <see cref="SecretReadStatus.Unreadable"/> leer.</summary>
public readonly record struct SecretReadResult(SecretReadStatus Status, string Value)
{
    public static SecretReadResult Empty => new(SecretReadStatus.Empty, string.Empty);
    public static SecretReadResult Unreadable => new(SecretReadStatus.Unreadable, string.Empty);
    public static SecretReadResult Locked => new(SecretReadStatus.Locked, string.Empty);
}

/// <summary>Grund für den Rückfall unter Linux (für den Hinweis in den Einstellungen).</summary>
public enum KeyringFallbackReason
{
    /// <summary>Kein Rückfall bzw. kein Linux.</summary>
    None,

    /// <summary>Kein Schlüsselbund-Dienst (Secret Service) erreichbar.</summary>
    NoService,

    /// <summary>Dienst vorhanden, aber kein Standard-Schlüsselbund eingerichtet.</summary>
    NoDefaultCollection
}

/// <summary>Nur die Angabe, wie Schlüssel geschützt werden (für Hinweise in den Einstellungen).</summary>
public interface IKeyProtectionInfo
{
    SecretProtectionMethod Method { get; }

    /// <summary>Linux-Schlüsselbund zurzeit gesperrt (nur bei <see cref="SecretProtectionMethod.Keyring"/>).</summary>
    bool IsKeyringLocked => false;

    /// <summary>Warum unter Linux der Rückfall gilt.</summary>
    KeyringFallbackReason FallbackReason => KeyringFallbackReason.None;
}

/// <summary>
/// Schützt API-Schlüssel für die Speicherung in den JSON-Dateien. Im Speicher sind Schlüssel immer Klartext.
/// Gespeicherte Werte tragen ein Präfix mit Verfahren und Version (z. B. „ss2:dpapi:…“); Werte ohne Präfix stammen
/// aus 1.2.0 (bzw. aus dem Rückfall) oder sind alter Klartext.
/// </summary>
public interface ISecretProtector : IKeyProtectionInfo
{
    /// <summary>Schützt einen Klartext-Schlüssel; leer bleibt leer.</summary>
    string Protect(string plainText);

    /// <summary>
    /// Wie <see cref="Protect"/>, aber false, wenn gerade nicht geschützt werden kann (Linux-Schlüsselbund gesperrt) –
    /// dann wird nie still in einem schwächeren Verfahren gespeichert.
    /// </summary>
    bool TryProtect(string plainText, out string stored)
    {
        stored = Protect(plainText);
        return true;
    }

    /// <summary>Liest einen gespeicherten Wert. Ein nicht lesbarer Wert wird nie als Klartext zurückgegeben.</summary>
    SecretReadResult Unprotect(string? stored);
}
