using System.Globalization;
using Moq;
using NUnit.Framework;
using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Models;
using StudyScope.Infrastructure.Services;
using StudyScope.ViewModels;

namespace StudyScope.Tests.ViewModels;

/// <summary>
/// Websuche je Erstellung im Bericht (6-2): eigenes Häkchen (Standard aus, unabhängig vom Chat), ins Netz geht nur der
/// selbst eingegebene Suchtext, leeres Feld wird abgelehnt, derselbe Hinweis wie im Chat (schaltet das Chat-Häkchen nicht
/// ein), Fehler sind sichtbar. Web-Quellen öffnen nur über die gespeicherte http/https-Adresse zur gemeldeten Marke.
/// </summary>
[TestFixture]
public class ReportWebSearchTests
{
    private const string Profile = "Testprofil";
    private string _dir = null!;
    private Mock<ILlmService> _llm = null!;
    private Mock<IWebSearchService> _web = null!;
    private Mock<IStorageService> _storage = null!;
    private Mock<IExternalLinkOpener> _opener = null!;
    private WebSearchProfileState _state = WebSearchProfileState.Off;
    private string _provider = "Tavily";
    private LlmRequest? _request;
    private WebSearchQuery? _query;
    private ReportViewModel _vm = null!;

    private static readonly WebSearchResult[] Results =
    {
        new("Photosynthese – Überblick", "https://example.org/photosynthese", "Ausschnitt eins."),
        new("C4-Pflanzen", "https://www.example.org/c4", "Ausschnitt zwei.")
    };

    private const string Response = """
        [{"title": "Testbericht", "summary": "Kurz.", "sections": [{"heading": "A",
          "paragraphs": ["Aus den Unterlagen.", "Aus dem Web [W2] und [W1]."]}]}]
        """;

