using System.ComponentModel;
using System.Runtime.CompilerServices;
using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Models;
using StudyScope.ViewModels.Mindmap;
using StudyScope.Core.Localization;
using StudyScope.ViewModels.Resources;

namespace StudyScope.ViewModels;

/// <summary>Exportformate eines Berichts (PDF läuft über den Druckdialog der Oberfläche).</summary>
public enum ReportExportFormat
{
    Word,
    Markdown,
    Text,
    Html
}

/// <summary>
/// Steuert den Reiter „Berichte“: Bericht nach Vorlage aus den aktivierten Dokumenten erstellen,
/// mehrere Berichte je Profil verwalten, interaktive Ansicht mit eingebetteten Studio-Inhalten
/// (Mindmap, Karteikarten, Quizfragen, Präsentation, Datentabellen) und Export als Word, Markdown, Text oder HTML.
/// </summary>
public class ReportViewModel : INotifyPropertyChanged
{
    /// <summary>Höchstzahl eingebetteter Karteikarten bzw. Quizfragen (sonst wird der Bericht unübersichtlich).</summary>
    public const int MaxEmbeddedFlashcards = 40;
    public const int MaxEmbeddedQuizQuestions = 10;

    /// <summary>Höchstzahl eingebetteter Datentabellen und ihrer Zeilen (längere Tabellen werden gekürzt und als gekürzt markiert).</summary>
    public const int MaxEmbeddedDataTables = 5;
    public const int MaxEmbeddedDataTableRows = 50;

    /// <summary>Höchstzahl eingebetteter Audio-Skripte.</summary>
    public const int MaxEmbeddedAudioScripts = 3;

    /// <summary>Höchstzahl eingebetteter Video-Skripte.</summary>
    public const int MaxEmbeddedVideoScripts = 3;

    private readonly IReportService _reportService;
    private readonly IDocumentService _documentService;
    private readonly IMindmapService _mindmapService;
    private readonly IFlashcardService _flashcardService;
    private readonly IQuizService _quizService;
    private readonly IPresentationService _presentationService;
    private readonly IDataTableService _dataTableService;
    private readonly IAudioScriptService? _audioScriptService;
    private readonly IVideoScriptService? _videoScriptService;
    private readonly IAudioTranscoder? _transcoder;
    private CancellationTokenSource? _cts;
    private string _profileName = string.Empty;

    // Studio-Inhalte des Profils (bei jedem Laden aktualisiert)
    private MindmapDocument? _mindmap;
    private List<Flashcard> _flashcards = new();
    private QuizLibrary _quiz = new();
    private PresentationDocument? _presentation;
    private DataTableLibrary _dataTables = new();
    private AudioLibrary _audio = new();
    private VideoLibrary _videos = new();

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>Einstellung „Sprache der KI-Ergebnisse“ des Profils (fehlt in Tests → wie Oberfläche).</summary>
    public IOutputLanguageProvider? OutputLanguageProvider { get; set; }

    private async Task<string?> OutputLanguageSettingAsync(string profileName) =>
        OutputLanguageProvider == null ? null : await OutputLanguageProvider.GetSettingAsync(profileName);

    /// <summary>
    /// Websuche je Erstellung (fehlt in Tests bzw. ohne Dienst → Häkchen ausgeblendet). Ins Netz geht nur der selbst
    /// eingegebene Suchtext (<see cref="WebQuery"/>), nie Vorlagen, eigene Vorgaben, Titel, Auszüge oder Dateinamen.
    /// </summary>
    public WebSearchConsent? WebSearch { get; set; }

    /// <summary>Öffnet Web-Quellen im Browser des Systems (fehlt in Tests → nichts geöffnet).</summary>
    public IExternalLinkOpener? LinkOpener { get; set; }

    public ReportViewModel(
        IReportService reportService,
        IDocumentService documentService,
        IMindmapService mindmapService,
        IFlashcardService flashcardService,
        IQuizService quizService,
        IPresentationService presentationService,
        IDataTableService dataTableService,
        IAudioScriptService? audioScriptService = null,
        IVideoScriptService? videoScriptService = null,
        IAudioTranscoder? transcoder = null,
        IOutputLanguageProvider? outputLanguage = null)
    {
        OutputLanguageProvider = outputLanguage;
        _transcoder = transcoder;
        _reportService = reportService;
        _documentService = documentService;
        _mindmapService = mindmapService;
        _flashcardService = flashcardService;
        _quizService = quizService;
        _presentationService = presentationService;
        _dataTableService = dataTableService;
        _audioScriptService = audioScriptService;
        _videoScriptService = videoScriptService;
    }

    // ---------------- Berichte ----------------

    private ReportLibrary _library = new();

