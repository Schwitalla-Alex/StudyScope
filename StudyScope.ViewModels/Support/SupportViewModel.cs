using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;

namespace StudyScope.ViewModels.Support;

/// <summary>Ansicht des Spendendialogs.</summary>
public enum SupportStep
{
    /// <summary>Auswahl der Spendenwege als Kacheln.</summary>
    Choose,

    /// <summary>Bankverbindung zum Abschreiben bzw. Kopieren.</summary>
    BankTransfer
}

/// <summary>
/// Dialog „StudyScope unterstützen“ ohne UI: Kacheln der verfügbaren Spendenwege (<see cref="DonationOptions"/>),
/// Auswahl mit Tastatur wie eine Optionsgruppe und „Weiter“. Link-Spendenwege öffnen den Browser (nur https),
/// die Überweisung zeigt die Bankverbindung an. Zahlungsdaten werden nie verarbeitet.
/// </summary>
public sealed class SupportViewModel
{
    private readonly IExternalLinkOpener _linkOpener;

    public SupportViewModel(DonationOptions options, IExternalLinkOpener linkOpener)
    {
        Options = options;
        _linkOpener = linkOpener;
        Selected = options.Methods.Count > 0 ? options.Methods[0] : null;
    }

    public DonationOptions Options { get; }

    /// <summary>Kacheln in fester Reihenfolge.</summary>
    public IReadOnlyList<DonationMethod> Methods => Options.Methods;

    public DonationMethod? Selected { get; private set; }

    public SupportStep Step { get; private set; } = SupportStep.Choose;

    /// <summary>Der Browser ließ sich nicht öffnen; die Oberfläche zeigt die Adresse zum Kopieren.</summary>
    public bool OpenFailed { get; private set; }

    /// <summary>Adresse, die zuletzt nicht geöffnet werden konnte.</summary>
    public string FailedUrl { get; private set; } = string.Empty;

    public bool CanContinue => Selected != null;

    public void Select(DonationMethod method)
    {
        // Gleiche Kachel erneut (z. B. Klick nach Enter): Hinweis „Browser nicht geöffnet“ bleibt stehen
        if (!Methods.Contains(method) || Selected == method) return;
        Selected = method;
        OpenFailed = false;
    }

    /// <summary>
    /// Taste in der Kachelgruppe. Erwartet logische Tasten (bei RTL vorher über
    /// <see cref="Core.Localization.TextDirection.LogicalArrowKey"/> gespiegelt). Liefert true, wenn behandelt.
    /// </summary>
    public bool HandleKey(string key)
    {
        if (Methods.Count == 0) return false;
        var index = Selected is { } s ? Methods.ToList().IndexOf(s) : 0;
        int? target = key switch
        {
            "ArrowRight" or "ArrowDown" => (index + 1) % Methods.Count,
            "ArrowLeft" or "ArrowUp" => (index - 1 + Methods.Count) % Methods.Count,
            "Home" => 0,
            "End" => Methods.Count - 1,
            _ => null
        };
        if (target is not { } t) return false;
        Select(Methods[t]);
        return true;
    }

    /// <summary>„Weiter“: Link öffnen bzw. zur Bankverbindung wechseln.</summary>
    public void Continue()
    {
        if (Selected is not { } method) return;
        if (method == DonationMethod.BankTransfer)
        {
            OpenFailed = false;
            Step = SupportStep.BankTransfer;
            return;
        }

        var url = Options.UrlFor(method);
        OpenFailed = url.Length == 0 || !_linkOpener.OpenUrl(url);
        FailedUrl = OpenFailed ? url : string.Empty;
    }

    /// <summary>Zurück zur Auswahl.</summary>
    public void Back()
    {
        Step = SupportStep.Choose;
        OpenFailed = false;
    }
}
