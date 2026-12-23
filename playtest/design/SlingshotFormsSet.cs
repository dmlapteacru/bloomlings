using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The building set of Twig's Slingshot+ as whole forms (the owner's word of 2026-12-22: "stack them more logically, so it
    /// looks organic"): a painted block, a stone beam, a barrel, an enamel churn, a jar of jam, a glazed flower pot, a toadstool's cap
    /// and a tiled gable, every one in whole units (<see cref="PhysicsSet"/>), of one material, with thick round edges and one big
    /// raised emblem of the four families: flower, leaf, drop, acorn. One sheet dresses them all, so a table of them is drawn
    /// in few calls; their colours come in three palettes, a table wearing one.
    /// </summary>
    internal static partial class SlingshotFormsSet
    {
        private const float Pi = (float)Math.PI, U = PhysicsVolumes.Unit, H = U / 2f;

        /// <summary>Whether a form is one of these.</summary>
        public static bool Draws(PhysicsItemKind kind) => PhysicsSet.Has(kind);

        private static int Look(in VolumeItem item) => item.Design > 0 ? ((item.Design % BareDesign - 1) / 2) % PhysicsSet.Looks(item.Kind) : 0;

        private static bool Open(in VolumeItem item) => item.Kind == PhysicsItemKind.Planter && item.Design > 0 && (item.Design & 1) == 0;

        /// <summary>Added to a design for a break (<see cref="VolumeBreak"/>): an open pot without its flower, and the flower alone.</summary>
        private const int BareDesign = 1000, LooseDesign = 2000;

        /// <summary>The form's key (<see cref="IVolumeForms.FormKey"/>).</summary>
        public static long Key(in VolumeItem item)
        {
            bool loose = item.Design % PictureDesign >= LooseDesign;
            return ((long)(item.Design / PictureDesign) << 37) | (((long)item.Kind + 1) << 40) | (uint)(Look(item) << 8) | (uint)((item.Design % PictureDesign / BareDesign) << 2) | (Open(item) ? 2u : 0u) | (item.Damage > 0 && !loose && PhysicsItems.Of(item.Kind).Hits > 1 ? 1u : 0u);
        }

        /// <summary>Builds a piece's other forms ahead: an open pot's without its flower and the flower alone (its break's).</summary>
        public static void Prepare(IVolumeLook look, in VolumeItem item, int damage)
        {
            if (Open(item) && item.Design < BareDesign)
            {
                VolumeForms.Of(look, item.With(damage, damage, 0f).Wearing(item.Design + BareDesign));
                VolumeForms.Of(look, item.Wearing(item.Design + LooseDesign));
            }
        }

        public static VolumeSheet SheetOf(PhysicsItemKind kind) => Sheet;

        // ---- The palettes ----

        private sealed class Palette
        {
            public Palette(Rgba block, Rgba stone, Rgba leaf, Rgba bright, Rgba cap, Rgba tile, Rgba petals)
            {
                (Block, Stone, Leaf, Bright, Cap, Tile, Petals) = (block, stone, leaf, bright, cap, tile, petals);
            }

            /// <summary>The blocks' paint.</summary>
            public Rgba Block { get; }

            /// <summary>The beams' stone and the leaf on it.</summary>
            public Rgba Stone { get; }

            public Rgba Leaf { get; }

            /// <summary>The enamel, the glaze and the hoops.</summary>
            public Rgba Bright { get; }

            /// <summary>The flower on a gable (the toadstools are red in every palette).</summary>
            public Rgba Cap { get; }

            /// <summary>What blooms in an open pot.</summary>
            public Rgba Petals { get; }

            /// <summary>The gables' tiles.</summary>
            public Rgba Tile { get; }
        }

        private static readonly Rgba Ivory = Rgba.White.Mix(C.CreamTop, 0.45f), Gold = C.MedalGold.Mix(C.ButtonOrange, 0.12f);
        private static readonly Rgba Green = Vivid(C.GardenLeaf1.Mix(C.Foliage, 0.2f));
        private static readonly Rgba Amanita = Vivid(C.BadgeHard.Mix(C.ButtonOrange, 0.12f));
        private static readonly Rgba Teal = Vivid(C.StateLink.Mix(C.GardenGemI, 0.5f));

        /// <summary>A paint as bright as paint on a toy: fuller, so it stands out from the fair's green in the shade too.</summary>
        private static Rgba Vivid(Rgba c) => SlingshotPhysicsMatcaps.Tone(c, 1.06f, 0.03f);

        private static readonly Palette[] Palettes =
        {
            new Palette(Vivid(C.BadgeHard.Mix(C.ButtonOrange, 0.24f)), Ivory.Mix(C.MinigameStoneWarm, 0.42f), Green, Teal, Vivid(C.BadgeHard.Mix(C.ButtonOrange, 0.12f)), Teal, C.PetalFill.Lighten(0.25f)),
            new Palette(Vivid(C.GardenGemS), Rgba.White.Mix(C.BackdropBlossom, 0.3f), Green, Vivid(C.LotusLine.Mix(C.GardenGemL, 0.4f)), Vivid(C.LotusLine.Mix(C.GardenGemL, 0.3f)), Vivid(C.LotusLine.Mix(C.GardenGemL, 0.3f)), C.PetalCenter.Lighten(0.15f)),
            new Palette(Vivid(C.GardenGemT.Mix(C.BoosterShuffle, 0.25f)), Ivory.Mix(C.MinigameStoneWarm, 0.3f).Mix(C.MedalGold, 0.14f), Green, C.PetalCenter.Mix(C.GardenGemO, 0.7f).Mix(C.ButtonOrange, 0.06f), Vivid(C.BadgeHard.Mix(C.ButtonOrange, 0.2f)), Vivid(C.BadgeHard.Mix(C.ButtonOrange, 0.35f)), C.PetalFill.Lighten(0.2f)),
            new Palette(C.GardenGemJ.Mix(C.GardenGemO, 0.4f).Lighten(0.08f), Rgba.White.Mix(C.MinigamePorcelainCool, 0.22f), Green, Vivid(C.GardenGemT.Mix(C.BoosterShuffle, 0.25f)), Vivid(C.BadgeHard.Mix(C.ButtonOrange, 0.2f)), Vivid(C.GardenGemT.Mix(C.BoosterShuffle, 0.25f)), C.PetalFill.Lighten(0.2f)),
            new Palette(Teal, Ivory.Mix(C.MinigameStoneWarm, 0.24f), Green, Vivid(C.ButtonOrange.Mix(C.BadgeHard, 0.18f)), Vivid(C.BadgeHard.Mix(C.ButtonOrange, 0.12f)), Vivid(C.ButtonOrange.Mix(C.BadgeHard, 0.4f)), C.PetalFill.Lighten(0.25f)),
            new Palette(C.LotusFill.Lighten(0.08f), Rgba.White.Mix(C.BackdropBlossom, 0.12f), Green, Vivid(C.GardenGemS.Mix(C.GardenGemT, 0.25f)), Vivid(C.GardenGemS), Vivid(C.GardenGemS.Mix(C.GardenGemT, 0.2f)), C.PetalCenter.Lighten(0.15f)),
        };

        // ---- The emblems (x, y pairs round the middle, y up, counter-clockwise) ----

        private static readonly float[] Flower = Polar(35, a => 0.55f + (0.45f * MathF.Pow(MathF.Abs(MathF.Cos(2.5f * (a - (Pi / 2f)))), 0.55f)));
        private static readonly float[] LeafShape = MakeLeaf(10);

        private static readonly float[] Droplet = MakeDrop(22);

        /// <summary>A leaf, its tip up and drawn out to a point, broadest low down, a short stem under it.</summary>
        private static float[] MakeLeaf(int n)
        {
            var p = new List<float> { 0.1f, -1f };
            for (int i = 0; i <= 2 * n; i++)
            {
                // Up its right side to the tip, down its left one.
                float t = (i <= n ? i : (2 * n) - i) / (float)n, side = i <= n ? 1f : -1f;
                float half = Math.Max(t < 0.5f ? 0.12f : 0f, 0.66f * MathF.Pow(MathF.Max(0f, MathF.Sin(Pi * MathF.Pow(t, 0.72f))), 0.92f));
                p.Add(i == n ? 0f : side * half);
                p.Add(-0.76f + (1.8f * t));
            }

            p.Add(-0.1f);
            p.Add(-1f);
            return p.ToArray();
        }

        /// <summary>A drop of water: a round foot drawn up to a point.</summary>
        private static float[] MakeDrop(int n)
        {
            // Its point is one corner, the next ones well down its sides, so its edge slopes evenly up to it.
            var p = new float[(n - 2) * 2];
            for (int i = 0; i < n - 2; i++)
            {
                float a = (i == 0 ? 0f : i + 1f) * 2f * Pi / n, half = MathF.Sin(a / 2f);
                (p[i * 2], p[(i * 2) + 1]) = (-0.82f * MathF.Sin(a) * MathF.Pow(half, 1.35f), (0.98f * MathF.Cos(a)) + 0.06f);
            }

            return p;
        }

        /// <summary>An acorn, its cap broader than its nut, a stalk on top.</summary>
        private static readonly float[] Nut =
        {
            0f, -0.98f, 0.2f, -0.84f, 0.44f, -0.55f, 0.58f, -0.2f, 0.62f, 0.1f, 0.78f, 0.12f, 0.8f, 0.26f, 0.68f, 0.5f, 0.42f, 0.68f, 0.19f, 0.75f, 0.17f, 1f,
            -0.17f, 1f, -0.19f, 0.75f, -0.42f, 0.68f, -0.68f, 0.5f, -0.8f, 0.26f, -0.78f, 0.12f, -0.62f, 0.1f, -0.58f, -0.2f, -0.44f, -0.55f, -0.2f, -0.84f,
        };

        private static float[] Polar(int n, Func<float, float> radius)
        {
            var p = new float[n * 2];
            for (int i = 0; i < n; i++)
            {
                float a = (Pi / 2f) + (i * 2f * Pi / n);
                (p[i * 2], p[(i * 2) + 1]) = (radius(a) * MathF.Cos(a), radius(a) * MathF.Sin(a));
            }

            return p;
        }

        // ---- The sheet ----

        private static readonly SheetLayout L = new SheetLayout(1024);
        private static readonly VolumeRegion BeamSide = L.Take(180, 540), BeamSide2 = L.Take(180, 540), ChurnSide = L.Take(190, 340), BarrelSide = L.Take(190, 128);
        private static readonly VolumeRegion BlockSide = L.Take(180, 180), BlockSide2 = L.Take(180, 180), BeamEnd = L.Take(130, 130), BarrelLid = L.Take(130, 130);
        private static readonly VolumeRegion[] Emblems = { L.Take(150, 150), L.Take(130, 160), L.Take(130, 160), L.Take(140, 170) };
        private static readonly VolumeRegion CarvedLeaf = L.Take(130, 160), Cracks = L.Take(150, 150), Split = L.Take(220, 110);
        private static readonly VolumeRegion CapSide = L.Take(200, 128), TileFace = L.Take(64, 130), GableFace = L.Take(240, 160), LidSide = L.Take(150, 28);
        private static readonly VolumeRegion[] JamSide = { L.Take(150, 110), L.Take(150, 110), L.Take(150, 110), L.Take(150, 110) };
        private static readonly VolumeRegion GlassSide = L.Take(40, 120), PotSide = L.Take(120, 90), SoilTop = L.Take(100, 100), LeafBlade = L.Take(40, 80), Barge = L.Take(48, 24);

        /// <summary>The block's rounding, its frame and how deep its panels lie (cells).</summary>
        private const float Round = 0.062f, Frame = 0.046f, Sunk = 0.026f;

        private static readonly VolumeSheet Sheet = L.Sheet("set/all", s =>
        {
            PaintedSide(s, BlockSide, 3);
            PaintedSide(s, BlockSide2, 8);
            Stone(s, BeamSide, 5);
            Stone(s, BeamSide2, 11);
            Stone(s, BeamEnd, 17, true);
            Barrel(s);
            Marks(s);
            Churn(s);
            Cap(s);
            Roof(s);
            Jam(s);
            Pot(s);
            Broken(s);
        }, VolumeFamily.Lacquer, VolumeFamily.Glass, VolumeFamily.Honey, VolumeFamily.Porcelain, VolumeFamily.Glaze);

        private static float Smooth(float a, float b, float x) => SheetPainter.Smooth(a, b, x);

        private static float Sq(float x) => x * x;

        /// <summary>How far a texel is inside a square side of so many cells (0 at its edge).</summary>
        private static float Inside(in Texel px, float width, float height) => Math.Min(Math.Min(px.S, 1f - px.S) * width, Math.Min(px.T, 1f - px.T) * height);

        /// <summary>Brush marks one way: how much lighter or darker a stroke lies at a place (−1 to 1), long along <paramref name="along"/>, a few to a cell across it.</summary>
        private static float Brush(float along, float across, int seed)
        {
            float sway = 0.03f * Noise.Value(along * 2.4f, across * 5f, 3f, seed);
            float broad = Noise.Value(along * 3.2f, (across + sway) * 26f, 1f, seed + 1), fine = Noise.Value(along * 5f, (across + sway) * 74f, 2f, seed + 2);
            return (0.62f * broad) + (0.38f * fine);
        }

        /// <summary>
        /// A block's side in white, to take its palette's paint: a frame of four mitred boards, each brushed along itself, the panel a
        /// tone deeper with the wood's long lines showing through, the dark of the step between them.
        /// </summary>
        private static void PaintedSide(SheetPainter s, VolumeRegion r, int seed) => s.Each(r, (ref Texel px) =>
        {
            px.Set(Rgba.White);
            px.A = 1f;
            float d = Inside(px, U, U), panel = Round + Frame + (0.45f * Sunk), x = (px.S - 0.5f) * U, y = (px.T - 0.5f) * U;
            bool onPanel = d > panel, level = MathF.Abs(y) > MathF.Abs(x);
            if (onPanel)
            {
                float bend = 0.035f * Noise.Value(x * 3f, y * 2.2f, 2f, seed), line = MathF.Abs(Noise.Value((x + bend) * 19f, y * 0.9f, 1f, seed + 1));
                px.Light(-0.07f + (0.1f * Brush(y, x + bend, seed + 5)));
                px.Light(-0.22f * Smooth(0.11f, 0.02f, line));
            }
            else
            {
                float along = level ? x : y, across = level ? y : x, line = MathF.Abs(Noise.Value(along * 1.1f, across * 24f, level ? 7f : 11f, seed + 3));
                px.Light(0.05f + (0.12f * Brush(along, across, seed + (level ? 9 : 14))));
                px.Light(-0.13f * Smooth(0.1f, 0.02f, line));
                px.Light(-0.26f * Smooth(0.008f, 0.002f, MathF.Abs(MathF.Abs(x) - MathF.Abs(y))) * Smooth(0.03f, 0.05f, d));
            }

            px.Light(-0.34f * Smooth(0.026f, 0.004f, MathF.Abs(d - panel - 0.002f)));
            px.Light(0.12f * Smooth(0.03f, 0.055f, d) * Smooth(0.085f, 0.06f, d));
        });

        /// <summary>A beam's stone in white: dabbed in a warm and a cool tone, a few bold dents, the dark of the step round its panel.</summary>
        private static void Stone(SheetPainter s, VolumeRegion r, int seed, bool end = false)
        {
            float w = U, h = end ? U : 3f * U;
            Rgba warm = Rgba.White.Mix(C.MinigameStoneWarm, 0.55f), cool = Rgba.White.Mix(C.MinigamePorcelainCool, 0.16f);
            s.Each(r, (ref Texel px) =>
            {
                float x = (px.S - 0.5f) * w, y = (px.T - 0.5f) * h, d = Inside(px, w, h);
                px.Set(Rgba.White);
                px.A = 1f;

                // Dabs of the brush over one another, each its own tone.
                for (int k = 0; k < 2; k++)
                {
                    float a = 0.7f + (k * 1.9f), u = ((x * MathF.Cos(a)) + (y * MathF.Sin(a))) * (k == 0 ? 6f : 9f), v = ((y * MathF.Cos(a)) - (x * MathF.Sin(a))) * (k == 0 ? 15f : 23f);
                    Noise.Cells(u, v, k * 9f, seed + k, out float near, out float second, out float id);
                    float cover = Smooth(0f, 0.25f, second - near) * (k == 0 ? 0.62f : 0.5f);
                    px.Mix(id < 0.42f ? warm : id < 0.7f ? cool : Rgba.White, cover);
                }

                px.Light(0.06f * Noise.Fbm(x * 3.2f, y * 3.2f, seed, seed, 3));

                // Dents: few, soft, their lower lip light.
                Noise.Cells(x * 3.6f, y * 3.6f, seed, seed + 4, out float dent, out _, out float which);
                Noise.Cells(x * 3.6f, (y * 3.6f) - 0.05f, seed, seed + 4, out float under, out _, out _);
                float size = 0.08f + (0.11f * which);
                if (which > 0.5f)
                {
                    px.Light(-0.22f * Smooth(size, size - 0.06f, dent));
                    px.Light(0.12f * Smooth(size + 0.04f, size - 0.02f, under) * Smooth(size - 0.05f, size + 0.02f, dent));
                }

                px.Light(0.1f * Smooth(0.035f, 0.06f, d) * Smooth(0.095f, 0.065f, d));
                px.Light(-0.3f * Smooth(0.02f, 0.003f, MathF.Abs(d - 0.135f)));
            });
        }

        /// <summary>A barrel's staves (half way round it) and its lids' boards, in the oak's own colour.</summary>
        private static void Barrel(SheetPainter s)
        {
            const int Staves = 4;
            Rgba oak = C.WoodMid.Mix(C.ButtonOrange, 0.55f).Lighten(0.12f);
            s.Each(BarrelSide, (ref Texel px) =>
            {
                float at = px.S * Staves, stave = MathF.Floor(at), f = at - stave, x = f * 0.24f, y = (px.T - 0.5f) * U;
                px.Set(SlingshotPhysicsMatcaps.Tone(oak, 0.93f + (0.13f * VolumeModelBuilder.Rand(5, (int)stave)), 0.02f));
                px.A = 1f;
                float line = MathF.Abs(Noise.Value((x + (0.02f * Noise.Value(x * 6f, y * 3f, stave, 3))) * 22f, y * 1.1f, stave * 9f, 4));
                px.Light(-0.16f * Smooth(0.12f, 0.02f, line));
                px.Light(-0.5f * Smooth(0.02f, 0.006f, Math.Min(f, 1f - f) * 0.24f));
                px.Light(0.12f * Smooth(0.03f, 0.018f, MathF.Abs((Math.Min(f, 1f - f) * 0.24f) - 0.036f)));
            });
            s.Each(BarrelLid, (ref Texel px) =>
            {
                const int Boards = 3;
                float x = (px.S - 0.5f) * 0.52f, y = (px.T - 0.5f) * 0.52f, at = px.S * Boards, board = MathF.Floor(at), f = at - board, r = MathF.Sqrt((x * x) + (y * y));
                px.Set(SlingshotPhysicsMatcaps.Tone(oak, 0.98f + (0.1f * VolumeModelBuilder.Rand(8, (int)board)), 0f).Lighten(0.08f));
                px.A = 1f;
                float line = MathF.Abs(Noise.Value((x + (0.02f * Noise.Value(x * 6f, y * 3f, board, 3))) * 20f, y * 1.1f, board * 9f, 6));
                px.Light(-0.13f * Smooth(0.12f, 0.02f, line));
                px.Light(-0.42f * Smooth(0.014f, 0.004f, Math.Min(f, 1f - f) * 0.173f));
                px.Light(-0.3f * Smooth(0.215f, 0.255f, r));
            });
        }

        /// <summary>The four emblems over their outlines' boxes: light all over, each with the one line that makes it itself.</summary>
        private static void Marks(SheetPainter s)
        {
            // A flower: its petals parted by a line each, a golden middle.
            s.Each(Emblems[0], (ref Texel px) =>
            {
                float x = (px.S - 0.5f) * 2f, y = (0.5f - px.T) * 2f, r = MathF.Sqrt((x * x) + (y * y)), a = MathF.Atan2(y, x);
                px.Set(Rgba.White);
                px.A = 1f;
                float between = MathF.Abs(MathF.Cos(2.5f * (a - (Pi / 2f))));
                px.Light(-0.26f * Smooth(0.2f, 0.04f, between) * Smooth(0.24f, 0.4f, r));
                px.Light(-0.14f * Smooth(0.5f, 0.3f, r));
                px.Mix(Gold, Smooth(0.33f, 0.3f, r));
                px.Light(-0.3f * Smooth(0.03f, 0.005f, MathF.Abs(r - 0.325f)));
                px.Light(0.35f * Smooth(0.16f, 0.05f, MathF.Sqrt(Sq(x + 0.09f) + Sq(y - 0.1f))));
            });

            // A leaf: its rib and its veins, on a side's stone (white, for its colour) and as an emblem, in fresh green in a light rim.
            foreach (bool carved in new[] { true, false })
            {
                s.Each(carved ? CarvedLeaf : Emblems[1], (ref Texel px) =>
                {
                    (float x, float y) = On(px, LeafShape);
                    float rim = Rim(px, LeafShape), side = MathF.Abs(x), step = (y - (0.75f * side)) * 2.9f, f = MathF.Abs(step - MathF.Round(step)) / 2.9f;
                    px.Set(carved ? Rgba.White : Ivory);
                    px.A = 1f;
                    if (!carved)
                    {
                        px.Mix(C.GardenLeaf1.Mix(C.Foliage, 0.2f), rim);
                    }

                    px.Light(rim * ((-0.36f * Smooth(0.05f, 0.02f, side)) - (0.27f * Smooth(0.036f, 0.014f, f) * Smooth(0.5f, 0.36f, side) * Smooth(0.62f, 0.45f, y) * (y > -0.7f ? 1f : 0f)) + (x > 0f ? -0.07f : 0.05f)));
                });
            }

            // A drop: water in a light rim, a bright bow in its lower left, a gleam at its shoulder.
            s.Each(Emblems[2], (ref Texel px) =>
            {
                (float x, float y) = On(px, Droplet);
                float rim = Rim(px, Droplet);
                px.Set(Ivory);
                px.A = 1f;
                px.Mix(C.GardenGemI.Mix(C.ButtonBlue, 0.42f + (0.2f * Smooth(0.6f, -0.8f, y))), rim);
                float bow = MathF.Abs(MathF.Sqrt((x * x) + Sq(y + 0.34f)) - 0.35f), a = MathF.Atan2(y + 0.34f, x);
                px.Mix(Rgba.White, 0.85f * Smooth(0.07f, 0.035f, bow) * (a < -1.7f || a > 2.7f ? 1f : 0f));
            });

            // An acorn: a golden nut under a brown crossed cap, in a light rim.
            s.Each(Emblems[3], (ref Texel px) =>
            {
                (float x, float y) = On(px, Nut);
                float rim = Math.Max(Rim(px, Nut), Smooth(0.6f, 0.66f, y) * Smooth(0.94f, 0.9f, y) * Smooth(0.12f, 0.08f, MathF.Abs(x)));
                bool cap = y > 0.11f;
                px.Set(Ivory);
                px.A = 1f;
                px.Mix(cap ? C.WoodDark.Mix(C.ButtonOrange, 0.28f) : C.ButtonOrange.Mix(C.MedalGold, 0.35f), rim);
                if (cap)
                {
                    float bow = y + (0.35f * x * x), p = (x + bow) * 3.1f, q = (x - bow) * 3.1f;
                    float cross = Math.Min(MathF.Abs(p - MathF.Round(p)), MathF.Abs(q - MathF.Round(q))) / 3.1f;
                    px.Light(-0.3f * rim * Smooth(0.036f, 0.014f, cross) * Smooth(0.78f, 0.7f, y));
                }
                else
                {
                    px.Light(rim * ((0.4f * Smooth(0.13f, 0.05f, MathF.Abs(x + 0.24f)) * Smooth(-0.6f, -0.3f, y)) - (0.1f * Smooth(0.1f, 0.5f, x))));
                }

                px.Mix(Ivory, Smooth(0.05f, 0.025f, MathF.Abs(y - 0.12f)) * Smooth(0.8f, 0.7f, MathF.Abs(x)));
            });
        }

        /// <summary>Where a texel of an emblem's region is in its outline's own measure (y up).</summary>
        private static (float X, float Y) On(in Texel px, float[] outline)
        {
            float x0 = float.MaxValue, x1 = float.MinValue, y0 = float.MaxValue, y1 = float.MinValue;
            for (int i = 0; i < outline.Length; i += 2)
            {
                (x0, x1, y0, y1) = (Math.Min(x0, outline[i]), Math.Max(x1, outline[i]), Math.Min(y0, outline[i + 1]), Math.Max(y1, outline[i + 1]));
            }

            return (x0 + (px.S * (x1 - x0)), y1 - (px.T * (y1 - y0)));
        }

        /// <summary>0 in an emblem's light rim, 1 inside it.</summary>
        private static float Rim(in Texel px, float[] outline)
        {
            (float x, float y) = On(px, outline);
            return Smooth(-0.13f, -0.165f, SheetPainter.Distance(outline, x, y));
        }

        /// <summary>A churn's enamel in white, a shade deeper toward its foot.</summary>
        private static void Churn(SheetPainter s)
        {
            s.Each(ChurnSide, (ref Texel px) =>
            {
                px.Set(Rgba.White);
                px.A = 1f;
                px.Light(0.03f * Noise.Fbm(px.Dx * 5f, px.Y * 5f, px.Dz * 5f, 3, 3));
                px.Light(-0.1f * Smooth(0.86f, 1f, px.T));
                px.Light(0.06f * Smooth(0.3f, 0f, px.T));
            });
        }

        /// <summary>A toadstool's skin half way round it, in white for its colour, its spots light: big ones low, small ones near its top.</summary>
        private static void Cap(SheetPainter s) => s.Each(CapSide, (ref Texel px) =>
        {
            px.Set(Rgba.White);
            px.A = 1f;
            px.Light(0.03f * Noise.Fbm(px.Dx * 5f, px.Y * 5f, px.Dz * 5f, 7, 3));
        });

        private static readonly float[] Spot = Polar(12, _ => 1f);

        /// <summary>A gable's tiles in white, each course's, and its front: plaster, a shade under the tiles.</summary>
        private static void Roof(SheetPainter s)
        {
            s.Each(TileFace, (ref Texel px) =>
            {
                const int Tiles = 3;
                float at = px.T * Tiles, tile = MathF.Floor(at), f = at - tile;
                px.Set(Rgba.White);
                px.A = 1f;
                px.Light((0.1f * VolumeModelBuilder.Rand(3, (int)tile)) - 0.05f);
                px.Light(0.14f * MathF.Sin(f * Pi));

                // Their joints broad and soft: from the front a course is a dozen pixels deep, a thin line would break up. The next course's shade over the upper end.
                px.Light(-0.22f * Smooth(0.14f, 0.02f, Math.Min(f, 1f - f)));
                px.Light(-0.3f * Smooth(0.86f, 1f, px.S));
                px.Light(0.03f * Noise.Fbm(px.X * 14f, px.Y * 14f, 1f, 5, 3));
            });
            // The slopes' front board: its upper edge in the light, a shade where the wall meets it.
            s.Each(Barge, (ref Texel px) =>
            {
                px.Set(Rgba.White);
                px.A = 1f;
                px.Light((0.16f * Smooth(0.42f, 0.16f, px.S)) - (0.2f * Smooth(0.62f, 1f, px.S)));
            });
            s.Each(GableFace, (ref Texel px) =>
            {
                float x = (px.S - 0.5f) * 2f, under = (1f - MathF.Abs(x)) - (1f - px.T);
                px.Set(Rgba.White);
                px.A = 1f;
                px.Light(0.05f * Noise.Fbm(px.X * 4f, px.Y * 4f, 1f, 7, 3));
                px.Light(-0.24f * Smooth(0.2f, 0f, under));
                px.Light(-0.12f * Smooth(0.86f, 1f, px.T));
            });
        }

        /// <summary>The jams with their fruit hanging in them, the glass, the lids' ribbed side.</summary>
        private static void Jam(SheetPainter s)
        {
            for (int i = 0; i < PhysicsSet.Fruits; i++)
            {
                Rgba jam = JamOf(i);
                int seed = 11 + i;
                s.Each(JamSide[i], (ref Texel px) =>
                {
                    px.Set(jam);
                    px.A = 1f;
                    px.Light((0.24f * Smooth(1f, 0.1f, px.T)) - 0.04f);
                    Noise.Cells(px.Dx * 6f, px.Dy * 6f, px.Dz * 6f, seed, out float near, out _, out float id);
                    Noise.Cells((px.Dx * 6f) + 0.05f, (px.Dy * 6f) + 0.16f, px.Dz * 6f, seed, out float toward, out _, out _);
                    float fruit = Smooth(0.42f, 0.36f, near) * (id > 0.35f ? 1f : 0f);
                    px.Light(fruit * (0.05f + (0.9f * (toward - near))));
                });
            }

            s.Each(GlassSide, (ref Texel px) =>
            {
                px.Set(C.FxGlass.Mix(Rgba.White, 0.3f));
                float foot = Smooth(0.9f, 0.97f, px.T), line = Smooth(0.022f, 0.008f, MathF.Abs(px.T - 0.92f));
                px.Light(0.5f * line);
                px.A = 0.03f + (0.36f * foot) + (0.45f * line) + (0.3f * Smooth(0.12f, 0.03f, px.T));
            });
            s.Each(LidSide, (ref Texel px) =>
            {
                float rib = MathF.Sin(px.S * 2f * Pi * 11f);
                px.Set(Rgba.White);
                px.A = 1f;
                px.Light((0.17f * rib * Smooth(0.1f, 0.25f, px.T) * Smooth(0.9f, 0.75f, px.T)) - (0.16f * Smooth(0.7f, 1f, px.T)));
            });
        }

        private static void Pot(SheetPainter s)
        {
            s.Each(PotSide, (ref Texel px) =>
            {
                px.Set(Rgba.White);
                px.A = 1f;
                px.Light(0.05f * Noise.Fbm(px.Dx * 6f, px.Y * 6f, px.Dz * 6f, 9, 3));
                px.Light(-0.24f * Smooth(0.16f, 0f, px.T));
                px.Light(-0.1f * Smooth(0.8f, 1f, px.T));
            });
            s.Soil(SoilTop, C.WoodDark.Darken(0.3f), 3);
            s.LeafBlade(LeafBlade, C.Foliage.Mix(C.LawnLight, 0.35f), 5);
        }

        /// <summary>The cracks a struck thing shows, dark with a light lip, the rest clear; and wood freshly split.</summary>
        private static void Broken(SheetPainter s)
        {
            (float X0, float Y0, float X1, float Y1, float Wide)[] lines =
            {
                (-0.5f, -0.2f, -0.2f, -0.12f, 0.028f), (-0.2f, -0.12f, 0.02f, 0.06f, 0.036f), (0.02f, 0.06f, 0.2f, 0.04f, 0.034f), (0.2f, 0.04f, 0.5f, 0.24f, 0.026f),
                (0.02f, 0.06f, -0.06f, 0.28f, 0.026f), (-0.06f, 0.28f, 0.02f, 0.5f, 0.018f), (0.2f, 0.04f, 0.24f, -0.24f, 0.024f), (0.24f, -0.24f, 0.36f, -0.44f, 0.014f), (-0.2f, -0.12f, -0.14f, -0.36f, 0.018f),
            };
            Rgba dark = C.WoodDarkLine.Darken(0.15f);
            s.Each(Cracks, (ref Texel px) =>
            {
                float x = px.S - 0.5f, y = px.T - 0.5f, rough = 0.014f * Noise.Fbm(x * 16f, y * 16f, 1f, 5, 2);
                float cut = Far(x + rough, y + rough), lip = Far(x + rough - 0.018f, y + rough - 0.022f);
                px.Set(cut < lip + 0.004f ? dark : Rgba.White);
                px.A = Math.Max(0.92f * Smooth(0.007f, -0.004f, cut), 0.55f * Smooth(0.004f, -0.005f, lip));
            });
            s.Wood(Split, C.WoodLight.Mix(C.MedalGold, 0.2f).Lighten(0.1f), 6, 0.3f, 1.2f, 0f);

            // How far a point is from the nearest crack's edge: each tapers toward its end.
            float Far(float x, float y)
            {
                float best = 1f;
                foreach ((float x0, float y0, float x1, float y1, float wide) in lines)
                {
                    float ex = x1 - x0, ey = y1 - y0, t = Math.Clamp((((x - x0) * ex) + ((y - y0) * ey)) / ((ex * ex) + (ey * ey)), 0f, 1f);
                    best = Math.Min(best, MathF.Sqrt(Sq(x - x0 - (ex * t)) + Sq(y - y0 - (ey * t))) - (wide / 2f * (1f - (0.3f * t))));
                }

                return best;
            }
        }

        // ---- The forms ----

        /// <summary>Builds the form (<see cref="IVolumeForms.Form"/>): once a key.</summary>
        public static void Build(VolumeModelBuilder m, in VolumeItem item)
        {
            int look = Look(item);
            bool cracked = item.Damage > 0;
            if (item.Design >= PictureDesign && Pictured(m, item.Kind, item.Design >= RaisedDesign))
            {
                return;
            }

            m.Sheet(Sheet);
            if (item.Design % PictureDesign >= LooseDesign)
            {
                Bloom(m, Palettes[look]);
                return;
            }

            switch (item.Kind)
            {
                case PhysicsItemKind.Block:
                    Block(m, Palettes[look / PhysicsSet.Emblems], look % PhysicsSet.Emblems, cracked);
                    break;
                case PhysicsItemKind.Beam:
                    Beam(m, Palettes[look]);
                    break;
                case PhysicsItemKind.Barrel:
                    Barrel(m, Palettes[look], cracked);
                    break;
                case PhysicsItemKind.Churn:
                    Churn(m, Palettes[look]);
                    break;
                case PhysicsItemKind.Preserve:
                    Preserve(m, look);
                    break;
                case PhysicsItemKind.Planter:
                    Planter(m, Palettes[look], cracked, Open(item) && item.Design < BareDesign);
                    break;
                case PhysicsItemKind.Toadstool:
                    Toadstool(m);
                    break;
                case PhysicsItemKind.Gable:
                    Gable(m, Palettes[look], cracked);
                    break;
            }
        }

        private static float[] OutlineOf(int emblem) => emblem switch { 0 => Flower, 1 => LeafShape, 2 => Droplet, _ => Nut };

        /// <summary>One emblem on the side facing −z: about <paramref name="size"/> cells across.</summary>
        private static void Mark(VolumeModelBuilder m, int emblem, float size, float high, Rgba color, VolumeFamily family = VolumeFamily.Wood, Func<float, float>? radiusAt = null, float gloss = 0.7f, bool carved = false)
        {
            float scale = size / 2f * (emblem == 0 ? 1f : 1.05f);
            m.Emblem(OutlineOf(emblem), scale, high, 0.042f, VolumePaint.Of(family, carved ? CarvedLeaf : Emblems[emblem], gloss).With(color), radiusAt);
        }

        /// <summary>A block of painted wood: thick round edges, a sunk panel on every side, the emblem raised in the four that stand.</summary>
        private static void Block(VolumeModelBuilder m, Palette c, int emblem, bool cracked)
        {
            VolumePaint side = VolumePaint.Of(VolumeFamily.Wood, BlockSide).With(c.Block), other = VolumePaint.Of(VolumeFamily.Wood, BlockSide2).With(c.Block);
            m.Coffer(U, U, U, Round, Frame, Sunk, new VolumeFaces { Front = side, Back = side, Left = other, Right = other, Top = other, Bottom = other });
            for (int k = 0; k < 4; k++)
            {
                m.Push().Turn(0f, 1f, 0f, k * Pi / 2f).At(0f, 0f, -H + Sunk);
                Mark(m, emblem, 0.38f, 0.024f, Rgba.White);
                m.Pop();
                if (cracked)
                {
                    // Turned a quarter on each side, so two that show are not a stamp.
                    m.Push().Turn(0f, 1f, 0f, k * Pi / 2f).At(0f, 0f, -H - 0.001f).Turn(0f, 0f, 1f, k * Pi / 2f);
                    m.Patch(U - 0.06f, U - 0.06f, CrackPaint);
                    m.Pop();
                }
            }
        }

        private static VolumePaint CrackPaint => new VolumePaint(VolumeFamily.Matte, Rgba.White, Cracks, 0f, 1, clear: true);

        /// <summary>Cracks round a turned body's front and back, over whatever stands on it.</summary>
        private static void CrackRound(VolumeModelBuilder m, float r0, float y0, float r1, float y1, float share)
        {
            m.Band(r0, y0, r1, y1, share, CrackPaint, 0.15f, -1, 0.001f, 18);
            m.Band(r0, y0, r1, y1, share, CrackPaint, Pi, -1, 0.001f, 18);
        }

        private static void Beam(VolumeModelBuilder m, Palette c)
        {
            VolumePaint side = VolumePaint.Of(VolumeFamily.Porcelain, BeamSide, 0f).With(c.Stone), other = VolumePaint.Of(VolumeFamily.Porcelain, BeamSide2, 0f).With(c.Stone), end = VolumePaint.Of(VolumeFamily.Porcelain, BeamEnd, 0f).With(c.Stone);
            m.Coffer(U, 3f * U, U, 0.075f, 0.05f, 0.018f, new VolumeFaces { Front = side, Back = side, Left = other, Right = other, Top = end, Bottom = end }, 0.32f);
            for (int k = 0; k < 4; k++)
            {
                m.Push().Turn(0f, 1f, 0f, k * Pi / 2f).At(0f, 0f, -H + 0.018f);
                Mark(m, 1, 0.42f, 0.018f, c.Leaf, carved: true);
                m.Pop();
            }
        }

        private static void Barrel(VolumeModelBuilder m, Palette c, bool cracked)
        {
            VolumePaint lid = VolumePaint.Of(VolumeFamily.Wood, BarrelLid), stave = VolumePaint.Of(VolumeFamily.Wood, BarrelSide, 1f, 2), hoop = new VolumePaint(VolumeFamily.Lacquer, c.Bright, default, 0.55f);
            VolumePaint rim = new VolumePaint(VolumeFamily.Wood, C.WoodMid.Mix(C.ButtonOrange, 0.5f).Lighten(0.2f));
            const float In = 0.022f;
            m.Lathe(new VolumeProfile().Paint(lid).To(0f, -H + In).To(0.246f, -H + In).Paint(rim).To(0.254f, -H).To(0.284f, -H)
                .Paint(stave).To(0.289f, -0.262f).Paint(hoop).To(0.301f, -0.256f).To(0.31f, -0.176f).To(0.299f, -0.17f).Paint(stave).To(0.304f, 0f).To(0.299f, 0.17f)
                .Paint(hoop).To(0.31f, 0.176f).To(0.301f, 0.256f).To(0.289f, 0.262f).Paint(stave).To(0.284f, H).Paint(rim).To(0.254f, H).Paint(lid).To(0.246f, H - In).To(0f, H - In), 18);
            for (int k = 0; k < 2; k++)
            {
                m.Push().Turn(0f, 1f, 0f, k * Pi);
                Mark(m, 3, 0.31f, 0.018f, Rgba.White, VolumeFamily.Wood, _ => 0.302f);
                m.Pop();
                m.Push().Turn(1f, 0f, 0f, k == 0 ? Pi / 2f : -Pi / 2f).At(0f, 0f, -H + In);
                Mark(m, 3, 0.36f, 0.018f, Rgba.White);
                m.Pop();
            }

            if (cracked)
            {
                CrackRound(m, 0.319f, -0.3f, 0.319f, 0.3f, 0.36f);
            }
        }

        /// <summary>An enamel milk churn: a straight body as broad as its unit, its shoulder drawn in to a neck with an ear at each side, a broad lid that carries.</summary>
        private static void Churn(VolumeModelBuilder m, Palette c)
        {
            float top = 1.5f * U;
            VolumePaint trim = new VolumePaint(VolumeFamily.Porcelain, Ivory, default, 0.6f), body = VolumePaint.Of(VolumeFamily.Porcelain, ChurnSide, 0.8f, 2).With(c.Bright);
            m.Lathe(new VolumeProfile().Paint(trim).To(0f, -top).To(0.27f, -top).Round(0.316f, -top, 0.03f).Round(0.316f, -top + 0.12f, 0.02f).To(0.3f, -top + 0.13f)
                .Paint(body).To(0.3f, 0.14f).Curve(0.3f, 0.29f, 0.235f, 0.37f, 3).Curve(0.19f, 0.43f, 0.19f, 0.52f, 2).To(0.195f, 0.64f)
                .Paint(trim).To(0.23f, 0.65f).Round(0.318f, 0.71f, 0.03f).Round(0.318f, top - 0.03f, 0.03f).Round(0.29f, top, 0.02f).To(0.24f, top).To(0.232f, top - 0.012f)
                .Paint(new VolumePaint(VolumeFamily.Lacquer, c.Bright, default, 0.5f)).To(0f, top - 0.012f), 16);
            for (int k = 0; k < 2; k++)
            {
                m.Push().Turn(0f, 1f, 0f, k * Pi).At(0f, -0.2f, 0f);
                Mark(m, 2, 0.54f, 0.018f, Rgba.White, VolumeFamily.Porcelain, _ => 0.3f, 0.7f);
                m.Pop();
                float side = k == 0 ? 1f : -1f;
                m.Tube(new[] { side * 0.262f, 0.28f, 0f, side * 0.297f, 0.42f, 0f, side * 0.28f, 0.53f, 0f, side * 0.18f, 0.57f, 0f }, 0.021f, 0.021f, trim, -1f, 5, 2, LoftEnd.Flat, LoftEnd.Flat);
            }
        }

        /// <summary>A squat jar of jam with a broad lid; the owner's fruit picture big on its front and back and on the lid.</summary>
        private static void Preserve(VolumeModelBuilder m, int fruit)
        {
            (int picture, float pictureShare, Rgba rim) = LidOf(fruit);
            Rgba jam = JamOf(fruit);
            float neck = H - (U * PhysicsVolumes.SetLidShare);
            m.Lathe(new VolumeProfile().Paint(new VolumePaint(VolumeFamily.Honey, jam, default, 0f)).To(0f, -H + 0.02f).To(0.24f, -H + 0.02f).Paint(VolumePaint.Of(VolumeFamily.Honey, JamSide[fruit], 0f, 2)).Round(0.304f, -H + 0.02f, 0.07f)
                .To(0.304f, neck - 0.07f).Paint(new VolumePaint(VolumeFamily.Honey, jam.Lighten(0.12f), default, 0f)).To(0.29f, neck - 0.045f).To(0f, neck - 0.045f), 18);
            m.Lathe(new VolumeProfile().Paint(new VolumePaint(VolumeFamily.Glass, C.FxGlass.WithAlpha(0.14f))).To(0f, -H + 0.004f).To(0.24f, -H).Paint(VolumePaint.Of(VolumeFamily.Glass, GlassSide, 1f, 4, clear: true)).Round(0.318f, -H, 0.08f)
                .To(0.318f, neck - 0.09f).Curve(0.318f, neck - 0.02f, 0.29f, neck, 3), 18);
            m.Lathe(new VolumeProfile().Paint(new VolumePaint(VolumeFamily.Matte, SlingshotPhysicsMatcaps.Tone(rim, 0.6f))).To(0f, neck + 0.0005f).To(0.3f, neck + 0.0005f)
                .Paint(new VolumePaint(VolumeFamily.Lacquer, rim, LidSide, 0.7f, 2)).Round(0.306f, neck + 0.001f, 0.008f).To(0.306f, H - 0.03f).Round(0.304f, H - 0.001f, 0.026f).Paint(new VolumePaint(VolumeFamily.Lacquer, rim, default, 0.5f)).To(0.27f, H - 0.001f), 18);
            m.Disc(0.27f, H - 0.001f, new VolumePaint(VolumeFamily.Porcelain, Rgba.White, default, 0.2f), picture, pictureShare, 0f, 18);
            const float Badge = 0.205f, R = 0.3185f;
            for (int k = 0; k < 2; k++)
            {
                m.Band(R, neck - 0.265f - Badge, R, neck - 0.265f + Badge, 2f * Badge / (2f * Pi * R), new VolumePaint(VolumeFamily.Porcelain, Rgba.White, default, 0f, 1, clear: true), k * Pi, picture, 0.001f, 26);
            }
        }

        private static void Planter(VolumeModelBuilder m, Palette c, bool cracked, bool blooms)
        {
            float rim = H - (U * PhysicsVolumes.SetRimShare), top = U * 0.46f, foot = top * 0.84f;
            VolumePaint glaze = VolumePaint.Of(VolumeFamily.Porcelain, PotSide, 0.7f, 2).With(c.Bright), light = VolumePaint.Of(VolumeFamily.Porcelain, ChurnSide, 0.7f, 2).With(Ivory), soil = VolumePaint.Of(VolumeFamily.Matte, SoilTop);
            m.Lathe(new VolumeProfile().Paint(new VolumePaint(VolumeFamily.Porcelain, c.Bright, default, 0f)).To(0f, -H).To(foot - 0.03f, -H).Paint(glaze).Round(foot, -H, 0.02f).To(top, rim).Paint(light).Round(0.317f, rim, 0.026f).Round(0.317f, H, 0.03f).Round(0.258f, H, 0.02f).To(0.25f, H - 0.06f)
                .Paint(soil).To(0.249f, H - 0.0598f).To(0f, H - 0.045f), 18);
            if (blooms)
            {
                Bloom(m, c);
            }

            float At(float y) => foot + ((top - foot) * (y - 0.055f + H - 0.045f) / (rim + H)) - 0.002f;
            for (int k = 0; k < 2; k++)
            {
                m.Push().Turn(0f, 1f, 0f, k * Pi).At(0f, -0.1f, 0f);
                Mark(m, 0, 0.32f, 0.018f, Ivory, VolumeFamily.Porcelain, y => At(y), 0.6f);
                m.Pop();
            }

            if (cracked)
            {
                CrackRound(m, At(-0.3f) + 0.03f, -0.3f, At(rim) + 0.026f, rim, 0.36f);
            }
        }

        /// <summary>What grows in an open pot: one plump flower on its stem, two leaves.</summary>
        private static void Bloom(VolumeModelBuilder m, Palette c)
        {
            var stem = new VolumePaint(VolumeFamily.Matte, C.Foliage.Mix(C.LawnLight, 0.3f));
            m.Tube(new[] { 0f, H - 0.05f, 0f, 0.012f, H + 0.08f, 0.01f, 0f, H + 0.2f, 0.02f }, 0.022f, 0.018f, stem, -1f, 6, 3, LoftEnd.Flat, LoftEnd.Flat);
            VolumePaint leaf = VolumePaint.Of(VolumeFamily.Matte, LeafBlade);
            m.Leaf(0f, H - 0.03f, 0f, 0.8f, 0.6f, -0.25f, -0.3f, 0.5f, -0.8f, 0.27f, 0.14f, leaf, 0.05f);
            m.Leaf(0f, H - 0.03f, 0f, -0.8f, 0.5f, -0.3f, 0.3f, 0.5f, -0.8f, 0.25f, 0.13f, leaf, 0.05f);

            // Its head looks at the viewer and a little up; its back is petals too.
            m.Push().At(0f, H + 0.21f, 0f).Turn(1f, 0f, 0f, 0.35f);
            m.Emblem(Flower, 0.17f, 0.045f, 0.06f, VolumePaint.Of(VolumeFamily.Porcelain, Emblems[0], 0f).With(c.Petals));
            m.Turn(0f, 1f, 0f, Pi);
            m.Emblem(Flower, 0.17f, 0.02f, 0.05f, new VolumePaint(VolumeFamily.Porcelain, c.Petals, default, 0f));
            m.Pop();
        }

        /// <summary>How far a toadstool's cap hangs over its unit (cells): nothing on the game's tables stands that near one.</summary>
        internal const float Overhang = 0.07f;

        /// <summary>
        /// A toadstool: a broad red cap a quarter wider than the barrel it may stand on, white spots raised on it, over pale gills and a short stout
        /// stem; always red, whatever the table's palette. (Two narrow pink domes on pale necks on two barrels were a joke nobody meant: the
        /// review of 2026-12-23.) The physics keeps its unit wide dome: the brim is drawn over it.
        /// </summary>
        private static void Toadstool(VolumeModelBuilder m)
        {
            const float Brim = (U / 2f) + Overhang, Low = -0.07f;
            VolumePaint skin = VolumePaint.Of(VolumeFamily.Porcelain, CapSide, 0.7f, 2).With(Amanita), light = new VolumePaint(VolumeFamily.Porcelain, Ivory, default, 0f), gills = new VolumePaint(VolumeFamily.Matte, C.CreamFace.Mix(C.MinigameStoneWarm, 0.4f));
            m.Lathe(new VolumeProfile().Paint(light).To(0f, -H).To(0.19f, -H).Round(0.225f, -H, 0.035f).Curve(0.185f, -0.22f, 0.19f, -0.13f, 3).Paint(gills).To(0.355f, -0.145f)
                .Paint(skin).Curve(0.402f, -0.14f, Brim, Low, 3).Curve(0.395f, 0.11f, 0.283f, 0.205f, 5).Curve(0.17f, 0.315f, 0f, H, 5), 22);

            // The dome's radius at a height, for the spots to lie on it.
            static float At(float y) => Brim * MathF.Sqrt(Math.Max(0.02f, 1f - MathF.Pow(Math.Max(0f, y - Low) / (H - Low), 2f)));
            foreach ((float turn, float y, float size) in new[] { (-0.12f, 0.06f, 0.115f), (0.98f, -0.01f, 0.08f), (2.05f, 0.06f, 0.11f), (3.2f, 0.01f, 0.09f), (4.2f, 0.07f, 0.1f), (5.3f, 0f, 0.09f), (0.8f, 0.2f, 0.065f), (3.0f, 0.2f, 0.065f), (5.2f, 0.19f, 0.06f) })
            {
                float r = At(y), lean = MathF.Atan2(At(y - 0.03f) - At(y + 0.03f), 0.06f);
                m.Push().Turn(0f, 1f, 0f, turn).At(0f, y, -r + 0.004f).Turn(1f, 0f, 0f, lean);
                m.Emblem(Spot, size, 0.014f, 0.04f, light);
                m.Pop();
            }
        }

        private static void Gable(VolumeModelBuilder m, Palette c, bool cracked)
        {
            const float Half = 1.5f * U, Thick = 0.15f;
            const int Rows = 4;
            float slope = MathF.Sqrt((Half * Half) + (U * U));
            VolumePaint tile = VolumePaint.Of(VolumeFamily.Clay, TileFace).With(c.Tile);

            // The slopes' front edge, a painted board as deep as a hand: from straight before it, it is all that shows of the roof's colour.
            VolumePaint tileEnd = VolumePaint.Of(VolumeFamily.Lacquer, Barge, 0.35f).With(SlingshotPhysicsMatcaps.Tone(c.Tile, 1.04f));

            // The wall under the tiles, its flower on both faces.
            float inX = Half - (Thick * slope / U), inY = H - (Thick * slope / Half);
            m.Panel(new[] { -inX, -H, inX, -H, 0f, inY }, U - 0.09f, 0.012f, VolumePaint.Of(VolumeFamily.Porcelain, GableFace, 0f).With(c.Stone), new VolumePaint(VolumeFamily.Wood, c.Stone), 0f, -0.12f);
            for (int k = 0; k < 2; k++)
            {
                m.Push().Turn(0f, 1f, 0f, k * Pi).At(0f, -0.125f, -H + 0.045f);
                Mark(m, 0, 0.29f, 0.022f, c.Cap, VolumeFamily.Wood);
                m.Pop();
            }

            if (cracked)
            {
                for (int k = 0; k < 2; k++)
                {
                    m.Push().Turn(0f, 1f, 0f, k * Pi).At(0.02f, -0.07f, -H + 0.02f);
                    m.Patch(0.62f, 0.44f, CrackPaint);
                    m.Pop();
                }
            }

            // The courses from the eaves up, each lying on the one under it.
            for (int side = -1; side <= 1; side += 2)
            {
                m.Shingles(side, Half, -H, H, U, Thick, Rows, 0.036f, tile, tileEnd);
            }
        }

        /// <summary>How the wooden ones split (made after the sheet their insides are cut from).</summary>
        private static class Grains
        {
            public static readonly VolumeGrain Block = new VolumeGrain(true, new[] { -0.12f, 0.1f }, 0.42f, 0.06f, Sheet, Split, Rgba.White);
            public static readonly VolumeGrain Staves = new VolumeGrain(true, new[] { -0.21f, -0.08f, 0.07f, 0.2f }, 0.5f, 0.07f, Sheet, Split, Rgba.White, round: true, cap: H - 0.02f);
        }

        /// <summary>What each is inside when it breaks.</summary>
        public static VolumeBreak Break(in VolumeItem item)
        {
            Palette c = Palettes[item.Kind == PhysicsItemKind.Block ? Look(item) / PhysicsSet.Emblems : item.Kind == PhysicsItemKind.Preserve ? 0 : Look(item)];
            Rgba fresh = C.WoodLight.Mix(C.MedalGold, 0.2f).Lighten(0.12f);
            switch (item.Kind)
            {
                case PhysicsItemKind.Preserve:
                    return new VolumeBreak(C.FxGlass.Mix(JamOf(Look(item)), 0.3f).WithAlpha(0.62f), 0.026f, JamOf(Look(item)), 18);
                case PhysicsItemKind.Toadstool:
                    return new VolumeBreak(Ivory, 0.08f, Ivory.Mix(Amanita, 0.25f), 12, wet: false);
                case PhysicsItemKind.Block:
                    return new VolumeBreak(fresh, 0.08f, C.WoodLight.Mix(C.WoodMid, 0.4f), 12, wet: false, grain: Grains.Block);
                case PhysicsItemKind.Barrel:
                    return new VolumeBreak(fresh, 0.05f, C.WoodLight.Mix(C.WoodMid, 0.4f), 12, wet: false, grain: Grains.Staves);
                case PhysicsItemKind.Planter:
                    return new VolumeBreak(C.CreamFace.Mix(C.ButtonOrange, 0.3f), 0.055f, C.WoodDark.Darken(0.2f), 22, wet: false, bare: Open(item) ? item.Design + BareDesign : 0, loose: Open(item) ? item.Design + LooseDesign : 0);
                case PhysicsItemKind.Gable:
                    return new VolumeBreak(C.ButtonOrange.Mix(C.CreamFace, 0.45f), 0.08f, C.ButtonOrange.Mix(C.CreamFace, 0.3f), 20, wet: false, seeds: 18);
                default:
                    return default;
            }
        }
    }
}
