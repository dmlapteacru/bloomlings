// Writes reference-rounds.json: what the reference round engine (tools/rounds/engine/, JS) does on the placed round
// levels, for RoundReferenceTests (the C# port must match it exactly). Run from the repository root:
//   node core/tests/Bloomlings.Core.Tests/Rounds/Fixtures/export-reference.cjs [first] [last]
// It takes a few minutes (every recorded random game is replayed). Regenerate only after a reviewed change of the
// reference engine or of the levels in content/rounds/levels/, and commit the fixture with that change.
//
// Per level:
// - solution: the saved route replayed patiently (all work settles before each command, as measure.mjs solve / trace.mjs);
//   per command window the SHA-256 of the canonical event lines and of the extended signature right after the command;
//   the outcome, the end time and the final extended signature;
// - timed: the same route on trace.mjs's running clock with fractional-millisecond delays (idle time kept apart, a refused
//   tap waits in 100 ms chunks), so commands land while work is in flight;
// - random: every game of the level's recorded random test (measure.mjs randomGame, seed seedBase*7919+n*104729+1):
//   [seed, won 1/0, end µs, first 16 hex digits of the final signature's SHA-256, status letter];
// - solver: the patient search (level-stats/solve.mjs route, budget 200000): nodes and whether it finds the saved route.
// Hidden cells (17 §8 «Скрытые клетки», 2026-11-01), under `cells`: the small level of tools/rounds/test/cells.test.mjs
// (far cells behind a bridge, a deep cell, a start-front cell) and placed levels L5, L13 and L16 given hidden cells by a
// fixed rule (every colour cell whose index hashes to 0 mod 7); each with the same solution, timed and solver entries, 40
// random games (seedBase 1), the cells veiled after the start reveal, and the solution's cellReveal lines in order (the
// small level: its whole canonical log).
// Latch + acorn key (17 §8 «Засов и жёлудь-ключ», 2026-11-01), under `latches`: the small level of
// tools/rounds/test/latch.test.mjs in four forms (a hidden pod behind the latch that a clear opens, the key reached before
// the latch comes on top so a commit opens it, a latch open at the start, a pair whose partner stands behind the latch)
// and placed levels L14, L16 (two latches, a bridge), L17 (hidden pods) and L28 (links) given latches by a fixed rule (in
// the longest column(s) at depth 2 or 3, each key an empty cell the start board does not reach, chosen by a hash); each
// with the route the patient solver finds (the saved routes may tap a held pod), the same solution, timed and solver
// entries, 40 random games (seedBase 1), the latches closed after create, and the solution's latchOpen lines with the
// line before each (the small levels: the whole canonical log).
// Water channel (17 §8 «Drop Водный канал», 2026-11-05), under `channels`: the small levels of
// tools/rounds/test/channel-shutters.test.mjs (the channel level with each exit, the level that needs exit 0, the channel
// level with a shutter too) with their routes, and placed levels L14, L17 and L29 given a channel by a fixed rule (the
// spring the first hole the start board does not reach, the exits the last and the middle hole, each route the shortest
// orthogonal path over the grid, the ride 60 ms a step, at least 400 ms) with the route the patient solver finds.
// Wooden shutters (17 §8 «Twig Деревянные створки», 2026-11-05), under `shutters`: the small shutter level with two routes
// and placed levels L5, L13 and L28 given a shutter by a fixed rule (the 3×2 rectangle of colour cells nearest the board's
// middle, counting the material with the most cells outside it, a quarter of them) with the solver's route. Each case has
// the same solution, timed, random (40 games) and solver entries as the latch cases, and the solution's channel and
// shutter lines with the line before each (the small levels: the whole canonical log).
// Twig's repair of the fifth place (17 §8 «Twig Ремонт пятого места», 2026-12-13), under `repairs`: the small level of
// tools/rounds/test/repair.test.mjs (four places at the start; the count reached with all four full, on A, on D) with
// hand routes, and placed levels L5, L13 and L28 given a repair by a fixed rule (the material with the most cells, a
// sixth of them rounded down to a multiple of 5, at least 5; the level then has no capacity) with the solver's route.
// Each case has the same entries as the shutter cases; its marks are the repair lines with the line before each.
// Bloom's closed bud (17 §8 «Bloom Закрытый бутон», 2026-12-24), under `buds`: the hand-made levels of
// tools/rounds/perf/toys.mjs budCases (one bud with two counts, two buds in parallel and with equal counts, a jam while the
// bud is closed, a shutter, a bud and the repair reached by one clear) with their routes and whole logs, and placed levels
// L5, L13 and L28 given a bud by a fixed rule (the 3×2 rectangle of colour cells nearest the board's middle, counting a
// quarter of the colour cells outside it) with the solver's route. Each case has the same entries as the shutter cases;
// its marks are the channel, shutter, bud and repair lines with the line before each.
// Drop's well (17 §8 «Drop Колодец», 2026-12-27), under `wells`: the hand-made levels of tools/rounds/perf/toys.mjs wellCases
// (one well with two counts, one of a material with no cell, two wells of one material, a jam, a delivery that ends the
// counters of a shutter, a bud and the repair, a key only the well's area leads to) with their routes and whole logs, and
// placed levels L5, L13 and L28 given a well by a fixed rule (the empty rectangle nearest the board's middle, 3×2 or else
// smaller; the material with the most cells, a sixth of them, added in fives to its smallest pods) with the solver's route.
// The same entries; its marks are the lines of a full well (wellOpen) and of the other objects with the line before each.
// Bloom's seed (17 §8 «Bloom Семечко», 2026-12-28), under `seeds`: the hand-made levels of tools/rounds/perf/toys.mjs seedCases
// (one seed planted in either column, two that ripen at one moment, a capsule before a closed and an open latch, before a
// linked pair, a jam in one of the columns, a clear that also opens a shutter, a bud and the fifth place, a parent whose work
// is a well's) with their routes and whole logs, and placed levels L5, L13 and L28 given a seed by a fixed rule (the first
// column's shown single top pod carries the deepest shown single pod that leaves a level the solver wins, for the two longest
// columns) with the solver's route. The same entries; its marks are the seedRipe and plant lines too, with the line before each.
// Times are the reference's milliseconds × 1000, rounded (all of them are whole milliseconds here).
'use strict';
const fs = require('fs'), path = require('path'), crypto = require('crypto');
const repo = path.resolve(__dirname, '../../../../..');
const R = require(path.join(repo, 'tools/rounds/engine/rules.cjs'));
const { Timeline } = require(path.join(repo, 'tools/rounds/engine/timeline.cjs'));
const idle = require(path.join(repo, 'tools/rounds/engine/idle-rules.cjs'));
const first = Number(process.argv[2] || 1), last = Number(process.argv[3] || 20);

