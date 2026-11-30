using System.Globalization;
using Moq;
using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Models;
using StudyScope.Infrastructure.AI;
using StudyScope.Infrastructure.Services;

namespace StudyScope.Tests.Localization;

/// <summary>
/// Die Prompts an die KI bleiben in jeder Oberflächensprache deutsch und Zeichen für Zeichen gleich (samt Art und
/// Sprache im Request): Die Antworten der Fake-KI werten deutsche Merkmale aus („Erstelle eine Datentabelle“,
/// „Format: Podcast-Gespräch“ …). Wer einen Anzeigetext in einen Prompt übernimmt, bekommt hier einen Fehler.
/// Die Sprache der KI-Ergebnisse steht nur in der Sprachzeile (Phase 3c); hier ist sie ausdrücklich Deutsch, damit die
/// Oberflächensprache keinen Einfluss hat (Standard „wie Oberfläche“ prüft OutputLanguageTests).
/// </summary>
[TestFixture]
public class PromptCultureTests
{
    private static readonly string[] Chunks =
    {
        "Die Photosynthese wandelt Lichtenergie in chemische Energie um. Sie findet in den Chloroplasten statt.",
        "Die Zellatmung setzt die gespeicherte Energie wieder frei. Dabei entsteht Kohlenstoffdioxid.",
    };

    private static readonly string[] OtherCultures = { "en-US", "fr-FR", "ar-SA" };

    private static readonly System.Text.RegularExpressions.Regex RandomTag = new(@"#\d+");

    [Test]
    public void AllPrompts_AreIdenticalInEveryUiCulture()
    {
        var german = BuildAll("de-DE");
        Assert.That(german, Has.Count.GreaterThan(20), "zu wenige Prompts erfasst");

        foreach (var culture in OtherCultures)
        {
            var other = BuildAll(culture);
            Assert.That(other.Keys, Is.EquivalentTo(german.Keys), culture);
            foreach (var (name, request) in german)
                Assert.That(Describe(other[name]), Is.EqualTo(Describe(request)), $"Prompt „{name}“ weicht unter {culture} ab");
        }
    }

    [Test]
    public void FakeAi_AnswersIdenticallyInEveryUiCulture()
    {
        // Gleiche Antwort = gleicher Zweig der Fake-KI (Karteikarten, Mindmap, Quiz, Bericht, Datentabelle, Audio, Video …)
        var german = AnswerAll("de-DE");
        foreach (var culture in OtherCultures)
        {
            var other = AnswerAll(culture);
            foreach (var (name, answer) in german)
                Assert.That(other[name], Is.EqualTo(answer), $"Fake-KI antwortet auf „{name}“ unter {culture} anders");
        }
    }

    [Test]
    public void Prompts_KeepGermanRoutingMarkers()
    {
        var prompts = BuildAll("en-US");
        Assert.Multiple(() =>
        {
            Assert.That(prompts["Audio Podcast Medium"].Prompt, Does.Contain("Format: Podcast-Gespräch"));
            Assert.That(prompts["Audio Briefing Short"].Prompt, Does.Contain("Format: Kurz-Briefing"));
            Assert.That(prompts.Where(p => p.Key.StartsWith("Datentabelle")).Select(p => p.Value.Prompt), Has.All.StartWith("Erstelle eine Datentabelle"));
            Assert.That(prompts.Where(p => p.Key.StartsWith("Bericht")).Select(p => p.Value.Prompt), Has.All.StartWith("Erstelle einen Bericht"));
            Assert.That(prompts["Video"].Prompt, Does.StartWith("Erstelle ein Video-Skript"));
            Assert.That(prompts["Quizfragen"].Prompt, Does.StartWith("Erstelle 5 Quizfragen"));
            // Jeder Auftrag trägt seine Art im Request (die Fake-KI und der Dispatcher erkennen ihn nur daran), kein Text eine Kennzeile
            Assert.That(prompts.Where(p => !p.Key.StartsWith("Web-")).Select(p => p.Value.Task), Has.None.Null);
            Assert.That(prompts.Values.Select(r => r.Prompt), Has.None.Contains("[StudyScope-"));
        });
    }

    private static Dictionary<string, string> AnswerAll(string culture) =>
        WithCulture(culture, () =>
        {
            var fake = new FakeLlmService();
            // Die Fake-KI nummeriert Quizfragen zufällig („[Testmodus #4505]“) – die Nummer zählt nicht
            return BuildAll(culture).ToDictionary(p => p.Key,
                p => RandomTag.Replace(fake.AskAsync(p.Value).GetAwaiter().GetResult(), "#N"));
        });

