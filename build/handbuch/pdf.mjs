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

  for (const lang of languages) {
    const file = path.resolve(source, lang, 'index.html');
    await cdp('Page.navigate', { url: pathToFileURL(file).href });
    for (let i = 0; i < 100 && !(await js(`location.href.includes(${JSON.stringify(`/${lang}/`)}) && document.readyState === 'complete'`)); i++) await wait(100);
    const broken = await js(`Promise.all([...document.images].map(i => { i.loading = 'eager'; return i.decode().then(() => null, () => i.src); })).then(r => r.filter(Boolean))`);
    if (broken.length) throw new Error(`${lang}: Bilder nicht geladen: ${broken.join(', ')}`);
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
