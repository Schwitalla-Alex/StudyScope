using System.ComponentModel;
using System.Runtime.CompilerServices;
using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Models;
using StudyScope.ViewModels.Resources;
using StudyScope.Core.Localization;

namespace StudyScope.ViewModels;

/// <summary>
/// Abschnitt „Sprachausgabe“ in den Einstellungen: eigener Gemini-Schlüssel (je Profil, verschlüsselt, Rückfall global),
/// Modellname und Stimmen für Gemini TTS sowie „Verbindung testen“ ohne Kosten. Die Wahl der Sprachausgabe selbst
/// (Systemstimme/Gemini), Systemstimmen und Tempo stehen im Audio-Reiter und bleiben beim Speichern erhalten.
/// </summary>
public class SpeechSettingsViewModel : INotifyPropertyChanged
{
    private readonly IStorageService _storage;
    private readonly IAudioFileSpeechService? _gemini;
    private AiConfig? _chatConfig;

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>Wird nach erfolgreichem Speichern ausgelöst (z. B. damit der Audio-Reiter neu prüft).</summary>
    public event Action? Saved;

    public SpeechSettingsViewModel(IStorageService storage, IEnumerable<ITextToSpeechService> speechServices, IKeyProtectionInfo? keyProtection = null,
        IKeyAccess? keyAccess = null)
    {
        _storage = storage;
        _gemini = speechServices.OfType<IAudioFileSpeechService>().FirstOrDefault(s => s.Provider == SpeechProviderType.GeminiTts);
        _keyProtection = keyProtection;
        _keyAccess = keyAccess ?? NoKeyring.Instance;
    }

    private readonly IKeyProtectionInfo? _keyProtection;
    private readonly IKeyAccess _keyAccess;
    private bool _geminiKeyUnreadable;
    private bool _geminiKeyLocked;

    /// <summary>Der eigene Gemini-Schlüssel liegt im gesperrten Linux-Schlüsselbund (bleibt erhalten) und es wurde kein neuer eingetragen.</summary>
    public bool GeminiKeyIsLocked => _geminiKeyLocked && string.IsNullOrWhiteSpace(GeminiApiKey);

    private bool ChatKeyIsLocked => _chatConfig is { SelectedProvider: AiProviderType.GoogleGemini, ApiKeyIsLocked: true };

    /// <summary>
    /// Vor „Verbindung testen“: Liegt ein benötigter Schlüssel im gesperrten Schlüsselbund, wird zum Entsperren
    /// aufgefordert und neu gelesen (eigener Schlüssel ins leere Feld). false = gesperrt geblieben.
    /// </summary>
    private async Task<bool> UnlockStoredKeysAsync()
    {
        if (!GeminiKeyIsLocked && !ChatKeyIsLocked)
            return true;
        if (!await _keyAccess.EnsureUnlockedAsync())
            return false;

        _chatConfig = await _storage.LoadAiConfigForProfileAsync(ProfileName) ?? await _storage.LoadAiConfigAsync();
        if (GeminiKeyIsLocked)
        {
            var settings = await _storage.LoadSpeechSettingsAsync(ProfileName) ?? new SpeechSettings();
            if (settings.GeminiApiKeyLocked)
                return false;
            _geminiKeyLocked = false;
            GeminiApiKey = settings.GeminiApiKey ?? string.Empty;
        }
        OnPropertyChanged(string.Empty);
        return !ChatKeyIsLocked;
    }

    /// <summary>Wie der Schlüssel gespeichert wird (Zeile unter dem Feld); null ohne Angabe.</summary>
    public string? KeyProtectionText => KeyProtectionTexts.Line(_keyProtection);

    /// <summary>Rückfall ohne Schutz des Betriebssystems: als Warnung zeigen.</summary>
    public bool IsKeyProtectionFallback => KeyProtectionTexts.IsFallback(_keyProtection);

    /// <summary>Der gespeicherte eigene Gemini-Schlüssel ist hier nicht lesbar und es wurde noch kein neuer eingetragen.</summary>
    public bool GeminiKeyNeedsReentry => _geminiKeyUnreadable && string.IsNullOrWhiteSpace(GeminiApiKey);

    /// <summary>
    /// Zeile „welcher Schlüssel gilt“ zeigen – nicht, wenn der eigene Schlüssel nicht lesbar ist und die Chat-KI keinen
    /// liefert: dann sagt der Hinweis „neu eintragen“ alles („Noch kein Schlüssel …“ wäre doppelt und irreführend).
    /// </summary>
    public bool ShowsKeySourceText => ChatProvidesGeminiKey || !GeminiKeyNeedsReentry;

