using System.Globalization;
using System.Net;
using System.Text.Json.Nodes;
using Moq;
using NUnit.Framework;
using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Models;
using StudyScope.Infrastructure.Services;
using StudyScope.Keyring;
using StudyScope.ViewModels;

namespace StudyScope.Tests.Services;

/// <summary>
/// Schutz der API-Schlüssel über den Linux-Schlüsselbund (Secret Service) – vollständig mit einem Fake des
/// Schlüsselbunds, nie mit einem echten (die CI hat keinen Sitzungs-D-Bus). Geprüft werden: Format „ss2:kr:“,
/// Zustände gesperrt/entsperrt/nicht verfügbar, keine Abfrage beim Start und bei passiven Anzeigen, gesperrte Schlüssel
/// bleiben beim Speichern byte-gleich, neuer Schlüssel nie schwächer gespeichert, Migration nur ohne Rückfrage.
/// </summary>
[TestFixture]
public class KeyringProtectionTests
{
    private const string Key = "DUMMY_TEST_KEY_SCHLUESSELBUND_0001";
    private const string NewKey = "DUMMY_TEST_KEY_SCHLUESSELBUND_0002";
    private const string Profile = "Testprofil";

    private string _dir = null!;

    [SetUp]
    public void SetUp()
    {
        _dir = Path.Combine(Path.GetTempPath(), "StudyScope_KeyringTests_" + Guid.NewGuid());
        Directory.CreateDirectory(_dir);
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_dir))
            Directory.Delete(_dir, true);
    }

    private string ProfileFile => Path.Combine(_dir, "Profiles", Profile + ".json");
    private string ConfigFile => Path.Combine(_dir, "config.json");

    private KeyringDataKey DataKey(FakeKeyring fake) => new(_dir, _ => Task.FromResult<ISecretServiceClient?>(fake));

    private static async Task<(KeyringDataKey Key, SecretProtector Protector)> ReadyAsync(FakeKeyring fake, string dir)
    {
        var dataKey = new KeyringDataKey(dir, _ => Task.FromResult<ISecretServiceClient?>(fake));
        await dataKey.TryLoadAsync();
        await dataKey.EnsureCanStoreAsync();
        return (dataKey, SecretProtector.ForKeyring(dataKey));
    }

    private static string? Stored(string file, params string[] path)
    {
        JsonNode? node = JsonNode.Parse(File.ReadAllText(file));
        foreach (var name in path)
            node = node?[name];
        return node?.GetValue<string>();
    }

    // ---------------- Kein echter Schlüsselbund im Testlauf ----------------

    [Test]
    public async Task Testlauf_ErreichtNieEinenEchtenSitzungsBus()
    {
        Assert.That(Environment.GetEnvironmentVariable(NoSessionBus.Variable), Is.EqualTo(NoSessionBus.BlockedAddress));
        Assert.That(Tmds.DBus.Protocol.DBusAddress.Session, Is.EqualTo(NoSessionBus.BlockedAddress));

        if (OperatingSystem.IsLinux())
        {
            // Der echte Client (auch der des Setups) kommt nicht durch …
            Assert.That(ConnectRealClientAsync, Throws.Exception);

            // … und der echte Datenschlüssel fällt ohne Abfrage in den Rückfall
            var dataKey = KeyringDataKey.ForUserDataDirectory(_dir);
            await dataKey.TryLoadAsync();
            Assert.That(dataKey.State, Is.EqualTo(KeyringState.NotAvailable));
        }
    }

    [System.Runtime.Versioning.SupportedOSPlatform("linux")]
    private static async Task ConnectRealClientAsync()
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        (await SecretServiceClient.ConnectAsync(cts.Token))?.Dispose();
    }

    // ---------------- Format und Lesen ----------------

    [Test]
    public async Task Schluesselbund_SchuetztMitPraefixUndKennung_UndLiestZurueck()
    {
        var fake = new FakeKeyring();
        var (dataKey, protector) = await ReadyAsync(fake, _dir);

        var stored = protector.Protect(Key);

        Assert.That(protector.Method, Is.EqualTo(SecretProtectionMethod.Keyring));
        Assert.That(stored, Does.StartWith(SecretProtector.KeyringPrefix + KeyringDataKey.KeyIdOf(dataKey.Key!) + ":"));
        Assert.That(stored, Does.Not.Contain(Key));
        Assert.That(protector.Unprotect(stored), Is.EqualTo(new SecretReadResult(SecretReadStatus.Ok, Key)));
        Assert.That(protector.Protect(Key), Is.Not.EqualTo(stored), "jede Speicherung mit neuer Nonce");
        Assert.That(fake.Items, Has.Count.EqualTo(1));
        Assert.That(fake.Items[0].Label, Is.EqualTo(KeyringDataKey.ItemLabel));
    }

    [Test]
    public async Task Eintrag_TraegtNurDenHashDesOrdners_SandboxUndEchterOrdnerSindGetrennt()
    {
        var fake = new FakeKeyring();
        await ReadyAsync(fake, _dir);
        var other = Path.Combine(_dir, "andere-sandbox");
        await ReadyAsync(fake, other);

        Assert.That(fake.Items, Has.Count.EqualTo(2));
        Assert.That(fake.Items.Select(i => i.Attributes["data-dir"]).Distinct().Count(), Is.EqualTo(2));
        Assert.That(fake.Items.All(i => !i.Attributes["data-dir"].Contains(_dir)), Is.True, "nur der Hash, nie der Pfad");
        Assert.That(fake.Items[0].Attributes["application"], Is.EqualTo("StudyScope"));
        Assert.That(KeyringItem.DataDirectoryHash(_dir + Path.DirectorySeparatorChar), Is.EqualTo(KeyringItem.DataDirectoryHash(_dir)));
    }

    [Test]
    public async Task GesperrterSchluesselbund_WertIstGesperrt_NichtVerloren()
    {
        var fake = new FakeKeyring();
        var (_, protector) = await ReadyAsync(fake, _dir);
        var stored = protector.Protect(Key);

        fake.Locked = true;
        var restarted = DataKey(fake);
        await restarted.TryLoadAsync();
        var lockedProtector = SecretProtector.ForKeyring(restarted);

        Assert.That(restarted.State, Is.EqualTo(KeyringState.Locked));
        Assert.That(lockedProtector.Unprotect(stored), Is.EqualTo(SecretReadResult.Locked));
        Assert.That(lockedProtector.IsKeyringLocked, Is.True);
        Assert.That(fake.PromptCount, Is.Zero, "beim Start nie eine Abfrage");
    }

    [Test]
    public async Task AndererDatenschluessel_IstNichtLesbar()
    {
        var (_, protector) = await ReadyAsync(new FakeKeyring(), _dir);
        var stored = protector.Protect(Key);

        var (_, other) = await ReadyAsync(new FakeKeyring(), _dir); // z. B. Schlüsselbund zurückgesetzt

        Assert.That(other.Unprotect(stored), Is.EqualTo(SecretReadResult.Unreadable));
    }

    [Test]
    public async Task OffeneSammlungOhneEintrag_AlteKrWerteSindNichtLesbar()
    {
        var (_, protector) = await ReadyAsync(new FakeKeyring(), _dir);
        var stored = protector.Protect(Key);

        var empty = DataKey(new FakeKeyring());
        await empty.TryLoadAsync(); // Sammlung offen, kein Eintrag (gelöscht)

        Assert.That(empty.State, Is.EqualTo(KeyringState.Ready));
        Assert.That(empty.HasKey, Is.False);
        Assert.That(SecretProtector.ForKeyring(empty).Unprotect(stored), Is.EqualTo(SecretReadResult.Unreadable));
    }

    [TestCase("ss2:kr:")]
    [TestCase("ss2:kr:abcd1234")]
    [TestCase("ss2:kr:abcd1234:nicht-base64")]
    public async Task BeschaedigteKrWerte_SindNichtLesbar(string stored)
    {
        var (_, protector) = await ReadyAsync(new FakeKeyring(), _dir);
        Assert.That(protector.Unprotect(stored).Status, Is.EqualTo(SecretReadStatus.Unreadable));
    }

    [Test]
    public void KrWertOhneSchluesselbundZugriff_UnterWindowsNichtLesbar_UnterLinuxGesperrt()
    {
        var result = SecretProtector.Fallback().Unprotect("ss2:kr:abcd1234:AAAA");
        Assert.That(result.Status, Is.EqualTo(OperatingSystem.IsLinux() ? SecretReadStatus.Locked : SecretReadStatus.Unreadable));
        Assert.That(result.Value, Is.Empty);
    }

    [Test]
    public async Task RueckfallWerte_WerdenUnterDemSchluesselbundZumNeuSchuetzenMarkiert()
    {
        var (_, protector) = await ReadyAsync(new FakeKeyring(), _dir);
        var legacy = SecretProtector.Fallback().Protect(Key);

        Assert.That(protector.Unprotect(legacy), Is.EqualTo(new SecretReadResult(SecretReadStatus.NeedsUpgrade, Key)));
    }

    // ---------------- Zustände und Abfragen ----------------

    [Test]
    public async Task KeinDienst_Rueckfall_MitGrund()
    {
        var dataKey = new KeyringDataKey(_dir, _ => Task.FromResult<ISecretServiceClient?>(null));
        await dataKey.TryLoadAsync();
        var protector = SecretProtector.ForKeyring(dataKey);

        Assert.That(dataKey.State, Is.EqualTo(KeyringState.NotAvailable));
        Assert.That(protector.Method, Is.EqualTo(SecretProtectionMethod.Fallback));
        Assert.That(protector.FallbackReason, Is.EqualTo(KeyringFallbackReason.NoService));
        Assert.That(protector.Protect(Key), Does.Not.StartWith(SecretProtector.FormatPrefix), "Rückfall im Format von 1.2.0");
        Assert.That(await dataKey.EnsureUnlockedAsync(), Is.True);
    }

    [Test]
    public async Task NurFluechtigeSammlung_KeinStandard_Rueckfall_NieEinEintrag()
    {
        var fake = new FakeKeyring { HasDefaultCollection = false };
        var dataKey = DataKey(fake);
        await dataKey.TryLoadAsync();
        await dataKey.EnsureCanStoreAsync();

        Assert.That(dataKey.State, Is.EqualTo(KeyringState.NotAvailable));
        Assert.That(SecretProtector.ForKeyring(dataKey).FallbackReason, Is.EqualTo(KeyringFallbackReason.NoDefaultCollection));
        Assert.That(fake.Items, Is.Empty, "nie in die Sammlung „session“ und nie eine neue Sammlung anlegen");
        Assert.That(fake.PromptCount, Is.Zero);
    }

    [Test]
    public async Task Zeitlimit_BrichtDenStartNichtAb()
    {
        var fake = new FakeKeyring { Hang = true };
        var dataKey = DataKey(fake);

        var load = dataKey.TryLoadAsync();
        var finished = await Task.WhenAny(load, Task.Delay(TimeSpan.FromSeconds(10)));

        Assert.That(finished, Is.SameAs(load), "Zeitlimit greift");
        Assert.That(dataKey.State, Is.EqualTo(KeyringState.NotAvailable));
    }

    [Test]
    public async Task DienstFehler_BrichtDenStartNichtAb()
    {
        var fake = new FakeKeyring { ThrowOnAlias = true };
        var dataKey = DataKey(fake);

        Assert.DoesNotThrowAsync(() => dataKey.TryLoadAsync());
        Assert.That(dataKey.State, Is.EqualTo(KeyringState.NotAvailable));
        await Task.CompletedTask;
    }

    [Test]
    public async Task Start_LegtOhneSchluesselKeinenEintragAn()
    {
        var fake = new FakeKeyring();
        var dataKey = DataKey(fake);
        await dataKey.TryLoadAsync();
        await dataKey.EnsureUnlockedAsync();

        Assert.That(dataKey.State, Is.EqualTo(KeyringState.Ready));
        Assert.That(fake.Items, Is.Empty, "Eintrag erst, wenn ein Schlüssel gespeichert wird");
    }

    [Test]
    public async Task Entsperren_NurBeiAktiverAktion_Abbrechen_BleibtGesperrt()
    {
        var fake = new FakeKeyring();
        await ReadyAsync(fake, _dir);
        fake.Locked = true;
        fake.PromptAnswer = false;

        var dataKey = DataKey(fake);
        await dataKey.TryLoadAsync();
        Assert.That(fake.PromptCount, Is.Zero);

        Assert.That(await dataKey.EnsureUnlockedAsync(), Is.False);
        Assert.That(fake.PromptCount, Is.EqualTo(1));
        Assert.That(dataKey.State, Is.EqualTo(KeyringState.Locked));

        fake.PromptAnswer = true;
        Assert.That(await dataKey.EnsureUnlockedAsync(), Is.True);
        Assert.That(dataKey.HasKey, Is.True);
        Assert.That(await dataKey.EnsureUnlockedAsync(), Is.True);
        Assert.That(fake.PromptCount, Is.EqualTo(2), "nach dem Entsperren keine weitere Abfrage");
    }

    [Test]
    public async Task WarteAnzeige_ZeigtDasWartenAn_UndAbbrechenEndetWieDasZeitlimit()
    {
        var fake = new FakeKeyring();
        await ReadyAsync(fake, _dir);
        fake.Locked = true;
        fake.BlockUnlock = true;
        var dataKey = DataKey(fake);
        await dataKey.TryLoadAsync();
        using var vm = new KeyringUnlockViewModel(dataKey);
        var changes = new List<bool>();
        vm.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(KeyringUnlockViewModel.IsWaiting)) changes.Add(vm.IsWaiting); };
        Assert.That(vm.IsWaiting, Is.False, "ohne offene Abfrage keine Anzeige");

        var unlock = dataKey.EnsureUnlockedAsync();
        for (var i = 0; i < 100 && !vm.IsWaiting; i++)
            await Task.Delay(20);
        Assert.That(vm.IsWaiting, Is.True, "während der offenen Abfrage");
        Assert.That(unlock.IsCompleted, Is.False);

        vm.Cancel();
        var result = await unlock.WaitAsync(TimeSpan.FromSeconds(5));

        Assert.That(result, Is.False, "abgebrochen wie beim Zeitlimit");
        Assert.That(dataKey.State, Is.EqualTo(KeyringState.Locked));
        Assert.That(dataKey.HasKey, Is.False);
        Assert.That(vm.IsWaiting, Is.False);
        Assert.That(changes, Is.EqualTo(new[] { true, false }));
    }

    [Test]
    public async Task WarteAnzeige_AbbrechenBeimSpeichern_NichtsGespeichert()
    {
        var fake = new FakeKeyring();
        await ReadyAsync(fake, _dir);
        fake.Locked = true;
        fake.BlockUnlock = true;
        var dataKey = DataKey(fake);
        await dataKey.TryLoadAsync();
        var storage = new Mock<IStorageService>();
        storage.Setup(s => s.LoadWebSearchSettingsAsync()).ReturnsAsync(new WebSearchSettings { Provider = WebSearchProviderType.Tavily });
        var web = new Mock<IWebSearchService>();
        web.Setup(w => w.VerifyAsync(It.IsAny<WebSearchSettings>(), It.IsAny<CancellationToken>())).ReturnsAsync(WebSearchVerification.Ok());
        var vm = new WebSearchSettingsViewModel(storage.Object, web.Object, keyAccess: dataKey);
        await vm.LoadAsync();
        vm.TavilyApiKey = NewKey;

        var save = vm.SaveAsync();
        for (var i = 0; i < 100 && !dataKey.IsWaitingForUnlock; i++)
            await Task.Delay(20);
        Assert.That(dataKey.IsWaitingForUnlock, Is.True, "Speichern wartet auf das Entsperren");
        dataKey.CancelUnlock();

        Assert.That(await save.WaitAsync(TimeSpan.FromSeconds(5)), Is.False);
        storage.Verify(s => s.SaveWebSearchSettingsAsync(It.Is<WebSearchSettings>(w => w.TavilyApiKey == NewKey)), Times.Never);
        Assert.That(vm.StatusMessage, Does.Contain("nicht gespeichert"));
    }

    // ---------------- Speichern ----------------

    [Test]
    public async Task GesperrterSchluessel_BleibtBeimSpeichernAndererFelderByteGleich()
    {
        var fake = new FakeKeyring();
        var (_, protector) = await ReadyAsync(fake, _dir);
        var storage = new JsonStorageService(_dir, protector);
        await storage.SaveAiConfigForProfileAsync(Profile, new AiConfig { SelectedProvider = AiProviderType.GoogleGemini, ApiKey = Key, SelectedModelName = "m" });
        var before = Stored(ProfileFile, "AiSettings", "ApiKey");

        fake.Locked = true;
        var lockedKey = DataKey(fake);
        await lockedKey.TryLoadAsync();
        var lockedStorage = new JsonStorageService(_dir, SecretProtector.ForKeyring(lockedKey));

        var config = await lockedStorage.LoadAiConfigForProfileAsync(Profile);
        Assert.That(config!.ApiKey, Is.Empty);
        Assert.That(config.ApiKeyLocked, Is.True);
        Assert.That(config.ApiKeyUnreadable, Is.False);

        await lockedStorage.SaveDocumentsAsync(Profile, new[] { new DocumentItem { FileName = "a.txt", FilePath = "a.txt" } });
        config.SelectedModelName = "anderes-modell";
        await lockedStorage.SaveAiConfigForProfileAsync(Profile, config);

        Assert.That(Stored(ProfileFile, "AiSettings", "ApiKey"), Is.EqualTo(before));
    }

    [Test]
    public async Task GesperrtGeladen_DannEntsperrt_LeeresFeldLoeschtDenSchluesselNicht()
    {
        var fake = new FakeKeyring();
        var (_, protector) = await ReadyAsync(fake, _dir);
        await new JsonStorageService(_dir, protector).SaveAiConfigAsync(new AiConfig { ApiKey = Key });
        var before = Stored(ConfigFile, "ApiKey");

        fake.Locked = true;
        var dataKey = DataKey(fake);
        await dataKey.TryLoadAsync();
        var storage = new JsonStorageService(_dir, SecretProtector.ForKeyring(dataKey));
        var loaded = await storage.LoadAiConfigAsync();   // Formular gesperrt geladen
        Assert.That(await dataKey.EnsureUnlockedAsync(), Is.True);

        await storage.SaveAiConfigAsync(loaded);           // Feld blieb leer

        Assert.That(Stored(ConfigFile, "ApiKey"), Is.EqualTo(before));
        Assert.That((await storage.LoadAiConfigAsync()).ApiKey, Is.EqualTo(Key));
    }

    [Test]
    public async Task NeuerSchluessel_BeiGesperrtemSchluesselbund_NieSchwaecherGespeichert()
    {
        var fake = new FakeKeyring();
        await ReadyAsync(fake, _dir);
        fake.Locked = true;
        var dataKey = DataKey(fake);
        await dataKey.TryLoadAsync();
        var storage = new JsonStorageService(_dir, SecretProtector.ForKeyring(dataKey));

        Assert.ThrowsAsync<KeyringLockedException>(() => storage.SaveAiConfigAsync(new AiConfig { ApiKey = NewKey }));
        Assert.That(File.Exists(ConfigFile) ? File.ReadAllText(ConfigFile) : string.Empty, Does.Not.Contain(NewKey));
    }

    [Test]
    public async Task RueckfallWert_BeiGesperrtemSchluesselbund_ProfilSchreibenLaesstIhnUnveraendert()
    {
        // Profil mit altem Rückfall-Wert; Schlüsselbund gesperrt → Dokumente speichern ändert den Wert nicht und wirft nicht
        Directory.CreateDirectory(Path.GetDirectoryName(ProfileFile)!);
        var legacy = SecretProtector.Fallback().Protect(Key);
        File.WriteAllText(ProfileFile, new JsonObject
        {
            ["Name"] = Profile, ["Documents"] = new JsonArray(),
            ["AiSettings"] = new JsonObject { ["SelectedProvider"] = (int)AiProviderType.GoogleGemini, ["ApiKey"] = legacy }
        }.ToJsonString());

        var fake = new FakeKeyring();
        await ReadyAsync(fake, _dir);
        fake.Locked = true;
        var dataKey = DataKey(fake);
        await dataKey.TryLoadAsync();
        var storage = new JsonStorageService(_dir, SecretProtector.ForKeyring(dataKey));

        await storage.SaveDocumentsAsync(Profile, Array.Empty<DocumentItem>());

        Assert.That(Stored(ProfileFile, "AiSettings", "ApiKey"), Is.EqualTo(legacy));
        Assert.That((await storage.LoadAiConfigForProfileAsync(Profile))!.ApiKey, Is.EqualTo(Key));
    }

    [Test]
    public async Task GesperrtesKennzeichen_WirdNichtGespeichert()
    {
        var (_, protector) = await ReadyAsync(new FakeKeyring(), _dir);
        await new JsonStorageService(_dir, protector).SaveAiConfigAsync(new AiConfig { ApiKey = Key, ApiKeyLocked = true });

        Assert.That(File.ReadAllText(ConfigFile), Does.Not.Contain("Locked"));
    }

    // ---------------- Migration ----------------

    [Test]
    public async Task Migration_NurWennDerSchluesselbundOhneRueckfrageBereitIst()
    {
        File.WriteAllText(ConfigFile, new JsonObject { ["ApiKey"] = SecretProtector.Fallback().Protect(Key) }.ToJsonString());

        // gesperrt: nichts ändern, keine Abfrage
        var fake = new FakeKeyring { Locked = true };
        var locked = DataKey(fake);
        await locked.TryLoadAsync();
        var lockedProtector = SecretProtector.ForKeyring(locked);
        Assert.That(SecretMigration.HasPendingUpgrades(_dir, lockedProtector), Is.True);
        var result = SecretMigration.Run(_dir, lockedProtector);
        Assert.That(result.MigratedKeys, Is.Zero);
        Assert.That(fake.PromptCount, Is.Zero);

        // offen: Datenschlüssel ohne Abfrage anlegen, dann migrieren (mit Sicherung)
        fake.Locked = false;
        var open = DataKey(fake);
        await open.TryLoadAsync();
        Assert.That(await open.TryCreateQuietlyAsync(), Is.True);
        var openProtector = SecretProtector.ForKeyring(open);
        result = SecretMigration.Run(_dir, openProtector);

        Assert.That(result.MigratedKeys, Is.EqualTo(1));
        Assert.That(result.BackupPath, Is.Not.Null);
        Assert.That(Stored(ConfigFile, "ApiKey"), Does.StartWith(SecretProtector.KeyringPrefix));
        Assert.That(openProtector.Unprotect(Stored(ConfigFile, "ApiKey")).Value, Is.EqualTo(Key));
        Assert.That(fake.PromptCount, Is.Zero);
    }

    [Test]
    public async Task Version130_LiestKrWerteAlsNichtLesbar_GibtNieKlartextAus()
    {
        var (_, protector) = await ReadyAsync(new FakeKeyring(), _dir);
        var stored = protector.Protect(Key);

        // 1.3.0 kennt nur „ss2:dpapi:“ – jedes andere „ss2:“ ist dort nicht lesbar; hier nachgestellt über Windows-Lesart
        Assert.That(stored, Does.StartWith(SecretProtector.FormatPrefix));
        Assert.That(stored, Does.Not.StartWith(SecretProtector.DpapiPrefix));
    }

    // ---------------- Aktive Aktionen und Anzeigen ----------------

    [Test]
    public async Task Dispatcher_EntsperrtNurFuerDiensteMitSchluessel()
    {
        var access = new Mock<IKeyAccess>();
        access.Setup(a => a.EnsureUnlockedAsync(It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var storage = new Mock<IStorageService>();
        storage.Setup(s => s.GetLastActiveProfileNameAsync()).ReturnsAsync(Profile);
        storage.Setup(s => s.LoadAiConfigForProfileAsync(Profile)).ReturnsAsync(new AiConfig { SelectedProvider = AiProviderType.FakeAi, ApiKeyLocked = true });

        await new LlmServiceDispatcher(storage.Object, new HttpClient(new FailingHandler()), access.Object).AskAsync(LlmRequest.Chat("Frage", Array.Empty<string>()));
        access.Verify(a => a.EnsureUnlockedAsync(It.IsAny<CancellationToken>()), Times.Never, "Fake-KI/lokal: nie fragen");

        storage.Setup(s => s.LoadAiConfigForProfileAsync(Profile)).ReturnsAsync(new AiConfig
        {
            SelectedProvider = AiProviderType.OpenAiGpt4, SelectedModelName = "gpt-4o-mini", ApiKeyLocked = true
        });
        var ex = Assert.ThrowsAsync<LlmServiceException>(() =>
            new LlmServiceDispatcher(storage.Object, new HttpClient(new FailingHandler()), access.Object).AskAsync(LlmRequest.Chat("Frage", Array.Empty<string>())));
        Assert.That(ex!.Message, Does.Contain("OpenAI").And.Contain("Schlüsselbund"));
        access.Verify(a => a.EnsureUnlockedAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Dispatcher_NachEntsperrenWirdNeuGelesen()
    {
        var access = new Mock<IKeyAccess>();
        access.Setup(a => a.EnsureUnlockedAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var storage = new Mock<IStorageService>();
        storage.Setup(s => s.GetLastActiveProfileNameAsync()).ReturnsAsync(Profile);
        storage.SetupSequence(s => s.LoadAiConfigForProfileAsync(Profile))
            .ReturnsAsync(new AiConfig { SelectedProvider = AiProviderType.OpenAiGpt4, SelectedModelName = "m", ApiKeyLocked = true })
            .ReturnsAsync(new AiConfig { SelectedProvider = AiProviderType.OpenAiGpt4, SelectedModelName = "m", ApiKey = Key });
        var handler = new RecordingHandler();

        try { await new LlmServiceDispatcher(storage.Object, new HttpClient(handler), access.Object).AskAsync(LlmRequest.Chat("Frage", Array.Empty<string>())); }
        catch (LlmServiceException) { /* Antwort des Fakes ist absichtlich kein gültiges JSON */ }

        Assert.That(handler.Authorization, Does.Contain(Key));
        await Task.CompletedTask;
    }

    [Test]
    public void Websuche_GesperrterSchluessel_GiltAlsEingerichtet_UndMeldetSichBeiAbbruch()
    {
        var settings = new WebSearchSettings { Provider = WebSearchProviderType.Tavily, TavilyApiKeyLocked = true };
        Assert.That(settings.IsConfigured, Is.True, "Häkchen bleibt nutzbar, entsperrt wird bei der Suche");

        var access = new Mock<IKeyAccess>();
        access.Setup(a => a.EnsureUnlockedAsync(It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var storage = new Mock<IStorageService>();
        storage.Setup(s => s.LoadWebSearchSettingsAsync()).ReturnsAsync(settings);
        var dispatcher = new WebSearchDispatcher(storage.Object, new HttpClient(new FailingHandler()), _ => null, access.Object);

        var ex = Assert.ThrowsAsync<WebSearchException>(() =>
            dispatcher.SearchAsync(WebSearchQuery.FromUserQuestion("Frage"), CultureInfo.GetCultureInfo("de")));

        Assert.That(ex!.Message, Does.Contain("Tavily").And.Contain("Schlüsselbund"));
        Assert.That(ex.SettingsCanHelp, Is.False);
        access.Verify(a => a.EnsureUnlockedAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task GeminiTts_GesperrterSchluessel_IstBereit_UndMeldetSichBeimErzeugen()
    {
        var context = new SpeechContext(new SpeechSettings { GeminiApiKeyLocked = true }, null);

        var availability = await new GeminiTextToSpeechService().GetAvailabilityAsync(context);

        Assert.That(availability.Status, Is.EqualTo(SpeechAvailabilityStatus.Ready));
        Assert.That(availability.Message, Does.Contain("Schlüsselbund"));
        Assert.That(GeminiTextToSpeechService.HasLockedKey(context), Is.True);
        var ex = Assert.ThrowsAsync<LlmServiceException>(() => new GeminiTextToSpeechService().TestConnectionAsync(context));
        Assert.That(ex!.Message, Does.Contain("Schlüsselbund"));
    }

    [Test]
    public async Task Einstellungen_GesperrtGeladen_KeinePassiveAbfrage_SpeichernEntsperrt()
    {
        var access = new CountingAccess { Answer = true };
        var storage = new Mock<IStorageService>();
        storage.Setup(s => s.GetLastActiveProfileNameAsync()).ReturnsAsync(Profile);
        storage.Setup(s => s.LoadOutputLanguageAsync(Profile)).ReturnsAsync("ui");
        storage.SetupSequence(s => s.LoadAiConfigForProfileAsync(Profile))
            .ReturnsAsync(new AiConfig { SelectedProvider = AiProviderType.OpenAiGpt4, SelectedModelName = "gpt-4o-mini", ApiKeyLocked = true })
            .ReturnsAsync(new AiConfig { SelectedProvider = AiProviderType.OpenAiGpt4, SelectedModelName = "gpt-4o-mini", ApiKey = Key });
        var llm = new Mock<ILlmService>();
        llm.Setup(l => l.ValidateConnectionAsync(It.IsAny<AiConfig>())).ReturnsAsync(true);
        var vm = new SettingsViewModel(storage.Object, llm.Object, Mock.Of<ILocalLlmDiscoveryService>(), keyAccess: access);

        await vm.InitializeAsync();
        Assert.That(vm.ApiKeyIsLocked, Is.True);
        Assert.That(vm.ApiKeyNeedsReentry, Is.False);
        Assert.That(vm.CanSaveAndConnect, Is.True, "gesperrter Schlüssel zählt als vorhanden");
        Assert.That(access.UnlockCalls, Is.Zero, "Öffnen der Einstellungen fragt nie");

        Assert.That(await vm.SaveAndConnectAsync(), Is.True);
        Assert.That(access.UnlockCalls, Is.EqualTo(1));
        llm.Verify(l => l.ValidateConnectionAsync(It.Is<AiConfig>(c => c.ApiKey == Key)), Times.Once);
    }

    [Test]
    public async Task Einstellungen_EntsperrenAbgebrochen_NeuerSchluesselNichtGespeichert_MitKlarerMeldung()
    {
        var access = new CountingAccess { Answer = false };
        var storage = new Mock<IStorageService>();
        storage.Setup(s => s.GetLastActiveProfileNameAsync()).ReturnsAsync(Profile);
        storage.Setup(s => s.LoadOutputLanguageAsync(Profile)).ReturnsAsync("ui");
        storage.Setup(s => s.LoadAiConfigForProfileAsync(Profile)).ReturnsAsync((AiConfig?)null);
        AiConfig? saved = null;
        storage.Setup(s => s.SaveAiConfigForProfileAsync(Profile, It.IsAny<AiConfig>())).Callback<string, AiConfig>((_, c) => saved = c).Returns(Task.CompletedTask);
        var llm = new Mock<ILlmService>();
        llm.Setup(l => l.ValidateConnectionAsync(It.IsAny<AiConfig>())).ReturnsAsync(true);
        var vm = new SettingsViewModel(storage.Object, llm.Object, Mock.Of<ILocalLlmDiscoveryService>(), keyAccess: access);
        await vm.InitializeAsync();
        vm.SelectedProvider = AiProviderType.OpenAiGpt4;
        vm.AvailableModels.Add("gpt-4o-mini");
        vm.SelectedModelName = "gpt-4o-mini";
        vm.ApiKey = NewKey;

        var ok = await vm.SaveAndConnectAsync();

        Assert.That(ok, Is.False);
        Assert.That(vm.ConnectionStatusMessage, Does.Contain("nicht gespeichert").And.Contain("Schlüsselbund"));
        Assert.That(saved, Is.Not.Null, "übrige Angaben werden gespeichert");
        Assert.That(saved!.ApiKey, Is.Empty);
        Assert.That(saved.ApiKeyLocked, Is.True, "bisheriger Schlüssel bleibt stehen");
        Assert.That(saved.SelectedModelName, Is.EqualTo("gpt-4o-mini"));
    }

    [Test]
    public async Task Websuche_GesperrtGeladen_SpeichernOhneAenderungFragtNicht_UndBehaeltDenSchluessel()
    {
        var access = new CountingAccess { Answer = false };
        var storage = new Mock<IStorageService>();
        storage.Setup(s => s.LoadWebSearchSettingsAsync()).ReturnsAsync(new WebSearchSettings { Provider = WebSearchProviderType.Tavily, TavilyApiKeyLocked = true });
        WebSearchSettings? saved = null;
        storage.Setup(s => s.SaveWebSearchSettingsAsync(It.IsAny<WebSearchSettings>())).Callback<WebSearchSettings>(s => saved = s).Returns(Task.CompletedTask);
        var vm = new WebSearchSettingsViewModel(storage.Object, Mock.Of<IWebSearchService>(), keyAccess: access);

        await vm.LoadAsync();
        Assert.That(vm.TavilyKeyIsLocked, Is.True);
        vm.MaxResults = 3;
        Assert.That(await vm.SaveAsync(), Is.True);

        Assert.That(access.UnlockCalls + access.StoreCalls, Is.Zero);
        Assert.That(saved!.TavilyApiKeyLocked, Is.True);
        Assert.That(saved.TavilyApiKey, Is.Empty);
    }

    [Test]
    public async Task Websuche_NeuerSchluesselBeiGesperrtemSchluesselbund_WirdNichtImNetzGeprueft()
    {
        var access = new CountingAccess { Answer = false };
        var storage = new Mock<IStorageService>();
        storage.Setup(s => s.LoadWebSearchSettingsAsync()).ReturnsAsync(new WebSearchSettings { Provider = WebSearchProviderType.Tavily, TavilyApiKeyLocked = true });
        WebSearchSettings? saved = null;
        storage.Setup(s => s.SaveWebSearchSettingsAsync(It.IsAny<WebSearchSettings>())).Callback<WebSearchSettings>(s => saved = s).Returns(Task.CompletedTask);
        var search = new Mock<IWebSearchService>(MockBehavior.Strict);
        var vm = new WebSearchSettingsViewModel(storage.Object, search.Object, keyAccess: access);
        await vm.LoadAsync();
        vm.TavilyApiKey = NewKey;
        vm.MaxResults = 3;

        Assert.That(await vm.SaveAsync(), Is.False);

        search.Verify(s => s.VerifyAsync(It.IsAny<WebSearchSettings>(), It.IsAny<CancellationToken>()), Times.Never, "erst entsperren, dann prüfen");
        Assert.That(access.StoreCalls, Is.EqualTo(1), "nur einmal zum Entsperren auffordern");
        Assert.That(vm.StatusMessage, Does.Contain("nicht gespeichert").And.Contain("Schlüsselbund"));
        Assert.That(saved, Is.Not.Null, "übrige Angaben werden gespeichert");
        Assert.That(saved!.MaxResults, Is.EqualTo(3));
        Assert.That(saved.TavilyApiKey, Is.Empty);
        Assert.That(saved.TavilyApiKeyLocked, Is.True, "bisheriger Schlüssel bleibt stehen");
    }

    [Test]
    public async Task Websuche_NeuerSchluesselNachEntsperren_WirdGeprueftUndGespeichert_MitEinerAbfrage()
    {
        var access = new CountingAccess { Answer = true };
        var storage = new Mock<IStorageService>();
        storage.Setup(s => s.LoadWebSearchSettingsAsync()).ReturnsAsync(new WebSearchSettings { Provider = WebSearchProviderType.Tavily });
        WebSearchSettings? saved = null;
        storage.Setup(s => s.SaveWebSearchSettingsAsync(It.IsAny<WebSearchSettings>())).Callback<WebSearchSettings>(s => saved = s).Returns(Task.CompletedTask);
        var calls = new List<string>();
        access.OnStore = () => calls.Add("entsperren");
        var search = new Mock<IWebSearchService>();
        search.Setup(s => s.VerifyAsync(It.IsAny<WebSearchSettings>(), It.IsAny<CancellationToken>()))
            .Callback(() => calls.Add("prüfen"))
            .ReturnsAsync(new WebSearchVerification(WebSearchVerificationStatus.Ok));
        var vm = new WebSearchSettingsViewModel(storage.Object, search.Object, keyAccess: access);
        await vm.LoadAsync();
        vm.TavilyApiKey = NewKey;

        Assert.That(await vm.SaveAsync(), Is.True);

        Assert.That(calls, Is.EqualTo(new[] { "entsperren", "prüfen" }));
        Assert.That(saved!.TavilyApiKey, Is.EqualTo(NewKey));
    }

    [Test]
    public async Task Sprachausgabe_NeuerSchluesselBeiGesperrtemSchluesselbund_NichtGespeichert()
    {
        var access = new CountingAccess { Answer = false };
        var storage = new Mock<IStorageService>();
        storage.Setup(s => s.GetLastActiveProfileNameAsync()).ReturnsAsync(Profile);
        storage.Setup(s => s.LoadSpeechSettingsAsync(Profile)).ReturnsAsync(new SpeechSettings());
        SpeechSettings? saved = null;
        storage.Setup(s => s.SaveSpeechSettingsAsync(Profile, It.IsAny<SpeechSettings>())).Callback<string, SpeechSettings>((_, s) => saved = s).Returns(Task.CompletedTask);
        var vm = new SpeechSettingsViewModel(storage.Object, Array.Empty<ITextToSpeechService>(), keyAccess: access);
        await vm.InitializeAsync();
        vm.GeminiApiKey = NewKey;

        Assert.That(await vm.SaveAsync(), Is.False);
        Assert.That(vm.StatusMessage, Does.Contain("nicht gespeichert"));
        Assert.That(saved!.GeminiApiKey, Is.Empty);
        Assert.That(saved.GeminiApiKeyLocked, Is.True);
    }

    [Test]
    public void SchutzHinweise_Schluesselbund_VersprechenNichtMehrAlsDieBindung()
    {
        var keyring = KeyProtectionTexts.Line(Mock.Of<IKeyProtectionInfo>(i => i.Method == SecretProtectionMethod.Keyring));
        var locked = KeyProtectionTexts.Line(Mock.Of<IKeyProtectionInfo>(i => i.Method == SecretProtectionMethod.Keyring && i.IsKeyringLocked));
        var noService = KeyProtectionTexts.Line(Mock.Of<IKeyProtectionInfo>(i => i.Method == SecretProtectionMethod.Fallback && i.FallbackReason == KeyringFallbackReason.NoService));
        var noDefault = KeyProtectionTexts.Line(Mock.Of<IKeyProtectionInfo>(i => i.Method == SecretProtectionMethod.Fallback && i.FallbackReason == KeyringFallbackReason.NoDefaultCollection));

        Assert.That(keyring, Does.Contain("Schlüsselbund").And.Contain("Linux-Kontos"));
        Assert.That(keyring, Does.Not.Contain("sicher").IgnoreCase);
        Assert.That(locked, Does.Contain("gesperrt"));
        Assert.That(noService, Does.Contain("verschleiert").And.Contain("Schlüsselbund-Dienst"));
        Assert.That(noDefault, Does.Contain("verschleiert").And.Contain("Standard-Schlüsselbund"));
    }

    // ---------------- Setup ----------------

    [Test]
    public async Task Deinstallation_EntferntNurDenEintragDiesesOrdners()
    {
        var fake = new FakeKeyring();
        await ReadyAsync(fake, _dir);
        await ReadyAsync(fake, Path.Combine(_dir, "anderer-ordner"));

        Assert.That(await KeyringItem.TryDeleteForAsync(fake, _dir, CancellationToken.None), Is.True);

        Assert.That(fake.Items, Has.Count.EqualTo(1));
        Assert.That(fake.Items[0].Attributes["data-dir"], Is.EqualTo(KeyringItem.DataDirectoryHash(Path.Combine(_dir, "anderer-ordner"))));

        fake.DeleteNeedsPrompt = true;
        Assert.That(await KeyringItem.TryDeleteForAsync(fake, Path.Combine(_dir, "anderer-ordner"), CancellationToken.None), Is.False,
            "verlangt der Schlüsselbund eine Bestätigung, bleibt der Eintrag (ohne Abfrage)");
        Assert.That(fake.PromptCount, Is.Zero);
    }

    // ---------------- Hilfen ----------------

    /// <summary>Schlüsselbund im Speicher: eine Standard-Sammlung, optional gesperrt; zählt Abfragen.</summary>
    private sealed class FakeKeyring : ISecretServiceClient
    {
        public sealed record Item(string Path, string Label, IReadOnlyDictionary<string, string> Attributes, byte[] Secret);

        public List<Item> Items { get; } = new();
        public bool Locked { get; set; }
        public bool HasDefaultCollection { get; set; } = true;
        public bool PromptAnswer { get; set; } = true;
        public bool Hang { get; set; }
        public bool ThrowOnAlias { get; set; }
        public bool DeleteNeedsPrompt { get; set; }
        /// <summary>Abfrage bleibt offen, bis abgebrochen wird (kein Abfrageprogramm, Benutzer reagiert nicht).</summary>
        public bool BlockUnlock { get; set; }
        public int PromptCount { get; private set; }

        private const string Collection = "/org/freedesktop/secrets/collection/login";

        public async Task<string?> GetDefaultCollectionAsync(CancellationToken cancellationToken)
        {
            if (Hang)
                await Task.Delay(Timeout.Infinite, cancellationToken);
            if (ThrowOnAlias)
                throw new InvalidOperationException("Dienst abgestürzt");
            return HasDefaultCollection ? Collection : null;
        }

        public Task<bool> IsLockedAsync(string collection, CancellationToken cancellationToken) => Task.FromResult(Locked);

        public async Task<bool> UnlockAsync(string collection, CancellationToken cancellationToken)
        {
            PromptCount++;
            if (BlockUnlock)
                await Task.Delay(Timeout.Infinite, cancellationToken);
            return await UnlockNowAsync();
        }

        private Task<bool> UnlockNowAsync()
        {
            if (PromptAnswer)
                Locked = false;
            return Task.FromResult(PromptAnswer);
        }

        public Task<IReadOnlyList<string>> SearchAsync(string collection, IReadOnlyDictionary<string, string> attributes, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<string>>(Items.Where(i => attributes.All(a => i.Attributes.TryGetValue(a.Key, out var v) && v == a.Value))
                .Select(i => i.Path).ToList());

        public Task<byte[]?> GetSecretAsync(string item, CancellationToken cancellationToken) =>
            Task.FromResult(Locked ? null : Items.FirstOrDefault(i => i.Path == item)?.Secret);

        public Task<string?> CreateItemAsync(string collection, string label, IReadOnlyDictionary<string, string> attributes, byte[] secret, CancellationToken cancellationToken)
        {
            if (Locked)
                return Task.FromResult<string?>(null);
            var path = Collection + "/" + (Items.Count + 1);
            Items.Add(new Item(path, label, new Dictionary<string, string>(attributes), secret.ToArray()));
            return Task.FromResult<string?>(path);
        }

        public Task<bool> DeleteAsync(string item, CancellationToken cancellationToken)
        {
            if (DeleteNeedsPrompt)
                return Task.FromResult(false);
            Items.RemoveAll(i => i.Path == item);
            return Task.FromResult(true);
        }

        public void Dispose() { }
    }

    private sealed class CountingAccess : IKeyAccess
    {
        public bool Answer { get; set; }
        public int UnlockCalls { get; private set; }
        public int StoreCalls { get; private set; }
        public KeyringState State => Answer ? KeyringState.Ready : KeyringState.Locked;

        public Task<bool> EnsureUnlockedAsync(CancellationToken cancellationToken = default)
        {
            UnlockCalls++;
            return Task.FromResult(Answer);
        }

        public Action? OnStore { get; set; }

        public Task<bool> EnsureCanStoreAsync(CancellationToken cancellationToken = default)
        {
            StoreCalls++;
            OnStore?.Invoke();
            return Task.FromResult(Answer);
        }
    }

    private sealed class FailingHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            throw new HttpRequestException("Kein Netz im Test");
    }

    private sealed class RecordingHandler : HttpMessageHandler
    {
        public string Authorization { get; private set; } = string.Empty;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Authorization = request.Headers.Authorization?.ToString() ?? string.Empty;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError));
        }
    }
}
