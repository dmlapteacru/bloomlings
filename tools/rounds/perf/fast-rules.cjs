/* THE FAST TWIN of tools/rounds/engine/rules.cjs (tools/rounds/perf/README.md; the owner, 2026-11-02: generation is too
 * slow). The same rules, line for line, with faster code in the hot paths only: reach() (the BFS of every clear) collects
 * the targets from the reached cells and sorts them by one numeric key, the entry test is a byte mask, canTap tests a pod's
 * place in its column directly, signature() builds the board string from bytes. Every result is the reference's: the
 * reference stays the fingerprinted engine (conformance, export, the game), this file is used by measure.mjs only, and only
 * while the reference files still have the fingerprints in tools/rounds/perf/fast-engine.cjs (else measure.mjs falls back to
 * the reference). tools/rounds/perf/verify.mjs proves the identity. Never edit the rules here: change the reference, then
 * port the change and verify again.
 */
/* The round engine rules (tools/rounds/engine.mjs, product/17_LEVEL_GENERATION_RULES.md): grown from the pilot rules below, changed for 17 §1/§2/§8; a bridge anchor is any orthogonal neighbour of its site (§8, 2026-10-28); hidden cells and the latch with its acorn key (§8, 2026-11-01); the Drop water channel and the Twig wooden shutters (§8, 2026-11-05); Twig's repair of the fifth place (§8, 2026-12-13); Bloom's closed bud (§8, 2026-12-24); Drop's well (§8, 2026-12-27). */
/* Pilot v9 (v8 rules; v8D widened the depth-mystery domain in validate, v9 has 16 colours, 4 per hero). Grid helpers and v5 settled reference rules (not the live v6 engine). Native exact-colour work and atomic admission, with explicit test
 * adapters: 3/4/5 places, pair co-reservation, reveal on reaching the top, bridge.
 * No DOM, timing or runtime randomness. Presentation is in timeline.cjs.
 */
