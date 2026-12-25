import test from 'node:test';
import assert from 'node:assert/strict';
import { groupsFor, newFailures, parseTrx, previewFailures } from './rules.mjs';

const GROUPS = ['replays', 'pipeline', 'core', 'content', 'generator', 'client', 'js', 'check', 'preview'];
const reach = (...files) => [...groupsFor(files, GROUPS)];

test('the rules, the levels and a file nobody names reach everything', () => {
  assert.deepEqual(reach('core/src/Bloomlings.Core/Rounds/RoundRules.cs'), GROUPS);
  assert.deepEqual(reach('something/new.txt'), GROUPS);
  assert.ok(reach('content/game/rounds/levels/L0001.json').includes('replays'));
  assert.ok(reach('core/tests/Bloomlings.Pipeline.Tests/Rounds/RoundConformanceTests.cs').includes('replays'));
});

test('a screen leaves the replays out and runs every check of the screens', () => {
  for (const file of ['playtest/design/BloomPassScreen.cs', 'client/Assets/Bloomlings/UI/Design/BloomPassLook.cs', 'client/Assets/Bloomlings/Art/Decor/Resources/Decor/a.png', 'tools/bloom-pass/recolour_cards.py'])
    assert.deepEqual(reach(file), ['content', 'client', 'check', 'preview'], file);
});

test('the round tools run the reference engine\'s tests and the port\'s', () => {
  assert.deepEqual(reach('tools/rounds/engine/engine.cjs'), ['core', 'js']);
});

test('a contract\'s schema reaches the rules, its text does not', () => {
  assert.ok(reach('specs/006-round-levels-in-game/contracts/round-level.schema.json').includes('pipeline'));
  assert.deepEqual(reach('specs/005-reference-look/contracts/look.md'), ['content', 'client']);
});

test('several files together reach all that each of them does', () => {
  assert.deepEqual(reach('CLAUDE.md', 'tools/rounds/levels.mjs'), ['core', 'content', 'client', 'js']);
  assert.deepEqual(reach(), []);
});

test('a result file is read with its names unescaped', () => {
  const xml = '<UnitTestResult testId="1" testName="Level(&quot;a&amp;b&quot;)" outcome="Failed" /><UnitTestResult outcome="Passed" testName="B">';
  assert.deepEqual(parseTrx(xml), [{ name: 'Level("a&b")', outcome: 'Failed' }, { name: 'B', outcome: 'Passed' }]);
});

test('a known screen may keep its small buttons but not get another', () => {
  const line = (shape, x) => `FAIL 19-settings ${shape}: touch target [${x},529 100x132] is smaller than 125 px`;
  const counted = previewFailures([line('16x9', 272), line('19.5x9', 386)]);
  const key = '19-settings: touch target [..] is smaller than 125 px';
  assert.deepEqual(counted, { [key]: 2 });
  assert.deepEqual(newFailures(counted, { [key]: 2 }), []);
  assert.equal(newFailures(counted, { [key]: 1 }).length, 1);
  assert.equal(newFailures(counted, {}).length, 1);
});
