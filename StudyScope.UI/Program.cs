using Microsoft.Extensions.DependencyInjection;
using Photino.Blazor;
using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Models;
using StudyScope.Infrastructure.AI;
using StudyScope.Infrastructure.Services;
using StudyScope.UI;
using StudyScope.UI.Services;
using StudyScope.ViewModels;
using StudyScope.Core.Localization;
using System.Globalization;

/// <summary>
/// Startpunkt & Dependency Injection
/// </summary>
class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        // Oberflächensprache vor dem ersten Zugriff auf Texte setzen: STUDYSCOPE_UI_CULTURE (Prüfungen) → Einstellung
        // unter ☰ › Einstellungen › Darstellung (config.json) → Systemsprache → Englisch. Nur als Vorgabe, damit ein
        // späterer Wechsel zur Laufzeit überall wirkt (siehe UiLanguage.ApplyDefaults).
        var startupUi = ReadUiSettings();
        var languageService = new UiLanguageService();
        UiLanguage.ApplyDefaults(languageService.Resolve(startupUi?.Language));

        // API-Schlüssel: Schutz des Betriebssystems (Windows DPAPI, Linux Schlüsselbund, sonst Rückfall wie 1.2.0). Ältere
        // Formate werden vor dem ersten Zugriff neu geschützt (mit Sicherung Backup/keys-1.2-*.zip, nach 30 Tagen gelöscht).
        var (secretProtector, keyAccess) = CreateKeyProtection();
        MigrateStoredKeys(secretProtector, keyAccess as KeyringDataKey);

        var appBuilder = PhotinoBlazorAppBuilder.CreateDefault(args);

        // Services registrieren
        appBuilder.Services.AddSingleton<ISecretProtector>(secretProtector);
        appBuilder.Services.AddSingleton<IKeyProtectionInfo>(secretProtector);
        appBuilder.Services.AddSingleton<IKeyAccess>(keyAccess);
        appBuilder.Services.AddSingleton<KeyringUnlockViewModel>();
        appBuilder.Services.AddSingleton<IStorageService>(_ => new JsonStorageService(null, secretProtector));
        appBuilder.Services.AddSingleton<IDocumentService, DocumentService>();

        // Nur diese EINE Registrierung für ILlmService verwenden:
        appBuilder.Services.AddSingleton<ILlmService>(sp =>
        {
            var httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromMinutes(10) // Timeout auf 10 Minuten erhöhen
            };
            return new LlmServiceDispatcher(sp.GetRequiredService<IStorageService>(), httpClient, sp.GetRequiredService<IKeyAccess>());
        });

        appBuilder.Services.AddSingleton<IFileOpenerService, FileOpenerService>();
        appBuilder.Services.AddSingleton<IExternalLinkOpener, ExternalLinkOpener>();

        // Zoom der ganzen Oberfläche über den Zoom des WebViews (☰ › Einstellungen › Darstellung, Strg + Mausrad)
        appBuilder.Services.AddSingleton<IWindowZoom, PhotinoWindowZoom>();
        appBuilder.Services.AddSingleton<ZoomViewModel>(sp => new ZoomViewModel(
            sp.GetRequiredService<IStorageService>(), sp.GetRequiredService<IWindowZoom>()));

        // Websuche (nur nach Einschalten je Profil): eigener HttpClient, Zeitlimit je Anfrage im Dienst (15 s)
        appBuilder.Services.AddSingleton<IWebSearchService>(sp =>
            new WebSearchDispatcher(sp.GetRequiredService<IStorageService>(), new HttpClient { Timeout = TimeSpan.FromSeconds(60) }, keyAccess: sp.GetRequiredService<IKeyAccess>()));
        appBuilder.Services.AddSingleton<WebSearchSettingsViewModel>(sp => new WebSearchSettingsViewModel(
            sp.GetRequiredService<IStorageService>(), sp.GetRequiredService<IWebSearchService>(), sp.GetRequiredService<IExternalLinkOpener>(),
            sp.GetRequiredService<IKeyProtectionInfo>(), sp.GetRequiredService<IKeyAccess>()));
        appBuilder.Services.AddSingleton<IFlashcardService, FlashcardService>();
        appBuilder.Services.AddSingleton<IMindmapService>(sp => new MindmapService(sp.GetRequiredService<ILlmService>()));
        appBuilder.Services.AddSingleton<IPresentationService>(sp => new PresentationService(sp.GetRequiredService<ILlmService>()));
        appBuilder.Services.AddSingleton<IQuizService>(sp => new QuizService(sp.GetRequiredService<ILlmService>()));
        appBuilder.Services.AddSingleton<IReportService>(sp => new ReportService(sp.GetRequiredService<ILlmService>()));
        appBuilder.Services.AddSingleton<IDataTableService>(sp => new DataTableService(sp.GetRequiredService<ILlmService>()));
        appBuilder.Services.AddSingleton<ILocalLlmDiscoveryService, LocalLlmDiscoveryService>();
        appBuilder.Services.AddSingleton<IAudioScriptService>(sp => new AudioScriptService(sp.GetRequiredService<ILlmService>()));
        appBuilder.Services.AddSingleton<IVideoScriptService>(sp => new VideoScriptService(sp.GetRequiredService<ILlmService>()));

        // Export über ein vorhandenes ffmpeg (optional, nicht mitgeliefert): MP3, MP4; SkiaSharp lädt erst beim MP4-Export
        appBuilder.Services.AddSingleton<IFfmpegService>(sp => new FfmpegService(sp.GetRequiredService<IStorageService>()));
        appBuilder.Services.AddSingleton<IAudioTranscoder>(sp => new FfmpegAudioTranscoder(sp.GetRequiredService<IFfmpegService>()));
        appBuilder.Services.AddSingleton<IVideoMp4Exporter>(sp => new VideoMp4Exporter(sp.GetRequiredService<IFfmpegService>()));
        appBuilder.Services.AddSingleton<ExportSettingsViewModel>(sp => new ExportSettingsViewModel(
            sp.GetRequiredService<IStorageService>(), sp.GetRequiredService<IFfmpegService>()));

        // Sprachausgabe: Systemstimme (Web Speech API der WebView), Offline-Stimme (Piper als eigener Prozess, Programm und
        // Stimmen auf Wunsch im lokalen Datenordner) und Gemini TTS, im Reiter „Audio“/„Video“ je Profil wählbar
        appBuilder.Services.AddSingleton<BrowserSpeechService>();
        appBuilder.Services.AddSingleton<IOfflineVoiceManager>(_ => new PiperVoiceManager());
        appBuilder.Services.AddSingleton<ITextToSpeechService>(sp => sp.GetRequiredService<BrowserSpeechService>());
        // Offline-Stimme nur anbieten, wenn es ein Programm für dieses System gibt (Windows und Linux, je x64) – sonst
        // kein ausgegrauter Eintrag in Audio/Video, die Einstellungen nennen die unterstützten Systeme
        if (PiperCatalog.IsSupportedOnThisPlatform)
            appBuilder.Services.AddSingleton<ITextToSpeechService>(sp => new PiperTextToSpeechService(sp.GetRequiredService<IOfflineVoiceManager>()));
        appBuilder.Services.AddSingleton<ITextToSpeechService>(_ => new GeminiTextToSpeechService());
        appBuilder.Services.AddSingleton<BrowserAudioPlayer>();
        appBuilder.Services.AddSingleton<IAudioFilePlayer>(sp => sp.GetRequiredService<BrowserAudioPlayer>());

        // ViewModels registrieren
        // Audio und Video teilen sich Player und Systemstimme: es läuft immer nur eine Wiedergabe
        appBuilder.Services.AddSingleton<PlaybackCoordinator>();
        // Websuche je Profil (Häkchen in der Seitenleiste): Zustand und Hinweis über das DocumentListViewModel
        // „📄 Als Dokument übernehmen“: Chat-Antworten als Textdatei unter <Benutzerdaten>/ChatAnswers/<Profil>/
        appBuilder.Services.AddSingleton<IChatAnswerDocumentService>(_ => new ChatAnswerDocumentService(AppPaths.UserDataDirectory));
        appBuilder.Services.AddSingleton<DocumentListViewModel>(sp => new DocumentListViewModel(
            sp.GetRequiredService<IStorageService>(), sp.GetRequiredService<IDocumentService>(), sp.GetRequiredService<IWebSearchService>())
        {
            AnswerDocuments = sp.GetRequiredService<IChatAnswerDocumentService>(),
            ProfileData = new ProfileDataService(AppPaths.UserDataDirectory)
        });
        appBuilder.Services.AddSingleton<LayoutViewModel>();
        appBuilder.Services.AddSingleton<CleanupViewModel>();
        appBuilder.Services.AddSingleton<StudyScope.ViewModels.Menu.AppMenuViewModel>();
        appBuilder.Services.AddSingleton<IUiLanguageService>(languageService);
        // Sprache der KI-Ergebnisse je Profil (Profil → global → wie Oberfläche), an alle erzeugenden ViewModels
        appBuilder.Services.AddSingleton<IOutputLanguageProvider>(sp => new OutputLanguageProvider(sp.GetRequiredService<IStorageService>()));
        appBuilder.Services.AddSingleton<AppearanceViewModel>();
        //appBuilder.Services.AddSingleton<ChatViewModel>();
        appBuilder.Services.AddSingleton<ChatViewModel>(sp =>
        new ChatViewModel(
            sp.GetRequiredService<ILlmService>(),
            sp.GetRequiredService<IDocumentService>(),
            sp.GetRequiredService<DocumentListViewModel>()
        ) { OutputLanguageProvider = sp.GetRequiredService<IOutputLanguageProvider>(), WebSearch = sp.GetRequiredService<IWebSearchService>() });

        // IUiLanguageService, IKeyProtectionInfo und IKeyAccess löst der Container über die optionalen Parameter auf
        appBuilder.Services.AddSingleton<SettingsViewModel>();
        appBuilder.Services.AddSingleton<FlashcardViewModel>();
        appBuilder.Services.AddSingleton<MindmapViewModel>();
        appBuilder.Services.AddSingleton<PresentationViewModel>();
        appBuilder.Services.AddSingleton<QuizViewModel>(sp => new QuizViewModel(sp.GetRequiredService<IQuizService>(), sp.GetRequiredService<IDocumentService>(),
            outputLanguage: sp.GetRequiredService<IOutputLanguageProvider>()));
        appBuilder.Services.AddSingleton<DataTableViewModel>(sp => new DataTableViewModel(sp.GetRequiredService<IDataTableService>(), sp.GetRequiredService<IDocumentService>(),
            sp.GetRequiredService<IOutputLanguageProvider>())
        { WebSearch = new WebSearchConsent(sp.GetRequiredService<IWebSearchService>(), sp.GetRequiredService<IStorageService>()) });
        appBuilder.Services.AddSingleton<AudioViewModel>(sp => new AudioViewModel(
            sp.GetRequiredService<IAudioScriptService>(),
            sp.GetRequiredService<IDocumentService>(),
            sp.GetRequiredService<IStorageService>(),
            sp.GetServices<ITextToSpeechService>(),
            sp.GetRequiredService<IAudioFilePlayer>(),
            sp.GetRequiredService<PlaybackCoordinator>(),
            sp.GetService<IAudioTranscoder>(),
            sp.GetRequiredService<IOutputLanguageProvider>())
        { KeyAccess = sp.GetRequiredService<IKeyAccess>(), OfflineVoiceManager = sp.GetRequiredService<IOfflineVoiceManager>() });
        appBuilder.Services.AddSingleton<VideoViewModel>(sp => new VideoViewModel(
            sp.GetRequiredService<IVideoScriptService>(),
            sp.GetRequiredService<IPresentationService>(),
            sp.GetRequiredService<IDocumentService>(),
            sp.GetRequiredService<IStorageService>(),
            sp.GetServices<ITextToSpeechService>(),
            sp.GetRequiredService<IAudioFilePlayer>(),
            sp.GetRequiredService<PlaybackCoordinator>(),
            transcoder: sp.GetService<IAudioTranscoder>(),
            mp4: sp.GetService<IVideoMp4Exporter>(),
            outputLanguage: sp.GetRequiredService<IOutputLanguageProvider>()) { KeyAccess = sp.GetRequiredService<IKeyAccess>() });
        appBuilder.Services.AddSingleton<OfflineVoiceSettingsViewModel>(sp => new OfflineVoiceSettingsViewModel(
            sp.GetRequiredService<IOfflineVoiceManager>(),
            sp.GetRequiredService<IExternalLinkOpener>(),
            sp.GetServices<ITextToSpeechService>()) { Coordinator = sp.GetRequiredService<PlaybackCoordinator>() });
        appBuilder.Services.AddSingleton<SpeechSettingsViewModel>(sp => new SpeechSettingsViewModel(
            sp.GetRequiredService<IStorageService>(),
            sp.GetServices<ITextToSpeechService>(),
            sp.GetRequiredService<IKeyProtectionInfo>(),
            sp.GetRequiredService<IKeyAccess>()));
        appBuilder.Services.AddSingleton<ReportViewModel>(sp => new ReportViewModel(
            sp.GetRequiredService<IReportService>(),
            sp.GetRequiredService<IDocumentService>(),
            sp.GetRequiredService<IMindmapService>(),
            sp.GetRequiredService<IFlashcardService>(),
            sp.GetRequiredService<IQuizService>(),
            sp.GetRequiredService<IPresentationService>(),
            sp.GetRequiredService<IDataTableService>(),
            sp.GetRequiredService<IAudioScriptService>(),
            sp.GetRequiredService<IVideoScriptService>(),
            sp.GetService<IAudioTranscoder>(),
            sp.GetRequiredService<IOutputLanguageProvider>())
        {
            WebSearch = new WebSearchConsent(sp.GetRequiredService<IWebSearchService>(), sp.GetRequiredService<IStorageService>()),
            LinkOpener = sp.GetRequiredService<IExternalLinkOpener>()
        });

        // Root-Komponente setzen
        appBuilder.RootComponents.Add<App>("#app");

        var app = appBuilder.Build();

        // Photino protokolliert sonst jeden Fensteraufruf und jede Oberflächen-Aktualisierung auf der Konsole
        // (unter Linux im Terminal sichtbar). Die Meldungen während Build() erscheinen weiterhin.
        app.MainWindow.SetLogVerbosity(0);
        DesktopDialogs.MainWindow = app.MainWindow;

        // 1. Fenstertitel korrekt auf StudyScope setzen
        app.MainWindow.SetTitle("StudyScope");
        // Icon-Pfad relativ zum Programmordner, unabhängig vom Arbeitsverzeichnis (z. B. Start über Verknüpfung)
        app.MainWindow.SetIconFile(Path.Combine(AppContext.BaseDirectory, "wwwroot", "favicon.ico"));
        //app.MainWindow.SetSize(new System.Drawing.Size(1200, 800));

        // DevTools aktivieren (ermöglicht F12 und Rechtsklick -> Untersuchen)
