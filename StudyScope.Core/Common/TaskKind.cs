namespace StudyScope.Core.Common;

/// <summary>
/// Strukturierter Auftrag eines Dienstes an die KI (alles außer einer Chatfrage). Reist als Daten in
/// <see cref="Models.LlmRequest.Task"/> – nie als Text im Prompt.
/// </summary>
public enum TaskKind
{
    Flashcards,
    Mindmap,
    Presentation,
    QuizTopics,
    QuizQuestions,
    Report,
    DataTable,
    AudioScript,
    VideoScript
}
