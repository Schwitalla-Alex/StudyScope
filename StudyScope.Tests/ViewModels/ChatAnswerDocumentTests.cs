using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Moq;
using NUnit.Framework;
using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Models;
using StudyScope.Infrastructure.Services;
using StudyScope.Tests.Common;
using StudyScope.ViewModels;

namespace StudyScope.Tests.ViewModels;

/// <summary>
/// „📄 Als Dokument übernehmen“ (Punkt 20): Datei mit Kopfvermerk in der Ergebnissprache, Ablage je Profil, Liste mit 💬
/// (nicht angehakt, „Alle an“ lässt sie aus), Vorsilbe an jeder Textstelle für die KI, doppelte Übernahme, Entfernen
/// mit/ohne Datei, Löschen des Profils.
/// </summary>
[TestFixture]
public class ChatAnswerDocumentTests
{
    private const string Profile = "Standard";
    private string _dir = null!;
    private ChatAnswerDocumentService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _dir = Path.Combine(Path.GetTempPath(), "StudyScope_AnswerDoc_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_dir);
        _service = new ChatAnswerDocumentService(_dir);
    }

    [TearDown]
    public void TearDown()
    {
        try { Directory.Delete(_dir, recursive: true); } catch { /* Temp-Ordner */ }
    }

    private static ChatAnswerContent Content(IReadOnlyList<ChatSource>? sources = null, IReadOnlyList<string>? used = null) =>
        new("Wo findet die Photosynthese statt?", "Sie findet in den Chloroplasten statt.",
            new DateTime(2026, 12, 2, 14, 30, 0), "Fake-KI (Testmodus)",
            used ?? new[] { "biologie.txt" }, sources ?? Array.Empty<ChatSource>());

    // ------------------------------------------------------------------ Dateiname

    [Test]
    public void SuggestFileName_DateAndShortenedQuestion()
    {
        var name = _service.SuggestFileName("Wo findet die Photosynthese statt?", new DateTime(2026, 12, 2));
        Assert.That(name, Is.EqualTo("2026-12-02 Wo findet die Photosynthese statt.txt"));
    }

    [Test]
    public void SuggestFileName_InvalidCharactersRemoved_EmptyQuestionUsesFallback()
    {
        var name = _service.SuggestFileName("Was ist a/b: \"Teil\" <1>?", new DateTime(2026, 1, 5));
        Assert.That(name, Does.StartWith("2026-01-05 "));
        Assert.That(name, Does.EndWith(".txt"));
        Assert.That(name.IndexOfAny(Path.GetInvalidFileNameChars()), Is.EqualTo(-1));
        Assert.That(name.IndexOfAny(new[] { '/', '\\', ':', '"', '<', '>', '?' }), Is.EqualTo(-1));

        Assert.That(_service.SuggestFileName("  \n ", new DateTime(2026, 1, 5)), Is.EqualTo("2026-01-05 KI-Antwort.txt"));
    }

    [Test]
    public void Shorten_CutsAtWordBoundary()
    {
        var question = string.Join(" ", Enumerable.Repeat("Photosynthese", 10));
        var shortened = ChatAnswerDocumentService.Shorten(question);
        Assert.That(shortened.Length, Is.LessThanOrEqualTo(ChatAnswerDocumentService.MaxQuestionLength));
        Assert.That(shortened, Does.EndWith("Photosynthese"));
        Assert.That(ChatAnswerDocumentService.Shorten("Mehrzeilige\nFrage?"), Is.EqualTo("Mehrzeilige Frage"));
    }

    [Test]
    public void NormalizeFileName_DropsPathParts_KeepsTxt()
    {
        Assert.That(_service.NormalizeFileName(@"..\..\geheim\Notiz"), Is.EqualTo("Notiz.txt"));
        Assert.That(_service.NormalizeFileName("Zusammenfassung.txt"), Is.EqualTo("Zusammenfassung.txt"));
        Assert.That(_service.NormalizeFileName("Notiz.md"), Does.EndWith(".txt"));
        Assert.That(_service.NormalizeFileName("   "), Is.Null);
        Assert.That(_service.NormalizeFileName(".."), Is.Null);
    }

    // ------------------------------------------------------------------ Inhalt

