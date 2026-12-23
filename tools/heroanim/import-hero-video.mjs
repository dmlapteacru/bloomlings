// The owner's hero videos (pilot 2026-12-09): each look of hero-video.json is cut from its recording into clips, the
// solid background keyed out (alpha by how much bluer a pixel is than its red and green; the edge colour unmixed from the
// background, the blue spill removed), every frame cropped to its figure and written as an 8-bit palette PNG with one
// palette for the whole look (so no colour flickers between frames), into playtest/herovideo/. The kit's frame table
// (client/Assets/Bloomlings/UI/Design/HeroVideoData.cs) is generated beside them.
// Another config (--config) names its own frame folder, frame prefix, table and class (the Home team's skin takes,
// tools/home-team/takes.json): a look may key out a green background (key.channel), feather where the take's frame cuts
// the figure off (key.feather, pixels of the source), cut a clip from several segments ([[from, to], ...]), give the
// Home Pose's frame (pose), and let a clip's ends fade longer (fadeIn, fadeOut seconds) where they are not the pose.
// key.ratio [opaque, clear] keys by the key colour's share of the pixel's brightness instead (the key channel over the
// others, divided by the key channel), so the background's own shadows and darker corners go clear with it; key.bleed
// paints the half-clear edge with the figure's own colours from its opaque inside, that many pixels out, instead of the
// colour unmixed from the background (the owner's word of 2026-12-17: the takes' dark outlines showed in motion).
// --win cuts the config's "win" part instead: only each look's pose and its Joy, larger (win.height tall in the pose, never
// over the take's own size), their edge smoothed (win.soften), under their own prefix and table, for the level's dark
// finale, where the hero stands about twice as tall as on Home (the owner's word of 2026-12-23).
// --jobs N works on N looks at a time (each a process of its own; the files and the table are the same).
//   node tools/heroanim/import-hero-video.mjs [--config <file>] [--win] [--jobs N] [--review]
import fs from 'node:fs';
import path from 'node:path';
import os from 'node:os';
import {execFile, execFileSync} from 'node:child_process';
import {promisify} from 'node:util';
import {createHash} from 'node:crypto';
import {fileURLToPath} from 'node:url';
import {PNG} from 'pngjs';
import {palette, indexed, writePng8} from './png8.mjs';

const here = path.dirname(fileURLToPath(import.meta.url)), repo = path.resolve(here, '../..');
const configAt = process.argv.indexOf('--config');
const configFile = configAt >= 0 ? path.resolve(process.argv[configAt + 1]) : path.join(here, 'hero-video.json');
const config = JSON.parse(fs.readFileSync(configFile));
const argOf = name => { const i = process.argv.indexOf(name); return i >= 0 ? process.argv[i + 1] : null; };
const win = process.argv.includes('--win') ? config.win : null, jobs = Math.max(1, +(argOf('--jobs') ?? 1)), one = argOf('--look');
if (process.argv.includes('--win') && !win) throw Error('The config has no "win" part');
const inTake = config.prefix;
if (win) Object.assign(config, {table: win.table, className: win.className, prefix: win.prefix});
const outDir = path.join(repo, config.out ?? 'playtest/herovideo');
const tableFile = path.join(repo, config.table ?? 'client/Assets/Bloomlings/UI/Design/HeroVideoData.cs');
const className = config.className ?? 'HeroVideo';
// This config's frames only: its prefix's, or (with none) every frame but those of the prefixes it keeps.
const owns = f => config.prefix ? f.startsWith(config.prefix) : !(config.keep ?? []).some(k => f.startsWith(k));
const range = (a, b) => Array.from({length: b - a + 1}, (_, i) => a + i);
// A clip from a take of its own (clip.source) has its frames numbered from its offset on (below).
const framesOf = c => (c.segments ? c.segments.flatMap(([a, b]) => range(a, b)) : range(c.from, c.to)).map(n => n + (c.offset ?? 0));
const sha = b => createHash('sha256').update(b).digest('hex');
const review = process.argv.includes('--review');
fs.mkdirSync(outDir, {recursive: true});
if (!one) for (const f of fs.readdirSync(outDir)) if ((f.endsWith('.png') || f.endsWith('.webp')) && owns(f)) fs.rmSync(path.join(outDir, f));

