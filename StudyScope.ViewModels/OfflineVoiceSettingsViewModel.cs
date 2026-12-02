using System.ComponentModel;
using System.Runtime.CompilerServices;
using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Localization;
using StudyScope.Core.Models;
using StudyScope.ViewModels.Resources;

namespace StudyScope.ViewModels;

/// <summary>Eine Stimme der Offline-Stimme in der Liste der Einstellungen.</summary>
/// <param name="Accent">Regionale Aussprache („Flämisch“), null = keine.</param>
/// <param name="SharedNote">Hinweis „gehört zum selben Paket wie …“ bei Stimmen eines gemeinsamen Modells, sonst null.</param>
/// <param name="IsPodcastVoice">Zweite Stimme der Sprache – gedacht für die zweite Rolle im Podcast.</param>
public sealed record OfflineVoiceItem(string Key, string Name, string LanguageName, string GenderText, string SizeText, string License,
    string Attribution, string SourceUrl, bool IsInstalled, string Language, string? Accent = null, string? SharedNote = null,
    bool IsPodcastVoice = false);

/// <summary>
/// Bereich „Offline-Stimme (Piper)“ in Einstellungen › Sprachausgabe: Zustand von Programm, Visual-C++-Laufzeit und
/// Stimmen, Herunterladen nur nach Bestätigung (Größe, Quelle, „keine Texte ins Netz“), Fortschritt mit Abbrechen,
/// Entfernen mit Rückfrage, kurze Probe ohne Netz, Link zum offiziellen Installer der Laufzeit.
/// Fehlt das Programm, lädt „Stimme herunterladen“ es mit (eine Bestätigung für beides).
/// </summary>
public sealed class OfflineVoiceSettingsViewModel : INotifyPropertyChanged
{
    /// <summary>Kennung des Programms in <see cref="PendingDownload"/>/<see cref="PendingRemove"/>.</summary>
    public const string EngineKey = "engine";

    private readonly IOfflineVoiceManager _manager;
    private readonly IExternalLinkOpener? _links;
    private readonly IAudioFileSpeechService? _piper;
    private CancellationTokenSource? _downloadCts;

