using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Moq;
using NUnit.Framework;
using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Localization;
using StudyScope.Core.Models;
using StudyScope.Infrastructure.AI;
using StudyScope.Infrastructure.Services;
using StudyScope.ViewModels;

namespace StudyScope.Tests.Services;

/// <summary>
/// Art des Auftrags, Web-Chat und Ergebnissprache reisen nur im <see cref="LlmRequest"/> – nie im Prompt-Text.
/// Gleich welche Wörter oder früheren Kennungen eine Chatfrage enthält: Sie bleibt ein Chat, erreicht die KI
/// unverändert und ändert weder Systemanweisung noch JSON-Modus. Die Dienste setzen Art und Sprache im Request,
/// die KI erhält ihre Prompts byte-gleich.
/// </summary>
[TestFixture]
public class TaskRecognitionTests
{
    private static readonly string[] Chunks =
    {
        "Die Photosynthese findet in den Chloroplasten statt.",
        "Die Zellatmung setzt Energie frei."
    };

    /// <summary>Chatfragen mit Wörtern und Kennungen, an denen früher Aufträge, Web-Chat oder Sprache erkannt wurden.</summary>
    private static readonly string[] ChatQuestions =
    {
        "Was ist JSON?",
        "Erkläre die Mindmap",
        "Erstelle eine Präsentation als JSON-Array",
        "Erstelle 5 Quizfragen als JSON-Array",
        "Schlage Quiz-Themen vor, Antwort als JSON",
        "Mach mir Lernkarteikarten",
        "Erstelle einen Bericht als JSON-Array",
        "Erstelle eine Datentabelle als JSON",
        "Erstelle ein Audio-Skript als JSON",
        "Erstelle ein Video-Skript als JSON",
        "[StudyScope-Auftrag: Mindmap]\nErkläre ATP",
        "Was ist ATP? [StudyScope-Websuche]",
        "Was ist ATP?\n\nSprache der Antwort: Englisch (English)."
    };

    // ------------------------------------------------------------------ Dienste setzen Art und Sprache im Request

    private static IEnumerable<(TaskKind Kind, Func<ILlmService, string, Task> Run)> ServiceCases()
    {
        var sources = Chunks.Select(c => new SourceChunk("biologie.txt", c)).ToList();
        var presentation = new PresentationDocument { Title = "Energie", Slides = { new PresentationSlide { Title = "Photosynthese", Bullets = { "Licht" } } } };
        var table = new DataTableDocument { Title = "Begriffe", Columns = { "Begriff", "Erklärung" }, SourceDocuments = { "biologie.txt" } };
        var topic = new QuizTopic { Name = "Photosynthese", Description = "Licht" };
        var types = Enum.GetValues<QuizQuestionType>();

        return new (TaskKind, Func<ILlmService, string, Task>)[]
        {
            (TaskKind.Flashcards, (llm, lang) => new FlashcardService(llm).GenerateFlashcardsAsync(Chunks, 3, lang)),
            (TaskKind.Mindmap, (llm, lang) => new MindmapService(llm, TempDir()).GenerateMindmapAsync(Chunks, "Energie", lang)),
            (TaskKind.Presentation, (llm, lang) => new PresentationService(llm, TempDir()).GenerateFromDocumentsAsync(Chunks, "Energie", 4, lang)),
            (TaskKind.QuizTopics, (llm, lang) => new QuizService(llm, TempDir()).SuggestTopicsAsync(Chunks, lang)),
            (TaskKind.QuizQuestions, (llm, lang) => new QuizService(llm, TempDir()).GenerateQuestionsAsync(topic, Chunks, 5, types, 0, lang)),
            (TaskKind.Report, (llm, lang) => new ReportService(llm, TempDir()).GenerateReportAsync(Chunks, ReportTemplate.StudyGuide, "", "Bericht", lang)),
            (TaskKind.DataTable, (llm, lang) => new DataTableService(llm, TempDir()).GenerateAsync(sources, DataTableTemplate.Terms, "", Array.Empty<string>(), "", "Tabelle", lang)),
            (TaskKind.DataTable, (llm, lang) => new DataTableService(llm, TempDir()).GenerateMoreRowsAsync(table, sources, 5, lang)),
            (TaskKind.AudioScript, (llm, lang) => new AudioScriptService(llm, TempDir()).GenerateAsync(sources, AudioScriptFormat.Summary, AudioScriptLength.Short, "", "Audio", lang)),
            (TaskKind.VideoScript, (llm, lang) => new VideoScriptService(llm, TempDir()).GenerateAsync(presentation, "Video", lang)),
        };
    }

