using System.Runtime.Versioning;
using System.Security.Cryptography;
using System.Text;
using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;

namespace StudyScope.Infrastructure.Services;

/// <summary>
/// Schutz der API-Schlüssel in den JSON-Dateien.
/// <list type="bullet">
/// <item>Windows: DPAPI (<see cref="DataProtectionScope.CurrentUser"/>), gespeichert als „ss2:dpapi:&lt;Base64&gt;“ –
/// an das Windows-Konto gebunden, auf einem anderen Computer oder unter einem anderen Konto nicht lesbar.</item>
/// <item>Linux mit Schlüsselbund: AES-256-GCM mit einem Datenschlüssel aus dem Secret Service
/// (<see cref="KeyringDataKey"/>), gespeichert als „ss2:kr:&lt;keyId&gt;:&lt;Base64(nonce ‖ chiffre ‖ tag)&gt;“. Ist
/// der Schlüsselbund gesperrt, sind solche Werte <see cref="SecretReadStatus.Locked"/> (nicht verloren).</item>
/// <item>Sonst (Rückfall): bisheriges Verfahren aus 1.2.0 (<see cref="AesEncryptionService"/>, ohne Präfix), damit
/// 1.2.0 die Werte weiter lesen kann. Nur verschleiert.</item>
/// </list>
/// Gelesen werden alle Formate: Werte aus 1.2.0 (auch mehrfach verschlüsselt), alter Klartext und „ss2:…“-Werte, die
/// 1.2.0 nach einem Wechsel zurück noch einmal verschlüsselt hat. Ein nicht lesbarer „ss2:…“-Wert wird nie als
/// Klartext ausgegeben (<see cref="SecretReadStatus.Unreadable"/>).
/// </summary>
public sealed class SecretProtector : ISecretProtector
{
    /// <summary>Präfix aller Werte ab 1.3.0 (Version 2 des Formats).</summary>
    public const string FormatPrefix = "ss2:";

    /// <summary>Präfix für DPAPI-geschützte Werte.</summary>
    public const string DpapiPrefix = FormatPrefix + "dpapi:";

    /// <summary>Präfix für Werte, deren Datenschlüssel im Linux-Schlüsselbund liegt.</summary>
    public const string KeyringPrefix = FormatPrefix + "kr:";

    // Zusätzliche Entropie für DPAPI: fest (nicht der Pfad), damit ein verschobener Benutzerdaten-Ordner lesbar bleibt
    private static readonly byte[] DpapiEntropy = Encoding.UTF8.GetBytes("StudyScope.ApiKey.v2");

    private const int NonceLength = 12;
    private const int TagLength = 16;

    // Frühere Versionen haben verschlüsselte Werte beim erneuten Speichern noch einmal verschlüsselt
    private const int MaxLegacyLayers = 10;

    private readonly SecretProtectionMethod _method;
    private readonly KeyringDataKey? _keyring;

    private SecretProtector(SecretProtectionMethod method, KeyringDataKey? keyring = null)
    {
        _method = method;
        _keyring = keyring;
    }

    /// <summary>Unter Linux mit Schlüsselbund: Rückfall, solange dieser nicht verfügbar ist.</summary>
    public SecretProtectionMethod Method => _keyring == null
        ? _method
        : _keyring.State is KeyringState.NotAvailable or KeyringState.NotUsed ? SecretProtectionMethod.Fallback : SecretProtectionMethod.Keyring;

    public bool IsKeyringLocked => Method == SecretProtectionMethod.Keyring && _keyring!.Key == null && _keyring.State == KeyringState.Locked;

    public KeyringFallbackReason FallbackReason =>
        _keyring != null && Method == SecretProtectionMethod.Fallback ? _keyring.FallbackReason : KeyringFallbackReason.None;

