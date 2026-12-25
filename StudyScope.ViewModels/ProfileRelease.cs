namespace StudyScope.ViewModels;

/// <summary>
/// Vor dem Löschen eines Profils: Laufende Aufträge sind abgebrochen, gelöscht wird erst, wenn sie beendet sind –
/// sonst speicherte ein Auftrag sein Ergebnis nach dem Löschen und legte die Datei neu an.
/// </summary>
internal static class ProfileRelease
{
    internal static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    public static async Task WaitUntilIdleAsync(Func<bool> isBusy)
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();
        while (isBusy() && watch.Elapsed < Timeout)
            await Task.Delay(20);
    }
}
