using StudyScope.Core.Localization;

namespace StudyScope.Core.Models;

/// <summary>Eine Datei zum Herunterladen mit fester Adresse, Größe und SHA-256 (kleingeschrieben, 64 Hex-Zeichen).</summary>
/// <param name="FileName">Name der Datei im lokalen Ordner.</param>
public sealed record PiperFile(string Url, long Size, string Sha256, string FileName);

/// <summary>Das Piper-Programm für eine Plattform (ZIP bzw. tar.gz mit dem Ordner <c>piper/</c>).</summary>
/// <param name="Version">Stand des Engine-Releases, z. B. „1.8.0+d82a3ca.2“ (zugleich Unterordner).</param>
/// <param name="Rid">Plattform, z. B. „win-x64“.</param>
/// <param name="ExecutableName">Programm im Ordner <c>piper/</c>.</param>
/// <param name="MinimumGlibc">Linux: kleinste glibc-Version, mit der das Programm läuft (null = keine Prüfung).</param>
public sealed record PiperEngineInfo(string Version, string Rid, PiperFile Archive, string ExecutableName, Version? MinimumGlibc = null)
{
    /// <summary>Das Paket ist ein tar.gz (Linux) statt eines ZIP.</summary>
    public bool IsTarGz => Archive.FileName.EndsWith(".tar.gz", StringComparison.OrdinalIgnoreCase);
}

/// <summary>Eine Piper-Stimme (Hugging Face rhasspy/piper-voices, feste Fassung).</summary>
/// <param name="Key">Name wie „de_DE-thorsten-medium“ (zugleich Ordnername).</param>
/// <param name="Language">Sprachcode „de“, „en“ (Abgleich mit <c>Languages/&lt;sprache&gt;/piper-voices.txt</c>).</param>
/// <param name="Name">Anzeigename der Stimme, z. B. „Thorsten“.</param>
/// <param name="License">Lizenz der Stimme, z. B. „CC0“.</param>
/// <param name="Attribution">Pflichtangabe bzw. Herkunft für Lizenzhinweise – nur sprachneutral (Eigennamen, Lizenzen,
/// Adressen); erklärende Zusätze stehen in <paramref name="Notes"/> und werden in der Sprache der Oberfläche angezeigt.</param>
/// <param name="NoiseScale">Empfohlene Einstellung aus der Stimmkonfiguration (<c>inference.noise_scale</c>).</param>
/// <param name="NoiseW">Empfohlene Einstellung aus der Stimmkonfiguration (<c>inference.noise_w</c>).</param>
/// <param name="SpeakerId">Sprecher in einem Modell mit mehreren Sprechern (<c>speaker_id_map</c>), sonst null.</param>
/// <param name="Notes">Zusätze zur Herkunft (Basismodell, Sprecher, Training), in dieser Reihenfolge nach <paramref name="Attribution"/>.</param>
/// <param name="ModelKey">Modell (Ordner und Dateinamen), wenn sich mehrere Stimmen ein Modell mit mehreren Sprechern teilen
/// (z. B. Tetiana und Mykyta in <c>uk_UA-ukrainian_tts-medium</c>); null = <paramref name="Key"/>.</param>
/// <param name="LengthScale">Sprechtempo aus der Stimmkonfiguration (<c>inference.length_scale</c>, größer = langsamer);
/// <c>piper_exe</c> nimmt ohne Angabe immer 1,0.</param>
/// <param name="Gain">Fester Lautstärkefaktor (gemessen), damit zwei Stimmen im Podcast gleich laut klingen; 1 = unverändert.</param>
/// <param name="Accent">Regionale Aussprache, die neben dem Namen angezeigt wird (<see cref="PiperCatalog.AccentFlemish"/>); null = keine.</param>
public sealed record PiperVoiceInfo(string Key, string Language, string Name, PiperFile Model, PiperFile Config, PiperFile ModelCard,
    int SampleRate, string License, string Attribution, string SourceUrl, double NoiseScale, double NoiseW, int? SpeakerId = null,
    IReadOnlyList<PiperVoiceNote>? Notes = null, string? ModelKey = null, double LengthScale = 1.0, double Gain = 1.0,
    string? Accent = null)
{
    public IReadOnlyList<PiperVoiceNote> AllNotes => Notes ?? Array.Empty<PiperVoiceNote>();

    /// <summary>Ordner des Modells (bei geteilten Modellen derselbe für alle Sprecher).</summary>
    public string ModelFolder => ModelKey ?? Key;

    public long DownloadSize => Model.Size + Config.Size + ModelCard.Size;
    public IEnumerable<PiperFile> Files => new[] { Model, Config, ModelCard };
}

