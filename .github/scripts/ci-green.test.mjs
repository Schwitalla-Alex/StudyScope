// Tests der Merge-Prüfung: node --test ".github/scripts/*.test.mjs" (ohne Netz, gh ist eine Attrappe)
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { evaluate, main, requiredJobs } from './ci-green.mjs';

const SHA = 'a'.repeat(40), MERGE = 'b'.repeat(40);
const job = (name, conclusion = 'success', status = 'completed') => ({ name, status, conclusion });
const list = (key, items, total = items.length) => ({ total_count: total, [key]: items });
const FEATURE = [...requiredJobs({ kind: 'pr', branch: 'feature/x' }).map(n => job(n)), job('Installationspaket', 'skipped')];
const RELEASE = requiredJobs({ kind: 'pr', branch: 'release/1.0.0' }).map(n => job(n));

/** gh-Attrappe; merges zählt die Merge-Aufrufe. Antworten lassen sich je Abfrage überschreiben (Funktion = je Aufruf). */
function fakeGh({ pr = {}, checks = FEATURE, runs = [job('CI')], statuses = [], raw = {} } = {}) {
  const calls = [], merges = [];
  let merged = false;
  const answer = (key, value) => {
    const own = typeof raw[key] === 'function' ? raw[key]() : raw[key];
    return own !== undefined ? own : JSON.stringify(value);
  };
  const gh = args => {
    calls.push(args);
    const line = args.join(' ');
    if (line.startsWith('pr merge')) { const text = answer('merge', ''); merges.push(args); merged = true; return text; }
    if (line.startsWith('pr view')) return merged
      ? answer('merged', { state: 'MERGED', mergeCommit: { oid: MERGE } })
      : answer('pr', { state: 'OPEN', isDraft: false, baseRefName: 'master', headRefName: 'feature/x', headRefOid: SHA, mergeable: 'MERGEABLE', ...pr });
    if (line.includes('/check-runs')) return answer('checks', list('check_runs', typeof checks === 'function' ? checks() : checks));
    if (line.includes('/actions/runs')) return answer('runs', list('workflow_runs', runs));
    if (line.includes('/status')) return answer('status', { state: 'pending', ...list('statuses', statuses) });
    if (line.includes('/commits/')) return answer('commit', { sha: SHA });
    throw new Error(`Unerwarteter Aufruf: ${line}`);
  };
  return { gh, calls, merges };
}

const run = async (fake, args = ['pr', '1', '--merge'], options = {}) => {
  const lines = [];
  const code = await main(args, { gh: fake.gh, wait: async () => {}, log: l => lines.push(l), maxPolls: 3, ...options });
  return { code, text: lines.join('\n') };
};
const refuses = async (fake, pattern, args) => {
  const { code, text } = await run(fake, args);
  assert.equal(code, 1, text);
  assert.equal(fake.merges.length, 0, 'darf nicht mergen');
  assert.match(text, pattern);
};

test('alle Jobs grün: mergt genau den geprüften Commit', async () => {
  const fake = fakeGh();
  const { code, text } = await run(fake);
  assert.equal(code, 0, text);
  assert.deepEqual(fake.merges, [['pr', 'merge', '1', '--merge', '--match-head-commit', SHA]]);
});

test('ohne --merge wird nur geprüft', async () => {
  const fake = fakeGh();
  assert.equal((await run(fake, ['pr', '1'])).code, 0);
  assert.equal(fake.merges.length, 0);
});

for (const conclusion of ['failure', 'cancelled', 'timed_out', 'action_required', 'neutral', 'stale', 'startup_failure', 'skipped', 'neu-erfunden', '', null, undefined])
  test(`ein Job mit Ergebnis „${conclusion}“ verhindert den Merge`, () =>
    refuses(fakeGh({ checks: FEATURE.map(c => c.name === 'Bedienungsanleitung (PDF)' ? { ...c, conclusion } : c) }), /NICHT GRÜN[^]*Bedienungsanleitung \(PDF\)/));

