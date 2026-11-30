using System.Globalization;
using Moq;
using NUnit.Framework;
using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Models;
using StudyScope.Infrastructure.Services;
using StudyScope.ViewModels;
using StudyScope.ViewModels.DataTable;

namespace StudyScope.Tests.ViewModels;

/// <summary>
/// Websuche je Erzeugung in der Datentabelle (6-1): eigenes Häkchen (Standard aus, unabhängig vom Chat), ins Netz geht
/// nur der selbst eingegebene Suchtext, leeres Feld wird abgelehnt, derselbe Hinweis wie im Chat (schaltet das Chat-Häkchen
/// nicht ein), Fehler sind sichtbar, Ergänzen standardmäßig ohne Web.
/// </summary>
[TestFixture]
public class DataTableWebSearchTests
{
    private const string Profile = "Testprofil";
    private string _dir = null!;
    private Mock<ILlmService> _llm = null!;
    private Mock<IWebSearchService> _web = null!;
    private Mock<IStorageService> _storage = null!;
    private Mock<IDocumentService> _documents = null!;
    private WebSearchProfileState _state = WebSearchProfileState.Off;
    private string _provider = "Tavily";
    private LlmRequest? _request;
    private WebSearchQuery? _query;
    private DataTableViewModel _vm = null!;

    private static readonly WebSearchResult[] Results =
    {
        new("Photosynthese – Überblick", "https://example.org/photosynthese", "Ausschnitt eins."),
        new("C4-Pflanzen", "https://www.example.org/c4", "Ausschnitt zwei.")
    };

    private const string Response =
        "[{\"title\": \"Testtabelle\", \"columns\": [\"Begriff\", \"Info\"], \"rows\": [" +
        "{\"cells\": [\"Photosynthese\", \"Licht\"], \"source\": \"skript.txt; W1\"}," +
        "{\"cells\": [\"C4\", \"effizient\"], \"source\": \"W2\"}," +
        "{\"cells\": [\"Zellatmung\", \"Energie\"], \"source\": \"skript.txt\"}]}]";

