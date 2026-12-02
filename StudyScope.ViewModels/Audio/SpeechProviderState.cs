using StudyScope.Core.Interfaces;
using StudyScope.Core.Models;
using StudyScope.ViewModels.Resources;
using StudyScope.Core.Localization;

namespace StudyScope.ViewModels.Audio;

/// <summary>
/// Gemeinsame Sprachausgabe-Logik für die Reiter „Audio“ und „Video“: Einstellungen und Chat-KI des Profils laden,
/// Verfügbarkeit aller Anbieter prüfen, Anbieter wählen (nicht verfügbare sind gesperrt), Stimmen der Systemstimme je
/// Sprecherrolle zuordnen und Begründungen für deaktivierte Knöpfe liefern. Alles gilt für die Sprache des gewählten
/// Inhalts (<see cref="Language"/>, gesetzt über <see cref="SetContentAsync"/>). Hält keine Oberfläche; Änderungen
/// werden über <see cref="Changed"/> gemeldet.
/// </summary>
public sealed class SpeechProviderState
{
    public static string LocalAiHint => VmStrings.Speech_LocalAiHint;

    public static string GeminiPrivacyHint => VmStrings.Speech_PrivacyHint;

    /// <summary>
    /// „Kein Dateiexport mit der Systemstimme“: nennt die Offline-Stimme nur, wenn sie auf diesem System angeboten wird,
    /// sonst nur Gemini TTS.
    /// </summary>
    public static string NoFileExportHintFor(bool offlineVoiceAvailable) =>
        offlineVoiceAvailable ? VmStrings.Speech_NoFileExportHintOffline : VmStrings.Speech_NoFileExportHint;

    private readonly IStorageService _storage;
    private readonly IReadOnlyList<ITextToSpeechService> _services;
    private readonly Dictionary<SpeechProviderType, SpeechAvailability> _availability = new();
    private IReadOnlyList<SpeechVoice> _systemVoices = Array.Empty<SpeechVoice>();

    public SpeechProviderState(IStorageService storage, IEnumerable<ITextToSpeechService> services)
    {
        _storage = storage;
        _services = services.ToList();
    }

    /// <summary>Etwas an Einstellungen, Verfügbarkeit oder Stimmen hat sich geändert.</summary>
    public event Action? Changed;

    public string ProfileName { get; private set; } = string.Empty;
    public SpeechSettings Settings { get; private set; } = new();
    public AiConfig? ChatConfig { get; private set; }
    public SpeechContext Context => new(Settings, ChatConfig, Language);

    /// <summary>Zugang zum Linux-Schlüsselbund (entsperrt nur vor Erzeugen bzw. „Verbindung testen“).</summary>
    public IKeyAccess KeyAccess { get; set; } = NoKeyring.Instance;

    /// <summary>Der Gemini-Schlüssel (Chat-KI oder eigener) liegt im gesperrten Schlüsselbund.</summary>
    public bool IsGeminiKeyLocked =>
        ChatConfig is { SelectedProvider: AiProviderType.GoogleGemini, ApiKeyIsLocked: true } || Settings.GeminiApiKeyIsLocked;

    /// <summary>
    /// Vor einer aktiven Aktion mit Gemini TTS (Erzeugen, „Verbindung testen“): Liegt der Schlüssel im gesperrten
    /// Schlüsselbund, wird zum Entsperren aufgefordert und danach neu geladen.
    /// </summary>
    public async Task EnsureKeyUnlockedAsync(CancellationToken cancellationToken = default)
    {
        if (SelectedProvider == SpeechProviderType.GeminiTts && IsGeminiKeyLocked && await KeyAccess.EnsureUnlockedAsync(cancellationToken))
            await ReloadAsync(OutputSetting);
    }

    /// <summary>Einstellung „Sprache der KI-Ergebnisse“ des Profils (Rückfall für Inhalte ohne erkennbare Sprache).</summary>
    public string? OutputSetting { get; private set; }

    /// <summary>
    /// Sprache, in der vorgelesen wird (Code „de“, „en“): die des gewählten Beitrags bzw. Videos, ohne Auswahl die
    /// Ergebnissprache des Profils (<see cref="SpeechLanguage.For"/>).
    /// </summary>
    public string Language { get; private set; } = SpeechLanguage.Default;

    private string? _contentLanguage;
    private IReadOnlyList<string> _contentTexts = Array.Empty<string>();

