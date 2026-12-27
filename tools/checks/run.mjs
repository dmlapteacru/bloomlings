// Every local check in one run: built once in Release, spread over the computer's cores, compared with the known failures.
//   node tools/checks/run.mjs                    everything
//   node tools/checks/run.mjs --changed <ref>    only what the changes since <ref> (committed or not) can reach
//   node tools/checks/run.mjs --only a,b         the named groups (--list names them)
//   node tools/checks/run.mjs --jobs N           at most N cores (all of them by default)
//   node tools/checks/run.mjs --fresh            replays also the levels these very rules replayed before on this computer
// Exit code 0: nothing failed that is not in known-failures.json. See README.md beside this file.
import { execFileSync, spawn } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, readdirSync, rmSync, writeFileSync, createWriteStream } from 'node:fs';
import { availableParallelism } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { groupsFor, newFailures, parseTrx, previewFailures } from './rules.mjs';

const root = resolve(dirname(fileURLToPath(import.meta.url)), '..', '..');
const out = join(root, 'core', 'artifacts', 'checks');
const args = process.argv.slice(2);
const value = name => { const i = args.indexOf(name); return i < 0 ? null : args[i + 1]; };
const cores = Math.max(1, Number(value('--jobs')) || availableParallelism());
if (args.includes('--fresh')) process.env.BLOOMLINGS_REPLAY_ALL = '1'; // RoundReplayMemory
const known = JSON.parse(readFileSync(join(root, 'tools', 'checks', 'known-failures.json'), 'utf8'));

const core = name => `core/tests/Bloomlings.${name}.Tests`;
const client = 'client/DotnetCheck/Bloomlings.Client.DotnetCheck.csproj';
const REPLAY = 'TheLevel_ReplaysAsTheReference';
const SLING = 'Slingshot';
const HEAVY = ['RoundGameplayTests', 'ShopBodyRasterTests', 'RasterRowsTests', 'BoardPicturesTests'];
const test = (id, group, seconds, project, filter, workers = 1) => ({ id, group, seconds, weight: workers, trx: `${id}.trx`,
  cmd: 'dotnet', args: ['test', project, '-c', 'Release', '--no-build', '--logger', `trx;LogFileName=${id}.trx`, '--results-directory', out,
    ...(filter ? ['--filter', filter] : []), '--', `NUnit.NumberOfTestWorkers=${workers}`] });
const preview = 'playtest/preview/bin/Release/net10.0/Bloomlings.Playtest.Preview' + (process.platform === 'win32' ? '.exe' : '');
const shards = Math.max(4, cores * 2);
const list = dir => readdirSync(join(root, dir)).filter(f => /\.test\.m?js$/.test(f)).map(f => `${dir}/${f}`);

// seconds: roughly what a job takes on one core, only to start the long ones first.
const jobs = [
  test('replays', 'replays', 900, core('Pipeline'), `FullyQualifiedName~${REPLAY}`, Math.max(1, Math.ceil(cores / 2))),
  test('pipeline', 'pipeline', 10, core('Pipeline'), `FullyQualifiedName!~${REPLAY}`),
  test('core', 'core', 60, core('Core')),
  test('solver', 'core', 2, core('Solver')),
  test('content', 'content', 10, core('Content')),
  test('generator', 'generator', 100, core('Generator')),
  test('client-slingshot', 'client', 140, client, `FullyQualifiedName~${SLING}`),
  test('client-heavy', 'client', 120, client, HEAVY.map(c => `FullyQualifiedName~${c}`).join('|')),
  test('client', 'client', 100, client, [SLING, ...HEAVY].map(c => `FullyQualifiedName!~${c}`).join('&')),
  { id: 'js', group: 'js', seconds: 90, weight: 1, cmd: 'node', args: ['--test', '--test-concurrency=1', ...list('tools/rounds/test'), ...list('backend/tests'), ...list('tools/checks')] },
  { id: 'check', group: 'check', seconds: 200, weight: 1, cmd: 'dotnet', args: ['run', '--no-build', '-c', 'Release', '--project', 'playtest/check'] },
  ...Array.from({ length: shards }, (_, i) => ({ id: `preview-${i}`, group: 'preview', seconds: 200, weight: 1, preview: true, cmd: join(root, preview),
    args: ['--check', '--shard', `${i}/${shards}`, '--slots', join(out, `slots-${i}.txt`), '--times', join(out, `times-${i}.txt`), '--out', join(out, `frames-${i}`)] })),
];
const groups = [...new Set(jobs.map(j => j.group))];
if (args.includes('--list')) { console.log(groups.join('\n')); process.exit(0); }