    [SetUp]
    public async Task SetUp()
    {
        _dir = Path.Combine(Path.GetTempPath(), "StudyScope_RpWebVm_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_dir);
        _state = WebSearchProfileState.Off;   // Hinweis noch nie bestätigt
        _provider = "Tavily";
        _request = null;
        _query = null;

        _llm = new Mock<ILlmService>();
        _llm.Setup(l => l.AskAsync(It.IsAny<LlmRequest>(), It.IsAny<CancellationToken>()))
            .Callback<LlmRequest, CancellationToken>((r, _) => _request = r)
            .ReturnsAsync(Response);

        _web = new Mock<IWebSearchService>();
        _web.Setup(w => w.GetProviderNameAsync()).ReturnsAsync(() => _provider);
        _web.Setup(w => w.SearchAsync(It.IsAny<WebSearchQuery>(), It.IsAny<CultureInfo>(), It.IsAny<CancellationToken>()))
            .Callback<WebSearchQuery, CultureInfo, CancellationToken>((q, _, _) => _query = q)
            .ReturnsAsync(Results);

        _storage = new Mock<IStorageService>();
        _storage.Setup(s => s.LoadWebSearchStateAsync(Profile)).ReturnsAsync(() => _state);
        _storage.Setup(s => s.SaveWebSearchStateAsync(Profile, It.IsAny<WebSearchProfileState>()))
            .Callback<string, WebSearchProfileState>((_, st) => _state = st)
            .Returns(Task.CompletedTask);

        _opener = new Mock<IExternalLinkOpener>();
        _opener.Setup(o => o.OpenUrl(It.IsAny<string>())).Returns(true);

        var documents = new Mock<IDocumentService>();
        documents.Setup(d => d.ExtractChunksAsync(It.IsAny<string>(), It.IsAny<int>()))
            .ReturnsAsync(new List<string> { "Die Photosynthese findet in den Chloroplasten statt. Die Zellatmung setzt Energie frei." });

        _vm = new ReportViewModel(new ReportService(_llm.Object, _dir), documents.Object, Mock.Of<IMindmapService>(), Mock.Of<IFlashcardService>(),
            Mock.Of<IQuizService>(), Mock.Of<IPresentationService>(), Mock.Of<IDataTableService>())
        {
            WebSearch = new WebSearchConsent(_web.Object, _storage.Object),
            LinkOpener = _opener.Object
        };
        await _vm.LoadForProfileAsync(Profile);
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_dir)) Directory.Delete(_dir, recursive: true);
    }

    private static List<DocumentItem> Documents() => new()
    {
        new DocumentItem { FileName = "skript.txt", FilePath = "geheim/skript.txt", IsSelected = true }
    };

    private void NeverSearched() =>
        _web.Verify(w => w.SearchAsync(It.IsAny<WebSearchQuery>(), It.IsAny<CultureInfo>(), It.IsAny<CancellationToken>()), Times.Never);

    private async Task EnableAsync()
    {
        Assert.That(await _vm.RequestWebSearchAsync(true), Is.EqualTo(WebSearchToggleResult.NeedsNotice));
        await _vm.AcceptWebNoticeAsync();
        Assert.That(_vm.UseWebSearch, Is.True);
    }

    // ------------------------------------------------------------------ ohne Häkchen

    [Test]
    public async Task WithoutCheckbox_NeverSearches()
    {
        _state = new WebSearchProfileState(true, "Tavily");   // Chat-Häkchen an – gilt nicht für den Bericht
        await _vm.GenerateAsync(Documents());

        NeverSearched();
        Assert.That(_vm.UseWebSearch, Is.False, "Standard aus");
        Assert.That(_request!.WebSearch, Is.False);
        Assert.That(_vm.SelectedReport!.WebQuery, Is.Null);
        Assert.That(_vm.SelectedReport.WebSources, Is.Null);
    }

    // ------------------------------------------------------------------ mit Häkchen

    [Test]
    public async Task OnlyOwnSearchText_GoesToTheWeb()
    {
        await EnableAsync();
        Assert.That(_vm.WebQuery, Is.Empty, "der Bericht hat kein Thema – nichts vorbelegt");
        _vm.Template = ReportTemplate.Custom;
        _vm.CustomInstruction = "Geheime Vorgabe";
        _vm.CustomTitle = "Geheimer Titel";
        _vm.WebQuery = "  C4-Pflanzen Forschung  ";

        await _vm.GenerateAsync(Documents());

        Assert.That(_query!.Text, Is.EqualTo("C4-Pflanzen Forschung"));
        Assert.That(_request!.WebSearch, Is.True);
        var report = _vm.SelectedReport!;
        Assert.Multiple(() =>
        {
            Assert.That(report.WebQuery, Is.EqualTo("C4-Pflanzen Forschung"));
            Assert.That(report.WebSources!.Select(w => w.Url), Is.EqualTo(new[] { "https://www.example.org/c4", "https://example.org/photosynthese" }));
            Assert.That(_vm.StatusMessage, Does.Contain("2 Quellen aus dem Internet zitiert."));
            Assert.That(_vm.UseWebSearch, Is.False, "nach dem Erstellen zurückgesetzt");
            Assert.That(_vm.WebQuery, Is.Empty);
            Assert.That(_state.Enabled, Is.False, "Chat-Häkchen bleibt aus");
            Assert.That(_state.NoticeAcceptedFor, Is.EqualTo("Tavily"));
        });
    }

    [Test]
    public async Task EmptySearchText_Refused_NoAiCall()
    {
        await EnableAsync();
        _vm.WebQuery = "   ";
        await _vm.GenerateAsync(Documents());

        NeverSearched();
        Assert.That(_request, Is.Null);
        Assert.That(_vm.IsError, Is.True);
        Assert.That(_vm.Reports, Is.Empty);
    }

    [Test]
    public async Task NoticeCancelled_StaysOff_NothingSaved()
    {
        Assert.That(await _vm.RequestWebSearchAsync(true), Is.EqualTo(WebSearchToggleResult.NeedsNotice));
        Assert.That(_vm.IsWebNoticeOpen, Is.True);
        _vm.CancelWebNotice();
        Assert.That(_vm.UseWebSearch, Is.False);
        _storage.Verify(s => s.SaveWebSearchStateAsync(It.IsAny<string>(), It.IsAny<WebSearchProfileState>()), Times.Never);
    }

    [Test]
    public async Task NoticeAlreadyAccepted_EnablesDirectly_AndOffAgain()
    {
        _state = new WebSearchProfileState(false, "Tavily");   // Hinweis schon bestätigt (z. B. im Chat), Chat-Häkchen aus
        Assert.That(await _vm.RequestWebSearchAsync(true), Is.EqualTo(WebSearchToggleResult.Enabled));
        Assert.That(await _vm.RequestWebSearchAsync(false), Is.EqualTo(WebSearchToggleResult.Disabled));
        Assert.That(_vm.UseWebSearch, Is.False);
    }

    [Test]
    public async Task NotConfigured_ReportsIt()
    {
        _provider = string.Empty;
        Assert.That(await _vm.RequestWebSearchAsync(true), Is.EqualTo(WebSearchToggleResult.NotConfigured));
        Assert.That(_vm.UseWebSearch, Is.False);
    }

    [Test]
    public async Task ProviderChanged_BeforeSearch_Aborts()
    {
        await EnableAsync();
        _vm.WebQuery = "C4";
        _provider = "SearXNG";
        await _vm.GenerateAsync(Documents());

        NeverSearched();
        Assert.That(_request, Is.Null);
        Assert.That(_vm.UseWebSearch, Is.False);
        Assert.That(_vm.IsError, Is.True);
    }

    [Test]
    public async Task SearchError_ReportFromDocumentsOnly_WithWarningAndSettings()
    {
        await EnableAsync();
        _vm.WebQuery = "C4";
        _web.Setup(w => w.SearchAsync(It.IsAny<WebSearchQuery>(), It.IsAny<CultureInfo>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new WebSearchException("Schlüssel abgelehnt.", "Tavily", statusCode: 401, kind: WebSearchErrorKind.Rejected));

        await _vm.GenerateAsync(Documents());

        Assert.That(_request!.WebSearch, Is.False, "nur Unterlagen");
        Assert.That(_vm.SelectedReport!.WebSources, Is.Null);
        Assert.That(_vm.IsWarning, Is.True);
        Assert.That(_vm.StatusMessage, Does.Contain("Schlüssel abgelehnt."));
        Assert.That(_vm.StatusOpensWebSettings, Is.True);
    }

    [Test]
    public async Task NoResults_ReportFromDocumentsOnly_WithWarning()
    {
        await EnableAsync();
        _vm.WebQuery = "C4";
        _web.Setup(w => w.SearchAsync(It.IsAny<WebSearchQuery>(), It.IsAny<CultureInfo>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<WebSearchResult>());

        await _vm.GenerateAsync(Documents());

        Assert.That(_request!.WebSearch, Is.False);
        Assert.That(_vm.IsWarning, Is.True);
        Assert.That(_vm.StatusOpensWebSettings, Is.False);
    }

    // ------------------------------------------------------------------ Quellen öffnen

    [Test]
    public async Task OpenWebSource_OpensOnlyStoredAddressOfMarker()
    {
        await EnableAsync();
        _vm.WebQuery = "C4";
        await _vm.GenerateAsync(Documents());

        Assert.That(_vm.OpenWebSource(1), Is.True);
        _opener.Verify(o => o.OpenUrl("https://www.example.org/c4"), Times.Once);
        Assert.That(_vm.OpenWebSource(0), Is.False);
        Assert.That(_vm.OpenWebSource(3), Is.False);
        Assert.That(_vm.OpenWebSource(-1), Is.False);
        _opener.Verify(o => o.OpenUrl(It.IsAny<string>()), Times.Once);
    }

    [Test]
    public async Task OpenWebSource_StoredNonHttpAddress_NotOpened()
    {
        await EnableAsync();
        _vm.WebQuery = "C4";
        await _vm.GenerateAsync(Documents());
        _vm.SelectedReport!.WebSources![0].Url = "javascript:alert(1)";

        Assert.That(_vm.OpenWebSource(1), Is.False);
        _opener.Verify(o => o.OpenUrl(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void ReportScript_ForwardsOnlyIntegerMarkers()
    {
        var script = File.ReadAllText(Path.Combine(TestContext.CurrentContext.TestDirectory, "..", "..", "..", "..",
            "StudyScope.UI", "wwwroot", "js", "studyscope-report.js"));
        Assert.That(script, Does.Contain("d.type === 'studyscope-open-web' && Number.isInteger(d.marker)"));
        Assert.That(script, Does.Contain("invokeMethodAsync('OpenWebSourceFromReport', d.marker)"));
        Assert.That(script, Does.Contain("e.source !== frame.contentWindow"), "nur Meldungen aus dem Bericht-Rahmen");
    }
}