const us = ms => Math.round(ms * 1000);
const sha = s => 'sha256:' + crypto.createHash('sha256').update(s, 'utf8').digest('hex');
const fingerprint = f => crypto.createHash('sha256').update(fs.readFileSync(path.join(repo, 'tools/rounds/engine', f))).digest('hex');
const rng = seed => { let s = seed >>> 0 || 1; return () => { s ^= s << 13; s ^= s >>> 17; s ^= s << 5; return (s >>> 0) / 4294967296; }; };

// The canonical log (contract conformance-fixture.md): commit results, then the timeline's events; no assign.
class Log {
  constructor() { this.lines = []; this.all = []; this.cellOf = new Map(); }
  commit(t, events) {
    const at = us(t.now);
    for (const e of events) {
      if (e.type === 'commit') this.lines.push(`${at} commit pod=${e.pod} slot=${e.slot}`);
      else if (e.type === 'reveal') this.lines.push(`${at} reveal pod=${e.pod} mode=${e.mode}`);
      else if (e.type === 'bridge') this.lines.push(`${at} bridge cell=${e.cell}`);
      else if (e.type === 'cellReveal') this.lines.push(`${us(e.at)} cellReveal cell=${e.cell}`);
      else if (e.type === 'latchOpen') this.lines.push(`${e.at != null ? us(e.at) : at} latchOpen latch=${e.latch}`);
      else if (e.type === 'channelOpen') this.lines.push(`${at} channelOpen exit=${e.exit}`);
      else if (e.type === 'channelReady') this.lines.push(`${e.at != null ? us(e.at) : at} channelReady`);
      else if (e.type === 'plant') this.lines.push(`${at} plant seed=${e.seed} pod=${e.pod} column=${e.column}`);
      else throw Error('unknown commit event ' + e.type);
    }
    this.timeline(t);
  }
  timeline(t) {
    for (const e of t.lastEvents) {
      const at = us(e.at);
      if (e.type === 'assign') continue;
      if (e.type === 'depart') { const p = e.plan; this.cellOf.set(p[0], p[2]); this.lines.push(`${at} depart id=${p[0]} pod=${p[1]} cell=${p[2]} arrive=${us(p[5])} clear=${us(p[6])} done=${us(p[7])} route=${p[8]}`); }
      else if (e.type === 'arrive') this.lines.push(`${at} arrive id=${e.id}`);
      else if (e.type === 'clear') this.lines.push(`${at} clear id=${e.id} cell=${this.cellOf.get(e.id)}`);
      else if (e.type === 'return') this.lines.push(`${at} return id=${e.id}`);
      else if (e.type === 'complete') this.lines.push(`${at} complete pod=${e.pod}`);
      else if (e.type === 'cellReveal') this.lines.push(`${at} cellReveal cell=${e.cell}`);
      // latch + key: a clear opened a latch; the pods it exposes reveal by the depth rule at that clear's time
      else if (e.type === 'latchOpen') this.lines.push(`${at} latchOpen latch=${e.latch}`);
      else if (e.type === 'reveal') this.lines.push(`${at} reveal pod=${e.pod} mode=${e.mode}`);
      // water channel and shutters (17 §8, 2026-11-05)
      else if (e.type === 'channelReady') this.lines.push(`${at} channelReady`);
      else if (e.type === 'shutterOpen') this.lines.push(`${at} shutterOpen shutter=${e.shutter}`);
      // Bloom's closed bud (17 §8, 2026-12-24)
      else if (e.type === 'budOpen') this.lines.push(`${at} budOpen bud=${e.bud}`);
      // Twig's repair (17 §8, 2026-12-13)
      else if (e.type === 'repair') this.lines.push(`${at} repair slot=${e.slot}`);
      // Drop's well (17 §8, 2026-12-27)
      else if (e.type === 'wellFill') this.lines.push(`${at} wellFill well=${e.well} left=${e.left}`);
      else if (e.type === 'wellOpen') this.lines.push(`${at} wellOpen well=${e.well}`);
      // Bloom's seed (17 §8, 2026-12-28)
      else if (e.type === 'seedRipe') this.lines.push(`${at} seedRipe seed=${e.seed}`);
      else throw Error('unknown event ' + e.type);
    }
  }
  take() { const s = this.lines.map(l => l + '\n').join(''); this.all.push(...this.lines); this.lines = []; return s; }
}
// The extended signature: signature(state)|now|steps (at:type:id-or-pod).
const signature = t => R.signature(t.state) + '|' + us(t.now) + '|' + t.steps.map(e => `${us(e.at)}:${e.type}:${e.id ?? e.pod}`).join(',');
const command = (a, atUs) => a.type === 'tap' ? { type: 'tap', pod: a.pod, atUs } : a.type === 'channel' ? { type: 'channel', exit: a.exit, atUs }
  : a.type === 'plant' ? { type: 'plant', seed: a.seed, column: a.column, atUs } : { type: 'bridge', choice: a.choice, atUs };

