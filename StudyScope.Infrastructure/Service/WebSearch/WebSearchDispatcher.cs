using System.Globalization;
using System.Net.Http;
using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Models;

namespace StudyScope.Infrastructure.Services;

/// <summary>
/// Einzige <see cref="IWebSearchService"/>-Implementierung im Betrieb: lädt bei jedem Aufruf die gespeicherten
/// Einstellungen und wählt den Suchdienst. Mit <see cref="FakeEnvironmentVariable"/> = 1 (nur für Prüfungen) liefert
/// immer die Fake-Suche feste Treffer ohne Netzwerkzugriff – die App tut sonst nie so, als hätte sie gesucht.
/// </summary>
public sealed class WebSearchDispatcher : IWebSearchService
{
    /// <summary>Umgebungsvariable für Oberflächenprüfungen: „1“ = Fake-Suche statt eines echten Dienstes.</summary>
    public const string FakeEnvironmentVariable = "STUDYSCOPE_FAKE_WEBSEARCH";

    private readonly IStorageService _storage;
    private readonly IWebSearchProvider _tavily;
    private readonly IWebSearchProvider _searxng;
    private readonly IWebSearchProvider _fake = new FakeWebSearchService();
    private readonly Func<string, string?> _environment;
    private readonly IKeyAccess _keyAccess;

    public WebSearchDispatcher(IStorageService storage, HttpClient http, Func<string, string?>? environment = null, IKeyAccess? keyAccess = null)
        : this(storage, new TavilySearchService(http), new SearxngSearchService(http), environment, keyAccess)
    {
    }

    /// <summary>Für Tests: eigene Dienste und Umgebung.</summary>
    public WebSearchDispatcher(IStorageService storage, IWebSearchProvider tavily, IWebSearchProvider searxng, Func<string, string?>? environment = null,
        IKeyAccess? keyAccess = null)
    {
        _storage = storage;
        _tavily = tavily;
        _searxng = searxng;
        _environment = environment ?? Environment.GetEnvironmentVariable;
        _keyAccess = keyAccess ?? NoKeyring.Instance;
    }

    /// <summary>Fake-Suche aktiv (nur über die Umgebungsvariable, nie über die Einstellungen).</summary>
    public bool IsFakeMode => _environment(FakeEnvironmentVariable) == "1";

    public async Task<IReadOnlyList<WebSearchResult>> SearchAsync(WebSearchQuery query, CultureInfo language, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        var settings = await _storage.LoadWebSearchSettingsAsync();
        // Suche = aktive Aktion: nur hier zum Entsperren des Schlüsselbunds auffordern (und nur, wenn Tavily ihn braucht)
        if (!IsFakeMode && settings is { Provider: WebSearchProviderType.Tavily, TavilyApiKeyIsLocked: true }
            && await _keyAccess.EnsureUnlockedAsync(cancellationToken))
            settings = await _storage.LoadWebSearchSettingsAsync();
        var maxResults = WebSearchSettings.ClampMaxResults(settings.MaxResults);
        if (IsFakeMode)
            return await _fake.SearchAsync(settings, query, language, maxResults, cancellationToken);

        return await ProviderFor(settings).SearchAsync(settings, query, language, maxResults, cancellationToken);
    }

    public async Task<int> TestAsync(WebSearchSettings settings, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(settings);
        // Fester Suchbegriff, keine Benutzerdaten; Trefferzahl wie eingestellt (bei Tavily trotzdem 1 Credit)
        var results = await ProviderFor(settings).SearchAsync(settings, WebSearchQuery.ConnectionTest(), CultureInfo.CurrentUICulture,
            WebSearchSettings.ClampMaxResults(settings.MaxResults), cancellationToken);
        return results.Count;
    }

    public async Task<WebSearchVerification> VerifyAsync(WebSearchSettings settings, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(settings);
        if (settings.Provider == WebSearchProviderType.None)
            return WebSearchVerification.Ok();
        try
        {
            // Bewusst der echte Dienst, auch bei Fake-Suche: geprüft werden die eingegebenen Werte
            return await ProviderFor(settings).VerifyAsync(settings, cancellationToken);
        }
        catch (WebSearchException ex)
        {
            return WebSearchVerification.FromException(ex);
        }
    }

    public async Task<bool> IsConfiguredAsync() =>
        IsFakeMode || (await _storage.LoadWebSearchSettingsAsync()).IsConfigured;

    public async Task<string> GetProviderNameAsync()
    {
        if (IsFakeMode) return FakeWebSearchService.ProviderName;
        var settings = await _storage.LoadWebSearchSettingsAsync();
        return settings.IsConfigured ? settings.ProviderName : string.Empty;
    }

    private IWebSearchProvider ProviderFor(WebSearchSettings settings)
    {
        if (settings is { Provider: WebSearchProviderType.Tavily, TavilyApiKeyNeedsReentry: true })
            throw WebSearchException.KeyUnreadable(settings.ProviderName);
        if (settings is { Provider: WebSearchProviderType.Tavily, TavilyApiKeyIsLocked: true })
            throw WebSearchException.KeyLocked(settings.ProviderName);
        if (!settings.IsConfigured)
            throw WebSearchException.NotConfigured();

        return settings.Provider switch
        {
            WebSearchProviderType.Tavily => _tavily,
            WebSearchProviderType.Searxng => _searxng,
            _ => throw WebSearchException.NotConfigured()
        };
    }
}