/// <summary>Art eines Zusatzes zur Herkunft einer Stimme.</summary>
public enum PiperVoiceNoteKind
{
    /// <summary>Weitertrainiert von einem Basismodell (<see cref="PiperVoiceNote.Value"/> = Name in <see cref="PiperCatalog.BaseModels"/>).</summary>
    BaseModel,
    /// <summary>Sprecher <see cref="PiperVoiceNote.Value"/> eines Modells <see cref="PiperVoiceNote.Model"/> mit mehreren Sprechern.</summary>
    ModelSpeaker,
    /// <summary>Trainiert von <see cref="PiperVoiceNote.Value"/> (Organisation).</summary>
    TrainedBy,
    /// <summary>Der Datensatz ist ein Hörbuch mit einem Sprecher.</summary>
    Audiobook
}

/// <summary>
/// Zusatz zur Herkunft einer Stimme. Gespeichert sind nur Eigennamen; den Satz drumherum bildet die Oberfläche in ihrer
/// Sprache (früher stand „Basismodell …“, „Sprecherin …“ fest auf Deutsch im Katalog).
/// </summary>
public sealed record PiperVoiceNote(PiperVoiceNoteKind Kind, string Value = "", string Model = "")
{
    public static PiperVoiceNote BaseModel(PiperBaseModel model) => new(PiperVoiceNoteKind.BaseModel, model.Name);
    public static PiperVoiceNote ModelSpeaker(string speaker, string model) => new(PiperVoiceNoteKind.ModelSpeaker, speaker, model);
    public static PiperVoiceNote TrainedBy(string organisation) => new(PiperVoiceNoteKind.TrainedBy, organisation);
    public static PiperVoiceNote Audiobook() => new(PiperVoiceNoteKind.Audiobook);
}

/// <summary>Basismodell, von dem Stimmen weitertrainiert sind (Lizenz und Namensnennung gelten für die Stimme mit).</summary>
/// <param name="Dataset">Datensatz des Basismodells (null = nicht eigens genannt).</param>
/// <param name="Speaker">Sprecherin des Datensatzes (Namensnennung), sonst null.</param>
public sealed record PiperBaseModel(string Name, string License, string? Dataset = null, string? Speaker = null, string? Url = null);

/// <summary>Eine Stimme samt Geschlecht und Vorrang aus <c>Languages/&lt;sprache&gt;/piper-voices.txt</c>.</summary>
public sealed record PiperLanguageVoice(PiperVoiceInfo Voice, bool IsFemale);

/// <summary>
/// Fester Katalog der Offline-Stimme: Programm (eigenes Release <c>piper-engine-…</c> von StudyScope, gebaut aus
/// piper1-gpl) und Stimmen (Hugging Face, feste Commit-Adresse). Nur Lizenzen ohne Einschränkung bzw. mit
/// Namensnennung (CC0, gemeinfrei, CC-BY, MIT). Zur Laufzeit wird nie ein Verzeichnis aus dem Netz gelesen – eine neue
/// Stimme braucht einen Eintrag hier und eine Zeile in <c>Languages/&lt;sprache&gt;/piper-voices.txt</c>.
/// </summary>
public static class PiperCatalog
{
    /// <summary>Stand des Programms (Release <c>piper-engine-&lt;EngineVersion&gt;</c>).</summary>
    public const string EngineVersion = "1.8.0+d82a3ca.3";

    /// <summary>Dateiname-Teil des Releases (ohne „+“).</summary>
    public const string EngineFileVersion = "1.8.0-d82a3ca.3";

    public const string EngineReleaseUrl = "https://github.com/Schwitalla-Alex/StudyScope/releases/tag/piper-engine-1.8.0%2Bd82a3ca.3";

    private const string EngineDownloadBase = "https://github.com/Schwitalla-Alex/StudyScope/releases/download/piper-engine-1.8.0%2Bd82a3ca.3/";

    /// <summary>
    /// Kleinste glibc-Version für das Linux-Programm: gebaut auf Ubuntu 22.04, <c>piper_exe</c> verlangt GLIBC_2.34
    /// (Wächter <c>check-glibc.sh</c> im Workflow, höchstens 2.35) – läuft auf Ubuntu 22.04+, Debian 12+, Fedora 35+.
    /// </summary>
    public static readonly Version LinuxMinimumGlibc = new(2, 34);

    /// <summary>Stand der Stimmen auf Hugging Face (rhasspy/piper-voices).</summary>
    public const string VoicesCommit = "7d1912925c997866f80a3948d2122926c87a6058";

    private const string VoicesBase = "https://huggingface.co/rhasspy/piper-voices/resolve/" + VoicesCommit + "/";
    private const string VoicesTree = "https://huggingface.co/rhasspy/piper-voices/tree/" + VoicesCommit + "/";

    /// <summary>Datei mit den Stimmen je Sprache (Reihenfolge = Vorrang, <c>Schlüssel = female|male</c>).</summary>
    public const string LanguageFileName = "piper-voices.txt";

    /// <summary>Erlaubte Lizenzen (keine Einschränkung bzw. nur Namensnennung).</summary>
    public static readonly IReadOnlyList<string> AllowedLicenses = new[] { "CC0", "Public Domain", "CC-BY-3.0", "CC-BY-4.0", "MIT" };

