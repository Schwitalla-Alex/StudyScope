using System.Text;

namespace StudyScope.Core.Common;

/// <summary>
/// Prüfung und Darstellung einer IBAN (ISO 13616) für die Spendenangaben: Länderlänge des SEPA-Raums und
/// Prüfziffer nach Modulo 97 – so fällt ein Tippfehler in <c>donation.json</c> beim Testen auf.
/// </summary>
public static class Iban
{
    /// <summary>IBAN-Längen der Länder im SEPA-Raum (Überweisung ohne BIC).</summary>
    private static readonly Dictionary<string, int> Lengths = new(StringComparer.Ordinal)
    {
        ["AD"] = 24, ["AL"] = 28, ["AT"] = 20, ["BE"] = 16, ["BG"] = 22, ["CH"] = 21, ["CY"] = 28, ["CZ"] = 24,
        ["DE"] = 22, ["DK"] = 18, ["EE"] = 20, ["ES"] = 24, ["FI"] = 18, ["FR"] = 27, ["GB"] = 22, ["GI"] = 23,
        ["GR"] = 27, ["HR"] = 21, ["HU"] = 28, ["IE"] = 22, ["IS"] = 26, ["IT"] = 27, ["LI"] = 21, ["LT"] = 20,
        ["LU"] = 20, ["LV"] = 21, ["MC"] = 27, ["MD"] = 24, ["ME"] = 22, ["MK"] = 19, ["MT"] = 31, ["NL"] = 18,
        ["NO"] = 15, ["PL"] = 28, ["PT"] = 25, ["RO"] = 24, ["RS"] = 22, ["SE"] = 24, ["SI"] = 19, ["SK"] = 24,
        ["SM"] = 27, ["VA"] = 22
    };

    /// <summary>Ohne Leerzeichen, in Großbuchstaben (Form zum Kopieren und Prüfen).</summary>
    public static string Compact(string? iban) =>
        new string((iban ?? string.Empty).Where(c => !char.IsWhiteSpace(c)).ToArray()).ToUpperInvariant();

    /// <summary>In Vierergruppen zur Anzeige („DE95 7635 …“).</summary>
    public static string Format(string? iban)
    {
        var compact = Compact(iban);
        var sb = new StringBuilder(compact.Length + compact.Length / 4);
        for (var i = 0; i < compact.Length; i++)
        {
            if (i > 0 && i % 4 == 0) sb.Append(' ');
            sb.Append(compact[i]);
        }
        return sb.ToString();
    }

    /// <summary>Gültige IBAN eines SEPA-Landes: richtige Länge, nur Buchstaben/Ziffern, Prüfziffer (Modulo 97 = 1).</summary>
    public static bool IsValid(string? iban)
    {
        var compact = Compact(iban);
        if (compact.Length < 5) return false;
        if (!Lengths.TryGetValue(compact[..2], out var length) || compact.Length != length) return false;
        if (!char.IsAsciiDigit(compact[2]) || !char.IsAsciiDigit(compact[3])) return false;
        if (!compact.All(char.IsAsciiLetterOrDigit)) return false;

        // Ländercode und Prüfziffern ans Ende, Buchstaben als Zahlen (A = 10 … Z = 35), stückweise Rest bilden
        var rearranged = compact[4..] + compact[..4];
        var remainder = 0;
        foreach (var c in rearranged)
        {
            var value = char.IsAsciiDigit(c) ? c - '0' : c - 'A' + 10;
            remainder = value >= 10 ? (remainder * 100 + value) % 97 : (remainder * 10 + value) % 97;
        }
        return remainder == 1;
    }
}
