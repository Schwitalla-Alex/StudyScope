// Prüft vor einem Release alle Links in README.md und THIRD-PARTY-NOTICES.md (Node ≥ 22, ohne Zusatzpakete, rund eine Minute).
//   node .github/scripts/link-check.mjs [datei.md …]
// Exit 1 bei einem toten Link. Seiten, die automatische Abfragen abweisen (401/403/429, TLS-Ablehnung), stehen als
// „nicht prüfbar“ in der Ausgabe und sind kein Fehler. Geladen wird nur bis zum Antwortkopf, nie die ganze Datei.
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';

const REPO = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..', '..');
const FILES = ['README.md', 'THIRD-PARTY-NOTICES.md'];

/** Basisadressen von Schnittstellen antworten selbst mit 404; geprüft wird ein Pfad, den es dort gibt. */
const API_PROBES = { 'https://api.groq.com/openai/v1': 'https://api.groq.com/openai/v1/models' };

const LOCAL_HOST = /^(localhost|127\.0\.0\.1|\[::1\])$/;

/** Webadressen und Verweise auf Dateien im Repository (ohne Sprungmarken und lokale Server). */
export function extractLinks(markdown) {
  const web = new Set(), files = new Set();
  for (let [url] of markdown.matchAll(/https?:\/\/(?:(?!\]\()[^\s<>"'`|])+/g)) {
    // Satzzeichen und schließende Klammern des Markdown-Texts abtrennen; Klammern, die zur Adresse gehören, bleiben
    for (let before; before !== url;) {
      before = url;
      url = url.replace(/[.,;:!?*]+$/, '');
      if (url.endsWith(')') && url.split(')').length > url.split('(').length) url = url.slice(0, -1);
      if (url.endsWith(']') && url.split(']').length > url.split('[').length) url = url.slice(0, -1);
    }
    if (URL.canParse(url) && !LOCAL_HOST.test(new URL(url).hostname)) web.add(url.replace(/#.*$/, ''));
  }
  for (const [, , target] of markdown.matchAll(/(\]\(<?|(?:src|href)=")([^\s)>"]+)/g))
    if (!/^([a-z][a-z0-9+.-]*:|#|\/\/)/i.test(target)) files.add(decodeURIComponent(target.replace(/[#?].*$/, '')));
  return { web: [...web], files: [...files] };
}

/** Bewertet eine Antwort: ok, blocked (nicht prüfbar), dead oder retry (vorübergehend, nach Wiederholungen dead). */
export function classify(url, { status, error }) {
  if (error) return /ALERT|HANDSHAKE_FAILURE/.test(error) ? 'blocked' : error === 'ENOTFOUND' ? 'dead' : 'retry';
  if (status >= 200 && status < 300) return 'ok';
  if (API_PROBES[url]) return status === 401 || status === 403 ? 'ok' : 'dead'; // Schlüssel verlangt = Schnittstelle vorhanden
  // Hugging Face meldet 401 für Repositorys, die es nicht (mehr) gibt
  if (status === 401 && new URL(url).hostname === 'huggingface.co') return 'dead';
  if (status === 401 || status === 403 || status === 429) return 'blocked';
  return status >= 500 || status === 408 ? 'retry' : 'dead';
}

async function request(url, get) {
  try {
    const response = await get(API_PROBES[url] ?? url, { redirect: 'follow', headers: { 'User-Agent': 'Mozilla/5.0 (compatible; link-check)' }, signal: AbortSignal.timeout(20000) });
    await response.body?.cancel();
    return { status: response.status };
  } catch (e) {
    return { error: String(e?.cause?.code ?? e?.name ?? e) };
  }
}

export async function checkLink(url, { get = fetch, wait = ms => new Promise(r => setTimeout(r, ms)), tries = 3 } = {}) {
  for (let i = 1; ; i++) {
    const answer = await request(url, get), state = classify(url, answer), detail = answer.error ?? `HTTP ${answer.status}`;
    // Auch ein Namensfehler kann ein kurzer Netzausfall sein; ein eindeutiger HTTP-Status nicht
    if (state === 'ok' || state === 'blocked' || (state === 'dead' && !answer.error)) return { url, state, detail };
    if (i >= tries) return { url, state: 'dead', detail };
    await wait(2000 * i);
  }
}

export async function main(args, { read = f => fs.readFileSync(f, 'utf8'), exists = fs.existsSync, log = console.log, ...options } = {}) {
  const web = new Map(), dead = [];
  for (const file of args.length ? args : FILES) {
    const full = path.resolve(REPO, file), links = extractLinks(read(full));
    for (const url of links.web) web.set(url, [...(web.get(url) ?? []), file]);
    for (const target of links.files) if (!exists(path.resolve(path.dirname(full), target))) dead.push(`${target} – Datei fehlt (${file})`);
  }
  if (!web.size) { log('ABBRUCH – keine Links gefunden, die Prüfung ist nicht aussagekräftig.'); return 1; }

  const queue = [...web.keys()], results = [];
  await Promise.all(Array.from({ length: 8 }, async () => { while (queue.length) results.push(await checkLink(queue.shift(), options)); }));
  results.sort((a, b) => a.url.localeCompare(b.url));
  const line = r => `${r.url} – ${r.detail} (${web.get(r.url).join(', ')})`;
  const blocked = results.filter(r => r.state === 'blocked');
  dead.push(...results.filter(r => r.state === 'dead').map(line));

  if (blocked.length) log(`NICHT PRÜFBAR (weist automatische Abfragen ab, kein Fehler):\n${blocked.map(r => `  ${line(r)}`).join('\n')}`);
  if (dead.length) log(`TOTE LINKS:\n${dead.map(d => `  ${d}`).join('\n')}`);
  log(`${web.size} Links: ${results.filter(r => r.state === 'ok').length} in Ordnung, ${blocked.length} nicht prüfbar, ${dead.length} tot.`);
  return dead.length ? 1 : 0;
}

if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) process.exitCode = await main(process.argv.slice(2));