    [SetUp]
    public async Task SetUp()
    {
        _dir = Path.Combine(Path.GetTempPath(), "StudyScope_DtWebVm_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_dir);
        _state = new WebSearchProfileState(false, "Tavily");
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

        _documents = new Mock<IDocumentService>();
        _documents.Setup(d => d.ExtractChunksAsync(It.IsAny<string>(), It.IsAny<int>()))
            .ReturnsAsync(new List<string> { "Die Photosynthese findet in den Chloroplasten statt. Die Zellatmung setzt Energie frei." });

        _vm = new DataTableViewModel(new DataTableService(_llm.Object, _dir), _documents.Object)
        {
            WebSearch = new WebSearchConsent(_web.Object, _storage.Object)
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

    // ------------------------------------------------------------------ ohne Häkchen

    [Test]
    public async Task WithoutCheckbox_NeverSearches_AndRequestHasNoWeb()
    {
        _vm.Topic = "Photosynthese";
        await _vm.GenerateAsync(Documents());

        NeverSearched();
        Assert.That(_vm.UseWebSearch, Is.False, "Standard aus");
        Assert.That(_request!.WebSearch, Is.False);
        Assert.That(_vm.SelectedTable!.WebQuery, Is.Null);
        Assert.That(_vm.SelectedTable.Rows.Any(r => r.HasWebSources), Is.False);
    }

    [Test]
    public async Task ChatCheckboxOn_DoesNotEnableTableSearch()
    {
        _state = new WebSearchProfileState(true, "Tavily");
        await _vm.GenerateAsync(Documents());
        NeverSearched();
    }

    // ------------------------------------------------------------------ mit Häkchen: nur der eigene Suchtext

    [Test]
    public async Task Checkbox_PrefillsTopic_AndSendsOnlyTheSearchText()
    {
        _vm.Topic = "Photosynthese";
        _vm.CustomTitle = "Meine Tabelle";
        Assert.That(await _vm.RequestWebSearchAsync(DataTableWebTarget.NewTable, true), Is.EqualTo(WebSearchToggleResult.Enabled));
        Assert.That(_vm.WebQuery, Is.EqualTo("Photosynthese"), "vorbelegt mit dem selbst eingegebenen Thema");

        _vm.WebQuery = "C4-Pflanzen\nKennzahlen";
        await _vm.GenerateAsync(Documents());

        Assert.Multiple(() =>
        {
            Assert.That(_query!.Text, Is.EqualTo("C4-Pflanzen Kennzahlen"), "genau der Feldtext");
            foreach (var forbidden in new[] { "skript", "geheim", "Chloroplasten", "Meine Tabelle", "Begriffe", "Testprofil" })
                Assert.That(_query.Text, Does.Not.Contain(forbidden));
            Assert.That(_request!.WebSearch, Is.True);
            var table = _vm.SelectedTable!;
            Assert.That(table.WebQuery, Is.EqualTo("C4-Pflanzen\nKennzahlen".Trim()));
            Assert.That(DataTableSources.Display(table.Rows[0]), Is.EqualTo("skript.txt; Web: Photosynthese – Überblick"));
            Assert.That(DataTableSources.Display(table.Rows[1]), Is.EqualTo("Web: C4-Pflanzen"));
            Assert.That(DataTableSources.Display(table.Rows[2]), Is.EqualTo("skript.txt"));
            Assert.That(_vm.StatusMessage, Does.Contain("2 Zeilen stützen sich auf das Internet"));
            Assert.That(_vm.UseWebSearch, Is.False, "nicht gemerkt");
        });
    }

    [Test]
    public async Task Topic_IsNotSearched_WhenUserClearsTheField()
    {
        _vm.Topic = "Photosynthese";
        await _vm.RequestWebSearchAsync(DataTableWebTarget.NewTable, true);
        _vm.WebQuery = "   ";
        await _vm.GenerateAsync(Documents());

        NeverSearched();
        _llm.Verify(l => l.AskAsync(It.IsAny<LlmRequest>(), It.IsAny<CancellationToken>()), Times.Never, "kein stilles Erstellen ohne Web");
        Assert.That(_vm.IsError, Is.True);
        Assert.That(_vm.StatusMessage, Does.Contain("wonach im Internet gesucht werden soll"));
    }

    [Test]
    public async Task Disable_TurnsCheckboxOff()
    {
        await _vm.RequestWebSearchAsync(DataTableWebTarget.NewTable, true);
        Assert.That(await _vm.RequestWebSearchAsync(DataTableWebTarget.NewTable, false), Is.EqualTo(WebSearchToggleResult.Disabled));
        _vm.WebQuery = "x";
        await _vm.GenerateAsync(Documents());
        NeverSearched();
    }

    // ------------------------------------------------------------------ Hinweis und Dienst

    [Test]
    public async Task NotConfigured_ReturnsNotConfigured()
    {
        _provider = string.Empty;
        Assert.That(await _vm.RequestWebSearchAsync(DataTableWebTarget.NewTable, true), Is.EqualTo(WebSearchToggleResult.NotConfigured));
        Assert.That(_vm.UseWebSearch, Is.False);
    }

    [Test]
    public async Task Notice_SharedWithChat_AcceptDoesNotEnableChat()
    {
        _state = WebSearchProfileState.Off;
        Assert.That(await _vm.RequestWebSearchAsync(DataTableWebTarget.NewTable, true), Is.EqualTo(WebSearchToggleResult.NeedsNotice));
        Assert.That(_vm.IsWebNoticeOpen, Is.True);
        Assert.That(_vm.UseWebSearch, Is.False);

        await _vm.AcceptWebNoticeAsync();

        Assert.That(_vm.IsWebNoticeOpen, Is.False);
        Assert.That(_vm.UseWebSearch, Is.True);
        Assert.That(_state, Is.EqualTo(new WebSearchProfileState(false, "Tavily")), "Hinweis gemerkt, Chat-Häkchen bleibt aus");
    }

    [Test]
    public async Task Notice_AfterProviderChange_KeepsChatOff()
    {
        _state = new WebSearchProfileState(true, "SearXNG");
        await _vm.RequestWebSearchAsync(DataTableWebTarget.NewTable, true);
        await _vm.AcceptWebNoticeAsync();
        Assert.That(_state, Is.EqualTo(new WebSearchProfileState(false, "Tavily")), "Chat war nach dem Wechsel aus und bleibt aus");
    }

    [Test]
    public async Task Notice_Cancel_LeavesCheckboxOff()
    {
        _state = WebSearchProfileState.Off;
        await _vm.RequestWebSearchAsync(DataTableWebTarget.NewTable, true);
        _vm.CancelWebNotice();
        Assert.That(_vm.UseWebSearch, Is.False);
        Assert.That(_state, Is.EqualTo(WebSearchProfileState.Off));
    }

    [Test]
    public async Task ProviderChangedBeforeGenerate_DoesNotSearch()
    {
        await _vm.RequestWebSearchAsync(DataTableWebTarget.NewTable, true);
        _vm.WebQuery = "C4";
        _provider = "SearXNG";
        await _vm.GenerateAsync(Documents());

        NeverSearched();
        _llm.Verify(l => l.AskAsync(It.IsAny<LlmRequest>(), It.IsAny<CancellationToken>()), Times.Never);
        Assert.That(_vm.IsError, Is.True);
        Assert.That(_vm.UseWebSearch, Is.False);
    }

    // ------------------------------------------------------------------ Fehler sichtbar, nie still

    [Test]
    public async Task SearchFails_TableFromDocuments_WithWarningAndSettingsButton()
    {
        _web.Setup(w => w.SearchAsync(It.IsAny<WebSearchQuery>(), It.IsAny<CultureInfo>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(WebSearchException.FromHttpStatus("Tavily", 401, "{}"));
        await _vm.RequestWebSearchAsync(DataTableWebTarget.NewTable, true);
        _vm.WebQuery = "C4";
        await _vm.GenerateAsync(Documents());

        Assert.Multiple(() =>
        {
            Assert.That(_request!.WebSearch, Is.False, "nur Unterlagen");
            Assert.That(_vm.SelectedTable!.Rows.Any(r => r.HasWebSources), Is.False);
            Assert.That(_vm.IsWarning, Is.True);
            Assert.That(_vm.StatusMessage, Does.Contain("Websuche nicht verfügbar"));
            Assert.That(_vm.StatusOpensWebSettings, Is.True);
        });
    }

    [Test]
    public async Task NoResults_TableFromDocuments_WithWarning()
    {
        _web.Setup(w => w.SearchAsync(It.IsAny<WebSearchQuery>(), It.IsAny<CultureInfo>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<WebSearchResult>());
        await _vm.RequestWebSearchAsync(DataTableWebTarget.NewTable, true);
        _vm.WebQuery = "C4";
        await _vm.GenerateAsync(Documents());

        Assert.That(_request!.WebSearch, Is.False);
        Assert.That(_vm.IsWarning, Is.True);
        Assert.That(_vm.StatusMessage, Does.Contain("keine Treffer"));
        Assert.That(_vm.StatusOpensWebSettings, Is.False);
    }

    [Test]
    public async Task Cancel_DuringSearch_StopsBeforeAi()
    {
        _web.Setup(w => w.SearchAsync(It.IsAny<WebSearchQuery>(), It.IsAny<CultureInfo>(), It.IsAny<CancellationToken>()))
            .Returns<WebSearchQuery, CultureInfo, CancellationToken>(async (_, _, ct) =>
            {
                _vm.Cancel();
                await Task.Delay(10, CancellationToken.None);
                ct.ThrowIfCancellationRequested();
                return Results;
            });
        await _vm.RequestWebSearchAsync(DataTableWebTarget.NewTable, true);
        _vm.WebQuery = "C4";
        await _vm.GenerateAsync(Documents());

        _llm.Verify(l => l.AskAsync(It.IsAny<LlmRequest>(), It.IsAny<CancellationToken>()), Times.Never);
        Assert.That(_vm.Tables, Is.Empty);
        Assert.That(_vm.IsSearchingWeb, Is.False);
    }

    // ------------------------------------------------------------------ Weitere Zeilen ergänzen

    [Test]
    public async Task MoreRows_DefaultWithoutWeb_OptionalWithStoredQuery()
    {
        await _vm.RequestWebSearchAsync(DataTableWebTarget.NewTable, true);
        _vm.WebQuery = "C4-Pflanzen";
        await _vm.GenerateAsync(Documents());
        _web.Invocations.Clear();

        _llm.Setup(l => l.AskAsync(It.IsAny<LlmRequest>(), It.IsAny<CancellationToken>()))
            .Callback<LlmRequest, CancellationToken>((r, _) => _request = r)
            .ReturnsAsync("[{\"title\": \"T\", \"columns\": [\"Begriff\", \"Info\"], \"rows\": [{\"cells\": [\"Glukose\", \"Zucker\"], \"source\": \"W1\"}]}]");

        // Standard: ohne Web
        Assert.That(_vm.AppendUseWebSearch, Is.False);
        await _vm.GenerateMoreRowsAsync(Documents());
        NeverSearched();
        Assert.That(_request!.WebSearch, Is.False);

        // Mit Häkchen: vorbelegt mit dem gespeicherten Suchtext der Tabelle
        _llm.Setup(l => l.AskAsync(It.IsAny<LlmRequest>(), It.IsAny<CancellationToken>()))
            .Callback<LlmRequest, CancellationToken>((r, _) => _request = r)
            .ReturnsAsync("[{\"title\": \"T\", \"columns\": [\"Begriff\", \"Info\"], \"rows\": [{\"cells\": [\"Stärke\", \"Speicher\"], \"source\": \"W1\"}]}]");
        await _vm.RequestWebSearchAsync(DataTableWebTarget.MoreRows, true);
        Assert.That(_vm.AppendWebQuery, Is.EqualTo("C4-Pflanzen"));
        await _vm.GenerateMoreRowsAsync(Documents());

        Assert.That(_query!.Text, Is.EqualTo("C4-Pflanzen"));
        Assert.That(_request!.WebSearch, Is.True);
        Assert.That(_vm.SelectedTable!.Rows.Last().WebSources!.Single().Url, Is.EqualTo("https://example.org/photosynthese"));
    }

    [Test]
    public async Task MoreRows_WithoutStoredQuery_StartsEmpty_AndRequiresText()
    {
        await _vm.GenerateAsync(Documents());
        await _vm.RequestWebSearchAsync(DataTableWebTarget.MoreRows, true);
        Assert.That(_vm.AppendWebQuery, Is.Empty, "kein Titel, keine Spalten, kein Thema der KI als Vorbelegung");

        _llm.Invocations.Clear();
        await _vm.GenerateMoreRowsAsync(Documents());
        NeverSearched();
        _llm.Verify(l => l.AskAsync(It.IsAny<LlmRequest>(), It.IsAny<CancellationToken>()), Times.Never);
        Assert.That(_vm.IsError, Is.True);
    }

    [Test]
    public async Task Source_Edit_ChangesOnlyTheDocument()
    {
        await _vm.RequestWebSearchAsync(DataTableWebTarget.NewTable, true);
        _vm.WebQuery = "C4";
        await _vm.GenerateAsync(Documents());
        var row = _vm.SelectedTable!.Rows[0];

        await _vm.SetCellAsync(row.Id, DataTableSorting.SourceColumn, "andere.pdf");
        Assert.That(DataTableSources.Display(row), Is.EqualTo("andere.pdf; Web: Photosynthese – Überblick"));
        Assert.That(DataTableSorting.Apply(_vm.SelectedTable.Rows, "Überblick", null, false), Has.Count.EqualTo(1), "Filter findet Web-Titel");
    }
}