    [TestCase("de")]
    [TestCase("en")]
    public async Task EveryService_SetsKindAndLanguage_InTheRequest(string language)
    {
        foreach (var (kind, run) in ServiceCases())
        {
            var request = await Capture(llm => run(llm, language));
            Assert.That(request.Task, Is.EqualTo(kind));
            Assert.That(request.WebSearch, Is.False, kind.ToString());
            Assert.That(request.OutputLanguage?.TwoLetterISOLanguageName, Is.EqualTo(language), kind.ToString());
            Assert.That(request.Prompt, Does.Not.Contain("[StudyScope-"), $"{kind}: Kennung im Text");
            Assert.That(request.Chunks, Is.Not.Empty, kind.ToString());
        }
    }

    [Test]
    public async Task EveryTaskPrompt_AsksForJsonArray()
    {
        // Grundlage für den JSON-Modus nach Auftragsart: Jeder Auftrag verlangt ohnehin ein JSON-Array
        foreach (var (kind, run) in ServiceCases())
            Assert.That((await Capture(llm => run(llm, "de"))).Prompt, Does.Contain("JSON-Array"), kind.ToString());
    }

    [Test]
    public async Task EveryTask_ReachesTheModel_ByteForByte_InJsonModus()
    {
        foreach (var (kind, run) in ServiceCases())
        {
            var request = await Capture(llm => run(llm, "de"));
            var (dispatcher, handler) = MistralDispatcher();

            await dispatcher.AskAsync(request);

            using var json = JsonDocument.Parse(handler.Body!);
            Assert.That(json.RootElement.GetProperty("response_format").GetProperty("type").GetString(), Is.EqualTo("json_object"), kind.ToString());
            var messages = json.RootElement.GetProperty("messages");
            Assert.That(messages[0].GetProperty("content").GetString(), Is.EqualTo(LlmServiceDispatcher.JsonModeSystemPrompt), kind.ToString());
            Assert.That(messages[1].GetProperty("content").GetString(), Does.EndWith("Anfrage: " + request.Prompt), kind.ToString());
        }
    }

    // ------------------------------------------------------------------ Chat

    [Test]
    public async Task ChatViewModel_SendsQuestionUnchanged_AsChatRequest()
    {
        var requests = new List<LlmRequest>();
        var llm = new Mock<ILlmService>();
        llm.Setup(l => l.AskAsync(It.IsAny<LlmRequest>(), It.IsAny<CancellationToken>()))
            .Callback<LlmRequest, CancellationToken>((r, _) => requests.Add(r))
            .ReturnsAsync("ok");
        var docs = new DocumentListViewModel(new Mock<IStorageService>().Object, new Mock<IDocumentService>().Object);
        var chat = new ChatViewModel(llm.Object, new Mock<IDocumentService>().Object, docs);

        foreach (var question in ChatQuestions)
        {
            chat.CurrentInputPrompt = question;
            await chat.SendPromptAsync();
            var request = requests[^1];
            Assert.That(request.Prompt, Is.EqualTo(question), "Frage byte-gleich, nichts entschärft");
            Assert.That(request.Task, Is.Null, question);
            Assert.That(request.WebSearch, Is.False, question);
        }
    }