for (const status of ['queued', 'in_progress', 'waiting', undefined])
  test(`ein Job im Zustand „${status}“ verhindert den Merge`, () =>
    refuses(fakeGh({ checks: FEATURE.map((c, i) => i === 0 ? { name: c.name, status, conclusion: null } : c) }), /NICHT GRÜN/));

test('auch ein zusätzlicher, unbekannter Job muss grün sein', () => refuses(fakeGh({ checks: [...FEATURE, job('Neuer Job', 'failure')] }), /Neuer Job: failure/));

for (const name of requiredJobs({ kind: 'pr', branch: 'feature/x' }))
  test(`Pflicht-Job „${name}“ fehlt: kein Merge`, () => refuses(fakeGh({ checks: FEATURE.filter(c => c.name !== name) }), /fehlt/));

test('gar keine Jobs sind nicht grün', () => refuses(fakeGh({ checks: [], runs: [] }), /fehlt/));

test('Release-PR braucht die Paket-Jobs, übersprungen genügt nicht', async () => {
  const pr = { headRefName: 'release/1.0.0' };
  await refuses(fakeGh({ pr }), /Installationspaket: skipped/);
  assert.equal((await run(fakeGh({ pr, checks: RELEASE }))).code, 0);
});

test('roter oder laufender Workflow verhindert den Merge', async () => {
  await refuses(fakeGh({ runs: [job('CI', 'failure')] }), /Workflow „CI“: failure/);
  await refuses(fakeGh({ runs: [job('CI', null, 'in_progress')] }), /Workflow „CI“: in_progress/);
});

test('Commit-Status zählen mit', async () => {
  for (const state of ['failure', 'error', 'pending']) await refuses(fakeGh({ statuses: [{ context: 'extern', state }] }), /extern/);
  assert.equal((await run(fakeGh({ statuses: [{ context: 'extern', state: 'success' }] }))).code, 0);
});

// Kern der Reparatur: Eine gescheiterte Abfrage gilt nie als grün
const broken = {
  'Exit-Code ≠ 0': () => { throw Object.assign(new Error('Command failed'), { stderr: 'HTTP 502' }); },
  'leere Antwort': '', 'nur Leerraum': ' \n', 'kein JSON': 'error connecting to api.github.com', 'null': 'null', 'Zahl': '0',
  'leeres Objekt': '{}', 'leeres Array': '[]', 'Fehlerobjekt': '{"message":"Not Found"}',
};
for (const key of ['pr', 'checks', 'runs', 'status'])
  for (const [name, value] of Object.entries(broken))
    test(`Abfrage „${key}“ scheitert (${name}): kein Merge`, () => refuses(fakeGh({ raw: { [key]: value } }), /ABBRUCH|NICHT GRÜN/));

test('unvollständige Liste (mehr Jobs als geliefert) ist nicht grün', () =>
  refuses(fakeGh({ raw: { checks: JSON.stringify(list('check_runs', FEATURE, FEATURE.length + 1)) } }), /unvollständig/));

test('PR geschlossen, Entwurf, falsche Basis, Konflikt, Commit unbekannt: kein Merge', async () => {
  for (const pr of [{ state: 'CLOSED' }, { state: 'MERGED' }, { isDraft: true }, { baseRefName: 'anderer' }, { mergeable: 'CONFLICTING' }, { headRefOid: '' }, { headRefName: '' }])
    await refuses(fakeGh({ pr }), /ABBRUCH/);
});

test('--wait wartet auf laufende Jobs und mergt dann', async () => {
  let n = 0;
  const fake = fakeGh({ checks: () => ++n < 3 ? FEATURE.map(c => ({ ...c, status: 'in_progress', conclusion: null })) : FEATURE });
  assert.equal((await run(fake, ['pr', '1', '--wait', '--merge'])).code, 0);
  assert.equal(n, 3);
});

