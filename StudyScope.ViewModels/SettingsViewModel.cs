using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Models;
using StudyScope.ViewModels.Resources;
using StudyScope.Core.Localization;

namespace StudyScope.ViewModels;

/// <summary>Felder im Dialog KI-Modell in ihrer Reihenfolge; nummeriert werden nur die sichtbaren (<see cref="SettingsViewModel.FieldNumber"/>).</summary>
public enum SettingsField
{
    Provider,
    Server,
    ApiKey,
    Model,
    OutputLanguage
}

/// <summary>
/// Das SettingsViewModel steuert die profilbezogene KI-Konfiguration
/// (Auswahl zwischen Fake-KI, Ollama, LM Studio, Google Gemini, OpenAI GPT-4 und Custom).
/// </summary>
public class SettingsViewModel : INotifyPropertyChanged
{
    private readonly IStorageService _storageService;
    private readonly ILlmService _llmService;
    private readonly ILocalLlmDiscoveryService _discoveryService;
    private readonly IUiLanguageService? _uiLanguage;
    private readonly IKeyProtectionInfo? _keyProtection;
    private readonly IKeyAccess _keyAccess;

    private string _apiKey = string.Empty;
    private bool _apiKeyUnreadable;
    private bool _apiKeyLocked;
    private AiProviderType _selectedProvider = AiProviderType.FakeAi;
    private string _localEndpointUrl = "http://localhost:11434";
    private string _selectedModelName = string.Empty;
    private string _connectionStatusMessage = string.Empty;
    private bool _isSaving = false;
    private bool _isTestingConnection = false;
    private bool _connectionSuccess = false;

    public bool IsGeminiProvider => SelectedProvider == AiProviderType.GoogleGemini;

    public SettingsViewModel(
        IStorageService storageService,
        ILlmService llmService,
        ILocalLlmDiscoveryService discoveryService,
        IUiLanguageService? uiLanguage = null,
        IKeyProtectionInfo? keyProtection = null,
        IKeyAccess? keyAccess = null)
    {
        _storageService = storageService;
        _llmService = llmService;
        _discoveryService = discoveryService;
        _uiLanguage = uiLanguage;
        _keyProtection = keyProtection;
        _keyAccess = keyAccess ?? NoKeyring.Instance;
    }

    // ---------- Schutz des Schlüssels ----------

    /// <summary>Wie der Schlüssel gespeichert wird (Zeile unter dem Feld); null ohne Angabe.</summary>
    public string? KeyProtectionText => KeyProtectionTexts.Line(_keyProtection);

    /// <summary>Rückfall ohne Schutz des Betriebssystems: als Warnung zeigen.</summary>
    public bool IsKeyProtectionFallback => KeyProtectionTexts.IsFallback(_keyProtection);

    /// <summary>Der gespeicherte Schlüssel ist hier nicht lesbar und es wurde noch kein neuer eingetragen.</summary>
    public bool ApiKeyNeedsReentry => _apiKeyUnreadable && string.IsNullOrWhiteSpace(ApiKey);

    /// <summary>Der gespeicherte Schlüssel liegt im gesperrten Linux-Schlüsselbund (bleibt erhalten) und es wurde kein neuer eingetragen.</summary>
    public bool ApiKeyIsLocked => _apiKeyLocked && string.IsNullOrWhiteSpace(ApiKey);

    /// <summary>
    /// Vor einer aktiven Aktion: Liegt der gespeicherte Schlüssel im gesperrten Schlüsselbund, wird zum Entsperren
    /// aufgefordert und der Schlüssel ins (leere) Feld übernommen. false = gesperrt geblieben.
    /// </summary>
    private async Task<bool> UnlockStoredKeyAsync()
    {
        if (!ApiKeyIsLocked)
            return true;
        if (!await _keyAccess.EnsureUnlockedAsync())
            return false;

        var activeProfile = await _storageService.GetLastActiveProfileNameAsync() ?? "Standard";
        var config = await _storageService.LoadAiConfigForProfileAsync(activeProfile);
        if (config == null || config.ApiKeyLocked)
            return false;

        _apiKeyLocked = false;
        ApiKey = config.ApiKey ?? string.Empty;
        OnPropertyChanged(nameof(ApiKeyIsLocked));
        return true;
    }

