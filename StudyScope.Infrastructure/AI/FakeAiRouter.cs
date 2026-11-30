using StudyScope.Core.Common;
using StudyScope.Core.Models;

namespace StudyScope.Infrastructure.AI;

/// <summary>
/// Gemeinsame Weiche der Fake-KI für <see cref="Services.LlmServiceDispatcher"/> und <see cref="FakeLlmService"/>:
/// Die Art der Anfrage kommt nur aus dem <see cref="LlmRequest"/> (Auftrag, Web-Chat, Chat), die Sprache aus
/// <see cref="LlmRequest.OutputLanguage"/> – nie aus dem Text. Eine Chatfrage mit „JSON“, „Mindmap“ oder einer alten
/// Kennzeile bekommt immer eine Chat-Antwort. Die Antworten werten Merkmale des Prompts aus (z. B. „Erstelle 5
/// Quizfragen“, „Format: Podcast-Gespräch“, Spalten).
/// </summary>
public static class FakeAiRouter
{
    public static string Answer(LlmRequest request)
    {
        var prompt = request.Prompt;
        var chunks = request.Chunks;
        var en = FakeLanguage.IsEnglish(request.OutputLanguage);

        return request.Task switch
        {
            TaskKind.Report => FakeReportResponse.Create(prompt, chunks, en),
            TaskKind.DataTable => FakeDataTableResponse.Create(prompt, chunks, en),
            TaskKind.AudioScript => FakeAudioScriptResponse.Create(prompt, chunks, en),
            TaskKind.VideoScript => FakeVideoScriptResponse.Create(prompt, chunks, en),
            TaskKind.Mindmap => FakeMindmapResponse.Create(chunks, en),
            TaskKind.Presentation => FakePresentationResponse.Create(chunks, en),
            TaskKind.QuizTopics => FakeQuizResponse.CreateTopics(chunks, en),
            TaskKind.QuizQuestions => FakeQuizResponse.CreateQuestions(prompt, chunks, en),
            TaskKind.Flashcards => FakeLanguage.Flashcards(prompt, chunks, en),
            // Chat mit Websuche (die Auszüge werden nie als Auftrag gelesen)
            null when request.WebSearch => FakeLanguage.WebChat(prompt, chunks, en),
            _ => FakeLanguage.Chat(prompt, chunks, en)
        };
    }
}