function solution(level, route) {
  const t = new Timeline(R.create(level, level.capacity || 5)), log = new Log(), windows = [];
  const settle = () => { while (t.pending) { t.advance(Math.max(0, t.steps[0].at - t.now)); log.timeline(t); } };
  for (let k = 0; k < route.length; k++) {
    settle();
    if (k > 0) windows[k - 1].events = sha(log.take());
    const at = us(t.now), r = t.commit(route[k]);
    if (!r.accepted) throw Error('refused ' + JSON.stringify(route[k]) + ' ' + r.reason);
    log.commit(t, r.events);
    windows.push({ command: command(route[k], at), signature: sha(signature(t)) });
  }
  settle();
  windows[windows.length - 1].events = sha(log.take());
  return { windows, outcome: t.state.status, endUs: us(t.now), finalSignature: sha(signature(t)), lines: log.all };
}

function timed(level, route) {
  // whole microseconds, fed to the reference as fractional milliseconds (research R2)
  const delaysUs = route.map((_, k) => ((k * 7919) % 2900) * 1000 + 123 + (k % 7) * 37);
  const t = new Timeline(R.create(level, level.capacity || 5)), log = new Log(); let idleMs = 0;
  const clock = () => t.now + idleMs, nextAt = () => t.steps[0].at + idleMs;
  const advanceTo = target => {
    while (t.pending && t.steps[0].at + idleMs <= target + 1e-7) { t.advance(Math.max(0, t.steps[0].at - t.now)); log.timeline(t); }
    if (target > clock()) { if (t.pending) { t.advance(target - clock()); log.timeline(t); } else idleMs += target - clock(); }
  };
  let refused = 0, atUs = 0; const windows = [];
  for (let k = 0; k < route.length; k++) {
    atUs += delaysUs[k];
    const at = atUs / 1000;
    if (at > clock()) advanceTo(at);
    let g = 0; while (t.check(route[k]) && t.pending && g++ < 2000) advanceTo(Math.min(nextAt(), clock() + 100));
    windows.push(sha(log.take()));
    const r = t.commit(route[k]); if (!r.accepted) { refused++; continue; } log.commit(t, r.events);
  }
  while (t.pending) advanceTo(nextAt());
  windows.push(sha(log.take()));
  return { delaysUs, outcome: t.state.status, endUs: us(clock()), idleUs: us(idleMs), refused, finalSignature: sha(signature(t)), windows };
}

const isStateEvent = e => e.type !== 'return' && e.type !== 'arrive';
function randomGame(level, seed) {
  const t = new Timeline(R.create(level, level.capacity || 5)), r = rng(seed); let guard = 0, won = false;
  const settleNow = () => { while (t.pending && t.steps[0].at <= t.now + 1e-7) t.advance(0); };
  const waitEvent = () => { while (t.pending) { const e = t.steps[0]; t.advance(Math.max(0, e.at - t.now)); if (isStateEvent(e)) break; } settleNow(); };
  while (guard++ < 200000) {
    settleNow(); if (t.state.status === 'Won') { won = true; break; }
    const moves = R.legal(t.state).filter(a => !t.check(a)), canWait = t.pending && t.steps.some(isStateEvent);
    if (!moves.length) { if (t.pending) { waitEvent(); continue; } break; }
    const k = Math.floor(r() * (moves.length + (canWait ? 1 : 0)));
    if (k === moves.length) { waitEvent(); continue; }
    t.commit(moves[k]);
  }
  return [seed, won ? 1 : 0, us(t.now), sha(signature(t)).slice(7, 23), t.state.status[0]];
}

function solverRoute(level, budget) {
  const memo = new Map(); let n = 0;
  const go = s => {
    if (s.status === 'Won') return []; if (s.status !== 'Playing') return null;
    const k = idle.signature(s); if (memo.has(k)) return memo.get(k); if (++n > budget) throw 0;
    for (const a of idle.legal(s)) { const r = go(idle.step(s, a).state); if (r) { const o = [a, ...r]; memo.set(k, o); return o; } }
    memo.set(k, null); return null;
  };
  try { const r = go(idle.create(level, level.capacity || 5)); return { win: !!r, route: r, nodes: n }; }
  catch (e) { if (e !== 0) throw e; return { win: null, route: null, nodes: n }; }
}

const definitionOf = d => ({ w: d.w, h: d.h, rowsBottomFirst: d.rowsBottomFirst, entries: d.entries, ...(d.repair ? { repair: { material: d.repair.material, count: d.repair.count } } : { capacity: d.capacity }), pods: d.pods, tray: d.tray,
  ...(d.hero ? { hero: d.hero } : {}), ...(d.hiddenCells ? { hiddenCells: d.hiddenCells } : {}),
  ...(d.latches ? { latches: d.latches.map(l => ({ column: l.column, depth: l.depth, key: l.key })) } : {}),
  ...(d.channel ? { channel: { spring: d.channel.spring, exits: d.channel.exits.map(e => ({ cell: e.cell, route: e.route.slice(), rideUs: e.rideUs })) } } : {}),
  ...(d.shutters ? { shutters: d.shutters.map(x => ({ cells: x.cells.slice(), material: x.material, count: x.count })) } : {}),
  ...(d.buds ? { buds: d.buds.map(x => ({ cells: x.cells.slice(), count: x.count })) } : {}),
  ...(d.wells ? { wells: d.wells.map(x => ({ cells: x.cells.slice(), material: x.material, count: x.count })) } : {}),
  ...(d.seeds ? { seeds: d.seeds.map(x => ({ parent: x.parent, child: x.child, columns: x.columns.slice() })) } : {}) });
