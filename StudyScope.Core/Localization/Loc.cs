using System.Collections.Concurrent;
using System.Globalization;
using Jeffijoe.MessageFormat;

namespace StudyScope.Core.Localization;

/// <summary>
/// Setzt Texte mit Platzhaltern im ICU-MessageFormat zusammen, z. B.
/// <c>{count, plural, one {# Folie} other {# Folien}}</c> oder <c>Profil: {name}</c>.
/// Die Pluralregeln stammen aus CLDR (Bibliothek MessageFormat) und richten sich nach der
/// Oberflächensprache (<see cref="CultureInfo.CurrentUICulture"/>), Zahlen nach <see cref="CultureInfo.CurrentCulture"/>.
/// Texte ohne Platzhalter werden direkt aus der Ressourcenklasse gelesen, nicht über diese Klasse.
/// </summary>
public static class Loc
{
    // Ein Formatierer je Sprache; MessageFormatter speichert die zerlegten Muster zwischen.
    // Die Bibliothek sagt nichts über Thread-Sicherheit, daher wird je Instanz gesperrt.
    private static readonly ConcurrentDictionary<string, MessageFormatter> Formatters = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Setzt die Werte in das Muster ein. Namen ohne Wert bleiben als Fehler sichtbar (Ausnahme der Bibliothek).</summary>
    public static string Format(string pattern, params (string Name, object? Value)[] args)
    {
        var values = new Dictionary<string, object?>(args.Length, StringComparer.Ordinal);
        foreach (var (name, value) in args)
            values[name] = value;
        return Format(pattern, values);
    }

    /// <summary>
    /// Aufzählung für die Anzeige (Dateinamen, Themen, Sprachen) mit dem Trenner der Oberflächensprache
    /// (<c>CoreStrings.Common_ListSeparator</c>: „, “, Arabisch „، “). In rechts-nach-links-Oberflächen und bei Einträgen
    /// mit rechts-nach-links-Zeichen wird jeder Eintrag isoliert (U+2068 … U+2069), sonst würfelt die Bidi-Darstellung
    /// Namen wie „الخلية.txt, النبات.txt“ durcheinander. Links-nach-rechts-Texte ohne solche Zeichen bleiben unverändert.
    /// Nur für Anzeigen, nie für Dateinamen oder Prompts.
    /// </summary>
    public static string List(IEnumerable<string?> items)
    {
        var list = items.Where(i => !string.IsNullOrEmpty(i)).Select(i => i!).ToList();
        var isolate = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft || list.Any(ContainsRightToLeft);
        var separator = StudyScope.Core.Resources.CoreStrings.Common_ListSeparator;
        return string.Join(separator, isolate ? list.Select(i => "\u2068" + i + "\u2069") : list);
    }

    private static bool ContainsRightToLeft(string text)
    {
        foreach (var c in text)
            if (c is >= '\u0590' and <= '\u08FF' or >= '\uFB1D' and <= '\uFDFF' or >= '\uFE70' and <= '\uFEFF')
                return true;
        return false;
    }

    /// <summary>Wie <see cref="Format(string, ValueTuple{string, object}[])"/>, mit Werten als Wörterbuch.</summary>
    public static string Format(string pattern, IReadOnlyDictionary<string, object?> values)
    {
        if (string.IsNullOrEmpty(pattern))
            return string.Empty;

        var culture = PluralCulture(CultureInfo.CurrentUICulture);
        var formatter = Formatters.GetOrAdd(culture.Name, _ => new MessageFormatter(culture: culture));
        lock (formatter)
            return formatter.FormatMessage(pattern, values);
    }

    /// <summary>
    /// Kultur für die Pluralregeln. Neutrales „pt“ ist in StudyScope europäisches Portugiesisch (Entscheidung C);
    /// CLDR führt unter „pt“ aber die brasilianischen Regeln (0 → one, „0 ficheiro“), daher gelten die von pt-PT.
    /// </summary>
    internal static CultureInfo PluralCulture(CultureInfo culture) =>
        culture.Name.Equals("pt", StringComparison.OrdinalIgnoreCase) ? CultureInfo.GetCultureInfo("pt-PT") : culture;
}