const looks = [];
if (jobs > 1 && !one) {
  // Each look in a process of its own, its row of the table read back from a file.
  const rows = fs.mkdtempSync(path.join(os.tmpdir(), 'herorows-')), run = promisify(execFile), queue = [...config.looks];
  const row = look => path.join(rows, look.id + '.json');
  await Promise.all(Array.from({length: jobs}, async () => {
    for (let look = queue.shift(); look; look = queue.shift()) {
      const args = [fileURLToPath(import.meta.url), '--config', configFile, '--look', look.id, '--row', row(look)];
      const {stdout, stderr} = await run(process.execPath, [...args, ...(win ? ['--win'] : []), ...(review ? ['--review'] : [])]);
      process.stdout.write(stdout + stderr);
    }
  }));
  for (const look of config.looks) {
    const done = JSON.parse(fs.readFileSync(row(look)));
    looks.push({...done, names: new Map(done.names)});
  }
  fs.rmSync(rows, {recursive: true});
}
for (const look of jobs > 1 && !one ? [] : config.looks.filter(l => !one || l.id === one)) {
  // A clip may come from a take of its own (clip.source and clip.sha256: the same framing, starting on the look's pose, as
  // a smoother redo of one action); its frames are numbered from 1000 × that take's place among the look's sources.
  // A look processed by tools/home-team/preprocess.py (its "preprocess" key: in-betweens for a take of 12 motion samples a
  // second, the actions' ends brought to the pose) is cut from its processed take, lossless and still on its key colour,
  // with the manifest's clips and pose unless the look names its own.
  let main = {file: look.source, sha256: look.sha256};
  if (look.preprocess) {
    if (sha(fs.readFileSync(path.join(repo, look.source))) !== look.sha256) throw Error('Source changed: ' + look.source);
    const manifestFile = path.join(repo, 'content/work/home-team', look.id, 'manifest.json');
    if (!fs.existsSync(manifestFile)) throw Error(`${look.id}: run python3 tools/home-team/preprocess.py --only ${look.id} first`);
    const manifest = JSON.parse(fs.readFileSync(manifestFile));
    if (manifest.source.sha256 !== look.sha256) throw Error(`${look.id}: its processed take is of another source; run preprocess.py again`);
    main = {file: manifest.processed.file, sha256: manifest.processed.sha256};
    look.clips = look.clips ?? manifest.clips;
    look.pose = look.pose ?? manifest.pose;
  }
  if (win) {
    // Its Joy and pose alone, as tall as the win stands it where the take has the pixels.
    const small = heightInTable(look.id);
    look.scale = Math.min(1, win.height / small * look.scale);
    look.clips = look.clips.filter(c => c.name === 'Joy');
    look.quality = win.quality ?? look.quality;
    look.id = win.prefix + look.id.slice(inTake.length);
  }
  const sources = [main];
  for (const c of look.clips) {
    if (!c.source) continue;
    if (!sources.some(s => s.file === c.source)) sources.push({file: c.source, sha256: c.sha256});
    c.offset = 1000 * sources.findIndex(s => s.file === c.source);
  }
  const tmps = sources.map(({file, sha256}) => {
    const source = path.join(repo, file);
    if (sha(fs.readFileSync(source)) !== sha256) throw Error('Source changed: ' + file);
    const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'herovideo-'));
    // Scaled once by ffmpeg (Lanczos), keyed after.
    const probe = execFileSync('ffprobe', ['-v', 'error', '-select_streams', 'v:0', '-show_entries', 'stream=width', '-of', 'csv=p=0', source]).toString().trim();
    const width = Math.round(+probe * look.scale / 2) * 2;
    execFileSync('ffmpeg', ['-v', 'error', '-i', source, '-vf', `scale=${width}:-2:flags=lanczos`, path.join(tmp, '%04d.png')]);
    return tmp;
  });
  const used = [...new Set([...look.clips.flatMap(framesOf), ...(look.pose ? [look.pose] : [])])].sort((a, b) => a - b);
  const [br, bg, bb] = look.key.background, solid = look.key.solid, clear = look.key.clear;
  const green = look.key.channel === 'green', feather = Math.max(0, (look.key.feather ?? 0) * look.scale);
  const ratio = look.key.ratio ?? null, bleedPx = look.key.bleed ?? 0;
  const frames = new Map();
  for (const n of used) {
    const src = PNG.sync.read(fs.readFileSync(path.join(tmps[Math.floor(n / 1000)], String(n % 1000).padStart(4, '0') + '.png')));
    const {width: W, height: H} = src, out = new PNG({width: W, height: H});
    for (let i = 0; i < W * H * 4; i += 4) {
      const r = src.data[i], g = src.data[i + 1], b = src.data[i + 2];
      const d = green ? g - Math.max(r, b) : b - Math.max(r, g);
      let a = ratio
        ? Math.min(1, Math.max(0, (ratio[1] - d / ((green ? g : b) + 15)) / (ratio[1] - ratio[0])))
        : Math.min(1, Math.max(0, (clear - d) / (clear - solid)));
      if (a <= 0.01) continue;
      // Unmix the background from the edge, then take off what spill of the key's colour is left.
      let fr = (r - (1 - a) * br) / a, fg = (g - (1 - a) * bg) / a, fb = (b - (1 - a) * bb) / a;
      fr = Math.min(255, Math.max(0, fr)); fg = Math.min(255, Math.max(0, fg)); fb = Math.min(255, Math.max(0, fb));
      if (green) fg = Math.min(fg, Math.max(fr, fb)); else fb = Math.min(fb, Math.max(fr, fg));
      // A figure cut off by the frame's edge (a jump out of the take's top) fades out toward it.
      if (feather > 0) {
        const p = i / 4, x = p % W, y = (p - x) / W;
        const edge = Math.min(x, y, W - 1 - x, H - 1 - y);
        if (edge < feather) { const t = edge / feather; a *= t * t * (3 - 2 * t); }
      }
      if (a <= 0.01) continue;
      out.data[i] = Math.round(fr); out.data[i + 1] = Math.round(fg); out.data[i + 2] = Math.round(fb); out.data[i + 3] = Math.round(a * 255);
    }
    dropSpecks(out);
    if (bleedPx > 0) bleed(out, bleedPx, 2, !!win?.soften);
    if (win?.soften) soften(out, win.soften);
    frames.set(n, out);
  }
  for (const tmp of tmps) fs.rmSync(tmp, {recursive: true});
  // The figure's feet, height and middle from the first idle frame: where the game stands it.
  const idle = look.clips.find(c => c.loop) ?? look.clips[0];
  const first = bounds(frames.get(look.pose ?? idle.from));
  const crops = new Map();
  for (const [n, p] of frames) {
    const b = bounds(p);
    if (!b) throw Error(look.id + ' frame ' + n + ' is empty');
    if (b.left === 0 || b.top === 0 || b.right === p.width - 1 || b.bottom === p.height - 1) console.warn('WARN ' + look.id + ' frame ' + n + ' touches the edge');
    const l = Math.max(0, b.left - 1), t = Math.max(0, b.top - 1), r = Math.min(p.width - 1, b.right + 1), btm = Math.min(p.height - 1, b.bottom + 1);
    const crop = new PNG({width: r - l + 1, height: btm - t + 1});
    PNG.bitblt(p, crop, l, t, crop.width, crop.height, 0, 0);
    crops.set(n, {png: crop, x: l, y: t});
  }
  // An 8-bit palette PNG a frame (one palette for the look), or with look.format "webp" a lossy WebP in full colour at
  // look.quality (the alpha kept lossless), which the game reads by the frame's name alone as well.
  const webp = look.format === 'webp';
  const pal = webp ? null : palette([...crops.values()].map(c => c.png));
  const work = webp ? fs.mkdtempSync(path.join(os.tmpdir(), 'herowebp-')) : null;
  let bytes = 0;
  const names = new Map();
  for (const [n, c] of crops) {
    const name = `${look.id}-${String(n).padStart(3, '0')}`;
    let file;
    if (webp) {
      const png = path.join(work, name + '.png'), out = path.join(work, name + '.webp');
      fs.writeFileSync(png, PNG.sync.write(c.png));
      execFileSync('ffmpeg', ['-v', 'error', '-y', '-i', png, '-c:v', 'libwebp', '-lossless', '0', '-quality', String(look.quality ?? 85),
        '-compression_level', '6', '-pix_fmt', 'yuva420p', out]);
      file = fs.readFileSync(out);
    } else {
      file = writePng8(c.png.width, c.png.height, indexed(c.png, pal), pal);
    }
    fs.writeFileSync(path.join(outDir, name + (webp ? '.webp' : '.png')), file);
    bytes += file.length;
    names.set(n, {name, x: c.x, y: c.y, w: c.png.width, h: c.png.height});
  }
  if (work) fs.rmSync(work, {recursive: true});
  if (review) {
    const dir = path.join(repo, 'content/work/herovideo/review');
    fs.mkdirSync(dir, {recursive: true});
    for (const [n, p] of frames) if (n % 6 === 1) fs.writeFileSync(path.join(dir, `${look.id}-${n}.png`), PNG.sync.write(p));
  }
  looks.push({look, names, feet: first.bottom + 1, height: first.bottom + 1 - first.top, center: (first.left + first.right + 1) / 2});
  console.log(`${look.id}: ${crops.size} frames, ${(bytes / 1e6).toFixed(2)} MB, decoded ${([...crops.values()].reduce((s, c) => s + c.png.width * c.png.height, 0) / 1048576).toFixed(1)} MiB`);
}
if (one) fs.writeFileSync(argOf('--row'), JSON.stringify({...looks[0], names: [...looks[0].names]}));
else fs.writeFileSync(tableFile, csharp(looks));