    public static IReadOnlyList<PiperEngineInfo> Engines { get; } = new[]
    {
        // Größe und SHA-256 aus SHA256SUMS.txt des veröffentlichten Releases (01.12.2026, = GitHub-Digest);
        // Bau 3 enthält die espeak-Wörterbücher der Wellen 1–3 von Punkt 11
        new PiperEngineInfo(EngineVersion, "win-x64",
            new PiperFile(EngineDownloadBase + "piper-engine-" + EngineFileVersion + "-win-x64.zip",
                11348685, "3d027f6e98f6fce92760e027994b9a4c70f3e0b05b3e5535a95a3ad9ddcddf23", "piper-engine-" + EngineFileVersion + "-win-x64.zip"),
            "piper_exe.exe"),
        new PiperEngineInfo(EngineVersion, "linux-x64",
            new PiperFile(EngineDownloadBase + "piper-engine-" + EngineFileVersion + "-linux-x64.tar.gz",
                14981086, "290b7b930fa9cc3661c9e8a4bda8f482392dfb781aac0db927d2eecf232c4e9e", "piper-engine-" + EngineFileVersion + "-linux-x64.tar.gz"),
            "piper_exe", LinuxMinimumGlibc)
    };

    /// <summary>Basismodell hifi_tts_92 (Hi-Fi TTS, CC BY 4.0) – Stimmen darauf stehen mit Namensnennung als CC-BY-4.0 im Katalog.</summary>
    public static readonly PiperBaseModel HifiTts92 = new("hifi_tts_92", "CC BY 4.0", "Hi-Fi TTS", "Cori Samuel", "https://www.openslr.org/109/");

    /// <summary>Basismodell rdh (CC0).</summary>
    public static readonly PiperBaseModel Rdh = new("rdh", "CC0");

    public static IReadOnlyList<PiperBaseModel> BaseModels { get; } = new[] { HifiTts92, Rdh };

    /// <summary>Kennung für flämische Aussprache (Niederländisch aus Belgien), siehe <see cref="PiperVoiceInfo.Accent"/>.</summary>
    public const string AccentFlemish = "flemish";

    /// <summary>Basismodell zum Namen (null = unbekannt).</summary>
    public static PiperBaseModel? BaseModel(string? name) => BaseModels.FirstOrDefault(m => m.Name == name);