test('CodeQL „neutral“, solange Analysen laufen: --wait wartet weiter; bleibt es dabei, kein Merge', async () => {
  const neutral = FEATURE.map(c => c.name === 'CodeQL' ? { ...c, conclusion: 'neutral' } : c), running = job('Analyze (csharp)', null, 'in_progress');
  const args = ['pr', '1', '--wait', '--merge'];
  let n = 0;
  assert.equal((await run(fakeGh({ checks: () => ++n < 3 ? [...neutral, running] : FEATURE }), args)).code, 0);
  assert.equal(n, 3);
  await refuses(fakeGh({ checks: [...neutral, running] }), /CodeQL: neutral/, args);
  n = 0;
  await refuses(fakeGh({ checks: () => { n++; return neutral; } }), /CodeQL: neutral/, args);
  assert.equal(n, 1, 'nichts läuft mehr: sofort ablehnen');
});

test('--wait: Zeit abgelaufen, roter Job oder Abfragefehler unterwegs mergen nicht', async () => {
  const running = FEATURE.map(c => ({ ...c, status: 'in_progress', conclusion: null }));
  const args = ['pr', '1', '--wait', '--merge'];
  await refuses(fakeGh({ checks: running }), /NICHT GRÜN/, args);
  let n = 0;
  await refuses(fakeGh({ checks: () => ++n < 2 ? running : FEATURE.map((c, i) => i ? c : { ...c, conclusion: 'failure' }) }), /failure/, args);
  n = 0;
  await refuses(fakeGh({ checks: running, raw: { checks: () => { if (++n > 1) throw new Error('Netz weg'); } } }), /ABBRUCH[^]*Netz weg/, args);
});

test('neuer Commit während des Wartens: geprüft und gemergt wird nur der neue', async () => {
  let n = 0;
  const fake = fakeGh({
    checks: () => n < 2 ? FEATURE.map(c => ({ ...c, status: 'queued', conclusion: null })) : FEATURE,
    raw: { pr: () => JSON.stringify({ state: 'OPEN', isDraft: false, baseRefName: 'master', headRefName: 'feature/x', mergeable: 'UNKNOWN', headRefOid: (++n < 2 ? 'c' : 'd').repeat(40) }) },
  });
  assert.equal((await run(fake, ['pr', '1', '--wait', '--merge'])).code, 0);
  assert.equal(fake.merges[0].at(-1), 'd'.repeat(40));
  assert.ok(fake.calls.some(c => c.join(' ').includes(`${'d'.repeat(40)}/check-runs`)));
});

test('gescheiterter Merge ist ein Fehler', async () => {
  for (const raw of [{ merge: () => { throw new Error('nicht erlaubt'); } }, { merged: '{"state":"OPEN","mergeCommit":null}' }])
    assert.equal((await run(fakeGh({ raw }))).code, 1);
});

test('commit: master braucht Tests, Analyse und Pakete', async () => {
  const jobs = requiredJobs({ kind: 'commit' }).map(n => job(n));
  assert.equal((await run(fakeGh({ checks: jobs }), ['commit', 'master'])).code, 0);
  for (const missing of jobs) await refuses(fakeGh({ checks: jobs.filter(j => j !== missing) }), /fehlt/, ['commit', 'master']);
  await refuses(fakeGh({ checks: jobs, raw: { commit: '{}' } }), /ABBRUCH/, ['commit', 'master']);
});

test('falscher Aufruf bricht ab', async () => {
  for (const args of [[], ['pr'], ['pr', 'abc'], ['pr', '1', '--force'], ['pr', '1', '2'], ['commit', 'master', '--merge'], ['tag', '1']])
    await refuses(fakeGh(), /Aufruf:/, args);
});

test('evaluate ohne Pflicht-Jobs oder ohne Daten ist nie grün', () => {
  assert.equal(evaluate({}).state, 'red');
  assert.equal(evaluate({ checks: list('check_runs', []), runs: list('workflow_runs', []), status: list('statuses', []), required: [] }).state, 'red');
});
