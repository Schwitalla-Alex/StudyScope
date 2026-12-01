using StudyScope.Core.Localization;
using StudyScope.Core.Models;
using StudyScope.ViewModels.Resources;

namespace StudyScope.ViewModels;

/// <summary>
/// Herkunftsangabe einer Offline-Stimme in der Sprache der Oberfläche: sprachneutraler Teil aus dem Katalog
/// (<see cref="PiperVoiceInfo.Attribution"/>), danach die Zusätze (<see cref="PiperVoiceInfo.AllNotes"/>) als
/// übersetzte Sätze, verbunden mit dem Trennzeichen der Sprache (<c>OfflineVoice_Note_Join</c>).
/// </summary>
/// <remarks>
/// Eigennamen, Lizenzen und Adressen stehen jeweils in einer eigenen Links-nach-rechts-Isolierung (U+2066 … U+2069),
/// die übersetzten Sätze dazwischen in der Richtung der Oberfläche. Früher lag die ganze Angabe in einer Isolierung –
/// mit arabischen Zusätzen ergab das eine falsche Reihenfolge.
/// </remarks>
public static class OfflineVoiceAttribution
{
    private const char Lri = '⁦';
    private const char Pdi = '⁩';

    /// <summary>Sprachneutraler Wert (lateinische Schrift) in einer Links-nach-rechts-Isolierung.</summary>
    public static string Ltr(string value) => Lri + value + Pdi;

    public static string For(PiperVoiceInfo voice)
    {
        var text = Ltr(voice.Attribution);
        foreach (var note in voice.AllNotes)
        {
            if (Note(note) is { Length: > 0 } part)
                text = Loc.Format(VmStrings.OfflineVoice_Note_Join, ("first", text), ("next", part));
        }
        return text;
    }

    /// <summary>Ein Zusatz als Satz (leer bei einem unbekannten Basismodell).</summary>
    public static string Note(PiperVoiceNote note) => note.Kind switch
    {
        PiperVoiceNoteKind.BaseModel => PiperCatalog.BaseModel(note.Value) switch
        {
            null => "",
            { Dataset: { } dataset, Speaker: { } speaker, Url: { } url } model => Loc.Format(VmStrings.OfflineVoice_Note_BaseModelSpeaker,
                ("model", Ltr(model.Name)), ("dataset", Ltr(dataset)), ("speaker", Ltr(speaker)), ("license", Ltr(model.License)), ("url", Ltr(url))),
            var model => Loc.Format(VmStrings.OfflineVoice_Note_BaseModel, ("model", Ltr(model.Name)), ("license", Ltr(model.License)))
        },
        PiperVoiceNoteKind.ModelSpeaker => Loc.Format(VmStrings.OfflineVoice_Note_ModelSpeaker, ("speaker", Ltr(note.Value)), ("model", Ltr(note.Model))),
        PiperVoiceNoteKind.TrainedBy => Loc.Format(VmStrings.OfflineVoice_Note_TrainedBy, ("organisation", Ltr(note.Value))),
        PiperVoiceNoteKind.Audiobook => VmStrings.OfflineVoice_Note_Audiobook,
        _ => ""
    };
}