    /// <summary>Entfernt den nicht lesbaren gespeicherten Schlüssel (Profil und global); lesbare bleiben.</summary>
    public async Task DiscardUnreadableApiKeyAsync()
    {
        var activeProfile = await _storageService.GetLastActiveProfileNameAsync() ?? "Standard";
        await _storageService.DiscardUnreadableKeyAsync(StoredKeyKind.AiApiKey, activeProfile);
        _apiKeyUnreadable = false;
        OnPropertyChanged(nameof(ApiKeyNeedsReentry));
    }

    // ---------- Nummerierung der Felder (lückenlos, nur sichtbare Felder) ----------

    /// <summary>Server-Adresse: Ollama, LM Studio und benutzerdefinierter Dienst.</summary>
    public bool ShowsServer => IsLocalProvider;

    /// <summary>API-Schlüssel: Cloud-Dienste (Pflicht) und benutzerdefinierter Dienst (optional).</summary>
    public bool ShowsApiKey => IsApiKeyRequired || IsCustomProvider;

    /// <summary>Sichtbare Felder in ihrer Reihenfolge für den gewählten Anbieter.</summary>
    public IReadOnlyList<SettingsField> VisibleFields
    {
        get
        {
            var fields = new List<SettingsField> { SettingsField.Provider };
            if (ShowsServer) fields.Add(SettingsField.Server);
            if (ShowsApiKey) fields.Add(SettingsField.ApiKey);
            fields.Add(SettingsField.Model);
            fields.Add(SettingsField.OutputLanguage);
            return fields;
        }
    }

    /// <summary>Fortlaufende Nummer eines Felds (ab 1) oder 0, wenn es für diesen Anbieter nicht angezeigt wird.</summary>
    public int FieldNumber(SettingsField field)
    {
        var index = VisibleFields.ToList().IndexOf(field);
        return index < 0 ? 0 : index + 1;
    }

    /// <summary>Beschriftung mit fortlaufender Nummer, z. B. „2. Modell auswählen:“.</summary>
    public string NumberedLabel(SettingsField field, string label) =>
        Loc.Format(VmStrings.Settings_NumberedLabel, ("number", FieldNumber(field)), ("label", label));

    // ---------- Sprache der KI-Ergebnisse (je Profil, sofort gespeichert, unabhängig von der Verbindung) ----------

    private string _outputLanguage = Core.Localization.OutputLanguage.FollowUi;
    private string _outputLanguageStatus = string.Empty;
    private bool _outputLanguageSaveFailed;

    /// <summary>
    /// Einstellung „Sprache der KI-Ergebnisse“: „ui“, „documents“ oder ein Kulturname (siehe <c>OutputLanguage</c>).
    /// Der Setter speichert nicht (Laden); die Oberfläche ruft <see cref="ChangeOutputLanguageAsync"/>.
    /// </summary>
    public string OutputLanguage
    {
        get => _outputLanguage;
        set
        {
            var v = Core.Localization.OutputLanguage.Normalize(value);
            if (_outputLanguage == v) return;
            _outputLanguage = v;
            OnPropertyChanged();
            OnPropertyChanged(nameof(OutputLanguageDocumentsHint));
        }
    }

    /// <summary>Kurze Bestätigung „✓ Gespeichert“ bzw. Fehlermeldung nach dem Ändern; leer vor der ersten Änderung.</summary>
    public string OutputLanguageStatus
    {
        get => _outputLanguageStatus;
        private set { if (_outputLanguageStatus == value) return; _outputLanguageStatus = value; OnPropertyChanged(); }
    }