    /// <summary>Alle Berichte des Profils, neueste zuerst.</summary>
    public IReadOnlyList<Report> Reports => _library.Reports.OrderByDescending(r => r.CreatedAt).ToList();

    private Report? _selectedReport;
    public Report? SelectedReport
    {
        get => _selectedReport;
        private set
        {
            _selectedReport = value;
            OnPropertyChanged();
            RebuildHtml();
        }
    }

    private string _currentHtml = string.Empty;
    /// <summary>Interaktive HTML-Ansicht des gewählten Berichts (wird in der Oberfläche eingebettet).</summary>
    public string CurrentHtml
    {
        get => _currentHtml;
        private set { _currentHtml = value; OnPropertyChanged(); }
    }

    // ---------------- Formular „Neuer Bericht“ ----------------

    private bool _isFormOpen;
    public bool IsFormOpen { get => _isFormOpen; set { _isFormOpen = value; OnPropertyChanged(); } }

    private ReportTemplate _template = ReportTemplate.StudyGuide;
    public ReportTemplate Template { get => _template; set { _template = value; OnPropertyChanged(); } }

    private string _customInstruction = string.Empty;
    public string CustomInstruction { get => _customInstruction; set { _customInstruction = value; OnPropertyChanged(); } }

    private string _customTitle = string.Empty;
    /// <summary>Optionaler eigener Titel (sonst wählt die KI einen).</summary>
    public string CustomTitle { get => _customTitle; set { _customTitle = value; OnPropertyChanged(); } }

    /// <summary>Einbettungen für den nächsten Bericht.</summary>
    public ReportEmbeds NewEmbeds { get; private set; } = new();

    public void ToggleNewEmbed(string part)
    {
        Toggle(NewEmbeds, part);
        OnPropertyChanged(nameof(NewEmbeds));
    }

    // ---------------- Verfügbare Studio-Inhalte ----------------

    public bool HasMindmap => _mindmap != null;
    public int FlashcardCount => _flashcards.Count;
    public int QuizQuestionCount => _quiz.Topics.Sum(t => t.Questions.Count);
    public int PresentationSlideCount => _presentation?.Slides.Count ?? 0;
    public int DataTableCount => _dataTables.Tables.Count(t => t.Rows.Count > 0);

    /// <summary>Audio-Beiträge mit Skript (eingebettet wird der Text, nicht die Audiodatei).</summary>
    public int AudioScriptCount => _audio.Items.Count(a => a.Segments.Count > 0);

    /// <summary>Videos mit Sprechtext (eingebettet wird der Text je Folie, nicht Folien oder Audio).</summary>
    public int VideoScriptCount => _videos.Items.Count(ReportVideoScripts.HasNarration);

    // ---------------- Websuche (je Erstellung, Standard aus) ----------------

    /// <summary>Häkchen „Auch im Internet suchen“ wird angeboten (Suchdienst im Programm vorhanden).</summary>
    public bool IsWebSearchAvailable => WebSearch != null;

    private bool _useWebSearch;
    /// <summary>Häkchen im Formular „Neuer Bericht“ – nur über <see cref="RequestWebSearchAsync"/> einschaltbar.</summary>
    public bool UseWebSearch { get => _useWebSearch; private set { _useWebSearch = value; OnPropertyChanged(); } }

    private string _webQuery = string.Empty;
    /// <summary>Suchtext des Formulars – der einzige Text, der ins Internet geht (anfangs leer, der Bericht hat kein Thema).</summary>
    public string WebQuery { get => _webQuery; set { _webQuery = value ?? string.Empty; OnPropertyChanged(); } }

    /// <summary>Suchdienst, an den der Suchtext ginge (für Hinweis und Kostenangabe).</summary>
    public string WebSearchProviderName { get; private set; } = string.Empty;

    /// <summary>Die Chat-KI des Profils läuft lokal (Hinweisdialog).</summary>
    public bool IsLocalChatAi { get; private set; }

    private bool _isWebNoticeOpen;
    /// <summary>Der Hinweis vor dem ersten Suchen ist offen (Dialog anzeigen).</summary>
    public bool IsWebNoticeOpen { get => _isWebNoticeOpen; private set { _isWebNoticeOpen = value; OnPropertyChanged(); } }

    /// <summary>Hinweis unter dem Suchfeld: wohin der Text geht, bei Tavily mit Kosten.</summary>
    public string WebSearchCostHint => string.Equals(WebSearchProviderName, "Tavily", StringComparison.Ordinal)
        ? VmStrings.Report_WebHintTavily
        : Loc.Format(VmStrings.WebForm_Hint, ("provider", WebSearchProviderName));

