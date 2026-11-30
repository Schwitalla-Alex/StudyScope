// Gemeinsame Datei: wird per <Compile Include … Link> auch in StudyScope.Setup.Core übersetzt (Entfernen des Eintrags
// bei der Deinstallation). Deshalb nur interne Typen und keine Abhängigkeit auf Infrastructure.
using System.Runtime.Versioning;
using System.Security.Cryptography;
using System.Text;
using Tmds.DBus.Protocol;

namespace StudyScope.Keyring;

/// <summary>Zugriff auf den Linux-Schlüsselbund (freedesktop Secret Service) – austauschbar für Tests.</summary>
internal interface ISecretServiceClient : IDisposable
{
    /// <summary>Pfad der Standard-Sammlung (Alias „default“) oder null, wenn keine eingerichtet ist.</summary>
    Task<string?> GetDefaultCollectionAsync(CancellationToken cancellationToken);

    Task<bool> IsLockedAsync(string collection, CancellationToken cancellationToken);

    /// <summary>Entsperrt die Sammlung; zeigt dazu ggf. die Abfrage des Schlüsselbunds. false = abgebrochen.</summary>
    Task<bool> UnlockAsync(string collection, CancellationToken cancellationToken);

    Task<IReadOnlyList<string>> SearchAsync(string collection, IReadOnlyDictionary<string, string> attributes, CancellationToken cancellationToken);

    /// <summary>Geheimnis eines Eintrags (Sitzung „plain“); null, wenn der Eintrag gesperrt ist.</summary>
    Task<byte[]?> GetSecretAsync(string item, CancellationToken cancellationToken);

    /// <summary>Legt einen Eintrag an (nie ersetzen); null, wenn eine Abfrage nötig wäre und abgebrochen wurde.</summary>
    Task<string?> CreateItemAsync(string collection, string label, IReadOnlyDictionary<string, string> attributes, byte[] secret, CancellationToken cancellationToken);

    /// <summary>Löscht einen Eintrag ohne Abfrage; false, wenn der Schlüsselbund eine Bestätigung verlangen würde.</summary>
    Task<bool> DeleteAsync(string item, CancellationToken cancellationToken);
}

/// <summary>Merkmale des StudyScope-Eintrags im Schlüsselbund.</summary>
internal static class KeyringItem
{
    public const string Application = "StudyScope";
    public const string Purpose = "data-key";

    /// <summary>
    /// Attribute des Datenschlüssels für einen Benutzerdaten-Ordner. Der Ordner geht nur als SHA-256 ein – eine
    /// Sandbox (<c>STUDYSCOPE_USER_DATA_DIR</c>) hat so einen eigenen Eintrag und berührt nie den echten.
    /// </summary>
    public static IReadOnlyDictionary<string, string> AttributesFor(string userDataDirectory) => new Dictionary<string, string>
    {
        ["application"] = Application,
        ["purpose"] = Purpose,
        ["data-dir"] = DataDirectoryHash(userDataDirectory)
    };

    public static string DataDirectoryHash(string userDataDirectory)
    {
        var normalized = Path.TrimEndingDirectorySeparator(Path.GetFullPath(userDataDirectory));
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(normalized))).ToLowerInvariant();
    }

    /// <summary>
    /// Entfernt die Einträge eines Benutzerdaten-Ordners ohne Abfrage (Deinstallation mit „Profile und Einstellungen
    /// mitlöschen“). false, wenn ein Eintrag bleiben musste (Schlüsselbund gesperrt oder nicht erreichbar).
    /// </summary>
    public static async Task<bool> TryDeleteForAsync(ISecretServiceClient client, string userDataDirectory, CancellationToken cancellationToken)
    {
        var collection = await client.GetDefaultCollectionAsync(cancellationToken);
        if (collection == null)
            return true; // ohne Standard-Sammlung legt StudyScope nie einen Eintrag an

        var allDeleted = true;
        foreach (var item in await client.SearchAsync(collection, AttributesFor(userDataDirectory), cancellationToken))
            allDeleted &= await client.DeleteAsync(item, cancellationToken);
        return allDeleted;
    }
}

