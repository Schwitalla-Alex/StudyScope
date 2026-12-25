using System.Globalization;

namespace StudyScope.ViewModels.Menu;

/// <summary>
/// Bedienungsanleitung in der App: Adresse der Hilfeseite (beim Bauen aus <c>docs/handbuch</c> erzeugt, liegt unter
/// <c>wwwroot/help/&lt;sprache&gt;/index.html</c>) und Zuordnung Reiter → Kapitel für F1.
/// </summary>
public static class ManualPage
{
    public const string FallbackLanguage = "en";

    /// <summary>Kapitel (Teil des Dateinamens „08-chat.md“) je Reiter.</summary>
    public static IReadOnlyDictionary<string, string> Chapters { get; } = new Dictionary<string, string>
    {
        [AppTabs.Chat] = "chat",
        [AppTabs.Cards] = "karteikarten",
        [AppTabs.Mindmap] = "mindmap",
        [AppTabs.Presentation] = "praesentation",
        [AppTabs.Quiz] = "quiz",
        [AppTabs.Tables] = "datentabelle",
        [AppTabs.Audio] = "audio",
        [AppTabs.Video] = "video",
        [AppTabs.Reports] = "berichte",
    };

    public const string SettingsChapter = "einstellungen";

    /// <summary>Kapitel für F1; unbekannter Reiter → Anfang der Anleitung („“).</summary>
    public static string ChapterFor(string activeTab, bool settingsOpen) =>
        settingsOpen ? SettingsChapter : Chapters.GetValueOrDefault(activeTab, "");

    /// <summary>
    /// Adresse relativ zu <c>wwwroot</c> für die Oberflächensprache („de-AT“ → „de“); gibt es keine Seite der Sprache, die
    /// englische. Null, wenn auch die fehlt.
    /// </summary>
    public static string? UrlFor(CultureInfo culture, string chapter, Func<string, bool> pageExists)
    {
        var anchor = chapter.Length > 0 ? "#" + chapter : "";
        for (var c = culture; c.Name.Length > 0; c = c.Parent)
            if (pageExists(PathOf(c.Name))) return PathOf(c.Name) + anchor;
        return pageExists(PathOf(FallbackLanguage)) ? PathOf(FallbackLanguage) + anchor : null;
    }

    private static string PathOf(string language) => $"help/{language}/index.html";
}
