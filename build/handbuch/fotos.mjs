// Bildschirmfotos der Bedienungsanleitung: node build/handbuch/fotos.mjs <sprache> [bild …]
// Startet den Debug-Build in einer Sandbox (eigener Daten- und WebView2-Ordner unter <temp>/studyscope-fotos/<sprache>) mit den
// erfundenen Beispieldaten aus beispiel/<sprache>.json. Chat-KI und Suchdienst sind ein kleiner Server in diesem Skript auf
// 127.0.0.1 – es geht nichts ins Netz. Ergebnis: docs/handbuch/bilder/<sprache>/*.webp (über bilder.py).
import { execFileSync } from 'node:child_process';
import fs from 'node:fs';
import http from 'node:http';
import os from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { startApp, wait } from './app.mjs';

const here = path.dirname(fileURLToPath(import.meta.url)), repo = path.resolve(here, '..', '..');
const [lang, ...only] = process.argv.slice(2);
const d = JSON.parse(fs.readFileSync(path.join(here, 'beispiel', `${lang}.json`), 'utf8'));
const box = path.join(os.tmpdir(), 'studyscope-fotos', lang), data = path.join(box, 'data'), png = path.join(box, 'png');
fs.rmSync(box, { recursive: true, force: true });
for (const dir of [data, png, path.join(box, 'docs'), path.join(box, 'webview2')]) fs.mkdirSync(dir, { recursive: true });

// Oberflächentexte der Sprache (Rückfall Englisch, dann Deutsch) zum Finden der Knöpfe
const texts = {};
for (const suffix of ['', '.en', `.${lang}`])
  for (const file of ['StudyScope.UI/Resources/UiStrings', 'StudyScope.ViewModels/Resources/VmStrings']) {
    const p = path.join(repo, `${file}${lang === 'de' && suffix ? '' : suffix}.resx`);
    if (!fs.existsSync(p)) continue;
    for (const m of fs.readFileSync(p, 'utf8').matchAll(/<data name="(\w+)"[^>]*>\s*<value>([\s\S]*?)<\/value>/g))
      if (m[2]) texts[m[1]] = m[2].replace(/&lt;/g, '<').replace(/&gt;/g, '>').replace(/&quot;/g, '"').replace(/&amp;/g, '&');
  }

// ---- Beispieldaten in den Formaten der App ----
const date = '2026-10-05T10:00:00', P = d.profil, src = [d.dokumente[0]];
let n = 0;
const id = () => (++n).toString(16).padStart(32, '0'), guid = () => id().replace(/^(.{8})(.{4})(.{4})(.{4})(.{12})$/, '$1-$2-$3-$4-$5');
const save = (file, value) => { const p = path.join(data, file); fs.mkdirSync(path.dirname(p), { recursive: true }); fs.writeFileSync(p, JSON.stringify(value)); };
const docs = d.dokumente.map((name, i) => {
  const p = path.join(box, 'docs', name);
  fs.writeFileSync(p, name.endsWith('.csv') ? 'x;y\n1;2\n2;4\n' : d.text.repeat(i ? 12 : 30));
  return { Id: guid(), FilePath: p, FileName: name, IsSelected: i < 2 };
});
const node = (title, summary = '', children = []) => ({ Id: id(), Title: title, Summary: summary, Children: children });
const slides = [{ Id: id(), Kind: 0, Title: d.folien.titel, Subtitle: d.folien.untertitel, Bullets: [], Notes: '' },
  ...d.folien.inhalt.map(([title, bullets, notes]) => ({ Id: id(), Kind: 1, Title: title, Subtitle: '', Bullets: bullets, Notes: notes }))];
const question = ([text, options, explanation]) => ({ Language: lang, Id: id(), Type: 0, Text: text, Options: options, CorrectIndices: [0], Explanation: explanation });
const topics = d.quiz.themen.map(([name, description], i) => ({
  Id: id(), Name: name, Description: description, Origin: 0, CreatedAt: date, Questions: i ? [] : d.quiz.fragen.map(question),
  Documents: [{ FileName: docs[0].FileName, FilePath: docs[0].FilePath }],
}));

