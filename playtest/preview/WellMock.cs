using System;
using System.Collections.Generic;
using System.IO;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Rounds;
using Bloomlings.Playtest.Design;
using SkiaSharp;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The look mock of Drop's well (17 §8 «Drop Колодец»; the owner, 2026-12-26: «Сделай драфт колодца. Хочу посмотреть как он
    /// будет выглядеть»), nothing in the rules yet: <c>--well-sheet</c> draws <see cref="WellArt"/>'s two looks in fixed states,
    /// <c>--well</c> plays it on the game's own screen.
    /// </summary>
    public static partial class ChannelShutterMock
    {
        private sealed class WellHost : IWellOverlay
        {
            private readonly IPainter _p;
            private readonly RoundMaterial _material;

            public WellHost(IPainter p, RoundMaterial material)
            {
                _p = p;
                _material = material;
            }

            public void Tag(Box box, int left, float alpha)
            {
                _p.PushAlpha(alpha);
                Kit.PlacedCube(_p, box, _material, left, false);
                _p.PopAlpha();
            }

            public void Count(Box box, int left, float alpha)
            {
                _p.PushAlpha(alpha);
                Kit.CubeCount(_p, box, left, false);
                _p.PopAlpha();
            }

            public void Hero(Box shadow, Box hero, float alpha)
            {
                _p.PushAlpha(alpha);
                if (shadow.Width > 1f)
                {
                    _p.Picture(UiRaster.SoftOvalKey, shadow, (w, h) => UiRaster.SoftOval(w, h));
                }

                Visuals.Hero(_p, hero, Bloomlings.Core.Variants.Family.Drop);
                _p.PopAlpha();
            }

            public void Walker(Box box, float turn, float sx, float sy)
            {
                _p.PushRotate(turn, box.CenterX, box.CenterY);
                _p.PushSquash(sx, sy, box.CenterX, box.Bottom);
                Visuals.Walker(_p, box, _material);
                _p.PopTransform();
                _p.PopTransform();
            }
        }

        /// <summary>The looks drawn: the simple ones of 2026-12-27, or those named in BLOOMLINGS_MOCK_ONLY (A, B: the first draft's; 1, 2: the simple ones).</summary>
        private static List<WellLookKind> WellLooks()
        {
            string only = Environment.GetEnvironmentVariable("BLOOMLINGS_MOCK_ONLY") ?? "12";
            var list = new List<WellLookKind>();
            foreach (WellLookKind look in new[] { WellLookKind.Roofed, WellLookKind.Open, WellLookKind.Round, WellLookKind.Square })
            {
                if (only.Contains(WellTag(look)[^1], StringComparison.Ordinal))
                {
                    list.Add(look);
                }
            }

            return list;
        }

        private static string WellTag(WellLookKind look) => look == WellLookKind.Roofed ? "A" : look == WellLookKind.Open ? "B" : look == WellLookKind.Round ? "B1" : "B2";

        private static bool Simple(WellLookKind look) => look == WellLookKind.Round || look == WellLookKind.Square;

        private static float WellLasts(WellState m) => Simple(m.Look) ? WellArt.SimpleSeconds : WellSeconds;

        /// <summary>The two looks in fixed states, each row one look: <c>states-A.png</c>, <c>states-B.png</c>, and <c>colours.png</c>, <c>sizes.png</c>.</summary>
        public static int WriteWellSheet(string outDir)
        {
            Directory.CreateDirectory(outDir);
            foreach (WellLookKind look in WellLooks())
            {
                (string Name, char Code, float Fill, int Left, float Q, float Since, float Time)[] states =
                {
                    ("start", 'B', 0.0f, 40, -1f, 99f, 0.2f),
                    ("a delivery", 'B', 0.5f, 20, -1f, 0.08f, 1.1f),
                    ("almost full", 'B', 0.93f, 3, -1f, 99f, 2.3f),
                    ("0.06", 'B', 1f, 0, 0.06f, 99f, 0f),
                    ("0.14", 'B', 1f, 0, 0.14f, 99f, 0f),
                    ("0.20", 'B', 1f, 0, 0.20f, 99f, 0f),
                    ("0.26", 'B', 1f, 0, 0.26f, 99f, 0f),
                    ("0.34", 'B', 1f, 0, 0.34f, 99f, 0f),
                    ("0.42", 'B', 1f, 0, 0.42f, 99f, 0f),
                    ("0.50", 'B', 1f, 0, 0.50f, 99f, 0f),
                    ("0.58", 'B', 1f, 0, 0.58f, 99f, 0f),
                    ("0.66", 'B', 1f, 0, 0.66f, 99f, 0f),
                    ("0.74", 'B', 1f, 0, 0.74f, 99f, 0f),
                    ("0.80", 'B', 1f, 0, 0.80f, 99f, 0f),
                    ("0.86", 'B', 1f, 0, 0.86f, 99f, 0f),
                    ("0.93", 'B', 1f, 0, 0.93f, 99f, 0f),
                };
                Sheet(Path.Combine(outDir, "states-" + WellTag(look) + ".png"), 4, states.Length, 640, (p, i, cell) =>
                {
                    var s = states[i];
                    WellFrame f = Frame(look, s.Code, new Box(cell.CenterX - 210f, cell.CenterY - 190f, cell.CenterX + 210f, cell.CenterY + 230f));
                    f.Fill = s.Fill;
                    f.Left = s.Left;
                    f.Q = s.Q;
                    f.SinceCount = s.Since;
                    f.Time = s.Time;
                    if (s.Since < 1f && Simple(look))
                    {
                        Jumpers(f, cell, new[] { 0.45f }, new[] { 0.06f, 0.24f });
                    }
                    else if (s.Since < 1f)
                    {
                        f.Splashes.Add(0.12f);
                        f.Splashes.Add(0.42f);
                        f.Drops.Add(new WellDrop(cell.CenterX - 250f, cell.CenterY + 60f, 0.55f));
                        f.Drops.Add(new WellDrop(cell.CenterX + 200f, cell.CenterY + 250f, 0.3f));
                    }

                    return (f, s.Code, s.Name);
                });
            }

            // One jump, moment by moment.
            float[] steps = { 0.0f, 0.14f, 0.30f, 0.45f, 0.60f, 0.75f, 0.90f, 1.0f }, ages = { 0.02f, 0.05f, 0.08f, 0.12f, 0.16f, 0.22f, 0.30f, 0.45f };
            foreach (WellLookKind look in WellLooks())
            {
                if (Simple(look))
                {
                    Sheet(Path.Combine(outDir, "jump-" + WellTag(look) + ".png"), 8, 16, 480, (p, i, cell) =>
                    {
                        WellFrame f = Frame(look, 'N', new Box(cell.CenterX - 170f, cell.CenterY - 190f, cell.CenterX + 170f, cell.CenterY + 130f));
                        f.Fill = 0.5f;
                        f.Left = 20;
                        Jumpers(f, cell, i < 8 ? new[] { steps[i] } : Array.Empty<float>(), i < 8 ? Array.Empty<float>() : new[] { ages[i - 8] });
                        return (f, 'N', i < 8 ? $"{steps[i]:0.00}" : $"+{ages[i - 8]:0.00} s");
                    });
                }
            }

            List<WellLookKind> looks = WellLooks();
            string codes = "NOPGVWKYRCSX";
            Sheet(Path.Combine(outDir, "colours.png"), 6, 12, 430, (p, i, cell) =>
            {
                WellFrame f = Frame(looks[i % looks.Count], codes[i], new Box(cell.CenterX - 150f, cell.CenterY - 140f, cell.CenterX + 150f, cell.CenterY + 160f));
                f.Fill = 0.55f;
                f.Left = 25;
                f.Time = i * 0.7f;
                return (f, codes[i], RoundMaterial.Of(codes[i]).Code.ToString());
            });
            (float W, float H)[] sizes = { (12, 12), (10, 10), (8, 8), (6, 6), (8, 6), (6, 9), (12, 12), (10, 10), (8, 8), (6, 6), (8, 6), (6, 9) };
            Sheet(Path.Combine(outDir, "sizes.png"), 6, 12, 380, (p, i, cell) =>
            {
                float w = sizes[i].W * 28f, h = sizes[i].H * 27f;
                WellFrame f = Frame(looks[i < 6 ? 0 : looks.Count - 1], 'B', Box.FromCenter(cell.CenterX, cell.CenterY + 14f, w, h));
                f.Fill = 0.55f;
                f.Left = 25;
                f.TagLeast = 72f;
                return (f, 'B', $"{sizes[i].W} x {sizes[i].H}");
            });
            return 0;
        }

        // Jumpers for a sheet: those in the air by their share, those in the water by their age, spread along the near edge.
        private static void Jumpers(WellFrame f, Box cell, float[] air, float[] water)
        {
            int n = 0;
            float size = f.Area.Width * 0.17f;
            foreach (float k in air)
            {
                f.Jumpers.Add(new WellJumper(f.Area.CenterX - (size * 1.4f) + (n * size * 1.6f), f.Area.Bottom + (size * 0.7f), size, k, -1f, n++));
            }

            foreach (float age in water)
            {
                f.Jumpers.Add(new WellJumper(f.Area.CenterX - (size * 1.4f) + (n * size * 1.6f), f.Area.Bottom + (size * 0.7f), size, 1f, age, n++));
            }
        }

        private static WellFrame Frame(WellLookKind look, char code, Box area) => new WellFrame { Look = look, Area = area, Color = RoundLook.ColorOf(code) };

        private static void Sheet(string file, int columns, int count, int size, Func<SkiaPainter, int, Box, (WellFrame F, char Code, string Name)> make)
        {
            int rows = (count + columns - 1) / columns;
            using var p = new SkiaPainter(columns * size, rows * size, new Insets(0, 0));
            p.BeginFrame();
            SKCanvas cv = p.Canvas;
            cv.Clear(new SKColor(219, 211, 196));
            using var text = new SKPaint { IsAntialias = true, Color = new SKColor(90, 60, 40), TextSize = 24 };
            for (int i = 0; i < count; i++)
            {
                var cell = new Box(i % columns * size, i / columns * size, ((i % columns) + 1) * size, ((i / columns) + 1) * size);
                (WellFrame f, char code, string name) = make(p, i, cell);
                cv.Save();
                cv.ClipRect(new SKRect(cell.Left, cell.Top, cell.Right, cell.Bottom));
                WellArt.Draw(new SkiaVectorCanvas(cv), f, new WellHost(p, RoundMaterial.Of(code)));
                cv.Restore();
                cv.DrawText(name, cell.Left + 10f, cell.Top + 28f, text);
            }

            File.WriteAllBytes(file, p.Png());
        }

        // The well's patch on L162 (top rows first, frame included): the middle of the wreath's cream ground.
        private const int WellX0 = 14, WellY0 = 14, WellW = 10, WellH = 10, WellQuota = 40;

        private const char WellCode = 'N';

        // The finish, from the last delivery to the free way.
        private const float WellSeconds = 1.9f;

        private sealed class WellState
        {
            public WellLookKind Look;
            public HashSet<int> Patch = new HashSet<int>();
            public List<int> Work = new List<int>();
        }

        /// <summary>
        /// <c>--well &lt;out dir&gt;</c>: both looks on the game's own screen, a preview copy of L162 shown as «Уровень 351»: stills at the
        /// start, while it counts, at the finish and with the way free, and a film. The rules know no well yet: hidden cubes of
        /// its colour along the patch's edge stand for the deliveries (each cube cleared is one), and the walkers to them stop at
        /// the well and throw a drop in instead of eating.
        /// </summary>
        public static int WriteWell(string root, string outDir)
        {
            _out = outDir;
            Directory.CreateDirectory(outDir);
            string folder = Path.Combine(root, "content/game/rounds/published");
            RoundContentSet rounds = RoundContentSet.Read(path =>
            {
                string file = Path.Combine(folder, path);
                return File.Exists(file) ? File.ReadAllBytes(file) : null;
            });
            var empty = new ContentSet(0, 0, Array.Empty<Bloomlings.Core.Definitions.LevelDefinition>(), Array.Empty<Bloomlings.Core.Definitions.BasePicture>());
            string data = Path.Combine(Path.GetTempPath(), "bloomlings-well-mock-" + Guid.NewGuid().ToString("N"));
            try
            {
                using var painter = new SkiaPainter(1080, 2340, new Insets(110, 63));
                using var big = new SkiaPainter(2160, 4680, new Insets(220, 126));
                var app = new DesignApp(data, empty, new Silence(), false, rounds: rounds);
                app.Meta.Save.Progression.HighestCompletedLevel = 350;
                var rig = new Rig(app, painter, big);
                foreach (WellLookKind look in WellLooks())
                {
                    var m = new WellState { Look = look };
                    RoundLevel level = WellLevel(rounds.GetLevel(162), m);
                    Well(rig, level, m, "well-" + WellTag(look));
                }

                app.Dispose();
                return 0;
            }
            finally
            {
                RoundPainter.MockOverCubes = null;
                RoundPainter.MockWalk = null;
                RoundPainter.MockQuietCell = null;
                if (Directory.Exists(data))
                {
                    Directory.Delete(data, true);
                }
            }
        }

        private static RoundLevel WellLevel(RoundLevel src, WellState m)
        {
            char[][] rows = RowsTop(src);
            var ring = new List<(int X, int Y)>();
            for (int y = WellY0; y < WellY0 + WellH; y++)
            {
                for (int x = WellX0; x < WellX0 + WellW; x++)
                {
                    m.Patch.Add(CellTop(src, x, y));
                    rows[y][x] = '.';
                    int depth = Math.Min(Math.Min(x - WellX0, WellX0 + WellW - 1 - x), Math.Min(y - WellY0, WellY0 + WellH - 1 - y));
                    if (depth == 0 || (depth == 1 && y == WellY0 + WellH - 2 && x >= WellX0 + 3 && x < WellX0 + 7))
                    {
                        ring.Add((x, y));
                    }
                }
            }

            foreach ((int x, int y) in ring)
            {
                rows[y][x] = WellCode;
                m.Work.Add(CellTop(src, x, y));
            }

            if (m.Work.Count != WellQuota)
            {
                throw new InvalidOperationException($"the well has {m.Work.Count} deliveries, not {WellQuota}");
            }

            (char, int)[][] tray =
            {
                new[] { ('P', 9), ('Y', 46), ('E', 45) },
                new[] { ('G', 40), (WellCode, WellQuota), ('R', 40) },
                new[] { ('C', 50), ('C', 50), ('G', 42) },
            };
            return Copy(src, 351, rows, src.Entries, tray);
        }

        private static void Well(Rig rig, RoundLevel level, WellState m, string tag)
        {
            RoundPainter.MockOverCubes = (p, s, b) => WellOver(p, s, b, m);
            RoundPainter.MockWalk = (s, b, walk, live, now) => WellWalk(s, b, walk, live, now, m);
            RoundPainter.MockQuietCell = m.Patch.Contains;
            rig.Open(level);
            rig.Run(0.6f);
            Box crop = BudCrop(rig);
            rig.Still(tag + "-1-start", crop);

            // The way to it: the bow's ribbon, the leaves over it, the cream up to the well; not filmed.
            RoundAnimator a = rig.S.Animator;
            foreach (char code in "PGC")
            {
                TapCode(rig, code);
                rig.Run(0.5f);
            }

            bool Reached()
            {
                for (int x = WellX0 + 2; x < WellX0 + WellW - 2; x++)
                {
                    if (a.MaterialAt(((level.Height - 1 - (WellY0 + WellH)) * level.Width) + x) >= 0)
                    {
                        return false;
                    }
                }

                return true;
            }

            for (int f = 0; f < 600 && !Reached(); f++)
            {
                rig.Frame(0.1f);
            }

            for (int f = 0; f < 22; f++)
            {
                rig.Frame(0.1f);
            }

            rig.StartClip(tag);
            rig.Run(0.5f);
            TapCode(rig, WellCode);
            bool counting = false;
            float doneAt = -1f;
            int finish = 0;
            float[] moments = Simple(m.Look) ? new[] { 0.36f, 0.72f } : new[] { 0.21f, 0.50f };
            for (int f = 0; f < Fps * 60f && (doneAt < 0f || rig.Painter.Now < doneAt + WellLasts(m) + 0.3f); f++)
            {
                rig.Frame(1f / Fps);
                (int done, float since, _) = WellDone(rig.S, m);
                if (!counting && done >= WellQuota * 0.6f && since < 0.12f)
                {
                    rig.Still(tag + "-2-counting", crop);
                    counting = true;
                }

                if (doneAt < 0f && done == WellQuota)
                {
                    doneAt = rig.Painter.Now;
                    Console.WriteLine($"{tag}: the well is full at {doneAt:0.0} s");
                }

                if (doneAt >= 0f && finish < moments.Length && WellQ(rig.S, m) >= moments[finish])
                {
                    rig.Still(tag + (finish == 0 ? "-3-drop" : "-4-sinking"), crop);
                    finish++;
                }
            }

            // The patch is a free way now: the next cream pod goes through it.
            TapCode(rig, 'C');
            rig.Run(4.2f);
            rig.Still(tag + "-5-free", crop);
            rig.Run(1.2f);
            rig.EndClip();
        }

        /// <summary>The deliveries made, the seconds since the last one, and how many of them the water shows (each rising in over a quarter second).</summary>
        private static (int Done, float Since, float Shown) WellDone(RoundLevelScreen s, WellState m)
        {
            RoundAnimator a = s.Animator;
            int done = 0;
            float shown = 0f;
            long last = long.MinValue;
            foreach (int cell in m.Work)
            {
                long at = a.ClearedAt(cell);
                if (at >= 0 && at <= a.Now)
                {
                    done++;
                    shown += Smooth((a.Now - at) / 300_000f);
                    last = Math.Max(last, at);
                }
            }

            return (done, last == long.MinValue ? 99f : (a.Now - last) / 1_000_000f, shown);
        }

        private static float WellQ(RoundLevelScreen s, WellState m)
        {
            (int done, float since, _) = WellDone(s, m);
            return done < m.Work.Count ? -1f : Clamp01(since / WellLasts(m));
        }

        private static Box WellArea(RoundBoardLayout b, WellState m)
        {
            float l = float.MaxValue, t = float.MaxValue, r = float.MinValue, bo = float.MinValue;
            foreach (int c in m.Patch)
            {
                Box x = b.CellBox(c);
                l = Math.Min(l, x.Left);
                t = Math.Min(t, x.Top);
                r = Math.Max(r, x.Right);
                bo = Math.Max(bo, x.Bottom);
            }

            return new Box(l - (b.Cell * 0.06f), t - (b.Cell * 0.06f), r + (b.Cell * 0.06f), bo + (b.RowPitch * 0.32f));
        }

        private static WellFrame WellNow(RoundLevelScreen s, RoundBoardLayout b, WellState m, float time)
        {
            (int done, float since, float shown) = WellDone(s, m);
            return new WellFrame
            {
                Area = WellArea(b, m),
                Look = m.Look,
                Color = RoundLook.ColorOf(RoundMaterial.Of(WellCode).Index),
                Left = m.Work.Count - done,
                Fill = shown / m.Work.Count,
                Q = WellQ(s, m),
                SinceCount = since,
                Time = time,
                TagLeast = b.Cell * (Simple(m.Look) ? 2.8f : 3.6f),
                Room = b.Surface,
            };
        }

        private static void WellOver(IPainter p, RoundLevelScreen s, RoundBoardLayout b, WellState m)
        {
            WellFrame f = WellNow(s, b, m, (float)p.Now);
            if (f.Q >= 1f)
            {
                return;
            }

            RoundAnimator a = s.Animator;
            foreach (int cell in m.Work)
            {
                long at = a.ClearedAt(cell);
                float age = at < 0 ? -1f : (a.Now - at) / 1_000_000f;
                if (age >= 0f && age < 0.75f && !Simple(m.Look))
                {
                    f.Splashes.Add(age);
                }
            }

            foreach (RoundWalk walk in a.ShownWalkers)
            {
                if (Simple(m.Look))
                {
                    // Its whole jump is the well's to draw: over the stones, under the number, into the water.
                    float since = (a.Now - walk.Clear) / 1_000_000f, k = 1f + (since / (JumpUs / 1_000_000f));
                    if (m.Patch.Contains(walk.Cell) && k > 0f && since < 0.75f)
                    {
                        (float x, float y) = WellStop(b, walk, m, f);
                        float size = WellWalker(b);
                        f.Jumpers.Add(new WellJumper(x, y + (size * 0.5f), size, Math.Min(1f, k), since < 0f ? -1f : since, walk.Id));
                    }
                }
                else if (m.Patch.Contains(walk.Cell) && a.Now < walk.Clear)
                {
                    (long from, long to) = WellThrow(walk);
                    if (a.Now >= from)
                    {
                        (float x, float y) = WellStop(b, walk, m, f);
                        f.Drops.Add(new WellDrop(x, y - (b.Cell * 1.5f), (a.Now - from) / (float)(to - from)));
                    }
                }
            }

            if (Simple(m.Look) && f.Q < 0f)
            {
                // The mock's deliveries are cubes hidden under the well: plain ground over them, as there are none in the game.
                p.FillRect(f.Area, DesignTokens.Colors.BoardSurface);
            }

            // The nearer ones over the farther.
            f.Jumpers.Sort((i, j) => i.Y != j.Y ? i.Y.CompareTo(j.Y) : i.Id.CompareTo(j.Id));
            WellArt.Draw(new SkiaVectorCanvas(((SkiaPainter)p).Canvas), f, new WellHost(p, RoundMaterial.Of(WellCode)));
        }

        /// <summary>How long a jump takes before the rules' delivery, display µs: its walk is that much quicker.</summary>
        private const long JumpUs = 460_000;

        /// <summary>A walker's size on this board, pixels.</summary>
        private static float WellWalker(RoundBoardLayout b) => ClearStyles.WalkerCubes(b.Surface.Width / Math.Max(1f, b.Cell)) * b.Cell;

        // The drop leaves its courier's hands so that it lands at the rules' clear (the first draft's looks).
        private static (long From, long To) WellThrow(RoundWalk walk) => (Math.Max(walk.Arrive, walk.Clear - 420_000), walk.Clear);

        /// <summary>Where a courier stops (screen): the last cell of its way before the well, beside the tag, never before the number.</summary>
        private static (float X, float Y) WellStop(RoundBoardLayout b, RoundWalk walk, WellState m, WellFrame f)
        {
            int last = walk.Route[0];
            foreach (int cell in walk.Route)
            {
                if (m.Patch.Contains(cell))
                {
                    break;
                }

                last = cell;
            }

            (float x, float y) = b.Point(last);
            if (Simple(m.Look))
            {
                return (x + (((walk.Id % 3) - 1) * b.Cell * 0.8f), y);
            }

            Box tag = WellArt.TagBox(f);
            float clear = (tag.Width * 0.5f) + (b.Cell * 1.1f);
            float off = x - tag.CenterX;
            if (Math.Abs(off) < clear && y > f.Area.CenterY)
            {
                // Out to the side it is nearer to; from the middle, one left, one right.
                float side = Math.Abs(off) < b.Cell * 0.6f ? (walk.Id % 2 == 0 ? -1f : 1f) : Math.Sign(off);
                x = tag.CenterX + (side * (clear + (b.Cell * 0.5f * (walk.Id % 3))));
            }

            return (x, y);
        }

        private static bool WellWalk(RoundLevelScreen s, RoundBoardLayout b, RoundWalk walk, ClearWalk live, float now, WellState m)
        {
            if (!m.Patch.Contains(walk.Cell))
            {
                return false;
            }

            if (Simple(m.Look) && now >= (walk.Clear - JumpUs) / 1_000_000f)
            {
                // Jumping, or gone in the well: nobody walks home.
                return true;
            }

            WellFrame f = WellNow(s, b, m, 0f);
            var points = new List<(float X, float Y)>();
            foreach (int cell in walk.Route)
            {
                if (m.Patch.Contains(cell))
                {
                    break;
                }

                (float px, float py) = b.Point(cell);
                points.Add(((px - b.Grid.Left) / b.Cell, (py - b.Grid.Top) / b.Cell));
            }

            (float sx, float sy) = WellStop(b, walk, m, f);
            points.Add(((sx - b.Grid.Left) / b.Cell, (sy - b.Grid.Top) / b.Cell));
            float start = walk.Start / 1_000_000f, arrive = (Simple(m.Look) ? walk.Clear - JumpUs : walk.Arrive) / 1_000_000f, clear = walk.Clear / 1_000_000f, done = walk.Done / 1_000_000f;
            float across = b.Surface.Width / Math.Max(1f, b.Cell);
            ClearWalk cut = ClearWalk.Live(points, walk.Material, live.Variant, start, arrive, clear, done, null, across);
            var own = new FxList();
            ClearLook.Walker(own, ClearStyle.Munchers, cut, now);
            bool act = now >= arrive && now < clear + ClearStyles.Linger;
            FxList list = s.Fx;
            list.Slot = "fx.clear";
            list.Material = walk.Material;
            if (act)
            {
                // The throw: a crouch, a stretch as the drop leaves its hands, a small cheer as it splashes.
                (float X, float Y) at = points[points.Count - 1];
                float size = ClearLook.WalkerSize * cut.LiveScale;
                (long from, _) = WellThrow(walk);
                float toss = from / 1_000_000f;
                float crouch = Bump(now, toss - 0.14f, toss - 0.02f, toss + 0.05f), leap = Bump(now, toss - 0.02f, toss + 0.09f, toss + 0.28f), cheer = Bump(now, clear + 0.02f, clear + 0.14f, clear + 0.30f);
                float up = ((leap * 0.3f) + (cheer * 0.24f)) * size;
                Box body = Box.FromCenter(at.X, at.Y, size, size);
                list.Shadow(body);
                list.PushSquash(1f + (0.12f * crouch) - (0.07f * leap), 1f - (0.14f * crouch) + (0.1f * leap), at.X, body.Bottom);
                list.Character(new Box(body.Left, body.Top - up, body.Right, body.Bottom - up), live.Variant);
                list.Pop();
            }
            else
            {
                // On its way it is the game's own walker; only the way home it is not full.
                foreach (FxItem item in own.Items)
                {
                    if (item.Kind == FxKind.Character || item.Kind == FxKind.Circle)
                    {
                        list.PushAlpha(item.Alpha);
                        list.PushTurn(item.Turn, item.X, item.Y);
                        list.PushSquash(now < arrive ? item.Sx : item.Sx / 1.16f, now < arrive ? item.Sy : item.Sy / 0.94f, item.X, item.Y);
                        Box box = Box.FromCenter(item.X, item.Y, item.W, item.H);
                        if (item.Kind == FxKind.Character)
                        {
                            list.Character(box, item.Variant, item.Mood);
                        }
                        else
                        {
                            list.Ellipse(box, item.Color);
                        }

                        list.Pop();
                        list.Pop();
                        list.Pop();
                    }
                }
            }

            list.Material = -1;
            return true;
        }

        private static float Bump(float t, float from, float top, float to) => t <= from || t >= to ? 0f : t < top ? Smooth((t - from) / (top - from)) : 1f - Smooth((t - top) / (to - top));
    }
}
