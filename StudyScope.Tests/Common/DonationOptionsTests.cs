using StudyScope.Core.Common;

namespace StudyScope.Tests.Common;

/// <summary>
/// Spendenwege aus <c>donation.json</c> und IBAN-Prüfung: Ein Tippfehler in der eingetragenen IBAN lässt diese Tests
/// scheitern (Prüfziffer Modulo 97); leere oder ungültige Angaben blenden die Option aus.
/// </summary>
public class DonationOptionsTests
{
    // Bekanntes Beispiel aus der IBAN-Dokumentation, kein echtes Konto
    private const string ExampleIban = "DE89 3704 0044 0532 0130 00";

    [Test]
    public void ConfiguredDonation_HasAllFourMethods()
    {
        var options = DonationOptions.Current;
        Assert.That(options.Methods,
            Is.EqualTo(new[] { DonationMethod.PayPal, DonationMethod.KoFi, DonationMethod.BankTransfer, DonationMethod.Card }),
            "PayPal, Ko-fi, Überweisung und Karte (Stripe Payment Link) müssen in donation.json gültig eingetragen sein.");
        Assert.That(options.CardUrl, Does.StartWith("https://buy.stripe.com/"), "cardUrl ist der Stripe Payment Link.");
        Assert.That(options.BankTransfer, Is.Not.Null, "Kontoinhaber, IBAN (Prüfziffer!) und Verwendungszweck in donation.json prüfen.");
        Assert.That(options.BankTransfer!.Reference, Is.EqualTo("Spende StudyScope"));
        Assert.That(options.BankTransfer.AccountHolder, Is.Not.Empty);
    }

    [Test]
    public void ConfiguredIban_PassesChecksum()
    {
        var iban = DonationOptions.Current.BankTransfer?.Iban;
        Assert.That(Iban.IsValid(iban), Is.True, "Die IBAN in donation.json hat eine falsche Prüfziffer oder Länge – Tippfehler?");
        Assert.That(DonationOptions.Current.BankTransfer!.IbanCompact, Does.Match("^DE[0-9]{20}$"));
    }

    [Test]
    public void ConfiguredIban_AnySingleDigitTypo_IsDetected()
    {
        var compact = DonationOptions.Current.BankTransfer!.IbanCompact;
        for (var i = 2; i < compact.Length; i++)
        {
            var wrong = compact[..i] + (char)('0' + (compact[i] - '0' + 1) % 10) + compact[(i + 1)..];
            Assert.That(Iban.IsValid(wrong), Is.False, $"Tippfehler an Stelle {i + 1} nicht erkannt");
        }
    }

    [Test]
    public void ConfiguredIban_SwappedDigits_AreDetected()
    {
        var compact = DonationOptions.Current.BankTransfer!.IbanCompact;
        for (var i = 4; i < compact.Length - 1; i++)
        {
            if (compact[i] == compact[i + 1]) continue;
            var swapped = compact[..i] + compact[i + 1] + compact[i] + compact[(i + 2)..];
            Assert.That(Iban.IsValid(swapped), Is.False, $"Vertauschung an Stelle {i + 1} nicht erkannt");
        }
    }

    [Test]
    public void ConfiguredPayPalUrl_MatchesReadmeAndFunding()
    {
        var root = TestContext.CurrentContext.TestDirectory;
        while (root != null && !File.Exists(Path.Combine(root, "StudyScope.slnx"))) root = Path.GetDirectoryName(root);
        var url = DonationOptions.Current.PayPalUrl;
        Assert.That(url, Does.StartWith("https://"));
        Assert.That(File.ReadAllText(Path.Combine(root!, "README.md")), Does.Contain(url));
        Assert.That(File.ReadAllText(Path.Combine(root!, ".github", "FUNDING.yml")), Does.Contain(url));
        Assert.That(AppInfo.DonationUrl, Is.EqualTo(url));
    }

