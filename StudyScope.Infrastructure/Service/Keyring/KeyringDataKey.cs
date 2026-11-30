using System.Security.Cryptography;
using StudyScope.Core.Interfaces;
using StudyScope.Keyring;

namespace StudyScope.Infrastructure.Services;

/// <summary>
/// Datenschlüssel für die API-Schlüssel unter Linux: 32 zufällige Bytes in der Standard-Sammlung des Schlüsselbunds
/// (Secret Service), je Benutzerdaten-Ordner ein Eintrag. Nach dem ersten Abruf nur im Speicher.
/// <list type="bullet">
/// <item>Beim Start (<see cref="TryLoadAsync"/>) nie eine Abfrage: gesperrt → <see cref="KeyringState.Locked"/>.</item>
/// <item>Entsperrt bzw. angelegt wird nur vor aktiven Aktionen (<see cref="EnsureUnlockedAsync"/>, <see cref="EnsureCanStoreAsync"/>).</item>
/// <item>Nie in die flüchtige Sammlung „session“ und nie eine neue Sammlung anlegen: ohne Standard-Sammlung gilt der Rückfall.</item>
/// </list>
/// </summary>
public sealed class KeyringDataKey : IKeyAccess
{
    public const int KeyLength = 32;
    public const string ItemLabel = "StudyScope – Schutz gespeicherter API-Schlüssel";

    /// <summary>Zeitlimit je Anfrage ohne Abfrage – der Start darf nie hängen.</summary>
    public static readonly TimeSpan QuietTimeout = TimeSpan.FromSeconds(3);

    private readonly Func<CancellationToken, Task<ISecretServiceClient?>> _connect;
    private readonly IReadOnlyDictionary<string, string> _attributes;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private ISecretServiceClient? _client;
    private string? _collection;
    private byte[]? _key;

    internal KeyringDataKey(string userDataDirectory, Func<CancellationToken, Task<ISecretServiceClient?>> connect)
    {
        _attributes = KeyringItem.AttributesFor(userDataDirectory);
        _connect = connect;
    }

    /// <summary>Echter Schlüsselbund über den Sitzungs-D-Bus (nur unter Linux sinnvoll).</summary>
    public static KeyringDataKey ForUserDataDirectory(string userDataDirectory) =>
        new(userDataDirectory, async ct => OperatingSystem.IsLinux() ? await SecretServiceClient.ConnectAsync(ct) : null);

    public KeyringState State { get; private set; } = KeyringState.NotAvailable;

    public KeyringFallbackReason FallbackReason { get; private set; } = KeyringFallbackReason.NoService;

    /// <summary>Geladener Datenschlüssel; null, solange gesperrt bzw. noch keiner angelegt ist.</summary>
    internal byte[]? Key => _key;

    /// <summary>Datenschlüssel geladen bzw. angelegt.</summary>
    public bool HasKey => _key != null;

    /// <summary>Kennung des Datenschlüssels (erste 8 Hex-Zeichen von SHA-256) – erkennt einen ersetzten Eintrag.</summary>
    internal static string KeyIdOf(byte[] key) => Convert.ToHexString(SHA256.HashData(key))[..8].ToLowerInvariant();