    private bool _isSearchingWeb;
    /// <summary>Die Websuche läuft gerade (vor der KI).</summary>
    public bool IsSearchingWeb { get => _isSearchingWeb; private set { _isSearchingWeb = value; OnPropertyChanged(); } }

    private bool _statusOpensWebSettings;
    /// <summary>Die Statusmeldung bietet „Einstellungen öffnen“ an (Schlüssel bzw. Dienst prüfen).</summary>
    public bool StatusOpensWebSettings { get => _statusOpensWebSettings; private set { _statusOpensWebSettings = value; OnPropertyChanged(); } }

    /// <summary>
    /// Häkchen „Auch im Internet suchen“: Ausschalten sofort; Einschalten nur mit eingerichtetem Dienst
    /// (<see cref="WebSearchToggleResult.NotConfigured"/> → Einstellungen öffnen) und bestätigtem Hinweis
    /// (<see cref="WebSearchToggleResult.NeedsNotice"/> → <see cref="IsWebNoticeOpen"/>). Nichts wird gesucht.
    /// </summary>
    public async Task<WebSearchToggleResult> RequestWebSearchAsync(bool enable)
    {
        if (!enable)
        {
            UseWebSearch = false;
            return WebSearchToggleResult.Disabled;
        }

        if (WebSearch == null)
            return WebSearchToggleResult.NotConfigured;

        var check = await WebSearch.CheckAsync(_profileName);
        WebSearchProviderName = check.ProviderName;
        IsLocalChatAi = check.IsLocalChatAi;
        OnPropertyChanged(nameof(WebSearchProviderName));
        OnPropertyChanged(nameof(WebSearchCostHint));

        switch (check.Result)
        {
            case WebSearchToggleResult.Enabled:
                UseWebSearch = true;
                return WebSearchToggleResult.Enabled;
            case WebSearchToggleResult.NeedsNotice:
                IsWebNoticeOpen = true;
                return WebSearchToggleResult.NeedsNotice;
            default:
                UseWebSearch = false;
                return WebSearchToggleResult.NotConfigured;
        }
    }

    /// <summary>„Verstanden, einschalten“: merkt den Hinweis für diesen Dienst (Chat-Häkchen bleibt) und setzt das Häkchen.</summary>
    public async Task AcceptWebNoticeAsync()
    {
        if (!IsWebNoticeOpen) return;
        IsWebNoticeOpen = false;
        if (WebSearch == null || string.IsNullOrEmpty(WebSearchProviderName))
            return;

        await WebSearch.AcceptNoticeAsync(_profileName, WebSearchProviderName);
        UseWebSearch = true;
    }

    /// <summary>Hinweis abgebrochen: Häkchen bleibt aus, nichts gespeichert.</summary>
    public void CancelWebNotice() => IsWebNoticeOpen = false;

    /// <summary>
    /// Öffnet die Web-Quelle zur Marke „[W n]“ des gewählten Berichts im Browser des Systems. Die Ansicht (iframe) meldet
    /// nur die Nummer; geöffnet wird ausschließlich die gespeicherte Adresse des Treffers und nur, wenn sie http/https ist.
    /// </summary>
    /// <returns>false bei unbekannter Marke, ungültiger Adresse oder ohne Browser.</returns>
    public bool OpenWebSource(int marker)
    {
        var source = SelectedReport?.WebSourceAt(marker);
        if (source == null || LinkOpener == null || !ExternalUrl.TryParse(source.Url, out _))
            return false;
        return LinkOpener.OpenUrl(source.Url);
    }

    // ---------------- Fortschritt und Status ----------------

    private bool _isBusy;
    public bool IsBusy { get => _isBusy; private set { _isBusy = value; OnPropertyChanged(); } }

    private string? _statusMessage;
    public string? StatusMessage { get => _statusMessage; private set { _statusMessage = value; OnPropertyChanged(); } }

    private bool _isError;
    public bool IsError { get => _isError; private set { _isError = value; OnPropertyChanged(); } }

    private bool _isWarning;
    public bool IsWarning { get => _isWarning; private set { _isWarning = value; OnPropertyChanged(); } }

    private IReadOnlyList<string> _statusTips = Array.Empty<string>();
    public IReadOnlyList<string> StatusTips { get => _statusTips; private set { _statusTips = value; OnPropertyChanged(); } }

    private string? _statusDetails;
    public string? StatusDetails { get => _statusDetails; private set { _statusDetails = value; OnPropertyChanged(); } }

    public void ShowStatus(string message, bool isError, IReadOnlyList<string>? tips = null, string? details = null, bool isWarning = false)
    {
        StatusOpensWebSettings = false;
        IsError = isError;
        IsWarning = !isError && isWarning;
        StatusTips = tips ?? Array.Empty<string>();
        StatusDetails = string.IsNullOrWhiteSpace(details) ? null : details;
        StatusMessage = message;
    }