    [Test]
    public void ConfiguredKoFiUrl_MatchesReadmeAndFunding()
    {
        var root = TestContext.CurrentContext.TestDirectory;
        while (root != null && !File.Exists(Path.Combine(root, "StudyScope.slnx"))) root = Path.GetDirectoryName(root);
        var url = DonationOptions.Current.KoFiUrl;
        Assert.That(url, Does.StartWith("https://ko-fi.com/"));
        Assert.That(File.ReadAllText(Path.Combine(root!, "README.md")), Does.Contain(url));
        Assert.That(File.ReadAllText(Path.Combine(root!, ".github", "FUNDING.yml")), Does.Contain("ko_fi: " + url["https://ko-fi.com/".Length..]));
    }

    [Test]
    public void LegacyGooglePayUrl_IsIgnored()
    {
        var options = DonationOptions.Parse("""{ "googlePayUrl": "https://example.org/gpay" }""");
        Assert.That(options.HasAny, Is.False);
    }

    [TestCase(ExampleIban)]
    [TestCase("de89370400440532013000")]
    [TestCase("  DE89 3704 0044 0532 0130 00 ")]
    public void Iban_Valid(string iban) => Assert.That(Iban.IsValid(iban), Is.True);

    [TestCase("")]
    [TestCase(null)]
    [TestCase("DE89 3704 0044 0532 0130 01")] // Prüfziffer passt nicht
    [TestCase("DE89 3704 0044 0532 0130 0")]  // zu kurz
    [TestCase("DE89 3704 0044 0532 0130 000")] // zu lang
    [TestCase("XX89 3704 0044 0532 0130 00")] // kein SEPA-Land
    [TestCase("DE8! 3704 0044 0532 0130 00")]
    public void Iban_Invalid(string? iban) => Assert.That(Iban.IsValid(iban), Is.False);

    [Test]
    public void Iban_FormatAndCompact()
    {
        Assert.That(Iban.Format("de89370400440532013000"), Is.EqualTo("DE89 3704 0044 0532 0130 00"));
        Assert.That(Iban.Compact(ExampleIban), Is.EqualTo("DE89370400440532013000"));
    }

    [Test]
    public void EmptyOrInvalidValues_HideTheOption()
    {
        var json = """
        {
          "paypalUrl": "http://example.org/nur-http",
          "bankTransfer": { "accountHolder": "", "iban": "DE89 3704 0044 0532 0130 00", "reference": "Spende StudyScope" },
          "kofiUrl": "",
          "cardUrl": "javascript:alert(1)"
        }
        """;
        var options = DonationOptions.Parse(json);
        Assert.That(options.Methods, Is.Empty);
        Assert.That(options.HasAny, Is.False);
    }

    [Test]
    public void InvalidIban_HidesBankTransfer()
    {
        var options = DonationOptions.Parse("""{ "bankTransfer": { "accountHolder": "Testperson", "iban": "DE89 3704 0044 0532 0130 01", "reference": "Spende StudyScope" } }""");
        Assert.That(options.BankTransfer, Is.Null);
        Assert.That(options.HasAny, Is.False);
    }

    [Test]
    public void AllMethods_InFixedOrder()
    {
        var json = """
        {
          "cardUrl": "https://example.org/karte",
          "bankTransfer": { "accountHolder": "Testperson", "iban": "DE89370400440532013000", "reference": "Spende StudyScope" },
          "paypalUrl": "https://example.org/paypal",
          "kofiUrl": "https://example.org/kofi"
        }
        """;
        var options = DonationOptions.Parse(json);
        // Raster mit zwei Spalten: PayPal | Ko-fi, Überweisung | Karte
        Assert.That(options.Methods, Is.EqualTo(new[] { DonationMethod.PayPal, DonationMethod.KoFi, DonationMethod.BankTransfer, DonationMethod.Card }));
        Assert.That(options.UrlFor(DonationMethod.KoFi), Is.EqualTo("https://example.org/kofi"));
        Assert.That(options.UrlFor(DonationMethod.Card), Is.EqualTo("https://example.org/karte"));
        Assert.That(options.UrlFor(DonationMethod.BankTransfer), Is.Empty);
    }

    [TestCase("")]
    [TestCase("kein json")]
    [TestCase("[]")]
    public void BrokenJson_HasNoMethods(string json) => Assert.That(DonationOptions.Parse(json).HasAny, Is.False);
}
