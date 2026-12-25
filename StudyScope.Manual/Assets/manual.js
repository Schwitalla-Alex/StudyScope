// Hilfeseite (Dialog „Bedienungsanleitung“ der App, auch im Browser lauffähig): Farbschema der App übernehmen,
// Weblinks und Esc an die App melden, Suche über alle Abschnitte.
(function () {
    var app = window.parent !== window ? window.parent : null;
    var root = document.documentElement;

    function applyTheme() {
        try { root.setAttribute('data-theme', app.document.documentElement.getAttribute('data-theme-effective') || 'light'); } catch (_) { }
    }
    if (app) {
        applyTheme();
        try {
            new MutationObserver(applyTheme).observe(app.document.documentElement, { attributes: true, attributeFilter: ['data-theme-effective'] });
        } catch (_) { }
        window.focus();
    }

    document.addEventListener('click', function (e) {
        var link = e.target.closest && e.target.closest('a[href^="http"]');
        if (!link) return;
        e.preventDefault();
        if (app) app.postMessage({ type: 'studyscope-manual-link', url: link.href }, '*');
        else window.open(link.href, '_blank', 'noopener');
    });

    // Vergleich ohne Groß-/Kleinschreibung und Akzente
    // (Arabisch: ohne Vokalzeichen, Hamza und Tatweel, ى wie ي – wie SearchText.Fold in der App)
    function fold(text) { return text.normalize('NFD').replace(/[\u0300-\u036f\u0640\u064b-\u0655\u2066-\u2069]/g, '').replace(/\u0649/g, '\u064a').toLowerCase(); }

    // Ein Abschnitt reicht von einer Überschrift bis zur nächsten
    var sections = [];
    document.querySelectorAll('main section.chapter').forEach(function (chapter) {
        var current = null, chapterTitle = chapter.querySelector('h1').textContent;
        Array.prototype.forEach.call(chapter.children, function (el) {
            if (/^H[1-3]$/.test(el.tagName)) {
                current = { id: el.id || chapter.id, title: el.textContent, chapter: el.tagName === 'H1' ? '' : chapterTitle, lang: chapter.lang, dir: chapter.dir, text: '' };
                sections.push(current);
            }
            if (current) current.text += ' ' + el.textContent;
        });
    });
    sections.forEach(function (s) { s.text = fold(s.text); s.heading = fold(s.title); });

    var input = document.getElementById('q'), hits = document.getElementById('hits'), none = document.getElementById('none');
    var toc = document.getElementById('toc'), tocTitle = document.querySelector('.toc-title');
    function search() {
        var words = fold(input.value).split(/\s+/).filter(Boolean);
        var active = words.length > 0;
        toc.hidden = tocTitle.hidden = active;
        hits.hidden = !active;
        hits.textContent = '';
        var found = active ? sections.filter(function (s) { return words.every(function (w) { return s.text.indexOf(w) >= 0; }); }) : [];
        // Treffer in der Überschrift zuerst, sonst Reihenfolge der Anleitung
        var rank = function (s) { return words.every(function (w) { return s.heading.indexOf(w) >= 0; }) ? 0 : 1; };
        found.sort(function (a, b) { return rank(a) - rank(b); });
        found.slice(0, 30).forEach(function (s) {
            var item = document.createElement('li'), link = document.createElement('a');
            link.href = '#' + s.id; link.lang = s.lang; link.dir = s.dir;
            link.textContent = s.title;
            if (s.chapter) { var small = document.createElement('small'); small.textContent = s.chapter; link.appendChild(small); }
            item.appendChild(link); hits.appendChild(item);
        });
        none.textContent = active && found.length === 0 ? none.getAttribute('data-text') : '';
    }
    input.addEventListener('input', search);

    document.addEventListener('keydown', function (e) {
        if (e.key !== 'Escape' || e.isComposing) return; // Esc während der Eingabe (Japanisch, Chinesisch) gehört der Eingabehilfe
        e.preventDefault();
        if (input.value) { input.value = ''; search(); return; }
        if (app) app.postMessage({ type: 'studyscope-manual-close' }, '*');
    });

    // Aktuelles Kapitel im Inhaltsverzeichnis hervorheben
    var chapters = document.querySelectorAll('main section.chapter'), pending = false;
    function mark() {
        pending = false;
        var current = chapters[0];
        chapters.forEach(function (c) { if (c.getBoundingClientRect().top < 120) current = c; });
        toc.querySelectorAll('a').forEach(function (a) {
            if (current && a.getAttribute('href') === '#' + current.id) a.setAttribute('aria-current', 'true'); else a.removeAttribute('aria-current');
        });
    }
    document.querySelector('main').addEventListener('scroll', function () { if (!pending) { pending = true; requestAnimationFrame(mark); } });
    mark();
})();
