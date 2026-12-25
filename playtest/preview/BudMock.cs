using System;
using System.Collections.Generic;
using System.IO;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Rounds;
using Bloomlings.Core.Variants;
using Bloomlings.Playtest.Design;
using SkiaSharp;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// <c>--bud &lt;out dir&gt;</c>: the look mock of 2026-12-24 for the owner (wave L251–L300, nothing in the rules yet): Bloom's
    /// closed bud (17 §9 «Закрытый бутон Bloom», catalog §7). Big closed petals cover a patch of the picture; its one number
    /// is the work of ANY material still to be done before it opens, counted from the start; at zero Bloom opens it and the
    /// cubes under it are ordinary work (the opening clears nothing). Three looks (A one big bud on a leaf bed, B the patch
    /// tiled with petals, C a small bud on a leaf bed with a progress ring) drawn over a preview copy of L91 shown as
    /// «Уровень 251». The rules underneath are the game's shutters (the same closed, impassable patch that opens on a count):
    /// a first, silent run of the same taps finds how much work of any material is done when they open, and that is the
    /// number the bud shows, so the bud's count reaches 0 on the very cube the rules open it. Review material only: the
    /// hooks it sets (<see cref="RoundPainter.MockOverCubes"/>, <see cref="RoundPainter.MockHideShutters"/>) stay unset in
    /// the game.
    /// </summary>
    public static partial class ChannelShutterMock
    {
        // The covered patch on L91 (top rows first, frame included): the vase's inner lens, all its Z and A cubes.
        private const int BudX0 = 15, BudX1 = 24, BudY0 = 15, BudY1 = 26;

        // The rules' stand-in: the shutter counts this material; the first run turns it into the bud's any-material count.
        private const char BudRulesCode = 'E';
        private const int BudRulesCount = 26;

        private static readonly Rgba PetalLight = new Rgba(255, 200, 224);
        private static readonly Rgba PetalMid = new Rgba(244, 134, 186);
        private static readonly Rgba PetalDeep = new Rgba(204, 78, 146);
        private static readonly Rgba PetalLine = new Rgba(146, 44, 102);
        private static readonly Rgba PetalViolet = new Rgba(186, 128, 226);
        private static readonly Rgba Sepal = new Rgba(112, 178, 84);
        private static readonly Rgba SepalDeep = new Rgba(54, 116, 50);
        private static readonly Rgba Bed = new Rgba(132, 190, 100);
        private static readonly Rgba BedDeep = new Rgba(82, 146, 70);
        private static readonly Rgba Cream = new Rgba(255, 248, 232);
        private static readonly Rgba CreamLine = new Rgba(206, 176, 140);
        private static readonly Rgba Pollen = new Rgba(255, 214, 92);

        private sealed class BudState
        {
            public string Variant = "A";
            public int Start;
            public bool Live;
            public List<int> Cells = new List<int>();
            public List<Rgba> Colors = new List<Rgba>();
            public float Seconds = 1.8f;

            // The state sheet (--bud-sheet): a fixed state instead of the play's.
            public float? ForceQ;
            public int? ForceLeft;
            public float ForceSince = 99f;
            public float? ForceTime;
            public bool FakeSparks;

            // The parity check (--bud-parity): the look drawn by the kit's raster into Picture instead of by Skia.
            public bool Kit;
            public RgbaImage? Bloom;
            public Box Picture;
            public double KitMs;
        }

        public static int WriteBud(string root, string outDir)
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
            string data = Path.Combine(Path.GetTempPath(), "bloomlings-bud-mock-" + Guid.NewGuid().ToString("N"));
            try
            {
                using var painter = new SkiaPainter(1080, 2340, new Insets(110, 63));
                using var big = new SkiaPainter(2160, 4680, new Insets(220, 126));
                var app = new DesignApp(data, empty, new Silence(), false, rounds: rounds);
                app.Meta.Save.Progression.HighestCompletedLevel = 250;
                var rig = new Rig(app, painter, big);
                RoundLevel level = BudLevel(rounds.GetLevel(91), out List<int> cells);
                RoundPainter.MockHideShutters = true;

                // The silent first run: how much work of any material is done when the rules open the patch.
                var probe = new BudState { Cells = cells };
                RoundPainter.MockOverCubes = null;
                rig.Open(level);
                BudTaps(rig, null);
                RoundAnimator a0 = rig.S.Animator;
                for (int f = 0; f < Fps * 60f && a0.ShutterClosed(0); f++)
                {
                    rig.Frame(1f / Fps);
                }

                int start = BudDone(rig.S, a0.ShutterOpenedAt(0)).Done;
                Console.WriteLine($"bud: the rules open the patch when {start} cubes of any material are done");

                // The owner chose A on 2026-12-24; B and C stay drawable with BLOOMLINGS_MOCK_ONLY=ABC.
                string only = Environment.GetEnvironmentVariable("BLOOMLINGS_MOCK_ONLY") ?? "A";
                foreach (string variant in new[] { "A", "B", "C" })
                {
                    if (only.Contains(variant, StringComparison.Ordinal))
                    {
                        Bud(rig, level, new BudState { Variant = variant, Start = start, Live = true, Cells = cells });
                    }
                }

                app.Dispose();
                return 0;
            }
            finally
            {
                RoundPainter.MockOverCubes = null;
                RoundPainter.MockHideShutters = false;
                if (Directory.Exists(data))
                {
                    Directory.Delete(data, true);
                }
            }
        }

        /// <summary>
        /// <c>--bud-sheet &lt;out dir&gt;</c>: the bud's look (<see cref="BudArt"/>) in fixed states, fast, for drawing it: the
        /// level opened once, then each state drawn at 2160 px and cropped round the patch (<c>NN-name.png</c>), one phone frame of
        /// the closed bud (<c>phone.png</c>) and all the crops on one labelled sheet (<c>sheet.png</c>). About 20 s.
        /// </summary>
        public static int WriteBudSheet(string root, string outDir)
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
            string data = Path.Combine(Path.GetTempPath(), "bloomlings-bud-sheet-" + Guid.NewGuid().ToString("N"));
            try
            {
                using var painter = new SkiaPainter(1080, 2340, new Insets(110, 63));
                using var big = new SkiaPainter(2160, 4680, new Insets(220, 126));
                var app = new DesignApp(data, empty, new Silence(), false, rounds: rounds);
                app.Meta.Save.Progression.HighestCompletedLevel = 250;
                var rig = new Rig(app, painter, big);
                RoundLevel level = BudLevel(rounds.GetLevel(91), out List<int> cells);
                RoundPainter.MockHideShutters = true;
                var m = new BudState { Variant = "A", Start = 52, Live = true, Cells = cells };
                RoundPainter.MockOverCubes = (p, s, b) => BudOver(p, s, b, m);
                rig.Open(level);
                m.Colors = LevelColors(rig.S);
                rig.Run(0.6f);
                RoundBoardLayout board = rig.Board;
                Box area = BudArea(board, m);
                var crop = new Box(area.Left - (board.Cell * 5f), area.Top - (board.Cell * 4f), area.Right + (board.Cell * 5f), area.Bottom + (board.Cell * 3f));
                (string Name, float? Q, int Left, float Since, float Time, bool Sparks)[] states =
                {
                    ("closed", null, 52, 99f, 0f, false),
                    ("closed-breath", null, 52, 99f, 0.65f, false),
                    ("counting", null, 17, 0.06f, 1.3f, true),
                    ("open-0.10", 0.10f, 0, 99f, 0f, false),
                    ("open-0.25", 0.25f, 0, 99f, 0f, false),
                    ("open-0.40", 0.40f, 0, 99f, 0f, false),
                    ("open-0.55", 0.55f, 0, 99f, 0f, false),
                    ("open-0.70", 0.70f, 0, 99f, 0f, false),
                    ("open-0.88", 0.88f, 0, 99f, 0f, false),
                };
                var shots = new List<(string, SKBitmap)>();
                for (int i = 0; i < states.Length; i++)
                {
                    var st = states[i];
                    m.ForceQ = st.Q ?? -1f;
                    m.ForceLeft = st.Left;
                    m.ForceSince = st.Since;
                    m.ForceTime = st.Time;
                    m.FakeSparks = st.Sparks;
                    if (i == 0)
                    {
                        painter.BeginFrame();
                        app.Draw(painter, 0f);
                        File.WriteAllBytes(Path.Combine(outDir, "phone.png"), painter.Png());
                    }

                    big.Now = painter.Now;
                    big.BeginFrame();
                    app.Draw(big, 0f);
                    using SKImage image = big.Snapshot();
                    var r = SKRectI.Create((int)(crop.Left * 2f), (int)(crop.Top * 2f), (int)(crop.Width * 2f), (int)(crop.Height * 2f));
                    r.Intersect(SKRectI.Create(0, 0, image.Width, image.Height));
                    using SKImage part = image.Subset(r);
                    using SKData png = part.Encode(SKEncodedImageFormat.Png, 100);
                    string name = $"{i + 1:00}-{st.Name}";
                    File.WriteAllBytes(Path.Combine(outDir, name + ".png"), png.ToArray());
                    shots.Add((name, SKBitmap.Decode(png)));
                }

                // One sheet: three to a row, each crop at half size under its name.
                int cw = shots[0].Item2.Width / 2, ch = shots[0].Item2.Height / 2, label = 44, gap = 12;
                using (var sheet = new SKBitmap((3 * cw) + (4 * gap), (3 * (ch + label)) + (4 * gap)))
                using (var c = new SKCanvas(sheet))
                using (var text = new SKPaint { IsAntialias = true, Color = new SKColor(255, 244, 220), TextSize = 30 })
                {
                    c.Clear(new SKColor(40, 34, 30));
                    for (int i = 0; i < shots.Count; i++)
                    {
                        int x = gap + ((i % 3) * (cw + gap)), y = gap + ((i / 3) * (ch + label + gap));
                        c.DrawText(shots[i].Item1, x, y + 32, text);
                        c.DrawBitmap(shots[i].Item2, new SKRect(x, y + label, x + cw, y + label + ch));
                    }

                    using SKData data2 = SKImage.FromBitmap(sheet).Encode(SKEncodedImageFormat.Png, 100);
                    File.WriteAllBytes(Path.Combine(outDir, "sheet.png"), data2.ToArray());
                }

                foreach ((string _, SKBitmap bmp) in shots)
                {
                    bmp.Dispose();
                }

                app.Dispose();
                return 0;
            }
            finally
            {
                RoundPainter.MockOverCubes = null;
                RoundPainter.MockHideShutters = false;
                if (Directory.Exists(data))
                {
                    Directory.Delete(data, true);
                }
            }
        }

        /// <summary>
        /// The example: L91's picture as «Уровень 251», the lens in the vase's middle (all 40 Z and 20 A cubes, some E, S and W)
        /// under the bud. The tray leads with E 50 and O 46 (work by the entrance), Z 40 is the pod taken too early (its colour
        /// is only under the bud), then W 51; after the opening a second E 50 (the medallion's middle stays ringed for a while).
        /// </summary>
        private static RoundLevel BudLevel(RoundLevel src, out List<int> cells)
        {
            cells = new List<int>();
            for (int y = BudY0; y <= BudY1; y++)
            {
                for (int x = BudX0; x <= BudX1; x++)
                {
                    cells.Add(CellTop(src, x, y));
                }
            }

            cells.Sort();
            (char, int)[][] tray =
            {
                new[] { ('E', 50), ('W', 51), ('E', 50) },
                new[] { ('O', 46), ('Y', 44) },
                new[] { ('Z', 40), ('A', 20), ('S', 40) },
            };
            RoundLevel copy = Copy(src, 251, RowsTop(src), src.Entries, tray);
            return new RoundLevel(251, copy.Width, copy.Height, copy.RowsBottomFirst, copy.Pods, copy.Tray, copy.Entries, pictureId: src.PictureId, pictureVersion: src.PictureVersion, shutters: new[] { new RoundShutter(cells, BudRulesCode, BudRulesCount) });
        }

        /// <summary>The example's taps before the count runs out: E, O, Z (too early: it waits), W.</summary>
        private static void BudTaps(Rig rig, Action? still)
        {
            rig.Run(0.4f);
            rig.TapTop(0);
            rig.Run(0.7f);
            rig.TapTop(1);
            rig.Run(0.7f);
            rig.TapTop(2);
            rig.Run(0.7f);
            rig.TapTop(0);
        }

        private static void Bud(Rig rig, RoundLevel level, BudState m)
        {
            RoundPainter.MockOverCubes = (p, s, b) => BudOver(p, s, b, m);
            string tag = "bud-" + m.Variant;
            rig.Open(level);
            m.Colors = LevelColors(rig.S);
            rig.Run(0.6f);
            Box crop = BudCrop(rig);
            rig.Still(tag + "-1-start", crop);
            rig.StartClip(tag);
            BudTaps(rig, null);
            RoundAnimator a = rig.S.Animator;
            bool counting = false;
            bool opening = false;
            float openAt = -1f;
            for (int f = 0; f < Fps * 60f && (openAt < 0f || rig.Painter.Now < openAt + m.Seconds + 0.3f); f++)
            {
                rig.Frame(1f / Fps);
                (int done, float since) = BudDone(rig.S, a.Now);
                int left = Math.Max(0, m.Start - done);
                if (!counting && left <= m.Start / 3 && since < 0.1f)
                {
                    rig.Still(tag + "-2-counting", crop);
                    counting = true;
                }

                if (openAt < 0f && !a.ShutterClosed(0))
                {
                    openAt = rig.Painter.Now;
                }

                if (!opening && openAt >= 0f && BudOpen(a, m) >= 0.45f)
                {
                    rig.Still(tag + "-3-opening", crop);
                    opening = true;
                }
            }

            // After the opening the patch's cubes are ordinary work; the game goes on with a second dark brown pod.
            rig.Run(0.5f);
            TapCode(rig, 'E');
            rig.Run(4.5f);
            rig.Still(tag + "-4-open", crop);
            rig.Run(1.5f);
            rig.EndClip();
        }

        /// <summary>Taps the first column whose top tappable pod is of <paramref name="code"/>.</summary>
        private static void TapCode(Rig rig, char code)
        {
            foreach (IReadOnlyList<int> col in rig.S.Round.Tray)
            {
                foreach (int pod in col)
                {
                    if (rig.S.Play.Check(RoundAction.Tap(pod)) == RoundRefusal.None)
                    {
                        if (rig.S.Round.Pods[pod].Code == code)
                        {
                            rig.S.Tap(pod);
                            return;
                        }

                        break;
                    }
                }
            }

            Console.WriteLine($"bud: no {code} pod on top to tap");
        }

        private static Box BudCrop(Rig rig)
        {
            RoundBoardLayout b = rig.Board;
            IReadOnlyList<Box> slots = RoundPainter.Layout(rig.Painter, rig.S, RoundPainter.HasBoosters(rig.S), RoundPainter.Badge(rig.S).HasValue).Regions.Slots;
            float bottom = slots[slots.Count - 1].Bottom + (slots[0].Height * 0.4f);
            return new Box(b.Outer.Left - 8f, b.Outer.Top - 8f, b.Outer.Right + 8f, bottom);
        }

        /// <summary>The cubes of every material cleared by <paramref name="by"/> (display µs) and the seconds since the last one.</summary>
        private static (int Done, float Since) BudDone(RoundLevelScreen s, long by)
        {
            RoundAnimator a = s.Animator;
            int done = 0;
            long last = long.MinValue;
            int cells = s.Round.Width * s.Round.Height;
            for (int cell = 0; cell < cells; cell++)
            {
                if (a.OriginalMaterial(cell) < 0)
                {
                    continue;
                }

                long at = a.ClearedAt(cell);
                if (at != -1 && at <= by && at <= a.Now)
                {
                    done++;
                    last = Math.Max(last, at);
                }
            }

            return (done, last == long.MinValue ? 99f : (a.Now - last) / 1_000_000f);
        }

        /// <summary>The share of the bud's opening played (0–1), or -1 while it is closed.</summary>
        private static float BudOpen(RoundAnimator a, BudState m)
        {
            if (a.ShutterClosed(0))
            {
                return -1f;
            }

            long at = a.ShutterOpenedAt(0);
            return Clamp01((a.Now - at) / 1_000_000f / m.Seconds);
        }

        private static List<Rgba> LevelColors(RoundLevelScreen s)
        {
            var seen = new SortedSet<int>();
            RoundAnimator a = s.Animator;
            for (int c = 0; c < s.Round.Width * s.Round.Height; c++)
            {
                if (a.OriginalMaterial(c) >= 0)
                {
                    seen.Add(a.OriginalMaterial(c));
                }
            }

            var list = new List<Rgba>();
            foreach (int i in seen)
            {
                list.Add(RoundLook.ColorOf(i));
            }

            return list;
        }

        /// <summary>The patch's box on screen: the covered cells' tops and the front band of its bottom row.</summary>
        private static Box BudArea(RoundBoardLayout b, BudState m)
        {
            float l = float.MaxValue, t = float.MaxValue, r = float.MinValue, bo = float.MinValue;
            foreach (int c in m.Cells)
            {
                Box x = b.CellBox(c);
                l = Math.Min(l, x.Left);
                t = Math.Min(t, x.Top);
                r = Math.Max(r, x.Right);
                bo = Math.Max(bo, x.Bottom);
            }

            return new Box(l - (b.Cell * 0.06f), t - (b.Cell * 0.06f), r + (b.Cell * 0.06f), bo + (b.RowPitch * 0.32f));
        }

        private static void BudOver(IPainter p, RoundLevelScreen s, RoundBoardLayout b, BudState m)
        {
            RoundAnimator a = s.Animator;
            float q = m.ForceQ ?? BudOpen(a, m);
            if (q >= 1f)
            {
                return;
            }

            SKCanvas cv = ((SkiaPainter)p).Canvas;
            Box area = BudArea(b, m);
            (int done, float since) = BudDone(s, a.Now);
            if (m.ForceLeft.HasValue)
            {
                done = m.Start - m.ForceLeft.Value;
                since = m.ForceSince;
            }

            int left = Math.Max(0, m.Start - done);
            float bump = 1f + (0.18f * (float)Math.Sin(Clamp01(1f - (since / 0.25f)) * Math.PI));
            float t = m.ForceTime ?? (float)p.Now;
            if (m.Variant == "A")
            {
                var frame = new BudFrame { Area = area, Cell = b.Cell, RowPitch = b.RowPitch, Q = q, Left = left, Start = m.Start, Done = done, SinceCount = since, Time = t, Colors = m.Colors };
                if (m.FakeSparks)
                {
                    // The sheet's sparks: four cubes from the board's lower half at four moments of their flight.
                    int[] cells = { CellTop(s.Round, 9, 33), CellTop(s.Round, 28, 31), CellTop(s.Round, 14, 36), CellTop(s.Round, 24, 35) };
                    float[] ks = { 0.2f, 0.4f, 0.6f, 0.8f };
                    for (int i = 0; i < cells.Length; i++)
                    {
                        int mat = a.OriginalMaterial(cells[i]);
                        frame.Sparks.Add(new BudSpark(b.CellBox(cells[i]), ks[i], mat >= 0 ? RoundLook.ColorOf(mat) : Rgba.White));
                    }
                }
                else if (q < 0f)
                {
                    for (int c = 0; c < b.Width * b.Height; c++)
                    {
                        int mat = a.OriginalMaterial(c);
                        if (mat < 0 || a.MaterialAt(c) >= 0)
                        {
                            continue;
                        }

                        float k = (a.Now - a.ClearedAt(c)) / 600_000f;
                        if (k >= 0f && k <= 1f)
                        {
                            frame.Sparks.Add(new BudSpark(b.CellBox(c), k, RoundLook.ColorOf(mat)));
                        }
                    }
                }

                if (m.Kit)
                {
                    KitBud(p, cv, frame, m);
                    return;
                }

                BudArt.Draw(new SkiaVectorCanvas(cv), frame, new PainterBudOverlay(p));
                return;
            }

            Box counter;
            switch (m.Variant)
            {
                case "B":
                {
                    Tiles(cv, area, b, q);
                    counter = Box.FromCenter(area.CenterX, area.Top + (b.Cell * 0.2f), b.Cell * 3.6f, b.Cell * 3.6f);
                    break;
                }

                default:
                {
                    Leaves(cv, area, b.Cell, q);
                    float baseY = area.CenterY + (area.Height * 0.12f);
                    float h = area.Height * 0.56f;
                    float w = h * 0.74f;
                    Bloomed(cv, area.CenterX, baseY, w, h, q, t);
                    counter = Box.FromCenter(area.CenterX, area.Bottom - (area.Height * 0.2f), b.Cell * 3.2f, b.Cell * 3.2f);
                    break;
                }
            }

            // Every cube cleared anywhere, of any material, flies to the counter as a spark of its own colour.
            if (q < 0f)
            {
                for (int c = 0; c < b.Width * b.Height; c++)
                {
                    int mat = a.OriginalMaterial(c);
                    if (mat < 0 || a.MaterialAt(c) >= 0)
                    {
                        continue;
                    }

                    float k = (a.Now - a.ClearedAt(c)) / 600_000f;
                    if (k < 0f || k > 1f)
                    {
                        continue;
                    }

                    Box from = b.CellBox(c);
                    float e = Smooth(k);
                    float x = from.CenterX + ((counter.CenterX - from.CenterX) * e);
                    float y = from.CenterY + ((counter.CenterY - from.CenterY) * e) - ((float)Math.Sin(k * Math.PI) * b.Cell * 3f);
                    float rr = Math.Max(5f, b.Cell * 0.32f) * (1f - (0.35f * k));
                    cv.DrawCircle(x, y, rr * 1.4f, Fill(K(Rgba.White, 0.85f)));
                    cv.DrawCircle(x, y, rr, Fill(K(RoundLook.ColorOf(mat))));
                }
            }

            // The counter: fades and lifts as Bloom arrives.
            float fade = q < 0f ? 1f : 1f - Clamp01(q / 0.18f);
            float lift = q < 0f ? 0f : Smooth(q / 0.18f) * counter.Height * 0.6f;
            if (fade > 0f)
            {
                Box box = Box.FromCenter(counter.CenterX, counter.CenterY - lift, counter.Width * bump, counter.Height * bump);
                if (m.Variant == "B")
                {
                    HangingTag(cv, box, b.Cell, fade);
                }

                if (m.Variant == "C")
                {
                    ProgressRing(cv, box, m.Start == 0 ? 1f : done / (float)m.Start, fade);
                }

                Counter(p, cv, box, left, m.Colors, fade);
            }

            // Bloom: hops in from the right at the opening, touches the bud, steps aside.
            if (q >= 0f)
            {
                float into = Smooth(q / 0.2f);
                (float sx, float sy, float sa) = Aside(q);
                float size = b.Cell * 4.4f;
                float hop = (float)Math.Sin(into * Math.PI) * size * 0.22f;
                float tap = q > 0.2f && q < 0.34f ? (float)Math.Sin((q - 0.2f) / 0.14f * Math.PI) * size * 0.06f : 0f;
                float hx = area.Right - (size * 0.2f) + ((1f - into) * size * 1.2f) + (sx * size);
                float hy = area.Bottom - (size * 0.5f) - hop - tap - (sy * size);
                Box hero = Box.FromCenter(hx, hy, size, size);
                p.PushAlpha(into * sa);
                p.Picture(UiRaster.SoftOvalKey, RoundLook.HeroShadow(hero), (w, h) => UiRaster.SoftOval(w, h));
                Visuals.Hero(p, hero, Family.Bloom);
                p.PopAlpha();
            }

            if (q >= 0f)
            {
                PollenBurst(cv, area, b.Cell, q);
            }
        }

        // ---- The looks ----

        /// <summary>The leaf bed over the patch (A, C): green leaves, curling out and fading as the bud opens.</summary>
        private static void Leaves(SKCanvas cv, Box area, float cell, float q)
        {
            float open = q < 0f ? 0f : Smooth((q - 0.45f) / 0.4f);
            if (open >= 1f)
            {
                return;
            }

            byte alpha = (byte)(255 * (1f - open));
            float grow = 1f + (0.06f * open);
            cv.Save();
            cv.Scale(grow, grow, area.CenterX, area.CenterY);
            var rect = new SKRoundRect(new SKRect(area.Left, area.Top, area.Right, area.Bottom), cell * 1.2f, cell * 1.2f);
            using (var shader = SKShader.CreateLinearGradient(new SKPoint(area.Left, area.Top), new SKPoint(area.Left, area.Bottom), new[] { K(Bed), K(BedDeep) }, SKShaderTileMode.Clamp))
            using (var fill = new SKPaint { IsAntialias = true, Shader = shader, Color = new SKColor(255, 255, 255, alpha) })
            {
                cv.DrawRoundRect(rect, fill);
            }

            // Leaves round the edge, tips outward, drawn over the bed.
            var rng = new Random(11);
            int n = 18;
            for (int i = 0; i < n; i++)
            {
                double ang = i * Math.PI * 2.0 / n;
                float ex = area.CenterX + ((float)Math.Cos(ang) * area.Width * 0.5f);
                float ey = area.CenterY + ((float)Math.Sin(ang) * area.Height * 0.5f);
                ex = Math.Max(area.Left + cell, Math.Min(area.Right - cell, ex));
                ey = Math.Max(area.Top + cell, Math.Min(area.Bottom - cell, ey));
                float len = cell * (2.2f + (float)rng.NextDouble());
                float bx = ex - ((float)Math.Cos(ang) * len * 0.55f);
                float by = ey - ((float)Math.Sin(ang) * len * 0.55f);
                float tx = ex + ((float)Math.Cos(ang) * len * (0.45f + (0.4f * open)));
                float ty = ey + ((float)Math.Sin(ang) * len * (0.45f + (0.4f * open)));
                Petal(cv, bx, by, tx, ty, len * 0.36f, i % 2 == 0 ? Sepal : Bed, BedDeep, SepalDeep, 1f - open);
            }

            using (SKPaint rim = Stroke(K(SepalDeep, 1f - open), Math.Max(2f, cell * 0.14f)))
            {
                cv.DrawRoundRect(rect, rim);
            }

            cv.Restore();
        }

        /// <summary>A: one big closed bud standing on the bed, breathing; at the opening its petals fold out and fall away.</summary>
        private static void BigBud(SKCanvas cv, float cx, float baseY, float w, float h, float q, float t)
        {
            float open = q < 0f ? 0f : Smooth((q - 0.28f) / 0.42f);
            float gone = q < 0f ? 0f : Smooth((q - 0.55f) / 0.35f);
            float shake = q > 0.2f && q < 0.36f ? (float)Math.Sin((q - 0.2f) * 70f) * 2.5f : 0f;
            float breath = q < 0f ? 1f + (0.014f * (float)Math.Sin(t * 2.4f)) : 1f;
            cv.Save();
            cv.RotateDegrees(shake, cx, baseY);
            cv.Scale(breath, breath, cx, baseY);
            float alpha = 1f - gone;

            // Back petals, then the sides, then the front one; each turns out round its own base as it opens.
            PetalTurned(cv, cx - (w * 0.1f), baseY, cx - (w * 0.3f), baseY - (h * 0.94f), w * 0.34f, PetalMid, PetalDeep, -105f * open, alpha);
            PetalTurned(cv, cx + (w * 0.1f), baseY, cx + (w * 0.3f), baseY - (h * 0.94f), w * 0.34f, PetalMid, PetalDeep, 105f * open, alpha);
            PetalTurned(cv, cx - (w * 0.06f), baseY, cx - (w * 0.44f), baseY - (h * 0.76f), w * 0.36f, PetalViolet.Mix(PetalMid, 0.55f), PetalDeep, -70f * open, alpha);
            PetalTurned(cv, cx + (w * 0.06f), baseY, cx + (w * 0.44f), baseY - (h * 0.76f), w * 0.36f, PetalViolet.Mix(PetalMid, 0.55f), PetalDeep, 70f * open, alpha);
            cv.Save();
            cv.Scale(1f, 1f - (0.55f * open), cx, baseY);
            Petal(cv, cx, baseY, cx, baseY - (h * 0.98f), w * 0.44f, PetalLight, PetalMid, PetalLine, alpha);
            cv.Restore();

            // Sepals holding the bud.
            Petal(cv, cx, baseY - (h * 0.1f), cx - (w * 0.5f), baseY + (h * 0.02f), w * 0.15f, Sepal, SepalDeep, SepalDeep, alpha);
            Petal(cv, cx, baseY - (h * 0.1f), cx + (w * 0.5f), baseY + (h * 0.02f), w * 0.15f, Sepal, SepalDeep, SepalDeep, alpha);
            Petal(cv, cx, baseY + (h * 0.02f), cx, baseY - (h * 0.3f), w * 0.17f, Sepal, SepalDeep, SepalDeep, alpha * (1f - open));
            cv.Restore();
        }

        /// <summary>C: a smaller closed bud that blooms into an open flower, then fades with the bed.</summary>
        private static void Bloomed(SKCanvas cv, float cx, float baseY, float w, float h, float q, float t)
        {
            float open = q < 0f ? 0f : Smooth((q - 0.22f) / 0.35f);
            float gone = q < 0f ? 0f : Smooth((q - 0.62f) / 0.3f);
            float breath = q < 0f ? 1f + (0.016f * (float)Math.Sin(t * 2.4f)) : 1f + (0.12f * open);
            float alpha = 1f - gone;
            cv.Save();
            cv.Scale(breath, breath, cx, baseY - (h * 0.4f));
            int n = 6;
            for (int i = 0; i < n; i++)
            {
                float side = i % 2 == 0 ? -1f : 1f;
                float spread = (i / 2) + 1;
                float closed = side * (8f + (spread * 6f));
                float wide = side * (35f + (spread * 38f));
                float ang = closed + ((wide - closed) * open);
                Rgba top = i < 2 ? PetalMid : i < 4 ? PetalViolet.Mix(PetalMid, 0.5f) : PetalLight;
                PetalTurned(cv, cx, baseY, cx, baseY - (h * (0.95f - (0.06f * (i / 2)))), w * 0.36f, top, PetalDeep, ang, alpha);
            }

            Petal(cv, cx, baseY, cx, baseY - (h * 0.98f), w * 0.4f * (1f - open), PetalLight, PetalMid, PetalLine, alpha * (1f - open));
            if (open > 0f)
            {
                cv.DrawCircle(cx, baseY - (h * 0.12f), w * 0.2f * open, Fill(K(Pollen, alpha)));
                using SKPaint ring = Stroke(K(new Rgba(214, 150, 40), alpha), Math.Max(1.5f, w * 0.03f));
                cv.DrawCircle(cx, baseY - (h * 0.12f), w * 0.2f * open, ring);
            }

            Petal(cv, cx, baseY - (h * 0.08f), cx - (w * 0.52f), baseY + (h * 0.04f), w * 0.16f, Sepal, SepalDeep, SepalDeep, alpha);
            Petal(cv, cx, baseY - (h * 0.08f), cx + (w * 0.52f), baseY + (h * 0.04f), w * 0.16f, Sepal, SepalDeep, SepalDeep, alpha);
            cv.Restore();
        }

        /// <summary>B: the patch tiled with overlapping petals like a closed cone; at the opening they peel off from the middle out.</summary>
        private static void Tiles(SKCanvas cv, Box area, RoundBoardLayout b, float q)
        {
            float cell = b.Cell;
            var rect = new SKRoundRect(new SKRect(area.Left, area.Top, area.Right, area.Bottom), cell * 0.9f, cell * 0.9f);
            float back = q < 0f ? 1f : 1f - Smooth((q - 0.3f) / 0.45f);
            cv.Save();
            cv.ClipRoundRect(rect, SKClipOperation.Intersect, true);
            if (back > 0f)
            {
                cv.DrawRoundRect(rect, Fill(K(PetalDeep, back)));
            }

            float sx = cell * 2.1f;
            float sy = b.RowPitch * 1.55f;
            int cols = (int)Math.Ceiling(area.Width / sx) + 1;
            int rows = (int)Math.Ceiling(area.Height / sy) + 1;
            float maxD = (float)Math.Sqrt((area.Width * area.Width) + (area.Height * area.Height)) * 0.5f;
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    float x = area.Left + (c * sx) + (r % 2 == 1 ? sx * 0.5f : 0f) - (sx * 0.25f);
                    float y = area.Top + (r * sy) - (sy * 0.55f);
                    float d = (float)Math.Sqrt(((x - area.CenterX) * (x - area.CenterX)) + ((y - area.CenterY) * (y - area.CenterY))) / maxD;
                    float k = q < 0f ? 0f : Clamp01((q - 0.14f - (d * 0.4f)) / 0.32f);
                    if (k >= 1f)
                    {
                        continue;
                    }

                    int hash = ((r * 7) + (c * 13)) % 5;
                    Rgba top = hash == 0 ? PetalViolet.Mix(PetalLight, 0.4f) : hash < 3 ? PetalLight : PetalMid.Mix(PetalLight, 0.4f);
                    float ox = (x - area.CenterX) / maxD * cell * 4f * k;
                    float oy = -cell * 3f * k * (1f - k) - (cell * 2f * k * k) + ((y - area.CenterY) / maxD * cell * 2f * k);
                    cv.Save();
                    cv.RotateDegrees((hash - 2) * 40f * k, x + ox, y + oy);
                    Petal(cv, x + ox, y + oy, x + ox, y + oy + (sy * 1.45f), sx * 0.64f * (1f - (0.3f * k)), top, PetalDeep, PetalLine, 1f - k);
                    cv.Restore();
                }
            }

            cv.Restore();
            if (back > 0f)
            {
                using SKPaint rim = Stroke(K(PetalLine, back), Math.Max(2f, cell * 0.16f));
                cv.DrawRoundRect(rect, rim);
            }
        }

        /// <summary>The count: a cream disc with a rim of the level's colours (any material counts) and the number.</summary>
        private static void Counter(IPainter p, SKCanvas cv, Box box, int left, IReadOnlyList<Rgba> colors, float alpha)
        {
            float r = box.Width * 0.5f;
            cv.DrawCircle(box.CenterX, box.CenterY + (r * 0.08f), r * 1.02f, Fill(K(new Rgba(80, 40, 50), 0.28f * alpha)));
            cv.DrawCircle(box.CenterX, box.CenterY, r, Fill(K(Cream, alpha)));
            int n = Math.Max(1, colors.Count);
            float sweep = 360f / n;
            var oval = new SKRect(box.CenterX - (r * 0.9f), box.CenterY - (r * 0.9f), box.CenterX + (r * 0.9f), box.CenterY + (r * 0.9f));
            for (int i = 0; i < colors.Count; i++)
            {
                using SKPaint arc = Stroke(K(colors[i], alpha), r * 0.16f);
                arc.StrokeCap = SKStrokeCap.Butt;
                cv.DrawArc(oval, -90f + (i * sweep) + 2f, sweep - 4f, false, arc);
            }

            using (SKPaint line = Stroke(K(CreamLine, alpha), Math.Max(1.5f, r * 0.06f)))
            {
                cv.DrawCircle(box.CenterX, box.CenterY, r, line);
            }

            p.PushAlpha(alpha);
            Kit.CubeCount(p, box.Inset(box.Width * 0.24f), left, false);
            p.PopAlpha();
        }

        /// <summary>B's tag: hanging from a green stalk over the patch's top edge.</summary>
        private static void HangingTag(SKCanvas cv, Box box, float cell, float alpha)
        {
            float topY = box.Top - (cell * 1.4f);
            using (SKPaint stalk = Stroke(K(SepalDeep, alpha), Math.Max(2f, cell * 0.22f)))
            {
                cv.DrawLine(box.CenterX, topY, box.CenterX, box.Top + (cell * 0.2f), stalk);
            }

            Petal(cv, box.CenterX, topY + (cell * 0.3f), box.CenterX - (cell * 1.6f), topY - (cell * 0.4f), cell * 0.6f, Sepal, SepalDeep, SepalDeep, alpha);
            Petal(cv, box.CenterX, topY + (cell * 0.3f), box.CenterX + (cell * 1.4f), topY - (cell * 0.6f), cell * 0.55f, Sepal, SepalDeep, SepalDeep, alpha);
        }

        /// <summary>C's ring round the counter: filled by the share of the work done.</summary>
        private static void ProgressRing(SKCanvas cv, Box box, float share, float alpha)
        {
            float r = box.Width * 0.66f;
            float w = Math.Max(4f, box.Width * 0.13f);
            using (SKPaint track = Stroke(K(Cream, 0.8f * alpha), w))
            {
                cv.DrawCircle(box.CenterX, box.CenterY, r, track);
            }

            using (SKPaint arc = Stroke(K(PetalDeep, alpha), w * 0.7f))
            {
                cv.DrawArc(new SKRect(box.CenterX - r, box.CenterY - r, box.CenterX + r, box.CenterY + r), -90f, 360f * Clamp01(share), false, arc);
            }
        }

        /// <summary>Pollen and loose petals bursting out of the patch as it opens.</summary>
        private static void PollenBurst(SKCanvas cv, Box area, float cell, float q)
        {
            var rng = new Random(5);
            for (int i = 0; i < 22; i++)
            {
                double ang = rng.NextDouble() * Math.PI * 2.0;
                float delay = 0.28f + ((float)rng.NextDouble() * 0.2f);
                float k = Clamp01((q - delay) / 0.55f);
                if (k <= 0f || k >= 1f)
                {
                    continue;
                }

                float dist = (area.Width * 0.15f) + (cell * (4f + (6f * (float)rng.NextDouble())) * Smooth(k));
                float x = area.CenterX + ((float)Math.Cos(ang) * dist);
                float y = area.CenterY + ((float)Math.Sin(ang) * dist * 0.8f) - (cell * 2f * k) + (cell * 3f * k * k);
                float a = 1f - (k * k);
                if (i % 3 == 0)
                {
                    float s = cell * 0.9f;
                    cv.Save();
                    cv.RotateDegrees((float)(ang * 57.3) + (k * 300f), x, y);
                    Petal(cv, x, y, x, y - s, s * 0.45f, PetalLight, PetalMid, PetalLine, a);
                    cv.Restore();
                }
                else
                {
                    float rr = cell * (0.18f + (0.14f * (float)rng.NextDouble()));
                    cv.DrawCircle(x, y, rr * 1.6f, Fill(K(Rgba.White, 0.5f * a)));
                    cv.DrawCircle(x, y, rr, Fill(K(Pollen, a)));
                }
            }
        }

        private static void PetalTurned(SKCanvas cv, float bx, float by, float tx, float ty, float w, Rgba top, Rgba bottom, float angle, float alpha)
        {
            cv.Save();
            cv.RotateDegrees(angle, bx, by);
            Petal(cv, bx, by, tx, ty, w, top, bottom, PetalLine, alpha);
            cv.Restore();
        }

        /// <summary>A petal (or leaf) from its base to its tip: a teardrop, light at the tip, deeper at the base, with a vein.</summary>
        private static void Petal(SKCanvas cv, float bx, float by, float tx, float ty, float w, Rgba top, Rgba bottom, Rgba line, float alpha)
        {
            if (alpha <= 0f)
            {
                return;
            }

            float dx = tx - bx, dy = ty - by;
            float len = Math.Max(1f, (float)Math.Sqrt((dx * dx) + (dy * dy)));
            float ux = dx / len, uy = dy / len, px = -uy, py = ux;
            using var path = new SKPath();
            path.MoveTo(bx, by);
            path.CubicTo(bx + (px * w * 0.95f) + (ux * len * 0.25f), by + (py * w * 0.95f) + (uy * len * 0.25f), tx + (px * w * 0.55f) - (ux * len * 0.22f), ty + (py * w * 0.55f) - (uy * len * 0.22f), tx, ty);
            path.CubicTo(tx - (px * w * 0.55f) - (ux * len * 0.22f), ty - (py * w * 0.55f) - (uy * len * 0.22f), bx - (px * w * 0.95f) + (ux * len * 0.25f), by - (py * w * 0.95f) + (uy * len * 0.25f), bx, by);
            path.Close();
            using (var shader = SKShader.CreateLinearGradient(new SKPoint(tx, ty), new SKPoint(bx, by), new[] { K(top, alpha), K(bottom, alpha) }, SKShaderTileMode.Clamp))
            using (var fill = new SKPaint { IsAntialias = true, Shader = shader })
            {
                cv.DrawPath(path, fill);
            }

            using (SKPaint edge = Stroke(K(line, 0.85f * alpha), Math.Max(1.2f, w * 0.07f)))
            {
                cv.DrawPath(path, edge);
            }

            using (SKPaint vein = Stroke(K(Rgba.White, 0.35f * alpha), Math.Max(1f, w * 0.06f)))
            {
                cv.DrawLine(bx + (ux * len * 0.18f), by + (uy * len * 0.18f), tx - (ux * len * 0.22f), ty - (uy * len * 0.22f), vein);
            }
        }
    }
}
