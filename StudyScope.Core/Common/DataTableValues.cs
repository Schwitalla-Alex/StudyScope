using System.Globalization;
using System.Text.RegularExpressions;
using StudyScope.Core.Localization;

namespace StudyScope.Core.Common;

/// <summary>Erkannte Art einer Tabellenspalte, bestimmt die Sortierung.</summary>
public enum DataTableColumnKind
{
    Text,
    Number,
    Date
}

/// <summary>
/// Erkennt Zahlen und Datumsangaben in Tabellenzellen, gemeinsam für die Sortierung der Ansicht, den Excel-Export und
/// die HTML-Berichte. Zahlen: Dezimalkomma oder -punkt, Tausendergruppen mit Punkt, Komma, Apostroph oder (schmalem)
/// Leerzeichen. Monatsnamen: Deutsch und Englisch fest, dazu die Namen der Sprachen unter <c>Core/Languages</c> aus
/// <see cref="CultureInfo"/> (mehrdeutige Namen wie „listopad“ – cs November, hr Oktober – entfallen). Zeitwörter
/// („v. Chr.“, „Jh.“, „um“, „bis“) stehen je Sprache in <c>Languages/&lt;sprache&gt;/dates.txt</c> und gelten gemeinsam.
/// </summary>
public static partial class DataTableValues
{
    private static readonly string[] Months =
    {
        "januar", "februar", "märz", "april", "mai", "juni", "juli", "august", "september", "oktober", "november", "dezember"
    };

    private static readonly Dictionary<string, int> MonthLookup = BuildMonthLookup();

    private static Dictionary<string, int> BuildMonthLookup()
    {
        var lookup = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < Months.Length; i++)
        {
            lookup[Months[i]] = i + 1;
            lookup[Months[i][..3]] = i + 1;
        }

        lookup["jänner"] = 1;
        lookup["maerz"] = 3;
        lookup["mrz"] = 3;
        lookup["sept"] = 9;
        foreach (var (name, month) in new[] { ("january", 1), ("february", 2), ("march", 3), ("may", 5), ("june", 6), ("july", 7), ("october", 10), ("december", 12), ("mar", 3), ("oct", 10), ("dec", 12) })
            lookup[name] = month;