/// <summary>Secret Service über den Sitzungs-D-Bus (<c>org.freedesktop.secrets</c>), ohne native Bibliothek.</summary>
[SupportedOSPlatform("linux")]
internal sealed class SecretServiceClient : ISecretServiceClient
{
    private const string Service = "org.freedesktop.secrets";
    private const string ServicePath = "/org/freedesktop/secrets";
    private const string ServiceInterface = "org.freedesktop.Secret.Service";
    private const string CollectionInterface = "org.freedesktop.Secret.Collection";
    private const string ItemInterface = "org.freedesktop.Secret.Item";
    private const string PromptInterface = "org.freedesktop.Secret.Prompt";
    private const string PropertiesInterface = "org.freedesktop.DBus.Properties";
    private const string NoObject = "/";

    private readonly DBusConnection _connection;
    private string? _session;

    private SecretServiceClient(DBusConnection connection) => _connection = connection;

    /// <summary>Verbindet mit dem Sitzungs-D-Bus; null ohne Sitzungs-Bus (z. B. ohne grafische Anmeldung).</summary>
    public static async Task<SecretServiceClient?> ConnectAsync(CancellationToken cancellationToken)
    {
        var address = DBusAddress.Session;
        if (string.IsNullOrWhiteSpace(address))
            return null;

        var connection = new DBusConnection(address);
        try
        {
            await connection.ConnectAsync().AsTask().WaitAsync(cancellationToken);
            return new SecretServiceClient(connection);
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }

    public void Dispose() => _connection.Dispose();

    public async Task<string?> GetDefaultCollectionAsync(CancellationToken cancellationToken)
    {
        var path = await CallAsync(ServicePath, ServiceInterface, "ReadAlias", "s", (ref MessageWriter w) => w.WriteString("default"),
            static (m, _) => m.GetBodyReader().ReadObjectPathAsString(), cancellationToken);
        return path == NoObject ? null : path;
    }

    public Task<bool> IsLockedAsync(string collection, CancellationToken cancellationToken) =>
        CallAsync(collection, PropertiesInterface, "Get", "ss", (ref MessageWriter w) => { w.WriteString(CollectionInterface); w.WriteString("Locked"); },
            static (m, _) => m.GetBodyReader().ReadVariantValue().GetBool(), cancellationToken);

    public async Task<bool> UnlockAsync(string collection, CancellationToken cancellationToken)
    {
        var (unlocked, prompt) = await CallAsync(ServicePath, ServiceInterface, "Unlock", "ao", (ref MessageWriter w) => w.WriteArray(new[] { new ObjectPath(collection) }),
            static (m, _) =>
            {
                var reader = m.GetBodyReader();
                return (reader.ReadArrayOfObjectPath().Select(p => p.ToString()).ToArray(), reader.ReadObjectPathAsString());
            }, cancellationToken);

        if (unlocked.Contains(collection))
            return true;
        return prompt != NoObject && await RunPromptAsync(prompt, cancellationToken);
    }

    public async Task<IReadOnlyList<string>> SearchAsync(string collection, IReadOnlyDictionary<string, string> attributes, CancellationToken cancellationToken) =>
        await CallAsync(collection, CollectionInterface, "SearchItems", "a{ss}", (ref MessageWriter w) => WriteStringDictionary(ref w, attributes),
            static (m, _) => m.GetBodyReader().ReadArrayOfObjectPath().Select(p => p.ToString()).ToArray(), cancellationToken);

    public async Task<byte[]?> GetSecretAsync(string item, CancellationToken cancellationToken)
    {
        var session = await GetSessionAsync(cancellationToken);
        try
        {
            return await CallAsync(item, ItemInterface, "GetSecret", "o", (ref MessageWriter w) => w.WriteObjectPath(session),
                static (m, _) =>
                {
                    var reader = m.GetBodyReader();
                    reader.AlignStruct();
                    reader.ReadObjectPathAsString();   // Sitzung
                    reader.ReadArrayOfByte();          // Parameter (bei „plain“ leer)
                    return reader.ReadArrayOfByte();   // Geheimnis
                }, cancellationToken);
        }
        catch (DBusErrorReplyException ex) when (ex.ErrorName == "org.freedesktop.Secret.Error.IsLocked")
        {
            return null;
        }
    }

    public async Task<string?> CreateItemAsync(string collection, string label, IReadOnlyDictionary<string, string> attributes, byte[] secret, CancellationToken cancellationToken)
    {
        var session = await GetSessionAsync(cancellationToken);
        var (item, prompt) = await CallAsync(collection, CollectionInterface, "CreateItem", "a{sv}(oayays)b", (ref MessageWriter w) =>
        {
            var properties = w.WriteDictionaryStart();
            w.WriteDictionaryEntryStart();
            w.WriteString(ItemInterface + ".Label");
            w.WriteVariantString(label);
            w.WriteDictionaryEntryStart();
            w.WriteString(ItemInterface + ".Attributes");
            w.WriteVariant(new Dict<string, string>(attributes.ToDictionary(p => p.Key, p => p.Value)));
            w.WriteDictionaryEnd(properties);

            w.WriteStructureStart();
            w.WriteObjectPath(session);
            w.WriteArray(System.Array.Empty<byte>());
            w.WriteArray(secret);
            w.WriteString("application/octet-stream");

            w.WriteBool(false); // nie ersetzen
        }, static (m, _) =>
        {
            var reader = m.GetBodyReader();
            return (reader.ReadObjectPathAsString(), reader.ReadObjectPathAsString());
        }, cancellationToken);

        if (item != NoObject)
            return item;
        if (prompt == NoObject || !await RunPromptAsync(prompt, cancellationToken))
            return null;

        // Nach der Abfrage nachsehen, ob der Eintrag jetzt da ist
        return (await SearchAsync(collection, attributes, cancellationToken)).FirstOrDefault();
    }

    public async Task<bool> DeleteAsync(string item, CancellationToken cancellationToken)
    {
        string prompt;
        try
        {
            prompt = await CallAsync(item, ItemInterface, "Delete", string.Empty, null,
                static (m, _) => m.GetBodyReader().ReadObjectPathAsString(), cancellationToken);
        }
        catch (DBusErrorReplyException ex) when (ex.ErrorName == "org.freedesktop.Secret.Error.IsLocked")
        {
            return false; // gnome-keyring: gesperrte Einträge lassen sich nicht löschen
        }
        return prompt == NoObject;
    }

    // ---------------- Hilfen ----------------

    /// <summary>Sitzung ohne eigene Verschlüsselung („plain“): Mitlesen auf dem Sitzungs-Bus erfordert ohnehin denselben Benutzer.</summary>
    private async Task<string> GetSessionAsync(CancellationToken cancellationToken)
    {
        if (_session != null)
            return _session;

        _session = await CallAsync(ServicePath, ServiceInterface, "OpenSession", "sv", (ref MessageWriter w) => { w.WriteString("plain"); w.WriteVariantString(string.Empty); },
            static (m, _) =>
            {
                var reader = m.GetBodyReader();
                reader.ReadVariantValue();
                return reader.ReadObjectPathAsString();
            }, cancellationToken);
        return _session;
    }

    /// <summary>Zeigt die Abfrage des Schlüsselbunds und wartet auf „Completed“; true = bestätigt.</summary>
    private async Task<bool> RunPromptAsync(string prompt, CancellationToken cancellationToken)
    {
        var completed = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        // Absender bewusst offen: Der Dienst sendet unter seinem eindeutigen Namen; der Pfad der Abfrage ist eindeutig
        using var watch = await _connection.WatchSignalAsync(null, prompt, PromptInterface, "Completed",
            static (m, _) => m.GetBodyReader().ReadBool(),
            (Notification<bool> n) =>
            {
                if (n.HasValue)
                    completed.TrySetResult(!n.Value);
                else if (n.IsCompletion)
                    completed.TrySetResult(false); // Verbindung beendet: wie abgebrochen
            }, ObserverFlags.None, false, null);

        await CallAsync(prompt, PromptInterface, "Prompt", "s", (ref MessageWriter w) => w.WriteString(string.Empty),
            static (_, _) => true, cancellationToken);

        // Zeitlimit: Ohne Abfrageprogramm (z. B. gcr-prompter fehlt) erschiene nie ein Fenster und die Aktion hinge –
        // danach bzw. bei Abbruch die eigene Abfrage zurückziehen (nur der Absender darf das) und als abgebrochen werten
        var waited = await Task.WhenAny(completed.Task, Task.Delay(PromptTimeout, cancellationToken)) == completed.Task;
        if (waited)
            return await completed.Task;

        try
        {
            using var dismiss = new CancellationTokenSource(TimeSpan.FromSeconds(3));
            await CallAsync(prompt, PromptInterface, "Dismiss", string.Empty, null, static (_, _) => true, dismiss.Token);
        }
        catch (Exception ex) when (ex is DBusErrorReplyException or OperationCanceledException or DBusExceptionBase)
        {
            // Abfrage ist schon weg
        }
        cancellationToken.ThrowIfCancellationRequested();
        return false;
    }

    /// <summary>
    /// Höchstdauer einer Entsperr-Abfrage (Standard 2 Minuten). Nur für Prüfungen über
    /// <c>STUDYSCOPE_KEYRING_PROMPT_SECONDS</c> verkürzbar.
    /// </summary>
    internal static TimeSpan PromptTimeout { get; set; } =
        int.TryParse(Environment.GetEnvironmentVariable("STUDYSCOPE_KEYRING_PROMPT_SECONDS"), out var seconds) && seconds > 0
            ? TimeSpan.FromSeconds(seconds)
            : TimeSpan.FromMinutes(2);

    private static void WriteStringDictionary(ref MessageWriter writer, IReadOnlyDictionary<string, string> values)
    {
        var start = writer.WriteDictionaryStart();
        foreach (var (key, value) in values)
        {
            writer.WriteDictionaryEntryStart();
            writer.WriteString(key);
            writer.WriteString(value);
        }
        writer.WriteDictionaryEnd(start);
    }

    /// <summary>
    /// Schreibt den Rumpf einer Nachricht. <see cref="MessageWriter"/> ist ein <c>ref struct</c>: nur per <c>ref</c>
    /// übergeben – eine Kopie (z. B. über <c>Action&lt;MessageWriter&gt;</c>) schreibt ins Leere, die Nachricht wäre
    /// ungültig und der Bus trennt die Verbindung.
    /// </summary>
    private delegate void BodyWriter(ref MessageWriter writer);

    private Task<T> CallAsync<T>(string path, string @interface, string member, string signature, BodyWriter? body,
        MessageValueReader<T> reader, CancellationToken cancellationToken)
    {
        MessageBuffer message;
        var writer = _connection.GetMessageWriter();
        try
        {
            writer.WriteMethodCallHeader(destination: Service, path: path, @interface: @interface, member: member,
                signature: string.IsNullOrEmpty(signature) ? null : signature, flags: MessageFlags.None);
            body?.Invoke(ref writer);
            message = writer.CreateMessage();
        }
        finally
        {
            writer.Dispose();
        }
        return _connection.CallMethodAsync(message, reader).WaitAsync(cancellationToken);
    }
}
