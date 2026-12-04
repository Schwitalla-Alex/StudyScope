using System.Text.Json;

namespace StudyScope.Core.Common;

/// <summary>
/// Spendenweg im Dialog „StudyScope unterstützen“ (feste Reihenfolge der Kacheln; im Raster mit zwei Spalten
/// PayPal | Ko-fi, Überweisung | Karte).
/// </summary>
public enum DonationMethod
{
    PayPal,
    KoFi,
    BankTransfer,

    /// <summary>Karte, Google Pay und Apple Pay über einen Payment Link (eine Seite für alle drei).</summary>
    Card
}

/// <summary>Angaben für die Überweisung (nur angezeigt, nie verarbeitet).</summary>
public sealed record BankTransferDetails(string AccountHolder, string Iban, string Reference)
{
    /// <summary>IBAN in Vierergruppen (Anzeige).</summary>
    public string IbanFormatted => Common.Iban.Format(Iban);

    /// <summary>IBAN ohne Leerzeichen (Kopieren).</summary>
    public string IbanCompact => Common.Iban.Compact(Iban);
}

/// <summary>
/// Spendenwege aus der eingebetteten Datei <c>Donation/donation.json</c>. Eine Option erscheint nur mit gültigen Angaben:
/// Links nur https (<see cref="ExternalUrl"/>), Überweisung nur mit Kontoinhaber und gültiger IBAN (<see cref="Common.Iban"/>).
/// StudyScope verarbeitet keine Zahlungsdaten – es öffnet nur Links im Browser bzw. zeigt die Bankverbindung an.
/// </summary>
public sealed class DonationOptions
{
    private const string ResourceName = "StudyScope.Core.Donation.donation.json";

    public string PayPalUrl { get; }
    public string KoFiUrl { get; }

    /// <summary>Payment Link für Karte / Google Pay / Apple Pay (z. B. Stripe); leer = Kachel ausgeblendet.</summary>
    public string CardUrl { get; }

    /// <summary>Bankverbindung, nur wenn vollständig und gültig; sonst null.</summary>
    public BankTransferDetails? BankTransfer { get; }

    /// <summary>Verfügbare Spendenwege in fester Reihenfolge.</summary>
    public IReadOnlyList<DonationMethod> Methods { get; }

    /// <summary>Gibt es überhaupt einen Spendenweg? Sonst ist der Menüeintrag ausgeblendet.</summary>
    public bool HasAny => Methods.Count > 0;

    private DonationOptions(string? payPal, string? koFi, BankTransferDetails? bank, string? card)
    {
        PayPalUrl = ValidUrlOrEmpty(payPal);
        KoFiUrl = ValidUrlOrEmpty(koFi);
        CardUrl = ValidUrlOrEmpty(card);
        BankTransfer = bank != null
                       && !string.IsNullOrWhiteSpace(bank.AccountHolder)
                       && Common.Iban.IsValid(bank.Iban)
                       && !string.IsNullOrWhiteSpace(bank.Reference)
            ? bank with { AccountHolder = bank.AccountHolder.Trim(), Reference = bank.Reference.Trim() }
            : null;

        var methods = new List<DonationMethod>();
        if (PayPalUrl.Length > 0) methods.Add(DonationMethod.PayPal);
        if (KoFiUrl.Length > 0) methods.Add(DonationMethod.KoFi);
        if (BankTransfer != null) methods.Add(DonationMethod.BankTransfer);
        if (CardUrl.Length > 0) methods.Add(DonationMethod.Card);
        Methods = methods;
    }

    /// <summary>Angaben aus der eingebauten <c>donation.json</c> (einmal gelesen).</summary>
    public static DonationOptions Current { get; } = LoadEmbedded();

    /// <summary>Adresse, die „Weiter“ für einen Link-Spendenweg öffnet; leer für die Überweisung.</summary>
    public string UrlFor(DonationMethod method) => method switch
    {
        DonationMethod.PayPal => PayPalUrl,
        DonationMethod.KoFi => KoFiUrl,
        DonationMethod.Card => CardUrl,
        _ => string.Empty
    };

    /// <summary>Liest die Angaben aus JSON; fehlende oder ungültige Werte blenden die Option aus (nie eine Ausnahme).</summary>
    public static DonationOptions Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return Empty;
        try
        {
            using var doc = JsonDocument.Parse(json, new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object) return Empty;

            BankTransferDetails? bank = null;
            if (root.TryGetProperty("bankTransfer", out var b) && b.ValueKind == JsonValueKind.Object)
                bank = new BankTransferDetails(Text(b, "accountHolder"), Text(b, "iban"), Text(b, "reference"));

            return new DonationOptions(Text(root, "paypalUrl"), Text(root, "kofiUrl"), bank, Text(root, "cardUrl"));
        }
        catch (JsonException)
        {
            return Empty;
        }
    }

    /// <summary>Keine Spendenwege.</summary>
    public static DonationOptions Empty { get; } = new(null, null, null, null);

    private static DonationOptions LoadEmbedded()
    {
        using var stream = typeof(DonationOptions).Assembly.GetManifestResourceStream(ResourceName);
        if (stream == null) return Empty;
        using var reader = new StreamReader(stream);
        return Parse(reader.ReadToEnd());
    }

    private static string Text(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() ?? "" : "";

    private static string ValidUrlOrEmpty(string? url) =>
        ExternalUrl.TryParse(url, out _, httpsOnly: true) ? url!.Trim() : string.Empty;
}