const server = http.createServer((request, response) => {
  let body = '';
  request.on('data', c => body += c);
  request.on('end', () => {
    response.setHeader('Content-Type', 'application/json; charset=utf-8');
    if (request.url.startsWith('/api/tags')) return response.end(JSON.stringify({ models: [{ name: 'llama3.2:latest' }] }));
    if (request.url.startsWith('/search'))
      return response.end(JSON.stringify({ results: d.webTreffer.map((title, i) => ({ title, url: `https://example.org/${i + 1}`, content: title })) }));
    response.end(JSON.stringify({ message: { content: body.includes('[W1]') ? d.webAntwort : d.antwort } }));
  });
});
await new Promise(r => server.listen(0, '127.0.0.1', r));
const local = `http://127.0.0.1:${server.address().port}`;

const ai = { SelectedProvider: 1, LocalEndpointUrl: local, SelectedModelName: 'llama3.2:latest' };
save(`Profiles/Standard.json`, { Name: 'Standard', Documents: [], AiSettings: ai });
save(`Profiles/${d.weiteresProfil}.json`, { Name: d.weiteresProfil, Documents: [], AiSettings: ai });
save(`Profiles/${P}.json`, { Name: P, Documents: docs, AiSettings: ai, WebSearchNoticeAcceptedFor: 'SearXNG' });
fs.writeFileSync(path.join(data, 'last_profile.txt'), P);
save('config.json', { UiSettings: { Theme: 'Light' }, WebSearchSettings: { Provider: 'Searxng', SearxngUrl: local } });
save(`Flashcards/${P}.json`, d.karten.map(([q, a], i) => ({ Language: lang, Id: guid(), Question: q, Answer: a, SourceDocument: src[0], Status: [0, 1, 1, 2, 0, 0][i] ?? 0, CreatedAt: date })));
save(`Mindmaps/${P}.json`, { Language: lang, CreatedAt: date, SourceDocuments: src,
  Root: node(d.mindmap[0], d.mindmap[1], d.mindmap[2].map(([t, s, c]) => node(t, s, c.map(x => node(x))))) });
save(`Presentations/${P}.json`, { Language: lang, Title: d.folien.titel, Slides: slides, CreatedAt: date, Origin: 0, SourceDocuments: src });
save(`Quizzes/${P}.json`, { Topics: topics, History: [
  { Id: id(), CompletedAt: date, Mode: 0, TopicNames: [topics[0].Name], Total: 5, Correct: 4, Entries: topics[0].Questions.map((q, i) => ({ QuestionId: q.Id, TopicId: topics[0].Id, IsCorrect: i > 0 })) }] });
save(`DataTables/${P}.json`, { Tables: [{ Language: lang, Id: id(), Title: d.tabelle.titel, Template: 0, Columns: d.tabelle.spalten, SourceDocuments: src, CreatedAt: date,
  Rows: d.tabelle.zeilen.map(cells => ({ Id: id(), Cells: cells, Source: src[0] })) }] });
save(`Audio/${P}.json`, { Items: [{ Language: lang, Id: id(), Title: d.audio.titel, Format: 1, Length: 0, CreatedAt: date, SourceDocuments: src,
  Segments: d.audio.abschnitte.map((text, i) => ({ Speaker: i % 2 ? 'Experte' : 'Moderatorin', Text: text })) }] });
save(`Videos/${P}.json`, { Items: [{ Language: lang, Id: id(), Title: d.folien.titel, CreatedAt: date, Slides: slides, OwnSlides: true, SourceDocuments: src,
  Scenes: slides.map((s, i) => ({ Id: id(), SlideId: s.Id, Narration: s.Notes || `${d.folien.titel}. ${d.folien.untertitel}.` })) }] });
save(`Reports/${P}.json`, { Reports: [{ Language: lang, Id: id(), Title: d.bericht.titel, Summary: d.bericht.zusammenfassung, Template: 0, CreatedAt: date, SourceDocuments: src,
  Embeds: { Mindmap: true, Flashcards: true, Quiz: true, Presentation: true, DataTables: true, AudioScripts: false, VideoScripts: false },
  Sections: d.bericht.abschnitte.map(([h, p, t, terms]) => ({ Heading: h, Paragraphs: [p], Bullets: [], Takeaway: t, Questions: [], Terms: terms.map(([Term, Definition]) => ({ Term, Definition })) })) }] });