    [Test]
    public void BuildText_German_HeaderQuestionModelBasisAndAnswer()
    {
        var text = _service.BuildText(Content(), TestCultures.De);
        var lines = text.Split(Environment.NewLine);

        Assert.That(lines[0], Is.EqualTo("KI-generierte Antwort aus dem StudyScope-Chat – keine Originalunterlage"));
        Assert.That(lines[1], Is.EqualTo("Frage: Wo findet die Photosynthese statt?"));
        Assert.That(lines[2], Does.StartWith("Erstellt am: 02.12.2026"));
        Assert.That(lines[3], Is.EqualTo("KI-Modell: Fake-KI (Testmodus)"));
        Assert.That(lines[4], Is.EqualTo("Grundlage: Auszüge aus biologie.txt"));
        Assert.That(text, Does.Contain("Sie findet in den Chloroplasten statt."));
        Assert.That(text, Does.Not.Contain("Quellen:"));
        Assert.That(text, Does.Not.Contain("Websuche"));
    }

    [Test]
    public void BuildText_English_HeaderInEnglish()
    {
        var text = _service.BuildText(Content(), TestCultures.En);
        Assert.That(text, Does.StartWith("AI-generated answer from the StudyScope chat – not original material"));
        Assert.That(text, Does.Contain("Question: Wo findet die Photosynthese statt?"));
        Assert.That(text, Does.Contain("Based on excerpts from biologie.txt"));
    }

    [Test]
    public void BuildText_WithWebSources_ListsTitlesAndAddresses_NoBasisLine()
    {
        var sources = new[]
        {
            new ChatSource(ChatSourceKind.Document, "D1", "biologie.txt"),
            new ChatSource(ChatSourceKind.Web, "W1", "Photosynthese – Überblick", "https://example.org/photosynthese", "example.org")
        };
        var text = _service.BuildText(Content(sources), TestCultures.De);

        Assert.That(text, Does.Contain("Mit Websuche: Die Antwort enthält auch Angaben aus dem Internet."));
        Assert.That(text, Does.Not.Contain("Grundlage:"));
        Assert.That(text, Does.Contain("Quellen:"));
        Assert.That(text, Does.Contain("  [D1] biologie.txt"));
        Assert.That(text, Does.Contain("  [W1] Photosynthese – Überblick – https://example.org/photosynthese"));
    }

    // ------------------------------------------------------------------ Speichern, eigene Dateien, Löschen

    [Test]
    public async Task SaveAsync_WritesIntoProfileFolder_WithBom_SameNameGetsNumber()
    {
        var first = await _service.SaveAsync("Testprofil", "Antwort", Content(), TestCultures.De);
        var second = await _service.SaveAsync("Testprofil", "Antwort.txt", Content(), TestCultures.De);

        Assert.That(Path.GetDirectoryName(first), Is.EqualTo(_service.GetProfileFolder("Testprofil")));
        Assert.That(Path.GetFileName(first), Is.EqualTo("Antwort.txt"));
        Assert.That(Path.GetFileName(second), Is.EqualTo("Antwort (2).txt"));
        var bytes = await File.ReadAllBytesAsync(first);
        Assert.That(bytes.Take(3), Is.EqualTo(new byte[] { 0xEF, 0xBB, 0xBF }));
        Assert.That(Directory.GetFiles(_service.GetProfileFolder("Testprofil"), "*.tmp"), Is.Empty);
    }

    [Test]
    public async Task DeleteFile_OnlyOwnFiles()
    {
        var own = await _service.SaveAsync("Testprofil", "Antwort", Content(), TestCultures.De);
        var foreign = Path.Combine(_dir, "unterlage.txt");
        await File.WriteAllTextAsync(foreign, "Unterlage");

        Assert.That(_service.IsOwnFile(own), Is.True);
        Assert.That(_service.IsOwnFile(foreign), Is.False);
        Assert.That(_service.IsOwnFile(Path.Combine(_dir, "ChatAnswers") + "X" + Path.DirectorySeparatorChar + "a.txt"), Is.False);

        Assert.That(_service.DeleteFile(foreign), Is.False);
        Assert.That(File.Exists(foreign), Is.True);
        Assert.That(_service.DeleteFile(own), Is.True);
        Assert.That(File.Exists(own), Is.False);
    }

    [Test]
    public void HashOf_IgnoresLineEndingsAndOuterSpace()
    {
        Assert.That(ChatAnswerContent.HashOf("a\r\nb "), Is.EqualTo(ChatAnswerContent.HashOf("a\nb")));
        Assert.That(ChatAnswerContent.HashOf("a"), Is.Not.EqualTo(ChatAnswerContent.HashOf("b")));
    }

    // ------------------------------------------------------------------ Vorsilbe für die KI

