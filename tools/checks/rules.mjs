// The parts of run.mjs that decide something, apart from it so rules.test.mjs can hold them.

// Which groups a changed file can reach. The first match counts; a file no line names reaches every group, so a new folder is
// never left unchecked by mistake. The content group (seconds long) also reads every record of sources and licences.
const ALL = null;
const SCREENS = ['content', 'client', 'check', 'preview'];
const REACH = [
  [/^core\/tests\/Bloomlings\.(Core|Solver)\.Tests\//, ['core', 'js', 'client', 'check']],
  [/^core\/tests\/Bloomlings\.Content\.Tests\//, ['content']],
  [/^core\/tests\/Bloomlings\.Generator\.Tests\//, ['generator', 'check', 'preview']],
  [/^core\/tests\/Bloomlings\.Pipeline\.Tests\//, ['pipeline', 'replays']],
  [/^core\//, ALL],
  [/^content\/game\/rounds\//, ['replays', 'pipeline', 'core', 'content', 'js', 'client', 'check', 'preview']],
  [/^content\/rounds\/.*\.(md|png|jpg|jpeg|svg|html|zip)$/, ['js', 'content']],
  [/^content\/rounds\//, ['js', 'core', 'content']],
  [/^tools\/rounds\//, ['js', 'core']],
  [/^content\/events\//, ['js', 'content', 'client', 'preview', 'check']],
  // The replays read core/ and content/game/rounds/ alone.
  [/^content\//, ['pipeline', 'core', 'content', 'generator', 'js', 'client', 'check', 'preview']],
  [/^tools\/checks\//, ['js']],
  [/^tools\//, SCREENS],
  [/^client\/ProjectSettings\/|^client\/Packages\//, ['content', 'client']],
  [/^(client|playtest)\/(?!.*\.md$)/, SCREENS],
  [/^backend\//, ['js', 'client', 'check', 'preview']],
  // A contract's schema is read by the rules' tests; its text only by the client's (analytics-events.md) and the records'.
  [/^specs\/[^/]+\/contracts\/(?!.*\.md$)/, ['content', 'pipeline', 'core', 'js', 'client']],
  [/^(specs|product|\.claude|\.github|\.specify)\/|^[^/]+\.md$|^(client|playtest)\/.*\.md$/, ['content', 'client']],
];

export function groupsFor(files, groups) {
  const chosen = new Set();
  for (const file of files) {
    const hit = REACH.find(([pattern]) => pattern.test(file));
    for (const g of hit?.[1] ?? groups) chosen.add(g);
  }
  return new Set(groups.filter(g => chosen.has(g)));
}

const unescape = s => s.replace(/&#x([0-9A-Fa-f]+);/g, (_, h) => String.fromCodePoint(parseInt(h, 16))).replace(/&lt;/g, '<').replace(/&gt;/g, '>').replace(/&quot;/g, '"').replace(/&apos;/g, "'").replace(/&amp;/g, '&');

export function parseTrx(xml) {
  return [...xml.matchAll(/<UnitTestResult\b[^>]*>/g)].map(([tag]) => ({
    name: unescape(tag.match(/\btestName="([^"]*)"/)[1]),
    outcome: tag.match(/\boutcome="([^"]*)"/)?.[1] ?? 'Failed',
  }));
}

// A line of the preview, without the phone's shape and the coordinates, and how often it came: one screen may keep the small
// buttons it is known for, but not get another one.
export function previewFailures(lines) {
  const counts = {};
  for (const line of lines) {
    const key = line.replace(/^FAIL /, '').replace(/ (16x9|19\.5x9|21x9):/, ':').replace(/\[[-\d., x]+\]/g, '[..]').trim();
    counts[key] = (counts[key] ?? 0) + 1;
  }
  return counts;
}

export function newFailures(counted, known) {
  return Object.entries(counted).filter(([k, n]) => n > (known[k] ?? 0)).map(([k, n]) => known[k] ? `${k} (${n} times, known ${known[k]})` : `${k} (${n} times)`);
}
