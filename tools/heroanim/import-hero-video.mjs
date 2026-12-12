// The owner's hero videos (pilot 2026-12-09): each look of hero-video.json is cut from its recording into clips, the
// solid background keyed out (alpha by how much bluer a pixel is than its red and green; the edge colour unmixed from the
// background, the blue spill removed), every frame cropped to its figure and written as an 8-bit palette PNG with one
// palette for the whole look (so no colour flickers between frames), into playtest/herovideo/. The kit's frame table
// (client/Assets/Bloomlings/UI/Design/HeroVideoData.cs) is generated beside them.
//   node tools/heroanim/import-hero-video.mjs [--review]
import fs from 'node:fs';
import path from 'node:path';
import os from 'node:os';
import {execFileSync} from 'node:child_process';
import {createHash} from 'node:crypto';
import {fileURLToPath} from 'node:url';
import {PNG} from 'pngjs';
import {palette, indexed, writePng8} from './png8.mjs';

const here = path.dirname(fileURLToPath(import.meta.url)), repo = path.resolve(here, '../..');
const config = JSON.parse(fs.readFileSync(path.join(here, 'hero-video.json')));
const outDir = path.join(repo, 'playtest/herovideo');
const sha = b => createHash('sha256').update(b).digest('hex');
const review = process.argv.includes('--review');
fs.mkdirSync(outDir, {recursive: true});
for (const f of fs.readdirSync(outDir)) if (f.endsWith('.png')) fs.rmSync(path.join(outDir, f));

const looks = [];
for (const look of config.looks) {
  const source = path.join(repo, look.source);
  if (sha(fs.readFileSync(source)) !== look.sha256) throw Error('Source changed: ' + look.source);
  const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'herovideo-'));
  // Scaled once by ffmpeg (Lanczos), keyed after.
  const probe = execFileSync('ffprobe', ['-v', 'error', '-select_streams', 'v:0', '-show_entries', 'stream=width', '-of', 'csv=p=0', source]).toString().trim();
  const width = Math.round(+probe * look.scale / 2) * 2;
  execFileSync('ffmpeg', ['-v', 'error', '-i', source, '-vf', `scale=${width}:-2:flags=lanczos`, path.join(tmp, '%04d.png')]);
  const used = [...new Set(look.clips.flatMap(c => Array.from({length: c.to - c.from + 1}, (_, i) => c.from + i)))].sort((a, b) => a - b);
  const [br, bg, bb] = look.key.background, solid = look.key.solid, clear = look.key.clear;
  const frames = new Map();
  for (const n of used) {
    const src = PNG.sync.read(fs.readFileSync(path.join(tmp, String(n).padStart(4, '0') + '.png')));
    const {width: W, height: H} = src, out = new PNG({width: W, height: H});
    for (let i = 0; i < W * H * 4; i += 4) {
      const r = src.data[i], g = src.data[i + 1], b = src.data[i + 2];
      const d = b - Math.max(r, g);
      const a = Math.min(1, Math.max(0, (clear - d) / (clear - solid)));
      if (a <= 0.01) continue;
      // Unmix the background from the edge, then take off what blue spill is left.
      let fr = (r - (1 - a) * br) / a, fg = (g - (1 - a) * bg) / a, fb = (b - (1 - a) * bb) / a;
      fr = Math.min(255, Math.max(0, fr)); fg = Math.min(255, Math.max(0, fg)); fb = Math.min(255, Math.max(0, fb));
      fb = Math.min(fb, Math.max(fr, fg));
      out.data[i] = Math.round(fr); out.data[i + 1] = Math.round(fg); out.data[i + 2] = Math.round(fb); out.data[i + 3] = Math.round(a * 255);
    }
    dropSpecks(out);
    frames.set(n, out);
  }
  fs.rmSync(tmp, {recursive: true});
  // The figure's feet, height and middle from the first idle frame: where the game stands it.
  const idle = look.clips.find(c => c.loop) ?? look.clips[0];
  const first = bounds(frames.get(idle.from));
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
  const pal = palette([...crops.values()].map(c => c.png));
  let bytes = 0;
  const names = new Map();
  for (const [n, c] of crops) {
    const name = `${look.id}-${String(n).padStart(3, '0')}`;
    const file = writePng8(c.png.width, c.png.height, indexed(c.png, pal), pal);
    fs.writeFileSync(path.join(outDir, name + '.png'), file);
    bytes += file.length;
    names.set(n, {name, x: c.x, y: c.y, w: c.png.width, h: c.png.height});
  }
  if (review) {
    const dir = path.join(repo, 'content/work/herovideo/review');
    fs.mkdirSync(dir, {recursive: true});
    for (const [n, p] of frames) if (n % 6 === 1) fs.writeFileSync(path.join(dir, `${look.id}-${n}.png`), PNG.sync.write(p));
  }
  looks.push({look, names, feet: first.bottom + 1, height: first.bottom + 1 - first.top, center: (first.left + first.right + 1) / 2});
  console.log(`${look.id}: ${crops.size} frames, ${(bytes / 1e6).toFixed(2)} MB, decoded ${([...crops.values()].reduce((s, c) => s + c.png.width * c.png.height, 0) / 1048576).toFixed(1)} MiB`);
}
fs.writeFileSync(path.join(repo, 'client/Assets/Bloomlings/UI/Design/HeroVideoData.cs'), csharp(looks));

function bounds(p) {
  let left = p.width, top = p.height, right = -1, bottom = -1;
  for (let y = 0; y < p.height; y++) for (let x = 0; x < p.width; x++) if (p.data[(y * p.width + x) * 4 + 3] > 2) {
    if (x < left) left = x; if (x > right) right = x; if (y < top) top = y; if (y > bottom) bottom = y;
  }
  return right < 0 ? null : {left, top, right, bottom};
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
  lines.push('// <auto-generated> by tools/heroanim/import-hero-video.mjs from tools/heroanim/hero-video.json. Do not edit.</auto-generated>');
  lines.push('namespace Bloomlings.Client.UI.Design');
  lines.push('{');
  lines.push('    public static partial class HeroVideo');
  lines.push('    {');
  lines.push('        private static readonly HeroVideoLook[] Data =');
  lines.push('        {');
  for (const {look, names, feet, height, center} of all) {
    lines.push(`            new HeroVideoLook("${look.id}", Bloomlings.Core.Variants.Family.${look.family}, ${look.fps}, ${feet}, ${height}, ${center.toFixed(1)}f, new[]`);
    lines.push('            {');
    for (const c of look.clips) {
      const frames = [];
      for (let n = c.from; n <= c.to; n++) { const f = names.get(n); frames.push(`new HeroVideoFrame("${f.name}", ${f.x}, ${f.y}, ${f.w}, ${f.h})`); }
      lines.push(`                new HeroVideoClip(HeroVideoAction.${c.name}, ${c.loop ? -1 : c.returnAt - (look.clips.find(k => k.loop).from)}, new[]`);
      lines.push('                {');
      for (let i = 0; i < frames.length; i += 3) lines.push('                    ' + frames.slice(i, i + 3).join(', ') + ',');
      lines.push('                }),');
    }
    lines.push('            }),');
  }
  lines.push('        };');
  lines.push('    }');
  lines.push('}');
  return lines.join('\n') + '\n';
}