// hidden cells by a fixed rule: every colour cell whose index hashes to 0 mod 7
const pickCells = d => { const grid = d.rowsBottomFirst.join(''), out = [];
  for (let i = 0; i < grid.length; i++) if (R.CHANNELS.includes(grid[i]) && (Math.imul(i, 40503) >>> 0) % 7 === 0) out.push(i);
  return out; };
async function cellCases() {
  const L = await import(path.join(repo, 'tools/rounds/lib.mjs'));
  const pic = { id: 'T', title: 'test', rows: ['AAAAAAA', 'AAAAAAA', '##b####', 'GGGGGGG', 'GGGGGGG', 'GGGGGGG'], w: 7, h: 6 };
  const board = L.boardOf(pic), idx = (x, y) => (board.h - 1 - (y + 2)) * board.w + x + 2;
  const cases = [{ name: 'small', definition: { w: board.w, h: board.h, rowsBottomFirst: board.rowsBottomFirst, entries: board.entries, capacity: 5,
    pods: [{ color: 'G', count: 21 }, { color: 'A', count: 14 }], tray: [[0], [1]], hero: board.hero,
    hiddenCells: [idx(2, 1), idx(3, 1), idx(2, 0), idx(3, 4), idx(0, 3)].sort((a, b) => a - b) },
    route: [{ type: 'tap', pod: 0 }, { type: 'bridge', choice: 0 }, { type: 'tap', pod: 1 }], full: true }];
  for (const n of [5, 13, 16]) {
    const Lv = JSON.parse(fs.readFileSync(path.join(repo, `content/rounds/levels/L${String(n).padStart(4, '0')}.json`), 'utf8'));
    const d = { ...Lv.definition }; delete d.hiddenCells; d.hiddenCells = pickCells(d);
    cases.push({ name: `L${String(n).padStart(4, '0')}+cells`, definition: definitionOf(d), route: Lv.solution.route, full: false });
  }
  return cases.map(c => {
    const d = c.definition, errors = R.validate({ id: 1, ...d });
    if (errors.length) throw Error(c.name + ': ' + errors.join(', '));
    const s0 = R.create(d, d.capacity || 5), sol = solution(d, c.route), games = [];
    for (let i = 0; i < 40; i++) games.push(randomGame(d, 1 * 7919 + i * 104729 + 1));
    const sv = solverRoute(d, 200000);
    return { name: c.name, definition: d, route: c.route,
      veiledAtStart: Array.from(s0.veiled).flatMap((v, i) => v ? [i] : []),
      reveals: sol.lines.filter(l => / cellReveal /.test(l)), ...(c.full ? { lines: sol.lines } : {}),
      solution: { windows: sol.windows, outcome: sol.outcome, endUs: sol.endUs, finalSignature: sol.finalSignature },
      timed: timed(d, c.route), random: { seedBase: 1, runs: games.length, wins: games.reduce((a, g) => a + g[1], 0), games },
      solver: { win: sv.win, nodes: sv.nodes, sameAsSaved: !!sv.route && JSON.stringify(sv.route) === JSON.stringify(c.route) } };
  });
}

// latches by a fixed rule: in the longest columns (ties: the lower index), the first at depth 2, a second at depth 3;
// each key an empty non-entry cell the start board does not reach, the hole picked by a hash of the level number
function pickLatches(d, n, count) {
  const s = R.create(d, d.capacity || 5), dist = R.reach(s).distance, grid = d.rowsBottomFirst.join(''), entries = d.entries || [Math.floor(d.w / 2)];
  const holes = []; for (let i = 0; i < grid.length; i++) if (grid[i] === '.' && !(dist[i] > 0) && !entries.includes(i)) holes.push(i);
  const columns = d.tray.map((c, i) => i).sort((a, b) => d.tray[b].length - d.tray[a].length || a - b);
  const out = [];
  for (let k = 0; k < count; k++) out.push({ column: columns[k], depth: 2 + k, key: holes[(Math.imul(n * 7 + k * 13, 40503) >>> 0) % holes.length] });
  if (new Set(out.map(l => l.key)).size !== out.length) out[1].key = holes.find(h => h !== out[0].key);
  return out;
}
async function latchCases() {
  const L = await import(path.join(repo, 'tools/rounds/lib.mjs'));
  // the small level of tools/rounds/test/latch.test.mjs: G (20 cells) over A (14), one hole in the G area at picture (1, 1)
  const toy = ({ pods = [{ color: 'A', count: 7 }, { color: 'A', count: 7 }, { color: 'G', count: 10 }, { color: 'G', count: 10 }], tray = [[0], [1], [2, 3]], latches } = {}) => {
    const b = L.boardOf({ id: 'T', title: 't', rows: ['GGGGGGG', 'G.GGGGG', 'GGGGGGG', 'AAAAAAA', 'AAAAAAA'], w: 7, h: 5 }), at = (x, y) => (b.h - 1 - (y + 2)) * b.w + x + 2;
    return { w: b.w, h: b.h, rowsBottomFirst: b.rowsBottomFirst, entries: b.entries, capacity: 5, pods, tray, latches: latches ? latches(at, b) : [{ column: 2, depth: 1, key: at(1, 1) }] };
  };
  const cases = [
    { name: 'small', definition: toy({ pods: [{ color: 'A', count: 7 }, { color: 'A', count: 7 }, { color: 'G', count: 10 }, { color: 'G', count: 10, mystery: 'depth' }] }), full: true },
    { name: 'small-commit', definition: toy({ tray: [[0], [2], [1, 3]] }), full: true },
    { name: 'small-start', definition: toy({ latches: (at, b) => [{ column: 2, depth: 0, key: b.w + 1 }] }), full: true },
    { name: 'small-pair', definition: toy({ pods: [{ color: 'A', count: 7 }, { color: 'A', count: 7, group: 'P' }, { color: 'G', count: 10 }, { color: 'G', count: 10, group: 'P' }], tray: [[0, 1], [2, 3]],
      latches: at => [{ column: 1, depth: 1, key: at(1, 1) }] }), full: true },
  ];
  for (const [n, count] of [[14, 1], [16, 2], [17, 1], [28, 1]]) {
    const Lv = JSON.parse(fs.readFileSync(path.join(repo, `content/rounds/levels/L${String(n).padStart(4, '0')}.json`), 'utf8'));
    const d = { ...Lv.definition }; d.latches = pickLatches(d, n, count);
    cases.push({ name: `L${String(n).padStart(4, '0')}+latch`, definition: definitionOf(d), full: false });
  }
  return cases.map(c => {
    const d = c.definition, errors = R.validate({ id: 1, ...d });
    if (errors.length) throw Error(c.name + ': ' + errors.join(', '));
    const sv = solverRoute(d, 200000);
    if (!sv.win) throw Error(c.name + ': the patient solver finds no route (' + sv.win + ', ' + sv.nodes + ' nodes)');
    const route = sv.route, s0 = R.create(d, d.capacity || 5), sol = solution(d, route), games = [];
    for (let i = 0; i < 40; i++) games.push(randomGame(d, 1 * 7919 + i * 104729 + 1));
    const opens = []; sol.lines.forEach((l, i) => { if (/ latchOpen /.test(l)) opens.push(sol.lines[i - 1] || '', l); });
    return { name: c.name, definition: d, route,
      latchedAtStart: Array.from(s0.latched).flatMap((v, i) => v ? [i] : []),
      opens, ...(c.full ? { lines: sol.lines } : {}),
      solution: { windows: sol.windows, outcome: sol.outcome, endUs: sol.endUs, finalSignature: sol.finalSignature },
      timed: timed(d, route), random: { seedBase: 1, runs: games.length, wins: games.reduce((a, g) => a + g[1], 0), games },
      solver: { win: sv.win, nodes: sv.nodes, sameAsSaved: true } };
  });
}

