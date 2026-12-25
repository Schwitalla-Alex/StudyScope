using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Models;
using StudyScope.ViewModels.Resources;
using StudyScope.Core.Localization;

namespace StudyScope.ViewModels;

/// <summary>
/// Logik für Dokumentenverwaltung, Profilsteuerung, Zählung und Filterung.
/// </summary>
public class DocumentListViewModel : INotifyPropertyChanged
{
    private readonly IStorageService _storageService;
    private readonly IDocumentService _pdfService;
    private readonly IWebSearchService? _webSearch;
    private string _searchText = string.Empty;
    private string _currentProfile = "Standard";
    private string _currentAiModelDisplayName = VmStrings.Docs_LoadingModel;
    private ObservableCollection<string> _availableProfiles = new();

    public DocumentListViewModel(IStorageService storageService, IDocumentService pdfService, IWebSearchService? webSearch = null)
    {
        _storageService = storageService;
        _pdfService = pdfService;
        _webSearch = webSearch;
        Documents = new ObservableCollection<DocumentItem>();
    }

    public ObservableCollection<DocumentItem> Documents { get; }

    /// <summary>
    /// Ablage übernommener Chat-Antworten („📄 Als Dokument übernehmen“); fehlt in Tests ohne diese Funktion.
    /// In <c>Program.cs</c> gesetzt.
    /// </summary>
    public IChatAnswerDocumentService? AnswerDocuments { get; set; }

    /// <summary>Löscht die Ergebnisse eines Profils außerhalb der Profildatei; in <c>Program.cs</c> gesetzt.</summary>
    public IProfileDataService? ProfileData { get; set; }

    /// <summary>
    /// Vor dem Löschen eines Profils aufgerufen: Jeder Bereich bricht seine laufenden Aufträge und Wiedergaben dieses
    /// Profils ab, damit keine Datei gesperrt ist oder danach neu entsteht. In <c>Program.cs</c> gesetzt.
    /// </summary>
    public IReadOnlyList<Func<string, Task>> ProfileDeleting { get; set; } = Array.Empty<Func<string, Task>>();

    /// <summary>Nach dem Löschen (und dem Wechsel auf „Standard“) aufgerufen, z. B. für den Chatverlauf im Speicher.</summary>
    public Action<string>? ProfileDeleted { get; set; }

