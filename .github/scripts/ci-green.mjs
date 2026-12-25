// Prüft, ob die CI eines Commits ausdrücklich grün ist, und mergt auf Wunsch den Pull Request. Braucht Node ≥ 22 und gh.
//   node .github/scripts/ci-green.mjs pr <nummer> [--wait] [--merge]     Pull Request prüfen (und mergen)
//   node .github/scripts/ci-green.mjs commit <sha|branch> [--wait]       Commit prüfen, z. B. master vor dem Tag
// Exit 0 nur, wenn jeder Job „success“ meldet und alle Pflicht-Jobs vorhanden sind. Alles andere – roter, abgebrochener,
// laufender, fehlender oder unbekannter Job, gescheiterte oder unvollständige Abfrage – ist Exit 1, und es wird nicht gemergt.
import { execFileSync } from 'node:child_process';
import { pathToFileURL } from 'node:url';

const TESTS = ['Build und Tests (Windows)', 'Build und Tests (Linux)', 'Bedienungsanleitung (PDF)'];
const PACKAGES = ['Installationspaket (windows-latest, Windows)', 'Installationspaket (ubuntu-latest, Linux)'];
const PACKAGES_SKIPPED = 'Installationspaket'; // Name des Matrix-Jobs, wenn er wegen seiner Bedingung nicht läuft

/** Pflicht-Jobs: In release/*-Pull-Requests und auf master laufen auch die Paket-Jobs (siehe ci.yml). */
export const requiredJobs = ({ kind, branch = '' }) => kind === 'pr'
  ? [...TESTS, 'CodeQL', ...(branch.startsWith('release/') ? PACKAGES : [])]
  : [...TESTS, 'Analyze (csharp)', ...PACKAGES];

const isList = (list, total) => Array.isArray(list) && Number.isInteger(total) && total === list.length;

/**
 * Bewertet die Antworten von GitHub: { state: 'green' | 'pending' | 'red', problems }.
 * „green“ entsteht nur ganz am Ende; was nicht ausdrücklich als Erfolg erkannt ist, ist ein Problem.
 */
export function evaluate({ checks, runs, status, required, packagesMaySkip = false }) {
  const red = [], pending = [];
  if (!isList(checks?.check_runs, checks?.total_count)) red.push('Die Liste der Jobs fehlt oder ist unvollständig.');
  if (!isList(runs?.workflow_runs, runs?.total_count)) red.push('Die Liste der Workflow-Läufe fehlt oder ist unvollständig.');
  if (!isList(status?.statuses, status?.total_count)) red.push('Die Liste der Commit-Status fehlt oder ist unvollständig.');
  if (!Array.isArray(required) || !required.length) red.push('Es sind keine Pflicht-Jobs festgelegt.');
  if (red.length) return { state: 'red', problems: red };

  // CodeQL steht auf „neutral“, bis alle Analysen fertig sind: beim Warten kein endgültiger Fehler, aber nie grün
  const neutral = [];
  const judge = (label, item, maySkip) => {
    if (item?.status !== 'completed') pending.push(`${label}: ${item?.status ?? 'ohne Status'}`);
    else if (item.conclusion === 'neutral') neutral.push(`${label}: neutral`);
    else if (item.conclusion !== 'success' && !(maySkip && item.conclusion === 'skipped')) red.push(`${label}: ${item.conclusion ?? 'ohne Ergebnis'}`);
  };
  for (const c of checks.check_runs) judge(c?.name ?? 'Job ohne Namen', c, packagesMaySkip && c?.name === PACKAGES_SKIPPED);
  for (const r of runs.workflow_runs) judge(`Workflow „${r?.name ?? '?'}“`, r, false);
  for (const s of status.statuses)
    if (s?.state !== 'success') (s?.state === 'pending' ? pending : red).push(`${s?.context ?? 'Status'}: ${s?.state ?? 'ohne Ergebnis'}`);
  (pending.length ? pending : red).push(...neutral);
  // Direkt nach einem Push fehlen Jobs noch: beim Warten kein endgültiger Fehler, aber nie grün
  for (const name of required)
    if (!checks.check_runs.some(c => c?.name === name)) pending.push(`${name}: fehlt`);

  if (red.length) return { state: 'red', problems: [...red, ...pending] };
  return pending.length ? { state: 'pending', problems: pending } : { state: 'green', problems: [] };
}

/** Ruft gh auf. Exit-Code ≠ 0, Startfehler und Zeitüberschreitung werfen – nie eine leere Antwort. */
const runGh = args => execFileSync('gh', args, { encoding: 'utf8', timeout: 60_000, maxBuffer: 64 * 1024 * 1024 });

