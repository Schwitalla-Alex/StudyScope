// Gemeinsamer Druckweg (Mindmap, Präsentation, Datentabelle, Karteikarten): Die Komponente nennt ihren Druckbereich,
// das Skript markiert ihn mit „ss-print-target“ und öffnet den Druckdialog. Das Druck-CSS in studyscope-base.css
// blendet dann alles außer diesem Bereich und seinen Vorfahren aus (display: none statt visibility), damit weder
// Hintergründe noch die Fensterhöhe der App mitgedruckt werden – WebKitGTK (Linux) druckt beides sonst mit.
// Der Bericht druckt sein eigenes Dokument im iframe und braucht das nicht.
window.studyScopePrint = (function () {
    function clear() {
        document.documentElement.classList.remove('ss-printing');
        document.querySelectorAll('.ss-print-target').forEach(function (e) { e.classList.remove('ss-print-target'); });
    }
    return {
        print: function (selector) {
            var target = document.querySelector(selector);
            if (!target) throw new Error('Druckbereich nicht gefunden: ' + selector);
            clear();
            target.classList.add('ss-print-target');
            document.documentElement.classList.add('ss-printing');
            window.addEventListener('afterprint', clear, { once: true });
            window.print();
        },
        clear: clear
    };
})();