    public string CurrentProfile
    {
        get => _currentProfile;
        set
        {
            if (_currentProfile != value)
            {
                _currentProfile = value;
                OnPropertyChanged();
            }
        }
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (_searchText != value)
            {
                _searchText = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(FilteredDocuments));
            }
        }
    }

    public IEnumerable<DocumentItem> FilteredDocuments
    {
        get
        {
            if (string.IsNullOrWhiteSpace(SearchText))
                return Documents;

            return Documents.Where(d => d.FileName.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
        }
    }

    public string CurrentAiModelDisplayName
    {
        get => _currentAiModelDisplayName;
        private set
        {
            if (_currentAiModelDisplayName != value)
            {
                _currentAiModelDisplayName = value;
                OnPropertyChanged();
            }
        }
    }

    public ObservableCollection<string> AvailableProfiles
    {
        get => _availableProfiles;
        private set
        {
            _availableProfiles = value;
            OnPropertyChanged();
        }
    }

    public int TotalDocumentCount => Documents.Count;

    public int TotalChunkCount => Documents.Sum(d => d.ExtractedChunkCount);

    /// <summary>Anzahl der aktivierten, vorhandenen Dokumente – unabhängig vom Suchbegriff.</summary>
    public int ActiveDocumentCount => Documents.Count(d => d.IsSelected && !d.IsMissing);

    /// <summary>
    /// Modellname des aktiven Profils für die Statusleiste neu lesen (nach Start, Profilwechsel, Speichern der
    /// KI-Einstellungen, Sprachwechsel). Meldet bewusst nur <see cref="CurrentAiModelDisplayName"/>: Eine Meldung zu
    /// <see cref="CurrentProfile"/> verstehen die Reiter als Profilwechsel, laden neu und beenden eine laufende Wiedergabe.
    /// </summary>
    public async Task RefreshCurrentAiModelAsync()
    {
        var aiConfig = await _storageService.LoadAiConfigForProfileAsync(CurrentProfile);

        if (aiConfig is { SelectedProvider: AiProviderType.FakeAi, SelectedModelName: AiConfig.FakeModelName })
        {
            // Der gespeicherte Modellname der Fake-KI ist deutsch („Fake-KI (Testmodus)“) – angezeigt wird der übersetzte
            CurrentAiModelDisplayName = VmStrings.Provider_FakeAi;
        }
        else if (aiConfig != null && !string.IsNullOrWhiteSpace(aiConfig.SelectedModelName))
        {
            CurrentAiModelDisplayName = aiConfig.SelectedModelName;
        }
        else if (aiConfig != null && !string.IsNullOrWhiteSpace(aiConfig.ModelName))
        {
            CurrentAiModelDisplayName = aiConfig.ModelName;
        }
        else
        {
            CurrentAiModelDisplayName = VmStrings.Docs_NoAiConfigured;
        }

        OnPropertyChanged(nameof(CurrentAiModelDisplayName));
    }

    public async Task InitializeAsync()
    {
        // 1. Alle vorhandenen Profile aus dem Speicher laden
        var profiles = await _storageService.GetAllProfileNamesAsync();
        AvailableProfiles = new ObservableCollection<string>(profiles);

        // 2. Zuletzt aktives Profil ermitteln
        var lastProfile = await _storageService.GetLastActiveProfileNameAsync();

        // 3. Gültiges Profil setzen
        if (!string.IsNullOrWhiteSpace(lastProfile) && AvailableProfiles.Any(p => p.Equals(lastProfile, StringComparison.OrdinalIgnoreCase)))
        {
            CurrentProfile = lastProfile;
        }
        else
        {
            CurrentProfile = AvailableProfiles.FirstOrDefault() ?? "Standard";
            await _storageService.SetLastActiveProfileNameAsync(CurrentProfile);
        }

        // 4. Dokumente, KI und Websuche des aktiven Profils laden
        await LoadDocumentsAsync();
        await RefreshCurrentAiModelAsync();
        await RefreshWebSearchStateAsync();

        // 5. Reiter, die vor dem Laden schon gezeichnet wurden, laden das Profil nach – auch wenn das zuletzt aktive
        //    Profil dem Anfangswert entspricht und der Setzer daher nichts gemeldet hat (nur beim Start)
        OnPropertyChanged(nameof(CurrentProfile));
    }

    public async Task SwitchProfileAsync(string newProfile)
    {
        if (string.IsNullOrWhiteSpace(newProfile))
            return;

        CurrentProfile = newProfile;

        // Sofort als aktives Profil sichern
        await _storageService.SetLastActiveProfileNameAsync(newProfile);

        // Daten des Zielprofils laden
        await LoadDocumentsAsync();
        await RefreshCurrentAiModelAsync();
        await RefreshWebSearchStateAsync();
    }

    /// <summary>
    /// Prüft einen Profilnamen für die Oberfläche. Liefert eine verständliche Meldung oder <c>null</c>, wenn er gültig ist.
    /// </summary>
    public string? ValidateProfileName(string? profileName)
    {
        var formatError = ProfileNameValidator.Validate(profileName);
        if (formatError != null)
            return formatError;

        // Vorhandene Profile (auch in anderer Schreibweise) nicht erneut anlegen – sonst würde deren Dokumentliste überschrieben
        var trimmed = profileName!.Trim();
        var existing = ProfileExists(trimmed)
            ? AvailableProfiles.FirstOrDefault(p => p.Equals(trimmed, StringComparison.OrdinalIgnoreCase)) ?? ProfileDisplay.DefaultProfileName
            : null;
        return existing == null ? null : Loc.Format(VmStrings.Docs_ProfileExists, ("name", DisplayName(existing)));
    }

    /// <summary>
    /// Vorhanden: gleicher Name (ohne Groß-/Kleinschreibung) oder ein Anzeigename des Standardprofils in irgendeiner
    /// Sprache („Standard“, „Default“) – ein solches Profil wäre in der Liste nicht vom Standardprofil zu unterscheiden.
    /// </summary>
    private bool ProfileExists(string profileName) =>
        ProfileDisplay.IsDefaultAlias(profileName) ||
        AvailableProfiles.Any(p => p.Equals(profileName, StringComparison.OrdinalIgnoreCase));

    /// <summary>Anzeigename eines Profils („Standard“ englisch „Default“), siehe <see cref="ProfileDisplay"/>.</summary>
    public string DisplayName(string? profile) => ProfileDisplay.Name(profile, AvailableProfiles);

    /// <summary>Anzeigename des aktiven Profils (Statusleiste, Überschriften der Reiter, Einstellungen).</summary>
    public string CurrentProfileDisplayName => DisplayName(CurrentProfile);

    /// <summary>
    /// Legt ein Profil an und aktiviert es. Ungültige und bereits vorhandene Namen werden abgelehnt
    /// (Rückgabe <c>false</c>, nichts wird gespeichert – vorhandene Profile behalten ihre Dokumente).
    /// </summary>
    /// <param name="adoptAnswers">Übernommene Chat-Antworten eines früheren Profils gleichen Namens in die Liste aufnehmen.</param>
    public async Task<bool> CreateNewProfileAsync(string newProfileName, bool adoptAnswers = false)
    {
        if (ValidateProfileName(newProfileName) != null)
            return false;

        var trimmed = newProfileName.Trim();

        // 1. In Liste der verfügbaren Profile aufnehmen
        AvailableProfiles.Add(trimmed);
        OnPropertyChanged(nameof(AvailableProfiles));

        CurrentProfile = trimmed;

        // 2. Initiales Profil ausschließlich über den Storage-Service anlegen (kein harter File-Zugriff)
        await _storageService.SaveDocumentsAsync(trimmed, adoptAnswers ? await ChatAnswersOfAsync(trimmed) : new List<DocumentItem>());
        await _storageService.SetLastActiveProfileNameAsync(trimmed);

        // 3. Ansicht aktualisieren (ein neues Profil sucht nie im Internet – kein globaler Rückfall)
        await LoadDocumentsAsync();
        await RefreshCurrentAiModelAsync();
        await RefreshWebSearchStateAsync();
        return true;
    }

    /// <summary>Ergebnisse früherer Profile, zu denen es kein Profil mehr gibt (Einstellungen › Aufräumen).</summary>
    public async Task<IReadOnlyList<ProfileRemnant>> FindRemnantsAsync()
    {
        if (ProfileData == null) return Array.Empty<ProfileRemnant>();
        var remnants = await Task.Run(ProfileData.FindRemnants);
        return remnants.Where(r => !ProfileInUse(r.Name)).ToList();
    }

    /// <summary>Reste eines früheren Profils mit diesem Namen – vor dem Anlegen fragt die Oberfläche, was damit geschehen soll.</summary>
    public async Task<ProfileRemnant?> FindRemnantAsync(string profileName)
    {
        if (ProfileData == null || ValidateProfileName(profileName) != null) return null;
        return await Task.Run(() => ProfileData.FindRemnant(profileName.Trim()));
    }

    /// <summary>Löscht die Reste eines Namens; liefert die Dateien, die sich nicht löschen ließen.</summary>
    public async Task<IReadOnlyList<string>> DeleteRemnantAsync(string name) =>
        ProfileData == null || ProfileInUse(name) ? Array.Empty<string>() : await Task.Run(() => ProfileData.DeleteRemnant(name));

    /// <summary>
    /// Legt zu Resten wieder ein Profil an, ohne dorthin zu wechseln. Zurück kommen die Ergebnisse und übernommene
    /// Chat-Antworten; Dokumentliste und Einstellungen wurden mit der Profildatei gelöscht.
    /// </summary>
    public async Task<bool> RestoreProfileAsync(string name)
    {
        if (ValidateProfileName(name) != null) return false;
        await _storageService.SaveDocumentsAsync(name, await ChatAnswersOfAsync(name));
        AvailableProfiles.Add(name);
        OnPropertyChanged(nameof(AvailableProfiles));
        return true;
    }

    /// <summary>Geöffnetes oder in der Auswahl stehendes Profil – auch wenn seine Datei gerade fehlt, ist das kein Rest.</summary>
    private bool ProfileInUse(string name) =>
        name.Equals(CurrentProfile, StringComparison.OrdinalIgnoreCase) || AvailableProfiles.Any(p => p.Equals(name, StringComparison.OrdinalIgnoreCase));

    private async Task<List<DocumentItem>> ChatAnswersOfAsync(string profileName)
    {
        var documents = new List<DocumentItem>();
        foreach (var path in ProfileData?.FindChatAnswers(profileName) ?? Array.Empty<string>())
            documents.Add(new DocumentItem
            {
                FilePath = path,
                FileName = Path.GetFileName(path),
                IsSelected = false, // wie beim Übernehmen aus dem Chat
                ExtractedChunkCount = await _pdfService.GetChunkCountAsync(path),
                Origin = DocumentOrigin.ChatAnswer
            });
        return documents;
    }

    /// <summary>
    /// Löscht ein Profil samt allen Ergebnissen. Liefert die Pfade der Dateien, die sich nicht löschen ließen
    /// (leer = vollständig gelöscht). Ist die Profildatei selbst gesperrt, bleibt das Profil unverändert bestehen.
    /// </summary>
    public async Task<IReadOnlyList<string>> DeleteProfileAsync(string profileName)
    {
        if (string.IsNullOrWhiteSpace(profileName) ||
            profileName.Equals("Standard", StringComparison.OrdinalIgnoreCase))
        {
            return Array.Empty<string>(); // Standard-Profil darf nicht gelöscht werden
        }

        // 1. Laufende Aufträge und Wiedergaben des Profils beenden
        foreach (var release in ProfileDeleting)
        {
            try { await release(profileName); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Profil freigeben: {ex.Message}"); }
        }

        // 2. Profildatei zuerst: Scheitert das, ist noch nichts verloren
        try
        {
            await _storageService.DeleteProfileAsync(profileName);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new[] { Path.Combine(AppPaths.UserDataDirectory, "Profiles", $"{profileName}.json") };
        }
        var failed = ProfileData == null
            ? Array.Empty<string>()
            : await Task.Run(() => ProfileData.DeleteProfileData(profileName));

        // 3. Aus der Liste entfernen
        AvailableProfiles.Remove(profileName);

        // 4. Falls das aktuell ausgewählte Profil gelöscht wurde, auf "Standard" zurückfallen
        if (CurrentProfile.Equals(profileName, StringComparison.OrdinalIgnoreCase))
        {
            await SwitchProfileAsync("Standard");
        }
        ProfileDeleted?.Invoke(profileName);
        return failed;
    }

    public async Task LoadDocumentsAsync()
    {
        var loaded = await _storageService.LoadDocumentsAsync(CurrentProfile) ?? new List<DocumentItem>();
        Documents.Clear();
        foreach (var item in loaded)
        {
            Documents.Add(item);
        }

        UpdateCounters();
    }

    public async Task AddDocumentAsync(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            return;

        if (Documents.Any(d => d.FilePath.Equals(filePath, StringComparison.OrdinalIgnoreCase)))
            return;

        var chunkCount = await _pdfService.GetChunkCountAsync(filePath);

        var docItem = new DocumentItem
        {
            FilePath = filePath,
            FileName = Path.GetFileName(filePath),
            IsSelected = true,
            IsMissing = false,
            ExtractedChunkCount = chunkCount,
            // Eine übernommene Antwort, die über „Hinzufügen“ erneut gewählt wird, bleibt als KI-Text gekennzeichnet
            Origin = AnswerDocuments?.IsOwnFile(filePath) == true ? DocumentOrigin.ChatAnswer : DocumentOrigin.File
        };

        Documents.Add(docItem);
        UpdateCounters();
        OnPropertyChanged(nameof(Documents));
        await SaveCurrentDocumentsAsync();
    }

    /// <summary>
    /// Nimmt eine gespeicherte Chat-Antwort in die Liste auf: als KI-Text gekennzeichnet und **nicht** angehakt – der
    /// Benutzer entscheidet selbst, ob sie wie eine Unterlage berücksichtigt wird.
    /// </summary>
    public async Task<DocumentItem?> AddChatAnswerDocumentAsync(string filePath, string contentHash)
    {
        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            return null;
        if (Documents.FirstOrDefault(d => d.FilePath.Equals(filePath, StringComparison.OrdinalIgnoreCase)) is { } existing)
            return existing;

        var docItem = new DocumentItem
        {
            FilePath = filePath,
            FileName = Path.GetFileName(filePath),
            IsSelected = false,
            IsMissing = false,
            ExtractedChunkCount = await _pdfService.GetChunkCountAsync(filePath),
            Origin = DocumentOrigin.ChatAnswer,
            ContentHash = contentHash
        };

        Documents.Add(docItem);
        UpdateCounters();
        OnPropertyChanged(nameof(Documents));
        await SaveCurrentDocumentsAsync();
        return docItem;
    }

    /// <summary>Die Antwort mit dieser Prüfsumme liegt schon als Dokument im Profil (und die Datei gibt es noch).</summary>
    public DocumentItem? FindChatAnswerDocument(string contentHash) =>
        Documents.FirstOrDefault(d => d.IsChatAnswer && string.Equals(d.ContentHash, contentHash, StringComparison.Ordinal)
            && File.Exists(d.FilePath));

    public async Task SaveCurrentDocumentsAsync()
    {
        await _storageService.SaveDocumentsAsync(CurrentProfile, Documents);
    }

    public Task RemoveDocumentAsync(DocumentItem document) => RemoveDocumentAsync(document, deleteFile: false);

    /// <summary>
    /// Entfernt ein Dokument aus der Liste. <paramref name="deleteFile"/> löscht zusätzlich die Datei – nur bei
    /// übernommenen Chat-Antworten aus dem eigenen Ordner, nie eine Unterlage des Benutzers.
    /// </summary>
    public async Task RemoveDocumentAsync(DocumentItem document, bool deleteFile)
    {
        if (Documents.Remove(document))
        {
            if (deleteFile && document.IsChatAnswer)
                AnswerDocuments?.DeleteFile(document.FilePath);
            UpdateCounters();
            await SaveCurrentDocumentsAsync();
        }
    }

    /// <summary>Beim Entfernen fragen, ob auch die Datei gelöscht wird (übernommene Chat-Antwort im eigenen Ordner).</summary>
    public bool OffersFileDeletion(DocumentItem document) =>
        document.IsChatAnswer && AnswerDocuments?.IsOwnFile(document.FilePath) == true;

    /// <summary>
    /// Aktiviert alle Dokumente und speichert den Zustand im Profil. Übernommene Chat-Antworten (💬) bleiben, wie sie
    /// sind – sie werden bewusst einzeln angehakt.
    /// </summary>
    public Task SelectAllAsync() => SetAllSelectedAsync(true);

    /// <summary>Deaktiviert alle Dokumente und speichert den Zustand im Profil.</summary>
    public Task DeselectAllAsync() => SetAllSelectedAsync(false);

    private async Task SetAllSelectedAsync(bool selected)
    {
        foreach (var doc in Documents)
        {
            if (selected && doc.IsChatAnswer)
                continue;
            doc.IsSelected = selected;
        }
        UpdateCounters();
        await SaveCurrentDocumentsAsync();
    }

    /// <summary>
    /// Aktiviert bzw. deaktiviert ein einzelnes Dokument (Häkchen in der Liste),
    /// aktualisiert die Zähler (Statusleiste) und speichert den Zustand im Profil.
    /// </summary>
    public async Task SetDocumentSelectedAsync(DocumentItem document, bool selected)
    {
        if (document.IsSelected == selected)
            return;

        document.IsSelected = selected;
        UpdateCounters();
        await SaveCurrentDocumentsAsync();
    }

    private void UpdateCounters()
    {
        OnPropertyChanged(nameof(TotalDocumentCount));
        OnPropertyChanged(nameof(TotalChunkCount));
        OnPropertyChanged(nameof(ActiveDocumentCount));
        OnPropertyChanged(nameof(FilteredDocuments));
    }

    // ------------------------------------------------------------------ Websuche (je Profil, standardmäßig aus)

    private bool _isWebSearchActive;

    /// <summary>
    /// Die Websuche ist für das aktive Profil wirklich an: eingeschaltet, ein Suchdienst eingerichtet und der Hinweis für
    /// genau diesen Dienst bestätigt (<see cref="WebSearchProfileState.IsActiveFor"/>). Das Häkchen in der Seitenleiste
    /// zeigt diesen Wert – nach einem Dienstwechsel ist es aus, bis der Hinweis erneut bestätigt wurde.
    /// </summary>
    public bool IsWebSearchActive
    {
        get => _isWebSearchActive;
        private set
        {
            if (_isWebSearchActive == value) return;
            _isWebSearchActive = value;
            OnPropertyChanged();
        }
    }

    /// <summary>Name des Suchdienstes, an den eine Suche ginge (für den Hinweis); leer ohne Dienst.</summary>
    public string WebSearchProviderName { get; private set; } = string.Empty;

    /// <summary>Die Chat-KI des Profils läuft lokal (Ollama, LM Studio) – der Hinweis sagt dann, dass die Antwort nicht mehr vollständig offline entsteht.</summary>
    public bool IsLocalChatAi { get; private set; }

    /// <summary>
    /// Liest den Zustand der Websuche des aktiven Profils neu (Start, Profilwechsel, nach den Einstellungen, vor jeder
    /// Chatfrage). Liefert <see cref="IsWebSearchActive"/>.
    /// </summary>
    public async Task<bool> RefreshWebSearchStateAsync()
    {
        if (_webSearch == null)
        {
            IsWebSearchActive = false;
            return false;
        }

        var profile = CurrentProfile;
        WebSearchProfileState state;
        string provider;
        try
        {
            state = await _storageService.LoadWebSearchStateAsync(profile) ?? WebSearchProfileState.Off;
            provider = await _webSearch.GetProviderNameAsync() ?? string.Empty;
        }
        catch
        {
            state = WebSearchProfileState.Off;
            provider = string.Empty;
        }

        // Zwischendurch das Profil gewechselt: Der Wert gehört nicht mehr zum angezeigten Profil
        if (!string.Equals(profile, CurrentProfile, StringComparison.Ordinal))
            return IsWebSearchActive;

        WebSearchProviderName = provider;
        IsWebSearchActive = state.IsActiveFor(provider);
        return IsWebSearchActive;
    }

    /// <summary>
    /// Häkchen „Auch im Internet suchen“: Ausschalten speichert sofort. Einschalten nur mit eingerichtetem Dienst
    /// (<see cref="WebSearchToggleResult.NotConfigured"/> → Einstellungen öffnen) und bestätigtem Hinweis für diesen
    /// Dienst (<see cref="WebSearchToggleResult.NeedsNotice"/> → Hinweisdialog, danach <see cref="AcceptWebSearchNoticeAsync"/>).
    /// </summary>
    public async Task<WebSearchToggleResult> RequestWebSearchAsync(bool enable)
    {
        if (_webSearch == null)
            return WebSearchToggleResult.NotConfigured;

        var profile = CurrentProfile;
        var state = await _storageService.LoadWebSearchStateAsync(profile) ?? WebSearchProfileState.Off;

        if (!enable)
        {
            await _storageService.SaveWebSearchStateAsync(profile, state with { Enabled = false });
            IsWebSearchActive = false;
            return WebSearchToggleResult.Disabled;
        }

        var provider = await _webSearch.GetProviderNameAsync() ?? string.Empty;
        WebSearchProviderName = provider;
        if (string.IsNullOrEmpty(provider))
        {
            IsWebSearchActive = false;
            return WebSearchToggleResult.NotConfigured;
        }

        if (state.NeedsNotice(provider))
        {
            var ai = await _storageService.LoadAiConfigForProfileAsync(profile);
            IsLocalChatAi = ai?.SelectedProvider is AiProviderType.OllamaLocal or AiProviderType.LmStudioLocal;
            IsWebSearchActive = false;
            return WebSearchToggleResult.NeedsNotice;
        }

        await _storageService.SaveWebSearchStateAsync(profile, state with { Enabled = true });
        IsWebSearchActive = true;
        return WebSearchToggleResult.Enabled;
    }

    /// <summary>
    /// „Verstanden, einschalten“ im Hinweisdialog: merkt den Hinweis für den angezeigten Dienst und schaltet ein
    /// (nur für das aktive Profil).
    /// </summary>
    public async Task AcceptWebSearchNoticeAsync(string providerName)
    {
        if (_webSearch == null || string.IsNullOrEmpty(providerName))
            return;

        await _storageService.SaveWebSearchStateAsync(CurrentProfile, new WebSearchProfileState(true, providerName));
        await RefreshWebSearchStateAsync();
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
/// <summary>Ergebnis des Häkchens „Auch im Internet suchen“.</summary>
public enum WebSearchToggleResult
{
    /// <summary>Ausgeschaltet und gespeichert.</summary>
    Disabled,
    /// <summary>Eingeschaltet und gespeichert.</summary>
    Enabled,
    /// <summary>Erst den Hinweis für diesen Dienst zeigen (Häkchen bleibt aus).</summary>
    NeedsNotice,
    /// <summary>Kein Suchdienst eingerichtet → Einstellungen › Websuche öffnen.</summary>
    NotConfigured
}