const json = (gh, args) => {
  const text = gh(args);
  if (typeof text !== 'string' || !text.trim()) throw new Error(`Leere Antwort auf „gh ${args.join(' ')}“.`);
  const value = JSON.parse(text);
  if (value === null || typeof value !== 'object') throw new Error(`Unerwartete Antwort auf „gh ${args.join(' ')}“.`);
  return value;
};

const isSha = sha => /^[0-9a-f]{40}$/.test(sha ?? '');

function query(gh, { kind, target }) {
  let sha, branch;
  if (kind === 'pr') {
    const pr = json(gh, ['pr', 'view', target, '--json', 'state,isDraft,baseRefName,headRefName,headRefOid,mergeable']);
    if (pr.state !== 'OPEN' || pr.isDraft !== false) throw new Error(`Pull Request ${target} ist nicht offen oder ein Entwurf.`);
    if (pr.baseRefName !== 'master') throw new Error(`Pull Request ${target} zielt auf „${pr.baseRefName}“ statt auf master.`);
    if (pr.mergeable === 'CONFLICTING') throw new Error(`Pull Request ${target} hat Konflikte mit master.`);
    [sha, branch] = [pr.headRefOid, pr.headRefName];
    if (typeof branch !== 'string' || !branch) throw new Error('Der Branch des Pull Requests ist unbekannt.');
  } else sha = json(gh, ['api', `repos/{owner}/{repo}/commits/${encodeURIComponent(target)}`]).sha;
  if (!isSha(sha)) throw new Error('Der Commit ließ sich nicht bestimmen.');

  const at = `repos/{owner}/{repo}/commits/${sha}`;
  const required = requiredJobs({ kind, branch });
  return {
    sha,
    ...evaluate({
      checks: json(gh, ['api', `${at}/check-runs?per_page=100`]),
      runs: json(gh, ['api', `repos/{owner}/{repo}/actions/runs?head_sha=${sha}&per_page=100`]),
      status: json(gh, ['api', `${at}/status?per_page=100`]),
      required,
      packagesMaySkip: !required.includes(PACKAGES[0]),
    }),
  };
}

const sleep = ms => new Promise(resolve => setTimeout(resolve, ms));

/** Liefert den Exit-Code. gh, Uhr und Ausgabe sind für die Tests austauschbar. */
export async function main(argv, { gh = runGh, wait = sleep, log = console.log, intervalMs = 20_000, maxPolls = 180 } = {}) {
  try {
    const flags = argv.filter(a => a.startsWith('--')), [kind, target, ...rest] = argv.filter(a => !a.startsWith('--'));
    const unknown = flags.filter(f => f !== '--wait' && f !== '--merge');
    const merge = flags.includes('--merge');
    if (unknown.length || rest.length || !target || !['pr', 'commit'].includes(kind) || (kind === 'pr' && !/^\d+$/.test(target)) || (merge && kind !== 'pr'))
      throw new Error('Aufruf: ci-green.mjs pr <nummer> [--wait] [--merge] | commit <sha|branch> [--wait]');

    let result = query(gh, { kind, target });
    for (let i = 0; flags.includes('--wait') && result.state === 'pending' && i < maxPolls; i++) {
      await wait(intervalMs);
      result = query(gh, { kind, target });
    }
    if (result.state !== 'green') {
      log(`NICHT GRÜN – ${kind} ${target} (${result.sha}):\n${result.problems.map(p => `  ${p}`).join('\n')}`);
      if (merge) log('Es wurde nicht gemergt.');
      return 1;
    }
    log(`GRÜN – ${kind} ${target} (${result.sha}): alle Jobs erfolgreich.`);
    if (!merge) return 0;

    gh(['pr', 'merge', target, '--merge', '--match-head-commit', result.sha]);
    const merged = json(gh, ['pr', 'view', target, '--json', 'state,mergeCommit']);
    if (merged.state !== 'MERGED' || !isSha(merged.mergeCommit?.oid)) throw new Error('GitHub meldet den Pull Request nach dem Merge nicht als gemergt.');
    log(`GEMERGT als ${merged.mergeCommit.oid}`);
    return 0;
  } catch (e) {
    log(`ABBRUCH – der Stand der CI ist nicht gesichert, das gilt als nicht grün: ${String(e?.stderr || e?.message || e).trim()}`);
    return 1;
  }
}

if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) process.exitCode = await main(process.argv.slice(2));
