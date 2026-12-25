// Tests der Link-Prüfung: node --test ".github/scripts/*.test.mjs" (ohne Netz)
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { checkLink, classify, extractLinks, main } from './link-check.mjs';

const U = 'https://example.org/a';
const fail = code => { throw Object.assign(new TypeError('fetch failed'), { cause: { code } }); };
const run = async (markdown, get, exists = () => true) => {
  const lines = [];
  const code = await main(['x.md'], { read: () => markdown, exists, get, wait: async () => {}, log: l => lines.push(l) });
  return { code, text: lines.join('\n') };
};

test('findet Adressen in jeder Markdown-Form und trennt Satzzeichen ab', () => {
  const { web, files } = extractLinks([
    '[a](https://example.org/1) [b](<https://example.org/2>), https://example.org/3. | https://example.org/4 |',
    '[![Bild](https://example.org/5.svg)](https://example.org/6) <img src="bild.png"> (https://example.org/7_(x)); https://example.org/8;',
    '**https://example.org/9** [L](LICENSE) [S](#marke) [K](docs/a%20b.md#teil) http://localhost:11434 http://127.0.0.1:80/x https://example.org/1#teil',
  ].join('\n'));
  assert.deepEqual(web, ['1', '2', '3', '4', '5.svg', '6', '7_(x)', '8', '9'].map(n => `https://example.org/${n}`));
  assert.deepEqual(files.sort(), ['LICENSE', 'bild.png', 'docs/a b.md'].sort());
});

test('bewertet Antworten', () => {
  for (const [answer, state] of [[{ status: 200 }, 'ok'], [{ status: 206 }, 'ok'], [{ status: 403 }, 'blocked'], [{ status: 401 }, 'blocked'], [{ status: 429 }, 'blocked'],
    [{ error: 'ERR_SSL_TLSV1_ALERT_ACCESS_DENIED' }, 'blocked'], [{ status: 404 }, 'dead'], [{ status: 410 }, 'dead'], [{ error: 'ENOTFOUND' }, 'dead'],
    [{ error: 'CERT_HAS_EXPIRED' }, 'retry'], [{ status: 503 }, 'retry'], [{ error: 'TimeoutError' }, 'retry']])
    assert.equal(classify(U, answer), state, JSON.stringify(answer));
  assert.equal(classify('https://huggingface.co/x/y', { status: 401 }), 'dead');
  assert.equal(classify('https://api.groq.com/openai/v1', { status: 401 }), 'ok');
  assert.equal(classify('https://api.groq.com/openai/v1', { status: 404 }), 'dead');
});

test('Aussetzer werden wiederholt, dauerhafte Ausfälle sind tot', async () => {
  let n = 0;
  const wait = async () => {};
  assert.equal((await checkLink(U, { wait, get: async () => ++n < 3 ? fail('ECONNRESET') : { status: 200 } })).state, 'ok');
  assert.equal((await checkLink(U, { wait, get: async () => ({ status: 503 }) })).state, 'dead');
  assert.equal((await checkLink(U, { wait, get: async () => fail('ENOTFOUND') })).state, 'dead');
});

test('nicht prüfbar ist kein Fehler, wird aber genannt', async () => {
  const { code, text } = await run(U, async () => ({ status: 403 }));
  assert.equal(code, 0);
  assert.match(text, /NICHT PRÜFBAR[\s\S]*example\.org\/a – HTTP 403/);
});

test('toter Link, fehlende Datei und leere Datei sind ein Fehler', async () => {
  assert.match((await run(U, async () => ({ status: 404 }))).text, /TOTE LINKS[\s\S]*HTTP 404 \(x\.md\)/);
  assert.equal((await run(U, async () => ({ status: 404 }))).code, 1);
  assert.equal((await run(`${U} [x](fehlt.md)`, async () => ({ status: 200 }), () => false)).code, 1);
  assert.equal((await run('kein Link', async () => ({ status: 200 }))).code, 1);
});