    public bool OutputLanguageSaveFailed
    {
        get => _outputLanguageSaveFailed;
        private set { if (_outputLanguageSaveFailed == value) return; _outputLanguageSaveFailed = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Übernimmt die Auswahl und speichert sie sofort für das aktive Profil (und global als Rückfall) – unabhängig
    /// davon, ob der KI-Dienst erreichbar ist. „Speichern &amp; Verbinden“ prüft nur Anbieter, Schlüssel und Modell.
    /// </summary>
    public async Task<bool> ChangeOutputLanguageAsync(string? value)
    {
        OutputLanguage = value ?? string.Empty;
        try
        {
            var activeProfile = await _storageService.GetLastActiveProfileNameAsync() ?? "Standard";
            await _storageService.SaveOutputLanguageAsync(activeProfile, OutputLanguage);
            OutputLanguageSaveFailed = false;
            OutputLanguageStatus = VmStrings.OutputLanguage_Saved;
            return true;
        }
        catch (Exception ex)
        {
            OutputLanguageSaveFailed = true;
            OutputLanguageStatus = Loc.Format(VmStrings.OutputLanguage_SaveFailed, ("error", ex.Message));
            return false;
        }
    }

    /// <summary>Wählbare Sprachen = Sprachen der Oberfläche (neutral, z. B. „de“, „en“).</summary>
    private IReadOnlyList<string> AvailableOutputLanguages =>
        (_uiLanguage?.AvailableCultures ?? [UiLanguage.NeutralLanguage])
            .Select(c => System.Globalization.CultureInfo.GetCultureInfo(c).TwoLetterISOLanguageName)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

    /// <summary>„Wie Oberfläche“, „Wie die Dokumente“ und jede Sprache der Oberfläche im eigenen Namen (Eigenschaft: neu gelesen nach Sprachwechsel).</summary>
    public IReadOnlyList<(string Value, string Label)> OutputLanguageOptions =>
        new[]
        {
            (Core.Localization.OutputLanguage.FollowUi, VmStrings.OutputLanguage_FollowUi),
            (Core.Localization.OutputLanguage.FollowDocuments, VmStrings.OutputLanguage_FollowDocuments)
        }
        .Concat(AvailableOutputLanguages.Select(c => (c, UiLanguage.NativeName(c))))
        .ToList();

    /// <summary>Hinweis zu „Wie die Dokumente“: welche Sprachen erkannt werden (sonst gilt die Oberfläche); sonst leer.</summary>
    public string OutputLanguageDocumentsHint
    {
        get
        {
            if (OutputLanguage != Core.Localization.OutputLanguage.FollowDocuments) return string.Empty;
            var available = AvailableOutputLanguages;
            var detectable = LanguageGuess.Languages
                .Where(l => available.Contains(l, StringComparer.OrdinalIgnoreCase))
                .OrderBy(l => available.ToList().FindIndex(a => string.Equals(a, l, StringComparison.OrdinalIgnoreCase)))
                .Select(UiLanguage.NativeName);
            return Loc.Format(VmStrings.OutputLanguage_DocumentsHint, ("languages", string.Join(", ", detectable)));
        }
    }

    public string ApiKey
    {
        get => _apiKey;
        set
        {
            if (_apiKey != value)
            {
                _apiKey = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanSaveAndConnect));
                OnPropertyChanged(nameof(ApiKeyNeedsReentry));
                OnPropertyChanged(nameof(ApiKeyIsLocked));
            }
        }
    }

    public bool CanSaveAndConnect
    {
        get
        {
            if (IsSaving || IsTestingConnection)
                return false;

            return SelectedProvider switch
            {
                AiProviderType.FakeAi => true,

                // Lokale KIs: Server-Endpunkt muss da sein und ein gefundenes Modell ausgewählt sein
                AiProviderType.OllamaLocal or AiProviderType.LmStudioLocal =>
                    !string.IsNullOrWhiteSpace(LocalEndpointUrl) &&
                    !string.IsNullOrWhiteSpace(SelectedModelName) &&
                    AvailableModels.Contains(SelectedModelName),

                // Cloud-KIs: API-Schlüssel muss da sein und ein Online-Modell gewählt sein
                // (ein Schlüssel im gesperrten Schlüsselbund zählt – entsperrt wird beim Speichern)
                AiProviderType.GoogleGemini or AiProviderType.OpenAiGpt4 or AiProviderType.MistralAi =>
                    (!string.IsNullOrWhiteSpace(ApiKey) || ApiKeyIsLocked) &&
                    !string.IsNullOrWhiteSpace(SelectedModelName) &&
                    AvailableModels.Contains(SelectedModelName),

                // Custom: Endpunkt und Modellname reichen aus (Key ist optional)
                AiProviderType.CustomOpenAi =>
                    !string.IsNullOrWhiteSpace(LocalEndpointUrl) &&
                    !string.IsNullOrWhiteSpace(SelectedModelName),

                _ => false
            };
        }
    }