    /// <summary>
    /// Verfahren des Betriebssystems ohne Schlüsselbund-Zugriff: Windows DPAPI, sonst Rückfall. Unter Linux baut
    /// <c>Program.cs</c> mit <see cref="ForKeyring"/> den Schutz über den Schlüsselbund.
    /// </summary>
    public static SecretProtector ForCurrentPlatform() =>
        new(OperatingSystem.IsWindows() ? SecretProtectionMethod.WindowsAccount : SecretProtectionMethod.Fallback);

    /// <summary>Nur das bisherige Verfahren (Rückfall); Standard für Tests mit eigenem Ordner.</summary>
    public static SecretProtector Fallback() => new(SecretProtectionMethod.Fallback);

    /// <summary>Windows DPAPI.</summary>
    [SupportedOSPlatform("windows")]
    public static SecretProtector WindowsAccount() => new(SecretProtectionMethod.WindowsAccount);

    /// <summary>Linux: Datenschlüssel im Schlüsselbund; solange dieser nicht verfügbar ist, gilt der Rückfall.</summary>
    public static SecretProtector ForKeyring(KeyringDataKey keyring) => new(SecretProtectionMethod.Keyring, keyring);

    public string Protect(string plainText) =>
        TryProtect(plainText, out var stored)
            ? stored
            : throw new KeyringLockedException();

    public bool TryProtect(string plainText, out string stored)
    {
        stored = string.Empty;
        if (string.IsNullOrWhiteSpace(plainText))
            return true;

        switch (Method)
        {
            case SecretProtectionMethod.WindowsAccount when OperatingSystem.IsWindows():
                stored = DpapiPrefix + Convert.ToBase64String(DpapiProtect(Encoding.UTF8.GetBytes(plainText)));
                return true;

            case SecretProtectionMethod.Keyring:
                if (_keyring!.Key is not { } key)
                    return false; // gesperrt bzw. noch kein Datenschlüssel – nie still schwächer speichern
                stored = KeyringProtect(key, plainText);
                return true;

            default:
                stored = new AesEncryptionService().Encrypt(plainText);
                return true;
        }
    }

    public SecretReadResult Unprotect(string? stored)
    {
        if (string.IsNullOrWhiteSpace(stored))
            return SecretReadResult.Empty;

        if (stored.StartsWith(FormatPrefix, StringComparison.Ordinal))
            return UnprotectVersion2(stored);

        // Format bis 1.2.0: so oft entschlüsseln, wie es geht (mehrfach verschlüsselte Werte), sonst alter Klartext
        var value = stored;
        var layers = 0;
        while (layers < MaxLegacyLayers && AesEncryptionService.TryDecrypt(value, out var inner))
        {
            value = inner;
            layers++;
        }

        if (string.IsNullOrWhiteSpace(value))
            return SecretReadResult.Empty;

        // 1.2.0 hat einen „ss2:…“-Wert nach einem Wechsel zurück noch einmal verschlüsselt: auspacken, neu speichern
        if (value.StartsWith(FormatPrefix, StringComparison.Ordinal))
        {
            var wrapped = UnprotectVersion2(value);
            return wrapped.Status == SecretReadStatus.Ok ? wrapped with { Status = SecretReadStatus.NeedsUpgrade } : wrapped;
        }

        // Genau einmal verschlüsselt ist im Rückfall das aktuelle Format; Klartext und alles andere wird neu geschützt
        var current = Method == SecretProtectionMethod.Fallback && layers == 1;
        return new SecretReadResult(current ? SecretReadStatus.Ok : SecretReadStatus.NeedsUpgrade, value);
    }

    private SecretReadResult UnprotectVersion2(string stored)
    {
        if (stored.StartsWith(KeyringPrefix, StringComparison.Ordinal))
            return UnprotectKeyring(stored);

        if (!stored.StartsWith(DpapiPrefix, StringComparison.Ordinal))
            return SecretReadResult.Unreadable; // unbekanntes Verfahren (z. B. aus einer neueren Version)

        if (!OperatingSystem.IsWindows())
            return SecretReadResult.Unreadable;

        try
        {
            var plain = Encoding.UTF8.GetString(DpapiUnprotect(Convert.FromBase64String(stored[DpapiPrefix.Length..])));
            if (string.IsNullOrWhiteSpace(plain))
                return SecretReadResult.Unreadable;

            // Im Rückfall (nur Tests unter Windows) bleibt ein lesbarer DPAPI-Wert stehen – nie zurückstufen
            return new SecretReadResult(SecretReadStatus.Ok, plain);
        }
        catch (Exception ex) when (ex is CryptographicException or FormatException)
        {
            // Anderes Konto, anderer Computer oder beschädigt
            return SecretReadResult.Unreadable;
        }
    }