    /// <summary>Entfernt den nicht lesbaren gespeicherten Gemini-Schlüssel (Profil und global); lesbare bleiben.</summary>
    public async Task DiscardUnreadableKeyAsync()
    {
        await _storage.DiscardUnreadableKeyAsync(StoredKeyKind.GeminiTtsKey, ProfileName);
        _geminiKeyUnreadable = false;
        OnPropertyChanged(nameof(GeminiKeyNeedsReentry));
        OnPropertyChanged(nameof(ShowsKeySourceText));
    }

    private string _profileName = "Standard";
    public string ProfileName { get => _profileName; private set { _profileName = value; OnPropertyChanged(); } }

    private string _geminiApiKey = string.Empty;
    /// <summary>Eigener Schlüssel der Sprachausgabe (nur nötig, wenn die Chat-KI nicht Gemini mit Schlüssel ist).</summary>
    public string GeminiApiKey { get => _geminiApiKey; set { _geminiApiKey = value ?? string.Empty; ClearStatus(); OnPropertyChanged(); OnPropertyChanged(nameof(KeySourceText)); OnPropertyChanged(nameof(GeminiKeyNeedsReentry)); OnPropertyChanged(nameof(ShowsKeySourceText)); } }

    private string _geminiModel = GeminiTtsInfo.DefaultModel;
    public string GeminiModel { get => _geminiModel; set { _geminiModel = value ?? string.Empty; ClearStatus(); OnPropertyChanged(); } }

    private string _voicePrimary = GeminiTtsInfo.DefaultVoicePrimary;
    public string VoicePrimary { get => _voicePrimary; set { _voicePrimary = value; OnPropertyChanged(); } }

    private string _voiceSecondary = GeminiTtsInfo.DefaultVoiceSecondary;
    public string VoiceSecondary { get => _voiceSecondary; set { _voiceSecondary = value; OnPropertyChanged(); } }

    public IReadOnlyList<string> Voices => GeminiTtsInfo.Voices;

    public static string VoiceLabel(string voice) =>
        Loc.Format(GeminiTtsInfo.IsFemaleVoice(voice) ? VmStrings.Speech_VoiceFemale : VmStrings.Speech_VoiceMale, ("voice", voice));

    /// <summary>Die Chat-KI des Profils ist Gemini mit Schlüssel – dann wird dieser Schlüssel verwendet.</summary>
    public bool ChatProvidesGeminiKey => _chatConfig is { SelectedProvider: AiProviderType.GoogleGemini } c && (!string.IsNullOrWhiteSpace(c.ApiKey) || c.ApiKeyIsLocked);

    /// <summary>Welcher Schlüssel gilt (Anzeige unter dem Eingabefeld).</summary>
    public string KeySourceText =>
        ChatProvidesGeminiKey
            ? VmStrings.Speech_KeyFromChat
            : string.IsNullOrWhiteSpace(GeminiApiKey) && !GeminiKeyIsLocked
                ? VmStrings.Speech_NoKey
                : VmStrings.Speech_OwnKey;

    public string PrivacyHint => AudioViewModel.GeminiPrivacyHint;

    private string? _statusMessage;
    public string? StatusMessage { get => _statusMessage; private set { _statusMessage = value; OnPropertyChanged(); } }

    private bool _isSuccess;
    public bool IsSuccess { get => _isSuccess; private set { _isSuccess = value; OnPropertyChanged(); } }

    private bool _isTesting;
    public bool IsTesting { get => _isTesting; private set { _isTesting = value; OnPropertyChanged(); } }

    public bool CanTestConnection => _gemini != null && !IsTesting && (ChatProvidesGeminiKey || !string.IsNullOrWhiteSpace(GeminiApiKey) || GeminiKeyIsLocked);

    private void ClearStatus()
    {
        if (StatusMessage == null) return;
        StatusMessage = null;
    }

    public async Task InitializeAsync()
    {
        ProfileName = await _storage.GetLastActiveProfileNameAsync() ?? "Standard";
        var settings = await _storage.LoadSpeechSettingsAsync(ProfileName) ?? new SpeechSettings();
        _chatConfig = await _storage.LoadAiConfigForProfileAsync(ProfileName) ?? await _storage.LoadAiConfigAsync();

        _geminiApiKey = settings.GeminiApiKey ?? string.Empty;
        _geminiKeyUnreadable = settings.GeminiApiKeyUnreadable;
        _geminiKeyLocked = settings.GeminiApiKeyLocked;
        _geminiModel = string.IsNullOrWhiteSpace(settings.GeminiModel) ? GeminiTtsInfo.DefaultModel : settings.GeminiModel;
        _voicePrimary = settings.GeminiVoicePrimary;
        _voiceSecondary = settings.GeminiVoiceSecondary;
        StatusMessage = null;
        OnPropertyChanged(string.Empty);
    }

