// PDF-Fassungen der Bedienungsanleitung: node build/handbuch/pdf.mjs <hilfe-ordner> <ziel-ordner> [sprache …]
// <hilfe-ordner> stammt aus „dotnet run --project StudyScope.Manual -- . <hilfe-ordner>“. Ohne Sprachangabe entstehen die
// Sprachen mit eigenen Kapiteln (docs/handbuch/<sprache>). Braucht Google Chrome oder Chromium (CHROME=<pfad>) und Node ≥ 22.
import { spawn } from 'node:child_process';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';

const repo = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..', '..');
const [source, target, ...only] = process.argv.slice(2);
if (!target) { console.error('Aufruf: node build/handbuch/pdf.mjs <hilfe-ordner> <ziel-ordner> [sprache …]'); process.exit(2); }
const chapters = lang => fs.existsSync(path.join(repo, 'docs/handbuch', lang)) ? fs.readdirSync(path.join(repo, 'docs/handbuch', lang)).filter(f => f.endsWith('.md')).length : 0;
const languages = only.length ? only : fs.readdirSync(source).filter(l => chapters(l) === chapters('de'));
fs.mkdirSync(target, { recursive: true });

const chrome = [process.env.CHROME, '/usr/bin/google-chrome', '/usr/bin/chromium', '/usr/bin/chromium-browser',
  'C:/Program Files/Google/Chrome/Application/chrome.exe'].find(p => p && fs.existsSync(p));
if (!chrome) throw new Error('Google Chrome wurde nicht gefunden (CHROME=<pfad> setzen).');
// Schriften, die je Sprache erscheinen müssen. Die Schriftzeichen von Chinesisch und Japanisch teilen sich die Codes, sehen aber
// verschieden aus – eine andere ostasiatische Schrift ist deshalb ein Fehler (z. B. wenn auf dem CI-Rechner ein Paket fehlt).
const requiredFont = { zh: /YaHei|Noto Sans (CJK )?SC/, ja: /Yu Gothic|Meiryo|Noto Sans (CJK )?JP/, ar: /Segoe UI|Noto Sans Arabic/ };
const eastAsianFont = /YaHei|JhengHei|SimSun|NSimSun|SimHei|Yu Gothic|Meiryo|MS (P|UI )?Gothic|Malgun|CJK|Noto (Sans|Serif) (SC|TC|HK|JP|KR)|IPA|WenQuanYi|Droid Sans Fallback/;

/** Im Browser: Satzzeichen, die am Zeilenanfang bzw. Zeilenende nicht stehen dürfen, als „Zeile davor|Zeile danach“. */
function badLineBreaks() {
  const notAtStart = '、。，．：；！？）」』】〉》〕”’…ー々・,.:;!?)]%؟،؛»', notAtEnd = '（「『【〈《〔“‘([«', found = [];
  for (const block of document.querySelectorAll('main h1, main h2, main h3, main p, main li, main td, main th, main figcaption')) {
    const walker = document.createTreeWalker(block, NodeFilter.SHOW_TEXT), range = document.createRange();
    let text = '', last = null;
    while (walker.nextNode()) {
      const node = walker.currentNode, code = node.parentElement.closest('code'); // „%APPDATA%“, „.pdf“ dürfen eine Zeile beginnen
      if (node.parentElement.closest('h1, h2, h3, p, li, td, th, figcaption, pre') !== block) continue;
      for (let i = 0; i < node.length; i++) {
        const c = node.data[i];
        if (!c.trim()) continue;
        range.setStart(node, i); range.setEnd(node, i + 1);
        const box = range.getBoundingClientRect();
        if (!box.height) continue;
        if (!code && last && box.top >= last.bottom - 2 && (notAtStart.includes(c) || notAtEnd.includes(text.at(-1)))) found.push(`${text.slice(-8)}|${node.data.slice(i, i + 6)}`);
        text += c; last = box;
      }
    }
  }
  return found;
}