// the small levels of tools/rounds/test/channel-shutters.test.mjs (the same definitions)
async function smallObjects() {
  const L = await import(path.join(repo, 'tools/rounds/lib.mjs'));
  const board = rows => { const b = L.boardOf({ id: 'T', title: 't', rows }); return { b, at: (x, y) => (b.h - 1 - (y + 2)) * b.w + x + 2 }; };
  const base = b => ({ w: b.w, h: b.h, rowsBottomFirst: b.rowsBottomFirst, entries: b.entries, capacity: 5 });
  const c = board(['GGGGGRRRR', 'G.GGGRR.R', 'GGGGGRRRR', 'BBBBBBBBB', 'BBBB.BBBB', 'BBBBBBBBB']), cr = pts => pts.map(([x, y]) => c.at(x, y));
  const channel = { ...base(c.b), pods: [{ color: 'B', count: 26 }, { color: 'G', count: 14 }, { color: 'R', count: 11 }], tray: [[0], [1], [2]],
    channel: { spring: c.at(4, 4), exits: [{ cell: c.at(1, 1), route: cr([[4, 4], [4, 3], [4, 2], [3, 2], [2, 2], [1, 2], [1, 1]]), rideUs: 600000 }, { cell: c.at(7, 1), route: cr([[4, 4], [5, 4], [6, 4], [7, 4], [7, 3], [7, 2], [7, 1]]), rideUs: 800000 }] } };
  const gCells = []; for (let y = 0; y <= 2; y++) for (let x = 2; x <= 4; x++) gCells.push(c.at(x, y));
  const both = { ...channel, shutters: [{ cells: gCells.sort((p, q) => p - q), material: 'B', count: 10 }] };
  const n = board(['#######', '#GGGG.#', '#GGGGG#', '#######', 'BBB.BBB', 'BBBBBB.']), nr = pts => pts.map(([x, y]) => n.at(x, y));
  const need = { ...base(n.b), pods: [{ color: 'B', count: 12 }, { color: 'G', count: 9 }], tray: [[0], [1]],
    channel: { spring: n.at(3, 4), exits: [{ cell: n.at(5, 1), route: nr([[3, 4], [3, 3], [3, 2], [4, 2], [5, 2], [5, 1]]), rideUs: 500000 }, { cell: n.at(6, 5), route: nr([[3, 4], [4, 4], [5, 4], [6, 4], [6, 5]]), rideUs: 400000 }] } };
  const sh = board(['AAAAAAA', 'AGGGGGA', 'AGGGGGA', 'AAAAAAA', 'BBBBBBB']), cells = [];
  for (let y = 1; y <= 2; y++) for (let x = 1; x <= 5; x++) cells.push(sh.at(x, y));
  const shut = { ...base(sh.b), pods: [{ color: 'A', count: 18 }, { color: 'B', count: 7 }, { color: 'G', count: 10 }], tray: [[0], [1], [2]], shutters: [{ cells: cells.sort((p, q) => p - q), material: 'B', count: 5 }] };
  return { channel, both, need, shut };
}
// a channel by a fixed rule: the spring the first hole the start board does not reach, the exits the last and the middle
// hole; each route the shortest orthogonal path over the grid (neighbour order below, left, right, above); 60 ms a step
function pickChannel(d) {
  const s = R.create(d, d.capacity || 5), dist = R.reach(s).distance, grid = d.rowsBottomFirst.join(''), entries = d.entries || [Math.floor(d.w / 2)];
  const holes = []; for (let i = 0; i < grid.length; i++) if (grid[i] === '.' && !(dist[i] > 0) && !entries.includes(i)) holes.push(i);
  const path = (a, b) => { const prev = new Int32Array(grid.length).fill(-2); prev[a] = -1; const q = [a];
    for (let h = 0; h < q.length; h++) { const i = q[h], x = i % d.w; for (const j of [i - d.w, x > 0 ? i - 1 : -1, x < d.w - 1 ? i + 1 : -1, i + d.w]) if (j >= 0 && j < grid.length && prev[j] === -2) { prev[j] = i; q.push(j); } }
    const out = []; for (let i = b; i >= 0; i = prev[i]) out.push(i); return out.reverse(); };
  const exit = cell => { const route = path(holes[0], cell); return { cell, route, rideUs: Math.max(400, 60 * (route.length - 1)) * 1000 }; };
  return { spring: holes[0], exits: [exit(holes[holes.length - 1]), exit(holes[Math.floor(holes.length / 2)])] };
}
// a shutter by a fixed rule: the 3×2 rectangle of colour cells (no entry, no hidden cell) nearest the board's middle,
// counting the material with the most cells outside it, a quarter of them
function pickShutter(d) {
  const grid = d.rowsBottomFirst.join(''), entries = d.entries || [Math.floor(d.w / 2)], hidden = new Set(d.hiddenCells || []);
  const ok = i => R.CHANNELS.includes(grid[i]) && !entries.includes(i) && !hidden.has(i), spots = [];
  for (let y = 0; y + 1 < d.h; y++) for (let x = 0; x + 2 < d.w; x++) spots.push([Math.abs(x + 1 - d.w / 2) + Math.abs(y + 0.5 - d.h / 2), y * d.w + x]);
  spots.sort((a, b) => a[0] - b[0] || a[1] - b[1]);
  for (const [, at] of spots) { const cells = [at, at + 1, at + 2, at + d.w, at + d.w + 1, at + d.w + 2]; if (!cells.every(ok)) continue;
    const outside = {}; for (let i = 0; i < grid.length; i++) if (R.CHANNELS.includes(grid[i]) && !cells.includes(i)) outside[grid[i]] = (outside[grid[i]] || 0) + 1;
    const material = Object.keys(outside).sort((a, b) => outside[b] - outside[a] || (a < b ? -1 : 1))[0];
    return [{ cells, material, count: Math.max(1, Math.floor(outside[material] / 4)) }]; }
  throw Error('no rectangle');
}
function objectCase(name, d, route, full) {
  const errors = R.validate({ id: 1, ...d });
  if (errors.length) throw Error(name + ': ' + errors.join(', '));
  const sv = solverRoute(d, 200000);
  if (!route && !sv.win) throw Error(name + ': the patient solver finds no route (' + sv.win + ', ' + sv.nodes + ' nodes)');
  route = route || sv.route;
  const sol = solution(d, route), games = [];
  for (let i = 0; i < 40; i++) games.push(randomGame(d, 1 * 7919 + i * 104729 + 1));
  const marks = []; sol.lines.forEach((l, i) => { if (/ (channelReady|channelOpen|shutterOpen|budOpen|repair|wellOpen|seedRipe|plant)( |$)/.test(l)) marks.push(sol.lines[i - 1] || '', l); });
  return { name, definition: d, route, marks, ...(full ? { lines: sol.lines } : {}),
    solution: { windows: sol.windows, outcome: sol.outcome, endUs: sol.endUs, finalSignature: sol.finalSignature },
    timed: timed(d, route), random: { seedBase: 1, runs: games.length, wins: games.reduce((a, g) => a + g[1], 0), games },
    solver: { win: sv.win, nodes: sv.nodes, sameAsSaved: !!sv.route && JSON.stringify(sv.route) === JSON.stringify(route) } };
}
// the solver's route with the channel choice put in as soon as it is legal (exit `prefer`, else the other); the plain
// solver route when neither wins
function chooseEarly(d, prefer) {
  const sv = solverRoute(d, 200000); if (!sv.win) throw Error('no route');
  for (const exit of [prefer, 1 - prefer]) {
    let s = idle.create(d, d.capacity || 5); const route = []; let put = false;
    for (const a of sv.route) {
      if (!put && idle.legal(s).some(x => x.type === 'channel')) { s = idle.step(s, { type: 'channel', exit }).state; route.push({ type: 'channel', exit }); put = true; }
      if (a.type === 'channel') continue;
      const r = idle.step(s, a); if (!r.accepted) break; s = r.state; route.push(a);
    }
    if (put && s.status === 'Won') return route;
  }
  return sv.route;
}
const placedDefinition = n => ({ ...JSON.parse(fs.readFileSync(path.join(repo, `content/rounds/levels/L${String(n).padStart(4, '0')}.json`), 'utf8')).definition });
async function channelCases() {
  const t = await smallObjects(), tap = pod => ({ type: 'tap', pod }), ch = exit => ({ type: 'channel', exit });
  const cases = [
    objectCase('small', t.channel, [tap(0), ch(0), tap(1), tap(2)], true),
    objectCase('small-exit1', t.channel, [tap(0), ch(1), tap(2), tap(1)], true),
    objectCase('need', t.need, null, true),
    objectCase('both', t.both, [tap(0), ch(0), tap(1), tap(2)], true),
  ];
  // (a fresh object: the engine prepares a level object once, so a channel added to one it has seen would be missed)
  for (const n of [14, 17, 47]) { const base = definitionOf(placedDefinition(n)), d = { ...base, channel: pickChannel(base) }; cases.push(objectCase(`L${String(n).padStart(4, '0')}+channel`, d, chooseEarly(d, n % 2), false)); }
  return cases;
}
async function shutterCases() {
  const t = await smallObjects(), tap = pod => ({ type: 'tap', pod });
  const cases = [objectCase('small', t.shut, [tap(0), tap(2), tap(1)], true), objectCase('small-early', t.shut, [tap(1), tap(2), tap(0)], true)];
  for (const n of [5, 13, 28]) { const base = definitionOf(placedDefinition(n)); cases.push(objectCase(`L${String(n).padStart(4, '0')}+shutter`, { ...base, shutters: pickShutter(base) }, null, false)); }
  return cases;
}
// a repair by a fixed rule: the material with the most cells, a sixth of them rounded down to a multiple of 5 (at least 5)
function pickRepair(d) {
  const grid = d.rowsBottomFirst.join(''), n = {};
  for (const c of grid) if (R.CHANNELS.includes(c)) n[c] = (n[c] || 0) + 1;
  const material = Object.keys(n).sort((a, b) => n[b] - n[a] || (a < b ? -1 : 1))[0];
  return { material, count: Math.max(5, Math.floor(n[material] / 6 / 5) * 5) };
}
async function repairCases() {
  const L = await import(path.join(repo, 'tools/rounds/lib.mjs')), tap = pod => ({ type: 'tap', pod });
  const b = L.boardOf({ id: 'T', title: 't', rows: ['#######', '#CCCCC#', '#CDDDC#', '#CCCCC#', 'AAAAAAA', 'AAAAAAA'] });
  const toy = (count, material) => ({ w: b.w, h: b.h, rowsBottomFirst: b.rowsBottomFirst, entries: b.entries, repair: { material, count },
    pods: [{ color: 'A', count: 14 }, { color: 'D', count: 2 }, { color: 'D', count: 1 }, { color: 'C', count: 6 }, { color: 'C', count: 6 }], tray: [[0], [1, 2], [3], [4]] });
  const cases = [
    objectCase('small', toy(10, 'A'), [tap(1), tap(2), tap(3), tap(0), tap(4)], true),
    objectCase('small-early', toy(5, 'A'), [tap(0), tap(3), tap(4), tap(1), tap(2)], true),
    objectCase('small-D', toy(3, 'D'), [tap(0), tap(3), tap(4), tap(1), tap(2)], true),
  ];
  for (const n of [5, 13, 28]) { const base = definitionOf(placedDefinition(n)); delete base.capacity; cases.push(objectCase(`L${String(n).padStart(4, '0')}+repair`, { ...base, repair: pickRepair(base) }, null, false)); }
  return cases;
}

