using System.Text.RegularExpressions;
using StudyScope.Core.Common;
using StudyScope.Core.Localization;
using StudyScope.Core.Models;
using StudyScope.Infrastructure.Services;

namespace StudyScope.Tests.Models;

/// <summary>
/// Katalog der Offline-Stimme: feste Adressen mit Größe und SHA-256, nur erlaubte Lizenzen, Sprachdateien passen zum
/// Katalog, Engine-Stand passt zum Workflow, der das Release baut.
/// </summary>
[TestFixture]
public class PiperCatalogTests
{
    private static string RepositoryRoot
    {
        get
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "StudyScope.slnx"))) dir = dir.Parent;
            Assert.That(dir, Is.Not.Null, "Repository-Wurzel (StudyScope.slnx) nicht gefunden");
            return dir!.FullName;
        }
    }

    [Test]
    public void Voices_HaveFixedHttpsAddresses_SizesAndSha256()
    {
        Assert.That(PiperCatalog.Voices, Is.Not.Empty);
        foreach (var voice in PiperCatalog.Voices)
        {
            foreach (var file in voice.Files)
            {
                Assert.That(ExternalUrl.TryParse(file.Url, out _, httpsOnly: true), Is.True, file.Url);
                Assert.That(file.Url, Does.StartWith("https://huggingface.co/rhasspy/piper-voices/resolve/" + PiperCatalog.VoicesCommit + "/"),
                    "nur die feste Commit-Fassung, nie „main“");
                Assert.That(file.Size, Is.GreaterThan(0), file.Url);
                Assert.That(PiperVoiceManager.IsSha256(file.Sha256), Is.True, $"SHA-256 fehlt/ungültig: {file.Url}");
                Assert.That(file.FileName, Does.Not.Contain("/").And.Not.Contain("\\").And.Not.Contain(".."));
            }
            Assert.That(voice.Model.FileName, Is.EqualTo(voice.ModelFolder + ".onnx"));
            Assert.That(voice.Config.FileName, Is.EqualTo(voice.ModelFolder + ".onnx.json"));
            Assert.That(voice.ModelFolder, Does.EndWith("-medium"));
            Assert.That(voice.SampleRate, Is.EqualTo(22050), "nur medium (Entscheidung D)");
            Assert.That(voice.Key, Does.EndWith("-medium"));
        }
    }

    [Test]
    public void Voices_OnlyAllowedLicenses_WithAttribution()
    {
        foreach (var voice in PiperCatalog.Voices)
        {
            Assert.That(PiperCatalog.AllowedLicenses, Does.Contain(voice.License), voice.Key);
            Assert.That(voice.Attribution, Is.Not.Empty, voice.Key);
            Assert.That(voice.SourceUrl, Does.StartWith("https://huggingface.co/rhasspy/piper-voices/tree/" + PiperCatalog.VoicesCommit + "/"));
        }
        // Ausgeschlossen wegen Lizenz (Plan 7, C): Forschungs-/NC-Lizenzen und lessac-Erben
        var excluded = new[] { "lessac", "ryan", "hfc_female", "hfc_male", "pavoque", "semaine", "amy", "libritts_r", "thorsten_emotional" };
        // Dänisch: talesyntese ist von en_US-lessac weitertrainiert (Lizenzkette unklar, Entscheidung G)
        Assert.That(PiperCatalog.Voices.Where(v => excluded.Any(e => v.Key.Contains("-" + e + "-"))), Is.Empty);
        Assert.That(PiperCatalog.Voices.Where(v => v.Key.StartsWith("da_", StringComparison.Ordinal) || v.Language == "da"), Is.Empty);
    }

    [Test]
    public void LanguageFiles_ReferOnlyToCatalogVoices_AndMatchTheirLanguage()
    {
        var languages = LanguageData.Languages(PiperCatalog.LanguageFileName);
        Assert.That(languages, Is.EquivalentTo(new[] { "de", "en", "fr", "es", "it", "pt", "nl", "pl",
            "sv", "nb", "fi", "cs", "sk", "hu", "ro", "el", "bg", "sl", "uk", "ru", "ar" }));
        foreach (var language in languages)
        {
            foreach (var line in LanguageData.ReadLines(language, PiperCatalog.LanguageFileName))
            {
                var parts = line.Split('=', 2, StringSplitOptions.TrimEntries);
                Assert.That(parts, Has.Length.EqualTo(2), $"{language}: „{line}“ (Schlüssel = female|male)");
                Assert.That(parts[1], Is.EqualTo("female").Or.EqualTo("male"), $"{language}: „{line}“");
                var voice = PiperCatalog.Voice(parts[0]);
                Assert.That(voice, Is.Not.Null, $"{language}: {parts[0]} fehlt im Katalog");
                Assert.That(voice!.Language, Is.EqualTo(language));
            }
            Assert.That(PiperCatalog.VoicesFor(language), Is.Not.Empty);
        }
    }

    [Test]
    public void EveryCatalogVoice_IsListedForItsLanguage()
    {
        foreach (var voice in PiperCatalog.Voices)
            Assert.That(PiperCatalog.VoicesFor(voice.Language).Select(v => v.Voice.Key), Does.Contain(voice.Key));
    }

    /// <summary>
    /// Schlüssel und Dateinamen werden Ordner- und Dateinamen, die als relative Pfade an piper_exe gehen – nur ASCII,
    /// sonst gingen Zeichen über die Codepage der Kommandozeile verloren. Abweichende Namen auf Hugging Face
    /// („tugão“) stehen URL-kodiert nur in der Adresse.
    /// </summary>
    [Test]
    public void VoiceKeysAndFileNames_AreAscii_RemoteNamesEncoded()
    {
        foreach (var voice in PiperCatalog.Voices)
        {
            Assert.That(voice.Key.All(char.IsAscii), Is.True, voice.Key);
            foreach (var file in voice.Files)
            {
                Assert.That(file.FileName.All(char.IsAscii), Is.True, file.FileName);
                Assert.That(file.Url.All(char.IsAscii), Is.True, file.Url);
                Assert.That(Uri.TryCreate(file.Url, UriKind.Absolute, out _), Is.True, file.Url);
            }
        }
        var tugao = PiperCatalog.Voice("pt_PT-tugao-medium")!;
        Assert.That(tugao.Model.Url, Does.EndWith("/pt/pt_PT/tug%C3%A3o/medium/pt_PT-tug%C3%A3o-medium.onnx"));
        Assert.That(tugao.Model.FileName, Is.EqualTo("pt_PT-tugao-medium.onnx"));
    }

    [TestCase("fr", "fr_FR-siwis-medium")]
    [TestCase("es", "es_ES-davefx-medium")]
    [TestCase("it", "it_IT-paola-medium")]
    [TestCase("pt", "pt_PT-tugao-medium")]
    [TestCase("nl", "nl_NL-pim-medium")]
    [TestCase("pl", "pl_PL-gosia-medium")]
    [TestCase("sv", "sv_SE-nst-medium")]
    [TestCase("nb", "no_NO-talesyntese-medium")]
    [TestCase("fi", "fi_FI-harri-medium")]
    [TestCase("cs", "cs_CZ-jirka-medium")]
    [TestCase("sk", "sk_SK-lili-medium")]
    [TestCase("hu", "hu_HU-anna-medium")]
    [TestCase("ro", "ro_RO-mihai-medium")]
    [TestCase("el", "el_GR-rapunzelina-medium")]
    [TestCase("bg", "bg_BG-dimitar-medium")]
    [TestCase("sl", "sl_SI-artur-medium")]
    [TestCase("uk", "uk_UA-ukrainian_tts-medium")]
    [TestCase("ru", "ru_RU-dmitri-medium")]
    [TestCase("ar", "ar_JO-clartts-medium")]
    public void FurtherLanguages_HaveAnOfflineVoice(string language, string key) =>
        Assert.That(PiperCatalog.VoicesFor(language).First().Voice.Key, Is.EqualTo(key));

    [TestCase("da")]
    [TestCase("hr")]
    public void LanguagesWithoutAllowedVoice_HaveNone(string language) =>
        Assert.That(PiperCatalog.VoicesFor(language), Is.Empty);

    [Test]
    public void MultiSpeakerModel_Ukrainian_ChoosesSpeakerFromConfig()
    {
        var voice = PiperCatalog.Voice("uk_UA-ukrainian_tts-medium")!;
        Assert.That(voice.SpeakerId, Is.EqualTo(2), "speaker_id_map: lada 0, mykyta 1, tetiana 2");
        Assert.That(voice.Name, Is.EqualTo("Tetiana"));
        var mykyta = PiperCatalog.Voice("uk_UA-ukrainian_tts_mykyta-medium")!;
        Assert.That(mykyta.SpeakerId, Is.EqualTo(1));
        Assert.That(mykyta.ModelFolder, Is.EqualTo(voice.Key), "Mykyta teilt die Dateien von Tetiana");
        Assert.That(mykyta.Files.Select(f => (f.Url, f.Sha256, f.FileName)), Is.EqualTo(voice.Files.Select(f => (f.Url, f.Sha256, f.FileName))));
        Assert.That(PiperCatalog.SharingModel(voice), Is.EqualTo(new[] { mykyta }));
        // Weitere Modelle mit mehreren Sprechern (Punkt 13): Sprecher aus speaker_id_map der Stimmkonfiguration
        Assert.That(PiperCatalog.Voice("fr_FR-mls_6856-medium")!.SpeakerId, Is.EqualTo(45));
        Assert.That(PiperCatalog.Voice("es_ES-sharvard_f-medium")!.SpeakerId, Is.EqualTo(1));
        Assert.That(PiperCatalog.Voice("no_NO-nvcc_kon-medium")!.SpeakerId, Is.EqualTo(3));
        var withSpeaker = new[] { voice.Key, mykyta.Key, "fr_FR-mls_6856-medium", "es_ES-sharvard_f-medium", "no_NO-nvcc_kon-medium" };
        Assert.That(PiperCatalog.Voices.Where(v => !withSpeaker.Contains(v.Key)).Select(v => v.SpeakerId), Has.All.Null);
    }

    [Test]
    public void SecondVoices_ForThePodcast_OtherGenderWhereAvailable()
    {
        (string Language, string Second, bool Female)[] expected =
        {
            ("de", "de_DE-kerstin-medium", true), ("en", "en_US-kristin-medium", true), ("fr", "fr_FR-mls_6856-medium", false),
            ("es", "es_ES-sharvard_f-medium", true), ("nl", "nl_BE-nathalie-medium", true), ("pl", "pl_PL-darkman-medium", false),
            ("sv", "sv_SE-alma-medium", true), ("nb", "no_NO-nvcc_kon-medium", true), ("cs", "cs_CZ-kasandra-medium", true),
            ("hu", "hu_HU-imre-medium", false), ("uk", "uk_UA-ukrainian_tts_mykyta-medium", false), ("ru", "ru_RU-denis-medium", false)
        };
        foreach (var (language, second, female) in expected)
        {
            var voices = PiperCatalog.VoicesFor(language);
            Assert.That(voices, Has.Count.EqualTo(2), language);
            Assert.That(voices[1].Voice.Key, Is.EqualTo(second), language);
            Assert.That(voices[1].IsFemale, Is.EqualTo(female), language);
            Assert.That(voices[1].Voice.Language, Is.EqualTo(language));
            // Nur Russisch hat zwei gleiche Geschlechter (dmitri und denis, Stimmlage deutlich verschieden)
            Assert.That(voices[0].IsFemale != voices[1].IsFemale, Is.EqualTo(language != "ru"), language);
        }
        Assert.That(PiperCatalog.Languages.Where(l => PiperCatalog.VoicesFor(l).Count > 1), Is.EquivalentTo(expected.Select(e => e.Language)));
        Assert.That(PiperCatalog.Voice("nl_BE-nathalie-medium")!.Accent, Is.EqualTo(PiperCatalog.AccentFlemish));
        Assert.That(PiperCatalog.Voices.Where(v => v.Accent != null).Select(v => v.Key), Is.EqualTo(new[] { "nl_BE-nathalie-medium" }));
    }

    [Test]
    public void SecondVoices_GainAndTempo_OnlyWhereMeasured()
    {
        // Hauptstimmen bleiben unverändert (Gain 1, Tempo 1) – bestehende Audiodateien klingen wie bisher
        foreach (var language in PiperCatalog.Languages)
        {
            var main = PiperCatalog.VoicesFor(language)[0].Voice;
            Assert.That(main.Gain, Is.EqualTo(1.0), main.Key);
            Assert.That(main.LengthScale, Is.EqualTo(1.0), main.Key);
        }
        Assert.That(PiperCatalog.Voices.Select(v => v.Gain), Has.All.InRange(0.5, 13.0));
        Assert.That(PiperCatalog.Voice("no_NO-nvcc_kon-medium")!.LengthScale, Is.EqualTo(1.3));
        Assert.That(PiperCatalog.Voice("cs_CZ-kasandra-medium")!.LengthScale, Is.EqualTo(1.2));
        Assert.That(PiperCatalog.Voices.Where(v => v.LengthScale != 1.0).Select(v => v.Key),
            Is.EquivalentTo(new[] { "no_NO-nvcc_kon-medium", "cs_CZ-kasandra-medium" }));
    }

    [Test]
    public void ChosenVoices_ThorstenForGerman_JoeForEnglish()
    {
        Assert.That(PiperCatalog.VoicesFor("de").First().Voice.Key, Is.EqualTo("de_DE-thorsten-medium"));
        Assert.That(PiperCatalog.VoicesFor("de-AT").First().Voice.Key, Is.EqualTo("de_DE-thorsten-medium"));
        Assert.That(PiperCatalog.VoicesFor("en").First().Voice.Key, Is.EqualTo("en_US-joe-medium"));
        Assert.That(PiperCatalog.VoicesFor("tr"), Is.Empty);
        Assert.That(PiperCatalog.VoicesFor(null), Is.Empty);
    }

    [Test]
    public void Engine_MatchesTheReleaseWorkflow()
    {
        var workflow = File.ReadAllText(Path.Combine(RepositoryRoot, ".github", "workflows", "piper-engine.yml"));
        string Env(string name) => Regex.Match(workflow, $@"^\s*{name}:\s*""([^""]+)""", RegexOptions.Multiline).Groups[1].Value;

        // Gleiches Upstream (Version + Commit); die Bau-Nummer des Workflows darf der des Katalogs vorauslaufen, bis das
        // neue Release veröffentlicht und im Katalog eingetragen ist (bestehende Releases werden nie verändert)
        static string Upstream(string release) => release.Split('+')[0] + "+" + release.Split('+')[1].Split('.')[0];
        Assert.That(Upstream(Env("PIPER_RELEASE")), Is.EqualTo(Upstream(PiperCatalog.EngineVersion)));
        Assert.That(Env("PIPER_COMMIT"), Does.StartWith(PiperCatalog.EngineVersion.Split('+')[1].Split('.')[0]));
        Assert.That(BuildNumber(Env("PIPER_RELEASE")), Is.GreaterThanOrEqualTo(BuildNumber(PiperCatalog.EngineVersion)));
        Assert.That(PiperCatalog.EngineVersion.Replace('+', '-'), Is.EqualTo(PiperCatalog.EngineFileVersion));
        Assert.That("https://github.com/Schwitalla-Alex/StudyScope/releases/tag/piper-engine-" + Uri.EscapeDataString(PiperCatalog.EngineVersion),
            Is.EqualTo(PiperCatalog.EngineReleaseUrl));

        var windows = PiperCatalog.EngineFor("win-x64");
        Assert.That(windows, Is.Not.Null);
        Assert.That(windows!.ExecutableName, Is.EqualTo("piper_exe.exe"));
        Assert.That(windows.Archive.Url, Is.EqualTo(
            "https://github.com/Schwitalla-Alex/StudyScope/releases/download/piper-engine-" + Uri.EscapeDataString(PiperCatalog.EngineVersion)
            + "/piper-engine-" + PiperCatalog.EngineFileVersion + "-win-x64.zip"));
        Assert.That(PiperCatalog.EngineFor("linux-arm64"), Is.Null);
        Assert.That(PiperCatalog.EngineFor(null), Is.Null);
    }

    /// <summary>Bau-Nummer hinter dem Commit („1.8.0+d82a3ca.2“ → 2; ohne Nummer 1).</summary>
    private static int BuildNumber(string release)
    {
        var parts = release.Split('+')[1].Split('.');
        return parts.Length > 1 ? int.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture) : 1;
    }

    /// <summary>
    /// Ohne Programm für das System wird die Offline-Stimme gar nicht angeboten (Program.cs registriert den Dienst nur
    /// dann) – unter Windows und Linux (je x64) schon, sonst (ARM, macOS) nicht.
    /// </summary>
    [Test]
    public void SupportedPlatforms_WindowsAndLinuxX64()
    {
        Assert.That(PiperCatalog.Engines.Select(e => e.Rid), Is.EquivalentTo(new[] { "win-x64", "linux-x64" }));
        Assert.That(PiperCatalog.Engines.Select(e => e.Version).Distinct(), Is.EqualTo(new[] { PiperCatalog.EngineVersion }), "beide aus demselben Release");
        var expected = (OperatingSystem.IsWindows() || OperatingSystem.IsLinux())
            && System.Runtime.InteropServices.RuntimeInformation.OSArchitecture == System.Runtime.InteropServices.Architecture.X64;
        Assert.That(PiperCatalog.IsSupportedOnThisPlatform, Is.EqualTo(expected));
    }

    /// <summary>
    /// Adresse, Größe und SHA-256 des Programms stammen aus dem veröffentlichten Release (SHA256SUMS.txt) – ohne sie
    /// kann niemand die Offline-Stimme einrichten.
    /// </summary>
    [Test]
    public void Engine_HasPublishedSizeAndSha256()
    {
        foreach (var engine in PiperCatalog.Engines)
        {
            Assert.That(engine.Archive.Size, Is.GreaterThan(1_000_000), $"{engine.Rid}: Größe aus dem Release eintragen");
            Assert.That(PiperVoiceManager.IsSha256(engine.Archive.Sha256), Is.True, $"{engine.Rid}: SHA-256 aus SHA256SUMS.txt eintragen");
        }
    }

    [Test]
    public void Attribution_IsLanguageNeutral_NotesCarryTheExplanations()
    {
        // Punkt 15: erklärende Zusätze standen fest auf Deutsch im Katalog und erschienen so in allen Sprachen
        var german = new Regex(@"Basismodell|Sprecher|Hörbuch|trainiert|des Modells", RegexOptions.IgnoreCase);
        foreach (var voice in PiperCatalog.Voices)
        {
            Assert.That(german.IsMatch(voice.Attribution), Is.False, $"{voice.Key}: {voice.Attribution}");
            foreach (var note in voice.AllNotes.Where(n => n.Kind == PiperVoiceNoteKind.BaseModel))
                Assert.That(PiperCatalog.BaseModel(note.Value), Is.Not.Null, $"{voice.Key}: Basismodell {note.Value} fehlt im Katalog");
        }
    }

    [Test]
    public void BaseModelHifiTts92_KeepsTheAttributionOfItsSpeaker()
    {
        // Namensnennung nach CC BY 4.0: Datensatz, Sprecherin, Lizenz und Adresse bleiben vollständig erhalten
        Assert.That(PiperCatalog.HifiTts92, Is.EqualTo(new PiperBaseModel("hifi_tts_92", "CC BY 4.0", "Hi-Fi TTS", "Cori Samuel", "https://www.openslr.org/109/")));
        var onHifi = PiperCatalog.Voices.Where(v => v.AllNotes.Contains(PiperVoiceNote.BaseModel(PiperCatalog.HifiTts92))).Select(v => v.Key).ToList();
        Assert.That(onHifi, Is.EquivalentTo(new[] { "fr_FR-siwis-medium", "it_IT-paola-medium", "pt_PT-tugao-medium", "pl_PL-gosia-medium",
            "cs_CZ-jirka-medium", "sk_SK-lili-medium", "hu_HU-anna-medium", "ru_RU-dmitri-medium",
            "de_DE-kerstin-medium", "es_ES-sharvard_f-medium", "nl_BE-nathalie-medium" }));
        // CC BY 4.0 bzw. strenger: sharvard (Daten CC BY 3.0) bleibt CC-BY-3.0, die Namensnennung von hifi_tts_92 kommt hinzu
        Assert.That(PiperCatalog.Voices.Where(v => onHifi.Contains(v.Key)).Select(v => v.License), Is.All.EqualTo("CC-BY-4.0").Or.EqualTo("CC-BY-3.0"));
        Assert.That(PiperCatalog.Voices.Where(v => v.License == "CC-BY-3.0").Select(v => v.Key), Is.EqualTo(new[] { "es_ES-sharvard_f-medium" }));
    }
}