    public void ClearStatus()
    {
        StatusMessage = null;
        StatusOpensWebSettings = false;
        StatusTips = Array.Empty<string>();
        StatusDetails = null;
        IsError = false;
        IsWarning = false;
    }

    public void Cancel() => _cts?.Cancel();

    // ---------------- Laden ----------------

    /// <summary>Vor dem Löschen eines Profils: laufende Aufträge dieses Profils abbrechen und ihr Ende abwarten.</summary>
    public async Task ReleaseProfileAsync(string profileName)
    {
        if (!string.Equals(_profileName, profileName, StringComparison.OrdinalIgnoreCase)) return;
        Cancel();
        await ProfileRelease.WaitUntilIdleAsync(() => IsBusy);
    }

    public async Task LoadForProfileAsync(string profileName)
    {
        Cancel();
        _profileName = profileName;
        ClearStatus();

        _library = await _reportService.LoadLibraryAsync(profileName);
        await LoadStudioContentAsync(profileName);
        UseWebSearch = false;
        WebQuery = string.Empty;
        CancelWebNotice();

        // Standard-Einbettungen: alles, was vorhanden ist
        NewEmbeds = new ReportEmbeds
        {
            Mindmap = HasMindmap,
            Flashcards = FlashcardCount > 0,
            Quiz = QuizQuestionCount > 0,
            Presentation = PresentationSlideCount > 0,
            // Neue Berichte betten Datentabellen, Audio- und Video-Skripte standardmäßig ein (auch später angelegte)
            DataTables = true,
            AudioScripts = true,
            VideoScripts = true
        };

        IsFormOpen = _library.Reports.Count == 0;
        OnPropertyChanged(nameof(Reports));
        OnPropertyChanged(nameof(NewEmbeds));
        SelectedReport = Reports.FirstOrDefault();
        await RefreshMp3AvailabilityAsync();
    }

    private async Task LoadStudioContentAsync(string profileName)
    {
        // Jede Quelle einzeln absichern: ein defekter Teil soll den Bericht nicht verhindern
        _mindmap = await TryLoad(() => _mindmapService.LoadMindmapAsync(profileName), null);
        _flashcards = await TryLoad(() => _flashcardService.LoadFlashcardsAsync(profileName), new List<Flashcard>()) ?? new List<Flashcard>();
        _quiz = await TryLoad(() => _quizService.LoadLibraryAsync(profileName), new QuizLibrary()) ?? new QuizLibrary();
        _presentation = await TryLoad(() => _presentationService.LoadPresentationAsync(profileName), null);
        _dataTables = await TryLoad(() => _dataTableService.LoadLibraryAsync(profileName), new DataTableLibrary()) ?? new DataTableLibrary();
        _audio = _audioScriptService == null
            ? new AudioLibrary()
            : await TryLoad(() => _audioScriptService.LoadLibraryAsync(profileName), new AudioLibrary()) ?? new AudioLibrary();
        _videos = _videoScriptService == null
            ? new VideoLibrary()
            : await TryLoad(() => _videoScriptService.LoadLibraryAsync(profileName), new VideoLibrary()) ?? new VideoLibrary();

        OnPropertyChanged(nameof(HasMindmap));
        OnPropertyChanged(nameof(FlashcardCount));
        OnPropertyChanged(nameof(QuizQuestionCount));
        OnPropertyChanged(nameof(PresentationSlideCount));
        OnPropertyChanged(nameof(DataTableCount));
        OnPropertyChanged(nameof(AudioScriptCount));
        OnPropertyChanged(nameof(VideoScriptCount));
    }

    // T übernimmt die NULL-Zulässigkeit der Ladefunktion (z. B. MindmapDocument? oder List<Flashcard>),
    // sonst warnt der Compiler bei Diensten, die laut Signatur nie null liefern (CS8619).
    private static async Task<T> TryLoad<T>(Func<Task<T>> load, T fallback)
    {
        try { return await load(); }
        catch { return fallback; }
    }