// a bud by a fixed rule: the 3×2 rectangle of colour cells (no entry, no hidden cell, not under a shutter) nearest the
// board's middle, counting a quarter of the colour cells outside it (at least 1)
function pickBud(d) {
  const grid = d.rowsBottomFirst.join(''), entries = d.entries || [Math.floor(d.w / 2)], hidden = new Set(d.hiddenCells || []);
  const shut = new Set((d.shutters || []).flatMap(x => x.cells));
  const ok = i => R.CHANNELS.includes(grid[i]) && !entries.includes(i) && !hidden.has(i) && !shut.has(i), spots = [];
  for (let y = 0; y + 1 < d.h; y++) for (let x = 0; x + 2 < d.w; x++) spots.push([Math.abs(x + 1 - d.w / 2) + Math.abs(y + 0.5 - d.h / 2), y * d.w + x]);
  spots.sort((a, b) => a[0] - b[0] || a[1] - b[1]);
  for (const [, at] of spots) { const cells = [at, at + 1, at + 2, at + d.w, at + d.w + 1, at + d.w + 2]; if (!cells.every(ok)) continue;
    let outside = 0; for (let i = 0; i < grid.length; i++) if (R.CHANNELS.includes(grid[i]) && !cells.includes(i)) outside++;
    return [{ cells, count: Math.max(1, Math.floor(outside / 4)) }]; }
  throw Error('no rectangle');
}
async function budCases() {
  const T = await import(path.join(repo, 'tools/rounds/perf/toys.mjs'));
  const cases = T.budCases().map(c => objectCase(c.name, definitionOf(c.definition), c.route, true));
  for (const n of [5, 13, 28]) { const base = definitionOf(placedDefinition(n)); cases.push(objectCase(`L${String(n).padStart(4, '0')}+bud`, { ...base, buds: pickBud(base) }, null, false)); }
  return cases;
}
// a well by a fixed rule: the empty rectangle (3×2, else 2×2, 3×1, 2×1; no entry, no latch's key) nearest the board's middle,
// taking the material with the most cells, a sixth of them in fives (at least 5), each five added to its pod with the fewest units
// (as many as fit pods of at most 60)
function withWell(d) {
  const grid = d.rowsBottomFirst.join(''), busy = new Set([...(d.entries || [Math.floor(d.w / 2)]), ...(d.latches || []).map(l => l.key)]), n = {};
  for (const c of grid) if (R.CHANNELS.includes(c)) n[c] = (n[c] || 0) + 1;
  const material = Object.keys(n).sort((a, b) => n[b] - n[a] || (a < b ? -1 : 1))[0], most = Math.max(5, Math.floor(n[material] / 6 / 5) * 5);
  const pods = d.pods.map(p => ({ ...p }));
  let count = 0;
  for (; count < most; count += 5) {
    const least = pods.filter(p => p.color === material).reduce((a, p) => p.count < a.count ? p : a);
    if (least.count + 5 > 60) break; // the game's pods hold 1-60
    least.count += 5;
  }
  for (const [w, h] of [[3, 2], [2, 2], [3, 1], [2, 1]]) {
    const spots = [];
    for (let y = 0; y + h <= d.h; y++) for (let x = 0; x + w <= d.w; x++) spots.push([Math.abs(x + w / 2 - d.w / 2) + Math.abs(y + h / 2 - d.h / 2), y * d.w + x]);
    spots.sort((a, b) => a[0] - b[0] || a[1] - b[1]);
    for (const [, at] of spots) {
      const cells = []; for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) cells.push(at + y * d.w + x);
      if (!cells.every(i => grid[i] === '.' && !busy.has(i))) continue;
      const made = { ...d, pods, wells: [{ cells, material, count }] };
      if (!R.validate({ id: 1, ...made }).length) return made;
    }
  }
  throw Error('no rectangle');
}
async function wellCases() {
  const T = await import(path.join(repo, 'tools/rounds/perf/toys.mjs'));
  const cases = T.wellCases().map(c => objectCase(c.name, definitionOf(c.definition), c.route, true));
  for (const n of [5, 13, 28]) { const base = definitionOf(placedDefinition(n)); cases.push(objectCase(`L${String(n).padStart(4, '0')}+well`, withWell(base), null, false)); }
  return cases;
}
// a seed by a fixed rule: the parent the first column's top pod that is shown and single, the capsule the deepest shown single
// pod whose taking out leaves two pods in its column and a level the patient solver wins, for the two longest columns left
function withSeed(d) {
  const single = p => !d.pods[p].group && !d.pods[p].mystery, parent = d.tray.map(c => c[0]).find(single);
  const spots = d.tray.flatMap((c, i) => c.map((p, k) => ({ p, i, k }))).filter(s => s.k > 1 && single(s.p) && s.p !== parent).sort((a, b) => b.k - a.k || a.i - b.i);
  for (const { p } of spots) {
    const tray = d.tray.map(c => c.filter(q => q !== p));
    const columns = tray.map((c, i) => i).sort((a, b) => tray[b].length - tray[a].length || a - b).slice(0, 2).sort((a, b) => a - b);
    const made = { ...d, tray, seeds: [{ parent, child: p, columns }] };
    if (!R.validate({ id: 1, ...made }).length && solverRoute(made, 200000).win) return made;
  }
  throw Error('no capsule');
}
async function seedCases() {
  const T = await import(path.join(repo, 'tools/rounds/perf/toys.mjs'));
  const cases = T.seedCases().map(c => objectCase(c.name, definitionOf(c.definition), c.route, true));
  for (const n of [5, 13, 28]) { const base = definitionOf(placedDefinition(n)); cases.push(objectCase(`L${String(n).padStart(4, '0')}+seed`, withSeed(base), null, false)); }
  return cases;
}

