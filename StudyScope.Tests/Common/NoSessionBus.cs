using NUnit.Framework;

// Kein Test darf einen echten Sitzungs-D-Bus und damit den Schlüsselbund des Rechners erreichen (auch nicht unter
// Linux auf einem Entwicklerrechner mit angemeldetem Desktop). Der ganze Testlauf bekommt deshalb eine absichtlich
// ungültige Bus-Adresse: Jeder Verbindungsversuch scheitert, Schlüsselbund-Code fällt in seinen Rückfall bzw. meldet
// „nicht entfernt“. Tests mit Schlüsselbund nutzen ausschließlich einen Fake (KeyringProtectionTests).

/// <summary>Setzt <c>DBUS_SESSION_BUS_ADDRESS</c> für alle Tests auf eine nicht vorhandene Adresse.</summary>
[SetUpFixture]
public sealed class NoSessionBus
{
    public const string Variable = "DBUS_SESSION_BUS_ADDRESS";
    public const string BlockedAddress = "unix:path=/nonexistent/studyscope-tests-no-session-bus";

    private string? _previous;

    [OneTimeSetUp]
    public void Block()
    {
        _previous = Environment.GetEnvironmentVariable(Variable);
        Environment.SetEnvironmentVariable(Variable, BlockedAddress);
    }

    [OneTimeTearDown]
    public void Restore() => Environment.SetEnvironmentVariable(Variable, _previous);
}