// ---- App bedienen ----
const exe = path.join(repo, 'StudyScope.UI', 'bin', 'Debug', 'net10.0', 'StudyScope.UI.exe');
const app = await startApp({ exe, box, lang, port: 9400 + [...lang].reduce((a, c) => a * 31 + c.charCodeAt(0), 7) % 500 });
const { js, until, cdp } = app;
const q = JSON.stringify;
/** Knopf mit genau diesem Text (Schlüssel aus der .resx) bzw. diesem Tooltip klicken; root = Suchbereich. */
const click = async (key, root = 'body') => {
  const wanted = texts[key] ?? key;
  await until(`(() => { const w=${q(wanted)}, b=[...document.querySelectorAll(${q(root)}+' button')].find(b => !b.disabled && b.offsetParent && (b.textContent.replace(/\\s+/g,' ').trim() === w || b.title === w || b.getAttribute('aria-label') === w || (b.getAttribute('role') === 'menuitem' && b.textContent.includes(w)))); if (b) b.click(); return !!b; })()`, `Knopf „${wanted}“`);
  await wait(250);
};
const pick = async (selector, index = 0) => { await until(`(() => { const e=document.querySelectorAll(${q(selector)})[${index}]; if (e) e.click(); return !!e; })()`, selector); await wait(250); };
const tab = async name => { await pick(`[data-tab="${name}"]`); await wait(500); };
const closeMenu = async () => { await js(`document.querySelector('.ss-menu') && document.querySelector('#ss-appmenu-trigger').click()`); await wait(250); };
const settings = async section => {
  await closeMenu();
  await pick('#ss-appmenu-trigger'); await click('Menu_Settings', '.ss-menu'); await click(section, '.ss-menu'); await wait(400);
};
/** Breiteres Fenster für Reiter mit zwei Spalten; die Hauptschleife stellt danach die normale Größe wieder her. */
const wide = async () => { await app.size(1320, 720, 1.5); await wait(500); };
const close = async () => { await pick('[data-ss-dialog-close]'); await wait(250); };
const clearMarks = () => js(`document.querySelectorAll('.foto-marke').forEach(e => e.remove())`);
/** Ausschnitt um die Elemente (oder das ganze Fenster) aufnehmen; marks: Nummern an Elementen [selector, x-Anteil ab dem Zeilenanfang, y-Anteil]. */
const shot = async (name, { area, pad = 8, marks = [], height } = {}) => {
  await js(`document.activeElement?.blur()`);
  await js(`${q(marks)}.forEach(([s, fx = 0.5, fy = 0.5], i) => { const e = [...document.querySelectorAll(s)].find(x => x.offsetParent) ; if (!e) throw new Error('Marke fehlt: ' + s);
    if (document.documentElement.dir === 'rtl') fx = 1 - fx;
    const r = e.getBoundingClientRect(), m = document.createElement('div'); m.className = 'foto-marke'; m.textContent = i + 1;
    m.style.cssText = 'position:fixed;z-index:99999;width:26px;height:26px;border-radius:50%;background:#c2185b;color:#fff;font:bold 15px/26px Segoe UI,sans-serif;text-align:center;box-shadow:0 0 0 2px #fff;left:' + (r.left + r.width * fx - 13) + 'px;top:' + (r.top + r.height * fy - 13) + 'px'; document.body.appendChild(m); })`);
  await wait(250);
  const clip = area
    ? await js(`(() => { const rs=[...document.querySelectorAll(${q(area)})].filter(e => e.offsetParent || getComputedStyle(e).position === 'fixed').map(e => e.getBoundingClientRect()); if (!rs.length) throw new Error('Ausschnitt fehlt: ' + ${q(area)});
        const x=Math.max(0,Math.min(...rs.map(r=>r.left))-${pad}), y=Math.max(0,Math.min(...rs.map(r=>r.top))-${pad}); return { x, y, width: Math.min(innerWidth,Math.max(...rs.map(r=>r.right))+${pad})-x, height: Math.min(innerHeight,Math.max(...rs.map(r=>r.bottom))+${pad})-y, scale: 1 }; })()`)
    : undefined;
  if (clip && height) clip.height = Math.min(clip.height, height);
  const { data: image } = await cdp('Page.captureScreenshot', { format: 'png', ...(clip ? { clip } : {}) });
  fs.writeFileSync(path.join(png, name + '.png'), Buffer.from(image, 'base64'));
  await clearMarks();
};
const ask = async text => {
  // Jedes Bild beginnt mit einem leeren Verlauf
  if (await js(`[...document.querySelectorAll('button')].some(b => b.textContent.trim() === ${q(texts.Chat_Clear)})`)) { await click('Chat_Clear'); await click('Chat_Clear', '[data-ss-dialog]'); }
  await js(`(() => { const e=[...document.querySelectorAll('input,textarea')].find(x => x.placeholder === ${q(texts.Chat_Placeholder)}); e.focus(); })()`);
  await cdp('Input.insertText', { text }); await click('Chat_Send');
  await until(`!document.querySelector('.loading-spinner-dark')`, 'Antwort'); await wait(300);
};
const dialog = '[data-ss-dialog] > div';
const main = '.foto-inhalt';
const markMain = () => js(`document.querySelectorAll('.foto-inhalt').forEach(e=>e.classList.remove('foto-inhalt')); (() => { const s=document.querySelector('.ss-sidebar'); s.nextElementSibling?.classList.add('foto-inhalt'); })()`);