    /// <summary>Formularwerte in eine Kopie der gespeicherten Einstellungen übernehmen (Anbieter, Systemstimmen, Tempo bleiben).</summary>
    private SpeechSettings ApplyForm(SpeechSettings settings)
    {
        var result = settings.Clone();
        result.GeminiApiKey = GeminiApiKey.Trim();
        result.GeminiModel = string.IsNullOrWhiteSpace(GeminiModel) ? GeminiTtsInfo.DefaultModel : GeminiModel.Trim();
        result.GeminiVoicePrimary = VoicePrimary;
        result.GeminiVoiceSecondary = VoiceSecondary;
        return result;
    }

    public void ResetModel() => GeminiModel = GeminiTtsInfo.DefaultModel;

    public async Task<bool> SaveAsync()
    {
        try
        {
            var current = await _storage.LoadSpeechSettingsAsync(ProfileName) ?? new SpeechSettings();
            var updated = ApplyForm(current);
            // Gesperrt geladener Schlüssel ohne neue Eingabe bleibt gespeichert, auch wenn inzwischen entsperrt ist
            updated.GeminiApiKeyLocked |= GeminiKeyIsLocked;

            // Neuer Schlüssel unter Linux nur geschützt im Schlüsselbund: bleibt er gesperrt, wird nur der Schlüssel
            // nicht gespeichert (der bisherige bleibt), die übrigen Angaben schon
            var keyNotSaved = !string.IsNullOrWhiteSpace(updated.GeminiApiKey) && !await _keyAccess.EnsureCanStoreAsync();
            if (keyNotSaved)
                KeepStoredKey(updated);

            try
            {
                await _storage.SaveSpeechSettingsAsync(ProfileName, updated);
            }
            catch (KeyringLockedException)
            {
                KeepStoredKey(updated);
                await _storage.SaveSpeechSettingsAsync(ProfileName, updated);
                keyNotSaved = true;
            }

            GeminiModel = updated.GeminiModel;
            IsSuccess = !keyNotSaved;
            StatusMessage = keyNotSaved
                ? KeyProtectionTexts.NotSavedLocked
                : Loc.Format(VmStrings.Speech_Saved, ("profile", ProfileDisplay.Name(ProfileName)));
            Saved?.Invoke();
            return !keyNotSaved;
        }
        catch (Exception ex)
        {
            IsSuccess = false;
            StatusMessage = Loc.Format(VmStrings.Common_SaveFailed, ("error", ex.Message));
            return false;
        }
    }

    /// <summary>Prüft Schlüssel und Modell mit den Formularwerten (noch ungespeichert) – kostenlos über die Modellabfrage.</summary>
    public async Task TestConnectionAsync()
    {
        if (_gemini == null || IsTesting) return;
        IsTesting = true;
        OnPropertyChanged(nameof(CanTestConnection));
        try
        {
            if (!await UnlockStoredKeysAsync())
            {
                IsSuccess = false;
                StatusMessage = KeyProtectionTexts.UnlockFailed;
                return;
            }

            var settings = ApplyForm(await _storage.LoadSpeechSettingsAsync(ProfileName) ?? new SpeechSettings());
            var message = await _gemini.TestConnectionAsync(new SpeechContext(settings, _chatConfig));
            IsSuccess = true;
            StatusMessage = message;
        }
        catch (LlmServiceException ex)
        {
            IsSuccess = false;
            StatusMessage = $"⚠️ {ex.Message}";
        }
        catch (Exception ex)
        {
            IsSuccess = false;
            StatusMessage = Loc.Format(VmStrings.Speech_TestFailed, ("error", ex.Message));
        }
        finally
        {
            IsTesting = false;
            OnPropertyChanged(nameof(CanTestConnection));
        }
    }

    private static void KeepStoredKey(SpeechSettings settings)
    {
        settings.GeminiApiKey = string.Empty;
        settings.GeminiApiKeyLocked = true;
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        if (propertyName is nameof(GeminiApiKey))
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CanTestConnection)));
    }
}