    public static IReadOnlyList<PiperVoiceInfo> Voices { get; } = new[]
    {
        Voice("de_DE-thorsten-medium", "de", "Thorsten", "de/de_DE/thorsten/medium",
            63221984, "fd270eb3d1ebf91d763f8a0f949b1b1bebdfefaea18c3aaf8577dd34536e064f",
            6455, "e5bb7410dcbbcc0be6f4544f6bc66612b315ab5cb3099ec44bb46d860bc7cca9",
            427, "c638118fb06eb07d59e60270097c250cf2de81a037320a8a6306fec652ad13b0",
            "CC0", "Thorsten-Voice (Thorsten Müller), https://github.com/thorstenMueller/Thorsten-Voice"),
        Voice("en_US-joe-medium", "en", "Joe", "en/en_US/joe/medium",
            63221984, "abf4b998e34045cbd00eaf050de2de620f81ded6eb8b85a24b022a1c2b3f08d2",
            6284, "9b91a652090ffa8a49e36569afa9acc8ead2b3a22a950e8e6ca11914f3e85d56",
            423, "4b319248135916e8f5433ce7a9fe5271026b05cb598bab05807b22cb17fd129b",
            "CC0", "OHF-Voice voice-datasets, https://github.com/OHF-Voice/voice-datasets"),
        Voice("fr_FR-siwis-medium", "fr", "Siwis", "fr/fr_FR/siwis/medium",
            63221984, "b1d946fd68d0347155fa59bce0a018924abbef3c1561181db45ca463d83963ef",
            6369, "3b3efdbcdcae930c40d8255527170ec5c87bf05e510b67f53d75fd028df40f43",
            502, "f75d76ec577b5e7a49a7462883d31ef65383022387818a9a0b75bdaf90b9010c",
            "CC-BY-4.0", "SIWIS French Speech Synthesis Database (University of Edinburgh), CC BY 4.0, https://datashare.is.ed.ac.uk/handle/10283/2353", notes: [PiperVoiceNote.BaseModel(PiperCatalog.HifiTts92)]),
        Voice("es_ES-davefx-medium", "es", "Davefx", "es/es_ES/davefx/medium",
            63221984, "d2c9224e122321aac3c33343957fff4d0f465226cb74c66b0f520ca3f8c0dd07",
            6175, "7d82d069eccca0f87963bd23c33166fe1ef6d24a6b231543931bfe692397f256",
            418, "2d55d0d84100cde9d9ed88866c2625c89d333a45507d88aa8bae40f6de94c134",
            "CC0", "OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets"),
        Voice("it_IT-paola-medium", "it", "Paola", "it/it_IT/paola/medium",
            63221984, "f9b8658aa8c01f8280aa88488f6e7643a639b6225a81514c40440a01f6364a20",
            6114, "10e46e8534dd2d4051f1534ba6542f189f854454acea44a6d45ff464a83260fa",
            452, "5213acedfdf04bacd511b8635697741a753aac40b769e64d9c52a58b56f78950",
            "CC-BY-4.0", "OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets", notes: [PiperVoiceNote.BaseModel(PiperCatalog.HifiTts92)]),
        Voice("pt_PT-tugao-medium", "pt", "Tugão", "pt/pt_PT/tug%C3%A3o/medium",
            63221984, "f90d87efaa88ba0d24018f7e74a0ea3feeddeb407bf46332322a3824e9451219",
            6280, "511b014b3baeeb7dabc0c96b35ebdc1a039e9436f6912ec94cd85e6a7a6a533e",
            459, "81ef346f74b0f33b176435437bc345ab22efde5dccd87acf6f44afc0bc7a034d",
            "CC-BY-4.0", "OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets", "pt_PT-tug%C3%A3o-medium", notes: [PiperVoiceNote.BaseModel(PiperCatalog.HifiTts92)]),
        Voice("nl_NL-pim-medium", "nl", "Pim", "nl/nl_NL/pim/medium",
            63221984, "1e1ed370c3b60ca734e525bdcd1f05f71b42bfb0a15693f1e89c012d72052d2a",
            6288, "eaf09475a6b62191e2f3045202d63b9eb77d5f9769cf2de2f12d4d3c046bf3ac",
            420, "3f7439321a995ecd70fdf480d4702147abb06fc9deca6d195fe5b339fb2b6d15",
            "CC0", "OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets"),
        Voice("pl_PL-gosia-medium", "pl", "Gosia", "pl/pl_PL/gosia/medium",
            63221984, "d322ded1f1daffeab41bbacd43d6f62ac83a4a5d4d63a297aa39f345f506b358",
            6131, "f0cc2f4f53d60274a79bf6ec9d8d17c02e188ae3c7cc170f6d308a97526c351b",
            452, "238bae411adb04592aedec7f297270323b6f6f4a41542232cfc1c25fb61f75a9",
            "CC-BY-4.0", "OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets", notes: [PiperVoiceNote.BaseModel(PiperCatalog.HifiTts92)]),
        Voice("sv_SE-nst-medium", "sv", "NST", "sv/sv_SE/nst/medium",
            63104526, "df011f56825a59dd1efc080c38a65a1ef70407e60f63050e9246f43a3d7e471e",
            4157, "d45dd74cbb4eca58694bf04a97e243044092476f28a55ae26424f0653086980a",
            306, "c85d3e26e47d93e9d9b8572d3c89537c3f8ff212595cb9a3fbd2e07c19432317",
            "CC0", "NST Swedish (Språkbanken, Nasjonalbiblioteket), CC0, https://www.nb.no/sprakbanken/en/resource-catalogue/oai-nb-no-sbr-17/", noiseScale: 0.667, noiseW: 0.8, notes: [PiperVoiceNote.TrainedBy("KBLab (Kungliga biblioteket)")]),
        Voice("no_NO-talesyntese-medium", "nb", "Talesyntese", "no/no_NO/talesyntese/medium",
            63221984, "f5f33d4e2a67cbef7cc5bab6d4b773a815e6a5cb02438509ea9b7493696f539f",
            6256, "373bcab7364e99f8ab9d4ffc79dfb7599171000e62c010d4354a3268bd2d404c",
            453, "d728ecea4943d315ee7e4cd5de00f425a40b79c691e01f72062f4c9ebaaa8bb6",
            "CC0", "NST text-to-speech dataset (Språkbanken, Nasjonalbiblioteket), CC0, https://www.nb.no/sbfil/talesyntese/NST-tts-dataset-documentation.pdf", notes: [PiperVoiceNote.BaseModel(PiperCatalog.Rdh)]),
        Voice("fi_FI-harri-medium", "fi", "Harri", "fi/fi_FI/harri/medium",
            63221984, "315cd970fc5e3dbae98998cbe9926527196c0a3ebdc7e02e21bd9e7325fd085b",
            6079, "716ad6fd8cadcdf2f926e76d6f5ce757a93a3fe55e78077319006ea27e60777f",
            446, "49561a63fbbe0bf678a84102617615e2aa7b0b2396417e21773ba795dedd74f5",
            "CC0", "Finnish Single Speaker Speech Dataset (CC0), https://www.kaggle.com/bryanpark/finnish-single-speaker-speech-dataset", notes: [PiperVoiceNote.BaseModel(PiperCatalog.Rdh)]),
        Voice("cs_CZ-jirka-medium", "cs", "Jirka", "cs/cs_CZ/jirka/medium",
            63221984, "9bc0b76bb8f26e1d542bf7ed2ce8a6c764605a5f6edcc7663bd637d0b684c5d9",
            6154, "0f3e02a631b1c17b4d6bb2fda7f113d5d52788c6494884f4e376b4b6f50cea1e",
            459, "c78a2da422eef121685d066d7c3b0ad1ce28394ba279dbd7b8c2e02b6e6ac74d",
            "CC-BY-4.0", "OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets", notes: [PiperVoiceNote.BaseModel(PiperCatalog.HifiTts92)]),
        Voice("sk_SK-lili-medium", "sk", "Lili", "sk/sk_SK/lili/medium",
            63221984, "5e157712483b66d99289e663ca5728bceb4b4e48d84d837c58796b2f9690de16",
            6151, "3dd2ed090b681d8ddd9117c8413d9c8a5b56e6845b7bdcae8e2269447917e464",
            453, "adabb92f43f3a02b2312e328731cd2d0161126c028988fa77cd4939cf91253d1",
            "CC-BY-4.0", "OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets", notes: [PiperVoiceNote.BaseModel(PiperCatalog.HifiTts92)]),
        Voice("hu_HU-anna-medium", "hu", "Anna", "hu/hu_HU/anna/medium",
            63221984, "134086669d0c0565672a4d9db812d8a8578d8dfc8f675a3f730456cf535bd1f2",
            6106, "29471452aad97f5d6143c2fe346bf205cb0e42acdb7b6595413695d792efe5e5",
            455, "c72c488c237fbcf0c931cd6011da3ea55f3ced967811ba4d9e905a9b91a428af",
            "CC-BY-4.0", "OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets", notes: [PiperVoiceNote.BaseModel(PiperCatalog.HifiTts92)]),
        Voice("ro_RO-mihai-medium", "ro", "Mihai", "ro/ro_RO/mihai/medium",
            63221984, "ac9e1be65c059279c53500f11e8c276657c7e48a2d33b733add35dbe75748e29",
            6164, "676076b40563fd494fca394265b0a90f9a984f2949b89ed3c83447917b3e8f3a",
            420, "40fc63296c26be3d826390102a39e6e90b299b6431210c33a368338a3f9f2a8b",
            "CC0", "OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets", notes: [PiperVoiceNote.BaseModel(PiperCatalog.Rdh)]),
        Voice("el_GR-rapunzelina-medium", "el", "Rapunzelina", "el/el_GR/rapunzelina/medium",
            62950044, "3ca9fb3092215ee92edfc019b43feb0115ff4dfe638eb34474833ab1de840952",
            4973, "3a6182ec7c7550e14ef15e5d9badbb18f973a434086ac9658a1b10991fd192f8",
            276, "dc69f15382dabed061fa8d31b65c14e5c4b57ba2fe6906012c756478da156b50",
            "CC0", "Greek Single Speaker Speech Dataset (CC0), https://www.kaggle.com/datasets/bryanpark/greek-single-speaker-speech-dataset", noiseScale: 0.667, noiseW: 0.8),
        Voice("bg_BG-dimitar-medium", "bg", "Dimitar", "bg/bg_BG/dimitar/medium",
            63221984, "2305bc55def71c799fbfc866d15415f57a3465097b7bf9be41a14a26574ad6f3",
            6107, "5e604812cfc68864643ae2b76bdfaea24142afb21f1830f099f2362a3280d514",
            425, "88fd2a9181a24bb4dbd21b76e2f8aad9eafb43fd1d78cd1ef4a5bbd0ac2eb6f8",
            "CC0", "OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets", notes: [PiperVoiceNote.BaseModel(PiperCatalog.Rdh)]),
        Voice("sl_SI-artur-medium", "sl", "Artur", "sl/sl_SI/artur/medium",
            63200492, "9222ed93ef425524ad4be0b083369af8ea8db18455576a6016b154192f4ed38c",
            4970, "741283430f1fa2be5c61717c6f1fe795a7b9f537491927340dd12f90f3b3cc04",
            329, "fe8431d0830a41260379ba7f8813e3dfb515c02684a0663702f45e047e31bba9",
            "CC-BY-4.0", "ARTUR Studio TTS (ppisljar), CC BY 4.0, https://huggingface.co/datasets/ppisljar/artur_studio_tts/", noiseScale: 0.667, noiseW: 0.8),
        Voice("uk_UA-ukrainian_tts-medium", "uk", "Tetiana", "uk/uk_UA/ukrainian_tts/medium",
            76735663, "7920419ac5f6fd8b6450520f24b52ed5a319cb53dd018fbcd71c9e079cbac84f",
            2002, "4e96e72917ca9b94edc77d6ccfee03a73f450ba2fc1ca93c2e562bc014e5aa55",
            267, "ce09d0c9d1d90cdc98d1ea8a4ecbdeb5e937d44593876e4194302c5eabbaad9d",
            "CC0", "OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets", noiseScale: 0.667, noiseW: 0.8, speakerId: 2, notes: [PiperVoiceNote.ModelSpeaker("tetiana", "ukrainian_tts")]),
        Voice("ru_RU-dmitri-medium", "ru", "Dmitri", "ru/ru_RU/dmitri/medium",
            63221984, "9ed9941bac7373f2ec1be36627e0e71a349a59ca5522d4363fd50701db05193a",
            6197, "c3741c9c1558fc38e902fd80d39155c32a7d019d7d17e3a43eac66b7bd3fbe09",
            454, "4da875aca6642bd96f0327705e874cbbcc44bc1790ee1d08b3fc0eb266523e5d",
            "CC-BY-4.0", "OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets", notes: [PiperVoiceNote.BaseModel(PiperCatalog.HifiTts92)]),
        // Welle 3: klassischer Vortragsstil (Hörbuch mit vollständigen Kasusendungen), braucht vokalisierten Text
        Voice("ar_JO-clartts-medium", "ar", "ClArTTS", "ar/ar_JO/clartts/medium",
            63221984, "51b34b7b88800a6c76ec6e7ea9a6f968b7c8a76803ca7cf4410b0fc801bc8a09",
            6064, "45a33261eefcb92547bda8a2dd3b3071dc3be1b55a9bdaed266a0dd2deb189bd",
            546, "68b981cddd95b10f36f71ae395d7c6210d844111073fee309381e1ed023ac1f7",
            "CC-BY-4.0", "ClArTTS – Classical Arabic Text-to-Speech Corpus, CC BY 4.0, https://huggingface.co/datasets/MBZUAI/ClArTTS", notes: [PiperVoiceNote.Audiobook(), PiperVoiceNote.BaseModel(PiperCatalog.Rdh)]),

        // Punkt 13: zweite Stimme je Sprache für den Podcast (möglichst anderes Geschlecht). Stimmen eines Modells mit
        // mehreren Sprechern teilen sich die Dateien (modelKey); gain gleicht die Lautheit an die Hauptstimme der Sprache an
        // (RMS der Hauptstimme ÷ RMS dieser Stimme über denselben Podcast-Dialog, gemessen 02.12.2026; Hauptstimmen bleiben 1).
        Voice("de_DE-kerstin-medium", "de", "Kerstin", "de/de_DE/kerstin/medium",
            63221984, "c56d70475fb99248a20e60dafbcd107475e60d7e01deec18ba65201d288d015d",
            6390, "cf620f4fa16400f7e49d16b08fda3979d50f12d245870c0657e3b2e7ebf05081",
            388, "839e83403012b52b1507510f28da2e782654b25d618aa99cabae5ae1a5e1a3b3",
            "CC-BY-4.0", "OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets", notes: [PiperVoiceNote.BaseModel(PiperCatalog.HifiTts92)],
            gain: 1.08),
        Voice("en_US-kristin-medium", "en", "Kristin", "en/en_US/kristin/medium",
            63531379, "5849957f929cbf720c258f8458692d6103fff2f0e3d3b19c8259474bb06a18d4",
            4968, "5681426d4aead22195de70531eeeeddb46493cfaffc5764b2ea3db73428b651c",
            479, "8c181b1d5f7d8152b914faab941fcbe6b8f0495e63e5189d6f27b8c68c8393fc",
            "Public Domain", "LibriVox (public domain), https://librivox.org; Bryce Beattie, https://brycebeattie.com/files/tts/",
            noiseScale: 0.667, noiseW: 0.8, notes: [PiperVoiceNote.Audiobook()], gain: 0.82),
        Voice("fr_FR-mls_6856-medium", "fr", "MLS 6856", "fr/fr_FR/mls/medium",
            76733750, "0ed223f78466917f2bae05ee90096ce69ab1fdeb251f55590d0e7422d234e162",
            7036, "252b0b0a6e4cc4949e23eccb956f9c779986c32f934f2f7e2191e5fdc2edca61",
            222, "443ca90f1ed8e57d9fb802da6dc19c302d5d9b51ddbfbf27a17f3fb5c37ad154",
            "CC-BY-4.0", "Multilingual LibriSpeech (MLS), CC BY 4.0, http://openslr.org/94/",
            noiseScale: 0.333, noiseW: 0.333, speakerId: 45, notes: [PiperVoiceNote.ModelSpeaker("6856", "fr_FR-mls")],
            modelKey: "fr_FR-mls-medium", gain: 2.31),
        Voice("es_ES-sharvard_f-medium", "es", "Sharvard F", "es/es_ES/sharvard/medium",
            76753841, "234dc4cf0fdb53ccb76b9b2c4d7ef1330364762674c1b78c1b62d8608c528a54",
            6160, "c3d92a576c2fb5ac5120c9feeb6dd09e6577a564e20c75b91981ee1ceb441a90",
            882, "05d80690fb21967f301e69a86c61b3c2320002f941a0d7f9423c805ae653b59f",
            "CC-BY-3.0", "Sharvard Corpus (University of Edinburgh), CC BY 3.0, https://datashare.ed.ac.uk/handle/10283/574",
            speakerId: 1, notes: [PiperVoiceNote.ModelSpeaker("F", "es_ES-sharvard"), PiperVoiceNote.BaseModel(PiperCatalog.HifiTts92)],
            modelKey: "es_ES-sharvard-medium", gain: 1.37),
        Voice("nl_BE-nathalie-medium", "nl", "Nathalie", "nl/nl_BE/nathalie/medium",
            63221984, "2f12aea027806c24a0e9fb00080d2ee4cb0954604cc74e2fcdfe40b5d1015a09",
            6251, "eb3acc456a61317d72c34a5ca97a047e60a6e7b8b31a9b9cb9318d5217374034",
            455, "f3a3d03509b055f587999b26a78813859c926a0a7da67dcc42bf02552ee7b9b4",
            "CC-BY-4.0", "OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets", notes: [PiperVoiceNote.BaseModel(PiperCatalog.HifiTts92)],
            gain: 2.57, accent: AccentFlemish),
        Voice("pl_PL-darkman-medium", "pl", "Darkman", "pl/pl_PL/darkman/medium",
            63221984, "cf757ee307e3a7c23d5d8f69934deab51683d01c1c6be376d3e13146020f1530",
            6133, "1208a7d257daba8d0a421e9f55ec8210db009d785cd4f7e0b0c9936b3168f1a0",
            419, "a2c89d3059a830d47fb0159973088c02ae3a4c7e56235a3abe63b9507340bdab",
            "CC0", "OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets", notes: [PiperVoiceNote.BaseModel(PiperCatalog.Rdh)],
            gain: 1.25),
        Voice("sv_SE-alma-medium", "sv", "Alma", "sv/sv_SE/alma/medium",
            63434611, "f75455eb6afeb1db9e2905d5bd7e4115afcd3710e0d399b6a40981766d32fedc",
            6059, "6924380892f769afa92fc6b28ff91d558690d7fb4e3ef8cbf821cefadc8f38fe",
            462, "3e4347b72a1d396ca0905470094331fee8dd3a9a641a834466cdbf7812df9396",
            "CC-BY-4.0", "NST Swedish (Språkbanken, Nasjonalbiblioteket), https://huggingface.co/yeagersthlm/piper-voice-sv-alma",
            noiseScale: 0.667, noiseW: 0.8, notes: [PiperVoiceNote.TrainedBy("yeagersthlm")], gain: 0.87),
        Voice("no_NO-nvcc_kon-medium", "nb", "NVCC KON", "no/no_NO/nvcc/medium",
            76770227, "3f51702946d9544898440a1a66906155661a9d680ee103130ff68f73360b512e",
            5397, "98410e911e5a9076ac4677a79b08b20f98c54f550c4388e29978f6bafa32b83d",
            268, "309bb60e631d9c826e862bb0f5732eefd9d2fc4a2ca442b8f93fcf69c78cb3bd",
            "CC0", "NVCC (Språkbanken, Nasjonalbiblioteket), CC0, https://www.nb.no/sprakbanken/en/resource-catalogue/oai-nb-no-sbr-75/",
            noiseScale: 0.667, noiseW: 0.5, speakerId: 3, notes: [PiperVoiceNote.ModelSpeaker("KON", "no_NO-nvcc")],
            modelKey: "no_NO-nvcc-medium", lengthScale: 1.3, gain: 12.25),
        Voice("cs_CZ-kasandra-medium", "cs", "Kasandra", "cs/cs_CZ/kasandra/medium",
            63511038, "09d08aa23691ed2d53fb3db242cfe82b189adf9c1812dd5fe928b5789ed76df7",
            3232, "5039f9e49def4f4f8438db031868800a13bf4c6246b62afdb0947f4c5478770e",
            424, "328794737f2a0d0f8111f5c628a9965e9924712e55a0e9f50100f9dd3c34f639",
            "CC-BY-4.0", "Ondřej Šimek, CC BY 4.0, https://huggingface.co/ondrazarici/Cassandra-Kasandra-piper-cz",
            noiseScale: 0.667, noiseW: 0.8, lengthScale: 1.2, gain: 0.71),
        Voice("hu_HU-imre-medium", "hu", "Imre", "hu/hu_HU/imre/medium",
            63221984, "bcec8e6e5404baca0fcaf2895da4d02d414d3340b9f80bd94a2112b5c67061ae",
            6106, "76255f7f3e37ef4f8c10a3685ba1b6727647a002e902fcafa2a0e2ee233a05f1",
            420, "948c1d744bfe1431ad06bcc3aa1e8be2ff275b46c80dda7e8c5d05ae4722bf4c",
            "CC0", "OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets", notes: [PiperVoiceNote.BaseModel(PiperCatalog.Rdh)],
            gain: 1.25),
        Voice("uk_UA-ukrainian_tts_mykyta-medium", "uk", "Mykyta", "uk/uk_UA/ukrainian_tts/medium",
            76735663, "7920419ac5f6fd8b6450520f24b52ed5a319cb53dd018fbcd71c9e079cbac84f",
            2002, "4e96e72917ca9b94edc77d6ccfee03a73f450ba2fc1ca93c2e562bc014e5aa55",
            267, "ce09d0c9d1d90cdc98d1ea8a4ecbdeb5e937d44593876e4194302c5eabbaad9d",
            "CC0", "OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets", noiseScale: 0.667, noiseW: 0.8, speakerId: 1,
            notes: [PiperVoiceNote.ModelSpeaker("mykyta", "ukrainian_tts")], modelKey: "uk_UA-ukrainian_tts-medium", gain: 1.53),
        Voice("ru_RU-denis-medium", "ru", "Denis", "ru/ru_RU/denis/medium",
            63221984, "879bc365cb14d1380e3f5ed6044162ccf54c99f6161871569b7f830aec3ce841",
            6196, "5891b94580ae739a8cdc5d17591db6800333f85164d13599aca893883d99b9eb",
            418, "917110d5056810771fd3daea2644bbadf1341816b7631f2043b33be245903432",
            "CC0", "OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets", notes: [PiperVoiceNote.BaseModel(PiperCatalog.Rdh)],
            gain: 0.90)
    };