    public AiProviderType SelectedProvider
    {
        get => _selectedProvider;
        set
        {
            if (_selectedProvider != value)
            {
                _selectedProvider = value;

                // Dynamisch geladene Modelle des vorherigen Providers verwerfen
                AvailableModels.Clear();
                ConnectionStatusMessage = string.Empty;

                // Sinnvolle Standardbelegungen je nach neu gewähltem Provider setzen
                switch (_selectedProvider)
                {
                    case AiProviderType.GoogleGemini:
                        SelectedModelName = "gemini-2.5-flash";
                        break;
                    case AiProviderType.OpenAiGpt4:
                        SelectedModelName = "gpt-4o-mini";
                        break;
                    case AiProviderType.MistralAi:
                        LocalEndpointUrl = "https://api.mistral.ai/v1";
                        SelectedModelName = "mistral-small-latest";
                        break;
                    case AiProviderType.OllamaLocal:
                        LocalEndpointUrl = "http://localhost:11434";
                        SelectedModelName = string.Empty;
                        break;
                    case AiProviderType.LmStudioLocal:
                        LocalEndpointUrl = "http://localhost:1234";
                        SelectedModelName = string.Empty;
                        break;
                    case AiProviderType.CustomOpenAi:
                        LocalEndpointUrl = string.Empty;
                        SelectedModelName = string.Empty;
                        break;
                    default:
                        SelectedModelName = string.Empty;
                        break;
                }

                OnPropertyChanged();
                OnPropertyChanged(nameof(SelectedModelDisplayName));
                OnPropertyChanged(nameof(IsApiKeyRequired));
                OnPropertyChanged(nameof(IsLocalProvider));
                OnPropertyChanged(nameof(IsCustomProvider));
                OnPropertyChanged(nameof(IsGeminiProvider));
                OnPropertyChanged(nameof(ShowsServer));
                OnPropertyChanged(nameof(ShowsApiKey));
                OnPropertyChanged(nameof(VisibleFields));
                OnPropertyChanged(nameof(SelectedModelName));
                OnPropertyChanged(nameof(LocalEndpointUrl));
                OnPropertyChanged(nameof(CanSaveAndConnect));
            }
        }
    }

    /// <summary>
    /// Setzt alle Felder des Dialogs zurück.
    /// </summary>
    public void ResetForm()
    {
        ApiKey = string.Empty;
        _apiKeyUnreadable = false;
        _apiKeyLocked = false;
        LocalEndpointUrl = string.Empty;
        SelectedModelName = string.Empty;
        AvailableModels.Clear();
        ConnectionStatusMessage = string.Empty;
        ConnectionSuccess = false;

        OnPropertyChanged(nameof(ApiKey));
        OnPropertyChanged(nameof(LocalEndpointUrl));
        OnPropertyChanged(nameof(SelectedModelName));
        OnPropertyChanged(nameof(ConnectionStatusMessage));
        OnPropertyChanged(nameof(ConnectionSuccess));
        OnPropertyChanged(nameof(CanSaveAndConnect));
    }