    private static Dictionary<string, LlmRequest> BuildAll(string culture) => WithCulture(culture, () =>
    {
        var prompts = new Dictionary<string, LlmRequest>();

        foreach (var format in Enum.GetValues<AudioScriptFormat>())
            foreach (var length in Enum.GetValues<AudioScriptLength>())
            {
                prompts[$"Audio {format} {length}"] = Marked(TaskKind.AudioScript, AudioScriptService.BuildPrompt(format, length, null));
                prompts[$"Audio {format} {length} Schwerpunkt"] = Marked(TaskKind.AudioScript, AudioScriptService.BuildPrompt(format, length, "Photosynthese"));
            }

        foreach (var template in Enum.GetValues<DataTableTemplate>())
            prompts[$"Datentabelle {template}"] = Marked(TaskKind.DataTable, DataTableService.BuildPrompt(template, string.Empty, Array.Empty<string>(), null));
        prompts["Datentabelle eigene Spalten"] = Marked(TaskKind.DataTable, DataTableService.BuildPrompt(DataTableTemplate.Custom, "Vergleiche die Prozesse", new[] { "Prozess", "Ort" }, "Energie"));

        foreach (var template in Enum.GetValues<ReportTemplate>())
            prompts[$"Bericht {template}"] = Marked(TaskKind.Report, ReportService.BuildPrompt(template, string.Empty));

        var topic = new QuizTopic { Name = "Photosynthese", Description = "Licht und Energie" };
        prompts["Quizfragen"] = Marked(TaskKind.QuizQuestions, QuizService.BuildQuestionPrompt(topic, 5, Enum.GetValues<QuizQuestionType>()));

        prompts["Video"] = Marked(TaskKind.VideoScript, VideoScriptService.BuildPrompt(new PresentationDocument
        {
            Title = "Energie in Zellen",
            Slides =
            {
                new PresentationSlide { Title = "Photosynthese", Bullets = { "Licht wird zu Energie" }, Notes = "Die Pflanze nutzt Licht." },
                new PresentationSlide { Title = "Zellatmung", Bullets = { "Energie wird frei" } },
            }
        }));

        // Dienste, deren Prompt nur beim Aufruf entsteht: über eine Attrappe abfangen
        prompts["Karteikarten"] = Capture(llm => new FlashcardService(llm).GenerateFlashcardsAsync(Chunks, 5, "de"));
        prompts["Mindmap"] = Capture(llm => new MindmapService(llm).GenerateMindmapAsync(Chunks, "Energie", "de"));
        prompts["Präsentation"] = Capture(llm => new PresentationService(llm).GenerateFromDocumentsAsync(Chunks, "Energie", 6, "de"));
        prompts["Quiz-Themen"] = Capture(llm => new QuizService(llm).SuggestTopicsAsync(Chunks, "de"));

        // Chat mit Websuche (4-2): Frage mit Anweisung, beschriftete Auszüge, Systemanweisungen
        prompts["Web-Chat"] = LlmRequest.Chat(WebContextPrompt.WithWebInstruction("Was ist ATP?"), Chunks) with { WebSearch = true };
        prompts["Web-Auszug"] = LlmRequest.Chat(WebContextPrompt.WebChunk("W1", new WebSearchResult("Titel", "https://example.org/a", "Ausschnitt")), Chunks);
        prompts["Web-Systemanweisung"] = LlmRequest.Chat(LlmServiceDispatcher.RagWebSystemPromptFor(null), Chunks);
        prompts["Web-Systemanweisung en"] = LlmRequest.Chat(LlmServiceDispatcher.RagWebSystemPromptFor(CultureInfo.GetCultureInfo("en")), Chunks);
        return prompts;
    });

    private static LlmRequest Marked(TaskKind kind, string prompt) => LlmRequest.ForTask(kind, prompt, Chunks, null);

    /// <summary>Vergleichbare Beschreibung eines Requests (Art, Web, Sprache, Text).</summary>
    private static string Describe(LlmRequest request) =>
        $"{request.Task}|{request.WebSearch}|{request.OutputLanguage?.Name}|{request.Prompt}";

    private static LlmRequest Capture(Func<ILlmService, Task> run)
    {
        LlmRequest? request = null;
        var llm = new Mock<ILlmService>();
        llm.Setup(m => m.AskAsync(It.IsAny<LlmRequest>(), It.IsAny<CancellationToken>()))
            .Callback<LlmRequest, CancellationToken>((r, _) => request ??= r)
            .ReturnsAsync("[]");
        run(llm.Object).GetAwaiter().GetResult();
        Assert.That(request, Is.Not.Null, "kein Prompt abgefangen");
        return request!;
    }

    private static T WithCulture<T>(string name, Func<T> action)
    {
        var (ui, format) = (CultureInfo.CurrentUICulture, CultureInfo.CurrentCulture);
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(name);
            return action();
        }
        finally
        {
            CultureInfo.CurrentUICulture = ui;
            CultureInfo.CurrentCulture = format;
        }
    }
}