        // Weitere Sprachen: Monatsnamen (auch Genitiv wie polnisch „lipca“) und Abkürzungen aus der Kultur. Deutsch und
        // Englisch haben Vorrang; ein Name, der in zwei Sprachen verschiedene Monate meint, wird nicht erkannt.
        var fixedNames = new HashSet<string>(lookup.Keys, StringComparer.OrdinalIgnoreCase);
        var ambiguous = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var language in LanguageData.Languages(LanguageData.InfoFileName))
        {
            if (language is "de" or "en") continue;
            foreach (var (name, month) in CultureMonthNames(language))
            {
                if (fixedNames.Contains(name) || ambiguous.Contains(name)) continue;
                if (lookup.TryGetValue(name, out var known) && known != month)
                {
                    lookup.Remove(name);
                    ambiguous.Add(name);
                    continue;
                }
                lookup[name] = month;
            }
        }
        return lookup;
    }

    private static IEnumerable<(string Name, int Month)> CultureMonthNames(string language)
    {
        DateTimeFormatInfo format;
        try
        {
            format = CultureInfo.GetCultureInfo(language).DateTimeFormat;
        }
        catch (CultureNotFoundException)
        {
            yield break;
        }
        // Ohne Kulturdaten (Globalisierung invariant) liefert .NET englische Namen – dann nichts übernehmen
        if (format.MonthNames.SequenceEqual(CultureInfo.InvariantCulture.DateTimeFormat.MonthNames)) yield break;

        foreach (var names in new[] { format.MonthNames, format.MonthGenitiveNames, format.AbbreviatedMonthNames, format.AbbreviatedMonthGenitiveNames })
        {
            for (var i = 0; i < 12 && i < names.Length; i++)
            {
                var name = names[i].Trim().TrimEnd('.').ToLowerInvariant();
                if (name.Length >= 3 && name.All(char.IsLetter))
                    yield return (name, i + 1);
            }
        }
    }

    // ---------------- Zeitwörter aus Languages/<sprache>/dates.txt ----------------

    /// <summary>Datei mit den Zeitwörtern je Sprache.</summary>
    public const string DateWordsFileName = "dates.txt";

    private static readonly Dictionary<string, List<string>> DateWords = LoadDateWords();

    private static Dictionary<string, List<string>> LoadDateWords()
    {
        var words = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        foreach (var language in LanguageData.Languages(DateWordsFileName))
        {
            foreach (var line in LanguageData.ReadLines(language, DateWordsFileName))
            {
                var eq = line.IndexOf('=');
                if (eq <= 0) continue;
                var key = line[..eq].Trim();
                if (!words.TryGetValue(key, out var list)) words[key] = list = new List<string>();
                foreach (var entry in line[(eq + 1)..].Split('|'))
                {
                    var word = entry.Trim().ToLowerInvariant();
                    if (word.Length > 0 && !list.Contains(word)) list.Add(word);
                }
            }
        }
        return words;
    }

    /// <summary>
    /// Alternative der Wörter einer Art als Regex: Leerzeichen → beliebiger Leerraum, Punkt am Ende optional,
    /// Wortgrenze an Buchstaben-Enden; längere Wörter zuerst. Ohne Wörter ein Muster, das nie trifft.
    /// </summary>
    private static string WordPattern(string kind)
    {
        if (!DateWords.TryGetValue(kind, out var list) || list.Count == 0) return "(?!)";
        return "(?:" + string.Join("|", list.OrderByDescending(w => w.Length).Select(w =>
        {
            var pattern = Regex.Escape(w).Replace(@"\ ", @"\s*");
            if (pattern.EndsWith(@"\.", StringComparison.Ordinal)) pattern += "?";
            if (char.IsLetter(w[0])) pattern = @"\b" + pattern;
            if (char.IsLetter(w[^1])) pattern += @"\b";
            return pattern;
        })) + ")";
    }

    private const RegexOptions DateOptions = RegexOptions.CultureInvariant;

    private static readonly Regex BeforeChristRegex = new(WordPattern("before"), DateOptions);
    private static readonly Regex AfterChristRegex = new(WordPattern("after"), DateOptions);
    private static readonly Regex DatePrefixRegex = new($@"^(?:{WordPattern("prefix")}\s+)+", DateOptions);
    private static readonly Regex CenturyRegex = new($@"^(?<c>\d{{1,2}})(?:\.|\p{{L}}{{1,3}}\.?)?\s*{WordPattern("century")}", DateOptions);
    // Jahreszahl allein, optional mit Zeitraum dahinter („1914–1918“, „1914 bis 1918“)
    private static readonly Regex YearOnlyRegex = new($@"^(?<y>\d{{1,4}})\s*(?:(?:[-–—]|{WordPattern("range")})\s*\d{{1,4}}\s*)?$", DateOptions);
    // „14. Juli 1789“, „14 juillet 1789“, „14 de julio de 1789“, „Juli 1789“
    private static readonly Regex MonthNameDateRegex = new(
        $@"^(?:(?<d>\d{{1,2}})\.?\s*)?(?:{WordPattern("filler")}\s+)?(?<mon>\p{{L}}{{3,12}}\.?)\s+(?:{WordPattern("filler")}\s+)?(?<y>\d{{1,4}})\b", DateOptions);

    private static Regex BeforeChrist() => BeforeChristRegex;
    private static Regex AfterChrist() => AfterChristRegex;
    private static Regex DatePrefix() => DatePrefixRegex;
    private static Regex Century() => CenturyRegex;
    private static Regex YearOnly() => YearOnlyRegex;
    private static Regex MonthNameDate() => MonthNameDateRegex;

    /// <summary>
    /// Art einer Spalte: Zahl, wenn alle nicht leeren Werte Zahlen sind (auch mit Einheit/Prozent);
    /// Datum, wenn alle Datumsangaben sind; sonst Text.
    /// </summary>
    public static DataTableColumnKind DetectKind(IEnumerable<string?> values)
    {
        var filled = values.Select(v => (v ?? string.Empty).Trim()).Where(v => v.Length > 0).ToList();
        if (filled.Count == 0)
            return DataTableColumnKind.Text;
        if (filled.All(v => TryParseSortNumber(v, out _)))
            return DataTableColumnKind.Number;
        if (filled.All(v => TryParseDateKey(v, out _)))
            return DataTableColumnKind.Date;
        return DataTableColumnKind.Text;
    }

    /// <summary>Sortierschlüssel eines Werts für eine Spalte der Art <paramref name="kind"/> (null bei Text oder ungültig).</summary>
    public static double? SortKey(string? value, DataTableColumnKind kind) => kind switch
    {
        DataTableColumnKind.Number when TryParseSortNumber(value, out var n) => n,
        DataTableColumnKind.Date when TryParseDateKey(value, out var d) => d,
        _ => null
    };

    // ---------------- Zahlen ----------------

    /// <summary>
    /// Reine Zahl ohne Einheit, die sich eindeutig lesen lässt (für den Excel-Export): „42“, „-3,5“, „0.25“, „1.234,5“.
    /// Mehrdeutiges wie „1.234“ (Tausender oder Dezimal?) und Werte mit führender Null („007“) bleiben Text.
    /// </summary>
    public static bool TryParseStrictNumber(string? text, out double value)
    {
        value = 0;
        var t = (text ?? string.Empty).Trim().Replace('−', '-');
        if (t.Length == 0 || t.Length > 20)
            return false;

        if (StrictPlainNumber().IsMatch(t))
        {
            var digits = t.TrimStart('-', '+');
            if (digits.Length > 1 && digits[0] == '0' && digits[1] != '.' && digits[1] != ',')
                return false;

            // „1.234“ wäre im Deutschen 1234, im Englischen 1,234 → nicht als Zahl ausgeben
            if (AmbiguousThousands().IsMatch(t))
                return false;

            return double.TryParse(t.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        if (GermanGroupedNumber().IsMatch(t))
            return double.TryParse(t.Replace(".", string.Empty).Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value);

        return false;
    }

    /// <summary>
    /// Zahl für die Sortierung, auch mit Währung, Einheit oder Prozentzeichen („3,5 %“, „12 kg“, „1.200 €“, „5 Mio.“).
    /// </summary>
    public static bool TryParseSortNumber(string? text, out double value)
    {
        value = 0;
        var t = (text ?? string.Empty).Trim().Replace('−', '-').Replace(' ', ' ').Replace(' ', ' ');
        if (t.Length == 0)
            return false;

        var match = LenientNumber().Match(t);
        if (!match.Success)
            return false;

        var rest = match.Groups["rest"].Value.Trim();
        if (rest.Length > 15 || rest.Any(char.IsDigit))
            return false;

        // Jahresangaben wie „500 v. Chr.“ oder „19. Jh.“ sind Datumsangaben, keine Zahlen
        var lowerRest = rest.ToLowerInvariant();
        if (BeforeChrist().IsMatch(lowerRest) || AfterChrist().IsMatch(lowerRest) || Century().IsMatch("1. " + lowerRest))
            return false;

        return TryParseNumberPart(match.Groups["num"].Value, out value);
    }

    private static bool TryParseNumberPart(string part, out double value)
    {
        value = 0;
        var s = part.Replace(" ", string.Empty).Replace("'", string.Empty).Replace("’", string.Empty);
        var negative = s.StartsWith('-');
        s = s.TrimStart('-', '+');
        if (s.Length == 0 || !char.IsDigit(s[0]))
            return false;

        // Nur echte Zahlschreibweisen (Tausendergruppen zu je 3 Ziffern), damit „14.07.1789“ keine Zahl ist
        if (!NumberShape().IsMatch(s.TrimEnd('.')))
            return false;

        var lastDot = s.LastIndexOf('.');
        var lastComma = s.LastIndexOf(',');
        string normalized;
        if (lastDot >= 0 && lastComma >= 0)
        {
            // Das zuletzt stehende Zeichen ist das Dezimaltrennzeichen
            normalized = lastComma > lastDot
                ? s.Replace(".", string.Empty).Replace(',', '.')
                : s.Replace(",", string.Empty);
        }
        else if (lastComma >= 0)
        {
            normalized = s.Count(c => c == ',') > 1 ? s.Replace(",", string.Empty) : s.Replace(',', '.');
        }
        else if (lastDot >= 0)
        {
            normalized = s.Count(c => c == '.') > 1 || DotThousands().IsMatch(s) ? s.Replace(".", string.Empty) : s;
        }
        else
        {
            normalized = s;
        }

        normalized = normalized.TrimEnd('.');
        if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
            return false;

        if (negative) value = -value;
        return true;
    }

    // ---------------- Datumsangaben ----------------

    /// <summary>
    /// Sortierschlüssel einer Datumsangabe (Jahr mit Bruchteil für Monat/Tag). Erkennt „14.07.1789“, „1789-07-14“,
    /// „Juli 1789“, „14. Juli 1789“, „07/1789“, „1789“, „um 1800“, „1914–1918“, „500 v. Chr.“ und „19. Jh.“.
    /// </summary>
    public static bool TryParseDateKey(string? text, out double key)
    {
        key = 0;
        var t = (text ?? string.Empty).Trim().Replace(' ', ' ').Replace(' ', ' ').ToLowerInvariant();
        if (t.Length == 0 || t.Length > 60)
            return false;

        if (CjkText.ContainsCjk(t))
            return TryParseCjkDateKey(t, out key);

        var beforeChrist = BeforeChrist().IsMatch(t);
        t = BeforeChrist().Replace(t, " ");
        t = AfterChrist().Replace(t, " ");
        t = DatePrefix().Replace(t, string.Empty).Trim();

        double? year = null;
        double fraction = 0;
        Match m;

        if ((m = NumericDate().Match(t)).Success)
        {
            if (!TryDate(m.Groups["y"].Value, m.Groups["m"].Value, m.Groups["d"].Value, out year, out fraction)) return false;
        }
        else if ((m = IsoDate().Match(t)).Success)
        {
            if (!TryDate(m.Groups["y"].Value, m.Groups["m"].Value, m.Groups["d"].Value, out year, out fraction)) return false;
        }
        else if ((m = MonthNameDate().Match(t)).Success && MonthLookup.TryGetValue(m.Groups["mon"].Value.TrimEnd('.'), out var month))
        {
            var day = m.Groups["d"].Success ? m.Groups["d"].Value : "1";
            if (!TryDate(m.Groups["y"].Value, month.ToString(CultureInfo.InvariantCulture), day, out year, out fraction)) return false;
        }
        else if ((m = MonthYear().Match(t)).Success)
        {
            if (!TryDate(m.Groups["y"].Value, m.Groups["m"].Value, "1", out year, out fraction)) return false;
        }
        else if ((m = Century().Match(t)).Success)
        {
            var century = int.Parse(m.Groups["c"].Value, CultureInfo.InvariantCulture);
            if (century is < 1 or > 30) return false;
            year = (century - 1) * 100;
        }
        else if ((m = YearOnly().Match(t)).Success)
        {
            year = int.Parse(m.Groups["y"].Value, CultureInfo.InvariantCulture);
        }
        else
        {
            return false;
        }

        if (year == null)
            return false;

        key = beforeChrist ? -year.Value + fraction : year.Value + fraction;
        return true;
    }

    private static bool TryDate(string y, string m, string d, out double? year, out double fraction)
    {
        year = null;
        fraction = 0;
        if (!int.TryParse(y, NumberStyles.None, CultureInfo.InvariantCulture, out var yy) ||
            !int.TryParse(m, NumberStyles.None, CultureInfo.InvariantCulture, out var mm) ||
            !int.TryParse(d, NumberStyles.None, CultureInfo.InvariantCulture, out var dd))
            return false;

        if (mm is < 1 or > 12 || dd is < 1 or > 31)
            return false;

        year = yy;
        fraction = ((mm - 1) * 31 + (dd - 1)) / 400.0;
        return true;
    }

    /// <summary>
    /// Chinesische/japanische Datumsformen (gleiche Schriftzeichen in beiden Sprachen, als feste Muster – die Präfixe
    /// 公元前/紀元前 passen nicht ins Wortformat von <c>dates.txt</c>): „2026年12月1日“, „1789年7月“, „1789年“,
    /// „1980年代“, „19世纪“/„19世紀“, „公元前500年“/„紀元前500年“, „公元1066年“, „西暦2026年“, „约1800年“/„1800年左右“.
    /// </summary>
    private static bool TryParseCjkDateKey(string t, out double key)
    {
        key = 0;
        t = CjkApprox().Replace(t, string.Empty).Trim();
        var beforeChrist = false;
        var era = CjkEra().Match(t);
        if (era.Success)
        {
            beforeChrist = era.Value.EndsWith('前');
            t = t[era.Length..].Trim();
        }

        double? year = null;
        double fraction = 0;
        Match m;
        if ((m = CjkFullDate().Match(t)).Success)
        {
            if (!TryDate(m.Groups["y"].Value, m.Groups["m"].Value, m.Groups["d"].Success ? m.Groups["d"].Value : "1", out year, out fraction)) return false;
        }
        else if ((m = CjkCentury().Match(t)).Success)
        {
            var century = int.Parse(m.Groups["c"].Value, CultureInfo.InvariantCulture);
            if (century is < 1 or > 30) return false;
            year = (century - 1) * 100;
        }
        else if ((m = CjkYear().Match(t)).Success)
        {
            year = int.Parse(m.Groups["y"].Value, CultureInfo.InvariantCulture);
        }
        else
        {
            return false;
        }

        key = beforeChrist ? -year!.Value + fraction : year!.Value + fraction;
        return true;
    }

    [GeneratedRegex(@"^(?:大约|大約|约|約|およそ)|(?:左右|前后|前後|頃|ごろ)$")]
    private static partial Regex CjkApprox();

    [GeneratedRegex(@"^(?:公元前|纪元前|紀元前|公元|西元|紀元|纪元|西暦)")]
    private static partial Regex CjkEra();

    [GeneratedRegex(@"^(?<y>\d{1,4})\s*年\s*(?<m>\d{1,2})\s*月(?:\s*(?<d>\d{1,2})\s*日)?")]
    private static partial Regex CjkFullDate();

    [GeneratedRegex(@"^(?:第\s*)?(?<c>\d{1,2})\s*(?:世纪|世紀)")]
    private static partial Regex CjkCentury();

    [GeneratedRegex(@"^(?<y>\d{1,4})\s*年(?:代)?(?:\s*[-–—~〜至到]\s*\d{1,4}\s*年?)?$")]
    private static partial Regex CjkYear();

    [GeneratedRegex(@"^[-+]?\d+(?:[.,]\d+)?$")]
    private static partial Regex StrictPlainNumber();

    [GeneratedRegex(@"^[-+]?\d{1,3}\.\d{3}$")]
    private static partial Regex AmbiguousThousands();

    [GeneratedRegex(@"^[-+]?\d{1,3}(?:\.\d{3})+,\d+$")]
    private static partial Regex GermanGroupedNumber();

    [GeneratedRegex(@"^\d{1,3}(?:\.\d{3})+$")]
    private static partial Regex DotThousands();

    [GeneratedRegex(@"^(?:\d{1,3}(?:[.,]\d{3})+|\d+)(?:[.,]\d+)?$")]
    private static partial Regex NumberShape();

    [GeneratedRegex(@"^(?:[€$£]\s*)?(?<num>[-+]?\d[\d.,'’ ]*)(?<rest>.*)$")]
    private static partial Regex LenientNumber();




    [GeneratedRegex(@"^(?<d>\d{1,2})\.\s*(?<m>\d{1,2})\.\s*(?<y>\d{3,4})\b")]
    private static partial Regex NumericDate();

    [GeneratedRegex(@"^(?<y>\d{4})-(?<m>\d{1,2})-(?<d>\d{1,2})\b")]
    private static partial Regex IsoDate();


    [GeneratedRegex(@"^(?<m>\d{1,2})[./](?<y>\d{4})\b")]
    private static partial Regex MonthYear();


}