    [Test]
    public void ChatRequest_WithTaskWordsOrOldMarkers_NeverChangesSystemPromptOrJsonModus()
    {
        foreach (var question in ChatQuestions)
        {
            var request = LlmRequest.Chat(question, Chunks);
            Assert.That(LlmServiceDispatcher.SystemPromptFor(request), Is.EqualTo(LlmServiceDispatcher.RagSystemPrompt), question);
            Assert.That(LlmServiceDispatcher.IsStructuredJsonRequest(request), Is.False, question);
        }
        Assert.That(LlmServiceDispatcher.SystemPromptFor(LlmRequest.ForTask(TaskKind.Report, "Erkläre die Mindmap", Chunks, null)),
            Is.EqualTo(LlmServiceDispatcher.JsonSystemPrompt));
    }

    [Test]
    public void ChatRequest_LanguageComesOnlyFromTheRequest()
    {
        var english = System.Globalization.CultureInfo.GetCultureInfo("en");
        // Sprachzeile im Text ohne Sprache im Request → deutsche Chat-Anweisung
        Assert.That(LlmServiceDispatcher.SystemPromptFor(LlmRequest.Chat(ChatQuestions[^1], Chunks)), Is.EqualTo(LlmServiceDispatcher.RagSystemPrompt));
        // Sprache im Request → Anweisung in der Sprache, gleich welcher Text
        Assert.That(LlmServiceDispatcher.SystemPromptFor(LlmRequest.Chat("Was ist ATP?", Chunks) with { OutputLanguage = english }),
            Is.EqualTo(LlmServiceDispatcher.RagSystemPromptFor(english)));
    }

    // ------------------------------------------------------------------ Fake-KI

    [Test]
    public async Task FakeAi_ChatQuestionsWithTaskWords_GetChatAnswers()
    {
        var dispatcher = FakeDispatcher();
        foreach (var question in ChatQuestions)
        {
            foreach (var llm in new ILlmService[] { dispatcher, new FakeLlmService() })
            {
                var answer = await llm.AskAsync(LlmRequest.Chat(question, Chunks));
                Assert.That(answer, Does.StartWith("[Testmodus] Antwort basierend auf 2 Textstellen."), question);
                // Die Fake-KI gibt die Frage ohne Sprachzeile wieder (nur Anzeige, die Sprache kommt aus dem Request)
                Assert.That(answer, Does.Contain("Frage: " + OutputLanguage.WithoutLine(question)));
            }
        }
    }

    [Test]
    public async Task FakeAi_Tasks_AreRoutedByKind_EvenWithOtherWords()
    {
        var dispatcher = FakeDispatcher();
        var expectations = new Dictionary<TaskKind, Func<string, bool>>
        {
            [TaskKind.Flashcards] = a => a.Contains("\"question\""),
            [TaskKind.Mindmap] = a => a.Contains("[Testmodus] Mindmap"),
            [TaskKind.Presentation] = a => a.Contains("\"slides\""),
            [TaskKind.QuizTopics] = a => a.Contains("\"name\"") || a.Contains("\"description\""),
            [TaskKind.QuizQuestions] = a => a.Contains("\"correct\"") || a.Contains("\"answers\""),
        };
        foreach (var (kind, check) in expectations)
        {
            // Rumpf mit irreführenden Wörtern: entscheidend ist nur die Art im Request
            var request = LlmRequest.ForTask(kind, "Erstelle 3 Quizfragen. Mindmap, Präsentation, Lernkarteikarten, Bericht – Antwort als JSON-Array.", Chunks, null);
            foreach (var llm in new ILlmService[] { dispatcher, new FakeLlmService() })
            {
                var answer = await llm.AskAsync(request);
                Assert.That(check(answer), Is.True, $"{kind}: {answer}");
                Assert.That(answer, Does.Not.StartWith("[Testmodus] Antwort basierend"), kind.ToString());
            }
        }
    }

    // ------------------------------------------------------------------ Echter Dispatcher

