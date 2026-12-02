// Wiedergabe erzeugter Audiodateien (WAV) für Audio-Beiträge. Die Datei kommt als Stream aus .NET und wird als
// Blob-URL in einem globalen Audio-Element abgespielt, damit die Wiedergabe beim Reiterwechsel weiterläuft.
// Position und Ende meldet das Skript an BrowserAudioPlayer.OnPosition; die Ablaufsteuerung liegt im AudioViewModel.
//
// Warteschlange (Vorlesen ohne Datei mit der Offline-Stimme): .NET übergibt Stück für Stück, das nächste schon während
// das aktuelle läuft. Es wird in ein zweites Audio-Element vorgeladen; beim Ende wechselt das Skript selbst (gemessen
// 0–5 ms statt eines Umwegs über .NET) und meldet Started/Finished/Starved/Blocked/Error mit Sitzung und Stück an
// BrowserAudioPlayer.OnQueueEvent. Meldungen älterer Sitzungen kommen nie an (jede Meldung prüft die Sitzung).
window.studyScopeAudio = (function () {
    "use strict";

    var audio = null;
    var url = null;
    var dotnet = null;

    function report(ended) {
        if (!dotnet || !audio) return;
        dotnet.invokeMethodAsync("OnPosition", audio.currentTime || 0, !!ended).catch(function () { });
    }

    function ensure() {
        if (audio) return audio;
        audio = new Audio();
        audio.preload = "auto";
        audio.addEventListener("timeupdate", function () { report(false); });
        audio.addEventListener("seeked", function () { report(false); });
        audio.addEventListener("ended", function () { report(true); });
        return audio;
    }

    // ---------------- Warteschlange ----------------

    var queueElements = null;
    var queue = null; // { session, rate, cur, next, pending: [], waiting, paused }

    function queueReport(session, piece, kind) {
        if (!dotnet) return;
        dotnet.invokeMethodAsync("OnQueueEvent", session, piece, kind).catch(function () { });
    }

    function ensureQueueElements() {
        if (queueElements) return queueElements;
        queueElements = [new Audio(), new Audio()];
        queueElements.forEach(function (el) {
            el.preload = "auto";
            el.addEventListener("ended", function () { onQueueEnded(el); });
        });
        return queueElements;
    }

    function clearQueue() {
        if (!queue) return;
        var old = queue;
        queue = null;
        (queueElements || []).forEach(function (el) {
            el.pause();
            el.removeAttribute("src");
            try { el.load(); } catch (e) { /* leer */ }
        });
        [old.cur, old.next].concat(old.pending).forEach(function (item) {
            if (item) URL.revokeObjectURL(item.url);
        });
    }

    function idleElement() {
        var els = ensureQueueElements();
        return queue.cur && queue.cur.el === els[0] ? els[1] : els[0];
    }

    function preload(item) {
        var el = idleElement();
        el.src = item.url;
        el.load();
        item.el = el;
        queue.next = item;
    }

    function startItem(item) {
        if (!item.el) {
            var el = idleElement();
            el.src = item.url;
            el.load();
            item.el = el;
        }
        var previous = queue.cur;
        queue.cur = item;
        queue.waiting = false;
        if (previous && previous !== item) URL.revokeObjectURL(previous.url);
        item.el.playbackRate = queue.rate;
        var session = queue.session;
        var played = item.el.play();
        Promise.resolve(played).then(function () {
            if (queue && queue.session === session) queueReport(session, item.piece, "Started");
        }).catch(function (e) {
            if (!queue || queue.session !== session) return;
            queue.paused = true;
            queueReport(session, item.piece, e && e.name === "NotAllowedError" ? "Blocked" : "Error");
        });
        if (!queue.next && queue.pending.length) preload(queue.pending.shift());
    }

    function onQueueEnded(el) {
        if (!queue || !queue.cur || queue.cur.el !== el) return;
        var session = queue.session;
        var finished = queue.cur.piece;
        queueReport(session, finished, "Finished");
        if (!queue || queue.session !== session) return;
        if (queue.next && !queue.paused) {
            var next = queue.next;
            queue.next = null;
            startItem(next);
        } else {
            URL.revokeObjectURL(queue.cur.url);
            queue.cur = null;
            queue.waiting = true;
            if (!queue.next) queueReport(session, finished, "Starved");
        }
    }

    function beginQueue(session, rate, reference) {
        dotnet = reference;
        if (audio) audio.pause();
        clearQueue();
        ensureQueueElements();
        queue = { session: session, rate: rate || 1, cur: null, next: null, pending: [], waiting: true, paused: false };
    }

    async function enqueue(streamRef, session, piece) {
        var buffer = await streamRef.arrayBuffer();
        if (!queue || queue.session !== session) return;
        var item = { piece: piece, url: URL.createObjectURL(new Blob([buffer], { type: "audio/wav" })), el: null };
        if (!queue.cur && queue.waiting && !queue.paused && !queue.next) startItem(item);
        else if (!queue.next) preload(item);
        else queue.pending.push(item);
    }

    // ---------------- Datei ----------------

    async function load(streamRef, mimeType, reference) {
        ensure();
        clearQueue();
        dotnet = reference;
        var buffer = await streamRef.arrayBuffer();
        var blob = new Blob([buffer], { type: mimeType || "audio/wav" });
        audio.pause();
        if (url) URL.revokeObjectURL(url);
        url = URL.createObjectURL(blob);
        audio.src = url;
        audio.load();
    }

    function waitForMetadata() {
        return new Promise(function (resolve) {
            if (audio.readyState >= 1) { resolve(); return; }
            var done = false;
            function finish() {
                if (done) return;
                done = true;
                audio.removeEventListener("loadedmetadata", finish);
                resolve();
            }
            audio.addEventListener("loadedmetadata", finish);
            setTimeout(finish, 3000);
        });
    }

    async function play(startSeconds, rate) {
        ensure();
        clearQueue();
        await waitForMetadata();
        try { audio.currentTime = Math.max(0, startSeconds || 0); } catch (e) { /* Position später */ }
        audio.playbackRate = rate || 1;
        await audio.play();
    }

    // Pause, Weiter, Stopp und Tempo wirken auf die Warteschlange, sonst auf die Datei
    function pause() {
        if (queue) {
            queue.paused = true;
            if (queue.cur) queue.cur.el.pause();
            return;
        }
        if (audio) audio.pause();
    }

    async function resume() {
        if (queue) {
            queue.paused = false;
            if (queue.cur) {
                var session = queue.session;
                var piece = queue.cur.piece;
                try { await queue.cur.el.play(); }
                catch (e) {
                    if (queue && queue.session === session) {
                        queue.paused = true;
                        queueReport(session, piece, e && e.name === "NotAllowedError" ? "Blocked" : "Error");
                    }
                }
            } else if (queue.next) {
                var next = queue.next;
                queue.next = null;
                startItem(next);
            }
            return;
        }
        if (audio) await audio.play();
    }

    function stop() {
        clearQueue();
        if (audio) audio.pause();
    }

    function setRate(rate) {
        if (queue) {
            queue.rate = rate || 1;
            if (queue.cur) queue.cur.el.playbackRate = queue.rate;
            return;
        }
        if (audio) audio.playbackRate = rate || 1;
    }

    // Beim Schließen bzw. Neuladen der Seite nicht weiterspielen
    window.addEventListener("pagehide", stop);
    window.addEventListener("beforeunload", stop);

    return {
        load: load, play: play, pause: pause, resume: resume, stop: stop, setRate: setRate,
        beginQueue: beginQueue, enqueue: enqueue
    };
})();
