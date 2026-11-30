using System.ComponentModel;
using StudyScope.Core.Interfaces;

namespace StudyScope.ViewModels;

/// <summary>
/// Anzeige „Warte auf Entsperren des Schlüsselbunds …“ mit „Abbrechen“, solange eine Entsperr-Abfrage offen ist –
/// gleich für alle aktiven Aktionen (Speichern, Chatfrage, Erzeugen, „Verbindung testen“). „Abbrechen“ zieht die
/// Abfrage zurück; die Aktion endet wie beim Zeitlimit (Schlüsselbund gesperrt geblieben).
/// </summary>
public sealed class KeyringUnlockViewModel : INotifyPropertyChanged, IDisposable
{
    private readonly IKeyAccess _access;

    public KeyringUnlockViewModel(IKeyAccess access)
    {
        _access = access;
        _access.WaitingChanged += OnWaitingChanged;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>Eine Entsperr-Abfrage ist offen.</summary>
    public bool IsWaiting => _access.IsWaitingForUnlock;

    /// <summary>Bricht das Warten ab (Abfrage zurückziehen, nichts wird gespeichert oder gesendet).</summary>
    public void Cancel() => _access.CancelUnlock();

    private void OnWaitingChanged() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsWaiting)));

    public void Dispose() => _access.WaitingChanged -= OnWaitingChanged;
}