    /// <summary>
    /// Studio-Inhalte für einen Bericht. Karteikarten und Quizfragen werden bevorzugt aus denselben
    /// Dokumenten genommen wie der Bericht; gibt es dazu nichts, werden alle des Profils verwendet.
    /// </summary>
    public ReportStudioContent GetStudioContent(Report report)
    {
        var sources = report.SourceDocuments.ToHashSet(StringComparer.OrdinalIgnoreCase);

        var cards = _flashcards.Where(c => sources.Contains(c.SourceDocument)).ToList();
        if (cards.Count == 0) cards = _flashcards;

        var topics = _quiz.Topics.Where(t => t.Documents.Any(d => sources.Contains(d.FileName))).ToList();
        if (topics.Count == 0) topics = _quiz.Topics;

        // Abwechselnd aus den Themen, damit der Selbsttest den Stoff breit abdeckt
        var questions = new List<QuizQuestion>();
        var queues = topics.Select(t => new Queue<QuizQuestion>(t.Questions)).ToList();
        while (questions.Count < MaxEmbeddedQuizQuestions && queues.Any(q => q.Count > 0))
        {
            foreach (var queue in queues.Where(q => q.Count > 0))
            {
                if (questions.Count >= MaxEmbeddedQuizQuestions) break;
                questions.Add(queue.Dequeue());
            }
        }

        // Datentabellen: bevorzugt aus denselben Dokumenten, neueste zuerst, Zeilen ggf. gekürzt
        var withRows = _dataTables.Tables.Where(t => t.Rows.Count > 0).ToList();
        var tables = withRows.Where(t => t.SourceDocuments.Any(sources.Contains)).ToList();
        if (tables.Count == 0) tables = withRows;

        // Audio-Skripte: ebenso bevorzugt aus denselben Dokumenten, neueste zuerst
        var withSegments = _audio.Items.Where(a => a.Segments.Count > 0).ToList();
        var scripts = withSegments.Where(a => a.SourceDocuments.Any(sources.Contains)).ToList();
        if (scripts.Count == 0) scripts = withSegments;

        // Video-Skripte: ebenso bevorzugt aus denselben Dokumenten, neueste zuerst
        var withNarration = _videos.Items.Where(ReportVideoScripts.HasNarration).ToList();
        var videos = withNarration.Where(v => v.SourceDocuments.Any(sources.Contains)).ToList();
        if (videos.Count == 0) videos = withNarration;

        return new ReportStudioContent
        {
            Mindmap = _mindmap,
            Flashcards = cards.Take(MaxEmbeddedFlashcards).ToList(),
            QuizQuestions = questions,
            Presentation = _presentation,
            DataTables = tables
                .OrderByDescending(t => t.CreatedAt)
                .Take(MaxEmbeddedDataTables)
                .Select(t => new ReportDataTable(t, t.Rows.Take(MaxEmbeddedDataTableRows).ToList()))
                .ToList(),
            AudioScripts = scripts
                .OrderByDescending(a => a.CreatedAt)
                .Take(MaxEmbeddedAudioScripts)
                .ToList(),
            VideoScripts = videos
                .OrderByDescending(v => v.CreatedAt)
                .Take(MaxEmbeddedVideoScripts)
                .ToList()
        };
    }

    // ---------------- Erstellen ----------------

