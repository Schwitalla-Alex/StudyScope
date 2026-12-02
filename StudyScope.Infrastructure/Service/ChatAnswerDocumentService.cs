using System.Globalization;
using System.Text;
using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Localization;
using StudyScope.Core.Models;
using StudyScope.Infrastructure.Resources;

namespace StudyScope.Infrastructure.Services;

/// <summary>
/// Schreibt übernommene Chat-Antworten als Textdatei nach <c>&lt;Benutzerdaten&gt;/ChatAnswers/&lt;Profil&gt;/</c>.
/// Die Datei beginnt mit einem Kopfvermerk „KI-generiert – keine Originalunterlage“ (Frage, Datum, Modell, Grundlage),
/// danach folgt die Antwort unverändert und am Ende die Quellen. Von Webseiten werden nur Titel und Adresse gespeichert,
/// nie Ausschnitte – die Antwort selbst enthält naturgemäß Angaben aus dem Web (der Benutzer speichert sie ausdrücklich).
/// </summary>
public sealed class ChatAnswerDocumentService : IChatAnswerDocumentService
{
    /// <summary>Unterordner im Benutzerdaten-Ordner.</summary>
    public const string FolderName = "ChatAnswers";

    /// <summary>Endung der Dateien (läuft ohne Änderung durch den Dokumentdienst).</summary>
    public const string Extension = "txt";

    /// <summary>Höchstlänge der gekürzten Frage im Namensvorschlag.</summary>
    public const int MaxQuestionLength = 60;

    private readonly string _rootDirectory;

    /// <param name="userDataDirectory">Benutzerdaten-Ordner (in Tests ein temporärer Ordner).</param>
    public ChatAnswerDocumentService(string userDataDirectory)
    {
        _rootDirectory = Path.GetFullPath(Path.Combine(userDataDirectory, FolderName));
    }

    /// <summary>Ordner der übernommenen Antworten eines Profils.</summary>
    public string GetProfileFolder(string profileName) =>
        Path.Combine(_rootDirectory, JsonStorageService.ToSafeProfileFileName(profileName));

    public string SuggestFileName(string? question, DateTime date)
    {
        var shortened = Shorten(question);
        if (shortened.Length == 0)
            shortened = ExportStrings.ChatAnswer_FallbackName;
        var name = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + " " + shortened;
        return SaveFileRequest.SuggestFileName(name, Extension);
    }

    public string? NormalizeFileName(string? fileName)
    {
        // Pfadteile nie übernehmen: nur der Name zählt
        var name = (fileName ?? string.Empty).Replace('\\', '/');
        name = name[(name.LastIndexOf('/') + 1)..].Trim();
        if (name.Length == 0 || name.All(c => c == '.' || char.IsWhiteSpace(c)))
            return null;
        // Andere Endung (z. B. „.md“) wird Teil des Namens: gelesen werden kann nur .txt
        return SaveFileRequest.SuggestFileName(name, Extension);
    }

    public string BuildText(ChatAnswerContent content, CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(content);
        using var scope = CultureScope.Use(culture);
        var nl = Environment.NewLine;
        var builder = new StringBuilder();

        builder.Append(ExportStrings.ChatAnswer_Header).Append(nl);
        builder.Append(Loc.Format(ExportStrings.ChatAnswer_Question, ("question", OneLine(content.Question)))).Append(nl);
        builder.Append(Loc.Format(ExportStrings.ChatAnswer_Created, ("date", content.CreatedAt.ToString("g", CultureInfo.CurrentCulture)))).Append(nl);
        if (!string.IsNullOrWhiteSpace(content.ModelName))
            builder.Append(Loc.Format(ExportStrings.ChatAnswer_Model, ("model", OneLine(content.ModelName)))).Append(nl);

        var documentSources = content.Sources.Where(s => s.Kind == ChatSourceKind.Document).ToList();
        var webSources = content.Sources.Where(s => s.Kind == ChatSourceKind.Web).ToList();
        if (documentSources.Count == 0 && content.UsedDocuments.Count > 0)
            builder.Append(Loc.Format(ExportStrings.ChatAnswer_Basis, ("files", Loc.List(content.UsedDocuments)))).Append(nl);
        if (webSources.Count > 0)
            builder.Append(ExportStrings.ChatAnswer_WithWeb).Append(nl);

        builder.Append(new string('=', 40)).Append(nl).Append(nl);
        builder.Append(NormalizeLineEndings(content.Answer.Trim(), nl)).Append(nl);

        if (content.Sources.Count > 0)
        {
            builder.Append(nl).Append(ExportStrings.ChatAnswer_Sources).Append(nl);
            foreach (var source in documentSources.Concat(webSources))
            {
                builder.Append(source.Kind == ChatSourceKind.Web
                    ? $"  [{source.Label}] {OneLine(source.Name)} – {source.Url}"
                    : $"  [{source.Label}] {OneLine(source.Name)}").Append(nl);
            }
        }
        return builder.ToString();
    }