let chosen = new Set(groups);
if (value('--only')) {
  chosen = new Set(value('--only').split(','));
  const wrong = [...chosen].filter(g => !groups.includes(g));
  if (wrong.length) { console.error(`no such group: ${wrong.join(', ')} (there are ${groups.join(', ')})`); process.exit(2); }
} else if (args.includes('--changed')) {
  const ref = value('--changed');
  const git = (...a) => execFileSync('git', a, { cwd: root, encoding: 'utf8', maxBuffer: 1 << 28 }).split('\0').filter(Boolean);
  const files = [...new Set([...git('diff', '--name-only', '--no-renames', '-z', ref, '--'), ...git('ls-files', '--others', '--exclude-standard', '-z')])];
  chosen = groupsFor(files, groups);
  console.log(`${files.length} files changed since ${ref}: ${[...chosen].join(', ') || 'nothing to check'}`);
  const left = groups.filter(g => !chosen.has(g));
  if (left.length) console.log(`not reached by them, left out: ${left.join(', ')}`);
}

const start = Date.now();
const time = ms => `${Math.floor(ms / 60000)}:${String(Math.round(ms / 1000) % 60).padStart(2, '0')}`;
rmSync(out, { recursive: true, force: true });
mkdirSync(out, { recursive: true });

function run(id, cmd, argv) {
  return new Promise(done => {
    const log = createWriteStream(join(out, `${id}.log`));
    const child = spawn(cmd, argv, { cwd: root, stdio: ['ignore', 'pipe', 'pipe'] });
    child.stdout.pipe(log, { end: false });
    child.stderr.pipe(log, { end: false });
    child.on('error', e => { log.end(String(e)); done(-1); });
    child.on('close', code => log.end(() => done(code ?? -1)));
  });
}

const todo = jobs.filter(j => chosen.has(j.group)).sort((a, b) => b.seconds / b.weight - a.seconds / a.weight);
const builds = [];
if (todo.some(j => ['replays', 'pipeline', 'core', 'content', 'generator'].includes(j.group))) builds.push('core/Bloomlings.sln');
if (chosen.has('client')) builds.push(client);
if (chosen.has('check')) builds.push('playtest/check');
if (chosen.has('preview')) builds.push('playtest/preview');
for (const project of builds) {
  const id = 'build-' + project.replace(/\W+/g, '-');
  if (await run(id, 'dotnet', ['build', project, '-c', 'Release', `-m:${cores}`]) !== 0) {
    console.log(readFileSync(join(out, `${id}.log`), 'utf8').split('\n').filter(l => / error /.test(l)).slice(0, 20).join('\n'));
    console.log(`FAILED: ${project} does not build`);
    process.exit(1);
  }
}
if (builds.length) console.log(`built in ${time(Date.now() - start)}`);