    /// <summary>
    /// Setzt den vorzulesenden Inhalt (gespeicherte Sprache und Texte; null/leer = keine Auswahl) und prüft die
    /// Verfügbarkeit neu, wenn sich dadurch die Sprache ändert (z. B. keine englische Stimme installiert).
    /// </summary>
    public async Task SetContentAsync(string? storedLanguage, IEnumerable<string> texts)
    {
        _contentLanguage = storedLanguage;
        _contentTexts = texts.ToList();
        if (UpdateLanguage() && _availability.Count > 0)
            await RefreshAvailabilityAsync();
    }

    private bool UpdateLanguage()
    {
        var language = SpeechLanguage.For(_contentLanguage, _contentTexts, OutputSetting);
        if (string.Equals(language, Language, StringComparison.OrdinalIgnoreCase))
            return false;
        Language = language;
        Changed?.Invoke();
        return true;
    }

    /// <summary>Alle Anbieter (auch nicht verfügbare – sie werden ausgegraut angezeigt).</summary>
    public IReadOnlyList<ITextToSpeechService> Services => _services;

    /// <summary>Die Offline-Stimme ist registriert (nur, wenn es für dieses System ein Programm gibt).</summary>
    public bool OffersOfflineVoice => _services.Any(s => s.Provider == SpeechProviderType.Piper);

    /// <summary>Hinweis zum Dateiexport mit der Systemstimme, passend zu den angebotenen Sprachausgaben.</summary>
    public string NoFileExportHint => NoFileExportHintFor(OffersOfflineVoice);

    public SpeechProviderType SelectedProvider => Settings.Provider;
    public ITextToSpeechService? CurrentService => _services.FirstOrDefault(s => s.Provider == SelectedProvider);

    /// <summary>Stimmen der Systemstimme, Stimmen der <see cref="Language"/> und Offline-Stimmen zuerst.</summary>
    public IReadOnlyList<SpeechVoice> SystemVoices => SystemVoiceRules.Order(_systemVoices, Language);

    /// <summary>Chat-KI des Profils ist lokal (Ollama/LM Studio).</summary>
    public bool IsLocalChatAi => ChatConfig?.SelectedProvider is AiProviderType.OllamaLocal or AiProviderType.LmStudioLocal;

    /// <summary>Datenschutzhinweis nur, wenn die gewählte Sprachausgabe den Text an einen Cloud-Dienst schickt.</summary>
    public bool ShowPrivacyHint => CurrentService?.SendsTextToCloud == true;

    /// <summary>Die gewählte Sprachausgabe arbeitet lokal und erzeugt eine Datei (Offline-Stimme): Text bleibt auf dem Gerät.</summary>
    public bool TextStaysLocal => CurrentService is { SendsTextToCloud: false, SupportsFileExport: true };

    /// <summary>Lädt Einstellungen der Sprachausgabe, Chat-KI und Ergebnissprache des Profils.</summary>
    public async Task LoadAsync(string profileName, string? outputSetting = null)
    {
        ProfileName = profileName;
        Settings = await _storage.LoadSpeechSettingsAsync(profileName) ?? new SpeechSettings();
        ChatConfig = await _storage.LoadAiConfigForProfileAsync(profileName) ?? await _storage.LoadAiConfigAsync();
        OutputSetting = outputSetting;
        _contentLanguage = null;
        _contentTexts = Array.Empty<string>();
        UpdateLanguage();
        Changed?.Invoke();
    }

    /// <summary>
    /// Liest Einstellungen, Chat-KI und Ergebnissprache neu (z. B. nach dem Schließen der Einstellungen); bisherige
    /// Werte bleiben, wenn nichts gespeichert ist.
    /// </summary>
    public async Task ReloadAsync(string? outputSetting = null)
    {
        Settings = await _storage.LoadSpeechSettingsAsync(ProfileName) ?? Settings;
        ChatConfig = await _storage.LoadAiConfigForProfileAsync(ProfileName) ?? await _storage.LoadAiConfigAsync();
        OutputSetting = outputSetting ?? OutputSetting;
        UpdateLanguage();
        Changed?.Invoke();
    }

    public SpeechAvailability AvailabilityOf(SpeechProviderType provider) =>
        _availability.TryGetValue(provider, out var a)
            ? a
            : _services.Any(s => s.Provider == provider)
                ? SpeechAvailability.Checking()
                : SpeechAvailability.Unavailable(VmStrings.Speech_NotIncluded);