    public async Task<string> SaveAsync(string profileName, string fileName, ChatAnswerContent content, CultureInfo culture,
        CancellationToken cancellationToken = default)
    {
        var name = NormalizeFileName(fileName) ?? SuggestFileName(content.Question, content.CreatedAt);
        var folder = GetProfileFolder(profileName);
        Directory.CreateDirectory(folder);

        var path = FreePath(folder, name);
        var text = BuildText(content, culture);
        var temp = path + ".tmp";
        try
        {
            await File.WriteAllTextAsync(temp, text, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true), cancellationToken);
            File.Move(temp, path, overwrite: false);
        }
        finally
        {
            if (File.Exists(temp))
                File.Delete(temp);
        }
        return path;
    }

    public bool IsOwnFile(string? filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath)) return false;
        try
        {
            var full = Path.GetFullPath(filePath);
            var root = Path.TrimEndingDirectorySeparator(_rootDirectory) + Path.DirectorySeparatorChar;
            var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            return full.StartsWith(root, comparison);
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
        {
            return false;
        }
    }

    public bool DeleteFile(string? filePath)
    {
        if (!IsOwnFile(filePath)) return false;
        try
        {
            if (File.Exists(filePath))
                File.Delete(filePath!);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    public void DeleteProfileFolder(string profileName)
    {
        var folder = GetProfileFolder(profileName);
        try
        {
            if (Directory.Exists(folder))
                Directory.Delete(folder, recursive: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Löschen des Profils nie an diesem Ordner scheitern lassen
        }
    }

    /// <summary>Frage für den Dateinamen: eine Zeile, höchstens <see cref="MaxQuestionLength"/> Zeichen an einer Wortgrenze.</summary>
    public static string Shorten(string? question)
    {
        var text = OneLine(question).TrimEnd('?', '!', '.', '…', ':', ';', ',', '？', '！', '。', '؟');
        if (text.Length <= MaxQuestionLength) return text.Trim();
        var cut = text.LastIndexOf(' ', MaxQuestionLength);
        var end = cut >= MaxQuestionLength / 2 ? cut : MaxQuestionLength;
        if (char.IsHighSurrogate(text[end - 1])) end--;
        return text[..end].TrimEnd(' ', ',', ';', ':', '-', '–');
    }

    private static string OneLine(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return string.Empty;
        var builder = new StringBuilder(value.Length);
        var lastWasSpace = false;
        foreach (var c in value.Trim())
        {
            if (char.IsWhiteSpace(c) || char.IsControl(c))
            {
                if (!lastWasSpace) builder.Append(' ');
                lastWasSpace = true;
            }
            else
            {
                builder.Append(c);
                lastWasSpace = false;
            }
        }
        return builder.ToString();
    }

    private static string NormalizeLineEndings(string text, string newLine) =>
        text.Replace("\r\n", "\n").Replace('\r', '\n').Replace("\n", newLine);

    private static string FreePath(string folder, string fileName)
    {
        var path = Path.Combine(folder, fileName);
        if (!File.Exists(path)) return path;
        var stem = Path.GetFileNameWithoutExtension(fileName);
        var extension = Path.GetExtension(fileName);
        for (var i = 2; ; i++)
        {
            path = Path.Combine(folder, $"{stem} ({i}){extension}");
            if (!File.Exists(path)) return path;
        }
    }
}
