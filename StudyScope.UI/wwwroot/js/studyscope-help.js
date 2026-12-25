// Bedienungsanleitung: F1 in der ganzen App (auch in iframes wie dem Bericht) und Meldungen der Hilfeseite.
// Welches Kapitel sich öffnet, entscheidet .NET (App.OnHelpKey, ManualPage.ChapterFor).
window.studyScopeHelp = (function () {
    var windows = [], frameHandler = null, messageHandler = null;

    return {
        attach: function (dotnetRef) {
            this.detach();
            var onKey = function (e) {
                if (e.key !== 'F1' || e.ctrlKey || e.altKey || e.shiftKey || e.metaKey) return;
                e.preventDefault();
                if (!e.repeat) dotnetRef.invokeMethodAsync('OnHelpKey');
            };
            var add = function (win) {
                try { win.addEventListener('keydown', onKey, true); windows.push([win, onKey]); } catch (_) { /* fremde Herkunft */ }
            };
            frameHandler = function (e) {
                if (e.target && e.target.tagName === 'IFRAME') add(e.target.contentWindow);
            };
            add(window);
            document.addEventListener('load', frameHandler, true);
        },
        detach: function () {
            windows.forEach(function (w) { try { w[0].removeEventListener('keydown', w[1], true); } catch (_) { } });
            windows = [];
            if (frameHandler) document.removeEventListener('load', frameHandler, true);
            frameHandler = null;
        },

        // Offene Anleitung (ManualDialog.razor): nur Meldungen aus diesem Rahmen
        listen: function (dotnetRef) {
            this.stop();
            messageHandler = function (e) {
                var frame = document.getElementById('ss-manual-frame');
                if (!frame || e.source !== frame.contentWindow || !e.data) return;
                if (e.data.type === 'studyscope-manual-link' && typeof e.data.url === 'string')
                    dotnetRef.invokeMethodAsync('OpenManualLink', e.data.url);
                else if (e.data.type === 'studyscope-manual-close') {
                    var close = document.getElementById('ss-manual-close');
                    if (close) close.click();
                    var menu = document.getElementById('ss-appmenu-trigger');
                    if (menu) menu.focus({ preventScroll: true });
                }
            };
            window.addEventListener('message', messageHandler);
        },
        stop: function () {
            if (messageHandler) window.removeEventListener('message', messageHandler);
            messageHandler = null;
        }
    };
})();