    public async Task GenerateAsync(IEnumerable<DocumentItem> documents)
    {
        if (IsBusy) return;

        var selectedDocs = documents.Where(d => d.IsSelected && !d.IsMissing).ToList();
        if (selectedDocs.Count == 0)
        {
            ShowStatus(VmStrings.Report_SelectDocument, isError: true);
            return;
        }

        if (Template == ReportTemplate.Custom && string.IsNullOrWhiteSpace(CustomInstruction))
        {
            ShowStatus(Loc.Format(VmStrings.Report_CustomMissing, ("custom", TemplateTexts.Name(ReportTemplate.Custom))), isError: true);
            return;
        }

        // Ohne eigenen Suchtext keine Websuche – und kein still erzeugter Bericht ohne Web
        var webQueryText = UseWebSearch && WebSearch != null ? WebQuery.Trim() : null;
        if (webQueryText is { Length: 0 })
        {
            ShowStatus(VmStrings.WebForm_QueryMissing, isError: true);
            return;
        }

        IsBusy = true;
        ClearStatus();
        _cts = new CancellationTokenSource();
        var token = _cts.Token;

        try
        {
            var chunks = new List<string>();
            foreach (var doc in selectedDocs)
                chunks.AddRange(await _documentService.ExtractChunksAsync(doc));

            var outputLanguage = await OutputLanguageSettingAsync(_profileName);
            var template = Template;
            var fallbackTitle = FallbackTitles.Titled(FallbackTitles.Language(outputLanguage, chunks),
                () => TemplateTexts.Name(template), selectedDocs, _profileName);

            WebSearchOutcome? web = null;
            if (webQueryText != null)
            {
                IsSearchingWeb = true;
                try { web = await WebSearch!.SearchForFormAsync(_profileName, webQueryText, outputLanguage, chunks, token); }
                finally { IsSearchingWeb = false; }

                if (web.Abort)
                {
                    UseWebSearch = false;
                    ShowStatus(web.Warning!, isError: true);
                    return;
                }
            }

            var result = await _reportService.GenerateReportAsync(chunks, Template, CustomInstruction, fallbackTitle, outputLanguage, web?.Results, token);
            if (token.IsCancellationRequested)
            {
                ShowStatus(VmStrings.Report_Cancelled, isError: false);
                return;
            }

            if (!result.IsSuccess)
            {
                var failure = MindmapStatusTexts.ForFailure(result.FailureReason, result.RawResponse, GenerationSubject.Report, VmStrings.Report_Generate);
                ShowStatus(failure.Message, isError: true, failure.Tips, failure.Details);
                return;
            }

            var report = result.Report!;
            if (!string.IsNullOrWhiteSpace(CustomTitle))
                report.Title = CustomTitle.Trim();
            report.CreatedAt = DateTime.Now;
            report.SourceDocuments = selectedDocs.Select(d => d.FileName).ToList();
            report.WebQuery = webQueryText;
            report.Embeds = new ReportEmbeds
            {
                Mindmap = NewEmbeds.Mindmap,
                Flashcards = NewEmbeds.Flashcards,
                Quiz = NewEmbeds.Quiz,
                Presentation = NewEmbeds.Presentation,
                DataTables = NewEmbeds.IncludesDataTables,
                AudioScripts = NewEmbeds.IncludesAudioScripts,
                VideoScripts = NewEmbeds.IncludesVideoScripts
            };

            _library.Reports.Add(report);
            await _reportService.SaveLibraryAsync(_profileName, _library);

            CustomTitle = string.Empty;
            UseWebSearch = false;
            WebQuery = string.Empty;
            IsFormOpen = false;
            OnPropertyChanged(nameof(Reports));
            SelectedReport = report;

            if (result.WasRepaired)
                ShowResult(VmStrings.Report_CreatedRepaired, warning: true, web, report,
                    new[] { VmStrings.Report_TipRegenerate, VmStrings.Report_TipFewerDocuments });
            else
                ShowResult(Loc.Format(VmStrings.Report_Created, ("title", report.Title), ("sections", report.Sections.Count)), warning: false, web, report);
        }
        catch (OperationCanceledException)
        {
            ShowStatus(VmStrings.Report_Cancelled, isError: false);
        }
        catch (Exception ex)
        {
            ShowStatus(Loc.Format(VmStrings.Report_GenerateFailed, ("error", ex.Message)), isError: true);
        }
        finally
        {
            _cts?.Dispose();
            _cts = null;
            IsBusy = false;
        }
    }

    /// <summary>Hängt an eine Erfolgsmeldung an, wie viele Quellen aus dem Internet zitiert sind bzw. warum ohne Web.</summary>
    private void ShowResult(string message, bool warning, WebSearchOutcome? web, Report report, IReadOnlyList<string>? tips = null)
    {
        if (web == null)
        {
            ShowStatus(message, isError: false, tips, isWarning: warning);
            return;
        }

        if (web.Results != null)
        {
            ShowStatus(message + " " + Loc.Format(VmStrings.Report_WebSources, ("count", report.WebSources?.Count ?? 0)), isError: false, tips, isWarning: warning);
            return;
        }

        ShowStatus(message + " " + web.Warning, isError: false, tips, isWarning: true);
        StatusOpensWebSettings = web.OpensSettings;
    }

    // ---------------- Verwalten ----------------

    public void SelectReport(string reportId)
    {
        SelectedReport = _library.Reports.FirstOrDefault(r => r.Id == reportId);
        IsFormOpen = false;
    }

    public void OpenForm()
    {
        IsFormOpen = true;
        ClearStatus();
    }

    public async Task<bool> RenameReportAsync(string reportId, string newTitle)
    {
        var report = _library.Reports.FirstOrDefault(r => r.Id == reportId);
        var title = newTitle.Trim();
        if (report == null || title.Length == 0)
            return false;

        report.Title = title;
        await _reportService.SaveLibraryAsync(_profileName, _library);
        OnPropertyChanged(nameof(Reports));
        if (SelectedReport?.Id == reportId) RebuildHtml();
        return true;
    }

    public async Task DeleteReportAsync(string reportId)
    {
        var report = _library.Reports.FirstOrDefault(r => r.Id == reportId);
        if (report == null) return;

        _library.Reports.Remove(report);
        await _reportService.SaveLibraryAsync(_profileName, _library);
        OnPropertyChanged(nameof(Reports));

        if (SelectedReport?.Id == reportId)
            SelectedReport = Reports.FirstOrDefault();
        if (_library.Reports.Count == 0)
            IsFormOpen = true;

        ShowStatus(Loc.Format(VmStrings.Report_Deleted, ("title", report.Title)), isError: false);
    }