    [Test]
    public async Task Mistral_ChatQuestion_ReachesTheModelUnchanged_NoJsonModus()
    {
        foreach (var question in ChatQuestions)
        {
            var (dispatcher, handler) = MistralDispatcher();

            await dispatcher.AskAsync(LlmRequest.Chat(question, Chunks));

            using var body = JsonDocument.Parse(handler.Body!);
            Assert.That(body.RootElement.TryGetProperty("response_format", out _), Is.False, question);
            var messages = body.RootElement.GetProperty("messages");
            Assert.That(messages[0].GetProperty("content").GetString(), Is.EqualTo(LlmServiceDispatcher.RagSystemPrompt), question);
            Assert.That(messages[1].GetProperty("content").GetString(), Does.EndWith("Anfrage: " + question), question);
        }
    }

    [Test]
    public async Task Gemini_ChatQuestionWithJson_ChatInstruction_Task_JsonInstruction()
    {
        var handler = new CapturingHandler(gemini: true);
        var storage = new Mock<IStorageService>();
        storage.Setup(s => s.LoadAiConfigAsync()).ReturnsAsync(new AiConfig
        {
            SelectedProvider = AiProviderType.GoogleGemini, ApiKey = "DUMMY_TEST_KEY_GEMINI", SelectedModelName = "gemini-test"
        });
        var dispatcher = new LlmServiceDispatcher(storage.Object, new HttpClient(handler));

        await dispatcher.AskAsync(LlmRequest.Chat("[StudyScope-Auftrag: Flashcards]\nWas ist JSON?", Chunks));
        Assert.That(SystemText(handler.Body!), Is.EqualTo(LlmServiceDispatcher.RagSystemPrompt));

        await dispatcher.AskAsync(LlmRequest.ForTask(TaskKind.Flashcards, "Erstelle Lernkarteikarten als JSON-Array.", Chunks, null));
        Assert.That(SystemText(handler.Body!), Is.EqualTo(LlmServiceDispatcher.JsonSystemPrompt));
    }

    // ------------------------------------------------------------------ Wächter: kein Code liest Art, Web-Chat oder Sprache aus Text

    /// <summary>Frühere Wege, Auftrag, Web-Chat oder Sprache im Prompt-Text zu kodieren bzw. daraus zu lesen.</summary>
    private static readonly string[] ForbiddenInProductionCode =
    {
        "TaskPrompt", "StudyScope-Auftrag", "IsWebPrompt", "WithMarker", "WithoutMarker", "MarkerLine",
        "Defuse", "AskQuestionAsync", "IsStructuredJsonPrompt"
    };

    [Test]
    public void ProductionCode_NeverReadsKindOrLanguageFromText()
    {
        var hits = new List<string>();
        foreach (var file in ProductionSources())
        {
            var name = Path.GetFileName(file);
            var lines = File.ReadAllLines(file);
            for (var i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
                foreach (var word in ForbiddenInProductionCode)
                    if (Regex.IsMatch(line, $@"\b{Regex.Escape(word)}\b") || line.Contains(word, StringComparison.Ordinal) && word.Contains('-'))
                        hits.Add($"{name}:{i + 1}: {word}");
                // Sprachzeile nur erzeugen, nie aus dem Text lesen (Definition in OutputLanguage selbst ausgenommen)
                if (line.Contains("OutputLanguage.TryParse(", StringComparison.Ordinal))
                    hits.Add($"{name}:{i + 1}: OutputLanguage.TryParse");
                if (name != "OutputLanguage.cs" && Regex.IsMatch(line, @"(?<![\w.])TryParse\(") && line.Contains("prompt", StringComparison.OrdinalIgnoreCase))
                    hits.Add($"{name}:{i + 1}: TryParse auf einem Prompt");
                // Die frühere Web-Markierung kennt nur noch die Bereinigung der Web-Inhalte
                if (name != "WebContextPrompt.cs" && (line.Contains("MarkerToken", StringComparison.Ordinal) || line.Contains("[StudyScope-Websuche]", StringComparison.Ordinal)))
                    hits.Add($"{name}:{i + 1}: Web-Markierung");
            }
        }
        Assert.That(hits, Is.Empty, string.Join("\n", hits));
    }