(function (root, factory) {
  const api = factory();
  module.exports = api;
})(typeof globalThis !== 'undefined' ? globalThis : this, function () {
  'use strict';
  const CHANNELS = 'GPBACDVYOLMRKNSETUFHXWZJ';
  const OPEN = -1, WALL = -2, CAPACITY = 5;
  // view() shows a hidden cell not revealed yet as HIDDEN (17 §8 «Скрытые клетки»); never a board value of the rules
  const HIDDEN = -3;
  const prepared = new WeakMap(), boards = new Map();

  function prepare(level) {
    if (prepared.has(level)) return prepared.get(level);
    const n = level.w * level.h;
    // fast twin: the board's parts (neighbours, board, entry mask, the start reach) are kept per board (size, rows,
    // entries), shared by every level object on it (the candidates of one picture, the games of one test); never changed
    const entries0 = level.entries || [Math.floor(level.w / 2)], rows = level.rowsBottomFirst.join(''), bkey = level.w + 'x' + level.h + '|' + rows + '|' + entries0.join(',');
    let shared = boards.get(bkey);
    if (shared) { boards.delete(bkey); boards.set(bkey, shared); }
    else {
    const neighbours = new Int16Array(n * 4).fill(-1);
    for (let i = 0; i < n; i++) {
      const x = i % level.w, y = Math.floor(i / level.w), at = i * 4;
      neighbours[at] = y > 0 ? i - level.w : -1;
      neighbours[at + 1] = x > 0 ? i - 1 : -1;
      neighbours[at + 2] = x + 1 < level.w ? i + 1 : -1;
      neighbours[at + 3] = y + 1 < level.h ? i + level.w : -1;
    }
    const board = Int8Array.from(rows, c => c === '.' ? OPEN : c === '#' ? WALL : CHANNELS.indexOf(c));
    const entryMask = new Uint8Array(n); for (const e of entries0) if (e >= 0 && e < n) entryMask[e] = 1;
    shared = { neighbours, board, entryMask, start: null };
    boards.set(bkey, shared); if (boards.size > 64) boards.delete(boards.keys().next().value);
    }
    const { neighbours, entryMask } = shared; let board = shared.board;
    const colours = Int8Array.from(level.pods, p => CHANNELS.indexOf(p.color));
    const entries = level.entries || [Math.floor(level.w / 2)];
    const entrySet = new Set(entries);
    const groups = level.pods.map((p,i) => p.group ? level.pods.map((other,j) => other.group===p.group?j:-1).filter(j=>j>=0) : [i]);
    // hidden cells (17 §8 «Скрытые клетки», the owner, 2026-11-01): level.hiddenCells lists cell indices (y*w+x, rows
    // bottom first); hidden is their mask, or null on a level without hidden cells
    let hidden = null;
    if (level.hiddenCells && level.hiddenCells.length) { hidden = new Uint8Array(n); for (const i of level.hiddenCells) hidden[i] = 1; }
    // latch + acorn key (17 §8 «Засов и жёлудь-ключ», the owner, 2026-11-01): level.latches lists {column, depth, key};
    // latchCols[c] are the indices of column c's latches by increasing depth; null on a level without latches
    let latches = null, latchCols = null;
    if (level.latches && level.latches.length) {
      latches = level.latches.map(l => ({ column: l.column, depth: l.depth, key: l.key }));
      latchCols = level.tray.map((_, c) => latches.map((l, i) => l.column === c ? i : -1).filter(i => i >= 0).sort((a, b) => latches[a].depth - latches[b].depth || a - b));
    }
    // water channel (17 §8 «Drop Водный канал», the owner, 2026-11-05): level.channel = {spring, exits: [{cell, route, rideUs}]};
    // null on a level without one
    let channel = null;
    if (level.channel) channel = { spring: level.channel.spring, exits: level.channel.exits.map(e => ({ cell: e.cell, route: e.route.slice(), rideUs: e.rideUs })) };
    // wooden shutters (17 §8 «Twig Деревянные створки», the owner, 2026-11-05): level.shutters = [{cells, material, count}];
    // shutCell[i] is the shutter over cell i or -1, shutStart[m] the cells of material m on the start board; null without
    let shutters = null, shutCell = null, shutStart = null;
    if (level.shutters && level.shutters.length) {
      shutters = level.shutters.map(s => ({ cells: s.cells.slice(), material: CHANNELS.indexOf(s.material), count: s.count }));
      shutCell = new Int16Array(n).fill(-1); shutters.forEach((s, i) => { for (const c of s.cells) if (c >= 0 && c < n) shutCell[c] = i; });
      shutStart = new Int32Array(CHANNELS.length); for (const c of board) if (c >= 0) shutStart[c]++;
    }
    // Twig's repair of the fifth place (17 §8 «Twig Ремонт пятого места», the owner, 2026-12-13): level.repair = {material,
    // count}; repairStart the cells of that material on the start board; null without
    let repair = null, repairStart = 0;
    if (level.repair) { repair = { material: CHANNELS.indexOf(level.repair.material), count: level.repair.count }; for (const c of board) if (c === repair.material) repairStart++; }
    // Bloom's closed bud (17 §8 «Bloom Закрытый бутон», the owner, 2026-12-24): level.buds = [{cells, count}]; budCell[i] is
    // the bud over cell i or -1, budStart the colour cells (of every material) on the start board; null without
    let buds = null, budCell = null, budStart = 0;
    if (level.buds && level.buds.length) {
      buds = level.buds.map(b => ({ cells: b.cells.slice(), count: b.count }));
      budCell = new Int16Array(n).fill(-1); buds.forEach((b, i) => { for (const c of b.cells) if (c >= 0 && c < n) budCell[c] = i; });
      for (const c of board) if (c >= 0) budStart++;
    }
    // Drop's well (17 §8 «Drop Колодец», the owner, 2026-12-27): level.wells = [{cells, material, count}] over empty '.' cells;
    // wellCell[i] is the well on cell i or -1. Its cells start as WALL on the board (no passage, no work) and open together
    // with its last delivery. Its deliveries are work like the cells': every start count includes them. null without
    let wells = null, wellCell = null;
    if (level.wells && level.wells.length) {
      board = board.slice();
      wells = level.wells.map(w => ({ cells: w.cells.slice(), material: CHANNELS.indexOf(w.material), count: w.count }));
      wellCell = new Int16Array(n).fill(-1); wells.forEach((w, i) => { for (const c of w.cells) if (c >= 0 && c < n) { wellCell[c] = i; board[c] = WALL; } });
      for (const w of wells) { if (shutStart) shutStart[w.material] += w.count; if (repair && repair.material === w.material) repairStart += w.count; if (buds) budStart += w.count; }
    }
    // fast twin: the entry test as a byte mask, every place of each pod in the tray ([column, index] pairs; one for a valid
    // tray), the board's byte codes for signature()
    const places = level.pods.map(() => []);
    level.tray.forEach((stack, c) => stack.forEach((p, k) => { if (Number.isInteger(p) && p >= 0 && p < places.length) places[p].push(c, k); }));
    // Bloom's seeds (17 §8 «Bloom Семечко», the owner, 2026-12-28), as in the reference
    let seeds = null;
    if (level.seeds && level.seeds.length) seeds = level.seeds.map(s => ({ parent: s.parent, child: s.child, columns: s.columns.slice() }));
    const result = { board, neighbours, colours, entries, entrySet, groups, hidden, latches, latchCols, channel, shutters, shutCell, shutStart, repair, repairStart, buds, budCell, budStart, wells, wellCell, seeds, entryMask, places, shared };
    prepared.set(level, result);
    return result;
  }

  // Drop's well (17 §8 «Drop Колодец», the owner, 2026-12-27: «чтобы персонажи … прыгали в него. Как будто исчезает там, то
  // есть наполняется»). A well takes `count` deliveries of one exact material, each one unit of a pod's quota. state.well[k]
  // is the number still shown on well k (null on a level without wells). While it is above 0 the well's area is closed; it is
  // one target, whatever its size, as soon as an open reachable cell stands beside it: in reach().targets it is the id
  // board.length + k, at the distance of its nearest cell, sorted with the cells by distance and then by id (so a cell
  // comes before a well at the same distance: the level's stable order of targets). Several walkers may be on their way to
  // it, never more than its number. The last delivery opens the whole area. Not a function of the board, so the signature
  // and a checkpoint keep it. wellAt(state, target): which well a target id is, or -1 for a cell.
  function wellAt(state,target) { return target >= state.board.length ? target - state.board.length : -1; }
  // the material a target works for: a cell's colour or its well's
  function targetColour(state,target) { const k = wellAt(state, target); return k < 0 ? state.board[target] : state.meta.wells[k].material; }
  function wellLeft(state,k) { return state.well ? state.well[k] : 0; }
  // whether any work is left: a colour cell or a delivery
  function workLeft(state) { return state.board.some(c => c >= 0) || !!(state.well && state.well.some(n => n > 0)); }
  // one delivery done: the number falls by one ({type:'wellFill', well, left}), and at zero the area opens
  // ({type:'wellOpen', well}); with `at` on the timeline. The counters (shutters, buds, the repair) follow, as after a clear
  function deliver(state,k,events,at) {
    const w = state.meta.wells[k], left = --state.well[k];
    if (left < 0) throw new Error('A well took more than its count.');
    if (events) events.push(at === undefined ? { type: 'wellFill', well: k, left } : { type: 'wellFill', at, well: k, left });
    if (left === 0) {
      for (const c of w.cells) state.board[c] = OPEN;
      if (events) events.push(at === undefined ? { type: 'wellOpen', well: k } : { type: 'wellOpen', at, well: k });
    }
    state._reach = null;
  }
  // the wells' areas put on the board from their numbers (a restored checkpoint), silently
  function syncWells(state) {
    if (!state.well) return;
    state.meta.wells.forEach((w, k) => { for (const c of w.cells) state.board[c] = state.well[k] > 0 ? WALL : OPEN; });
    state._reach = null;
  }

  // Bloom's seed (17 §8 «Bloom Семечко», the owner, 2026-12-28: «Берём росток и грядки, начинай правила в движке»). A parent
  // pod does its ordinary work and carries one capsule fixed in the level: its material, its quota and both columns it may
  // go to are known from the start. state.seed[k] is 0 while seed k grows, 1 once it is ripe (its choice is open or next),
  // 2 once planted; state.front[c] lists the planted capsules not launched yet that stand before column c, the top first
  // (both null on a level without seeds). A column's own queue and heads never change by a planting: heads[c] stays an
  // index into level.tray[c], and a latch keeps its depth.
  // A seed ripens at the clear that ends its parent's work: nothing of its quota left to send and nobody of it on the way
  // to a target (`out`, the timeline's walkers before their clears; the returns are not awaited). While a seed is ripe
  // nothing else may be done and the simulation stands still (timeline.cjs). Several ripe ones are planted one after
  // another in seed order. ripeSeed(state): the seed whose choice is open, or -1.
  function ripeSeed(state) { return state.seed ? state.seed.indexOf(1) : -1; }
  // after every clear, last of all its consequences: each growing seed whose parent's work is done ripens, in seed order,
  // each as {type:'seedRipe', seed} (with `at` when the caller gives the model time). Returns how many ripened.
  function ripen(state,out,events,at) {
    if (!state.seed) return 0;
    let ripe = 0;
    state.meta.seeds.forEach((s, k) => {
      if (state.seed[k] || state.remaining[s.parent] > 0 || (out && out[s.parent] > 0)) return;
      state.seed[k] = 1; ripe++;
      if (events) events.push(at === undefined ? { type: 'seedRipe', seed: k } : { type: 'seedRipe', at, seed: k });
    });
    return ripe;
  }
  // the open choice as actions: both columns, the left one first (empty while no seed is ripe)
  function plantChoices(state) {
    const k = ripeSeed(state);
    return k < 0 ? [] : state.meta.seeds[k].columns.map(column => ({ type: 'plant', seed: k, column }));
  }
  // the capsule goes before everything the column holds now, a closed latch and earlier capsules included
  function plant(state,k,column,events) {
    const pod = state.meta.seeds[k].child;
    state.front[column] = [pod, ...state.front[column]]; state.seed[k] = 2;
    if (events) events.push({ type: 'plant', seed: k, pod, column });
  }
  // the pod on top of column c as far as its own order goes (a planted capsule first), or undefined for an empty column;
  // a closed latch before it is topPods' matter
  function firstOf(state,c) { return state.front && state.front[c].length ? state.front[c][0] : state.level.tray[c][state.heads[c]]; }
  // a top pod leaves its column for its place
  function launch(state,pod) {
    const c = state.level.tray.findIndex((_, i) => firstOf(state, i) === pod);
    if (state.front && state.front[c].length) state.front[c] = state.front[c].slice(1); else state.heads[c]++;
  }
  // every pod not launched yet: the columns' rest, the planted capsules before it and the capsules still in their seeds
  function queued(state) {
    const pods = state.level.tray.flatMap((stack, c) => [...(state.front ? state.front[c] : []), ...stack.slice(state.heads[c])]);
    if (state.seed) state.meta.seeds.forEach((s, k) => { if (state.seed[k] < 2) pods.push(s.child); });
    return pods;
  }

  // Latch + acorn key (17 §8 «Засов и жёлудь-ключ», the owner, 2026-11-01). A latch is an element of its column's queue,
  // not a pod: no quota, no place. It stands after the first `depth` pods of its column and blocks every pod behind it
  // (they are not top, cannot be tapped, a partner behind it is not exposed, depth mysteries behind it stay hidden).
  // state.latched[i] = 1 while latch i is closed (state.latched is null on a level without latches; state.latchedLeft
  // counts the ones). A closed latch opens at the first moment it is its column's top (heads[column] === depth) and its
  // key cell (an empty '.' cell of the board) is reachable from an entry, reach().distance[key] > 0: the same open path
  // the targets use. Heads only grow and open cells never close, so latched is a function of heads and the board
  // (latched[i] = 0 exactly when heads > depth, or heads === depth and the key is reached): the signature leaves it out.
  // blockAt(state, c): the depth of column c's first closed latch (pods at that index and behind are latched), or Infinity
  function blockAt(state,c) {
    if (!state.latched) return Infinity;
    for (const i of state.meta.latchCols[c]) if (state.latched[i]) return state.meta.latches[i].depth;
    return Infinity;
  }
  // after every change that can make a latch open (a tap's commits; a round of clears, one clear on the timeline, a
  // bridge, each after its cell reveals): every closed latch now top with its key reached opens, in increasing latch
  // order, each as {type:'latchOpen', latch} (with `at` when the caller gives the model time). Opening changes no reach,
  // and a column's next latch stands at least one pod deeper, so one pass finds all. Returns how many opened.
  function openLatches(state,events,at) {
    if (!state.latched || !state.latchedLeft) return 0;
    const ls = state.meta.latches;let opened = 0, distance = null;
    for (let i = 0; i < ls.length; i++) {
      if (!state.latched[i] || state.heads[ls[i].column] !== ls[i].depth || (state.front && state.front[ls[i].column].length)) continue;
      distance = distance || reach(state).distance;
      if (distance[ls[i].key] > 0) {
        state.latched[i] = 0; state.latchedLeft--; opened++;
        if (events) events.push(at === undefined ? { type: 'latchOpen', latch: i } : { type: 'latchOpen', at, latch: i });
      }
    }
    return opened;
  }
  // latched recomputed from heads and the board (create, a restored checkpoint): a latch passed by its column's heads is
  // open, the rest closed, then the opening rule (silent: part of that state)
  function syncLatches(state) {
    const ls = state.meta.latches;
    if (!ls) { state.latched = null; state.latchedLeft = 0; return; }
    state.latched = Uint8Array.from(ls, l => state.heads[l.column] > l.depth ? 0 : 1);
    state.latchedLeft = state.latched.reduce((a, b) => a + b, 0);
    openLatches(state, null);
  }
  // the columns whose top is a closed latch (17 §8: with 3 columns at most one at a time, with 4 at most two)
  function blockedColumns(state) {
    if (!state.latched || !state.latchedLeft) return [];
    return state.level.tray.map((_, c) => c).filter(c => state.heads[c] === blockAt(state, c) && !(state.front && state.front[c].length));
  }

  // Wooden shutters (17 §8 «Twig Деревянные створки», the owner, 2026-11-05). A shutter lies over a rectangle of colour
  // cells and counts the work of one exact material actually done anywhere since the start (a clear, a burst of the game's
  // booster): while it is closed its cells are no targets (their work waits; they are colour cells, so never a passage
  // either). state.shut[i] = 1 while shutter i is closed (null on a level without shutters; state.shutLeft counts the
  // ones). Work done of material m = its start cells − its cells on the board now, so shut is a function of the board
  // (shut[i] = 0 exactly when that is at least count): the signature leaves it out. shutterLeft(state, i) is the count
  // still shown on it (0 once open).
  function materialLeft(state) { const left = new Int32Array(CHANNELS.length); for (const c of state.board) if (c >= 0) left[c]++; if (state.well) state.well.forEach((k, i) => { left[state.meta.wells[i].material] += k; }); return left; }
  function shutterLeft(state,i) {
    const s = state.meta.shutters[i]; if (!state.shut[i]) return 0;
    return Math.max(0, s.count - (state.meta.shutStart[s.material] - materialLeft(state)[s.material]));
  }
  // after every change of the board's colour cells (a round of clears, one clear on the timeline, a burst; first of all,
  // before the cell reveals): every closed shutter whose count is reached opens, in increasing shutter order, each as
  // {type:'shutterOpen', shutter} (with `at` when the caller gives the model time); its cells become targets (the reach is
  // dropped). Returns how many opened.
  function openShutters(state,events,at) {
    if (!state.shut || !state.shutLeft) return 0;
    const ss = state.meta.shutters; let opened = 0, left = null;
    for (let i = 0; i < ss.length; i++) {
      if (!state.shut[i]) continue;
      left = left || materialLeft(state);
      if (state.meta.shutStart[ss[i].material] - left[ss[i].material] >= ss[i].count) {
        state.shut[i] = 0; state.shutLeft--; opened++;
        if (events) events.push(at === undefined ? { type: 'shutterOpen', shutter: i } : { type: 'shutterOpen', at, shutter: i });
      }
    }
    if (opened) state._reach = null;
    return opened;
  }
  // shut recomputed from the board (create, a restored checkpoint), silently; drops the reach (targets depend on it)
  function syncShutters(state) {
    const ss = state.meta.shutters;
    if (!ss) { state.shut = null; state.shutLeft = 0; return; }
    const left = materialLeft(state);
    state.shut = Uint8Array.from(ss, s => state.meta.shutStart[s.material] - left[s.material] >= s.count ? 0 : 1);
    state.shutLeft = state.shut.reduce((a, b) => a + b, 0);
    state._reach = null;
  }
  // Bloom's closed bud (17 §8 «Bloom Закрытый бутон», the owner, 2026-12-24). A bud lies over a rectangle of colour cells,
  // exactly as a shutter, but has no material: it counts the work of ANY material actually done anywhere since the start
  // (a clear, a burst of the game's booster), every bud in parallel. While it is closed its cells are no targets (their
  // work waits; they are colour cells, so never a passage either). state.bud[i] = 1 while bud i is closed (null on a level
  // without buds; state.budLeft counts the ones). Work done = the colour cells on the start board − the colour cells on the
  // board now, so bud is a function of the board (bud[i] = 0 exactly when that is at least count): the signature leaves it
  // out. The opening clears nothing and spends no quota. budLeft(state, i) is the count still shown on it (0 once open).
  function workDone(state) { let left = 0; for (const c of state.board) if (c >= 0) left++; if (state.well) for (const k of state.well) left += k; return state.meta.budStart - left; }
  function budLeft(state,i) {
    if (!state.bud || !state.bud[i]) return 0;
    return Math.max(0, state.meta.buds[i].count - workDone(state));
  }
  // after every change of the board's colour cells, right after the shutters and before the repair (17 §8: completions,
  // counters, openings, the repair, then reach and reveals): every closed bud whose count is reached opens, in increasing
  // bud order, each as {type:'budOpen', bud} (with `at` when the caller gives the model time); its cells become targets
  // (the reach is dropped). Returns how many opened.
  function openBuds(state,events,at) {
    if (!state.bud || !state.budLeft) return 0;
    const bs = state.meta.buds, done = workDone(state); let opened = 0;
    for (let i = 0; i < bs.length; i++) {
      if (!state.bud[i] || done < bs[i].count) continue;
      state.bud[i] = 0; state.budLeft--; opened++;
      if (events) events.push(at === undefined ? { type: 'budOpen', bud: i } : { type: 'budOpen', at, bud: i });
    }
    if (opened) state._reach = null;
    return opened;
  }
  // bud recomputed from the board (create, a restored checkpoint), silently; drops the reach (targets depend on it)
  function syncBuds(state) {
    const bs = state.meta.buds;
    if (!bs) { state.bud = null; state.budLeft = 0; return; }
    const done = workDone(state);
    state.bud = Uint8Array.from(bs, b => done >= b.count ? 0 : 1);
    state.budLeft = state.bud.reduce((a, b) => a + b, 0);
    state._reach = null;
  }
  // whether cell i is under a closed bud
  function budAt(state,i) { return !!(state.bud && state.meta.budCell[i] >= 0 && state.bud[state.meta.budCell[i]]); }
  // Twig's repair of the fifth place (17 §8 «Twig Ремонт пятого места», the owner, 2026-12-13). A level with
  // level.repair = {material, count} starts with four places (state.slots has 4 entries); the work of that exact material
  // actually done anywhere since the start (its start cells − its cells on the board now: a clear, a burst of the game's
  // booster) counts, and the moment it reaches count the fifth place is added at the right (state.slots grows to 5, every
  // pod keeps its place, nothing compacts) with {type:'repair'} (`at` on the timeline). No tap, no free place needed: it
  // may happen with all four places full. Five places to the end. A function of the board, like the shutters: the length
  // of state.slots is in the signature. repairLeft(state) is the count still shown on the broken place (0 once repaired).
  function repairDone(state) { const r = state.meta.repair; let left = 0; for (const c of state.board) if (c === r.material) left++; if (state.well) state.well.forEach((k, i) => { if (state.meta.wells[i].material === r.material) left += k; }); return state.meta.repairStart - left; }
  function repairLeft(state) { const r = state.meta.repair; if (!r || state.slots.length >= CAPACITY) return 0; return Math.max(0, r.count - repairDone(state)); }
  function grow(state) { const slots = new Int16Array(CAPACITY).fill(-1); slots.set(state.slots); state.slots = slots; }
  // after every change of the board's colour cells, right after the shutters (17 §8 «Ремонт»: completions, counters,
  // openings, the repair, then reach and reveals): adds the fifth place when the count is reached; returns whether it did
  function repairPlace(state,events,at) {
    const r = state.meta.repair; if (!r || state.slots.length >= CAPACITY || repairDone(state) < r.count) return false;
    grow(state);
    if (events) events.push(at === undefined ? { type: 'repair', slot: CAPACITY - 1 } : { type: 'repair', at, slot: CAPACITY - 1 });
    return true;
  }
  // the places recomputed from the board (create, a restored checkpoint), silently: 5 once the count is reached, else 4
  function syncRepair(state) { const r = state.meta.repair; if (r && state.slots.length < CAPACITY && repairDone(state) >= r.count) grow(state); }
  // whether the board says the fifth place is repaired (its count reached), whatever the places are
  function repairDue(state) { const r = state.meta.repair; return !!r && repairDone(state) >= r.count; }
  // whether the level's fifth place is still broken
  function broken(state) { return !!state.meta.repair && state.slots.length < CAPACITY; }
  // whether cell i is under a closed shutter
  function shutAt(state,i) { return !!(state.shut && state.meta.shutCell[i] >= 0 && state.shut[state.meta.shutCell[i]]); }

  // Water channel (17 §8 «Drop Водный канал», the owner, 2026-11-05). The spring and both exits are empty '.' cells; each
  // exit keeps its route (spring … exit, drawn over the cubes) and its ride time rideUs. The channel is ready at the first
  // moment the spring is reached by an open path from an active entry (reach().distance[spring] > 0: the same search the
  // targets use); then the player chooses an exit (the command {type:'channel', exit}: free, no place, no pause; the
  // status stays Playing while it can be chosen). state.channel is the chosen exit or -1 (in the signature on a channel
  // level). The chosen exit becomes an additional active entry: reach() starts from the entries in their order and then
  // from it, so every walker departs from the nearest active entry by path (ties: the earlier source in that order). A
  // walker whose route starts at the exit rides the channel: rideUs more out and rideUs more back (timeline.cjs). The
  // unchosen exit never becomes an entry (its pocket may join the open area by ordinary clearing). state.springReached
  // (1 once the spring is reached; a function of the board and the choice) only times the event {type:'channelReady'}
  // (with `at` on the timeline): after every board change, after the cell reveals and latches.
  function channelChoices(state) {
    const ch = state.meta.channel;
    if (!ch || state.channel >= 0 || !(reach(state).distance[ch.spring] > 0)) return [];
    return ch.exits.map((e, i) => ({ exit: i, cell: e.cell }));
  }
  function readyChannel(state,events,at) {
    const ch = state.meta.channel;
    if (!ch || state.springReached || !(reach(state).distance[ch.spring] > 0)) return false;
    state.springReached = 1;
    if (events && state.channel < 0) events.push(at === undefined ? { type: 'channelReady' } : { type: 'channelReady', at });
    return true;
  }
  // springReached recomputed from the board and the choice (create, a restored checkpoint), silently
  function syncChannel(state) {
    if (!state.meta.channel) return;
    state.springReached = 0; readyChannel(state, null);
  }
  // the ride of a walker on this route: the chosen exit's rideUs (in model ms) when the route starts at the chosen exit
  function rideOf(state,route) {
    const ch = state.meta.channel;
    return ch && state.channel >= 0 && route[0] === ch.exits[state.channel].cell ? ch.exits[state.channel].rideUs / 1000 : 0;
  }

  function revealTops(state,events) {
    for(const pod of topPods(state))if(!state.revealed[pod]&&state.level.pods[pod].mystery!=='sealed'){state.revealed[pod]=1;if(events)events.push({type:'reveal',pod});}
  }

  // Hidden cells (17 §8 «Скрытые клетки», the owner, 2026-11-01): a picture cell whose material is fixed but shown as a
  // neutral «?» until it reveals. state.veiled[i] = 1 while cell i is hidden and not revealed yet (state.veiled is null on a
  // level without hidden cells; state.veiledLeft counts the ones). A hidden cell reveals when it gets an orthogonal
  // neighbour that is open and reachable from an entry, or is itself an entry cell: exactly when it becomes a target
  // (reach().targets). Open cells never close, so a target stays a target until it is cleared: the reveal never changes
  // targeting or any other rule, and veiled is a function of the board (veiled[i] = hidden[i] && board[i] >= 0 && i is not
  // a target), so the signature leaves it out. After every board change (a round of clears, one clear on the timeline, a
  // bridge) revealCells reveals every such cell, in increasing cell order, each as {type:'cellReveal', cell} (with `at`
  // when the caller gives the model time). The start reveal in create emits nothing: it is part of the start state.
  function revealCells(state,events,at) {
    if (!state.veiled || !state.veiledLeft) return;
    // fast twin: the targets taken colour by colour (found is sorted by index below, so the order does not count)
    const found = [];
    for (const l of targetsByColour(state)) if (l) for (const i of l) if (state.veiled[i]) found.push(i);
    found.sort((a, b) => a - b);
    for (const i of found) { state.veiled[i] = 0; state.veiledLeft--; if (events) events.push(at === undefined ? { type: 'cellReveal', cell: i } : { type: 'cellReveal', at, cell: i }); }
  }
  // veiled recomputed from the board (create, a restored checkpoint): every hidden colour cell, then the reveal
  function syncCells(state) {
    const hidden = state.meta.hidden;
    if (!hidden) { state.veiled = null; state.veiledLeft = 0; return; }
    state.veiled = Uint8Array.from(hidden, (m, i) => m && state.board[i] >= 0 ? 1 : 0);
    state.veiledLeft = state.veiled.reduce((a, b) => a + b, 0);
    revealCells(state, null);
  }
  // what a player may know about cell i: false only for a hidden cell not revealed yet
  function known(state,i) { return !state.veiled || !state.veiled[i]; }

  function create(level,capacity=level.capacity||CAPACITY) {
    // a repair level always starts with four places, whatever the caller passes (17 §8 «Twig Ремонт пятого места»)
    if (level.repair) capacity = CAPACITY - 1;
    if(!Number.isInteger(capacity)||capacity<3||capacity>5)throw new Error('Capacity must be 3, 4 or 5');
    const meta = prepare(level);
    const state = { level, meta, board: meta.board.slice(),
      remaining: Int16Array.from(level.pods, p => p.count),
      heads: new Int16Array(level.tray.length), slots: new Int16Array(capacity).fill(-1),
      ages: new Int16Array(level.pods.length), revealed: Uint8Array.from(level.pods,p=>p.mystery?0:1), serial: 0, bridge: -1, status: 'Playing', _reach: null };
    // water channel and shutters (17 §8, 2026-11-05): no exit chosen; every shutter closed (each counts at least 1)
    if (meta.channel) { state.channel = -1; state.springReached = 0; }
    // Drop's wells (17 §8, 2026-12-27): every one with all its deliveries to come
    state.well = meta.wells ? Int16Array.from(meta.wells, w => w.count) : null;
    // Bloom's seeds (17 §8, 2026-12-28): every one growing, no capsule planted
    state.seed = meta.seeds ? new Uint8Array(meta.seeds.length) : null;
    state.front = meta.seeds ? level.tray.map(() => []) : null;
    syncShutters(state);
    // Bloom's closed buds (17 §8, 2026-12-24): every bud closed (each counts at least 1)
    syncBuds(state);
    syncRepair(state);
    // fast twin: the start board's reach is the board's, made once (lent: never changed in place); a level with shutters
    // or buds has its own targets (the cells under them are none), and one with wells its own board and targets, so it
    // makes its own
    if (!meta.shutters && !meta.buds && !meta.wells) state._reach = meta.shared.start || (meta.shared.start = lend(reach(state), 3));
    // a latch on top at the start whose key is already reached opens silently (before the tops reveal)
    syncLatches(state);
    revealTops(state);
    syncCells(state);
    syncChannel(state);
    state.status = status(state);
    return state;
  }

  function clone(state) {
    return { ...state, board: state.board.slice(), remaining: state.remaining.slice(),
      heads: state.heads.slice(), slots: state.slots.slice(), ages: state.ages.slice(), revealed: state.revealed.slice(), veiled: state.veiled ? state.veiled.slice() : null, latched: state.latched ? state.latched.slice() : null, ...(state.shut ? { shut: state.shut.slice() } : {}), ...(state.bud ? { bud: state.bud.slice() } : {}), well: state.well ? state.well.slice() : null,
      seed: state.seed ? state.seed.slice() : null, front: state.front ? state.front.slice() : null, _reach: lend(state._reach, 3) };
  }
  // fast twin: a reach shared with a clone (or a courier's route) is never changed in place by openCell
  function lend(r, bits) { if (r) r.lent = (r.lent || 0) | bits; return r; }

  // fast twin: the same BFS (entries in order, then up, left, right, down), so distance and parent are the reference's;
  // the targets are the colour cells beside a reached cell or on an entry, found from the reached cells, with the same
  // targetDistance, ordered by (targetDistance, index) through one numeric key (td × 65536 + index; boards are ≤ 64×64)
  function reach(state) {
    if (state._reach) return state._reach;
    const { board, meta } = state, n = board.length, nb = meta.neighbours, em = meta.entryMask;
    const distance = new Int16Array(n).fill(-1), parent = new Int16Array(n).fill(-1), queue = new Int16Array(n);
    let head = 0, tail = 0;
    for (const entry of meta.entries) if (board[entry] === OPEN && distance[entry] < 0) {
      distance[entry] = 1; queue[tail++] = entry;
    }
    // the chosen channel exit: an active entry after the level's entries (17 §8 «Drop Водный канал»)
    if (meta.channel && state.channel >= 0) { const x = meta.channel.exits[state.channel].cell; if (board[x] === OPEN && distance[x] < 0) { distance[x] = 1; queue[tail++] = x; } }
    while (head < tail) {
      const i = queue[head++], next = distance[i] + 1, at = i * 4;
      let j = nb[at];
      if (j >= 0 && board[j] === OPEN && distance[j] < 0) { distance[j] = next; parent[j] = i; queue[tail++] = j; }
      j = nb[at + 1];
      if (j >= 0 && board[j] === OPEN && distance[j] < 0) { distance[j] = next; parent[j] = i; queue[tail++] = j; }
      j = nb[at + 2];
      if (j >= 0 && board[j] === OPEN && distance[j] < 0) { distance[j] = next; parent[j] = i; queue[tail++] = j; }
      j = nb[at + 3];
      if (j >= 0 && board[j] === OPEN && distance[j] < 0) { distance[j] = next; parent[j] = i; queue[tail++] = j; }
    }
    const wells = state.well ? meta.wells.length : 0;
    const targetDistance = new Int16Array(n + wells), found = [];
    // a cell under a closed shutter is no target (17 §8 «Twig Деревянные створки»), nor one under a closed bud («Bloom
    // Закрытый бутон»)
    const shut = state.shut, sc = meta.shutCell, bud = state.bud, bc = meta.budCell;
    for (const e of meta.entries) if (board[e] >= 0 && targetDistance[e] === 0 && !(shut && sc[e] >= 0 && shut[sc[e]]) && !(bud && bc[e] >= 0 && bud[bc[e]])) { targetDistance[e] = 1; found.push(e); }
    for (let q = 0; q < tail; q++) {
      const i = queue[q], cand = distance[i] + 1, at = i * 4;
      for (let d = 0; d < 4; d++) {
        const j = nb[at + d];
        if (j >= 0 && board[j] >= 0 && !(shut && sc[j] >= 0 && shut[sc[j]]) && !(bud && bc[j] >= 0 && bud[bc[j]])) {
          const t = targetDistance[j];
          if (t === 0) { targetDistance[j] = cand; found.push(j); } else if (cand < t) targetDistance[j] = cand;
        }
      }
    }
    // a well with deliveries to come is one target at its nearest cell's distance (17 §8 «Drop Колодец»)
    for (let k = 0; k < wells; k++) if (state.well[k] > 0) {
      let best = 32767;
      for (const i of meta.wells[k].cells) for (let d = 0; d < 4; d++) { const j = nb[i * 4 + d]; if (j >= 0 && distance[j] > 0 && distance[j] + 1 < best) best = distance[j] + 1; }
      if (best < 32767) { found.push(n + k); targetDistance[n + k] = best; }
    }
    const keys = new Float64Array(found.length);
    for (let k = 0; k < found.length; k++) keys[k] = targetDistance[found[k]] * 65536 + found[k];
    keys.sort();
    const targets = new Array(keys.length);
    for (let k = 0; k < keys.length; k++) targets[k] = keys[k] % 65536;
    state._reach = { targets, distance, targetDistance, parent, lent: 0, byColour: null };
    return state._reach;
  }

  // fast twin: one cell opens (a courier's clear, a bridge) and reach() is derived from the one before instead of a new BFS.
  // Open cells never close, so distances only fall: the cell gets min(reached open neighbour + 1, 1 on an entry), and
  // from it the distances that fall spread (a FIFO from one source, each cell final at its first update); a colour cell
  // beside a cell whose distance fell gets that distance + 1 as its targetDistance when lower (a new target when it had
  // none); the opened cell leaves the targets. The targets stay ordered by (targetDistance, index). distance and
  // targetDistance are exact (graph distances). parent depends on the BFS's order: it is the reference's BFS, made on
  // demand over the reached cells (distance > 0: exactly the open cells the BFS on this board visits, so the same order).
  // The arrays are reused when nobody else holds them (lent: 1 distance, 2 targetDistance; a clone lends both, a
  // courier's route the distance), else copied.
  let stamp = new Uint32Array(0), tick = 0;
  function parentOf(meta, distance) {
    const n = distance.length, nb = meta.neighbours, parent = new Int16Array(n).fill(-1), seen = new Uint8Array(n), queue = new Int16Array(n);
    let head = 0, tail = 0;
    for (const e of meta.entries) if (distance[e] > 0 && !seen[e]) { seen[e] = 1; queue[tail++] = e; }
    while (head < tail) {
      const i = queue[head++], at = i * 4;
      for (let d = 0; d < 4; d++) { const j = nb[at + d]; if (j >= 0 && distance[j] > 0 && !seen[j]) { seen[j] = 1; parent[j] = i; queue[tail++] = j; } }
    }
    return parent;
  }
  // the targets of a derived reach, from its per-colour lists, on first use: ordered by (targetDistance, index)
  function joinTargets(byColour, td) {
    let n = 0; for (const l of byColour) if (l) n += l.length;
    const keys = new Float64Array(n); let k = 0;
    for (const l of byColour) if (l) for (let q = 0; q < l.length; q++) keys[k++] = td[l[q]] * 65536 + l[q];
    keys.sort();
    const out = new Array(n); for (let q = 0; q < n; q++) out[q] = keys[q] % 65536;
    return out;
  }
  class LazyReach {
    constructor(meta, byColour, distance, targetDistance) { this.distance = distance; this.targetDistance = targetDistance; this.lent = 0; this.byColour = byColour; this.meta = meta; this._targets = null; this._parent = null; }
    get targets() { return this._targets || (this._targets = joinTargets(this.byColour, this.targetDistance)); }
    get parent() { return this._parent || (this._parent = parentOf(this.meta, this.distance)); }
  }
  function openCell(state, cell) {
    const old = state._reach, board = state.board, was = board[cell];
    board[cell] = OPEN;
    // a level with a channel, shutters, buds or wells takes a fresh BFS (its sources and targets are not only the board's)
    if (!old || state.meta.channel || state.meta.shutters || state.meta.buds || state.meta.wells) { state._reach = null; return; }
    const oldLists = old.byColour || targetsByColour({ _reach: old, board: (() => { const b = board.slice(); b[cell] = was; return b; })() });
    const meta = state.meta, nb = meta.neighbours, n = board.length, lent = old.lent || 0;
    const distance = lent & 1 ? old.distance.slice() : old.distance, td = lent & 2 ? old.targetDistance.slice() : old.targetDistance;
    const changed = [];
    let dc = meta.entryMask[cell] ? 1 : 32767;
    for (let d = 0; d < 4; d++) { const j = nb[cell * 4 + d]; if (j >= 0 && distance[j] > 0 && distance[j] + 1 < dc) dc = distance[j] + 1; }
    if (dc < 32767 && (distance[cell] < 0 || dc < distance[cell])) {
      distance[cell] = dc; changed.push(cell);
      for (let q = 0; q < changed.length; q++) {
        const i = changed[q], next = distance[i] + 1, at = i * 4;
        for (let d = 0; d < 4; d++) { const j = nb[at + d]; if (j >= 0 && board[j] === OPEN && (distance[j] < 0 || distance[j] > next)) { distance[j] = next; changed.push(j); } }
      }
    }
    const wasTarget = td[cell] !== 0;
    td[cell] = 0;
    // targets that are new or whose targetDistance falls
    if (stamp.length < n) stamp = new Uint32Array(n);
    if (++tick === 0xffffffff) { stamp.fill(0); tick = 1; }
    const fresh = [];
    for (let q = 0; q < changed.length; q++) {
      const i = changed[q], cand = distance[i] + 1, at = i * 4;
      for (let d = 0; d < 4; d++) {
        const j = nb[at + d];
        if (j >= 0 && board[j] >= 0) {
          const t = td[j];
          if (t === 0 || cand < t) { td[j] = cand; if (stamp[j] !== tick) { stamp[j] = tick; fresh.push(j); } }
        }
      }
    }
    // the per-colour lists: the opened cell leaves its colour's list, each colour with fresh cells merges them in by key;
    // the other colours' lists are shared with the old reach (never changed in place)
    const lists = oldLists.slice();
    if (wasTarget && was >= 0 && lists[was]) lists[was] = lists[was].filter(c => c !== cell);
    if (fresh.length) {
      const keys = new Float64Array(fresh.length);
      for (let k = 0; k < fresh.length; k++) keys[k] = board[fresh[k]] * 4294967296 + td[fresh[k]] * 65536 + fresh[k];
      keys.sort();
      let k = 0;
      while (k < keys.length) {
        const col = Math.floor(keys[k] / 4294967296), base = col * 4294967296, ol = lists[col] || [], out = [];
        for (let q = 0; q < ol.length; q++) {
          const c = ol[q];
          if (stamp[c] === tick) continue;
          const key = base + td[c] * 65536 + c;
          while (k < keys.length && keys[k] < key) out.push(keys[k++] % 65536);
          out.push(c);
        }
        while (k < keys.length && keys[k] < base + 4294967296) out.push(keys[k++] % 65536);
        lists[col] = out;
      }
    }
    state._reach = new LazyReach(meta, lists, distance, td);
  }

  function routeTo(state,cell) {
    const r=reach(state);
    // a well: to its nearest cell (ties: the smaller cell index), which the route ends on
    const well=wellAt(state,cell);
    if(well>=0){let near=-1,far=32767;for(const i of state.meta.wells[well].cells)for(let d=0;d<4;d++){const j=state.meta.neighbours[i*4+d];if(j>=0&&r.distance[j]>0&&r.distance[j]<far){far=r.distance[j];near=i;}}if(near<0)throw Error('No route to target');cell=near;}
    if(state.meta.entrySet.has(cell))return [cell];
    let best=-1;
    for(let d=0;d<4;d++){const j=state.meta.neighbours[cell*4+d];if(j>=0&&r.distance[j]>0&&(best<0||r.distance[j]<r.distance[best]))best=j;}
    if(best<0)throw Error('No route to target');
    const path=[cell];for(let i=best;i>=0;i=r.parent[i])path.push(i);return path.reverse();
  }

  // fast twin: the targets of each colour in the targets' order (an array by colour), kept on the reach object (a function
  // of the board, like the reach itself)
  function targetsByColour(state) {
    const r = reach(state);
    if (r.byColour) return r.byColour;
    const out = [], t = r.targets, b = state.board;
    for (let k = 0; k < t.length; k++) { const c = t[k], col = c < b.length ? b[c] : state.meta.wells[c - b.length].material; (out[col] || (out[col] = [])).push(c); }
    return (r.byColour = out);
  }

  // fast twin: routeTo(state, cell).length without building the route (an entry: 1; else the distance of the nearest
  // reached neighbour, the first in direction order among equals, + 1), with routeTo's error
  function routeLength(state,cell) {
    const r=reach(state);if(state.meta.entryMask[cell])return 1;
    let best=-1;
    for(let d=0;d<4;d++){const j=state.meta.neighbours[cell*4+d];if(j>=0&&r.distance[j]>0&&(best<0||r.distance[j]<r.distance[best]))best=j;}
    if(best<0)throw Error('No route to target');
    return r.distance[best]+1;
  }

  function bridgeChoices(state) {
    if (!state.level.hero || state.bridge >= 0) return [];
    const open = reach(state).distance;
    return state.level.hero.choices.map((c, i) => ({ ...c, choice: i }))
      .filter(c => state.board[c.cell] === WALL && open[c.anchor] > 0);
  }

  function topPods(state) {
    if (state.front) return state.level.tray.map((_, c) => state.front[c].length || state.heads[c] < blockAt(state, c) ? firstOf(state, c) : undefined).filter(p => p !== undefined);
    if (state.latched && state.latchedLeft) return state.level.tray.map((stack, c) => state.heads[c] < blockAt(state, c) ? stack[state.heads[c]] : undefined).filter(p => p !== undefined);
    return state.level.tray.map((stack, c) => stack[state.heads[c]]).filter(p => p !== undefined);
  }

  function status(state) {
    if (!workLeft(state)) return 'Won';
    if (ripeSeed(state) >= 0) return 'Playing';
    if (bridgeChoices(state).length) return 'Playing';
    if (channelChoices(state).length) return 'Playing';
    if (!state.slots.includes(-1)) return 'Jammed';
    return topPods(state).some(p=>canTap(state,p)===null) ? 'Playing' : 'Stuck';
  }

  // Repack only for an accepted linked admission; keep current left-to-right order.
  function compactSlots(state) {
    const held=Array.from(state.slots).filter(p=>p>=0);
    state.slots.fill(-1);state.slots.set(held);
  }

  // fast twin: "pod is one of topPods" tested on the pod's own places (a pod is a top when its column's head is its index,
  // before the column's first closed latch); a single pod has no partner to test
  function isTop(state,pod) {
    const pl = state.meta.places[pod], front = state.front;
    if (front) for (const f of front) if (f.length && f[0] === pod) return true;
    for (let k = 0; k < pl.length; k += 2) { const c = pl[k], at = pl[k + 1]; if (state.heads[c] === at && at < blockAt(state, c) && !(front && front[c].length)) return true; }
    return false;
  }
  function canTap(state,pod) {
    if(!Number.isInteger(pod)||pod<0||pod>=state.level.pods.length)return 'unknown-pod';
    const group=state.meta.groups[pod];
    if(!isTop(state,pod))return 'not-exposed';
    if(group.length>1){const heads=topPods(state);
     if(group.some(p=>!heads.includes(p)&&!state.level.tray.some((stack,c)=>{if(state.front&&state.front[c].length)return false;const at=stack.indexOf(p);return at>=state.heads[c]&&at<blockAt(state,c)&&stack.slice(state.heads[c],at).every(q=>group.includes(q));})))return 'partner-not-exposed';}
    let free=0;const sl=state.slots;for(let i=0;i<sl.length;i++)if(sl[i]<0)free++;
    if(free<group.length)return group.length>1?'pair-needs-two-slots':'no-slot';
    return null;
  }

  function legal(state) {
    if (state.status !== 'Playing') return [];
    // an open planting comes before everything else (17 §8 «Bloom Семечко»)
    if (ripeSeed(state) >= 0) return plantChoices(state);
    const moves = [],seen=new Set();
    for(const pod of topPods(state))if(canTap(state,pod)===null){const first=state.meta.groups[pod][0];if(!seen.has(first)){seen.add(first);moves.push({type:'tap',pod:first});}}
    for (const choice of bridgeChoices(state)) moves.push({ type: 'bridge', choice: choice.choice });
    for (const choice of channelChoices(state)) moves.push({ type: 'channel', exit: choice.exit });
    return moves;
  }

  function check(state, action) {
    if (!action || state.status !== 'Playing') return 'finished';
    const ripe = ripeSeed(state);
    if (action.type === 'plant') return ripe < 0 || action.seed !== ripe ? 'seed-not-ripe' : state.meta.seeds[ripe].columns.includes(action.column) ? null : 'seed-column';
    if (ripe >= 0) return 'plant-first';
    if (action.type === 'bridge') return bridgeChoices(state).some(c => c.choice === action.choice) ? null : 'bridge-not-ready';
    if (action.type === 'channel') return channelChoices(state).some(c => c.exit === action.exit) ? null : 'channel-not-ready';
    if (action.type !== 'tap' || !Number.isInteger(action.pod)) return 'unknown-action';
    return canTap(state,action.pod);
  }

  function settle(state, events) {
    // an open planting stops everything until it is made (17 §8 «Bloom Семечко»)
    for (let round = 1; ripeSeed(state) < 0; round++) {
      const available = reach(state).targets;
      const claims = [], claimed = new Uint8Array(state.board.length), poured = state.well ? new Int16Array(state.well.length) : null;
      const occupied = Array.from(state.slots).filter(p => p >= 0).sort((a, b) => state.ages[a] - state.ages[b]);
      for (const pod of occupied) {
        let count = state.remaining[pod];
        for (const cell of available) {
          const well = wellAt(state, cell);
          if (well >= 0) { if (state.meta.wells[well].material === state.meta.colours[pod]) while (count && poured[well] < state.well[well]) { poured[well]++; claims.push([pod, cell]); count--; } }
          else if (count && !claimed[cell] && state.board[cell] === state.meta.colours[pod]) { claimed[cell] = 1; claims.push([pod, cell]); count--; }
        }
      }
      if (!claims.length) break;
      const routes=events?claims.map(([,cell])=>routeTo(state,cell)):null;
      for (let ci=0;ci<claims.length;ci++) {
        const [pod,cell]=claims[ci], well=wellAt(state,cell);
        state.remaining[pod]--;
        // a delivery: the walker's clear at the well's edge, then its number
        if (well >= 0) { if (events) events.push({ type: 'clear', round, pod, cell: routes[ci][routes[ci].length - 1], well, route: routes[ci] }); deliver(state, well, events); continue; }
        state.board[cell] = OPEN;
        if (events) events.push({ type: 'clear', round, pod, cell, route:routes[ci] });
      }
      state._reach = null;
      // shutters whose count this round's clears reached (17 §8), before the cell reveals
      openShutters(state, events);
      // buds whose count this round's clears reached (17 §8 «Bloom Закрытый бутон»), after the shutters, before the repair
      openBuds(state, events);
      // the fifth place, when this round's clears reached its count (17 §8 «Twig Ремонт пятого места»)
      repairPlace(state, events);
      revealCells(state, events);
      // latches whose key this round's clears reached (their pods behind then reveal by the depth rule)
      if (openLatches(state, events)) revealTops(state, events);
      // the channel whose spring this round's clears reached
      readyChannel(state, events);
      for(const pod of occupied)if(state.remaining[pod]===0&&state.slots.includes(pod)){
        const group=state.meta.groups[pod];
        if(group.some(p=>state.remaining[p]>0))continue;
        for(const member of group){const slot=state.slots.indexOf(member);if(slot>=0){state.slots[slot]=-1;if(events)events.push({type:'complete',round,pod:member,slot});}}
      }
      // the seeds whose parent's work this round ended (its place is free already, as on the timeline)
      ripen(state, null, events);
    }
    state.status = status(state);
  }

  function step(state, action, captureEvents = false) {
    const reason = check(state, action);
    if (reason) return { accepted: false, reason, state, events: [] };
    const next = clone(state), events = captureEvents ? [] : null;
    if (action.type === 'tap') {
      if(next.meta.groups[action.pod].length>1)compactSlots(next);
      for(const pod of next.meta.groups[action.pod]){
        launch(next,pod);const slot=next.slots.indexOf(-1);
        next.slots[slot]=pod;next.ages[pod]=++next.serial;
        if(events)events.push({type:'commit',pod,slot});
        if(!next.revealed[pod]){next.revealed[pod]=1;if(events)events.push({type:'reveal',pod});}
      }
      // a latch the tap brought to its column's top with its key already reached
      openLatches(next, events);
    } else if (action.type === 'plant') {
      plant(next, action.seed, action.column, events);
    } else if (action.type === 'channel') {
      // the chosen exit becomes an active entry (17 §8 «Drop Водный канал»)
      next.channel = action.exit; next._reach = null;
      if (events) events.push({ type: 'channelOpen', exit: action.exit });
      revealCells(next, events);
      openLatches(next, events);
    } else {
      const bridge = next.level.hero.choices[action.choice];
      next.board[bridge.cell] = OPEN; next.bridge = action.choice; next._reach = null;
      if (events) events.push({ type: 'bridge', cell: bridge.cell });
      revealCells(next, events);
      openLatches(next, events);
      readyChannel(next, events);
    }
    revealTops(next,events);
    settle(next, events);
    return { accepted: true, state: next, events: events || [] };
  }

  // fast twin: the board string from bytes (OPEN '.', WALL '#', a colour its letter), the same string
  const CODE = new Uint8Array(CHANNELS.length + 2); CODE[0] = 35; CODE[1] = 46; for (let c = 0; c < CHANNELS.length; c++) CODE[c + 2] = CHANNELS.charCodeAt(c);
  function signature(state) {
    const b = state.board, buf = Buffer.allocUnsafe(b.length); for (let i = 0; i < b.length; i++) buf[i] = CODE[b[i] + 2];
    const board = buf.latin1Slice(0, b.length);
    const active = Array.from(state.slots).filter(p => p >= 0).sort((a, b) => state.ages[a] - state.ages[b]);
    return [board, Array.from(state.remaining).join(','), Array.from(state.heads).join(','),
      Array.from(state.slots).join(','), active.join(','), Array.from(state.revealed).join(''), String(state.bridge),
      // the chosen channel exit, only on a channel level (17 §8, 2026-11-05)
      ...(state.meta.channel ? [String(state.channel)] : []),
      // the wells' numbers, only on a level with wells (17 §8, 2026-12-27)
      ...(state.well ? [Array.from(state.well).join(',')] : []),
      // the seeds' stages, the planted capsules before each column and the latches they may cover, only on a level with
      // seeds (17 §8, 2026-12-28)
      ...(state.seed ? [Array.from(state.seed).join(''), state.front.map(f => f.join('.')).join(','), ...(state.latched ? [Array.from(state.latched).join('')] : [])] : []), state.status].join('|');
  }

  // Public observation: never exposes a hidden colour, including for bots.
  function view(state){
    return {board:state.veiled?Array.from(state.board,(c,i)=>state.veiled[i]?HIDDEN:c):Array.from(state.board),heads:Array.from(state.heads),slots:Array.from(state.slots),remaining:Array.from(state.remaining),
      colours:state.level.pods.map((p,i)=>state.revealed[i]?p.color:null),groups:state.level.pods.map(p=>p.group||null),
      bridge:state.bridge,status:state.status,...(state.latched?{latched:Array.from(state.latched)}:{}),
      ...(state.meta.channel?{channel:state.channel,channelReady:channelChoices(state).length>0}:{}),...(state.shut?{shutters:state.meta.shutters.map((_,i)=>shutterLeft(state,i))}:{}),...(state.meta.repair?{repair:repairLeft(state)}:{}),...(state.bud?{buds:state.meta.buds.map((_,i)=>budLeft(state,i))}:{}),...(state.well?{wells:Array.from(state.well)}:{}),...(state.seed?{seeds:Array.from(state.seed),front:state.front.map(f=>f.slice())}:{})};
  }
  function observation(state){return JSON.stringify(view(state));}
  function queueEmpty(state){return state.level.tray.every((s,c)=>state.heads[c]===s.length)&&(!state.seed||(state.seed.every(k=>k===2)&&state.front.every(f=>!f.length)));}

  function validate(level) {
    const errors = [];
    if (!Number.isInteger(level.id) || level.id < 1 || level.w < 7 || level.h < 8 || level.w > 64 || level.h > 64) errors.push('dimensions/id');
    if (level.rowsBottomFirst.length !== level.h || level.rowsBottomFirst.some(r => r.length !== level.w || new RegExp('[^'+CHANNELS+'.#]').test(r))) errors.push('grid');
    if (level.tray.length < 2 || level.tray.length > 6) errors.push('columns');
    if(level.capacity!==undefined&&![4,5].includes(level.capacity))errors.push('capacity');
    // Twig's repair of the fifth place (17 §8, 2026-12-13): one material code with cells on the board, a count from 1 to
    // its cells; never with a fixed capacity
    if (level.repair !== undefined) {
      const r = level.repair, have = typeof (r && r.material) === 'string' && r.material.length === 1 && CHANNELS.includes(r.material) ? level.rowsBottomFirst.join('').split(r.material).length - 1 + wellWork(level, r.material) : 0;
      if (!r || !have || !Number.isInteger(r.count) || r.count < 1 || r.count > have || level.capacity !== undefined) errors.push('repair');
    }
    // Bloom's seeds (17 §8, 2026-12-28): each {parent, child, columns}: the parent a pod of a column, the child a pod of none
    // (so columns and children together hold every pod once), both single and shown from the start, no pod in two seeds (a
    // child carries none), and two different existing columns, the left one first
    let children = [];
    if (level.seeds !== undefined) {
      const sd = level.seeds, queue = level.tray.flat(), used = [];
      if (!Array.isArray(sd) || !sd.length) errors.push('seeds');
      else {
        children = sd.map(s => s && s.child);
        for (const s of sd) {
          const pods = s ? [s.parent, s.child] : [], cs = s && s.columns;
          if (pods.length !== 2 || pods.some(p => !Number.isInteger(p) || p < 0 || p >= level.pods.length || used.includes(p) || level.pods[p].group || level.pods[p].mystery)
            || pods[0] === pods[1] || !queue.includes(pods[0]) || queue.includes(pods[1])
            || !Array.isArray(cs) || cs.length !== 2 || cs.some(c => !Number.isInteger(c) || c < 0 || c >= level.tray.length) || cs[0] >= cs[1]) errors.push('seed');
          used.push(...pods);
        }
      }
    }
    const seen = level.tray.flat().concat(children);
    if (seen.length !== level.pods.length || new Set(seen).size !== seen.length || seen.some(p => !Number.isInteger(p) || p < 0 || p >= level.pods.length)) errors.push('tray partition');
    const cells = new Array(CHANNELS.length).fill(0), counts = cells.slice();
    for (const c of level.rowsBottomFirst.join('')) if (CHANNELS.includes(c)) cells[CHANNELS.indexOf(c)]++;
    // a well's deliveries are its material's work (17 §8 «Drop Колодец»: W = N + E + D)
    for (let c = 0; c < CHANNELS.length; c++) cells[c] += wellWork(level, CHANNELS[c]);
    for (const pod of level.pods) {
      const c = CHANNELS.indexOf(pod.color);
      if (c < 0 || !Number.isInteger(pod.count) || pod.count < 1) errors.push('pod');
      else counts[c] += pod.count;
    }
    if (cells.some((n, c) => n !== counts[c])) errors.push('exact accounting');
    const groups=new Map();
    level.pods.forEach((p,i)=>{if(p.group){if(!groups.has(p.group))groups.set(p.group,[]);groups.get(p.group).push(i);}});
    for(const members of groups.values()){
      if(members.length!==2)errors.push('only pairs in this pilot');
      const columns=members.map(p=>level.tray.findIndex(s=>s.includes(p)));
      if(new Set(columns).size!==members.length)errors.push('pair in same column');
      const depths=members.map((p,i)=>level.tray[columns[i]].indexOf(p));
      if(new Set(depths).size!==1)errors.push('pair at different initial depths');
    }
    for(const p of level.pods)if(p.mystery!==undefined&&![true,'depth','sealed'].includes(p.mystery))errors.push('unknown mystery mode');
    const hidden=level.pods.map((p,i)=>p.mystery?i:-1).filter(i=>i>=0);
    // v8D: 1-3 depth capsules (each reveals on reaching the top); up to 6 since the v9 playtest (L10 has five). Sealed
    // capsules keep the v6 two-world domain.
    if(hidden.some(i=>level.pods[i].mystery!=='depth')){if(hidden.length!==2||level.pods[hidden[0]].count!==level.pods[hidden[1]].count||level.pods[hidden[0]].color===level.pods[hidden[1]].color)errors.push('two equal-count mystery colours required');}
    else if(hidden.length>6)errors.push('at most six depth mysteries');
    const n = level.w * level.h;
    // hidden cells (17 §8, 2026-11-01): sorted unique colour-cell indices, never on a level with hidden pods
    if (level.hiddenCells !== undefined) {
      const hc = level.hiddenCells, grid = level.rowsBottomFirst.join('');
      if (!Array.isArray(hc) || !hc.length || hc.some((c, k) => !Number.isInteger(c) || c < 0 || c >= n || (k > 0 && c <= hc[k - 1]))) errors.push('hidden cells');
      else if (hc.some(c => !CHANNELS.includes(grid[c]))) errors.push('hidden cell not a colour cell');
      if (level.pods.some(p => p.mystery)) errors.push('hidden cells with hidden pods');
    }
    if ((level.entries || [Math.floor(level.w / 2)]).some(i => !Number.isInteger(i) || i < 0 || i >= n)) errors.push('entry');
    // latch + acorn key (17 §8, 2026-11-01): each {column, depth, key}: an existing column, at least one pod behind it,
    // distinct depths in one column, the key an empty board cell (not an entry), each key its own; then the cheap
    // necessary check that every key can be reached at all (latchKeysBlocked)
    if (level.latches !== undefined) {
      const ls = level.latches, grid = level.rowsBottomFirst.join(''), entries = level.entries || [Math.floor(level.w / 2)];
      if (!Array.isArray(ls) || !ls.length) errors.push('latches');
      else {
        let ok = true;
        for (const l of ls) {
          const stack = l && Number.isInteger(l.column) ? level.tray[l.column] : null;
          if (!stack || !Number.isInteger(l.depth) || l.depth < 0 || l.depth >= stack.length) { errors.push('latch'); ok = false; continue; }
          if (ls.some(o => o !== l && o.column === l.column && o.depth === l.depth)) { errors.push('latch'); ok = false; }
          if (!Number.isInteger(l.key) || l.key < 0 || l.key >= n || grid[l.key] !== '.' || entries.includes(l.key) || ls.some(o => o !== l && o.key === l.key)) { errors.push('latch key'); ok = false; }
        }
        if (ok && errors.indexOf('tray partition') < 0 && errors.indexOf('grid') < 0) {
          if (latchKeysBlocked(level).length) errors.push('latch key unreachable');
          // at the start no more columns blocked than §8 allows (3 columns: 1, 4: 2, 5: 3)
          else if (startBlocked(level) > Math.max(1, level.tray.length - 2)) errors.push('latches block too many columns');
        }
      }
    }
    // water channel (17 §8, 2026-11-05): the spring and two exits, each an empty non-entry cell of its own (never a latch
    // key); each exit's route goes from the spring to the exit by orthogonal steps without a repeat (it may pass over any
    // cell: it is drawn over the cubes) and its ride rideUs is whole milliseconds, 1 ms–10 s; then the cheap check that the
    // spring can be reached at all (objectsBlocked)
    const grid0 = level.rowsBottomFirst.join(''), entries0 = level.entries || [Math.floor(level.w / 2)], keys0 = (Array.isArray(level.latches) ? level.latches : []).map(l => l && l.key);
    let objectsOk = errors.indexOf('tray partition') < 0 && errors.indexOf('grid') < 0 && errors.indexOf('latch') < 0 && errors.indexOf('latch key') < 0 && errors.indexOf('latches') < 0;
    const emptyCell = c => Number.isInteger(c) && c >= 0 && c < n && grid0[c] === '.' && !entries0.includes(c) && !keys0.includes(c);
    const beside = (a, b) => Math.abs(a - b) === level.w || (Math.abs(a - b) === 1 && Math.floor(a / level.w) === Math.floor(b / level.w));
    if (level.channel !== undefined) {
      const ch = level.channel;
      if (!ch || typeof ch !== 'object' || !emptyCell(ch.spring) || !Array.isArray(ch.exits) || ch.exits.length !== 2) { errors.push('channel'); objectsOk = false; }
      else {
        const cells = [ch.spring];
        for (const e of ch.exits) {
          if (!e || !emptyCell(e.cell) || cells.includes(e.cell)) { errors.push('channel exit'); objectsOk = false; continue; }
          cells.push(e.cell);
          const r = e.route;
          if (!Array.isArray(r) || r.length < 2 || r[0] !== ch.spring || r[r.length - 1] !== e.cell || new Set(r).size !== r.length
            || r.some((c, k) => !Number.isInteger(c) || c < 0 || c >= n || (k > 0 && !beside(c, r[k - 1])))) { errors.push('channel route'); objectsOk = false; }
          if (!Number.isInteger(e.rideUs) || e.rideUs < 1000 || e.rideUs > 10000000 || e.rideUs % 1000 !== 0) { errors.push('channel ride'); objectsOk = false; }
        }
      }
    }
    // wooden shutters (17 §8, 2026-11-05): each a full rectangle of colour cells (sorted unique indices; never an entry or a
    // hidden cell, never under another shutter), one material code and a count ≥ 1; then the cheap check that every count
    // can be reached without the cells under the shutters still closed (objectsBlocked: no shutter waits for itself or in
    // a cycle)
    if (level.shutters !== undefined) {
      const ss = level.shutters, under = new Set(), hiddenSet = new Set(Array.isArray(level.hiddenCells) ? level.hiddenCells : []);
      if (!Array.isArray(ss) || !ss.length) { errors.push('shutters'); objectsOk = false; }
      else for (const sh of ss) {
        const cs = sh && sh.cells;
        if (!Array.isArray(cs) || !cs.length || cs.some((c, k) => !Number.isInteger(c) || c < 0 || c >= n || (k > 0 && c <= cs[k - 1]))) { errors.push('shutter'); objectsOk = false; continue; }
        const xs = cs.map(c => c % level.w), ys = cs.map(c => Math.floor(c / level.w)), x0 = Math.min(...xs), x1 = Math.max(...xs), y0 = Math.min(...ys), y1 = Math.max(...ys);
        if ((x1 - x0 + 1) * (y1 - y0 + 1) !== cs.length || cs.some(c => !CHANNELS.includes(grid0[c]) || entries0.includes(c) || hiddenSet.has(c) || under.has(c))) { errors.push('shutter'); objectsOk = false; }
        for (const c of cs) under.add(c);
        if (typeof sh.material !== 'string' || sh.material.length !== 1 || !CHANNELS.includes(sh.material) || !Number.isInteger(sh.count) || sh.count < 1) { errors.push('shutter'); objectsOk = false; }
      }
    }
    // Bloom's closed buds (17 §8, 2026-12-24): each a full rectangle of colour cells as a shutter (sorted unique indices;
    // never an entry or a hidden cell, never under a shutter or another bud; a key, a channel cell or a latch's key is an
    // empty cell, so never under one either) and a count ≥ 1; then the cheap check that every count can be reached without
    // the cells under the buds and shutters still closed (objectsBlocked: no bud waits for its own cells or in a cycle)
    if (level.buds !== undefined) {
      const bs = level.buds, under = new Set(), hiddenSet = new Set(Array.isArray(level.hiddenCells) ? level.hiddenCells : []);
      if (Array.isArray(level.shutters)) for (const sh of level.shutters) if (sh && Array.isArray(sh.cells)) for (const c of sh.cells) under.add(c);
      if (!Array.isArray(bs) || !bs.length) { errors.push('bud'); objectsOk = false; }
      else for (const bud of bs) {
        const cs = bud && bud.cells;
        if (!Array.isArray(cs) || !cs.length || cs.some((c, k) => !Number.isInteger(c) || c < 0 || c >= n || (k > 0 && c <= cs[k - 1]))) { errors.push('bud'); objectsOk = false; continue; }
        const xs = cs.map(c => c % level.w), ys = cs.map(c => Math.floor(c / level.w)), x0 = Math.min(...xs), x1 = Math.max(...xs), y0 = Math.min(...ys), y1 = Math.max(...ys);
        if ((x1 - x0 + 1) * (y1 - y0 + 1) !== cs.length || cs.some(c => !CHANNELS.includes(grid0[c]) || entries0.includes(c) || hiddenSet.has(c) || under.has(c))) { errors.push('bud'); objectsOk = false; }
        for (const c of cs) under.add(c);
        if (!Number.isInteger(bud.count) || bud.count < 1) { errors.push('bud'); objectsOk = false; }
      }
    }
    // Drop's wells (17 §8, 2026-12-27): each a full rectangle of empty cells (sorted unique indices; never an entry, a latch's
    // key, the channel's spring or an exit, a bridge's anchor, or another well's cell), one material code and a count ≥ 1; then
    // the cheap check that every well can be reached and filled at all (objectsBlocked)
    if (level.wells !== undefined) {
      const ws = level.wells, taken = new Set([...entries0, ...keys0]);
      if (level.channel && Array.isArray(level.channel.exits)) { taken.add(level.channel.spring); for (const e of level.channel.exits) if (e) taken.add(e.cell); }
      if (level.hero && Array.isArray(level.hero.choices)) for (const c of level.hero.choices) taken.add(c.anchor);
      if (!Array.isArray(ws) || !ws.length) { errors.push('well'); objectsOk = false; }
      else for (const well of ws) {
        const cs = well && well.cells;
        if (!Array.isArray(cs) || !cs.length || cs.some((c, k) => !Number.isInteger(c) || c < 0 || c >= n || (k > 0 && c <= cs[k - 1]))) { errors.push('well'); objectsOk = false; continue; }
        const xs = cs.map(c => c % level.w), ys = cs.map(c => Math.floor(c / level.w)), x0 = Math.min(...xs), x1 = Math.max(...xs), y0 = Math.min(...ys), y1 = Math.max(...ys);
        if ((x1 - x0 + 1) * (y1 - y0 + 1) !== cs.length || cs.some(c => grid0[c] !== '.' || taken.has(c))) { errors.push('well'); objectsOk = false; }
        for (const c of cs) taken.add(c);
        if (typeof well.material !== 'string' || well.material.length !== 1 || !CHANNELS.includes(well.material) || !Number.isInteger(well.count) || well.count < 1) { errors.push('well'); objectsOk = false; }
      }
    }
    if (objectsOk && (level.channel !== undefined || level.wells !== undefined || level.shutters !== undefined || level.buds !== undefined || (level.repair !== undefined && !errors.includes('repair')))) {
      const blocked = objectsBlocked(level);
      if (level.channel !== undefined && !blocked.spring) errors.push('channel spring unreachable');
      if (blocked.shutters.length) errors.push('shutter count unreachable');
      if (blocked.buds.length) errors.push('bud count unreachable');
      if (blocked.wells.length) errors.push('well unreachable');
      if (level.repair !== undefined && !blocked.repair) errors.push('repair count unreachable');
    }
    if (level.hero) for (const choice of level.hero.choices) {
      const grid = level.rowsBottomFirst.join('');
      if (!Number.isInteger(choice.cell) || !Number.isInteger(choice.anchor) || choice.cell < 0 || choice.cell >= n || choice.anchor < 0 || choice.anchor >= n || grid[choice.cell] !== '#' || !(Math.abs(choice.cell - choice.anchor) === level.w || (Math.abs(choice.cell - choice.anchor) === 1 && Math.floor(choice.cell / level.w) === Math.floor(choice.anchor / level.w)))) errors.push('bridge');
    }
    return errors;
  }

  // the deliveries of material `code` over the level's wells (0 while the wells are not a list yet: validate reports them)
  function wellWork(level,code) { return Array.isArray(level.wells) ? level.wells.reduce((a, w) => a + (w && w.material === code && Number.isInteger(w.count) ? w.count : 0), 0) : 0; }

  // A cheap necessary check for latches (17 §8: a key never needs a material wholly locked behind its own latch, latches
  // never form a cycle): starting with every latch closed, a material all of whose pods stand behind closed latches (at or
  // after the depth of their column's first closed latch) is blocked and its cells are walls; every other colour cell
  // counts as clearable, open cells and bridge sites as passable; each closed latch whose key that reaches is opened, until
  // nothing changes. Returns the latches never opened (empty: the keys may all be reached; the solver decides the rest).
  function latchKeysBlocked(level) { return objectsBlocked(level).latches; }
  // The same cheap fixed point for every board object (17 §8, 2026-11-05: a shutter never waits for its own cells or in a
  // cycle, the channel's spring can be reached): a cell under a closed shutter is a wall; once the spring is flooded both
  // exits flood too (either may be chosen); a closed shutter opens when the flooded cells of its material (not under a
  // closed shutter) are at least its count. Without shutters and a channel it is exactly the latch check above. Bloom's
  // closed buds (2026-12-24) the same way: a cell under a closed bud is a wall, and a closed bud opens when the flooded
  // colour cells of every material together are at least its count. Drop's wells (2026-12-27): a well's cells are walls until
  // a flooded cell stands beside it and its material is not wholly locked; then its deliveries are that material's work and
  // its area is open. Returns {latches, shutters, buds, wells} never opened,
  // whether the spring was reached and whether the repair's count was.
  function objectsBlocked(level) {
    const ls = level.latches || [], ss = level.shutters || [], bs = level.buds || [], wl = level.wells || [], ch = level.channel || null, w = level.w, n = level.w * level.h, grid = level.rowsBottomFirst.join('');
    const sites = new Set(level.hero ? level.hero.choices.map(c => c.cell) : []), entries = level.entries || [Math.floor(level.w / 2)];
    const open = new Uint8Array(ls.length), opened = new Uint8Array(ss.length), cover = new Int32Array(n).fill(-1);
    ss.forEach((s, k) => { for (const c of s.cells) if (c >= 0 && c < n) cover[c] = k; });
    const bloomed = new Uint8Array(bs.length), budCover = new Int32Array(n).fill(-1);
    bs.forEach((b, k) => { for (const c of b.cells) if (c >= 0 && c < n) budCover[c] = k; });
    const filled = new Uint8Array(wl.length), wellCover = new Int32Array(n).fill(-1);
    wl.forEach((o, k) => { for (const c of o.cells) if (c >= 0 && c < n) wellCover[c] = k; });
    // the deliveries of the wells filled so far, of one material or of all
    const poured = code => wl.reduce((a, o, k) => a + (filled[k] && (code === null || o.material === code) ? o.count : 0), 0);
    let spring = false, last = null;
    for (;;) {
      const first = level.tray.map((_, c) => Math.min(Infinity, ...ls.filter((l, i) => !open[i] && l.column === c).map(l => l.depth)));
      const free = new Set();level.tray.forEach((stack, c) => stack.forEach((p, k) => { if (k < first[c]) free.add(level.pods[p].color); }));
      // a seed's capsule may be had once its parent may (17 §8 «Bloom Семечко»): it is planted before every closed latch
      for (const s of level.seeds || []) if (level.tray.some((stack, c) => { const k = stack.indexOf(s.parent); return k >= 0 && k < first[c]; })) free.add(level.pods[s.child].color);
      const pass = i => (cover[i] < 0 || opened[cover[i]]) && (budCover[i] < 0 || bloomed[budCover[i]]) && (wellCover[i] < 0 || filled[wellCover[i]]) && (grid[i] === '.' || sites.has(i) || (CHANNELS.includes(grid[i]) && grid[i] !== '.' && grid[i] !== '#' && free.has(grid[i])));
      const seen = new Uint8Array(n), q = [];
      const sources = ch && spring ? [...entries, ...ch.exits.map(e => e.cell)] : entries;
      for (const e of sources) if (e >= 0 && e < n && pass(e) && !seen[e]) { seen[e] = 1; q.push(e); }
      while (q.length) { const i = q.pop(), x = i % w;
        for (const j of [i - w, i + w, x > 0 ? i - 1 : -1, x < w - 1 ? i + 1 : -1]) if (j >= 0 && j < n && !seen[j] && pass(j)) { seen[j] = 1; q.push(j); } }
      let changed = false; last = seen;
      ls.forEach((l, i) => { if (!open[i] && seen[l.key]) { open[i] = 1; changed = true; } });
      if (ch && !spring && seen[ch.spring]) { spring = true; changed = true; }
      const beside = i => { const x = i % w; return [i - w, i + w, x > 0 ? i - 1 : -1, x < w - 1 ? i + 1 : -1].some(j => j >= 0 && j < n && seen[j]); };
      wl.forEach((o, k) => { if (!filled[k] && free.has(o.material) && o.cells.some(beside)) { filled[k] = 1; changed = true; } });
      // a flooded cell is never under a closed shutter, so it counts as clearable work of its material
      ss.forEach((s, k) => { if (opened[k]) return; let got = poured(s.material); for (let i = 0; i < n; i++) if (seen[i] && grid[i] === s.material) got++;
        if (got >= s.count) { opened[k] = 1; changed = true; } });
      // a flooded colour cell is never under a closed bud or shutter, so it counts as clearable work of any material
      if (bs.length) { let got = poured(null); for (let i = 0; i < n; i++) if (seen[i] && grid[i] !== '.' && grid[i] !== '#') got++;
        bs.forEach((b, k) => { if (!bloomed[k] && got >= b.count) { bloomed[k] = 1; changed = true; } }); }
      if (!changed) break;
    }
    // the repair's count (17 §8): the flooded cells of its material at the fixed point
    let repair = true;
    if (level.repair) { let got = poured(level.repair.material); for (let i = 0; i < n; i++) if (last[i] && grid[i] === level.repair.material) got++; repair = got >= level.repair.count; }
    return { latches: ls.map((_, i) => i).filter(i => !open[i]), shutters: ss.map((_, k) => k).filter(k => !opened[k]), buds: bs.map((_, k) => k).filter(k => !bloomed[k]), wells: wl.map((_, k) => k).filter(k => !filled[k]), spring, repair };
  }
  // the columns blocked at the start: a latch at depth 0 whose key the start board does not reach
  function startBlocked(level) {
    const s = { level, meta: prepare(level), board: prepare(level).board.slice(), _reach: null };
    const d = reach(s).distance;return new Set((level.latches || []).filter(l => l.depth === 0 && !(d[l.key] > 0)).map(l => l.column)).size;
  }

  function assertAccounting(state,allowReturning=false) {
    const cells = new Array(CHANNELS.length).fill(0), pods = cells.slice();
    for (const c of state.board) if (c >= 0) cells[c]++;
    if (state.well) state.well.forEach((k, i) => { cells[state.meta.wells[i].material] += k; });
    state.remaining.forEach((n, p) => pods[state.meta.colours[p]] += n);
    if (cells.some((n, c) => n !== pods[c])) throw new Error('Work was created or lost.');
    const live = queued(state); // full tray, not only the exposed heads
    live.push(...Array.from(state.slots).filter(p => p >= 0));
    if(new Set(live).size!==live.length||live.some(p=>state.remaining[p]<0||state.remaining[p]===0&&(!state.slots.includes(p)||(!allowReturning&&state.meta.groups[p].every(q=>state.remaining[q]===0))))||state.remaining.some((n,p)=>n>0&&!live.includes(p)))throw new Error('Pod location invariant failed.');
    return true;
  }

  return { CHANNELS, CAPACITY, OPEN, WALL, HIDDEN, openCell, routeLength, lend, targetsByColour, revealCells, syncCells, known, blockAt, openLatches, syncLatches, blockedColumns, latchKeysBlocked, objectsBlocked,
    openShutters, syncShutters, shutterLeft, shutAt, openBuds, syncBuds, budLeft, budAt, wellAt, targetColour, wellLeft, workLeft, deliver, syncWells, repairPlace, syncRepair, repairLeft, repairDue, broken, channelChoices, readyChannel, syncChannel, rideOf, ripeSeed, ripen, plantChoices, plant, firstOf, launch, queued, create, clone, reach, routeTo, bridgeChoices, topPods,
    legal, check, canTap, compactSlots, step, signature, observation, view, queueEmpty, validate, assertAccounting, settle };
});
