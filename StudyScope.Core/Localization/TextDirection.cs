using System.Globalization;

namespace StudyScope.Core.Localization;

/// <summary>
/// Schreibrichtung gespeicherter Inhalte (Ergebnissprache als Code, z. B. „ar“, „en“). Inhalte richten sich nach ihrer
/// eigenen Sprache, nicht nach der Oberfläche: Eine arabische Präsentation steht auch in deutscher Oberfläche von rechts
/// nach links, eine englische Antwort in arabischer Oberfläche von links nach rechts. Ohne Angabe (ältere Daten) erbt
/// der Inhalt die Richtung der Oberfläche (<c>null</c> → kein <c>dir</c>-Attribut).
/// </summary>
public static class TextDirection
{
    /// <summary>„rtl“/„ltr“ für das <c>dir</c>-Attribut, <c>null</c> ohne bzw. mit unbekanntem Code (Richtung der Umgebung).</summary>
    public static string? Of(string? languageCode) =>
        Culture(languageCode) is { } culture ? CultureScope.Direction(culture) : null;

    /// <summary>
    /// Ob der Inhalt von rechts nach links läuft; ohne bzw. mit unbekanntem Code gilt die Oberfläche
    /// (<see cref="CultureInfo.CurrentUICulture"/>).
    /// </summary>
    public static bool IsRightToLeft(string? languageCode) =>
        (Culture(languageCode) ?? CultureInfo.CurrentUICulture).TextInfo.IsRightToLeft;

    /// <summary>Ob die Oberfläche von rechts nach links läuft (Navigation, Pfeiltasten, Tastenhinweise).</summary>
    public static bool UiIsRightToLeft => CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft;

    /// <summary>
    /// Pfeiltaste in ihrer logischen Bedeutung: Bei rechts-nach-links-Oberfläche zeigt „→“ (ArrowRight) zurück und
    /// „←“ (ArrowLeft) weiter – wie die gespiegelten Knöpfe. Andere Tasten bleiben unverändert.
    /// Mediensteuerung (Audio, Video) wird nicht gespiegelt und nutzt diese Umrechnung nicht.
    /// </summary>
    public static string LogicalArrowKey(string key, bool rightToLeft) => !rightToLeft ? key : key switch
    {
        "ArrowLeft" => "ArrowRight",
        "ArrowRight" => "ArrowLeft",
        _ => key
    };

    /// <summary>Tastenhinweis für „zurück“ bzw. „weiter“ in der Richtung der Oberfläche („←“/„→“, gespiegelt bei RTL).</summary>
    public static string BackArrow(bool rightToLeft) => rightToLeft ? "→" : "←";

    /// <inheritdoc cref="BackArrow"/>
    public static string NextArrow(bool rightToLeft) => rightToLeft ? "←" : "→";

    private static CultureInfo? Culture(string? languageCode)
    {
        if (string.IsNullOrWhiteSpace(languageCode)) return null;
        try
        {
            var culture = CultureInfo.GetCultureInfo(languageCode.Trim());
            return culture.Name.Length > 0 ? culture : null;
        }
        catch (CultureNotFoundException)
        {
            return null;
        }
    }
}