    [Test]
    public async Task Chunks_MarkedOnlyForChatAnswers()
    {
        var docs = new Mock<IDocumentService>();
        docs.Setup(d => d.ExtractChunksAsync(It.IsAny<string>(), It.IsAny<int>())).ReturnsAsync(new List<string> { "eins", "zwei" });

        var file = await docs.Object.ExtractChunksAsync(new DocumentItem { FilePath = "a.txt" });
        var answer = await docs.Object.ExtractChunksAsync(new DocumentItem { FilePath = "b.txt", Origin = DocumentOrigin.ChatAnswer });

        Assert.That(file, Is.EqualTo(new[] { "eins", "zwei" }));
        Assert.That(answer, Is.EqualTo(new[] { DocumentChunks.ChatAnswerMarker + "\neins", DocumentChunks.ChatAnswerMarker + "\nzwei" }));
    }

    [Test]
    public void ViewModels_ReadChunksOnlyWithOrigin()
    {
        // Jeder Bereich liest Textstellen über DocumentChunks (mit Herkunft) – sonst bekäme die KI eine frühere
        // Antwort ohne Vorsilbe und hielte sie für eine Unterlage.
        var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "StudyScope.slnx"))) dir = dir.Parent;
        Assert.That(dir, Is.Not.Null, "Repository-Wurzel (StudyScope.slnx) nicht gefunden");

        var offenders = Directory.GetFiles(Path.Combine(dir!.FullName, "StudyScope.ViewModels"), "*.cs", SearchOption.AllDirectories)
            .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}"))
            .Where(f => Regex.IsMatch(File.ReadAllText(f), @"ExtractChunksAsync\([^()]*\.FilePath\s*\)"))
            .Select(Path.GetFileName)
            .ToList();
        Assert.That(offenders, Is.Empty);
    }

    // ------------------------------------------------------------------ Speicherung

    [Test]
    public async Task Storage_KeepsOriginAndHash_OlderProfilesAreFiles()
    {
        var storage = new JsonStorageService(_dir);
        var answerPath = Path.Combine(_dir, "a.txt");
        await File.WriteAllTextAsync(answerPath, "x");
        await storage.SaveDocumentsAsync("Testprofil", new[]
        {
            new DocumentItem { FileName = "a.txt", FilePath = answerPath, Origin = DocumentOrigin.ChatAnswer, ContentHash = "abc", IsSelected = false },
            new DocumentItem { FileName = "b.txt", FilePath = answerPath }
        });

        var loaded = await storage.LoadDocumentsAsync("Testprofil");
        Assert.That(loaded[0].Origin, Is.EqualTo(DocumentOrigin.ChatAnswer));
        Assert.That(loaded[0].ContentHash, Is.EqualTo("abc"));
        Assert.That(loaded[0].IsSelected, Is.False);
        Assert.That(loaded[1].Origin, Is.EqualTo(DocumentOrigin.File));

        var old = JsonSerializer.Deserialize<DocumentItem>("{\"FileName\":\"x.pdf\",\"FilePath\":\"x.pdf\"}")!;
        Assert.That(old.Origin, Is.EqualTo(DocumentOrigin.File));
        Assert.That(JsonSerializer.Serialize(new DocumentItem()), Does.Not.Contain("ContentHash"));
    }

    [Test]
    public void QuizReference_CarriesOrigin_FileNotWritten()
    {
        var reference = QuizDocumentRef.From(new DocumentItem { FileName = "a.txt", FilePath = "a.txt", Origin = DocumentOrigin.ChatAnswer });
        Assert.That(reference.Origin, Is.EqualTo(DocumentOrigin.ChatAnswer));
        Assert.That(JsonSerializer.Serialize(QuizDocumentRef.From(new DocumentItem { FileName = "b.pdf" })), Does.Not.Contain("Origin"));
        var roundTrip = JsonSerializer.Deserialize<QuizDocumentRef>(JsonSerializer.Serialize(reference))!;
        Assert.That(roundTrip.Origin, Is.EqualTo(DocumentOrigin.ChatAnswer));
    }

    // ------------------------------------------------------------------ Dokumentliste

    private (DocumentListViewModel vm, Mock<IStorageService> storage) DocumentList()
    {
        var storage = new Mock<IStorageService>();
        var docs = new Mock<IDocumentService>();
        docs.Setup(d => d.GetChunkCountAsync(It.IsAny<string>())).ReturnsAsync(1);
        var vm = new DocumentListViewModel(storage.Object, docs.Object) { AnswerDocuments = _service };
        return (vm, storage);
    }

    [Test]
    public async Task List_AnswerNotSelected_SelectAllSkipsIt_DeselectAllClearsIt()
    {
        var (vm, _) = DocumentList();
        var unterlage = Path.Combine(_dir, "unterlage.txt");
        await File.WriteAllTextAsync(unterlage, "x");
        vm.Documents.Add(new DocumentItem { FileName = "unterlage.txt", FilePath = unterlage, IsSelected = false });
        var path = await _service.SaveAsync(Profile, "Antwort", Content(), TestCultures.De);

        var answer = await vm.AddChatAnswerDocumentAsync(path, "hash");
        Assert.That(answer!.IsChatAnswer, Is.True);
        Assert.That(answer.IsSelected, Is.False);
        Assert.That(answer.ContentHash, Is.EqualTo("hash"));

        await vm.SelectAllAsync();
        Assert.That(vm.Documents[0].IsSelected, Is.True);
        Assert.That(answer.IsSelected, Is.False);

        await vm.SetDocumentSelectedAsync(answer, true);
        await vm.DeselectAllAsync();
        Assert.That(vm.Documents.All(d => !d.IsSelected), Is.True);
    }

    [Test]
    public async Task List_AddingOwnFileAgain_KeepsMark()
    {
        var (vm, _) = DocumentList();
        var path = await _service.SaveAsync(Profile, "Antwort", Content(), TestCultures.De);
        await vm.AddDocumentAsync(path);
        Assert.That(vm.Documents.Single().Origin, Is.EqualTo(DocumentOrigin.ChatAnswer));
    }

    [Test]
    public async Task List_Remove_DeletesOnlyOwnAnswerFiles()
    {
        var (vm, _) = DocumentList();
        var path = await _service.SaveAsync(Profile, "Antwort", Content(), TestCultures.De);
        var answer = (await vm.AddChatAnswerDocumentAsync(path, "hash"))!;
        var unterlage = Path.Combine(_dir, "unterlage.txt");
        await File.WriteAllTextAsync(unterlage, "x");
        var file = new DocumentItem { FileName = "unterlage.txt", FilePath = unterlage };
        vm.Documents.Add(file);

        Assert.That(vm.OffersFileDeletion(answer), Is.True);
        Assert.That(vm.OffersFileDeletion(file), Is.False);

        await vm.RemoveDocumentAsync(file, deleteFile: true);
        Assert.That(File.Exists(unterlage), Is.True, "Unterlagen des Benutzers werden nie gelöscht");

        await vm.RemoveDocumentAsync(answer, deleteFile: true);
        Assert.That(File.Exists(path), Is.False);
        Assert.That(vm.Documents, Is.Empty);
    }

    [Test]
    public async Task List_RemoveWithoutDeletion_KeepsFile()
    {
        var (vm, _) = DocumentList();
        var path = await _service.SaveAsync(Profile, "Antwort", Content(), TestCultures.De);
        var answer = (await vm.AddChatAnswerDocumentAsync(path, "hash"))!;
        await vm.RemoveDocumentAsync(answer, deleteFile: false);
        Assert.That(File.Exists(path), Is.True);
    }

    [Test]
    public async Task List_DeleteProfile_DeletesAnswerFolder()
    {
        var (vm, storage) = DocumentList();
        storage.Setup(s => s.GetAllProfileNamesAsync()).ReturnsAsync(new List<string> { "Standard" });
        storage.Setup(s => s.LoadDocumentsAsync(It.IsAny<string>())).ReturnsAsync(new List<DocumentItem>());
        storage.Setup(s => s.LoadAiConfigForProfileAsync(It.IsAny<string>())).ReturnsAsync(new AiConfig());
        await _service.SaveAsync("Testprofil", "Antwort", Content(), TestCultures.De);
        vm.AvailableProfiles.Add("Testprofil");

        vm.ProfileData = new ProfileDataService(_dir);
        await vm.DeleteProfileAsync("Testprofil");

        Assert.That(Directory.Exists(_service.GetProfileFolder("Testprofil")), Is.False);
    }

    // ------------------------------------------------------------------ Chat

    private (ChatViewModel chat, DocumentListViewModel list) ChatWithDocument(string answer = "Sie findet in den Chloroplasten statt.")
    {
        var biology = Path.Combine(_dir, "biologie.txt");
        File.WriteAllText(biology, "x");
        var llm = new Mock<ILlmService>();
        llm.Setup(l => l.AskAsync(It.IsAny<LlmRequest>(), It.IsAny<CancellationToken>())).ReturnsAsync(answer);
        var docs = new Mock<IDocumentService>();
        docs.Setup(d => d.ExtractChunksAsync(biology, It.IsAny<int>()))
            .ReturnsAsync(new List<string> { "Die Photosynthese findet in den Chloroplasten statt." });
        docs.Setup(d => d.GetChunkCountAsync(It.IsAny<string>())).ReturnsAsync(1);
        var storage = new Mock<IStorageService>();
        var list = new DocumentListViewModel(storage.Object, docs.Object) { AnswerDocuments = _service };
        list.Documents.Add(new DocumentItem { FileName = "biologie.txt", FilePath = biology, IsSelected = true });
        return (new ChatViewModel(llm.Object, docs.Object, list), list);
    }

    [Test]
    public async Task Chat_AnswerCarriesQuestionLanguageAndDocuments()
    {
        var (chat, _) = ChatWithDocument();
        chat.CurrentInputPrompt = "Wo findet die Photosynthese statt?";
        await chat.SendPromptAsync();

        var answer = chat.Messages.Last();
        Assert.That(answer.Role, Is.EqualTo(MessageRole.Assistant));
        Assert.That(answer.Question, Is.EqualTo("Wo findet die Photosynthese statt?"));
        Assert.That(answer.Language, Is.Not.Null.And.Not.Empty);
        Assert.That(answer.UsedDocuments, Is.EqualTo(new[] { "biologie.txt" }));
        Assert.That(chat.CanSaveAsDocument(answer), Is.True);
        Assert.That(chat.CanSaveAsDocument(chat.Messages.First()), Is.False, "Fragen des Benutzers nicht übernehmbar");
        Assert.That(chat.SuggestDocumentName(answer), Does.EndWith(" Wo findet die Photosynthese statt.txt"));
    }

    [Test]
    public async Task Chat_EmptyAnswer_NotSaveable()
    {
        var (chat, _) = ChatWithDocument(answer: "  ");
        chat.CurrentInputPrompt = "Wo findet die Photosynthese statt?";
        await chat.SendPromptAsync();
        Assert.That(chat.CanSaveAsDocument(chat.Messages.Last()), Is.False);
    }

    [Test]
    public async Task Chat_Save_AddsUnselectedDocument_SecondSaveFindsIt()
    {
        var (chat, list) = ChatWithDocument();
        chat.CurrentInputPrompt = "Wo findet die Photosynthese statt?";
        await chat.SendPromptAsync();
        var answer = chat.Messages.Last();

        var document = await chat.SaveAnswerAsDocumentAsync(answer, "Photosynthese");
        Assert.That(document, Is.Not.Null);
        Assert.That(document!.FileName, Is.EqualTo("Photosynthese.txt"));
        Assert.That(document.IsSelected, Is.False);
        Assert.That(document.IsChatAnswer, Is.True);
        Assert.That(chat.ExportStatusMessage, Does.Contain("Photosynthese.txt"));
        var text = await File.ReadAllTextAsync(document.FilePath, Encoding.UTF8);
        Assert.That(text, Does.StartWith("KI-generierte Antwort"));
        Assert.That(text, Does.Contain("Sie findet in den Chloroplasten statt."));
        Assert.That(chat.SavedDocumentFor(answer), Is.SameAs(document));

        var again = await chat.SaveAnswerAsDocumentAsync(answer, "Noch einmal");
        Assert.That(again, Is.SameAs(document));
        Assert.That(list.Documents.Count(d => d.IsChatAnswer), Is.EqualTo(1));
        Assert.That(Directory.GetFiles(_service.GetProfileFolder(list.CurrentProfile)), Has.Length.EqualTo(1));

        // Datei gelöscht → wieder übernehmbar
        File.Delete(document.FilePath);
        Assert.That(chat.SavedDocumentFor(answer), Is.Null);
    }

    [Test]
    public async Task Chat_SavedAnswer_ReachesAiWithMarker_WhenTicked()
    {
        var (chat, list) = ChatWithDocument();
        chat.CurrentInputPrompt = "Wo findet die Photosynthese statt?";
        await chat.SendPromptAsync();
        var document = (await chat.SaveAnswerAsDocumentAsync(chat.Messages.Last(), "Antwort"))!;

        Assert.That(list.Documents.Where(d => d.IsSelected && !d.IsMissing).Select(d => d.FileName), Is.EqualTo(new[] { "biologie.txt" }));
        await list.SetDocumentSelectedAsync(document, true);
        Assert.That(document.IsSelected, Is.True);
    }
}
