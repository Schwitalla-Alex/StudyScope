using System.Globalization;

namespace StudyScope.Core.Localization;

/// <summary>
/// Oberflächensprache: welche Sprachen es gibt, welche gilt und wie sie gesetzt wird.
/// Die Liste ergibt sich aus den Satellitenassemblies neben der App (Ordner je Kultur mit
/// <c>&lt;Assembly&gt;.resources.dll</c>), eine neue Sprache braucht daher keine Codeänderung.
/// </summary>
public static class UiLanguage
{
    /// <summary>Sprache der neutralen Ressourcen (Original der Texte).</summary>
    public const string NeutralLanguage = "de";

    /// <summary>Rückfall, wenn die Systemsprache nicht unterstützt wird.</summary>
    public const string FallbackLanguage = "en";

    /// <summary>Einstellungswert „wie das System“.</summary>
    public const string SystemSetting = "system";

    /// <summary>Umgebungsvariable, die die Oberflächensprache für Tests und Prüfungen erzwingt (z. B. „en“).</summary>
    public const string OverrideVariable = "STUDYSCOPE_UI_CULTURE";

    /// <summary>
    /// Vorhandene Sprachen: die neutrale Sprache plus jede Kultur, für die neben <paramref name="baseDirectory"/>
    /// ein Ordner mit <c>&lt;assemblyName&gt;.resources.dll</c> liegt. Sortiert nach Kulturname.
    /// </summary>
    public static IReadOnlyList<string> AvailableCultures(string baseDirectory, string assemblyName)
    {
        var result = new SortedSet<string>(StringComparer.OrdinalIgnoreCase) { NeutralLanguage };
        if (!Directory.Exists(baseDirectory))
            return result.ToList();

        foreach (var dir in Directory.EnumerateDirectories(baseDirectory))
        {
            var name = Path.GetFileName(dir);
            if (TryGetCulture(name) is not { } culture)
                continue;
            if (File.Exists(Path.Combine(dir, assemblyName + ".resources.dll")))
                result.Add(culture.Name);
        }
        return result.ToList();
    }

    /// <summary>
    /// Bestimmt die Kultur aus der Einstellung: ein Kulturname, wenn er (oder seine Sprache) vorhanden ist,
    /// sonst bei „system“, leer oder unbekannt die Systemsprache, falls vorhanden, sonst <see cref="FallbackLanguage"/>
    /// bzw. die neutrale Sprache, wenn es nur diese gibt.
    /// </summary>
    public static CultureInfo Resolve(string? setting, CultureInfo installed, IReadOnlyCollection<string> available)
    {
        if (!string.IsNullOrWhiteSpace(setting)
            && !string.Equals(setting.Trim(), SystemSetting, StringComparison.OrdinalIgnoreCase)
            && Match(TryGetCulture(setting.Trim()), available) is { } chosen)
            return chosen;

        if (Match(installed, available) is { } system)
            return system;

        return CultureInfo.GetCultureInfo(
            available.Contains(FallbackLanguage, StringComparer.OrdinalIgnoreCase) ? FallbackLanguage : NeutralLanguage);
    }

    /// <summary>Setzt Oberflächen- und Formatkultur für den aktuellen und alle künftigen Threads.</summary>
    public static void Apply(CultureInfo culture)
    {
        ApplyDefaults(culture);
        CultureInfo.CurrentUICulture = culture;
        CultureInfo.CurrentCulture = culture;
    }

    /// <summary>
    /// Setzt nur die Vorgabe für alle Threads, nicht die Kultur des aktuellen Ablaufs. So beim Start der App: Eine
    /// ausdrücklich gesetzte Kultur bliebe im Ausführungskontext des Hauptthreads hängen, alle Ereignisse der
    /// Oberfläche übernähmen ihn, und ein späterer Sprachwechsel (<see cref="Apply"/>) wirkte nur bis zum Ende des
    /// jeweiligen Ereignisses. Ohne ausdrückliche Kultur lesen alle Abläufe die Vorgabe.
    /// </summary>
    public static void ApplyDefaults(CultureInfo culture)
    {
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        CultureInfo.DefaultThreadCurrentCulture = culture;
    }

    /// <summary>
    /// Anzeigename einer Sprache in ihr selbst, mit großem Anfangsbuchstaben („Deutsch“, „English“, „Français“) –
    /// so findet jeder seine Sprache, auch wenn er die aktuelle Oberfläche nicht lesen kann.
    /// </summary>
    public static string NativeName(string cultureName)
    {
        var culture = TryGetCulture(cultureName);
        if (culture == null) return cultureName;
        // Neutrales „zh“ ist hier vereinfachtes Chinesisch (Entscheidung D) – so heißt es auch in der Auswahl
        if (culture.Name == "zh") culture = CultureInfo.GetCultureInfo("zh-Hans");
        var name = culture.NativeName;
        return name.Length == 0 ? cultureName : culture.TextInfo.ToUpper(name[0]) + name[1..];
    }

    /// <summary>
    /// Passt die Kultur an die vorhandenen Sprachen an: genau vorhanden (de-AT, wenn es de-AT gibt),
    /// sonst die Sprache (de-AT → de). Bei der Sprache bleibt die regionale Formatkultur erhalten.
    /// </summary>
    private static CultureInfo? Match(CultureInfo? culture, IReadOnlyCollection<string> available)
    {
        if (culture == null || string.IsNullOrEmpty(culture.Name))
            return null;
        // Nur vereinfachtes Chinesisch (Entscheidung D): traditionelle Systeme (zh-TW, zh-HK, zh-MO, zh-Hant) → Englisch;
        // 中文（简体） lässt sich von Hand wählen
        if (IsTraditionalChinese(culture))
            return null;
        if (available.Contains(culture.Name, StringComparer.OrdinalIgnoreCase))
            return culture;
        return available.Contains(culture.TwoLetterISOLanguageName, StringComparer.OrdinalIgnoreCase) ? culture : null;
    }

    /// <summary>Kultur des traditionellen Chinesisch (zh-Hant und alle Regionen darunter).</summary>
    public static bool IsTraditionalChinese(CultureInfo culture)
    {
        for (var c = culture; !string.IsNullOrEmpty(c.Name); c = c.Parent)
            if (string.Equals(c.Name, "zh-Hant", StringComparison.OrdinalIgnoreCase)
                || c.Name is "zh-TW" or "zh-HK" or "zh-MO" or "zh-CHT")
                return true;
        return false;
    }

    private static CultureInfo? TryGetCulture(string name)
    {
        try
        {
            var culture = CultureInfo.GetCultureInfo(name, predefinedOnly: true);
            return string.IsNullOrEmpty(culture.Name) ? null : culture;
        }
        catch (CultureNotFoundException)
        {
            return null;
        }
    }
}