// A look's pose height in the frames' own table (the Home size), which its scale made.
function heightInTable(id) {
  const table = fs.readFileSync(path.join(repo, win.of), 'utf8');
  const m = table.match(new RegExp(`HeroVideoLook\\("${id}", [\\w.]+, \\d+, \\d+, (\\d+)`));
  if (!m) throw Error(id + ' is not in ' + win.of);
  return +m[1];
}

// The edge smoothed: the alpha blurred by a Gaussian of <sigma> pixels and steepened again about its middle, a little to the
// inside, so the key's stair steps (the take's colour is half its size) come out as one soft line. The colours stay.
function soften(p, sigma) {
  const W = p.width, H = p.height, d = p.data, R = Math.ceil(sigma * 3);
  const k = Array.from({length: 2 * R + 1}, (_, i) => Math.exp(-((i - R) ** 2) / (2 * sigma * sigma))), sum = k.reduce((a, b) => a + b);
  let a = new Float32Array(W * H), b = new Float32Array(W * H);
  for (let i = 0; i < W * H; i++) a[i] = d[i * 4 + 3];
  for (const step of [1, W]) {
    for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
      const at = step === 1 ? x : y, last = step === 1 ? W - 1 : H - 1, i = y * W + x;
      let v = 0;
      for (let q = -R; q <= R; q++) v += k[q + R] * a[i + (Math.min(last, Math.max(0, at + q)) - at) * step];
      b[i] = v / sum;
    }
    [a, b] = [b, a];
  }
  for (let i = 0; i < W * H; i++) {
    const t = Math.min(1, Math.max(0, (a[i] / 255 - 0.3) / 0.6)), v = Math.round(t * t * (3 - 2 * t) * 255);
    d[i * 4 + 3] = v;
    if (v === 0) d.fill(0, i * 4, i * 4 + 4);
  }
}