const profile = fs.mkdtempSync(path.join(os.tmpdir(), 'studyscope-pdf-'));
const browser = spawn(chrome, ['--headless', '--disable-gpu', '--no-first-run', '--remote-debugging-port=0', `--user-data-dir=${profile}`, 'about:blank'], { stdio: 'ignore' });
const wait = ms => new Promise(r => setTimeout(r, ms));
let failed = false;
try {
  const portFile = path.join(profile, 'DevToolsActivePort');
  for (let i = 0; i < 100 && !fs.existsSync(portFile); i++) await wait(200);
  await wait(200);
  const port = fs.readFileSync(portFile, 'utf8').split('\n')[0];
  const page = (await (await fetch(`http://127.0.0.1:${port}/json`)).json()).find(p => p.type === 'page');
  const socket = new WebSocket(page.webSocketDebuggerUrl);
  await new Promise((resolve, reject) => { socket.onopen = resolve; socket.onerror = reject; });
  let id = 0;
  const open = new Map();
  socket.onmessage = m => {
    const d = JSON.parse(m.data), done = open.get(d.id);
    if (typeof done === 'function') { open.delete(d.id); done(d); }
  };
  const cdp = (method, params = {}) => new Promise((resolve, reject) => {
    open.set(++id, d => d.error ? reject(new Error(`${method}: ${d.error.message}`)) : resolve(d.result));
    socket.send(JSON.stringify({ id, method, params }));
  });
  const js = async expression => (await cdp('Runtime.evaluate', { expression, awaitPromise: true, returnByValue: true })).result.value;

  /** Schrift und Umbruch in der Breite des gedruckten Textes prüfen (ar, zh, ja). */
  const checkScript = async lang => {
    await cdp('Emulation.setEmulatedMedia', { media: 'print' });
    await cdp('Emulation.setDeviceMetricsOverride', { width: 650, height: 940, deviceScaleFactor: 1, mobile: false });
    const breaks = await js(`(${badLineBreaks})()`);
    if (!Array.isArray(breaks)) throw new Error(`${lang}: Umbruch ließ sich nicht prüfen.`);
    if (breaks.length) throw new Error(`${lang}: Umbruch an einem Satzzeichen: ${breaks.slice(0, 10).join('  ')}`);
    await cdp('DOM.enable'); await cdp('CSS.enable');
    const { root } = await cdp('DOM.getDocument', { depth: 1 });
    const { nodeIds } = await cdp('DOM.querySelectorAll', { nodeId: root.nodeId, selector: '.print-title small, #toc a, main h1, main h2, main p, main li, main td, main th, main figcaption, main strong, main .ui, main kbd, main code' });
    const fonts = {};
    for (const nodeId of nodeIds)
      for (const f of (await cdp('CSS.getPlatformFontsForNode', { nodeId })).fonts) fonts[f.familyName] = (fonts[f.familyName] ?? 0) + f.glyphCount;
    await cdp('CSS.disable'); await cdp('DOM.disable');
    await cdp('Emulation.clearDeviceMetricsOverride'); await cdp('Emulation.setEmulatedMedia', { media: '' });
    const names = Object.keys(fonts), wrong = lang === 'ar' ? [] : names.filter(n => eastAsianFont.test(n) && !requiredFont[lang].test(n));
    if (!names.some(n => requiredFont[lang].test(n)) || wrong.length) throw new Error(`${lang}: falsche Schrift – verwendet: ${JSON.stringify(fonts)}`);
    console.log(`${lang}: Umbruch in Ordnung, Schriften ${names.join(', ')}`);
  };

  for (const lang of languages) {
    const file = path.resolve(source, lang, 'index.html');
    await cdp('Page.navigate', { url: pathToFileURL(file).href });
    for (let i = 0; i < 100 && !(await js(`location.href.includes(${JSON.stringify(`/${lang}/`)}) && document.readyState === 'complete'`)); i++) await wait(100);
    const broken = await js(`Promise.all([...document.images].map(i => { i.loading = 'eager'; return i.decode().then(() => null, () => i.src); })).then(r => r.filter(Boolean))`);
    if (broken.length) throw new Error(`${lang}: Bilder nicht geladen: ${broken.join(', ')}`);
    if (requiredFont[lang]) await checkScript(lang);
    const { data } = await cdp('Page.printToPDF', {
      paperWidth: 8.27, paperHeight: 11.69, marginTop: 0.7, marginBottom: 0.75, marginLeft: 0.75, marginRight: 0.75,
      printBackground: true, generateDocumentOutline: true, generateTaggedPDF: true, displayHeaderFooter: true, headerTemplate: '<span></span>',
      footerTemplate: '<div style="width:100%;text-align:center;font:8pt sans-serif;color:#5c636a"><span class="pageNumber"></span></div>',
    });
    const out = path.join(target, `StudyScope-Manual-${lang}.pdf`), pdf = Buffer.from(data, 'base64');
    if (pdf.length < 100_000) throw new Error(`${lang}: PDF ist mit ${pdf.length} Byte zu klein.`);
    fs.writeFileSync(out, pdf);
    console.log(`${path.basename(out)}: ${(pdf.length / 1e6).toFixed(2)} MB`);
  }
  socket.close();
} catch (e) { failed = true; console.error(e.message); }
const ended = new Promise(r => browser.once('exit', r));
browser.kill();
await Promise.race([ended, wait(3000)]);
try { fs.rmSync(profile, { recursive: true, force: true, maxRetries: 5, retryDelay: 300 }); } catch { /* Temp-Ordner, Chrome schreibt evtl. noch */ }
process.exit(failed ? 1 : 0);