const bilder = {
  async fenster() { await tab('chat'); await ask(d.frage); await shot('fenster', { marks: [['#ss-appmenu-trigger', 1.25, 0.5], ['[data-tab="quiz"]', 0.03, 0.5], ['.ss-sidebar-inner', 0.93, 0.5], [main, 0.75, 0.6], ['.sb-bar', 0.5, 0.5]] }); },
  async menue() { await pick('#ss-appmenu-trigger'); await click('Menu_Settings', '.ss-menu'); await shot('menue', { area: '.ss-topbar, .ss-menu', pad: 16 }); await closeMenu(); },
  async seitenleiste() { await tab('chat'); await shot('seitenleiste', { area: '.ss-sidebar', pad: 0, marks: [['.ss-sidebar-inner select', 0.6], [`button[title=${q(texts.Sidebar_NewProfile)}]`, 0, 0], ['.ss-sidebar input[type=checkbox]:not(.ss-websearch-toggle input)', -1.1, 0.5], [`button[title=${q(texts.Sidebar_Remove)}]`, -1, 0.5]] }); },
  async 'profil-neu'() { await click('Sidebar_NewProfile'); await shot('profil-neu', { area: dialog, pad: 0 }); await close(); },
  async 'ki-lokal'() { await settings('Menu_SettingsAi'); await click('Settings_FindModels'); await wait(600); await js(`(() => { const i=document.querySelector('[data-ss-dialog] input[type=text]'); i.value='http://localhost:11434'; })()`); await shot('ki-lokal', { area: dialog, pad: 0 }); await close(); },
  async 'ki-cloud'() {
    await settings('Menu_SettingsAi');
    await js(`(() => { const s=document.querySelector('[data-ss-dialog] select'); s.value='GoogleGemini'; s.dispatchEvent(new Event('change',{bubbles:true})); })()`); await wait(400);
    await shot('ki-cloud', { area: dialog, pad: 0 }); await close();
  },
  async chat() { await tab('chat'); await ask(d.frage); await shot('chat', { area: main, pad: 0 }); },
  async websuche() {
    await tab('chat'); await pick('.ss-websearch-toggle input'); await ask(d.webFrage);
    await shot('websuche', { marks: [['.ss-websearch-toggle', 0.95, 0.5], ['.ss-chat-sources', 0.6, 0.5]] }); await pick('.ss-websearch-toggle input');
  },
  async karteikarten() { await tab('cards'); await click('Flashcards_Reveal'); await wait(900); await shot('karteikarten', { area: main, pad: 0 }); },
  async mindmap() { await tab('mindmap'); await wide(); await click('Mindmap_ExpandAll'); await click('Mindmap_ZoomOut'); await js(`document.querySelectorAll('.mm-node')[1].dispatchEvent(new MouseEvent('click', { bubbles: true }))`); await wait(400); await shot('mindmap', { area: main, pad: 0 }); },
  async praesentation() { await tab('presentation'); await pick('.pp-btn-outline', 1); await pick('.pp-btn-outline', 1); await shot('praesentation', { area: main, pad: 0 }); },
  async quiz() { await tab('quiz'); await click('Quiz_SelectAll'); await shot('quiz', { area: main, pad: 0 }); },
  async datentabelle() { await wide(); await tab('tables'); await shot('datentabelle', { area: main, pad: 0 }); },
  async audio() { await tab('audio'); await wait(800); await shot('audio', { area: main, pad: 0 }); },
  async video() { await tab('video'); await wait(800); await shot('video', { area: main, pad: 0 }); },
  async berichte() { await wide(); await tab('reports'); await wait(1200); await shot('berichte', { area: main, pad: 0 }); },
  async 'offline-stimme'() { await settings('Menu_SettingsSpeech'); await shot('offline-stimme', { area: dialog, pad: 0 }); await close(); },
  async darstellung() { await settings('Menu_SettingsAppearance'); await shot('darstellung', { area: dialog, pad: 0 }); await close(); },
  /** Willkommensseite des Installationsprogramms (Debug-Build mit leerem Paket, Installation in der Sandbox, nichts wird geklickt). */
  async setup() {
    const zip = path.join(box, 'leer.zip'), out = path.join(os.tmpdir(), 'studyscope-fotos', 'setup');
    // Zwischengespeichertes Setup nur weiterverwenden, wenn seitdem kein Setup-Text geändert wurde
    const texts = path.join(repo, 'StudyScope.Setup', 'Resources'), built = path.join(out, 'StudyScope.Setup.dll');
    const newest = Math.max(...fs.readdirSync(texts).map(f => fs.statSync(path.join(texts, f)).mtimeMs));
    if (!fs.existsSync(built) || fs.statSync(built).mtimeMs < newest) {
      execFileSync('python', ['-c', "import sys,zipfile; zipfile.ZipFile(sys.argv[1],'w').writestr('StudyScope.UI.exe','')", zip]);
      execFileSync('dotnet', ['build', path.join(repo, 'StudyScope.Setup'), '-c', 'Debug', '-v', 'q', '--nologo', `-p:PayloadZip=${zip}`, '-o', out]);
    }
    const setup = await startApp({ exe: path.join(out, 'StudyScope.Setup.exe'), box: path.join(box, 'setup'), lang, port: 8700 + parseInt(lang, 36) % 676, // je Sprache ein eigener Port, sonst fotografiert ein Lauf das Setup des anderen
      env: { STUDYSCOPE_SETUP_SANDBOX: path.join(box, 'setup-ziel') } });
    try {
      await setup.until(`document.querySelectorAll('button').length > 1`, 'Setup'); await wait(800);
      // Versionsnummer und Sandbox-Kennzeichen gehören nicht ins Bild
      await setup.js(`document.querySelectorAll('.wizard-title span').forEach(s => s.style.display = 'none'); const w = document.createTreeWalker(document.body, 4); while (w.nextNode()) w.currentNode.data = w.currentNode.data.replace(/\\s?\\d+\\.\\d+\\.\\d+/, '')`);
      await setup.size(760, 560, 1.5); await wait(400);
      const { data: image } = await setup.cdp('Page.captureScreenshot', { format: 'png' });
      fs.writeFileSync(path.join(png, 'setup.png'), Buffer.from(image, 'base64'));
    } finally { setup.close(); }
  },
  async 'websuche-einrichten'() {
    await pick('.ss-websearch-settings');
    await js(`(() => { const s=document.querySelector('#ws-provider'); s.value='Tavily'; s.dispatchEvent(new Event('change',{bubbles:true})); })()`); await wait(400);
    await shot('websuche-einrichten', { area: dialog, pad: 0 }); await close();
  },
};

let failed = 0;
try {
  await until(`document.querySelectorAll('[data-tab]').length > 5`, 'Reiter');
  await app.size(1100, 700, 1.5); await wait(1500); await markMain();
  for (const [name, take] of Object.entries(bilder)) {
    if (only.length && !only.includes(name)) continue;
    await app.size(1100, 700, 1.5); await wait(200); await markMain();
    try { await take(); }
    catch (e) { failed++; console.log(`FEHLER ${name}: ${e.message}`); await clearMarks().catch(() => {}); await js(`document.querySelector('[data-ss-dialog-close]')?.click()`).catch(() => {}); }
    const text = await js(`document.body.innerText`);
    const user = os.userInfo().username;
    if ([user, user.split('.')[0]].some(name => text.toLowerCase().includes(name.toLowerCase()))) { failed++; console.log(`FEHLER ${name}: Benutzername im Bild`); }
  }
  if (app.errors.length) console.log('Meldungen der Oberfläche:', app.errors);
} finally { app.close(); server.close(); }
execFileSync('python', [path.join(here, 'bilder.py'), png, path.join(repo, 'docs', 'handbuch', 'bilder', lang)], { stdio: 'inherit' });
process.exit(failed ? 1 : 0);