const fresh = [];      // failures nobody knows yet
const seen = new Set(); // the known tests that failed again
const ran = new Set();
let previewLines = [];
function judge(job, code) {
  const text = existsSync(join(out, `${job.id}.log`)) ? readFileSync(join(out, `${job.id}.log`), 'utf8') : '';
  if (job.trx) {
    const file = join(out, job.trx);
    const xml = existsSync(file) ? readFileSync(file, 'utf8') : '';
    const results = parseTrx(xml);
    // A job that broke off or found no tests is a failure of its own, never a quiet pass.
    if (!results.length) { fresh.push(`${job.id}: no test ran (exit ${code}), see ${job.id}.log`); return 'no test ran'; }
    const failed = results.filter(r => r.outcome === 'Failed');
    results.forEach(r => ran.add(r.name));
    failed.forEach(f => known.tests.includes(f.name) ? seen.add(f.name) : fresh.push(`${job.id}: ${f.name}`));
    if (code !== 0 && !failed.length) fresh.push(`${job.id}: broke off (exit ${code}), see ${job.id}.log`);
    const unchanged = xml.split('<StdOut>unchanged since its replay').length - 1; // each test's own output, not the run's
    return `${results.length} tests, ${failed.length} failed` + (unchanged ? `, ${unchanged} of them unchanged since their replay` : '');
  }
  if (job.preview) {
    const finished = /^checks: /m.test(text);
    if (!finished) fresh.push(`${job.id}: broke off (exit ${code}), see ${job.id}.log`);
    previewLines.push(...text.split('\n').filter(l => l.startsWith('FAIL ')));
    return finished ? `${(text.match(/^frames: (\d+)/m) ?? [])[1]} frames` : 'broke off';
  }
  if (code !== 0) fresh.push(`${job.id}: exit ${code}, see ${job.id}.log\n` + text.split('\n').filter(l => /^\s*not ok|FAIL/.test(l)).slice(0, 10).join('\n'));
  return code === 0 ? 'ok' : `exit ${code}`;
}

let free = cores;
const running = new Set();
const queue = [...todo];
while (queue.length || running.size) {
  for (let i = 0; i < queue.length;) {
    if (queue[i].weight > free) { i++; continue; }
    const job = queue.splice(i, 1)[0];
    free -= job.weight;
    const from = Date.now();
    const p = run(job.id, job.cmd, job.args).then(code => {
      free += job.weight;
      running.delete(p);
      console.log(`${time(Date.now() - start).padStart(6)}  ${job.id}: ${judge(job, code)} (${time(Date.now() - from)})`);
    });
    running.add(p);
  }
  await Promise.race(running);
}

if (chosen.has('preview')) {
  const slots = Array.from({ length: shards }, (_, i) => join(out, `slots-${i}.txt`));
  if (slots.every(existsSync)) {
    const code = await run('preview-coverage', join(root, preview), ['--coverage', ...slots]);
    const text = readFileSync(join(out, 'preview-coverage.log'), 'utf8');
    if (!/^checks: /m.test(text)) fresh.push(`preview-coverage: broke off (exit ${code})`);
    previewLines.push(...text.split('\n').filter(l => l.startsWith('FAIL ')));
  }
  const counted = previewFailures(previewLines);
  if (args.includes('--write-preview')) {
    known.preview = Object.fromEntries(Object.entries(counted).sort(([a], [b]) => a < b ? -1 : 1));
    writeFileSync(join(root, 'tools', 'checks', 'known-failures.json'), JSON.stringify(known, null, 2) + '\n');
  }
  fresh.push(...newFailures(counted, known.preview).map(l => 'preview: ' + l));
  const gone = Object.entries(known.preview).filter(([k, n]) => (counted[k] ?? 0) < n).map(([k]) => k);
  if (gone.length) console.log(`better than known-failures.json (take them out or lower them): \n  ${gone.join('\n  ')}`);
}

const fixed = known.tests.filter(t => ran.has(t) && !seen.has(t));
if (fixed.length) console.log(`these pass now, take them out of known-failures.json:\n  ${fixed.join('\n  ')}`);
console.log(`${seen.size} known test failures, ${time(Date.now() - start)} in all; logs in core/artifacts/checks/`);
if (fresh.length) { console.log(`NEW FAILURES (${fresh.length}):\n  ${fresh.join('\n  ')}`); process.exit(1); }
console.log('OK: nothing new fails');