    /// <summary>Schaltet eine Einbettung des gewählten Berichts um (mindmap, flashcards, quiz, presentation, datatables).</summary>
    public async Task ToggleEmbedAsync(string part)
    {
        if (SelectedReport == null) return;

        Toggle(SelectedReport.Embeds, part);
        await _reportService.SaveLibraryAsync(_profileName, _library);
        OnPropertyChanged(nameof(SelectedReport));
        RebuildHtml();
    }

    private static void Toggle(ReportEmbeds embeds, string part)
    {
        switch (part)
        {
            case "mindmap": embeds.Mindmap = !embeds.Mindmap; break;
            case "flashcards": embeds.Flashcards = !embeds.Flashcards; break;
            case "quiz": embeds.Quiz = !embeds.Quiz; break;
            case "presentation": embeds.Presentation = !embeds.Presentation; break;
            case "datatables": embeds.DataTables = !embeds.IncludesDataTables; break;
            case "audio": embeds.AudioScripts = !embeds.IncludesAudioScripts; break;
            case "video": embeds.VideoScripts = !embeds.IncludesVideoScripts; break;
        }
    }

    // In der App: Video-Abschnitt mit „▶ Video abspielen“ (keine eingebetteten Player – die Ansicht bleibt leicht)
    private void RebuildHtml()
    {
        CurrentHtml = SelectedReport == null
            ? string.Empty
            : BuildInAppHtml(SelectedReport);
        OnPropertyChanged(nameof(CanEmbedVideoPlayers));
        OnPropertyChanged(nameof(VideoPlayersEstimateText));
    }

    private string BuildInAppHtml(Report report)
    {
        var studio = GetStudioContent(report);
        return _reportService.ExportToHtml(report, studio, new ReportHtmlOptions { InApp = true }, ExportCulture.For(report, studio.Filter(report.Embeds)));
    }

    // ---------------- Videos im HTML-Bericht ----------------

    private bool _embedVideoPlayers;
    /// <summary>Beim HTML-Export je Video einen Player mit Folien und Ton einbetten (Standard: aus – die Datei wird groß).</summary>
    public bool EmbedVideoPlayers { get => _embedVideoPlayers; set { _embedVideoPlayers = value; OnPropertyChanged(); OnPropertyChanged(nameof(VideoPlayersEstimateText)); } }

    private bool _htmlUseMp3 = true;
    /// <summary>Tonspuren als MP3 einbetten (nur wirksam, wenn <see cref="IsMp3Available"/>).</summary>
    public bool HtmlUseMp3 { get => _htmlUseMp3; set { _htmlUseMp3 = value; OnPropertyChanged(); OnPropertyChanged(nameof(VideoPlayersEstimateText)); } }

    private bool _isMp3Available;
    public bool IsMp3Available { get => _isMp3Available; private set { _isMp3Available = value; OnPropertyChanged(); OnPropertyChanged(nameof(VideoPlayersEstimateText)); } }

    private bool UseMp3 => IsMp3Available && HtmlUseMp3 && _transcoder != null;

    public async Task RefreshMp3AvailabilityAsync()
    {
        if (_transcoder == null) { IsMp3Available = false; return; }
        try { IsMp3Available = await _transcoder.IsMp3AvailableAsync(); }
        catch { IsMp3Available = false; }
    }

    /// <summary>Videos, die im gewählten Bericht eingebettet sind (Häkchen „Video-Skripte“ an, Video mit Sprechtext).</summary>
    public IReadOnlyList<VideoDocument> EmbeddedVideos =>
        SelectedReport == null ? Array.Empty<VideoDocument>() : GetStudioContent(SelectedReport).Filter(SelectedReport.Embeds).VideoScripts;

    /// <summary>Das Häkchen „Videos im HTML-Bericht einbetten“ ist sinnvoll (Bericht enthält Video-Skripte).</summary>
    public bool CanEmbedVideoPlayers => _videoScriptService != null && EmbeddedVideos.Count > 0;

    /// <summary>„2 Videos · ca. 23 MB · 1 mit Ton (WAV), 1 ohne Ton (fester Takt)“ – nur bei gesetztem Häkchen.</summary>
    public string? VideoPlayersEstimateText
    {
        get
        {
            if (!EmbedVideoPlayers || !CanEmbedVideoPlayers) return null;
            var videos = EmbeddedVideos;
            var e = _videoScriptService!.EstimateHtml(_profileName, videos, UseMp3);
            var count = Loc.Format(VmStrings.Report_VideoCount, ("count", videos.Count));
            var silent = e.VideoCount - e.VideosWithAudio;
            var format = e.UsesMp3 ? "MP3" : "WAV";
            var audio = e.VideosWithAudio switch
            {
                0 => VmStrings.Report_AudioNone,
                _ when silent == 0 => Loc.Format(VmStrings.Report_AudioAll, ("format", format)),
                _ => Loc.Format(VmStrings.Report_AudioMixed, ("withAudio", e.VideosWithAudio), ("format", format), ("silent", silent))
            };
            return Loc.Format(VmStrings.Report_PlayersEstimate, ("size", MediaTexts.Size(e.Megabytes)), ("videos", count), ("audio", audio));
        }
    }