    // remoteKey: Name auf Hugging Face, wenn er vom lokalen Schlüssel abweicht (URL-kodiert, z. B. „tug%C3%A3o“).
    // Der lokale Schlüssel bleibt ASCII, weil er Ordner- und Dateiname wird und Pfade mit Nicht-ASCII-Zeichen über
    // die Codepage der Kommandozeile verloren gehen können.
    private static PiperVoiceInfo Voice(string key, string language, string name, string path,
        long modelSize, string modelSha, long configSize, string configSha, long cardSize, string cardSha,
        string license, string attribution, string? remoteKey = null,
        double noiseScale = 0.5, double noiseW = 0.333, int? speakerId = null, PiperVoiceNote[]? notes = null,
        string? modelKey = null, double lengthScale = 1.0, double gain = 1.0, string? accent = null)
    {
        var file = modelKey ?? key;
        var remote = remoteKey ?? file;
        return new(key, language, name,
            new PiperFile(VoicesBase + path + "/" + remote + ".onnx", modelSize, modelSha, file + ".onnx"),
            new PiperFile(VoicesBase + path + "/" + remote + ".onnx.json", configSize, configSha, file + ".onnx.json"),
            new PiperFile(VoicesBase + path + "/MODEL_CARD", cardSize, cardSha, "MODEL_CARD"),
            22050, license, attribution, VoicesTree + path, noiseScale, noiseW, speakerId, notes, modelKey, lengthScale, gain, accent);
    }

