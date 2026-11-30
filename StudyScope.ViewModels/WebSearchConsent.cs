using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Localization;
using StudyScope.Core.Models;
using StudyScope.ViewModels.Resources;

namespace StudyScope.ViewModels;

/// <summary>Stand der Websuche für ein Häkchen „Auch im Internet suchen“ in einem Formular (Datentabelle, Bericht).</summary>
/// <param name="Result">
/// <see cref="WebSearchToggleResult.Enabled"/> = darf suchen, <see cref="WebSearchToggleResult.NeedsNotice"/> = erst den
/// Hinweis für diesen Dienst bestätigen, <see cref="WebSearchToggleResult.NotConfigured"/> = kein Suchdienst eingerichtet.
/// </param>
/// <param name="ProviderName">Dienst, an den der Suchtext ginge (für Hinweis und Kostenangabe).</param>
/// <param name="IsLocalChatAi">Die Chat-KI des Profils läuft lokal (Hinweis: nicht mehr vollständig offline).</param>
public sealed record WebSearchConsentCheck(WebSearchToggleResult Result, string ProviderName, bool IsLocalChatAi);

/// <summary>Ergebnis der Websuche vor der KI: Treffer (null = ohne Web) bzw. Hinweis, warum nur die Unterlagen zählen.</summary>
/// <param name="Results">Treffer; null bei Fehler, ohne Treffer oder Abbruch.</param>
/// <param name="Warning">Hinweis für die Statusmeldung (null bei Treffern).</param>
/// <param name="OpensSettings">Der Hinweis bekommt „Einstellungen öffnen“ (Einstellungen können helfen).</param>
/// <param name="Abort">Nicht erzeugen: Der Dienst hat gewechselt, der Hinweis muss erst bestätigt werden.</param>
public sealed record WebSearchOutcome(IReadOnlyList<WebSearchResult>? Results, string? Warning, bool OpensSettings, bool Abort);

/// <summary>
/// Websuche je Erzeugung (Datentabelle, Bericht): eigenes Häkchen im Formular, unabhängig vom Chat-Häkchen. Voraussetzung sind
/// ein eingerichteter Suchdienst und der für genau diesen Dienst bestätigte Hinweis – derselbe Hinweis wie im Chat
/// (<see cref="WebSearchProfileState.NoticeAcceptedFor"/>, je Profil). Bestätigen hier schaltet das Chat-Häkchen nie ein.
/// </summary>
public sealed class WebSearchConsent
{
    private readonly IStorageService _storage;

    public WebSearchConsent(IWebSearchService search, IStorageService storage)
    {
        Search = search;
        _storage = storage;
    }

    /// <summary>Suchdienst (nur mit einer <see cref="WebSearchQuery"/> aus dem selbst eingegebenen Suchtext aufrufen).</summary>
    public IWebSearchService Search { get; }

    /// <summary>Darf das Profil jetzt suchen? Liest Dienst und Hinweis bei jedem Aufruf neu (Dienst kann gewechselt haben).</summary>
    public async Task<WebSearchConsentCheck> CheckAsync(string profileName)
    {
        string provider;
        WebSearchProfileState state;
        try
        {
            provider = await Search.GetProviderNameAsync() ?? string.Empty;
            state = await _storage.LoadWebSearchStateAsync(profileName) ?? WebSearchProfileState.Off;
        }
        catch
        {
            return new WebSearchConsentCheck(WebSearchToggleResult.NotConfigured, string.Empty, false);
        }

        if (string.IsNullOrEmpty(provider))
            return new WebSearchConsentCheck(WebSearchToggleResult.NotConfigured, string.Empty, false);

        if (!state.NeedsNotice(provider))
            return new WebSearchConsentCheck(WebSearchToggleResult.Enabled, provider, false);

        var ai = await _storage.LoadAiConfigForProfileAsync(profileName);
        var local = ai?.SelectedProvider is AiProviderType.OllamaLocal or AiProviderType.LmStudioLocal;
        return new WebSearchConsentCheck(WebSearchToggleResult.NeedsNotice, provider, local);
    }

    /// <summary>
    /// „Verstanden, einschalten“ im Hinweis aus einem Formular: merkt den Hinweis für diesen Dienst. Das Chat-Häkchen
    /// bleibt, wie es angezeigt wurde – war es für einen anderen Dienst eingeschaltet (und daher aus), bleibt es aus.
    /// </summary>
    public async Task AcceptNoticeAsync(string profileName, string providerName)
    {
        if (string.IsNullOrEmpty(providerName)) return;
        var state = await _storage.LoadWebSearchStateAsync(profileName) ?? WebSearchProfileState.Off;
        var chatWasActive = state.IsActiveFor(providerName);
        await _storage.SaveWebSearchStateAsync(profileName, new WebSearchProfileState(chatWasActive, providerName));
    }

    /// <summary>
    /// Sucht mit dem selbst eingegebenen Suchtext (einziger Weg: <see cref="WebSearchQuery.FromUserQuestion"/>). Prüft vorher
    /// erneut Dienst und Hinweis (der Dienst kann inzwischen gewechselt haben – dann nicht suchen, <see cref="WebSearchOutcome.Abort"/>).
    /// Fehler und fehlende Treffer werden nie still übergangen: Das Ergebnis entsteht dann nur aus den Unterlagen, mit Hinweis.
    /// Ein Abbruch durch den Benutzer bleibt eine <see cref="OperationCanceledException"/>.
    /// </summary>
    /// <param name="texts">Texte der Unterlagen (für die Ergebnissprache „wie Unterlagen“).</param>
    public async Task<WebSearchOutcome> SearchForFormAsync(string profileName, string queryText, string? outputLanguage,
        IEnumerable<string> texts, CancellationToken cancellationToken)
    {
        var check = await CheckAsync(profileName);
        if (check.Result == WebSearchToggleResult.NeedsNotice)
            return new WebSearchOutcome(null, VmStrings.WebForm_NoticeAgain, false, Abort: true);

        if (check.Result == WebSearchToggleResult.NotConfigured)
        {
            var notConfigured = WebSearchException.NotConfigured();
            return new WebSearchOutcome(null, Loc.Format(VmStrings.WebForm_Unavailable, ("error", notConfigured.Message)), true, Abort: false);
        }

        try
        {
            var language = OutputLanguage.Resolve(outputLanguage, texts);
            var results = await Search.SearchAsync(WebSearchQuery.FromUserQuestion(queryText), language, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            return results.Count == 0
                ? new WebSearchOutcome(null, VmStrings.WebForm_NoResults, false, Abort: false)
                : new WebSearchOutcome(results, null, false, Abort: false);
        }
        catch (WebSearchException ex)
        {
            return new WebSearchOutcome(null, Loc.Format(VmStrings.WebForm_Unavailable, ("error", ex.Message)), ex.SettingsCanHelp, Abort: false);
        }
    }
}