    /// <summary>Beim Start: Zustand ermitteln und einen vorhandenen Datenschlüssel ohne Abfrage laden.</summary>
    public async Task TryLoadAsync(CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            await LoadAsync(interactive: false, create: false, cancellationToken);
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>Legt beim Start einen Datenschlüssel an, wenn das ohne Abfrage geht (für die Migration).</summary>
    public async Task<bool> TryCreateQuietlyAsync(CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            await LoadAsync(interactive: false, create: true, cancellationToken);
            return _key != null;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<bool> EnsureUnlockedAsync(CancellationToken cancellationToken = default)
    {
        if (State == KeyringState.NotAvailable || State == KeyringState.NotUsed || _key != null)
            return true;

        await _gate.WaitAsync(cancellationToken);
        try
        {
            await LoadAsync(interactive: true, create: false, cancellationToken);
            return State == KeyringState.Ready;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<bool> EnsureCanStoreAsync(CancellationToken cancellationToken = default)
    {
        if (State == KeyringState.NotAvailable || State == KeyringState.NotUsed || _key != null)
            return true;

        await _gate.WaitAsync(cancellationToken);
        try
        {
            await LoadAsync(interactive: true, create: true, cancellationToken);
            return _key != null;
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task LoadAsync(bool interactive, bool create, CancellationToken cancellationToken)
    {
        if (_key != null)
            return;

        try
        {
            // Anfragen ohne Abfrage mit Zeitlimit; die Abfrage selbst wartet auf den Benutzer (abbrechbar)
            using var quiet = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            quiet.CancelAfter(QuietTimeout);

            _client ??= await _connect(quiet.Token);
            if (_client == null)
            {
                SetNotAvailable(KeyringFallbackReason.NoService);
                return;
            }

            _collection = await _client.GetDefaultCollectionAsync(quiet.Token);
            if (_collection == null)
            {
                SetNotAvailable(KeyringFallbackReason.NoDefaultCollection);
                return;
            }

            if (await _client.IsLockedAsync(_collection, quiet.Token))
            {
                var collection = _collection;
                if (!interactive || !await WaitForUserAsync(ct => _client.UnlockAsync(collection, ct), false, cancellationToken))
                {
                    State = KeyringState.Locked;
                    return;
                }
            }

            using var afterUnlock = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            afterUnlock.CancelAfter(QuietTimeout);

            foreach (var item in await _client.SearchAsync(_collection, _attributes, afterUnlock.Token))
            {
                var secret = await _client.GetSecretAsync(item, afterUnlock.Token);
                if (secret == null)
                {
                    // Eintrag gesperrt, obwohl die Sammlung offen ist (eigene Sperre) – wie gesperrt behandeln
                    State = KeyringState.Locked;
                    return;
                }
                if (secret.Length == KeyLength)
                {
                    _key = secret;
                    State = KeyringState.Ready;
                    return;
                }
            }

            // Sammlung offen, aber (noch) kein Datenschlüssel
            State = KeyringState.Ready;
            if (!create)
                return;

            var newKey = RandomNumberGenerator.GetBytes(KeyLength);
            // Mit Abfrage darf CreateItem auf den Benutzer warten, sonst nur kurz
            var client = _client;
            var target = _collection;
            var created = interactive
                ? await WaitForUserAsync(ct => client.CreateItemAsync(target, ItemLabel, _attributes, newKey, ct), null, cancellationToken)
                : await client.CreateItemAsync(target, ItemLabel, _attributes, newKey, afterUnlock.Token);
            if (created != null)
                _key = newKey;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            // Zeitlimit: Schlüsselbund antwortet nicht
            if (State != KeyringState.Locked && _collection == null)
                SetNotAvailable(KeyringFallbackReason.NoService);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // D-Bus-Fehler (Dienst fehlt, abgestürzt, Rechte): nie den Start oder die Aktion abbrechen
            if (_collection == null)
                SetNotAvailable(KeyringFallbackReason.NoService);
        }
    }

    // ---------------- Warten auf den Benutzer (Anzeige mit „Abbrechen“) ----------------

    private CancellationTokenSource? _waitCts;

    public bool IsWaitingForUnlock { get; private set; }

    public event Action? WaitingChanged;

    public void CancelUnlock()
    {
        try { _waitCts?.Cancel(); }
        catch (ObjectDisposedException) { }
    }

    /// <summary>
    /// Ruft einen Schritt auf, der auf den Benutzer warten kann (Entsperr-Abfrage), meldet das Warten und lässt es über
    /// <see cref="CancelUnlock"/> abbrechen – Folgen wie beim Zeitlimit: <paramref name="cancelledResult"/>.
    /// </summary>
    private async Task<T> WaitForUserAsync<T>(Func<CancellationToken, Task<T>> step, T cancelledResult, CancellationToken cancellationToken)
    {
        using var wait = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _waitCts = wait;
        SetWaiting(true);
        try
        {
            return await step(wait.Token);
        }
        catch (OperationCanceledException) when (wait.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
        {
            return cancelledResult; // „Abbrechen“ in der Anzeige
        }
        finally
        {
            _waitCts = null;
            SetWaiting(false);
        }
    }

    private void SetWaiting(bool waiting)
    {
        if (IsWaitingForUnlock == waiting)
            return;
        IsWaitingForUnlock = waiting;
        WaitingChanged?.Invoke();
    }

    private void SetNotAvailable(KeyringFallbackReason reason)
    {
        State = KeyringState.NotAvailable;
        FallbackReason = reason;
    }
}
