using System.Buffers.Binary;
using System.Text.Json;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Models;
using StudyScope.Infrastructure.Services;

namespace StudyScope.Tests.Services;

/// <summary>
/// Zweite Offline-Stimme für den Podcast (Punkt 13) ohne echtes Piper: Rollen (automatisch nach Geschlecht, gleiches
/// Geschlecht, nur eine Stimme, Wahl je Rolle, entfernte Stimme), Audiodatei mit zwei Modellen bzw. einem Modell mit
/// mehreren Sprechern, Lautstärkefaktor und Tempo, Live-Wiedergabe mit zwei Programmen, Einstellungen.
/// </summary>
[TestFixture]
public class PiperTwoVoicesTests
{
    private const string Thorsten = "de_DE-thorsten-medium";
    private const string Kerstin = "de_DE-kerstin-medium";
    private const string Tetiana = "uk_UA-ukrainian_tts-medium";
    private const string Mykyta = "uk_UA-ukrainian_tts_mykyta-medium";

    private string _root = null!;
    private string _output = null!;

    [SetUp]
    public void SetUp()
    {
        _root = Path.Combine(Path.GetTempPath(), "StudyScopePiperTwo_" + Guid.NewGuid().ToString("N"));
        _output = Path.Combine(_root, "Ausgabe", "podcast.wav");
        Directory.CreateDirectory(_root);
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_root))
            Directory.Delete(_root, recursive: true);
    }

    private static IReadOnlyList<PiperLanguageVoice> Installed(string language, params string[] keys) =>
        PiperCatalog.VoicesFor(language).Where(v => keys.Contains(v.Voice.Key)).ToList();

    private static AudioSummary Podcast(string language, params (string Speaker, string Text)[] segments) => new()
    {
        Language = language,
        Format = AudioScriptFormat.Podcast,
        Segments = segments.Select(s => new AudioSegment { Speaker = s.Speaker, Text = s.Text }).ToList()
    };

    private static SpeechContext Context(string language, SpeechSettings? settings = null, bool twoSpeakers = false) =>
        new(settings ?? new SpeechSettings { Provider = SpeechProviderType.Piper }, null, language, twoSpeakers);

    // ---------------- Rollen ----------------

    [Test]
    public void Roles_Podcast_ModeratorFemale_ExpertMale()
    {
        var cast = OfflineVoiceRoles.Resolve(Installed("de", Thorsten, Kerstin), null, "de", twoSpeakers: true)!;

        Assert.That(cast.First.Key, Is.EqualTo(Kerstin), "Moderatorin = weibliche Stimme");
        Assert.That(cast.Second.Key, Is.EqualTo(Thorsten), "Experte = männliche Stimme");
        Assert.That(cast.HasTwoVoices, Is.True);
        Assert.That(cast.ForSlot(1).Key, Is.EqualTo(Thorsten));
    }

    [Test]
    public void Roles_OtherFormats_AlwaysMainVoice()
    {
        var cast = OfflineVoiceRoles.Resolve(Installed("de", Thorsten, Kerstin), null, "de", twoSpeakers: false)!;

        Assert.That(cast.First.Key, Is.EqualTo(Thorsten), "Zusammenfassung, Briefing und Video bleiben bei der Hauptstimme");
        Assert.That(cast.HasTwoVoices, Is.False);
    }

    [Test]
    public void Roles_OnlyOneVoice_BothRolesSpeakWithIt()
    {
        Assert.That(OfflineVoiceRoles.Resolve(Installed("de", Thorsten), null, "de", true)!.HasTwoVoices, Is.False);
        var onlySecond = OfflineVoiceRoles.Resolve(Installed("de", Kerstin), null, "de", true)!;
        Assert.That((onlySecond.First.Key, onlySecond.Second.Key), Is.EqualTo((Kerstin, Kerstin)));
        Assert.That(OfflineVoiceRoles.Resolve(Array.Empty<PiperLanguageVoice>(), null, "de", true), Is.Null);
    }

    [Test]
    public void Roles_SameGender_MainVoiceModerates()
    {
        var cast = OfflineVoiceRoles.Resolve(Installed("ru", "ru_RU-dmitri-medium", "ru_RU-denis-medium"), null, "ru", true)!;

        Assert.That((cast.First.Key, cast.Second.Key), Is.EqualTo(("ru_RU-dmitri-medium", "ru_RU-denis-medium")),
            "Moderatorin = dmitri, Experte = denis");
    }

    [Test]
    public void Roles_ChosenPerRole_FallBackWhenRemoved()
    {
        var settings = new SpeechSettings();
        settings.SetOfflineVoice("de", 0, Thorsten);
        settings.SetOfflineVoice("de", 1, Thorsten);

        var chosen = OfflineVoiceRoles.Resolve(Installed("de", Thorsten, Kerstin), settings, "de-AT", true)!;
        Assert.That((chosen.First.Key, chosen.Second.Key), Is.EqualTo((Thorsten, Thorsten)), "Wahl je Rolle, auch dieselbe Stimme");

        settings.SetOfflineVoice("de", 0, Kerstin);
        settings.SetOfflineVoice("de", 1, string.Empty);
        var removed = OfflineVoiceRoles.Resolve(Installed("de", Thorsten), settings, "de", true)!;
        Assert.That((removed.First.Key, removed.Second.Key), Is.EqualTo((Thorsten, Thorsten)), "entfernte Stimme → still automatisch");

        Assert.That(settings.GetOfflineVoice("en", 0), Is.Empty, "andere Sprache unberührt");
    }

    [Test]
    public void Settings_CloneCopiesOfflineVoices_AndSerializes()
    {
        var settings = new SpeechSettings();
        settings.SetOfflineVoice("ru", 1, "ru_RU-denis-medium");

        var copy = settings.Clone();
        copy.SetOfflineVoice("ru", 1, "ru_RU-dmitri-medium");
        Assert.That(settings.GetOfflineVoice("ru", 1), Is.EqualTo("ru_RU-denis-medium"), "tiefe Kopie");

        var json = JsonSerializer.Serialize(settings);
        var read = JsonSerializer.Deserialize<SpeechSettings>(json)!;
        Assert.That(read.GetOfflineVoice("RU", 1), Is.EqualTo("ru_RU-denis-medium"));
        Assert.That(JsonSerializer.Deserialize<SpeechSettings>("{}")!.GetOfflineVoice("ru", 0), Is.Empty, "ältere Einstellungen");
    }

    // ---------------- Audiodatei ----------------

    private (PiperTextToSpeechService Service, PiperTextToSpeechServiceTests.FakeRunner Runner) CreateFile(params string[] installed)
    {
        var voices = new PiperTextToSpeechServiceTests.FakeVoices(_root) { InstalledKeys = installed.ToHashSet() };
        var runner = new PiperTextToSpeechServiceTests.FakeRunner { SamplesPerCharacter = 2205 };
        return (new PiperTextToSpeechService(voices, runner), runner);
    }

    [Test]
    public async Task File_TwoModels_OneRunEach_ExactStarts_GainPerVoice()
    {
        var (service, runner) = CreateFile(Thorsten, Kerstin);
        var summary = Podcast("de", ("Moderatorin", "Eins."), ("Experte", "Zwei."), ("Moderatorin", "Drei."));

        var result = await service.SynthesizeToFileAsync(summary, Context("de"), _output);

        Assert.That(runner.Runs, Has.Count.EqualTo(2), "ein Programmlauf je Modell");
        Assert.That(runner.Runs[0].Arguments, Does.Contain($"voices/{Kerstin}/{Kerstin}.onnx"), "Moderatorin zuerst");
        Assert.That(runner.Runs[1].Arguments, Does.Contain($"voices/{Thorsten}/{Thorsten}.onnx"));
        Assert.That(Files(runner.Runs[0].Input), Is.EqualTo(new[] { "seg_0000.wav", "seg_0002.wav" }));
        Assert.That(Files(runner.Runs[1].Input), Is.EqualTo(new[] { "seg_0001.wav" }));
        Assert.That(runner.Runs.SelectMany(r => Lines(r.Input)).Any(l => l.Contains("speaker_id")), Is.False);

        // 0,5 s + 0,5 s Pause (Sprecherwechsel) + 0,5 s + 0,5 s + 0,5 s
        Assert.That(result.SegmentStartSeconds, Is.EqualTo(new[] { 0.0, 1.0, 2.0 }).Within(0.011));
        Assert.That(result.CreatedWith, Is.EqualTo($"Piper ({Kerstin}, {Thorsten})"));

        var audio = WavAudio.Decode(await File.ReadAllBytesAsync(_output));
        short SampleAt(double seconds) => BinaryPrimitives.ReadInt16LittleEndian(audio.Samples.AsSpan((int)(seconds * 22050) * 2, 2));
        var gain = PiperCatalog.Voice(Kerstin)!.Gain;
        Assert.That(SampleAt(0.1), Is.EqualTo((short)Math.Round(0.5f * (float)gain * short.MaxValue)).Within(1), "Kerstin mit Lautstärkefaktor");
        Assert.That(SampleAt(1.1), Is.EqualTo((short)Math.Round(0.5 * short.MaxValue)), "Thorsten unverändert");
    }

    [Test]
    public async Task Probe_OfChosenVoice_UsesExactlyThatVoice()
    {
        var (service, runner) = CreateFile(Thorsten, Kerstin);

        var message = await service.TestConnectionAsync(Context("de") with { OfflineVoiceKey = Kerstin });
        Assert.That(message, Does.Contain("Kerstin"));
        Assert.That(runner.Runs.Single().Arguments, Does.Contain($"voices/{Kerstin}/{Kerstin}.onnx"));

        var main = await service.TestConnectionAsync(Context("de"));
        Assert.That(main, Does.Contain("Thorsten"), "ohne Angabe die Hauptstimme");
    }

    [Test]
    public async Task File_Summary_UsesMainVoiceOnly()
    {
        var (service, runner) = CreateFile(Thorsten, Kerstin);
        var summary = new AudioSummary
        {
            Language = "de", Format = AudioScriptFormat.Summary,
            Segments = { new AudioSegment { Speaker = "Sprecherin", Text = "Eins." }, new AudioSegment { Speaker = "Sprecherin", Text = "Zwei." } }
        };

        var result = await service.SynthesizeToFileAsync(summary, Context("de"), _output);

        Assert.That(runner.Runs, Has.Count.EqualTo(1));
        Assert.That(result.CreatedWith, Is.EqualTo($"Piper ({Thorsten})"));
    }

    [Test]
    public async Task File_SharedModel_OneRun_SpeakerPerLine()
    {
        var (service, runner) = CreateFile(Tetiana, Mykyta);
        var summary = Podcast("uk", ("Moderatorin", "Привіт."), ("Experte", "Добрий день."));

        var result = await service.SynthesizeToFileAsync(summary, Context("uk"), _output);

        Assert.That(runner.Runs, Has.Count.EqualTo(1), "ein Modell, ein Programmlauf");
        Assert.That(runner.Runs[0].Arguments, Does.Contain($"voices/{Tetiana}/{Tetiana}.onnx"));
        var speakers = Lines(runner.Runs[0].Input).Select(l => JsonDocument.Parse(l).RootElement.GetProperty("speaker_id").GetInt32());
        Assert.That(speakers, Is.EqualTo(new[] { 2, 1 }), "tetiana 2, mykyta 1");
        Assert.That(result.CreatedWith, Is.EqualTo($"Piper ({Tetiana}, {Mykyta})"));
    }

    [Test]
    public void EngineArguments_PassLengthScaleOfTheVoice()
    {
        var voices = new PiperTextToSpeechServiceTests.FakeVoices(_root);
        var nvcc = PiperTextToSpeechService.EngineArguments(voices, PiperCatalog.Voice("no_NO-nvcc_kon-medium")!);
        Assert.That(string.Join(' ', nvcc), Does.Contain("--length_scale 1.3"));
        Assert.That(string.Join(' ', nvcc), Does.Contain("-m voices/no_NO-nvcc-medium/no_NO-nvcc-medium.onnx"));
        Assert.That(PiperTextToSpeechService.EngineArguments(voices, PiperCatalog.Voice(Thorsten)!), Does.Not.Contain("--length_scale"),
            "Stimmen mit Tempo 1 unverändert");
    }

    [Test]
    public void JsonLine_WithSpeaker()
    {
        using var json = JsonDocument.Parse(PiperTextToSpeechService.JsonLine("Ä", "work/x/a.wav", 3));
        Assert.That(json.RootElement.EnumerateObject().Select(p => p.Name), Is.EqualTo(new[] { "text", "output_file", "speaker_id" }));
        Assert.That(json.RootElement.GetProperty("speaker_id").GetInt32(), Is.EqualTo(3));
        Assert.That(PiperTextToSpeechService.JsonLine("Ä", "a.wav"), Is.EqualTo("{\"text\":\"\\u00C4\",\"output_file\":\"a.wav\"}"));
    }

    [Test]
    public void Gain_ScalesFloatAndPcm_WithClipping()
    {
        var floats = PiperTextToSpeechServiceTests.FloatWav(4, 0.5f);
        var doubled = WavAudio.Decode(floats, gain: 3.0);
        Assert.That(BinaryPrimitives.ReadInt16LittleEndian(doubled.Samples.AsSpan(0, 2)), Is.EqualTo(short.MaxValue), "Spitzen begrenzt");

        var pcm = new PcmAudio(new byte[] { 0x00, 0x10, 0x00, 0xF0 }, 22050, 1, 16); // 4096, -4096
        var louder = WavAudio.Amplify(pcm, 2.0);
        Assert.That(BinaryPrimitives.ReadInt16LittleEndian(louder.Samples.AsSpan(0, 2)), Is.EqualTo(8192));
        Assert.That(BinaryPrimitives.ReadInt16LittleEndian(louder.Samples.AsSpan(2, 2)), Is.EqualTo(-8192));
        Assert.That(WavAudio.Amplify(pcm, 1.0), Is.SameAs(pcm));
    }

    // ---------------- Live ----------------

    private (PiperTextToSpeechService Service, PiperPieceSessionTests.FakeStreaming Runner) CreateLive(params string[] installed)
    {
        var voices = new PiperTextToSpeechServiceTests.FakeVoices(_root) { InstalledKeys = installed.ToHashSet() };
        var runner = new PiperPieceSessionTests.FakeStreaming();
        return (new PiperTextToSpeechService(voices, new PiperTextToSpeechServiceTests.FakeRunner(), runner), runner);
    }

    [Test]
    public async Task Live_TwoModels_SecondProgramStartsWithTheFirstPiece()
    {
        var (service, runner) = CreateLive(Thorsten, Kerstin);
        await using var session = (PiperPieceSession)await service.OpenSessionAsync(Context("de", twoSpeakers: true));

        await session.SynthesizeAsync("Willkommen.", 0.5, 0);
        Assert.That(session.EngineStarts, Is.EqualTo(2), "das Programm des Experten lädt schon während des ersten Stücks");
        Assert.That(runner.AllArguments[0], Does.Contain($"voices/{Kerstin}/{Kerstin}.onnx"));
        Assert.That(runner.AllArguments[1], Does.Contain($"voices/{Thorsten}/{Thorsten}.onnx"));

        await session.SynthesizeAsync("Danke.", 0, 1);
        Assert.That(session.EngineStarts, Is.EqualTo(2), "kein Neustart beim Rollenwechsel");
        Assert.That(runner.Processes[0].Received, Has.Count.EqualTo(1));
        Assert.That(runner.Processes[1].Received, Has.Count.EqualTo(1));

        // Gleicher Text, andere Rolle → eigenes Stück (anderer Zwischenspeicher)
        var a = await session.SynthesizeAsync("Ja.", 0, 0);
        var b = await session.SynthesizeAsync("Ja.", 0, 1);
        Assert.That(a.FilePath, Is.Not.EqualTo(b.FilePath));

        await session.ReleaseEngineAsync();
        Assert.That(runner.Processes.All(p => p.Killed), Is.True, "beide Programme beendet");
    }

    [Test]
    public async Task Live_WithoutTwoSpeakers_OneProgram()
    {
        var (service, runner) = CreateLive(Thorsten, Kerstin);
        await using var session = (PiperPieceSession)await service.OpenSessionAsync(Context("de"));

        await session.SynthesizeAsync("Eins.", 0, 0);
        await session.SynthesizeAsync("Zwei.", 0, 1);

        Assert.That(session.EngineStarts, Is.EqualTo(1));
        Assert.That(runner.AllArguments[0], Does.Contain($"voices/{Thorsten}/{Thorsten}.onnx"));
    }

    [Test]
    public async Task Live_SharedModel_OneProgram_SpeakerPerLine()
    {
        var (service, runner) = CreateLive(Tetiana, Mykyta);
        await using var session = (PiperPieceSession)await service.OpenSessionAsync(Context("uk", twoSpeakers: true));

        await session.SynthesizeAsync("Привіт.", 0.5, 0);
        await session.SynthesizeAsync("Добрий день.", 0, 1);

        Assert.That(session.EngineStarts, Is.EqualTo(1));
        Assert.That(runner.Lines.Select(l => JsonDocument.Parse(l).RootElement.GetProperty("speaker_id").GetInt32()), Is.EqualTo(new[] { 2, 1 }));
    }

    // ---------------- Hilfen ----------------

    private static IEnumerable<string> Lines(string input) => input.Split('\n', StringSplitOptions.RemoveEmptyEntries);

    private static IEnumerable<string> Files(string input) =>
        Lines(input).Select(l => Path.GetFileName(JsonDocument.Parse(l).RootElement.GetProperty("output_file").GetString()!));
}
