using System.Globalization;
using StudyScope.Core.Common;

namespace StudyScope.Core.Models;

/// <summary>
/// Eine Anfrage an die KI. Die Art der Anfrage (Auftrag eines Dienstes, Chatfrage, Chat mit Websuche) und die
/// Ergebnissprache reisen als Daten – nie als Kennung im Text. Kein Wort in Frage, Auszügen oder Prompt kann so einen
/// Auftrag, den Web-Modus, den JSON-Modus oder die Systemanweisung auslösen.
/// </summary>
/// <param name="Prompt">Text an die KI (Aufgabe bzw. Frage samt Sprachzeile für die KI).</param>
/// <param name="Chunks">Auszüge aus den Unterlagen (im Web-Chat auch die bereinigten Web-Treffer).</param>
public sealed record LlmRequest(string Prompt, IReadOnlyList<string> Chunks)
{
    /// <summary>Auftrag eines Dienstes; null = Chatfrage.</summary>
    public TaskKind? Task { get; init; }

    /// <summary>
    /// Die Auszüge enthalten Web-Treffer [W…] (bereinigt über <c>WebContextPrompt</c>): im Chat neben Unterlagen [D…],
    /// bei einem Auftrag (z. B. Datentabelle mit Websuche) neben den Auszügen des Dienstes.
    /// </summary>
    public bool WebSearch { get; init; }

    /// <summary>Aufgelöste Ergebnissprache (für Systemanweisung und Fake-KI); null = wie bisher Deutsch.</summary>
    public CultureInfo? OutputLanguage { get; init; }

    /// <summary>Chatfrage (der Text des Benutzers geht unverändert an die KI).</summary>
    public static LlmRequest Chat(string question, IEnumerable<string> chunks) => new(question, chunks.ToList());

    /// <summary>Auftrag eines Dienstes.</summary>
    public static LlmRequest ForTask(TaskKind task, string prompt, IEnumerable<string> chunks, CultureInfo? outputLanguage) =>
        new(prompt, chunks.ToList()) { Task = task, OutputLanguage = outputLanguage };

    /// <summary>Auftrag eines Dienstes mit Web-Treffern in den Auszügen (Websuche je Erzeugung).</summary>
    public static LlmRequest ForTaskWithWeb(TaskKind task, string prompt, IEnumerable<string> chunks, CultureInfo? outputLanguage) =>
        ForTask(task, prompt, chunks, outputLanguage) with { WebSearch = true };
}