const out = {
  format: 'bloomlings-round-reference-1',
  note: 'Generated by export-reference.cjs from the reference round engine; do not edit by hand.',
  engine: Object.fromEntries(['rules.cjs', 'timeline.cjs', 'palette.cjs', 'clock.cjs'].map(f => [f.replace('.cjs', ''), fingerprint(f)])),
  levels: [],
};
for (let n = first; n <= last; n++) {
  const file = `content/rounds/levels/L${String(n).padStart(4, '0')}.json`;
  const L = JSON.parse(fs.readFileSync(path.join(repo, file), 'utf8')), d = L.definition, t0 = Date.now();
  const definition = definitionOf(d);
  const games = []; let wins = 0;
  for (let i = 0; i < L.random.runs; i++) { const g = randomGame(d, L.random.seedBase * 7919 + i * 104729 + 1); wins += g[1]; games.push(g); }
  if (wins !== L.random.wins) throw Error(`${file}: the reference now wins ${wins}, the level records ${L.random.wins}`);
  const sv = solverRoute(d, 200000);
  out.levels.push({
    file, number: n, cls: L.cls, intro: L.intro, definition, route: L.solution.route,
    solution: (({ lines, ...rest }) => rest)(solution(d, L.solution.route)), timed: timed(d, L.solution.route),
    random: { seedBase: L.random.seedBase, runs: L.random.runs, wins, games },
    solver: { win: sv.win, nodes: sv.nodes, sameAsSaved: !!sv.route && JSON.stringify(sv.route) === JSON.stringify(L.solution.route) },
  });
  console.error(`${file}: random ${wins}/${L.random.runs}, solver ${sv.win} in ${sv.nodes} nodes, ${Date.now() - t0} ms`);
}
cellCases().then(async cases => {
  out.cells = cases;
  for (const c of cases) console.error(`${c.name}: ${c.veiledAtStart.length} veiled at the start, ${c.reveals.length} revealed, ${c.solution.outcome}, random ${c.random.wins}/${c.random.runs}`);
  out.latches = await latchCases();
  for (const c of out.latches) console.error(`${c.name}: ${c.latchedAtStart.length} closed at the start, ${c.opens.length / 2} opened, ${c.solution.outcome}, random ${c.random.wins}/${c.random.runs}, solver ${c.solver.nodes} nodes`);
  out.channels = await channelCases();
  out.shutters = await shutterCases();
  out.repairs = await repairCases();
  out.buds = await budCases();
  out.wells = await wellCases();
  out.seeds = await seedCases();
  for (const c of [...out.channels, ...out.shutters, ...out.repairs, ...out.buds, ...out.wells, ...out.seeds]) console.error(`${c.name}: ${c.marks.length / 2} channel/shutter lines, ${c.solution.outcome}, random ${c.random.wins}/${c.random.runs}, solver ${c.solver.win} ${c.solver.nodes} nodes`);
  fs.writeFileSync(path.join(__dirname, 'reference-rounds.json'), JSON.stringify(out) + '\n');
});
