using System.Net;
using System.Security.Cryptography;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Models;
using StudyScope.Infrastructure.Services;

namespace StudyScope.Tests.Services;

/// <summary>
/// Offline-Stimme mit dem echten Piper-Programm (nur lokal, nicht in der CI – Download über 120 MB, Entscheidung H):
/// Installation über den echten Download-Weg (lokale Dateien hinter einer HTTP-Attrappe, echte SHA-256 der
/// Katalog-Stimmen), danach Sprechen auf Deutsch und Englisch mit exakten Startzeiten.
/// Voraussetzung: <c>STUDYSCOPE_PIPER_ENGINE_ZIP</c> = Pfad zu <c>piper-engine-…-win-x64.zip</c> (Linux:
/// <c>…-linux-x64.tar.gz</c>, dann mit Probelauf und Rechteprüfung) und
/// <c>STUDYSCOPE_PIPER_VOICES_DIR</c> = Ordner mit den Dateien der Katalog-Stimmen
/// (<c>&lt;Schlüssel&gt;.onnx</c>, <c>.onnx.json</c>, <c>&lt;Schlüssel&gt;.MODEL_CARD</c>); sonst übersprungen.
/// </summary>
[TestFixture]
[Category("Integration")]
[Platform("Win,Linux")]
public class PiperIntegrationTests
{
    private string _root = null!;