#if DEBUG
        app.MainWindow.SetDevToolsEnabled(true);
#else
        app.MainWindow.SetDevToolsEnabled(false);
#endif

        //app.MainWindow.SetFullScreen(true);
        app.MainWindow.SetSize(1850, 1150);
        app.MainWindow.SetMinSize(1000, 700);

        app.MainWindow.Center(); // Zentriert das Fenster auf dem Bildschirm

        // Gespeicherten Zoom als Startwert: Photino wendet ihn an, sobald der WebView geladen ist (kein Aufblitzen in 100 %)
        var startupZoom = UiZoom.Normalize(startupUi?.Zoom ?? 0);
        if (startupZoom != UiZoom.Default) app.MainWindow.Zoom = startupZoom;

        // Profil löschen: vorher bricht jeder Bereich seine Aufträge und Wiedergaben dieses Profils ab
        var documentList = app.Services.GetRequiredService<DocumentListViewModel>();
        var chatViewModel = app.Services.GetRequiredService<ChatViewModel>();
        documentList.ProfileDeleting = new Func<string, Task>[]
        {
            chatViewModel.ReleaseProfileAsync,
            app.Services.GetRequiredService<FlashcardViewModel>().ReleaseProfileAsync,
            app.Services.GetRequiredService<MindmapViewModel>().ReleaseProfileAsync,
            app.Services.GetRequiredService<PresentationViewModel>().ReleaseProfileAsync,
            app.Services.GetRequiredService<QuizViewModel>().ReleaseProfileAsync,
            app.Services.GetRequiredService<DataTableViewModel>().ReleaseProfileAsync,
            app.Services.GetRequiredService<ReportViewModel>().ReleaseProfileAsync,
            app.Services.GetRequiredService<AudioViewModel>().ReleaseProfileAsync,
            app.Services.GetRequiredService<VideoViewModel>().ReleaseProfileAsync
        };
        documentList.ProfileDeleted = chatViewModel.ForgetProfile;

        // Beim Schließen eine laufende Audio- bzw. Video-Wiedergabe beenden (nicht abwarten: der Aufruf ginge über die WebView)
        var audioViewModel = app.Services.GetRequiredService<AudioViewModel>();
        var videoViewModel = app.Services.GetRequiredService<VideoViewModel>();
        app.MainWindow.RegisterWindowClosingHandler((_, _) =>
        {
            _ = audioViewModel.ReleaseOfflineVoiceAsync();
            _ = videoViewModel.ReleaseOfflineVoiceAsync();
            return false; // Schließen nicht verhindern
        });
                
        AppDomain.CurrentDomain.UnhandledException += (sender, error) =>
        {
            // Logging falls nötig
        };

        app.Run();
    }

    /// <summary>
    /// Schutz der Schlüssel: unter Linux über den Schlüsselbund, sofern ein Standard-Schlüsselbund erreichbar ist –
    /// beim Start ohne jede Abfrage (gesperrt → Status „gesperrt“, entsperrt wird erst bei einer aktiven Aktion).
    /// </summary>
    private static (SecretProtector Protector, IKeyAccess Access) CreateKeyProtection()
    {
        if (!OperatingSystem.IsLinux())
            return (SecretProtector.ForCurrentPlatform(), NoKeyring.Instance);

        var keyring = KeyringDataKey.ForUserDataDirectory(AppPaths.UserDataDirectory);
        try
        {
            keyring.TryLoadAsync().WaitAsync(TimeSpan.FromSeconds(10)).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            // Nie den Start abbrechen: ohne Antwort gilt der Rückfall
            System.Diagnostics.Debug.WriteLine($"Schlüsselbund: {ex.Message}");
        }
        return (SecretProtector.ForKeyring(keyring), keyring);
    }

    /// <summary>Schützt API-Schlüssel in älteren Formaten neu (siehe <see cref="SecretMigration"/>); Fehler brechen den Start nie ab.</summary>
    private static void MigrateStoredKeys(ISecretProtector protector, KeyringDataKey? keyring)
    {
        try
        {
            // Unter Linux braucht die Migration einen Datenschlüssel; angelegt wird er nur, wenn das ohne Abfrage geht
            if (keyring is { State: KeyringState.Ready, HasKey: false } && SecretMigration.HasPendingUpgrades(AppPaths.UserDataDirectory, protector))
                keyring.TryCreateQuietlyAsync().WaitAsync(TimeSpan.FromSeconds(10)).GetAwaiter().GetResult();

            var result = SecretMigration.Run(AppPaths.UserDataDirectory, protector);
            foreach (var error in result.Errors)
                System.Diagnostics.Debug.WriteLine($"Schlüssel-Migration: {error}");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Schlüssel-Migration fehlgeschlagen: {ex.Message}");
        }
    }

    /// <summary>
    /// Gespeicherte Oberflächen-Einstellungen aus <c>config.json</c> (Sprache, Zoom), vor dem Aufbau der Dienste.
    /// Eine fehlende oder nicht lesbare Datei ergibt null (= wie System, 100 %).
    /// </summary>
    private static UiSettings? ReadUiSettings()
    {
        try
        {
            return new JsonStorageService().LoadUiSettingsAsync().GetAwaiter().GetResult();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}