    public string LocalEndpointUrl
    {
        get => _localEndpointUrl;
        set
        {
            if (_localEndpointUrl != value)
            {
                _localEndpointUrl = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanSaveAndConnect));
            }
        }
    }

    public string SelectedModelName
    {
        get => _selectedModelName;
        set
        {
            if (_selectedModelName != value)
            {
                _selectedModelName = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanSaveAndConnect));
            }
        }
    }

    public ObservableCollection<string> AvailableModels { get; } = new();

    public bool IsLocalProvider => SelectedProvider is AiProviderType.OllamaLocal or AiProviderType.LmStudioLocal or AiProviderType.CustomOpenAi;

    public bool IsApiKeyRequired => SelectedProvider is AiProviderType.GoogleGemini or AiProviderType.OpenAiGpt4 or AiProviderType.MistralAi or AiProviderType.CustomOpenAi;

    public bool IsCustomProvider => SelectedProvider == AiProviderType.CustomOpenAi;

    public string SelectedModelDisplayName => SelectedProvider switch
    {
        AiProviderType.FakeAi => VmStrings.Provider_FakeAi,
        AiProviderType.OllamaLocal => VmStrings.Provider_Ollama,
        AiProviderType.LmStudioLocal => VmStrings.Provider_LmStudio,
        AiProviderType.OpenAiGpt4 => VmStrings.Provider_OpenAi,
        AiProviderType.GoogleGemini => VmStrings.Provider_Gemini,
        AiProviderType.MistralAi => VmStrings.Provider_Mistral,
        AiProviderType.CustomOpenAi => VmStrings.Provider_Custom,
        _ => VmStrings.Provider_Unknown
    };

    public string ConnectionStatusMessage
    {
        get => _connectionStatusMessage;
        private set
        {
            if (_connectionStatusMessage != value)
            {
                _connectionStatusMessage = value;
                OnPropertyChanged();
            }
        }
    }

    public bool ConnectionSuccess
    {
        get => _connectionSuccess;
        private set
        {
            if (_connectionSuccess != value)
            {
                _connectionSuccess = value;
                OnPropertyChanged();
            }
        }
    }

    public bool IsSaving
    {
        get => _isSaving;
        private set
        {
            if (_isSaving != value)
            {
                _isSaving = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanSaveAndConnect));
            }
        }
    }

    public bool IsTestingConnection
    {
        get => _isTestingConnection;
        private set
        {
            if (_isTestingConnection != value)
            {
                _isTestingConnection = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanSaveAndConnect));
            }
        }
    }

    public async Task InitializeAsync()
    {
        // 1. Felder zurücksetzen
        ResetForm();

        // 2. Aktives Profil ermitteln
        var activeProfile = await _storageService.GetLastActiveProfileNameAsync() ?? "Standard";

        // Sprache der KI-Ergebnisse (Profil → global → „wie Oberfläche“), unabhängig davon, ob ein Modell eingerichtet ist
        OutputLanguage = await _storageService.LoadOutputLanguageAsync(activeProfile);
        OutputLanguageStatus = string.Empty;
        OutputLanguageSaveFailed = false;

        // 3. Profilspezifische Config laden
        var config = await _storageService.LoadAiConfigForProfileAsync(activeProfile);
        _apiKeyUnreadable = config?.ApiKeyUnreadable == true;
        _apiKeyLocked = config?.ApiKeyLocked == true;
        OnPropertyChanged(nameof(ApiKeyNeedsReentry));
        OnPropertyChanged(nameof(ApiKeyIsLocked));

        // 4. Wenn keine Konfiguration existiert oder kein Modell/Key hinterlegt ist: Maske bleibt leer
        if (config == null || (string.IsNullOrWhiteSpace(config.SelectedModelName) && string.IsNullOrWhiteSpace(config.ModelName) && string.IsNullOrWhiteSpace(config.ApiKey) && !config.ApiKeyLocked))
        {
            return;
        }

        // 5. Daten des Profils übernehmen
        ApiKey = config.ApiKey ?? string.Empty;
        LocalEndpointUrl = string.IsNullOrWhiteSpace(config.LocalEndpointUrl)
            ? "http://localhost:11434"
            : config.LocalEndpointUrl;
        SelectedProvider = config.SelectedProvider;

        var modelName = !string.IsNullOrWhiteSpace(config.SelectedModelName)
            ? config.SelectedModelName
            : config.ModelName;

        SelectedModelName = modelName ?? string.Empty;

        // In AvailableModels eintragen, damit das Dropdown es sofort anzeigen und selektieren kann:
        if (!string.IsNullOrWhiteSpace(SelectedModelName) && !AvailableModels.Contains(SelectedModelName))
        {
            AvailableModels.Add(SelectedModelName);
        }

        ConnectionStatusMessage = string.Empty;

        // Wenn Gemini konfiguriert ist und ein Key vorliegt: Modelle abrufen, aber Auswahl behalten!
        if (SelectedProvider == AiProviderType.GoogleGemini && !string.IsNullOrWhiteSpace(ApiKey))
        {
            _ = TestConnectionAndFetchModelsAsync();
        }
    }

    public async Task<bool> SaveAndConnectAsync()
    {
        IsSaving = true;
        ConnectionStatusMessage = VmStrings.Settings_Checking;

        try
        {
            // 0. Gespeicherter Schlüssel im gesperrten Schlüsselbund: jetzt (aktive Aktion) entsperren
            if (IsApiKeyRequired && !await UnlockStoredKeyAsync())
            {
                ConnectionSuccess = false;
                ConnectionStatusMessage = KeyProtectionTexts.UnlockFailed;
                return false;
            }

            // 1. Konfiguration aus den Formularwerten bilden
            var config = new AiConfig
            {
                ApiKey = ApiKey?.Trim() ?? string.Empty,
                SelectedProvider = SelectedProvider,
                LocalEndpointUrl = LocalEndpointUrl?.Trim() ?? string.Empty,
                SelectedModelName = SelectedModelName?.Trim() ?? string.Empty,
                ModelName = SelectedModelName?.Trim() ?? string.Empty
            };

            // 2. Genau diese (noch ungespeicherten) Werte prüfen – nicht die zuletzt gespeicherten
            var isConnected = await _llmService.ValidateConnectionAsync(config);
            if (!isConnected)
            {
                ConnectionSuccess = false;
                ConnectionStatusMessage = VmStrings.Settings_ConnectFailed;
                return false;
            }

            // 3. ERST BEI ERFOLG im Profil (maßgeblich) und global (Rückfall) speichern:

            var activeProfile = await _storageService.GetLastActiveProfileNameAsync() ?? "Standard";

            // Neuer Schlüssel unter Linux nur geschützt im Schlüsselbund: bleibt er gesperrt, wird der Schlüssel nicht
            // gespeichert (der bisherige bleibt), die übrigen Angaben schon – mit klarer Meldung
            var keyNotSaved = !string.IsNullOrWhiteSpace(config.ApiKey) && !await _keyAccess.EnsureCanStoreAsync();
            if (keyNotSaved)
            {
                config.ApiKey = string.Empty;
                config.ApiKeyLocked = true;
            }

            try
            {
                await _storageService.SaveAiConfigForProfileAsync(activeProfile, config);
                await _storageService.SaveAiConfigAsync(config);
            }
            catch (KeyringLockedException)
            {
                config.ApiKey = string.Empty;
                config.ApiKeyLocked = true;
                await _storageService.SaveAiConfigForProfileAsync(activeProfile, config);
                await _storageService.SaveAiConfigAsync(config);
                keyNotSaved = true;
            }

            ConnectionSuccess = !keyNotSaved;
            ConnectionStatusMessage = keyNotSaved ? KeyProtectionTexts.NotSavedLocked : VmStrings.Settings_ConnectedSaved;
            return !keyNotSaved;
        }
        catch (Exception ex)
        {
            ConnectionSuccess = false;
            ConnectionStatusMessage = Loc.Format(VmStrings.Settings_ConnectFailedDetail, ("error", ex.Message));
            return false;
        }
        finally
        {
            IsSaving = false;
        }
    }

    public async Task TestConnectionAndFetchModelsAsync()
    {
        IsTestingConnection = true;
        ConnectionStatusMessage = string.Empty;

        // Schlüssel im gesperrten Schlüsselbund: das Abrufen der Modelle ist eine aktive Aktion → jetzt entsperren
        if (IsApiKeyRequired && !await UnlockStoredKeyAsync())
        {
            ConnectionSuccess = false;
            ConnectionStatusMessage = KeyProtectionTexts.UnlockFailed;
            IsTestingConnection = false;
            return;
        }

        // Vorherige Modellauswahl merken!
        var previousModel = SelectedModelName;

        AvailableModels.Clear();

        try
        {
            List<string> models = SelectedProvider switch
            {
                AiProviderType.OllamaLocal => await _discoveryService.FetchOllamaModelsAsync(LocalEndpointUrl),
                AiProviderType.LmStudioLocal => await _discoveryService.FetchLmStudioModelsAsync(LocalEndpointUrl),
                AiProviderType.GoogleGemini => await _discoveryService.FetchGeminiModelsAsync(ApiKey),
                AiProviderType.OpenAiGpt4 => await _discoveryService.FetchOpenAiModelsAsync(ApiKey),
                AiProviderType.MistralAi => await _discoveryService.FetchOpenAiModelsAsync(ApiKey, "https://api.mistral.ai/v1"),
                AiProviderType.CustomOpenAi => await _discoveryService.FetchOpenAiModelsAsync(ApiKey, LocalEndpointUrl),
                _ => new List<string>()
            };

            if (models.Any())
            {
                foreach (var m in models) AvailableModels.Add(m);

                // WICHTIG: Wenn das zuvor im Profil gespeicherte Modell in der Liste existiert, beibehalten!
                if (!string.IsNullOrWhiteSpace(previousModel) && AvailableModels.Contains(previousModel))
                {
                    SelectedModelName = previousModel;
                }
                else
                {
                    // Fallback: Erstes Modell der Liste vorwählen
                    SelectedModelName = AvailableModels.First();
                }

                ConnectionSuccess = true;
                ConnectionStatusMessage = Loc.Format(VmStrings.Settings_ModelsFound, ("count", models.Count));
            }
            else
            {
                ConnectionSuccess = false;
                ConnectionStatusMessage = VmStrings.Settings_NoModels;
            }
            OnPropertyChanged(nameof(CanSaveAndConnect));
        }
        catch (Exception ex)
        {
            ConnectionSuccess = false;
            ConnectionStatusMessage = Loc.Format(ex is LlmServiceException ? VmStrings.Common_WarningDetail : VmStrings.Common_ErrorDetail, ("message", ex.Message));
        }
        finally
        {
            IsTestingConnection = false;
            OnPropertyChanged(nameof(IsTestingConnection));
            OnPropertyChanged(nameof(ConnectionStatusMessage));
            OnPropertyChanged(nameof(ConnectionSuccess));
            OnPropertyChanged(nameof(SelectedModelName));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}