    [SetUp]
    public void SetUp()
    {
        _root = Path.Combine(Path.GetTempPath(), "StudyScope Piper Ümlaut " + Guid.NewGuid().ToString("N")[..8]);
        Directory.CreateDirectory(_root);
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_root))
            Directory.Delete(_root, recursive: true);
    }

    private sealed class LocalFiles(Dictionary<string, string> files) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(files.TryGetValue(request.RequestUri!.AbsoluteUri, out var path)
                ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new StreamContent(File.OpenRead(path)) }
                : new HttpResponseMessage(HttpStatusCode.NotFound));
    }

    private async Task<PiperVoiceManager> InstallAsync()
    {
        var zip = Environment.GetEnvironmentVariable("STUDYSCOPE_PIPER_ENGINE_ZIP");
        var voicesDir = Environment.GetEnvironmentVariable("STUDYSCOPE_PIPER_VOICES_DIR");
        if (string.IsNullOrWhiteSpace(zip) || !File.Exists(zip) || string.IsNullOrWhiteSpace(voicesDir) || !Directory.Exists(voicesDir))
            Assert.Ignore("Echtes Piper nicht bereitgestellt (STUDYSCOPE_PIPER_ENGINE_ZIP, STUDYSCOPE_PIPER_VOICES_DIR).");

        var zipBytes = await File.ReadAllBytesAsync(zip!);
        var linux = OperatingSystem.IsLinux();
        Assert.That(zip!.EndsWith(".tar.gz", StringComparison.OrdinalIgnoreCase), Is.EqualTo(linux), "Paket passend zum System angeben");
        var engine = new PiperEngineInfo(PiperCatalog.EngineVersion, linux ? "linux-x64" : "win-x64",
            new PiperFile("https://example.org/" + Path.GetFileName(zip), zipBytes.Length, Convert.ToHexStringLower(SHA256.HashData(zipBytes)), Path.GetFileName(zip!)),
            linux ? "piper_exe" : "piper_exe.exe", linux ? PiperCatalog.LinuxMinimumGlibc : null);
        var files = new Dictionary<string, string> { [engine.Archive.Url] = zip! };
        foreach (var voice in PiperCatalog.Voices)
        {
            // Dateien je Modell (Stimmen eines Modells mit mehreren Sprechern teilen sie)
            files[voice.Model.Url] = Path.Combine(voicesDir!, voice.Model.FileName);
            files[voice.Config.Url] = Path.Combine(voicesDir!, voice.Config.FileName);
            files[voice.ModelCard.Url] = Path.Combine(voicesDir!, voice.ModelFolder + ".MODEL_CARD");
        }

        var manager = new PiperVoiceManager(_root, new HttpClient(new LocalFiles(files)), engine);
        if (!manager.IsRuntimeAvailable)
            Assert.Ignore("Visual-C++-Laufzeit fehlt auf diesem Rechner.");
        await manager.InstallEngineAsync();
        // Nur Stimmen, deren Dateien bereitliegen (ein Ordner mit allen Stimmen ist über 1 GB groß); Tests für Sprachen
        // ohne Stimme werden übersprungen.
        foreach (var voice in PiperCatalog.Voices.Where(v => File.Exists(Path.Combine(voicesDir!, v.Model.FileName))))
        {
            if (!manager.IsVoiceInstalled(voice.Key))
                await manager.InstallVoiceAsync(voice.Key);
        }
        return manager;
    }

    [Test]
    public async Task RealPiper_GermanPodcastAndEnglish_WithExactStarts()
    {
        var manager = await InstallAsync();
        RequireVoice(manager, "de");
        RequireVoice(manager, "en");
        var service = new PiperTextToSpeechService(manager);

        var german = new AudioSummary
        {
            Language = "de",
            Format = AudioScriptFormat.Podcast,
            Segments =
            {
                new AudioSegment { Speaker = "Moderatorin", Text = "Was versteht man unter Photosynthese?" },
                new AudioSegment { Speaker = "Experte", Text = "Grüne Pflanzen wandeln mithilfe von Lichtenergie Kohlenstoffdioxid und Wasser in Traubenzucker und Sauerstoff um." },
                new AudioSegment { Speaker = "Moderatorin", Text = "Und wo geschieht das?" }
            }
        };
        var target = Path.Combine(_root, "Beiträge", "photosynthese.wav");
        var reports = new List<SpeechSynthesisProgress>();

        var result = await service.SynthesizeToFileAsync(german, new SpeechContext(new SpeechSettings(), null, "de"), target,
            new Progress(reports.Add));

        var audio = WavAudio.Decode(await File.ReadAllBytesAsync(target));
        Assert.That(audio.SampleRate, Is.EqualTo(22050));
        Assert.That(audio.BitsPerSample, Is.EqualTo(16));
        Assert.That(result.DurationSeconds, Is.InRange(7.0, 16.0));
        Assert.That(result.SegmentStartSeconds[0], Is.EqualTo(0));
        Assert.That(result.SegmentStartSeconds[1], Is.InRange(1.0, 5.0));
        Assert.That(result.SegmentStartSeconds[2], Is.GreaterThan(result.SegmentStartSeconds[1] + 4));
        Assert.That(reports.Last().Fraction, Is.EqualTo(1));
        Assert.That(Directory.Exists(Path.Combine(_root, "work")), Is.False);

        var message = await service.TestConnectionAsync(new SpeechContext(new SpeechSettings(), null, "en"));
        Assert.That(message, Does.Contain("Joe"));
        TestContext.Out.WriteLine($"de: {result.DurationSeconds} s, Starts {string.Join(", ", result.SegmentStartSeconds)}; {message}");
    }

    /// <summary>
    /// Sprachen der Wellen 1 und 2 (Punkt 11): Jede Stimme spricht über den echten Dienst einen Satz mit 11–18 Wörtern.
    /// Fehlt das espeak-Wörterbuch im Programmpaket, liefert piper_exe still fast nichts (Paket .2: 0,1–0,4 s statt
    /// 4,7–6,4 s mit Paket .3, gemessen 01.12.2026) – daher die Obergrenze 270 Wörter/Min.; die Untergrenze ist 90 Wörter/Min., für Tschechisch 75 (<see cref="MinWordsPerMinute"/>).
    /// Die WAV-Dateien bleiben unter
    /// STUDYSCOPE_PIPER_SAMPLES_DIR zum Anhören, falls gesetzt.
    /// </summary>
    [TestCase("fr", "La photosynthèse transforme l’énergie lumineuse en énergie chimique dans les chloroplastes des plantes vertes.")]
    [TestCase("es", "La fotosíntesis transforma la energía de la luz en energía química dentro de los cloroplastos de las plantas.")]
    [TestCase("it", "La fotosintesi trasforma l’energia luminosa in energia chimica nei cloroplasti delle piante verdi.")]
    [TestCase("pt", "A fotossíntese transforma a energia luminosa em energia química nos cloroplastos das plantas verdes.")]
    [TestCase("nl", "Fotosynthese zet lichtenergie om in chemische energie in de bladgroenkorrels van groene planten.")]
    [TestCase("pl", "Fotosynteza przekształca energię świetlną w energię chemiczną w chloroplastach zielonych roślin.")]
    // Welle 2 (Messung 01.12.2026, Paket .3, kürzere Sätze: 4,2–7,2 s für 7–13 Wörter); uk mit Text-Phonemen und Sprecher-ID
    [TestCase("sv", "Fotosyntesen omvandlar ljusenergi till kemisk energi i kloroplasterna hos gröna växter och alger.")]
    [TestCase("nb", "Fotosyntesen omdanner lysenergi til kjemisk energi i kloroplastene hos grønne planter og alger.")]
    [TestCase("fi", "Yhteyttäminen muuttaa valon energian kemialliseksi energiaksi vihreiden kasvien lehdissä ja levissä, kun aurinko paistaa.")]
    [TestCase("cs", "Fotosyntéza přeměňuje světelnou energii na chemickou energii v chloroplastech zelených rostlin a řas.")]
    [TestCase("sk", "Fotosyntéza premieňa svetelnú energiu na chemickú energiu v chloroplastoch zelených rastlín a rias.")]
    [TestCase("hu", "A fotoszintézis a fényenergiát kémiai energiává alakítja a zöld növények és algák kloroplasztiszaiban.")]
    [TestCase("ro", "Fotosinteza transformă energia luminoasă în energie chimică în cloroplastele plantelor verzi și ale algelor.")]
    [TestCase("el", "Η φωτοσύνθεση μετατρέπει τη φωτεινή ενέργεια σε χημική ενέργεια στους χλωροπλάστες των πράσινων φυτών.")]
    [TestCase("bg", "Фотосинтезата превръща светлинната енергия в химична енергия в хлоропластите на зелените растения и водораслите.")]
    [TestCase("sl", "Fotosinteza pretvarja svetlobno energijo v kemično energijo v kloroplastih zelenih rastlin in alg.")]
    [TestCase("uk", "Фотосинтез перетворює світлову енергію на хімічну енергію в хлоропластах зелених рослин і водоростей.")]
    [TestCase("ru", "Фотосинтез преобразует световую энергию в химическую энергию в хлоропластах зелёных растений и водорослей.")]
    // Welle 3: clartts braucht vokalisierten Text (Audio-/Video-Skripte auf Arabisch werden vokalisiert erzeugt)
    [TestCase("ar", "يُحَوِّلُ التَّمْثِيلُ الضَّوْئِيُّ طَاقَةَ الضَّوْءِ إِلَى طَاقَةٍ كِيمْيَائِيَّةٍ فِي الْبَلَاسْتِيدَاتِ الْخَضْرَاءِ لِلنَّبَاتَاتِ.")]
    public async Task RealPiper_FurtherLanguages_SpeakPlausibly(string language, string sentence)
    {
        var manager = await InstallAsync();
        RequireVoice(manager, language);
        var service = new PiperTextToSpeechService(manager);
        var summary = new AudioSummary
        {
            Language = language,
            Format = AudioScriptFormat.Summary,
            Segments = { new AudioSegment { Speaker = "Sprecherin", Text = sentence } }
        };
        var target = Path.Combine(_root, "Beiträge", language + ".wav");

        var result = await service.SynthesizeToFileAsync(summary, new SpeechContext(new SpeechSettings(), null, language), target, null);

        var audio = WavAudio.Decode(await File.ReadAllBytesAsync(target));
        var words = sentence.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
        Assert.That(audio.SampleRate, Is.EqualTo(22050));
        Assert.That(result.DurationSeconds, Is.InRange(words * 60.0 / 270, words * 60.0 / MinWordsPerMinute(language)), $"{language}: {result.DurationSeconds} s");
        TestContext.Out.WriteLine($"{language}: {result.DurationSeconds} s für {words} Wörter ({PiperCatalog.VoicesFor(language)[0].Voice.Key})");
        if (Environment.GetEnvironmentVariable("STUDYSCOPE_PIPER_SAMPLES_DIR") is { Length: > 0 } samples)
        {
            Directory.CreateDirectory(samples);
            File.Copy(target, Path.Combine(samples, language + ".wav"), overwrite: true);
        }
    }

    /// <summary>
    /// Untergrenze des Sprechtempos: 90 Wörter/Min.; Tschechisch 75, weil die Sätze lange Wörter haben (Jirka: 13 Wörter in
    /// 9,0 s ≈ 87 Wörter/Min. bei normalen 3,9 Silben/s, gemessen 01.12.2026).
    /// </summary>
    private static double MinWordsPerMinute(string language) => language == "cs" ? 75 : 90;

    /// <summary>
    /// Vorlesen ohne Datei (Punkt 12-1) mit echtem Piper: ein Prozess für alle Stücke, Sonderzeichen (Anführungszeichen,
    /// Backslash, Zeilenumbruch, Emoji, arabische und chinesische Zeichen) in einer JSON-Zeile, Neustart nach einem von
    /// außen beendeten Programm, zwei Sitzungen gleichzeitig (z. B. Vorlesen und „Audiodatei erzeugen“). Die Zeiten je
    /// Stück stehen in der Testausgabe.
    /// </summary>
    [Test]
    public async Task RealPiper_LiveSession_SpecialCharacters_RestartAndParallel()
    {
        var manager = await InstallAsync();
        RequireVoice(manager, "de");
        var service = new PiperTextToSpeechService(manager);
        var context = new SpeechContext(new SpeechSettings { Provider = SpeechProviderType.Piper }, null, "de");
        string[] texts =
        {
            "Er sagte: \"Hallo\" und öffnete C:\\Daten\\neu.",
            "Erste Zeile\nzweite Zeile 😀 mit Emoji.",
            "Gemischt: مرحبا und 你好 im deutschen Satz.",
        };

        var session = (PiperPieceSession)await service.OpenSessionAsync(context);
        await using (session)
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            foreach (var text in texts)
            {
                var started = watch.Elapsed;
                var piece = await session.SynthesizeAsync(text, 0.35);
                var audio = WavAudio.Decode(await File.ReadAllBytesAsync(piece.FilePath));
                TestContext.Out.WriteLine($"{(watch.Elapsed - started).TotalSeconds:0.00} s Erzeugung, {piece.DurationSeconds:0.00} s Ton: {text.Replace('\n', ' ')}");
                Assert.That(audio.BitsPerSample, Is.EqualTo(16));
                Assert.That(piece.DurationSeconds, Is.GreaterThan(1.0), text);
            }
            Assert.That(session.EngineStarts, Is.EqualTo(1));

            // Programm von außen beenden: das nächste Stück startet es neu
            foreach (var process in System.Diagnostics.Process.GetProcessesByName("piper_exe"))
            {
                try
                {
                    if (process.MainModule?.FileName?.StartsWith(_root, StringComparison.OrdinalIgnoreCase) == true)
                        process.Kill();
                }
                catch (System.ComponentModel.Win32Exception) { /* fremder Prozess */ }
            }
            var after = await session.SynthesizeAsync("Nach dem Neustart geht es weiter.", 0);
            Assert.That(File.Exists(after.FilePath), Is.True);
            Assert.That(session.EngineStarts, Is.EqualTo(2));

            // zweite Sitzung gleichzeitig
            await using var second = (PiperPieceSession)await service.OpenSessionAsync(context);
            var both = System.Diagnostics.Stopwatch.StartNew();
            var a = session.SynthesizeAsync("Das Vorlesen läuft im Audio-Reiter weiter, während daneben etwas anderes passiert.", 0);
            var b = second.SynthesizeAsync("Gleichzeitig erzeugt eine zweite Sitzung ein eigenes Stück mit derselben Stimme.", 0);
            await Task.WhenAll(a, b);
            TestContext.Out.WriteLine($"zwei Prozesse gleichzeitig: {both.Elapsed.TotalSeconds:0.00} s für zwei Stücke ({a.Result.DurationSeconds:0.0} s + {b.Result.DurationSeconds:0.0} s Ton)");
            Assert.That(a.Result.DurationSeconds, Is.GreaterThan(2));
            Assert.That(b.Result.DurationSeconds, Is.GreaterThan(2));
        }
        Assert.That(Directory.Exists(session.WorkDirectory), Is.False);
    }

    /// <summary>
    /// Zweite Stimme für den Podcast (Punkt 13) mit dem echten Programm: zwei Modelle (de: Kerstin moderiert, Thorsten
    /// ist Experte) bzw. ein Modell mit zwei Sprechern (uk), als Datei und live. Die Lautstärkefaktoren gleichen die
    /// Stimmen an: Lautheit (RMS der gesprochenen Teile) beider Rollen höchstens 35 % auseinander.
    /// </summary>
    [TestCase("de", "de_DE-kerstin-medium", "de_DE-thorsten-medium",
        "Willkommen zu unserem Lern-Podcast. Heute geht es um die Photosynthese.",
        "Pflanzen nutzen Lichtenergie, um aus Kohlendioxid und Wasser Traubenzucker herzustellen.")]
    [TestCase("uk", "uk_UA-ukrainian_tts-medium", "uk_UA-ukrainian_tts_mykyta-medium",
        "Вітаємо у нашому навчальному подкасті. Сьогодні говоримо про фотосинтез.",
        "Рослини використовують енергію світла, щоб із вуглекислого газу та води утворити глюкозу.")]
    [TestCase("nb", "no_NO-nvcc_kon-medium", "no_NO-talesyntese-medium",
        "Velkommen til vår læringspodkast. I dag handler det om fotosyntese.",
        "Planter bruker lysenergi til å lage druesukker av karbondioksid og vann.")]
    public async Task RealPiper_TwoVoices_PodcastFileAndLive(string language, string moderator, string expert, string first, string second)
    {
        var manager = await InstallAsync();
        if (!manager.IsVoiceInstalled(moderator) || !manager.IsVoiceInstalled(expert))
            Assert.Ignore($"Stimmen {moderator}/{expert} liegen nicht in STUDYSCOPE_PIPER_VOICES_DIR.");
        var service = new PiperTextToSpeechService(manager);
        var podcast = new AudioSummary
        {
            Language = language,
            Format = AudioScriptFormat.Podcast,
            Segments = { new AudioSegment { Speaker = "Moderatorin", Text = first }, new AudioSegment { Speaker = "Experte", Text = second } }
        };
        var target = Path.Combine(_root, "Beiträge", $"podcast_{language}.wav");

        var result = await service.SynthesizeToFileAsync(podcast, new SpeechContext(new SpeechSettings(), null, language), target);

        Assert.That(result.CreatedWith, Is.EqualTo($"Piper ({moderator}, {expert})"));
        var audio = WavAudio.Decode(await File.ReadAllBytesAsync(target));
        var split = (int)(result.SegmentStartSeconds[1] * audio.SampleRate) * 2;
        var loudModerator = SpokenRms(audio.Samples.AsSpan(0, split));
        var loudExpert = SpokenRms(audio.Samples.AsSpan(split));
        TestContext.Out.WriteLine($"{language}: {result.DurationSeconds} s, RMS Moderatorin {loudModerator:0.000}, Experte {loudExpert:0.000}");
        Assert.That(loudModerator / loudExpert, Is.InRange(1 / 1.35, 1.35), "Lautheit angeglichen");
        if (Environment.GetEnvironmentVariable("STUDYSCOPE_PIPER_SAMPLES_DIR") is { Length: > 0 } samples)
        {
            Directory.CreateDirectory(samples);
            File.Copy(target, Path.Combine(samples, $"podcast_{language}.wav"), overwrite: true);
        }

        await using var session = (PiperPieceSession)await service.OpenSessionAsync(
            new SpeechContext(new SpeechSettings(), null, language, TwoSpeakers: true));
        var a = await session.SynthesizeAsync(first, 0.5, 0);
        var b = await session.SynthesizeAsync(second, 0, 1);
        Assert.That(a.DurationSeconds, Is.GreaterThan(1));
        Assert.That(b.DurationSeconds, Is.GreaterThan(1));
        Assert.That(session.EngineStarts, Is.EqualTo(session.Cast.First.ModelFolder == session.Cast.Second.ModelFolder ? 1 : 2));
    }

    /// <summary>RMS der Samples über 0,01 (nur gesprochene Teile).</summary>
    private static double SpokenRms(ReadOnlySpan<byte> pcm)
    {
        double sum = 0;
        var count = 0;
        for (var i = 0; i + 1 < pcm.Length; i += 2)
        {
            var value = System.Buffers.Binary.BinaryPrimitives.ReadInt16LittleEndian(pcm.Slice(i, 2)) / 32768.0;
            if (Math.Abs(value) <= 0.01) continue;
            sum += value * value;
            count++;
        }
        return count == 0 ? 0 : Math.Sqrt(sum / count);
    }

    private static void RequireVoice(PiperVoiceManager manager, string language)
    {
        if (manager.ProblemFor(language) == OfflineVoiceProblem.VoiceMissing)
            Assert.Ignore($"Stimme für {language} liegt nicht in STUDYSCOPE_PIPER_VOICES_DIR.");
        Assert.That(manager.ProblemFor(language), Is.EqualTo(OfflineVoiceProblem.None));
    }

    private sealed class Progress(Action<SpeechSynthesisProgress> report) : IProgress<SpeechSynthesisProgress>
    {
        public void Report(SpeechSynthesisProgress value) => report(value);
    }
}
