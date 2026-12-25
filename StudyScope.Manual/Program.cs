using System.Text;
using StudyScope.Manual;

// dotnet run --project StudyScope.Manual -- <repository> <zielordner>       Hilfeseiten bauen (ruft auch der Build auf)
// dotnet run --project StudyScope.Manual -- <repository> --stempel <sprache>  Übersetzung als aktuell kennzeichnen
if (args.Length < 2)
{
    Console.Error.WriteLine("Aufruf: StudyScope.Manual <repository> <zielordner> | <repository> --stempel <sprache>");
    return 2;
}

try
{
    var builder = new ManualBuilder(Path.GetFullPath(args[0]));
    if (args[1] != "--stempel")
    {
        builder.Build(Path.GetFullPath(args[1]));
        return 0;
    }

    var source = builder.Chapters(ManualBuilder.SourceLanguage).ToDictionary(c => c.FileName, ManualBuilder.HashOf);
    foreach (var chapter in builder.Chapters(args[2]))
    {
        var rest = chapter.SourceHash is null ? chapter.Markdown : chapter.Markdown[(chapter.Markdown.IndexOf('\n') + 1)..];
        var file = Path.Combine(args[0], "docs", "handbuch", args[2], chapter.FileName);
        File.WriteAllText(file, $"<!-- quelle: {source[chapter.FileName]} -->\n{rest}", new UTF8Encoding(false));
    }
    return 0;
}
catch (ManualException ex)
{
    // Form „Datei: error CODE: Text“ erkennt MSBuild als Build-Fehler
    Console.Error.WriteLine($"StudyScope.Manual : error SSM001: {ex.Message}");
    return 1;
}
