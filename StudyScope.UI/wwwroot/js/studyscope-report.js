// Berichtsansicht (ReportView.razor): Der Bericht läuft in einem <iframe srcdoc>. Der Knopf „▶ Video abspielen“ im
// Video-Abschnitt und die Web-Quellen melden sich per postMessage; hier wird die Meldung (nur aus diesem Rahmen) an .NET
// weitergegeben. Web-Quellen melden nur die Nummer der Marke (ganze Zahl 1–999) – nie eine Adresse; .NET öffnet die
// gespeicherte Adresse des Treffers.
window.studyScopeReport = (function () {
    var handler = null;
    return {
        listen: function (dotnetRef) {
            if (handler) window.removeEventListener('message', handler);
            handler = function (e) {
                var frame = document.getElementById('rp-frame');
                if (!frame || e.source !== frame.contentWindow) return;
                var d = e.data;
                if (d && d.type === 'studyscope-play-video' && typeof d.id === 'string')
                    dotnetRef.invokeMethodAsync('PlayVideoFromReport', d.id);
                else if (d && d.type === 'studyscope-open-web' && Number.isInteger(d.marker) && d.marker >= 1 && d.marker <= 999)
                    dotnetRef.invokeMethodAsync('OpenWebSourceFromReport', d.marker);
            };
            window.addEventListener('message', handler);
        },
        stop: function () {
            if (handler) window.removeEventListener('message', handler);
            handler = null;
        }
    };
})();
