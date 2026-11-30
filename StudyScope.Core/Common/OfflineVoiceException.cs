namespace StudyScope.Core.Common;

/// <summary>
/// Fehler beim Einrichten der Offline-Stimme (Download, Prüfsumme, Entpacken). <see cref="Exception.Message"/> ist ein
/// Satz mit Handlungsempfehlung in der Sprache der Oberfläche, technische Einzelheiten stehen in <see cref="Detail"/>.
/// </summary>
public class OfflineVoiceException : Exception
{
    public OfflineVoiceException(string userMessage, string? detail = null, Exception? innerException = null)
        : base(userMessage, innerException)
    {
        Detail = detail ?? string.Empty;
    }

    public string Detail { get; }
}