function bounds(p) {
  let left = p.width, top = p.height, right = -1, bottom = -1;
  for (let y = 0; y < p.height; y++) for (let x = 0; x < p.width; x++) if (p.data[(y * p.width + x) * 4 + 3] > 2) {
    if (x < left) left = x; if (x > right) right = x; if (y < top) top = y; if (y > bottom) bottom = y;
  }
  return right < 0 ? null : {left, top, right, bottom};
}

// The half-clear edge and the opaque rim take the colours of the figure's inside, <inset> pixels in from the rim, ring by
// ring outward (the average of the known neighbours), so no background colour or shadow is left mixed into them; the
// alpha stays. With <outside> the clear pixels round the figure take its colours too, for an edge smoothed after.
function bleed(p, radius, inset = 2, outside = false) {
  const W = p.width, H = p.height, d = p.data;
  let known = new Uint8Array(W * H);
  for (let i = 0; i < W * H; i++) if (d[i * 4 + 3] >= 240) known[i] = 1;
  // The opaque rim still holds some background: the colours come from <inset> pixels further in.
  for (let it = 0; it < inset; it++) {
    const kept = new Uint8Array(W * H);
    for (let y = 1; y < H - 1; y++) for (let x = 1; x < W - 1; x++) {
      const i = y * W + x;
      kept[i] = known[i] & known[i - 1] & known[i + 1] & known[i - W] & known[i + W] & known[i - W - 1] & known[i - W + 1] & known[i + W - 1] & known[i + W + 1];
    }
    known = kept;
  }
  radius += inset;
  for (let it = 0; it < radius; it++) {
    const add = [];
    for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
      const i = y * W + x;
      if (known[i] || (d[i * 4 + 3] === 0 && !outside)) continue;
      let r = 0, g = 0, b = 0, n = 0;
      for (let dy = -1; dy <= 1; dy++) for (let dx = -1; dx <= 1; dx++) {
        const xx = x + dx, yy = y + dy;
        if (xx < 0 || yy < 0 || xx >= W || yy >= H) continue;
        const j = yy * W + xx;
        if (!known[j]) continue;
        r += d[j * 4]; g += d[j * 4 + 1]; b += d[j * 4 + 2]; n++;
      }
      if (n) add.push(i, r / n, g / n, b / n);
    }
    for (let k = 0; k < add.length; k += 4) {
      const i = add[k];
      d[i * 4] = Math.round(add[k + 1]); d[i * 4 + 1] = Math.round(add[k + 2]); d[i * 4 + 2] = Math.round(add[k + 3]);
      known[i] = 1;
    }
  }
}