    public SpeechAvailability CurrentAvailability => AvailabilityOf(SelectedProvider);

    /// <summary>Auswählbar ist ein Anbieter, der verfügbar ist oder noch geprüft wird (der aktuelle bleibt immer gewählt).</summary>
    public bool CanSelectProvider(SpeechProviderType provider) =>
        provider == SelectedProvider || AvailabilityOf(provider).Status != SpeechAvailabilityStatus.Unavailable;

    /// <summary>Prüft alle Anbieter (vor dem Abspielen/Erzeugen, damit Knöpfe vorab deaktiviert werden können).</summary>
    public async Task RefreshAvailabilityAsync()
    {
        var context = Context;
        foreach (var service in _services)
        {
            try
            {
                _availability[service.Provider] = await service.GetAvailabilityAsync(context);
                if (service is ILiveSpeechService && service.Provider == SpeechProviderType.SystemVoice)
                    _systemVoices = await service.GetVoicesAsync();
            }
            catch (Exception ex)
            {
                _availability[service.Provider] = SpeechAvailability.Unavailable(Loc.Format(VmStrings.Speech_CheckFailed, ("error", ex.Message)));
            }
        }

        Changed?.Invoke();
    }

    /// <summary>Wählt den Anbieter (nur auswählbare) und speichert; true = geändert.</summary>
    public async Task<bool> SetProviderAsync(SpeechProviderType provider)
    {
        if (provider == SelectedProvider || !CanSelectProvider(provider)) return false;
        Settings.Provider = provider;
        await SaveAsync();
        Changed?.Invoke();
        return true;
    }

    /// <summary>Gewählte Systemstimme für Sprecher 1 (0) bzw. 2 (1) in der aktuellen <see cref="Language"/>; leer = automatisch.</summary>
    public string ChosenSystemVoice(int speakerIndex) => Settings.GetSystemVoice(Language, speakerIndex);

    /// <summary>Stimme der Systemstimme für Sprecher 1 (0) bzw. 2 (1) – gemerkt je Sprache des Inhalts; leer = automatisch.</summary>
    public async Task SetSystemVoiceAsync(int speakerIndex, string voiceId)
    {
        Settings.SetSystemVoice(Language, speakerIndex, voiceId);
        await SaveAsync();
        Changed?.Invoke();
    }

    /// <summary>Setzt das Tempo (begrenzt, auf 2 Stellen gerundet) und speichert; true = geändert.</summary>
    public async Task<bool> SetRateAsync(double rate)
    {
        var clamped = Math.Round(SpeechSettings.ClampRate(rate), 2);
        if (Math.Abs(clamped - Settings.Rate) < 0.001) return false;
        Settings.Rate = clamped;
        await SaveAsync();
        return true;
    }

    /// <summary>Speichert die Einstellungen der Sprachausgabe (Fehler als Ausnahme).</summary>
    public Task SaveAsync() => _storage.SaveSpeechSettingsAsync(ProfileName, Settings);

    /// <summary>
    /// Gewählte Stimme eines Sprechers (bei automatischer Wahl die tatsächlich verwendete): passend zur Rolle
    /// (Moderatorin/Sprecherin weiblich, Experte männlich), soweit installiert; Sprecher 2 möglichst andere Stimme.
    /// </summary>
    public string VoiceForSpeakerIndex(int speakerIndex, IReadOnlyList<string> roles)
    {
        var primary = SystemVoiceRules.ResolveVoice(SystemVoices, ChosenSystemVoice(0), 0, null,
            SystemVoiceRules.SpeakerGender(RoleName(roles, 0)), Language);
        return speakerIndex == 0
            ? primary
            : SystemVoiceRules.ResolveVoice(SystemVoices, ChosenSystemVoice(1), 1, primary,
                SystemVoiceRules.SpeakerGender(RoleName(roles, 1)), Language);
    }

    public static string RoleName(IReadOnlyList<string> roles, int speakerIndex) =>
        roles.Count == 0 ? $"Sprecher {speakerIndex + 1}" : roles[Math.Clamp(speakerIndex, 0, roles.Count - 1)];

