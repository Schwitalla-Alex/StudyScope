using StudyScope.Core.Interfaces;
using StudyScope.Core.Resources;
using StudyScope.ViewModels.Resources;

namespace StudyScope.ViewModels;

/// <summary>
/// Hinweise zum Schutz der API-Schlüssel in den Einstellungen (KI-Modell, Sprachausgabe, Websuche). Versprechen nie
/// mehr als das Verfahren hält: DPAPI bindet an das Windows-Konto, der Linux-Schlüsselbund an das Linux-Konto – beide
/// schützen nicht vor Programmen im eigenen Konto.
/// </summary>
public static class KeyProtectionTexts
{
    /// <summary>Zeile unter dem Schlüsselfeld; null ohne Angabe (Tests).</summary>
    public static string? Line(IKeyProtectionInfo? info) => info?.Method switch
    {
        SecretProtectionMethod.WindowsAccount => VmStrings.KeyProtection_WindowsAccount,
        SecretProtectionMethod.Keyring => info.IsKeyringLocked ? VmStrings.KeyProtection_KeyringLocked : VmStrings.KeyProtection_Keyring,
        SecretProtectionMethod.Fallback => info.FallbackReason switch
        {
            KeyringFallbackReason.NoService => VmStrings.KeyProtection_FallbackNoService,
            KeyringFallbackReason.NoDefaultCollection => VmStrings.KeyProtection_FallbackNoDefault,
            _ => VmStrings.KeyProtection_Fallback
        },
        _ => null
    };

    /// <summary>Rückfall: Hinweis als Warnung anzeigen.</summary>
    public static bool IsFallback(IKeyProtectionInfo? info) => info?.Method == SecretProtectionMethod.Fallback;

    /// <summary>Gespeicherter Schlüssel hier nicht lesbar.</summary>
    public static string Unreadable => VmStrings.KeyProtection_Unreadable;

    /// <summary>Gespeicherter Schlüssel im gesperrten Schlüsselbund (bleibt erhalten).</summary>
    public static string Locked => VmStrings.KeyProtection_Locked;

    /// <summary>Entsperren abgebrochen bzw. gescheitert – der gespeicherte Schlüssel ist nicht verfügbar.</summary>
    public static string UnlockFailed => VmStrings.KeyProtection_UnlockFailed;

    /// <summary>Neuer Schlüssel nicht gespeichert, weil der Schlüsselbund gesperrt blieb (nie schwächer gespeichert).</summary>
    public static string NotSavedLocked => CoreStrings.Secret_KeyringLockedNotSaved;
}