    /// <summary>Plattform dieses Rechners („win-x64“, „linux-x64“) oder null, wenn es kein Programm dafür gibt.</summary>
    public static string? CurrentRid =>
        System.Runtime.InteropServices.RuntimeInformation.OSArchitecture != System.Runtime.InteropServices.Architecture.X64
            ? null
            : OperatingSystem.IsWindows() ? "win-x64" : OperatingSystem.IsLinux() ? "linux-x64" : null;

    /// <summary>
    /// Gibt es für dieses System ein Programm (Windows und Linux, je x64)? Sonst bietet die App die Offline-Stimme in
    /// Audio und Video gar nicht an (statt eines ausgegrauten Eintrags) und nennt in den Einstellungen die Systeme.
    /// </summary>
    public static bool IsSupportedOnThisPlatform => EngineFor(CurrentRid) != null;

    /// <summary>Programm für die Plattform (null = nicht verfügbar).</summary>
    public static PiperEngineInfo? EngineFor(string? rid) =>
        rid == null ? null : Engines.FirstOrDefault(e => e.Rid == rid);

    public static PiperVoiceInfo? Voice(string? key) =>
        Voices.FirstOrDefault(v => string.Equals(v.Key, key, StringComparison.Ordinal));

    /// <summary>Andere Stimmen aus demselben Modell (gemeinsame Dateien: Herunterladen und Entfernen gelten für alle).</summary>
    public static IReadOnlyList<PiperVoiceInfo> SharingModel(PiperVoiceInfo voice) =>
        Voices.Where(v => v.Key != voice.Key && string.Equals(v.ModelFolder, voice.ModelFolder, StringComparison.Ordinal)).ToList();

    /// <summary>
    /// Stimmen einer Sprache in der Reihenfolge von <c>Languages/&lt;sprache&gt;/piper-voices.txt</c> (Code „de“ oder
    /// „de-AT“ → „de“); leer, wenn es für die Sprache keine Offline-Stimme gibt.
    /// </summary>
    public static IReadOnlyList<PiperLanguageVoice> VoicesFor(string? language)
    {
        var code = SpeechLanguage.Code(language);
        if (code == null)
            return Array.Empty<PiperLanguageVoice>();
        var result = new List<PiperLanguageVoice>();
        foreach (var line in LanguageData.ReadLines(code, LanguageFileName))
        {
            var parts = line.Split('=', 2, StringSplitOptions.TrimEntries);
            if (parts.Length != 2 || Voice(parts[0]) is not { } voice)
                continue;
            result.Add(new PiperLanguageVoice(voice, string.Equals(parts[1], "female", StringComparison.OrdinalIgnoreCase)));
        }
        return result;
    }

    /// <summary>Sprachen mit mindestens einer Offline-Stimme.</summary>
    public static IReadOnlyList<string> Languages =>
        LanguageData.Languages(LanguageFileName).Where(l => VoicesFor(l).Count > 0).ToList();
}
