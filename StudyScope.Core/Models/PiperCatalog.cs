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
/// <param name="Attribution">Pflichtangabe bzw. Herkunft für Lizenzhinweise.</param>
/// <param name="NoiseScale">Empfohlene Einstellung aus der Stimmkonfiguration (<c>inference.noise_scale</c>).</param>
/// <param name="NoiseW">Empfohlene Einstellung aus der Stimmkonfiguration (<c>inference.noise_w</c>).</param>
public sealed record PiperVoiceInfo(string Key, string Language, string Name, PiperFile Model, PiperFile Config, PiperFile ModelCard,
    int SampleRate, string License, string Attribution, string SourceUrl, double NoiseScale, double NoiseW)
{
    public long DownloadSize => Model.Size + Config.Size + ModelCard.Size;
    public IEnumerable<PiperFile> Files => new[] { Model, Config, ModelCard };
}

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
    public const string EngineVersion = "1.8.0+d82a3ca.2";

    /// <summary>Dateiname-Teil des Releases (ohne „+“).</summary>
    public const string EngineFileVersion = "1.8.0-d82a3ca.2";

    public const string EngineReleaseUrl = "https://github.com/Schwitalla-Alex/StudyScope/releases/tag/piper-engine-1.8.0%2Bd82a3ca.2";

    private const string EngineDownloadBase = "https://github.com/Schwitalla-Alex/StudyScope/releases/download/piper-engine-1.8.0%2Bd82a3ca.2/";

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
    public static readonly IReadOnlyList<string> AllowedLicenses = new[] { "CC0", "Public Domain", "CC-BY-4.0", "MIT" };

    public static IReadOnlyList<PiperEngineInfo> Engines { get; } = new[]
    {
        // Größe und SHA-256 aus SHA256SUMS.txt des veröffentlichten Releases (30.11.2026, = GitHub-Digest)
        new PiperEngineInfo(EngineVersion, "win-x64",
            new PiperFile(EngineDownloadBase + "piper-engine-" + EngineFileVersion + "-win-x64.zip",
                5778258, "1896be61c77deb821f8554142a9d757aa9bc7e686beedb4996790a6bc00aac76", "piper-engine-" + EngineFileVersion + "-win-x64.zip"),
            "piper_exe.exe"),
        new PiperEngineInfo(EngineVersion, "linux-x64",
            new PiperFile(EngineDownloadBase + "piper-engine-" + EngineFileVersion + "-linux-x64.tar.gz",
                9132433, "83c46f96b9fba30c6460d8b4d380d15b290d56f6a152db09512fb925022c28f7", "piper-engine-" + EngineFileVersion + "-linux-x64.tar.gz"),
            "piper_exe", LinuxMinimumGlibc)
    };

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
            "CC0", "OHF-Voice voice-datasets, https://github.com/OHF-Voice/voice-datasets")
    };

    private static PiperVoiceInfo Voice(string key, string language, string name, string path,
        long modelSize, string modelSha, long configSize, string configSha, long cardSize, string cardSha,
        string license, string attribution) =>
        new(key, language, name,
            new PiperFile(VoicesBase + path + "/" + key + ".onnx", modelSize, modelSha, key + ".onnx"),
            new PiperFile(VoicesBase + path + "/" + key + ".onnx.json", configSize, configSha, key + ".onnx.json"),
            new PiperFile(VoicesBase + path + "/MODEL_CARD", cardSize, cardSha, "MODEL_CARD"),
            22050, license, attribution, VoicesTree + path, 0.5, 0.333);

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