// Small islands of keying noise (under 40 pixels) are cleared; the figure and its hearts stay.
function dropSpecks(p) {
  const W = p.width, H = p.height, seen = new Uint8Array(W * H), stack = [];
  for (let s = 0; s < W * H; s++) {
    if (seen[s] || p.data[s * 4 + 3] <= 2) continue;
    const part = [];
    stack.push(s); seen[s] = 1;
    while (stack.length) {
      const q = stack.pop(); part.push(q);
      const x = q % W, y = (q - x) / W;
      for (const [dx, dy] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) {
        const nx = x + dx, ny = y + dy, k = ny * W + nx;
        if (nx < 0 || ny < 0 || nx >= W || ny >= H || seen[k] || p.data[k * 4 + 3] <= 2) continue;
        seen[k] = 1; stack.push(k);
      }
    }
    if (part.length < 40) for (const q of part) p.data.fill(0, q * 4, q * 4 + 4);
  }
}

function csharp(all) {
  const lines = [];
  const from = path.relative(repo, configFile).split(path.sep).join('/');
  lines.push(`// <auto-generated> by tools/heroanim/import-hero-video.mjs from ${from}. Do not edit.</auto-generated>`);
  lines.push('namespace Bloomlings.Client.UI.Design');
  lines.push('{');
  lines.push(`    public static partial class ${className}`);
  lines.push('    {');
  lines.push('        private static readonly HeroVideoLook[] Data =');
  lines.push('        {');
  for (const {look, names, feet, height, center} of all) {
    const frame = n => { const f = names.get(n); return `new HeroVideoFrame("${f.name}", ${f.x}, ${f.y}, ${f.w}, ${f.h})`; };
    lines.push(`            new HeroVideoLook("${look.id}", Bloomlings.Core.Variants.Family.${look.family}, ${look.fps}, ${feet}, ${height}, ${center.toFixed(1)}f, new[]`);
    lines.push('            {');
    const loop = look.clips.find(k => k.loop);
    for (const c of look.clips) {
      const frames = framesOf(c).map(frame);
      const fades = (c.fadeIn ? `, fadeIn: ${c.fadeIn}f` : '') + (c.fadeOut ? `, fadeOut: ${c.fadeOut}f` : '');
      lines.push(`                new HeroVideoClip(HeroVideoAction.${c.name}, ${c.loop || !loop ? -1 : c.returnAt - loop.from}, new[]`);
      lines.push('                {');
      for (let i = 0; i < frames.length; i += 3) lines.push('                    ' + frames.slice(i, i + 3).join(', ') + ',');
      lines.push(`                }${fades}),`);
    }
    lines.push(look.pose ? `            }, pose: ${frame(look.pose)}),` : '            }),');
  }
  lines.push('        };');
  lines.push('    }');
  lines.push('}');
  return lines.join('\n') + '\n';
}