    /// <summary>
    /// Hinweis zur automatischen Stimme des zweiten Sprechers, wenn keine passende zweite Stimme der Sprache installiert ist
    /// – samt Installationsweg. Bei manueller Auswahl, nur einem Sprecher oder anderem Anbieter kein Hinweis.
    /// </summary>
    public string? VoiceAssignmentHint(IReadOnlyList<string> roles)
    {
        if (SelectedProvider != SpeechProviderType.SystemVoice || roles.Count < 2 || SystemVoices.Count == 0)
            return null;
        var chosen = ChosenSystemVoice(1);
        if (!string.IsNullOrWhiteSpace(chosen) && SystemVoices.Any(v => v.Id == chosen))
            return null;

        var role = RoleName(roles, 1);
        return SystemVoiceRules.SecondVoiceHint(SystemVoices, VoiceForSpeakerIndex(0, roles), VoiceForSpeakerIndex(1, roles), role,
            SystemVoiceRules.SpeakerGender(role), OperatingSystem.IsLinux(), Language);
    }

    // ---------------- Offline-Stimme: Stimmen je Rolle (Punkt 13) ----------------

    /// <summary>Verwaltung der Offline-Stimmen (fehlt in Tests und ohne Offline-Stimme → keine Auswahl je Rolle).</summary>
    public IOfflineVoiceManager? OfflineVoices { get; set; }

    /// <summary>Installierte Offline-Stimmen der <see cref="Language"/> (Reihenfolge von <c>piper-voices.txt</c>, mit Geschlecht).</summary>
    public IReadOnlyList<PiperLanguageVoice> InstalledOfflineVoices =>
        OfflineVoices?.InstalledVoicesFor(Language) ?? Array.Empty<PiperLanguageVoice>();

    /// <summary>Gewählte Offline-Stimme einer Rolle (0 = Moderatorin, 1 = Experte); leer = automatisch oder nicht mehr installiert.</summary>
    public string ChosenOfflineVoice(int speakerIndex)
    {
        var key = Settings.GetOfflineVoice(Language, speakerIndex);
        return !string.IsNullOrWhiteSpace(key) && InstalledOfflineVoices.Any(v => v.Voice.Key == key) ? key : string.Empty;
    }

    /// <summary>Stimme, die eine Rolle tatsächlich spricht (bei automatischer Wahl die automatische), null ohne installierte Stimme.</summary>
    public PiperVoiceInfo? OfflineVoiceFor(int speakerIndex, bool twoSpeakers) =>
        OfflineVoiceRoles.Resolve(InstalledOfflineVoices, Settings, Language, twoSpeakers)?.ForSlot(speakerIndex);

    /// <summary>Offline-Stimme einer Rolle für die aktuelle <see cref="Language"/> merken (leer = automatisch) und speichern.</summary>
    public async Task SetOfflineVoiceAsync(int speakerIndex, string voiceKey)
    {
        Settings.SetOfflineVoice(Language, speakerIndex, voiceKey);
        await SaveAsync();
        Changed?.Invoke();
    }

    /// <summary>
    /// Stimme des Katalogs für die <see cref="Language"/>, die noch nicht installiert ist, während genau eine installiert
    /// ist – für den Hinweis „zweite Stimme für den Podcast laden“; null, wenn nichts fehlt oder gar keine Stimme da ist.
    /// </summary>
    public PiperLanguageVoice? MissingSecondOfflineVoice
    {
        get
        {
            var installed = InstalledOfflineVoices;
            if (installed.Count != 1)
                return null;
            return PiperCatalog.VoicesFor(Language).FirstOrDefault(v => v.Voice.Key != installed[0].Voice.Key);
        }
    }

    /// <summary>Für die <see cref="Language"/> gibt es im Katalog nur eine Offline-Stimme (beide Rollen sprechen mit ihr).</summary>
    public bool HasOnlyOneOfflineVoice => PiperCatalog.VoicesFor(Language).Count == 1;

    /// <summary>Begründung aus der Verfügbarkeit (null = nutzbar).</summary>
    public static string? AvailabilityReason(SpeechAvailability availability) => availability.Status switch
    {
        SpeechAvailabilityStatus.Checking => VmStrings.Speech_Checking,
        SpeechAvailabilityStatus.Unavailable => string.IsNullOrWhiteSpace(availability.Hint) ? availability.Message : $"{availability.Message} {availability.Hint}",
        _ => null
    };

    /// <summary>Beendet jede Live-Wiedergabe (Stopp ist immer erlaubt).</summary>
    public async Task StopAllLiveAsync()
    {
        foreach (var live in _services.OfType<ILiveSpeechService>())
        {
            try { await live.StopAsync(); }
            catch { /* Stopp ist immer erlaubt */ }
        }
    }
}