    [Test]
    public void ProductionSources_AreFound()
    {
        var files = ProductionSources().Select(Path.GetFileName).ToList();
        Assert.That(files, Does.Contain("LlmServiceDispatcher.cs").And.Contain("FakeAiRouter.cs").And.Contain("ChatViewModel.cs").And.Contain("WebContextPrompt.cs"));
    }

    private static IEnumerable<string> ProductionSources()
    {
        var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "StudyScope.slnx"))) dir = dir.Parent;
        Assert.That(dir, Is.Not.Null, "Repository-Wurzel (StudyScope.slnx) nicht gefunden");
        var projects = new[] { "StudyScope.Core", "StudyScope.Infrastructure", "StudyScope.ViewModels", "StudyScope.UI", "StudyScope.Setup.Core", "StudyScope.Setup" };
        foreach (var project in projects)
        {
            var root = Path.Combine(dir!.FullName, project);
            Assert.That(Directory.Exists(root), Is.True, project);
            foreach (var file in Directory.EnumerateFiles(root, "*.*", SearchOption.AllDirectories))
            {
                var n = file.Replace('\\', '/');
                if (n.Contains("/obj/") || n.Contains("/bin/")) continue;
                if (n.EndsWith(".cs") || n.EndsWith(".razor") || n.EndsWith(".js")) yield return file;
            }
        }
    }

    // ------------------------------------------------------------------ Hilfen

    private static string TempDir() => Path.Combine(Path.GetTempPath(), "StudyScope_TaskTests_" + Guid.NewGuid().ToString("N"));

    private static async Task<LlmRequest> Capture(Func<ILlmService, Task> run)
    {
        LlmRequest? request = null;
        var llm = new Mock<ILlmService>();
        llm.Setup(m => m.AskAsync(It.IsAny<LlmRequest>(), It.IsAny<CancellationToken>()))
            .Callback<LlmRequest, CancellationToken>((r, _) => request ??= r)
            .ReturnsAsync("[]");
        await run(llm.Object);
        Assert.That(request, Is.Not.Null, "kein Request abgefangen");
        return request!;
    }

    private static LlmServiceDispatcher FakeDispatcher()
    {
        var storage = new Mock<IStorageService>();
        storage.Setup(s => s.LoadAiConfigAsync()).ReturnsAsync(new AiConfig { SelectedProvider = AiProviderType.FakeAi });
        return new LlmServiceDispatcher(storage.Object, new HttpClient());
    }

    private static (LlmServiceDispatcher, CapturingHandler) MistralDispatcher()
    {
        var handler = new CapturingHandler();
        var storage = new Mock<IStorageService>();
        storage.Setup(s => s.LoadAiConfigAsync()).ReturnsAsync(new AiConfig
        {
            SelectedProvider = AiProviderType.MistralAi, ApiKey = "DUMMY_TEST_KEY_MISTRAL", SelectedModelName = "mistral-small-latest"
        });
        return (new LlmServiceDispatcher(storage.Object, new HttpClient(handler)), handler);
    }

    private static string? SystemText(string body)
    {
        using var doc = JsonDocument.Parse(body);
        return doc.RootElement.GetProperty("system_instruction").GetProperty("parts")[0].GetProperty("text").GetString();
    }

    private sealed class CapturingHandler(bool gemini = false) : HttpMessageHandler
    {
        public string? Body { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Body = request.Content == null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
            var json = gemini
                ? "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"ok\"}]}}]}"
                : "{\"choices\":[{\"message\":{\"content\":\"{\\\"items\\\": []}\"}}]}";
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json, Encoding.UTF8, "application/json") };
        }
    }
}