    /// <summary>
    /// „ss2:kr:…“: Ohne Schlüsselbund-Zugriff unter Windows nicht lesbar, unter Linux zurzeit nicht verfügbar
    /// (<see cref="SecretReadStatus.Locked"/>). Ohne geladenen Datenschlüssel (gesperrt, nicht erreichbar) ebenfalls
    /// Locked; ist die Sammlung offen, aber kein bzw. ein anderer Datenschlüssel da, <see cref="SecretReadStatus.Unreadable"/>.
    /// </summary>
    private SecretReadResult UnprotectKeyring(string stored)
    {
        if (_keyring == null)
            return OperatingSystem.IsLinux() ? SecretReadResult.Locked : SecretReadResult.Unreadable;

        if (_keyring.Key is not { } key)
        {
            var noKeyInOpenCollection = _keyring is { State: KeyringState.Ready };
            return noKeyInOpenCollection ? SecretReadResult.Unreadable : SecretReadResult.Locked;
        }

        var rest = stored[KeyringPrefix.Length..];
        var separator = rest.IndexOf(':');
        if (separator <= 0)
            return SecretReadResult.Unreadable;

        var keyId = rest[..separator];
        if (keyId != KeyringDataKey.KeyIdOf(key))
            return SecretReadResult.Unreadable; // Eintrag ersetzt oder von einem anderen Rechner

        try
        {
            var data = Convert.FromBase64String(rest[(separator + 1)..]);
            if (data.Length <= NonceLength + TagLength)
                return SecretReadResult.Unreadable;

            var nonce = data.AsSpan(0, NonceLength);
            var tag = data.AsSpan(data.Length - TagLength);
            var cipher = data.AsSpan(NonceLength, data.Length - NonceLength - TagLength);
            var plain = new byte[cipher.Length];
            using var aes = new AesGcm(key, TagLength);
            aes.Decrypt(nonce, cipher, tag, plain, Encoding.ASCII.GetBytes(keyId));

            var text = Encoding.UTF8.GetString(plain);
            return string.IsNullOrWhiteSpace(text) ? SecretReadResult.Unreadable : new SecretReadResult(SecretReadStatus.Ok, text);
        }
        catch (Exception ex) when (ex is CryptographicException or FormatException)
        {
            return SecretReadResult.Unreadable;
        }
    }

    private static string KeyringProtect(byte[] key, string plainText)
    {
        var keyId = KeyringDataKey.KeyIdOf(key);
        var plain = Encoding.UTF8.GetBytes(plainText);
        var data = new byte[NonceLength + plain.Length + TagLength];
        var nonce = data.AsSpan(0, NonceLength);
        RandomNumberGenerator.Fill(nonce);

        using var aes = new AesGcm(key, TagLength);
        aes.Encrypt(nonce, plain, data.AsSpan(NonceLength, plain.Length), data.AsSpan(NonceLength + plain.Length), Encoding.ASCII.GetBytes(keyId));
        return KeyringPrefix + keyId + ":" + Convert.ToBase64String(data);
    }

    [SupportedOSPlatform("windows")]
    private static byte[] DpapiProtect(byte[] data) =>
        ProtectedData.Protect(data, DpapiEntropy, DataProtectionScope.CurrentUser);

    [SupportedOSPlatform("windows")]
    private static byte[] DpapiUnprotect(byte[] data) =>
        ProtectedData.Unprotect(data, DpapiEntropy, DataProtectionScope.CurrentUser);
}