    public OfflineVoiceSettingsViewModel(IOfflineVoiceManager manager, IExternalLinkOpener? links = null, IEnumerable<ITextToSpeechService>? speechServices = null)
    {
        _manager = manager;
        _links = links;
        _piper = speechServices?.OfType<IAudioFileSpeechService>().FirstOrDefault(s => s.Provider == SpeechProviderType.Piper);
        _manager.Changed += () => OnPropertyChanged(string.Empty);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Beendet vor „Entfernen“ und vor der Installation des Programms alle Wiedergaben (Audio, Video) und gibt die
    /// Offline-Stimme frei – ein laufendes Vorlesen hielte sonst Programm bzw. Stimme offen (fehlt in Tests).
    /// </summary>
    public PlaybackCoordinator? Coordinator { get; set; }

    private Task StopAllPlaybackAsync() => Coordinator?.StopAllAsync() ?? Task.CompletedTask;

    /// <summary>Etwas wurde installiert oder entfernt (z. B. damit Audio/Video die Verfügbarkeit neu prüfen).</summary>
    public event Action? Changed;

    public bool IsPlatformSupported => _manager.Engine != null;

    public bool IsRuntimeAvailable => _manager.IsRuntimeAvailable;

    /// <summary>Linux: die glibc ist älter als das Programm verlangt – kein Download möglich.</summary>
    public bool IsSystemTooOld =>
        _manager.Engine?.MinimumGlibc is { } minimum && _manager.SystemGlibcVersion is { } actual && actual < minimum;

    public bool IsEngineInstalled => _manager.IsEngineInstalled;

    /// <summary>Installiert ist nur ein älterer Programmstand (z. B. aus StudyScope 1.6.0) – „Aktualisieren“ statt „Herunterladen“.</summary>
    public bool IsEngineOutdated => !IsEngineInstalled && _manager.OutdatedEngineVersion != null;

    /// <summary>Zustand des Programms in der Zeile: „Heruntergeladen“, „Programm-Update verfügbar (ca. … MB)“ oder „Nicht heruntergeladen“.</summary>
    public string EngineStateText =>
        IsEngineInstalled ? VmStrings.OfflineVoice_Installed
        : IsEngineOutdated ? Loc.Format(VmStrings.OfflineVoice_UpdateAvailable, ("size", Megabytes(_manager.Engine?.Archive.Size ?? 0)))
        : VmStrings.OfflineVoice_NotInstalled;

    /// <summary>Das Programm ist im Katalog mit Adresse und Prüfsumme hinterlegt (sonst kein Download möglich).</summary>
    public bool IsEnginePublished => _manager.Engine is { Archive.Size: > 0 } engine && engine.Archive.Sha256.Length == 64;

    public string EngineVersion => PiperCatalog.EngineVersion;

    /// <summary>Downloadgröße des Programms; null, solange sie nicht im Katalog steht.</summary>
    public string? EngineSizeText => _manager.Engine is { Archive.Size: > 0 } engine ? SizeText(engine.Archive.Size) : null;

    public string RootDirectory => _manager.RootDirectory;

    public string RuntimeDownloadUrl => _manager.RuntimeDownloadUrl;

    /// <summary>Hinweis, warum die Offline-Stimme hier nicht eingerichtet werden kann (null = kein Hindernis).</summary>
    public string? BlockingHint =>
        !IsPlatformSupported ? VmStrings.OfflineVoice_PlatformNotSupported
        : IsSystemTooOld ? Loc.Format(VmStrings.OfflineVoice_SystemTooOld,
            ("found", _manager.SystemGlibcVersion?.ToString(2) ?? "?"), ("required", _manager.Engine!.MinimumGlibc!.ToString(2)))
        : !IsEnginePublished && !IsEngineInstalled ? VmStrings.OfflineVoice_EngineNotPublished
        : null;

    public IReadOnlyList<OfflineVoiceItem> Voices =>
        PiperCatalog.Languages
            .SelectMany(language => PiperCatalog.VoicesFor(language).Select((v, i) => (Language: language, Entry: v, Index: i)))
            .Select(x => new OfflineVoiceItem(x.Entry.Voice.Key, x.Entry.Voice.Name, UiLanguage.NativeName(x.Language),
                x.Entry.IsFemale ? VmStrings.OfflineVoice_Female : VmStrings.OfflineVoice_Male,
                SizeText(x.Entry.Voice.DownloadSize), x.Entry.Voice.License, OfflineVoiceAttribution.For(x.Entry.Voice), x.Entry.Voice.SourceUrl,
                _manager.IsVoiceInstalled(x.Entry.Voice.Key), x.Language, AudioViewModel.OfflineVoiceAccent(x.Entry.Voice),
                SharedNote(x.Entry.Voice), x.Index > 0))
            .ToList();

    /// <summary>„Gehört zum selben Paket wie …“ für Stimmen eines Modells mit mehreren Sprechern (sonst null).</summary>
    public static string? SharedNote(PiperVoiceInfo voice) =>
        PiperCatalog.SharingModel(voice) is { Count: > 0 } others
            ? Loc.Format(VmStrings.OfflineVoice_SharedModel, ("voices", Names(others)))
            : null;

    /// <summary>Namen mehrerer Stimmen, verbunden mit dem Muster der Sprache (<c>OfflineVoice_Note_Join</c>).</summary>
    private static string Names(IEnumerable<PiperVoiceInfo> voices) =>
        voices.Select(v => v.Name).Aggregate((first, next) => Loc.Format(VmStrings.OfflineVoice_Note_Join, ("first", first), ("next", next)));

    /// <summary>Rückfrage beim Entfernen: Bei einem gemeinsamen Modell werden die anderen Stimmen mit entfernt (sonst null).</summary>
    public string? RemoveNote =>
        PendingRemove is { } key && key != EngineKey && PiperCatalog.Voice(key) is { } voice
        && PiperCatalog.SharingModel(voice) is { Count: > 0 } others
            ? Loc.Format(VmStrings.OfflineVoice_RemoveShared, ("voices", Names(others)))
            : null;

    // ---------------- Zustand der Vorgänge ----------------

    private string? _pendingDownload;
    /// <summary>Kennung, für die gerade die Bestätigung des Downloads angezeigt wird (<see cref="EngineKey"/> oder Stimme).</summary>
    public string? PendingDownload { get => _pendingDownload; private set { _pendingDownload = value; OnPropertyChanged(); OnPropertyChanged(nameof(ConfirmText)); } }

    private string? _pendingRemove;
    public string? PendingRemove { get => _pendingRemove; private set { _pendingRemove = value; OnPropertyChanged(); OnPropertyChanged(nameof(RemoveNote)); } }

    private string? _downloading;
    /// <summary>Kennung, die gerade heruntergeladen wird; null = kein Download.</summary>
    public string? Downloading { get => _downloading; private set { _downloading = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsBusy)); } }

    private bool _isTesting;
    public bool IsTesting { get => _isTesting; private set { _isTesting = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsBusy)); } }

    public bool IsBusy => Downloading != null || IsTesting;

    private double _progress;
    public double Progress { get => _progress; private set { _progress = value; OnPropertyChanged(); } }

    private string _progressText = string.Empty;
    public string ProgressText { get => _progressText; private set { _progressText = value; OnPropertyChanged(); } }

    private string? _statusMessage;
    public string? StatusMessage { get => _statusMessage; private set { _statusMessage = value; OnPropertyChanged(); } }

    private bool _isError;
    public bool IsError { get => _isError; private set { _isError = value; OnPropertyChanged(); } }

    private string? _statusDetail;
    /// <summary>Technische Einzelheiten zum letzten Fehler (einklappbar).</summary>
    public string? StatusDetail { get => _statusDetail; private set { _statusDetail = value; OnPropertyChanged(); } }

    /// <summary>Der Download-Knopf einer Kennung ist nutzbar.</summary>
    public bool CanDownload(string key) =>
        !IsBusy && BlockingHint == null
        && (key == EngineKey
            ? !IsEngineInstalled && IsEnginePublished
            : !_manager.IsVoiceInstalled(key) && (IsEngineInstalled || IsEnginePublished));

    public bool CanTest(string language) =>
        !IsBusy && _piper != null && _manager.ProblemFor(language) == OfflineVoiceProblem.None;

    /// <summary>Probe genau dieser Stimme möglich (Programm und Stimme installiert, nichts läuft).</summary>
    public bool CanTestVoice(OfflineVoiceItem voice) => voice.IsInstalled && CanTest(voice.Language);

    // ---------------- Herunterladen ----------------

    /// <summary>Was zu <paramref name="key"/> heruntergeladen wird: bei einer Stimme ohne Programm beides.</summary>
    private (string Item, long Size, string Source, bool WithEngine, PiperVoiceInfo? Voice) Plan(string key)
    {
        var engineSize = _manager.Engine?.Archive.Size ?? 0;
        if (key == EngineKey)
            return (IsEngineOutdated ? Loc.Format(VmStrings.OfflineVoice_UpdateItem, ("version", EngineVersion)) : VmStrings.OfflineVoice_ProgramItem,
                engineSize, VmStrings.OfflineVoice_SourceGitHub, true, null);

        var voice = PiperCatalog.Voice(key);
        if (voice == null)
            return (key, 0, string.Empty, false, null);
        var withEngine = !IsEngineInstalled;
        return withEngine
            ? (Loc.Format(VmStrings.OfflineVoice_ProgramAndVoice, ("voice", voice.Name)), engineSize + voice.DownloadSize, VmStrings.OfflineVoice_SourceBoth, true, voice)
            : (Loc.Format(VmStrings.OfflineVoice_VoiceItem, ("voice", voice.Name)), voice.DownloadSize, VmStrings.OfflineVoice_SourceHuggingFace, false, voice);
    }

    /// <summary>Text der Bestätigung (Größe, Quelle, „keine Texte ins Netz“).</summary>
    public string? ConfirmText
    {
        get
        {
            if (PendingDownload is not { } key) return null;
            var plan = Plan(key);
            if (key == EngineKey && _manager.OutdatedEngineVersion is { } old && !IsEngineInstalled)
                return Loc.Format(VmStrings.OfflineVoice_ConfirmUpdate, ("item", plan.Item), ("size", Megabytes(plan.Size)),
                    ("source", plan.Source), ("old", old));
            return Loc.Format(VmStrings.OfflineVoice_ConfirmDownload, ("item", plan.Item), ("size", Megabytes(plan.Size)), ("source", plan.Source));
        }
    }

    public void AskDownload(string key)
    {
        if (!CanDownload(key)) return;
        PendingRemove = null;
        StatusMessage = null;
        PendingDownload = key;
    }

    public void CancelConfirmation()
    {
        PendingDownload = null;
        PendingRemove = null;
    }

    /// <summary>Lädt nach der Bestätigung herunter; Fortschritt über <see cref="Progress"/>, Abbruch über <see cref="CancelDownload"/>.</summary>
    public async Task ConfirmDownloadAsync()
    {
        if (PendingDownload is not { } key || IsBusy) return;
        PendingDownload = null;
        var plan = Plan(key);
        var isUpdate = key == EngineKey && IsEngineOutdated;
        Downloading = key;
        Progress = 0;
        ProgressText = Loc.Format(VmStrings.OfflineVoice_Progress, ("item", plan.Item), ("percent", 0), ("size", Megabytes(plan.Size)));
        StatusMessage = null;
        StatusDetail = null;
        _downloadCts = new CancellationTokenSource();
        var token = _downloadCts.Token;

        try
        {
            long offset = 0;
            var report = new SynchronousProgress<OfflineDownloadProgress>(p =>
            {
                var fraction = plan.Size <= 0 ? 0 : Math.Clamp((offset + p.Received) / (double)plan.Size, 0, 1);
                Progress = fraction;
                ProgressText = Loc.Format(VmStrings.OfflineVoice_Progress, ("item", plan.Item),
                    ("percent", (int)Math.Floor(fraction * 100)), ("size", Megabytes(plan.Size)));
            });

            if (plan.WithEngine && !IsEngineInstalled)
            {
                await StopAllPlaybackAsync();
                await _manager.InstallEngineAsync(report, token);
                offset = _manager.Engine?.Archive.Size ?? 0;
            }
            if (plan.Voice != null)
                await _manager.InstallVoiceAsync(plan.Voice.Key, report, token);

            IsError = false;
            StatusMessage = isUpdate ? Loc.Format(VmStrings.OfflineVoice_Updated, ("version", EngineVersion))
                : plan.WithEngine && plan.Voice != null
                ? Loc.Format(VmStrings.OfflineVoice_DoneBoth, ("voice", plan.Voice.Name))
                : Loc.Format(VmStrings.OfflineVoice_Done, ("item", plan.Item));
        }
        catch (OperationCanceledException)
        {
            IsError = false;
            StatusMessage = VmStrings.OfflineVoice_Cancelled;
        }
        catch (OfflineVoiceException ex)
        {
            IsError = true;
            StatusMessage = $"⚠️ {ex.Message}";
            StatusDetail = string.IsNullOrWhiteSpace(ex.Detail) ? null : ex.Detail;
        }
        finally
        {
            _downloadCts?.Dispose();
            _downloadCts = null;
            Downloading = null;
            Progress = 0;
            ProgressText = string.Empty;
            OnPropertyChanged(string.Empty);
            Changed?.Invoke();
        }
    }

    public void CancelDownload() => _downloadCts?.Cancel();

    // ---------------- Entfernen ----------------

    public void AskRemove(string key)
    {
        if (IsBusy) return;
        PendingDownload = null;
        StatusMessage = null;
        PendingRemove = key;
    }

    public async Task ConfirmRemoveAsync()
    {
        if (PendingRemove is not { } key || IsBusy) return;
        PendingRemove = null;
        await StopAllPlaybackAsync();
        var item = key == EngineKey
            ? VmStrings.OfflineVoice_ProgramItem
            : Loc.Format(VmStrings.OfflineVoice_VoiceItem, ("voice", PiperCatalog.Voice(key)?.Name ?? key));

        if (key == EngineKey) _manager.RemoveEngine();
        else _manager.RemoveVoice(key);

        var removed = key == EngineKey ? !IsEngineInstalled : !_manager.IsVoiceInstalled(key);
        IsError = !removed;
        StatusDetail = null;
        StatusMessage = removed
            ? Loc.Format(VmStrings.OfflineVoice_Removed, ("item", item))
            : Loc.Format(VmStrings.OfflineVoice_RemoveFailed, ("item", item));
        OnPropertyChanged(string.Empty);
        Changed?.Invoke();
    }

    // ---------------- Probe, Laufzeit, erneut prüfen ----------------

    /// <summary>Spricht einen kurzen Satz in <paramref name="language"/> (ohne Netz) und meldet das Ergebnis.</summary>
    public Task TestAsync(string language) => TestAsync(language, null);

    /// <summary>Spricht den Probesatz mit genau der Stimme <paramref name="voiceKey"/> (null = Hauptstimme der Sprache).</summary>
    public async Task TestAsync(string language, string? voiceKey)
    {
        if (!CanTest(language) || _piper == null) return;
        IsTesting = true;
        StatusMessage = null;
        StatusDetail = null;
        try
        {
            var message = await _piper.TestConnectionAsync(new SpeechContext(new SpeechSettings(), null, language, OfflineVoiceKey: voiceKey));
            IsError = false;
            StatusMessage = message;
        }
        catch (LlmServiceException ex)
        {
            IsError = true;
            StatusMessage = $"⚠️ {ex.Message}";
            StatusDetail = string.IsNullOrWhiteSpace(ex.Detail) ? null : ex.Detail;
        }
        finally
        {
            IsTesting = false;
        }
    }

    /// <summary>Öffnet den offiziellen Installer der Visual-C++-Laufzeit im Browser (Installation durch den Benutzer).</summary>
    public void OpenRuntimeDownload()
    {
        if (_links?.OpenUrl(RuntimeDownloadUrl) != true)
        {
            IsError = true;
            StatusMessage = Loc.Format(VmStrings.OfflineVoice_LinkFailed, ("url", RuntimeDownloadUrl));
        }
    }

    /// <summary>Öffnet die Herkunft einer Stimme bzw. das Engine-Release (Lizenz, Quellcode) im Browser.</summary>
    public void OpenSource(string url)
    {
        if (_links?.OpenUrl(url) != true)
        {
            IsError = true;
            StatusMessage = Loc.Format(VmStrings.OfflineVoice_LinkFailed, ("url", url));
        }
    }

    public string EngineReleaseUrl => PiperCatalog.EngineReleaseUrl;

    /// <summary>Liest den Zustand neu (z. B. nach dem Installieren der Laufzeit).</summary>
    public void Refresh()
    {
        StatusMessage = null;
        StatusDetail = null;
        OnPropertyChanged(string.Empty);
        Changed?.Invoke();
    }

    private static string Megabytes(long bytes) => MediaFormat.MegabyteNumber(bytes / 1_000_000.0);

    private static string SizeText(long bytes) => Loc.Format(VmStrings.OfflineVoice_Size, ("size", Megabytes(bytes)));

    private sealed class SynchronousProgress<T>(Action<T> report) : IProgress<T>
    {
        public void Report(T value) => report(value);
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