    /// <summary>Player-Daten der eingebetteten Videos für den HTML-Export (Ton nur bei aktueller Gemini-Audiodatei).</summary>
    private async Task<ReportHtmlOptions> BuildHtmlExportOptionsAsync()
    {
        if (!EmbedVideoPlayers || !CanEmbedVideoPlayers) return ReportHtmlOptions.Default;
        var players = new Dictionary<string, VideoPlayerData>();
        foreach (var video in EmbeddedVideos)
        {
            var mp3 = UseMp3 && _videoScriptService!.HasCurrentAudio(_profileName, video) ? _transcoder : null;
            players[video.Id] = await _videoScriptService!.BuildPlayerDataAsync(_profileName, video, mp3);
        }
        return new ReportHtmlOptions { VideoPlayers = players };
    }

    // ---------------- Export ----------------

    public static string Extension(ReportExportFormat format) => format switch
    {
        ReportExportFormat.Word => "docx",
        ReportExportFormat.Markdown => "md",
        ReportExportFormat.Text => "txt",
        _ => "html"
    };

    public static string FormatDescription(ReportExportFormat format) => format switch
    {
        ReportExportFormat.Word => VmStrings.Report_FormatWord,
        ReportExportFormat.Markdown => VmStrings.Report_FormatMarkdown,
        ReportExportFormat.Text => VmStrings.Report_FormatText,
        _ => VmStrings.Report_FormatHtml
    };

    public async Task<bool> ExportAsync(ReportExportFormat format, string filePath)
    {
        if (SelectedReport == null) return false;

        try
        {
            var studio = GetStudioContent(SelectedReport);
            var culture = ExportCulture.For(SelectedReport, studio.Filter(SelectedReport.Embeds));
            switch (format)
            {
                case ReportExportFormat.Word:
                    await _reportService.ExportToDocxAsync(SelectedReport, studio, filePath, culture);
                    break;
                case ReportExportFormat.Markdown:
                    await File.WriteAllTextAsync(filePath, _reportService.ExportToMarkdown(SelectedReport, studio, culture));
                    break;
                case ReportExportFormat.Text:
                    await File.WriteAllTextAsync(filePath, _reportService.ExportToPlainText(SelectedReport, studio, culture));
                    break;
                default:
                    var options = await BuildHtmlExportOptionsAsync();
                    var html = _reportService.ExportToHtml(SelectedReport, studio, options, culture);
                    if (options.VideoPlayers.Count == 0)
                    {
                        await File.WriteAllTextAsync(filePath, html);
                        break;
                    }
                    // Mit Videos kann die Datei groß werden: erst temporär schreiben, dann umbenennen
                    var temp = filePath + ".tmp";
                    try
                    {
                        await File.WriteAllTextAsync(temp, html, new System.Text.UTF8Encoding(false));
                        File.Move(temp, filePath, overwrite: true);
                    }
                    finally
                    {
                        if (File.Exists(temp)) File.Delete(temp);
                    }
                    break;
            }

            ShowStatus(Loc.Format(VmStrings.Report_Exported, ("format", FormatDescription(format)), ("file", Path.GetFileName(filePath))), isError: false);
            return true;
        }
        catch (Exception ex)
        {
            ShowStatus(Loc.Format(VmStrings.Report_ExportFailed, ("error", ex.Message)), isError: true,
                new[] { VmStrings.Report_TipFileOpen });
            return false;
        }
    }

    /// <summary>Dateiname aus dem Berichtstitel ohne unzulässige Zeichen.</summary>
    public string SuggestFileName(ReportExportFormat format)
    {
        var name = string.IsNullOrWhiteSpace(SelectedReport?.Title) ? "Bericht" : SelectedReport!.Title;
        foreach (var c in Path.GetInvalidFileNameChars().Concat(new[] { '/', '\\', ':', '*', '?', '"', '<', '>', '|' }))
            name = name.Replace(c, '_');
        name = name.Length > 60 ? name[..60] : name;
        return $"{name.Trim()}_{DateTime.Now:yyyyMMdd}.{Extension(format)}";
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
