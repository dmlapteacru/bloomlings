using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The things of a laid table in Twig's Slingshot+ as whole forms (the owner's word of 2026-12-21: "the objects, their
    /// textures, so the objects look more like themselves"): jam jars, bottles of lemonade, cups, plates, vases, apples, flower
    /// pots, honey pots, watering cans and tins. Each is turned, bent or built inside its colliders
    /// (<see cref="PhysicsVolumes.Parts"/>) and wears a painted sheet of its own; the kinds that come in packs have several
    /// looks, one chosen by the piece's id, so a wall of them is no stamp.
    /// <para>What only a thing with nothing on it can have (flowers in a vase or a pot, tea in a cup, a dipper in the honey) is in
    /// its design (<see cref="Design(in PhysicsPlacement, IReadOnlyList{PhysicsPlacement})"/>): a piece without a design is one that may carry another or
    /// stand on its head.</para>
    /// </summary>
    internal static class SlingshotFormsTable
    {
        private const float Pi = (float)Math.PI;

        // The palette the kinds share (first: the fields below are made from it).
        private static readonly Rgba White = Rgba.White.Mix(C.CreamTop, 0.3f);

        /// <summary>A sunny yellow that stays yellow in the shade.</summary>
        private static readonly Rgba Sun = SlingshotPhysicsMatcaps.Tone(C.PetalCenter, 1f, 0.12f, 4f);

        /// <summary>How many looks each kind comes in (a jar's are its designs, <see cref="SlingshotPhysicsSkins"/>).</summary>
        public static int Looks(PhysicsItemKind kind) => kind switch
        {
            PhysicsItemKind.Bottle => 3,
            PhysicsItemKind.Cup => 4,
            PhysicsItemKind.Plate => 4,
            PhysicsItemKind.Vase => 3,
            PhysicsItemKind.Apple => 3,
            PhysicsItemKind.Pot => 3,
            PhysicsItemKind.HoneyPot => 2,
            PhysicsItemKind.WateringCan => 3,
            PhysicsItemKind.Can => 4,
            _ => 1,
        };

        /// <summary>Whether a form is one of these.</summary>
        public static bool Draws(PhysicsItemKind kind) => kind == PhysicsItemKind.Jar || Looks(kind) > 1;

        /// <summary>The sheet a kind wears, or null for one that is not one of these.</summary>
        public static VolumeSheet? SheetOf(PhysicsItemKind kind) => kind switch
        {
            PhysicsItemKind.Jar => JarSheet,
            PhysicsItemKind.Bottle => BottleSheet,
            PhysicsItemKind.Cup => CupSheet,
            PhysicsItemKind.Plate => PlateSheet,
            PhysicsItemKind.Vase => VaseSheet,
            PhysicsItemKind.Apple => AppleSheet,
            PhysicsItemKind.Pot => PotSheet,
            PhysicsItemKind.HoneyPot => HoneySheet,
            PhysicsItemKind.WateringCan => WaterSheet,
            PhysicsItemKind.Can => CanSheet,
            _ => null,
        };

        /// <summary>
        /// The design a stage's piece keeps however it turns: its look among its neighbours' (<see cref="Look(in PhysicsPlacement, IReadOnlyList{PhysicsPlacement})"/>)
        /// and whether it stands open: set down upright with nothing on it, so it may hold flowers, tea or a honey dipper (<see cref="IsOpen"/>).
        /// </summary>
        public static int Design(in PhysicsPlacement piece, IReadOnlyList<PhysicsPlacement> stage) =>
            SlingshotFormsSet.Draws(piece.Kind) ? SlingshotFormsSet.Design(piece, stage) : DesignOf(Look(piece, stage), IsOpen(piece, stage));

        /// <summary>The design of a look (0 up to <see cref="Looks"/>).</summary>
        public static int DesignOf(int look, bool open) => SlingshotFormsYard.DesignOf(look, open);

        /// <summary>Added to a look for a break (<see cref="VolumeBreak"/>): an open thing without what stands in it, and what stands in it alone.</summary>
        private const int BareDesign = 1000, LooseDesign = 2000;

        /// <summary>Whether a piece of a stage stands upright with nothing on it as the stage is set.</summary>
        public static bool IsOpen(in PhysicsPlacement piece, IReadOnlyList<PhysicsPlacement> stage)
        {
            if (piece.Pose != PhysicsPose.Upright)
            {
                return false;
            }

            for (int i = 0; i < stage.Count; i++)
            {
                PhysicsPlacement other = stage[i];
                float over = other.Y - (other.Height / 2f) - piece.Top;
                if (over > -0.05f && over < 0.5f && Math.Abs(other.X - piece.X) < (other.Width + piece.Width) / 2f * 0.96f && Math.Abs(other.Z - piece.Z) < (other.Depth + piece.Depth) / 2f * 0.96f)
                {
                    return false;
                }
            }

            return true;
        }

        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<IReadOnlyList<PhysicsPlacement>, int[]> s_worn = new System.Runtime.CompilerServices.ConditionalWeakTable<IReadOnlyList<PhysicsPlacement>, int[]>();

        /// <summary>
        /// The look (a jar's fruit) a stage's piece wears: each in turn the one its near neighbours of the same kind wear least, so
        /// a wall of tins has no rows, columns or runs of one label and all of a kind's looks are out about as often. By where
        /// the pieces are placed alone, so a table always comes the same.
        /// </summary>
        public static int Look(in PhysicsPlacement piece, IReadOnlyList<PhysicsPlacement> stage)
        {
            // A list a tool changes is dressed again.
            int[] looks = s_worn.GetValue(stage, Dress);
            if (looks.Length != stage.Count)
            {
                looks = Dress(stage);
            }

            for (int i = 0; i < stage.Count; i++)
            {
                PhysicsPlacement q = stage[i];
                if (q.Kind == piece.Kind && q.X == piece.X && q.Y == piece.Y && q.Z == piece.Z)
                {
                    return looks[i];
                }
            }

            return 0;
        }

        private static int[] Dress(IReadOnlyList<PhysicsPlacement> stage)
        {
            var looks = new int[stage.Count];
            Span<float> cost = stackalloc float[8];

            // The front row first: it is what the player sees whole.
            var order = new int[stage.Count];
            for (int i = 0; i < order.Length; i++)
            {
                order[i] = i;
            }

            Array.Sort(order, (a, b) => stage[a].Z != stage[b].Z ? stage[a].Z.CompareTo(stage[b].Z) : a.CompareTo(b));
            for (int o = 0; o < order.Length; o++)
            {
                int i = order[o];
                PhysicsPlacement piece = stage[i];
                int count = piece.Kind == PhysicsItemKind.Jar ? SlingshotPhysicsSkins.Fruits : Math.Max(Looks(piece.Kind), SlingshotFormsYard.Looks(piece.Kind));
                for (int k = 0; k < count; k++)
                {
                    cost[k] = 0.22f * VolumeModelBuilder.Rand(41 + (int)piece.Kind, (i * 8) + k + (stage.Count * 512));
                }

                for (int before = 0; before < o; before++)
                {
                    int j = order[before];
                    PhysicsPlacement q = stage[j];
                    if (q.Kind == piece.Kind)
                    {
                        // Nearness in pieces of its size; behind another counts less than beside or on it.
                        float x = 2f * (q.X - piece.X) / (q.Width + piece.Width), y = 2f * (q.Y - piece.Y) / (q.Height + piece.Height), z = 2f * (q.Z - piece.Z) / (q.Depth + piece.Depth);
                        float near = (x * x) + (y * y) + (2.5f * z * z);
                        for (int k = 0; k < count; k++)
                        {
                            cost[k] += SlingshotFormsYard.Alike(piece.Kind, k, looks[j]) * (0.06f + (1.6f / (0.4f + near)));
                        }
                    }
                }

                for (int k = 1; k < count; k++)
                {
                    looks[i] = cost[k] < cost[looks[i]] ? k : looks[i];
                }
            }

            return looks;
        }

        private static int Look(PhysicsItemKind kind, int id) => id < 0 ? 0 : (int)(Spread(id, 0.29f * (int)kind) * Looks(kind));

        /// <summary>
        /// A number in [0, 1) for a piece, by the golden ratio: pieces near one another in a pack (one, two or three apart) lie far
        /// apart in it, so a wall never has a run of one look.
        /// </summary>
        public static float Spread(int id, float from)
        {
            double x = from + (id * 0.6180339887);
            return Math.Min(0.99999f, (float)(x - Math.Floor(x)));
        }

        /// <summary>Three small turns of a label from the front, so a row of the same things is not a stamp.</summary>
        private static int Aside(int id) => id < 0 ? 0 : (int)((uint)(id * 7 + 1) % 3u);

        private static float AsideTurn(int aside) => aside == 0 ? 0f : aside == 1 ? 0.2f : -0.17f;

        /// <summary>The form's key (<see cref="IVolumeForms.FormKey"/>).</summary>
        public static long Key(in VolumeItem item)
        {
            long key = ((long)item.Kind + 1) << 40;
            if (item.Kind == PhysicsItemKind.Jar)
            {
                float width = item.Span > 0f ? item.Span : PhysicsVolumes.MediumJar;
                return key | ((long)(width * 1000f) << 16) | (uint)(item.Design << 4) | (uint)Aside(item.Id);
            }

            Of(item, out int look, out bool open);
            // What stands in it alone (LooseDesign) is the same whether the pot round it is cracked or not: the one made ahead is found.
            bool cracked = item.Damage > 0 && item.Design < LooseDesign && (item.Kind == PhysicsItemKind.Pot || item.Kind == PhysicsItemKind.HoneyPot);
            int aside = item.Kind == PhysicsItemKind.Can || item.Kind == PhysicsItemKind.Bottle ? Aside(item.Id) : 0;
            return key | (uint)(look << 8) | (uint)(aside << 5) | (item.Design >= BareDesign ? (uint)(item.Design / BareDesign) << 2 : 0u) | (open ? 2u : 0u) | (cracked ? 1u : 0u);
        }

        /// <summary>
        /// Builds a piece's other forms ahead: a jar's in its design when the item does not say it, an open thing's without what
        /// stands in it and that alone (its break's).
        /// </summary>
        public static void Prepare(IVolumeLook look, in VolumeItem item, int damage)
        {
            if (item.Kind == PhysicsItemKind.Jar && item.Design == 0)
            {
                VolumeForms.Of(look, item.Wearing(SlingshotPhysicsSkins.Design(item.Kind, item.Id)));
                return;
            }

            if (Draws(item.Kind) && item.Kind != PhysicsItemKind.Jar && Break(item) is { Loose: > 0 } broken)
            {
                VolumeForms.Of(look, item.With(damage, damage, 0f).Wearing(broken.Bare));
                VolumeForms.Of(look, item.Wearing(broken.Loose));
            }
        }

        private static void Of(in VolumeItem item, out int look, out bool open)
        {
            int design = item.Design % BareDesign;
            look = design > 0 ? ((design - 1) / 2) % Looks(item.Kind) : Look(item.Kind, item.Id);
            open = design > 0 && (design & 1) == 0;
        }

        /// <summary>Builds the form (<see cref="IVolumeForms.Form"/>).</summary>
        public static void Build(VolumeModelBuilder m, in VolumeItem item)
        {
            if (item.Kind == PhysicsItemKind.Jar)
            {
                Jar(m, item);
                return;
            }

            Of(item, out int look, out bool open);
            float turn = AsideTurn(Aside(item.Id));
            bool holds = item.Design < BareDesign;
            if (item.Design >= LooseDesign)
            {
                Loose(m, item.Kind, look);
                return;
            }

            switch (item.Kind)
            {
                case PhysicsItemKind.Bottle:
                    Bottle(m, look, turn);
                    break;
                case PhysicsItemKind.Cup:
                    Cup(m, look, open);
                    break;
                case PhysicsItemKind.Plate:
                    Plate(m, look);
                    break;
                case PhysicsItemKind.Vase:
                    Vase(m, look, open && holds);
                    break;
                case PhysicsItemKind.Apple:
                    Apple(m, look);
                    break;
                case PhysicsItemKind.Pot:
                    Pot(m, look, open, holds, item.Damage > 0);
                    break;
                case PhysicsItemKind.HoneyPot:
                    HoneyPot(m, look, open, holds, item.Damage > 0);
                    break;
                case PhysicsItemKind.WateringCan:
                    WateringCan(m, look);
                    break;
                case PhysicsItemKind.Can:
                    Can(m, look, turn);
                    break;
            }
        }

        /// <summary>What stands in an open thing, alone: a vase's or a pot's flowers, the honey's dipper.</summary>
        private static void Loose(VolumeModelBuilder m, PhysicsItemKind kind, int look)
        {
            switch (kind)
            {
                case PhysicsItemKind.Vase:
                    m.Sheet(VaseSheet);
                    Tulips(m, look);
                    break;
                case PhysicsItemKind.Pot:
                    m.Sheet(PotSheet);
                    Daisies(m, look);
                    break;
                default:
                    m.Sheet(HoneySheet);
                    Dipper(m);
                    break;
            }
        }

        /// <summary>What each is inside when it breaks: glass over its jam or its drink, white porcelain, raw clay and earth, honey, an apple's flesh.</summary>
        public static VolumeBreak Break(in VolumeItem item)
        {
            Of(item, out int look, out bool open);
            int bare = open ? BareDesign + DesignOf(look, true) : 0, loose = open ? LooseDesign + DesignOf(look, true) : 0;
            switch (item.Kind)
            {
                case PhysicsItemKind.Jar:
                {
                    Rgba jam = SlingshotPhysicsMatcaps.Tone(SlingshotPhysicsSkins.Jam(item.Design), 1.12f, 0.08f);
                    return new VolumeBreak(C.FxGlass.Mix(jam, 0.3f).WithAlpha(0.62f), 0.026f, jam, 18);
                }

                case PhysicsItemKind.Bottle:
                    return new VolumeBreak(C.FxGlass.Mix(Lemonade[look], 0.3f).WithAlpha(0.62f), 0.024f, Lemonade[look], 14);
                case PhysicsItemKind.Cup:
                    return new VolumeBreak(White.Mix(CupInk[look], 0.18f), 0.034f, C.WoodGrain.Mix(C.ButtonOrange, 0.5f), open ? 9 : 0);
                case PhysicsItemKind.Plate:
                    return new VolumeBreak(White, 0.028f);
                case PhysicsItemKind.Vase:
                    return new VolumeBreak(White, 0.034f, C.StateLink2.Lighten(0.25f), open ? 10 : 0, bare: bare, loose: loose);
                case PhysicsItemKind.Apple:
                    return new VolumeBreak(C.CreamTop.Mix(C.PetalCenter, 0.16f), 0.07f, C.PetalCenter.Mix(Rgba.White, 0.35f), 8, pip: C.WoodDark);
                case PhysicsItemKind.Pot:
                    return new VolumeBreak(Terracotta.Lighten(0.12f), 0.055f, Earth.Lighten(0.08f), 26, wet: false, bare: bare, loose: loose);
                case PhysicsItemKind.HoneyPot:
                    return new VolumeBreak(RawClay, 0.05f, C.FxFirefly.Mix(C.ButtonOrange, 0.55f), 22, bare: bare, loose: loose);
                default:
                    return default;
            }
        }

        // ---- Shapes to stamp (x, y pairs round 0, y up) ----

        private static readonly float[] Flower = Polar(40, a => 0.55f + (0.45f * MathF.Abs(MathF.Cos(2.5f * (a - (Pi / 2f))))));
        private static readonly float[] Round = Polar(24, _ => 1f);
        private static readonly float[] LeafShape = { -1f, 0f, -0.6f, 0.26f, 0f, 0.4f, 0.6f, 0.26f, 1f, 0f, 0.6f, -0.26f, 0f, -0.4f, -0.6f, -0.26f };
        private static readonly float[] Lemon = Polar(32, a => 0.72f + (0.28f * MathF.Pow(MathF.Abs(MathF.Cos(a)), 7f)) + (0.06f * MathF.Abs(MathF.Cos(a))));
        private static readonly float[] Tomato = Polar(32, a => 0.92f + (0.08f * MathF.Abs(MathF.Cos(a))) - (0.1f * MathF.Exp(-MathF.Pow((a - (Pi / 2f)) / 0.3f, 2f))));
        private static readonly float[] Calyx = Polar(50, a => 0.28f + (0.72f * MathF.Pow(MathF.Abs(MathF.Cos(2.5f * (a - (Pi / 2f)))), 3f)));
        private static readonly float[] Banner = RoundRect(1.6f, 1f, 0.36f);
        private static readonly float[] Heart = MakeHeart(36);

        /// <summary>A peach's fold: a thin curved sliver from its stem down.</summary>
        private static readonly float[] Crescent = { 0.12f, 0.96f, 0.26f, 0.6f, 0.32f, 0.2f, 0.29f, -0.2f, 0.16f, -0.55f, 0.24f, -0.2f, 0.255f, 0.2f, 0.19f, 0.6f };

        private static float[] Polar(int n, Func<float, float> radius)
        {
            var p = new float[n * 2];
            for (int i = 0; i < n; i++)
            {
                float a = i * 2f * Pi / n;
                (p[i * 2], p[(i * 2) + 1]) = (radius(a) * MathF.Cos(a), radius(a) * MathF.Sin(a));
            }

            return p;
        }

        private static float[] MakeHeart(int n)
        {
            var p = new float[n * 2];
            for (int i = 0; i < n; i++)
            {
                float a = i * 2f * Pi / n, s = MathF.Sin(a);
                p[i * 2] = s * s * s;
                p[(i * 2) + 1] = ((13f * MathF.Cos(a)) - (5f * MathF.Cos(2f * a)) - (2f * MathF.Cos(3f * a)) - MathF.Cos(4f * a)) / 16f;
            }

            return p;
        }

        private static float[] RoundRect(float width, float height, float radius)
        {
            var p = new float[24 * 2];
            for (int i = 0; i < 24; i++)
            {
                int corner = i / 6;
                float a = (corner * Pi / 2f) + ((i % 6) * Pi / 10f), cx = corner == 0 || corner == 3 ? 1f : -1f, cy = corner < 2 ? 1f : -1f;
                p[i * 2] = (cx * ((width / 2f) - radius)) + (radius * MathF.Cos(a));
                p[(i * 2) + 1] = (cy * ((height / 2f) - radius)) + (radius * MathF.Sin(a));
            }

            return p;
        }

        /// <summary>The turn that brings a picture that goes round a body twice to its front (its two meet there else).</summary>
        private const float Aback = Pi / 2f;

        private static float Smooth(float a, float b, float x) => SheetPainter.Smooth(a, b, x);

        /// <summary>A flower stamped with its middle and two leaves under it (sizes in the region's cells).</summary>
        private static void Bloom(SheetPainter s, VolumeRegion r, float x, float y, float size, float turn, Rgba petals, Rgba leaf)
        {
            float w = r.Width / (float)VolumeSheet.TexelsPerCell, h = r.Height / (float)VolumeSheet.TexelsPerCell;
            foreach (float side in new[] { -1f, 1f })
            {
                s.Stamp(r, LeafShape, x + (side * size * 0.95f / w), y + (size * 0.95f / h), size * 0.72f, side * -0.5f, leaf);
            }

            s.Stamp(r, Flower, x, y, size, turn, petals);
            s.Stamp(r, Flower, x, y, size * 0.62f, turn, petals.Mix(Rgba.White, 0.35f));
            s.Stamp(r, Round, x, y, size * 0.32f, 0f, C.MedalGold);
        }

        /// <summary>A smooth line through points (r, y pairs) from the profile's last one on, every one of them on it.</summary>
        private static VolumeProfile Through(this VolumeProfile p, int steps, params float[] points)
        {
            int n = points.Length / 2;
            for (int i = 0; i + 1 < n; i++)
            {
                (float r0, float y0) = At(i - 1);
                (float r1, float y1) = At(i);
                (float r2, float y2) = At(i + 1);
                (float r3, float y3) = At(i + 2);
                for (int k = i == 0 ? 0 : 1; k <= steps; k++)
                {
                    float t = k / (float)steps;
                    p.To(Spline(r0, r1, r2, r3, t), Spline(y0, y1, y2, y3, t));
                }
            }

            return p;

            (float R, float Y) At(int i) => (points[Math.Clamp(i, 0, n - 1) * 2], points[(Math.Clamp(i, 0, n - 1) * 2) + 1]);

            static float Spline(float a, float b, float c, float d, float t) =>
                0.5f * ((2f * b) + ((c - a) * t) + (((2f * a) - (5f * b) + (4f * c) - d) * t * t) + (((3f * b) - a - (3f * c) + d) * t * t * t));
        }

        // ---- A jar of jam ----

        private static readonly SheetLayout JarL = new SheetLayout(512);
        private static readonly VolumeRegion[] JarJam = { JarL.Take(240, 132), JarL.Take(240, 132), JarL.Take(240, 132), JarL.Take(240, 132), JarL.Take(240, 132) };
        private static readonly VolumeRegion JarGlass = JarL.Take(48, 158), JarLidSide = JarL.Take(230, 28), JarThread = JarL.Take(100, 20);
        private static readonly VolumeRegion[] JarTop = { JarL.Take(72, 72), JarL.Take(72, 72), JarL.Take(72, 72), JarL.Take(72, 72), JarL.Take(72, 72) };

        /// <summary>The jams as they are in the sheet: the drawn jar's pink, then the owner's four fruits (peach, blackberry, raspberry, strawberry).</summary>
        private static int JamOf(int design) => design <= 0 ? 0 : 1 + ((((design - 1) % 16) % 8) / 2);

        private static readonly VolumeSheet JarSheet = JarL.Sheet("table/jar", s =>
        {
            for (int i = 0; i < 5; i++)
            {
                Rgba jam = SlingshotPhysicsMatcaps.Tone(SlingshotPhysicsSkins.Jam(i == 0 ? 0 : 1 + ((i - 1) * 2)), 1.08f, 0.1f), seed = i == 1 ? jam.Lighten(0.5f) : i == 2 ? jam.Lighten(0.2f) : C.MedalGold.Lighten(0.2f);
                s.Jam(JarJam[i], jam, 5 + i, seed);
                VolumeRegion side = JarJam[i], top = JarTop[i];

                // Whole fruit hanging in it: a lit side, a dark one.
                s.Each(side, (ref Texel px) =>
                {
                    Noise.Cells(px.Dx * 5.2f, px.Dy * 5.2f, px.Dz * 5.2f, 31 + i, out float near, out _, out float id);
                    Noise.Cells((px.Dx * 5.2f) + 0.06f, (px.Dy * 5.2f) + 0.14f, px.Dz * 5.2f, 31 + i, out float toward, out _, out _);
                    float fruit = Smooth(0.44f, 0.36f, near) * Smooth(0.25f, 0.4f, id);
                    px.Light(fruit * (0.06f + (1.1f * (toward - near))));
                    px.Light(0.12f * Smooth(0.5f, 0f, px.T));
                });
                s.Fill(top, jam.Lighten(0.14f));
                s.Each(top, (ref Texel px) =>
                {
                    float d = MathF.Sqrt((px.X * px.X) + (px.Y * px.Y)) / 0.1875f;
                    px.Light((0.2f * Smooth(0.8f, 0.97f, d)) + (0.14f * Noise.Fbm(px.X * 18f, px.Y * 18f, 1f, 9 + i, 3)));
                });
            }

            // The glass: nearly nothing down its side, thick at its foot (a bright line in it), and clear over the jam.
            s.Each(JarGlass, (ref Texel px) =>
            {
                px.Set(C.FxGlass.Mix(C.LotusTip, 0.2f));
                float foot = Smooth(0.92f, 0.98f, px.T), line = Smooth(0.014f, 0.004f, MathF.Abs(px.T - 0.945f)), neck = Smooth(0.2f, 0.1f, px.T);
                px.Light(0.6f * line);
                px.A = 0.02f + (0.42f * foot) + (0.5f * line) + (0.22f * neck);
            });
            s.Fill(JarThread, C.FxGlass.Mix(Rgba.White, 0.3f));
            s.Each(JarThread, (ref Texel px) => px.A = 0.5f);

            // The lid's side in white, to take each lid's colour: pressed ribs, a rolled bead at its foot, the enamel rubbed on it.
            s.Fill(JarLidSide, Rgba.White.Mix(C.CreamTop, 0.1f));
            s.Each(JarLidSide, (ref Texel px) =>
            {
                float rib = MathF.Sin(px.S * 2f * Pi * 22f), on = Smooth(0.08f, 0.2f, px.T) * Smooth(0.74f, 0.62f, px.T);
                px.Light((0.24f * rib * on) - (0.1f * on));
                px.Light(-0.42f * Smooth(0.055f, 0.02f, MathF.Abs(px.T - 0.74f)));
                px.Light(0.3f * Smooth(0.1f, 0.03f, MathF.Abs(px.T - 0.88f)));
            });
        }, VolumeFamily.Glass, VolumeFamily.Honey, VolumeFamily.Porcelain, VolumeFamily.Lacquer);

        private static void Jar(VolumeModelBuilder m, in VolumeItem item)
        {
            float width = item.Span > 0f ? item.Span : PhysicsVolumes.MediumJar, k = width / PhysicsVolumes.MediumJar;
            int design = item.Design, jam = JamOf(design), segments = k < 0.8f ? 20 : k > 1.2f ? 28 : 24;
            float turn = AsideTurn(Aside(item.Id));
            VolumePictures label = SlingshotPhysicsSkins.JarPictures(design, 0), lid = SlingshotPhysicsSkins.JarPictures(design, 1);
            m.Sheet(JarSheet);

            // The jam up to the shoulder, its top seen through the clear neck.
            VolumePaint top = VolumePaint.Of(VolumeFamily.Honey, JarTop[jam], 0.7f), side = VolumePaint.Of(VolumeFamily.Honey, JarJam[jam], 0f, 2);
            m.Lathe(new VolumeProfile().Paint(new VolumePaint(VolumeFamily.Honey, SlingshotPhysicsMatcaps.Tone(SlingshotPhysicsSkins.Jam(design), 1.05f, 0.1f), gloss: 0f)).To(0f, -0.452f * k).To(0.3f * k, -0.452f * k).Paint(side).Round(0.386f * k, -0.452f * k, 0.07f * k)
                .To(0.386f * k, 0.2f * k).To(0.378f * k, 0.232f * k).Paint(top).To(0f, 0.226f * k), segments);

            // The owner's label under the glass's glints, then the glass over both.
            float half = 0.232f * k, r = 0.3925f * k, share = 2f * half * SlingshotPhysicsSkins.LabelAspect / (2f * Pi * r);
            m.Band(r, (-0.128f * k) - half, r, (-0.128f * k) + half, share, new VolumePaint(VolumeFamily.Porcelain, Rgba.White, default, 0f, 1, clear: true), turn, label.Side, 0f, segments);
            var foot = new VolumePaint(VolumeFamily.Glass, C.FxGlass.Mix(C.LotusTip, 0.2f).WithAlpha(0.14f));
            m.Lathe(new VolumeProfile().Paint(foot).To(0f, -0.466f * k).To(0.3f * k, -0.476f * k).Paint(VolumePaint.Of(VolumeFamily.Glass, JarGlass, 1f, 4, clear: true)).Round(0.4f * k, -0.48f * k, 0.085f * k)
                .To(0.4f * k, 0.17f * k).Curve(0.4f * k, 0.285f * k, 0.345f * k, 0.3f * k, 4).To(0.34f * k, 0.345f * k), segments);

            // The screwed lid, closed underneath and standing on the glass, its ribs pressed in; the owner's picture is its top.
            Rgba rim = SlingshotPhysicsSkins.Rim(design);
            m.Lathe(new VolumeProfile().Paint(new VolumePaint(VolumeFamily.Matte, SlingshotPhysicsMatcaps.Tone(rim, 0.6f))).To(0f, 0.3465f * k).To(0.35f * k, 0.3465f * k)
                .Paint(new VolumePaint(VolumeFamily.Lacquer, rim, JarLidSide, 0.7f, 2)).Round(0.36f * k, 0.347f * k, 0.008f * k).To(0.36f * k, 0.44f * k).Round(0.357f * k, 0.479f * k, 0.028f * k)
                .Paint(new VolumePaint(VolumeFamily.Lacquer, rim, default, 0.5f)).To(0.318f * k, 0.479f * k), segments);
            m.Disc(0.318f * k, 0.479f * k, new VolumePaint(VolumeFamily.Porcelain, Rgba.White, default, 0.25f), lid.Top, SlingshotPhysicsSkins.LidShare, 0f, segments);
        }

        // ---- A bottle of lemonade ----

        private static readonly SheetLayout BottleL = new SheetLayout(512);
        private static readonly VolumeRegion[] BottleFizz = { BottleL.Take(160, 112), BottleL.Take(160, 112), BottleL.Take(160, 112) };
        private static readonly VolumeRegion[] BottleLabel = { BottleL.Take(160, 84), BottleL.Take(160, 84), BottleL.Take(160, 84) };
        private static readonly VolumeRegion BottleGlass = BottleL.Take(40, 220), BottleCork = BottleL.Take(110, 40), BottleCorkTop = BottleL.Take(44, 44);

        /// <summary>The lemonades: lemon, cherry and mint; their glass a breath of the same.</summary>
        private static readonly Rgba[] Lemonade = { Sun, C.LotusFill.Mix(C.BadgeHard, 0.35f), C.StateLink.Mix(C.ButtonBlue, 0.4f).Lighten(0.06f) };

        private static readonly VolumeSheet BottleSheet = BottleL.Sheet("table/bottle", s =>
        {
            for (int i = 0; i < 3; i++)
            {
                Rgba drink = Lemonade[i], ink = i == 0 ? C.Foliage : i == 1 ? C.LotusLine : C.FoliageDeep.Mix(C.StateLink, 0.4f);
                s.Gradient(BottleFizz[i], drink.Lighten(0.12f), SlingshotPhysicsMatcaps.Tone(drink, 1f, 0.12f, -4f));
                s.Each(BottleFizz[i], (ref Texel px) =>
                {
                    // Bubbles rising, and a bright line where it meets the glass at its top.
                    Noise.Cells(px.Dx * 19f, px.Dy * 13f, px.Dz * 19f, 5 + i, out float near, out _, out float id);
                    float size = 0.1f + (0.13f * id);
                    px.Light(id > 0.45f ? (0.5f * Smooth(size, size - 0.05f, near)) - (0.14f * Smooth(size + 0.09f, size, near)) : 0f);
                    px.Light(0.45f * Smooth(0.05f, 0.01f, px.T));
                });

                VolumeRegion label = BottleLabel[i];
                s.Fill(label, White);
                s.Each(label, (ref Texel px) => px.Light(-0.05f * (1f + Noise.Fbm(px.X * 18f, px.Y * 18f, 1f, 3, 3))));
                s.Bands(label, 4, (0f, 0.09f, ink.Mix(drink, 0.55f)), (0.91f, 1f, ink.Mix(drink, 0.55f)), (0.14f, 0.165f, ink), (0.835f, 0.86f, ink));
                const float Y = 0.52f;
                if (i == 0)
                {
                    s.Stamp(label, LeafShape, 0.35f, 0.38f, 0.1f, -0.5f, C.Foliage);
                    s.Stamp(label, LeafShape, 0.65f, 0.38f, 0.1f, 0.5f, C.Foliage);
                    s.Stamp(label, Lemon, 0.5f, Y, 0.135f, 0.35f, C.MedalGold);
                    s.Stamp(label, Round, 0.47f, 0.46f, 0.03f, 0f, C.MedalGold.Lighten(0.6f), soft: 0.02f);
                }
                else if (i == 1)
                {
                    // A pair of cherries on their stalks.
                    s.Stamp(label, LeafShape, 0.64f, 0.27f, 0.12f, 0.15f, C.Foliage);
                    foreach (float side in new[] { -1f, 1f })
                    {
                        s.Stamp(label, new[] { -1f, -0.06f, 1f, -0.06f, 1f, 0.06f, -1f, 0.06f }, 0.5f + (side * 0.045f), 0.37f, 0.075f, side * -1.15f, C.Foliage);
                        s.Stamp(label, Round, 0.5f + (side * 0.1f), 0.62f, 0.075f, 0f, C.BadgeHard);
                        s.Stamp(label, Round, 0.47f + (side * 0.1f), 0.55f, 0.018f, 0f, C.LotusTip, soft: 0.01f);
                    }
                }
                else
                {
                    s.Stamp(label, LeafShape, 0.36f, 0.56f, 0.13f, 0.35f, C.Foliage);
                    s.Stamp(label, LeafShape, 0.64f, 0.56f, 0.13f, -0.35f, C.Foliage);
                    s.Stamp(label, LeafShape, 0.5f, 0.45f, 0.14f, Pi / 2f, C.FoliageLight);
                    s.Stamp(label, new[] { -0.03f, -0.8f, 0.03f, -0.8f, 0.03f, 0.8f, -0.03f, 0.8f }, 0.5f, 0.45f, 0.14f, 0f, C.IvyLeaf.Lighten(0.4f));
                }
            }

            s.Each(BottleGlass, (ref Texel px) =>
            {
                px.Set(C.FxGlass.Mix(C.StateLink, 0.14f));
                float foot = Smooth(0.95f, 0.985f, px.T), line = Smooth(0.008f, 0.002f, MathF.Abs(px.T - 0.962f)), neck = Smooth(0.5f, 0.3f, px.T);
                px.Light(0.5f * line);
                px.A = 0.1f + (0.45f * foot) + (0.4f * line) + (0.28f * neck);
            });
            Rgba cork = C.WoodGrain.Mix(C.WoodMid, 0.35f);
            foreach (VolumeRegion r in new[] { BottleCork, BottleCorkTop })
            {
                s.Fill(r, cork);
                s.Each(r, (ref Texel px) =>
                {
                    Noise.Cells(px.X * 26f, px.Y * 34f, 1f, 4, out float near, out _, out float id);
                    px.Light(0.14f * Noise.Fbm(px.X * 20f, px.Y * 20f, 1f, 8, 3));
                    px.Light(id > 0.5f ? -0.45f * Smooth(0.3f, 0.14f, near) : 0f);
                });
            }
        }, VolumeFamily.Glass, VolumeFamily.Honey, VolumeFamily.Porcelain);

        private static void Bottle(VolumeModelBuilder m, int look, float turn)
        {
            m.Sheet(BottleSheet);
            const int Segments = 22;
            Rgba drink = Lemonade[look], glass = Rgba.White.Mix(drink, 0.3f);
            var liquid = VolumePaint.Of(VolumeFamily.Honey, BottleFizz[look], 0f);
            m.Lathe(new VolumeProfile().Paint(new VolumePaint(VolumeFamily.Honey, SlingshotPhysicsMatcaps.Tone(drink, 0.8f), gloss: 0f)).To(0f, -0.605f).To(0.18f, -0.605f)
                .Paint(liquid).Round(0.229f, -0.605f, 0.04f).To(0.229f, -0.07f).Curve(0.226f, -0.02f, 0.206f, 0.02f, 3)
                .Paint(new VolumePaint(VolumeFamily.Honey, drink.Lighten(0.35f), gloss: 0.6f)).To(0f, 0.016f), Segments);
            m.Band(0.2325f, -0.5f, 0.2325f, -0.12f, 0.6f, VolumePaint.Of(VolumeFamily.Porcelain, BottleLabel[look], 0f), turn, lift: 0f, segments: Segments);
            m.Lathe(new VolumeProfile().Paint(new VolumePaint(VolumeFamily.Glass, glass.WithAlpha(0.16f))).To(0f, -0.615f).To(0.17f, -0.635f)
                .Paint(new VolumePaint(VolumeFamily.Glass, glass, BottleGlass, 1f, 4, clear: true)).Round(0.24f, -0.64f, 0.045f).To(0.24f, -0.075f)
                .Through(3, 0.24f, -0.075f, 0.207f, 0.045f, 0.118f, 0.165f, 0.08f, 0.25f).To(0.074f, 0.44f).Round(0.1f, 0.44f, 0.012f).Round(0.1f, 0.515f, 0.02f).To(0.07f, 0.515f), Segments);
            m.Lathe(new VolumeProfile().Paint(VolumePaint.Of(VolumeFamily.Wood, BottleCorkTop)).To(0f, 0.516f).To(0.068f, 0.516f).Paint(VolumePaint.Of(VolumeFamily.Wood, BottleCork)).Round(0.076f, 0.64f, 0.018f)
                .Paint(VolumePaint.Of(VolumeFamily.Wood, BottleCorkTop)).To(0f, 0.64f), 14);
        }

        // ---- A cup ----

        private static readonly SheetLayout CupL = new SheetLayout(512);
        private static readonly VolumeRegion[] CupSide = { CupL.Take(236, 146), CupL.Take(236, 146), CupL.Take(236, 146), CupL.Take(236, 146) };
        private static readonly VolumeRegion CupTea = CupL.Take(120, 120), CupInside = CupL.Take(200, 90);

        /// <summary>The cups' colours: lotus pink, sky blue, honey yellow and leaf green, each with a glaze of its own inside.</summary>
        private static readonly Rgba[] CupInk = { C.LotusFill, C.ButtonBlue, Sun, C.GardenLeaf1 };

        /// <summary>White glaze as at a fair in the sun: warm, a breath deeper where it pools at its foot, a pinhole here and there.</summary>
        private static void Glazed(SheetPainter s, VolumeRegion r, int seed) => s.Each(r, (ref Texel px) =>
        {
            px.Set(White);
            px.A = 1f;
            px.Light((0.025f * Noise.Fbm(px.Dx * 4f, px.Dy * 4f, px.Dz * 4f, seed, 3)) - (0.07f * Smooth(0.86f, 1f, px.T)));
            Noise.Cells(px.Dx * 11f, px.Dy * 11f, px.Dz * 11f, seed + 5, out float near, out _, out float id);
            px.Light(id > 0.82f ? -0.12f * Smooth(0.09f, 0.05f, near) : 0f);
        });

        private static readonly VolumeSheet CupSheet = CupL.Sheet("table/cup", s =>
        {
            for (int i = 0; i < 4; i++)
            {
                VolumeRegion r = CupSide[i];
                Rgba ink = CupInk[i];
                Glazed(s, r, 3 + i);
                switch (i)
                {
                    case 0:
                        s.Bands(r, 5, (0.05f, 0.13f, ink), (0.165f, 0.18f, C.MedalGold), (0.92f, 1f, ink));
                        Bloom(s, r, 0.5f, 0.5f, 0.15f, 0.1f, ink, C.StoneMoss);
                        Bloom(s, r, 0.12f, 0.46f, 0.085f, 0.5f, ink, C.StoneMoss);
                        Bloom(s, r, 0.88f, 0.46f, 0.085f, 0f, ink, C.StoneMoss);
                        break;
                    case 1:
                        // White dots on blue, a white band at its lip.
                        s.Bands(r, 5, (0.12f, 1f, ink));
                        for (int y = 0; y < 4; y++)
                        {
                            for (int x = 0; x < 6; x++)
                            {
                                s.Stamp(r, Round, (x + 0.25f + (0.5f * (y & 1))) / 6f, 0.25f + (y * 0.2f), 0.042f, 0f, White);
                            }
                        }

                        break;
                    case 2:
                        // Broad stripes of honey yellow down it.
                        s.Each(r, (ref Texel px) =>
                        {
                            float f = (px.S * 8f) - MathF.Floor(px.S * 8f), d = 0.25f - MathF.Abs(f - 0.5f);
                            px.Mix(ink, Smooth(-0.02f, 0.02f, d) * Smooth(0.1f, 0.13f, px.T));
                        });
                        s.Bands(r, 5, (0.03f, 0.1f, ink), (0.93f, 1f, ink));
                        break;
                    default:
                        s.Bands(r, 5, (0.04f, 0.09f, ink), (0.9f, 1f, ink));
                        s.Stamp(r, Heart, 0.5f, 0.5f, 0.15f, 0f, C.BadgeHard.Mix(C.LotusFill, 0.35f));
                        s.Stamp(r, Round, 0.44f, 0.4f, 0.024f, 0f, C.LotusTip, soft: 0.018f);
                        foreach (float side in new[] { -1f, 1f })
                        {
                            for (int k = 0; k < 4; k++)
                            {
                                s.Stamp(r, LeafShape, 0.5f + (side * (0.2f + (0.085f * k))), 0.5f + (((k & 1) == 0 ? -1f : 1f) * 0.075f), 0.06f, (((k & 1) == 0 ? 0.8f : -0.8f) * side), ink);
                            }

                            s.Stamp(r, new[] { -1f, -0.035f, 1f, -0.035f, 1f, 0.035f, -1f, 0.035f }, 0.5f + (side * 0.32f), 0.5f, 0.2f, 0f, ink);
                        }

                        break;
                }
            }

            Glazed(s, CupInside, 7);
            s.Shade(CupInside, 2, 0.3f, 0.3f);
            Rgba tea = C.WoodGrain.Mix(C.ButtonOrange, 0.42f);
            s.Each(CupTea, (ref Texel px) =>
            {
                float d = MathF.Sqrt((px.X * px.X) + (px.Y * px.Y)) / 0.3125f;
                px.Set(tea);
                px.Mix(C.MedalGold, 0.55f * Smooth(0.8f, 0.98f, d));
                px.Light(-0.16f * Smooth(0.8f, 0f, d));
            });
        }, VolumeFamily.Porcelain, VolumeFamily.Honey);

        private static void Cup(VolumeModelBuilder m, int look, bool tea)
        {
            // Its box 0.76 × 0.64 × 0.64: a bowl on a foot ring, 0.06 left of the middle, the handle to the right.
            m.Sheet(CupSheet);
            const float X = -PhysicsVolumes.CupHandle / 2f;
            Rgba ink = CupInk[look];
            var white = new VolumePaint(VolumeFamily.Porcelain, White);
            var inside = new VolumePaint(VolumeFamily.Porcelain, White.Mix(ink, 0.55f), CupInside, 0.5f);
            VolumeProfile p = new VolumeProfile().Paint(white).To(0f, -0.29f).To(0.145f, -0.29f).To(0.155f, -0.32f).To(0.19f, -0.32f).To(0.2f, -0.295f)
                .Paint(VolumePaint.Of(VolumeFamily.Porcelain, CupSide[look], 1f, 2)).Through(3, 0.2f, -0.295f, 0.256f, -0.2f, 0.301f, -0.02f, 0.317f, 0.19f, 0.319f, 0.295f)
                .Paint(new VolumePaint(VolumeFamily.Porcelain, look == 1 ? White : ink)).Curve(0.319f, 0.32f, 0.305f, 0.319f, 3).Curve(0.291f, 0.318f, 0.291f, 0.29f, 2).Paint(inside);
            if (tea)
            {
                p.To(0.284f, 0.2f).Paint(VolumePaint.Of(VolumeFamily.Honey, CupTea, 0.55f)).To(0f, 0.2f);
            }
            else
            {
                p.Through(2, 0.291f, 0.29f, 0.272f, 0.02f, 0.21f, -0.18f, 0.12f, -0.25f).Paint(new VolumePaint(VolumeFamily.Porcelain, SlingshotPhysicsMatcaps.Tone(White.Mix(ink, 0.55f), 0.94f), gloss: 0.4f)).To(0f, -0.255f);
            }

            m.Push().At(X, 0f, 0f).Turn(0f, 1f, 0f, Aback);
            m.Lathe(p, 28);
            m.Pop();
            var handle = new VolumePaint(VolumeFamily.Porcelain, look == 0 || look == 3 ? White : ink);
            m.Tube(new[] { 0.247f, 0.2f, 0f, 0.335f, 0.2f, 0f, 0.36f, 0.08f, 0f, 0.325f, -0.06f, 0f, 0.225f, -0.11f, 0f }, 0.034f, 0.03f, handle, 0.036f, 9, 4, LoftEnd.None, LoftEnd.None, 0.72f);
        }

        // ---- A plate ----

        private static readonly SheetLayout PlateL = new SheetLayout(512);
        private static readonly VolumeRegion[] PlateFace = { PlateL.Take(200, 200), PlateL.Take(200, 200), PlateL.Take(200, 200), PlateL.Take(200, 200) };
        private static readonly Rgba[] PlateInk = { C.GardenLeaf1, C.ButtonBlue, C.LotusFill, Sun };

        private static readonly VolumeSheet PlateSheet = PlateL.Sheet("table/plate", s =>
        {
            for (int i = 0; i < 4; i++)
            {
                VolumeRegion r = PlateFace[i];
                Rgba ink = PlateInk[i];
                int look = i;
                Glazed(s, r, 3 + i);
                s.Each(r, (ref Texel px) =>
                {
                    float d = MathF.Sqrt((px.X * px.X) + (px.Y * px.Y)) / 0.5208f, a = MathF.Atan2(px.Y, px.X);
                    if (look == 1)
                    {
                        // Scallops from the rim in.
                        float scallop = 0.84f - (0.09f * MathF.Abs(MathF.Sin(a * 7f)));
                        px.Mix(ink, 0.95f * Smooth(scallop - 0.01f, scallop + 0.01f, d));
                        px.Mix(White, 0.9f * Smooth(0.03f, 0.018f, MathF.Abs(d - 0.91f)));
                    }
                    else if (look == 3)
                    {
                        // A sunny plate: broad rays on its rim.
                        float ray = MathF.Sin(a * 14f);
                        px.Mix(ink, 0.95f * Smooth(-0.12f, 0.12f, ray) * Smooth(0.7f, 0.72f, d) * Smooth(0.93f, 0.915f, d));
                        px.Mix(ink, Smooth(0.9f, 0.915f, d));
                        px.Mix(ink, 0.9f * Smooth(0.016f, 0.008f, MathF.Abs(d - 0.69f)));
                    }
                    else
                    {
                        px.Mix(ink, 0.95f * Smooth(0.88f, 0.895f, d));
                        px.Mix(C.MedalGold, 0.9f * Smooth(0.016f, 0.008f, MathF.Abs(d - 0.845f)));
                        px.Mix(ink, 0.8f * Smooth(0.015f, 0.007f, MathF.Abs(d - 0.6f)));
                    }

                    // The well's edge, where the rim turns up.
                    px.Light(-0.1f * Smooth(0.05f, 0f, MathF.Abs(d - 0.64f)));
                });
                if (look == 0 || look == 2)
                {
                    for (int k = 0; k < 9; k++)
                    {
                        float a = k * 2f * Pi / 9f, ro = 0.367f;
                        float x = 0.5f + (ro * MathF.Cos(a)), y = 0.5f + (ro * MathF.Sin(a));
                        s.Stamp(r, LeafShape, 0.5f + (ro * MathF.Cos(a + 0.2f)), 0.5f + (ro * MathF.Sin(a + 0.2f)), 0.044f, -a - 0.9f, C.StoneMoss);
                        s.Stamp(r, Flower, x, y, 0.05f, a, look == 0 ? C.LotusFill : C.ButtonBlue);
                        s.Stamp(r, Round, x, y, 0.017f, 0f, C.MedalGold);
                    }
                }

                if (look == 2)
                {
                    Bloom(s, r, 0.5f, 0.5f, 0.1f, 0f, ink, C.StoneMoss);
                }
            }
        }, VolumeFamily.Porcelain);

        private static void Plate(VolumeModelBuilder m, int look)
        {
            // Its box 1 × 0.135 × 1: a foot ring, a broad rim; its rim's outside in its colour too, so a pile shows them all.
            m.Sheet(PlateSheet);
            Rgba ink = PlateInk[look];
            var white = new VolumePaint(VolumeFamily.Porcelain, White);
            var rim = new VolumePaint(VolumeFamily.Porcelain, ink);
            m.Lathe(new VolumeProfile().Paint(white).To(0f, -0.046f).To(0.21f, -0.046f).To(0.222f, -0.067f).To(0.268f, -0.067f).To(0.282f, -0.05f).Through(3, 0.282f, -0.05f, 0.34f, -0.038f, 0.42f, 0.001f)
                .Paint(rim).To(0.492f, 0.04f).Curve(0.506f, 0.052f, 0.494f, 0.066f, 3)
                .Paint(VolumePaint.Of(VolumeFamily.Porcelain, PlateFace[look], 0.8f)).To(0.478f, 0.061f).Through(2, 0.478f, 0.061f, 0.36f, -0.002f, 0.3f, -0.02f, 0.25f, -0.022f).To(0f, -0.022f), 32);
        }

        // ---- A vase ----

        private static readonly SheetLayout VaseL = new SheetLayout(512);
        private static readonly VolumeRegion[] VaseSide = { VaseL.Take(166, 200), VaseL.Take(166, 200), VaseL.Take(166, 200) };
        private static readonly VolumeRegion VaseInside = VaseL.Take(64, 48), LeafGreen = VaseL.Take(40, 110);
        private static readonly VolumeRegion[] TulipSkin = { VaseL.Take(108, 72), VaseL.Take(108, 72), VaseL.Take(108, 72) };

        private static readonly Rgba Rose = C.LotusFill.Mix(Rgba.White, 0.12f), Celadon = C.StateLink.Mix(C.ButtonBlue, 0.12f).Lighten(0.1f), Cobalt = C.GardenGemT.Mix(C.BadgeSuperHard, 0.18f);

        private static readonly VolumeSheet VaseSheet = VaseL.Sheet("table/vase", s =>
        {
            // White with cobalt flowers, as from Delft.
            VolumeRegion r = VaseSide[0];
            Glazed(s, r, 3);
            s.Bands(r, 5, (0.02f, 0.05f, Cobalt), (0.27f, 0.285f, Cobalt), (0.9f, 0.915f, Cobalt), (0.94f, 1f, Cobalt));
            s.Each(r, (ref Texel px) =>
            {
                // A row of petals round its neck and its foot.
                float a = MathF.Abs(MathF.Sin(px.S * 2f * Pi * 4f));
                px.Mix(Cobalt, 0.9f * Smooth(-0.004f, 0.004f, 0.2f + (0.055f * a) - px.T) * Smooth(0.15f, 0.158f, px.T));
                px.Mix(Cobalt, 0.9f * Smooth(-0.004f, 0.004f, px.T - (0.9f - (0.07f * a))) * Smooth(0.9f, 0.895f, px.T));
            });
            s.Stamp(r, Flower, 0.5f, 0.53f, 0.2f, 0f, Cobalt);
            s.Stamp(r, Flower, 0.5f, 0.53f, 0.165f, 0f, White);
            s.Stamp(r, Flower, 0.5f, 0.53f, 0.14f, 0f, Cobalt.Lighten(0.35f));
            s.Stamp(r, Round, 0.5f, 0.53f, 0.05f, 0f, Cobalt);
            s.Stamp(r, Round, 0.5f, 0.53f, 0.024f, 0f, White);
            foreach (float side in new[] { -1f, 1f })
            {
                for (int k = 0; k < 4; k++)
                {
                    s.Stamp(r, LeafShape, 0.5f + (side * (0.29f + (0.055f * k))), 0.4f + (0.085f * k), 0.07f, side * (k % 2 == 0 ? 0.3f : -1f), Cobalt.Lighten(0.12f * (k % 2)));
                }
            }

            // Rose glaze, thick and deep where it pooled, white blossoms.
            r = VaseSide[1];
            Glazed(s, r, Rose, SlingshotPhysicsMatcaps.Tone(Rose, 0.72f, 0.12f, -4f), 7);
            Bloom(s, r, 0.5f, 0.52f, 0.14f, 0.2f, Rgba.White, C.StoneMoss.Lighten(0.1f));
            Bloom(s, r, 0.12f, 0.42f, 0.085f, 0f, Rgba.White, C.StoneMoss.Lighten(0.1f));
            Bloom(s, r, 0.86f, 0.66f, 0.085f, 0.5f, Rgba.White, C.StoneMoss.Lighten(0.1f));
            s.Bands(r, 5, (0.02f, 0.04f, C.MedalGold), (0.29f, 0.305f, C.MedalGold));

            // Celadon, crackled fine, pressed leaves standing round it.
            r = VaseSide[2];
            Glazed(s, r, Celadon, SlingshotPhysicsMatcaps.Tone(Celadon, 0.62f, 0.14f), 11);
            s.Each(r, (ref Texel px) =>
            {
                float f = (px.S * 5f) - MathF.Floor(px.S * 5f), up = (0.92f - px.T) / 0.52f, half = 0.46f * MathF.Pow(MathF.Max(0f, MathF.Sin(MathF.Min(1f, MathF.Max(0f, up)) * Pi)), 0.6f);
                float d = half - MathF.Abs(f - 0.5f);
                if (up > 0f && up < 1f)
                {
                    px.Light(0.2f * Smooth(0f, 0.05f, d));
                    px.Mix(SlingshotPhysicsMatcaps.Tone(Celadon, 0.6f, 0.15f), 0.75f * Smooth(0.05f, 0.015f, MathF.Abs(d)));
                    px.Mix(SlingshotPhysicsMatcaps.Tone(Celadon, 0.7f, 0.12f), 0.6f * Smooth(0.03f, 0.01f, MathF.Abs(f - 0.5f)) * Smooth(0.05f, 0.1f, d));
                }

                Noise.Cells(px.Dx * 9f, px.Dy * 9f, px.Dz * 9f, 4, out float near, out float next, out _);
                px.Light(-0.13f * Smooth(0.035f, 0.01f, next - near));
            });
            s.Fill(VaseInside, Rgba.White);
            s.Shade(VaseInside, 2, 0.2f, 0.6f);
            s.LeafBlade(LeafGreen, C.GardenLeaf3, 3);
            Rgba[] heads = { C.BadgeHard.Mix(C.LotusFill, 0.25f), Sun, C.LotusFill.Lighten(0.08f) };
            for (int i = 0; i < 3; i++)
            {
                Rgba head = heads[i];
                s.Ball(TulipSkin[i], (ref Texel px) =>
                {
                    float a = MathF.Atan2(px.Dz, px.Dx), petal = MathF.Abs(MathF.Sin(1.5f * a));
                    px.Set(head);
                    px.Light((0.12f * Noise.Fbm(MathF.Cos(a) * 14f, px.Dy * 1.5f, MathF.Sin(a) * 14f, 5, 2)) - (0.42f * Smooth(0.2f, 0.03f, petal) * Smooth(-0.9f, -0.2f, px.Dy)));
                    px.Mix(C.FxFireflyGlow, 0.4f * Smooth(-0.45f, -0.95f, px.Dy));
                    px.Light(0.2f * Smooth(0.3f, 0.9f, px.Dy));
                });
            }
        }, VolumeFamily.Porcelain, VolumeFamily.Satin);

        /// <summary>A glaze that ran: lighter where it is thin (its top and what stands out), deep where it pooled, a few pinholes.</summary>
        private static void Glazed(SheetPainter s, VolumeRegion r, Rgba glaze, Rgba deep, int seed) => s.Each(r, (ref Texel px) =>
        {
            px.Set(glaze);
            px.A = 1f;
            float run = Noise.Fbm(px.Dx * 7f, px.Dy * 1.6f, px.Dz * 7f, seed, 3);
            px.Mix(deep, (0.75f * Smooth(0.84f, 1f, px.T + (0.05f * run))) + (0.4f * Smooth(0.35f, 0.24f, px.T) * Smooth(0.17f, 0.25f, px.T)));
            px.Light((0.1f * run) + (0.16f * Smooth(0.12f, 0f, px.T)));
        });

        private static void Vase(VolumeModelBuilder m, int look, bool flowers)
        {
            // Its box 0.6 × 0.96 × 0.6: a round belly, a waist and a flared lip.
            m.Sheet(VaseSheet);
            Rgba glaze = look == 0 ? White : look == 1 ? Rose : Celadon, lip = look == 0 ? Cobalt : look == 1 ? Rose.Lighten(0.2f) : Celadon.Lighten(0.25f);
            m.Push().Turn(0f, 1f, 0f, Aback);
            m.Lathe(new VolumeProfile().Paint(new VolumePaint(VolumeFamily.Porcelain, White.Mix(C.WoodLight, 0.5f), gloss: 0.3f)).To(0f, -0.462f).To(0.135f, -0.462f).To(0.145f, -0.48f).To(0.176f, -0.48f)
                .Paint(VolumePaint.Of(VolumeFamily.Porcelain, VaseSide[look], 1f, 2)).Through(3, 0.18f, -0.476f, 0.257f, -0.34f, 0.298f, -0.143f, 0.274f, 0.035f, 0.182f, 0.2f, 0.143f, 0.285f, 0.164f, 0.38f, 0.206f, 0.45f), 24);

            // Its lip on its own (a ring in sectors: flowers stand before its far side and behind its near one), then its inside.
            m.Lathe(new VolumeProfile().Paint(new VolumePaint(VolumeFamily.Porcelain, lip)).To(0.206f, 0.45f).Curve(0.219f, 0.478f, 0.198f, 0.479f, 3).Curve(0.183f, 0.478f, 0.18f, 0.45f, 3), 24);
            m.Lathe(new VolumeProfile().Paint(new VolumePaint(VolumeFamily.Porcelain, glaze, VaseInside, 0.3f, 2)).To(0.18f, 0.45f).To(0.135f, 0.37f).To(0.118f, 0.27f)
                .Paint(new VolumePaint(VolumeFamily.Matte, C.WoodDark.Darken(0.3f))).To(0f, 0.27f), 24);
            m.Pop();
            if (flowers)
            {
                Tulips(m, look);
            }
        }

        private static void Tulips(VolumeModelBuilder m, int look)
        {
            for (int i = 0; i < 3; i++)
            {
                float lean = (i - 1) * 0.16f, top = i == 1 ? 0.84f : 0.72f, z = i == 1 ? 0.03f : -0.04f;
                Tulip(m, lean * 0.3f, 0.3f, z * 0.4f, lean, top, z, TulipSkin[(look + i) % 3], 0.085f);
            }

            Blade(m, -0.06f, 0.36f, -0.04f, -0.55f, 0.8f, -0.25f, 0.34f, 0.12f);
            Blade(m, 0.06f, 0.36f, -0.05f, 0.6f, 0.75f, -0.25f, 0.32f, 0.12f);
        }

        private static readonly VolumePaint Green = new VolumePaint(VolumeFamily.Satin, C.GardenLeaf3);

        private static void Blade(VolumeModelBuilder m, float x, float y, float z, float dx, float dy, float dz, float length, float width) =>
            m.Leaf(x, y, z, dx, dy, dz, 0f, 0.35f, -1f, length, width, VolumePaint.Of(VolumeFamily.Matte, LeafGreen), bend: 0.08f);

        /// <summary>A tulip: a bent stem and a closed head of three petals.</summary>
        private static void Tulip(VolumeModelBuilder m, float x0, float y0, float z0, float x, float y, float z, VolumeRegion skin, float r)
        {
            m.Tube(new[] { x0, y0, z0, (x0 * 0.4f) + (x * 0.6f), (y0 * 0.45f) + (y * 0.55f), (z0 + z) / 2f, x, y - (r * 1.1f), z }, 0.016f, 0.014f, Green, -1f, 5, 2, LoftEnd.None, LoftEnd.None);
            m.Push().At(x, y, z).Turn(0f, 0f, 1f, -(x - x0) * 1.2f);
            m.Ball(r, r * 1.35f, r, VolumePaint.Of(VolumeFamily.Porcelain, skin, 0.25f), (dx, dy, dz) =>
            {
                float a = MathF.Atan2(dz, dx), tip = MathF.Max(0f, dy);
                return 0.94f - (0.3f * tip * tip) + (0.14f * tip * MathF.Abs(MathF.Sin(1.5f * a))) - (0.1f * MathF.Max(0f, -dy));
            }, 5);
            m.Pop();
        }

        // ---- An apple ----

        private static readonly SheetLayout AppleL = new SheetLayout(512);
        private static readonly VolumeRegion[] AppleSkin = { AppleL.Take(246, 164), AppleL.Take(246, 164), AppleL.Take(246, 164) };
        private static readonly VolumeRegion AppleLeaf = AppleL.Take(50, 90);

        private static readonly VolumeSheet AppleSheet = AppleL.Sheet("table/apple", s =>
        {
            s.Apple(AppleSkin[0], C.BadgeHard.Darken(0.04f), C.MedalGold, C.StoneMoss.Lighten(0.2f), 8);
            s.Apple(AppleSkin[1], C.LawnLight, C.IvyLeaf.Lighten(0.35f), C.StoneMoss, 5);
            s.Ball(AppleSkin[1], (ref Texel px) => px.Mix(C.ButtonOrange.Mix(C.BadgeHard, 0.4f), 0.5f * Smooth(0.25f, 0.9f, (px.Dx * 0.8f) - (px.Dz * 0.3f) + (0.25f * Noise.Fbm(px.Dx * 3f, px.Dy * 3f, px.Dz * 3f, 4, 3)))));
            s.Apple(AppleSkin[2], Sun.Lighten(0.05f), Sun.Lighten(0.2f), C.LawnLight, 17);
            s.Ball(AppleSkin[2], (ref Texel px) =>
            {
                float lon = MathF.Atan2(px.Dz, px.Dx), streak = Noise.Fbm(MathF.Cos(lon) * 12f, px.Dy, MathF.Sin(lon) * 12f, 3, 3);
                px.Mix(C.BadgeHard.Mix(C.ButtonOrange, 0.12f), 0.92f * Smooth(-0.15f, 0.5f, (0.55f * px.Dx) - (0.55f * px.Dz) + (0.25f * px.Dy) + (0.35f * streak)));
            });
            foreach (VolumeRegion skin in AppleSkin)
            {
                // The hollow round the stalk: brown rust deep in it, its own shade.
                s.Ball(skin, (ref Texel px) =>
                {
                    float flat = MathF.Sqrt((px.Dx * px.Dx) + (px.Dz * px.Dz)) + (0.05f * Noise.Fbm(px.Dx * 9f, 1f, px.Dz * 9f, 6, 2));
                    if (px.Dy > 0f)
                    {
                        px.Mix(C.WoodMid, 0.5f * Smooth(0.24f, 0.08f, flat));
                        px.Light(-0.3f * Smooth(0.42f, 0.12f, flat));
                    }
                });
            }

            s.LeafBlade(AppleLeaf, C.GardenLeaf3, 5);
        }, VolumeFamily.Fruit, VolumeFamily.Satin);

        private static void Apple(VolumeModelBuilder m, int look)
        {
            // Its box 0.58 × 0.54 × 0.58: broad shoulders round a deep dimple, drawn in below to a flat foot of five low bumps.
            m.Sheet(AppleSheet);
            m.Ball(0.29f, 0.31f, 0.29f, VolumePaint.Of(VolumeFamily.Fruit, AppleSkin[look]), (x, y, z) =>
            {
                float flat = MathF.Sqrt((x * x) + (z * z)), a = MathF.Atan2(z, x), lobes = MathF.Cos(5f * a);
                float hollow = Smooth(0.62f, 0.02f, flat) * Smooth(0f, 0.4f, y), shoulder = 0.012f * lobes * Smooth(0.95f, 0.6f, flat) * Smooth(0f, 0.4f, y);
                float waist = 0.08f * Smooth(0f, 0.75f, -y), foot = (0.085f - (0.016f * lobes)) * Smooth(0.45f, 0.95f, -y);
                return 1f + (0.012f * Smooth(0.45f, 0.75f, y) * Smooth(0.3f, 0.62f, flat)) + shoulder - (0.36f * hollow) - waist - foot - (0.06f * Smooth(0.26f, 0f, flat) * Smooth(0f, 0.5f, -y));
            }, 10, (x, y, z) => y > 0f && (x * x) + (z * z) < 0.3f);
            m.Tube(new[] { 0f, 0.2f, 0f, 0.012f, 0.265f, 0f, 0.055f, 0.355f, 0f }, 0.014f, 0.022f, new VolumePaint(VolumeFamily.Wood, C.WoodDark), -1f, 6, 2, LoftEnd.None, LoftEnd.Flat);
            m.Leaf(0.022f, 0.285f, -0.008f, 1f, 0.42f, -0.25f, -0.2f, 0.75f, -0.8f, 0.26f, 0.13f, VolumePaint.Of(VolumeFamily.Satin, AppleLeaf, 0.5f), bend: 0.05f);
        }

        // ---- A flower pot ----

        private static readonly SheetLayout PotL = new SheetLayout(512);
        private static readonly VolumeRegion[] PotSide = { PotL.Take(480, 144), PotL.Take(480, 144), PotL.Take(480, 144) };
        private static readonly VolumeRegion[] PotRim = { PotL.Take(480, 44), PotL.Take(480, 44), PotL.Take(480, 44) };
        private static readonly VolumeRegion PotSoil = PotL.Take(150, 150), PotFoot = PotL.Take(110, 110), PotLeaf = PotL.Take(44, 90), PotCrack = PotL.Take(140, 144);
        private static readonly VolumeRegion[] PotDaisy = { PotL.Take(76, 76), PotL.Take(76, 76), PotL.Take(76, 76) };

        private static readonly Rgba Terracotta = C.ButtonOrange.Mix(C.BadgeHard, 0.42f).Mix(C.WoodMid, 0.24f), Earth = C.WoodDark.Darken(0.35f);

        private static readonly VolumeSheet PotSheet = PotL.Sheet("table/pot", s =>
        {
            Rgba blue = C.ButtonBlue.Mix(C.StateLink2, 0.4f);
            for (int i = 0; i < 3; i++)
            {
                VolumeRegion side = PotSide[i], rim = PotRim[i];
                s.Clay(side, Terracotta, 3 + i, i == 0 ? 1.3f : 0.5f);
                s.Clay(rim, Terracotta.Lighten(0.05f), 13 + i, 0.4f);
                int look = i;
                if (look == 0)
                {
                    // An old pot: moss up from its foot on one side, its water line pale.
                    s.Each(side, (ref Texel px) =>
                    {
                        float n = Noise.Fbm(px.Dx * 4f, px.Dy * 5f, px.Dz * 4f, 17, 4), green = px.T - 0.86f + (0.3f * n);
                        px.Mix(C.StoneMoss.Mix(C.Foliage, 0.3f), 0.75f * Smooth(0f, 0.1f, green) * Smooth(-0.3f, 0.5f, Noise.Fbm(px.Dx * 30f, px.Dy * 30f, px.Dz * 30f, 5, 2)));
                    });
                }
                else if (look == 1)
                {
                    // Whitewashed below a painted zigzag, the brush's edge showing.
                    s.Each(side, (ref Texel px) =>
                    {
                        float zig = MathF.Abs(((px.S * 14f) - MathF.Floor(px.S * 14f)) - 0.5f) * 2f, line = px.T - (0.3f + (0.2f * zig)) + (0.012f * Noise.Fbm(px.Dx * 12f, 1f, px.Dz * 12f, 3, 2));
                        px.Mix(White, 0.94f * Smooth(-0.006f, 0.006f, 0.075f - MathF.Abs(line)));
                        px.Mix(blue, 0.94f * Smooth(-0.006f, 0.006f, 0.06f - MathF.Abs(line - 0.21f)));
                        px.Mix(White, 0.94f * Smooth(-0.006f, 0.006f, 0.03f - MathF.Abs(px.T - 0.9f)));
                    });
                    s.Bands(rim, 5, (0.3f, 0.62f, White));
                }
                else
                {
                    // Dipped in a blue glaze that ran down the bare clay.
                    s.Fill(rim, blue);
                    s.Each(rim, (ref Texel px) => px.Light((0.1f * Noise.Fbm(px.Dx * 6f, px.Dy * 6f, px.Dz * 6f, 4, 3)) + (0.16f * Smooth(0.2f, 0f, px.T))));
                    s.Drips(side, blue, 6, 0.46f, 11);
                }

                // The rim's shade on the side under it.
                s.Shade(side, 0, 0.09f, 0.42f);
            }

            s.Soil(PotSoil, Earth, 4);
            s.Clay(PotFoot, Terracotta.Darken(0.06f), 9, 1f);
            s.Stamp(PotFoot, Round, 0.5f, 0.5f, 0.055f, 0f, Earth.Darken(0.4f));
            s.LeafBlade(PotLeaf, C.GardenLeaf3, 7);
            for (int i = 0; i < 3; i++)
            {
                // A daisy's head: eight round petals, two lines pressed in each, one over the next; nothing round it.
                Rgba petal = i == 0 ? White : i == 1 ? C.LotusFill.Lighten(0.25f) : Sun.Mix(C.FxFireflyGlow, 0.12f);
                s.Each(PotDaisy[i], (ref Texel px) =>
                {
                    float x = px.S - 0.5f, y = 0.5f - px.T, d = MathF.Sqrt((x * x) + (y * y)) / 0.485f, turn = MathF.Atan2(y, x) * 8f / (2f * Pi), f = turn - MathF.Floor(turn) - 0.5f;
                    float reach = 0.5f + (0.5f * MathF.Pow(MathF.Max(0f, 1f - (MathF.Pow(MathF.Abs(f) / 0.5f, 3f))), 0.42f));
                    px.Set(petal);
                    px.Light(-0.2f * Smooth(0.62f, 0.2f, d));
                    px.Light(-0.13f * Smooth(0.05f, 0.015f, MathF.Abs(MathF.Abs(f) - 0.17f)) * Smooth(0.95f, 0.7f, d));
                    px.Light(-0.3f * Smooth(0.42f, 0.5f, MathF.Abs(f)));
                    px.Light(0.25f * Smooth(0.75f, 1f, d));
                    px.A = Smooth(0.02f, -0.02f, d - reach);
                });
            }

            Crack(s, PotCrack, Terracotta, 5);
        }, VolumeFamily.Glaze, VolumeFamily.Porcelain, VolumeFamily.Satin);

        /// <summary>
        /// A crack on a region of its own, clear but for the crack (laid over a body as a band): a walk down it as wide as the
        /// game's size shows, two branches, dark earth in it, one lip of raw pale clay.
        /// </summary>
        private static void Crack(SheetPainter s, VolumeRegion r, Rgba clay, int seed)
        {
            float w = r.Width / (float)VolumeSheet.TexelsPerCell, h = r.Height / (float)VolumeSheet.TexelsPerCell;
            List<(float X, float Y, float X1, float Y1, float W0, float W1)> lines = CrackLines(w, h, seed);
            Rgba raw = clay.Lighten(0.5f), dark = C.WoodDarkLine.Darken(0.3f);
            s.Each(r, (ref Texel px) =>
            {
                float core = CrackAt(lines, px.X, px.Y), lip = CrackAt(lines, px.X - 0.012f, px.Y - 0.01f);
                float c = Smooth(0.003f, -0.003f, core), l = Smooth(0.004f, -0.002f, lip);
                px.Set(raw);
                px.Mix(dark, c);
                px.A = Math.Max(c, 0.9f * l);
            });
        }

        private static List<(float X, float Y, float X1, float Y1, float W0, float W1)> CrackLines(float w, float h, int seed)
        {
            var lines = new List<(float, float, float, float, float, float)>();
            void Walk(float x, float y, float x1, float y1, float wide, float end, int salt, int steps)
            {
                float px = x, py = y, dx = (x1 - x) / steps, dy = (y1 - y) / steps;
                for (int i = 1; i <= steps; i++)
                {
                    float aside = (VolumeModelBuilder.Rand(salt, i) - 0.5f) * 1.7f * (i == steps ? 0.3f : 1f), nx = x + (dx * i) - (dy * aside), ny = y + (dy * i) + (dx * aside);
                    lines.Add((px, py, nx, ny, wide + ((end - wide) * (i - 1) / steps), wide + ((end - wide) * i / steps)));
                    (px, py) = (nx, ny);
                }
            }

            Walk(0.02f * w, -0.52f * h, -0.08f * w, 0.4f * h, 0.05f, 0.008f, seed, 7);
            (float bx, float by) = (lines[2].Item3, lines[2].Item4);
            Walk(bx, by, bx + (0.36f * w), by + (0.24f * h), 0.03f, 0.005f, seed + 3, 4);
            (bx, by) = (lines[4].Item3, lines[4].Item4);
            Walk(bx, by, bx - (0.3f * w), by + (0.1f * h), 0.022f, 0.004f, seed + 7, 3);
            return lines;
        }

        private static float CrackAt(List<(float X, float Y, float X1, float Y1, float W0, float W1)> lines, float x, float y)
        {
            float best = 1f;
            foreach ((float ax, float ay, float bx, float by, float w0, float w1) in lines)
            {
                float ex = bx - ax, ey = by - ay, l = Math.Max(1e-9f, (ex * ex) + (ey * ey)), t = Math.Clamp((((x - ax) * ex) + ((y - ay) * ey)) / l, 0f, 1f), dx = x - ax - (ex * t), dy = y - ay - (ey * t);
                best = Math.Min(best, MathF.Sqrt((dx * dx) + (dy * dy)) - ((w0 + ((w1 - w0) * t)) / 2f));
            }

            return best;
        }

        private static void Pot(VolumeModelBuilder m, int look, bool flowers, bool holds, bool cracked)
        {
            // Its box 0.92 × 0.96 × 0.92: a tapered pot, a thick collar, earth in it; a hole in its foot.
            m.Sheet(PotSheet);
            var side = VolumePaint.Of(VolumeFamily.Clay, PotSide[look]);
            var rim = VolumePaint.Of(look == 2 ? VolumeFamily.Glaze : VolumeFamily.Clay, PotRim[look], 0.6f);
            var bare = new VolumePaint(VolumeFamily.Clay, Terracotta);
            Rgba lip = look == 2 ? C.ButtonBlue.Mix(C.StateLink2, 0.4f).Lighten(0.12f) : Terracotta.Lighten(0.08f);
            m.Lathe(new VolumeProfile().Paint(VolumePaint.Of(VolumeFamily.Clay, PotFoot)).To(0f, -0.472f).To(0.27f, -0.48f)
                .Paint(side).Round(0.288f, -0.48f, 0.015f).To(0.41f, 0.268f)
                .Paint(bare.With(Terracotta.Darken(0.16f))).Hard(0.45f, 0.27f)
                .Paint(rim).Round(0.46f, 0.272f, 0.016f).To(0.46f, 0.455f), 28);

            // Its lip on its own (a ring in sectors: what grows in it stands before its far side and behind its near one), its inside.
            m.Lathe(new VolumeProfile().Paint(new VolumePaint(look == 2 ? VolumeFamily.Glaze : VolumeFamily.Clay, lip, gloss: 0.5f)).To(0.46f, 0.455f).Round(0.459f, 0.48f, 0.022f).Round(0.398f, 0.48f, 0.018f).To(0.396f, 0.46f), 28);
            m.Lathe(new VolumeProfile().Paint(bare.With(Terracotta.Darken(0.1f))).To(0.396f, 0.46f).To(0.388f, 0.385f)
                .Paint(VolumePaint.Of(VolumeFamily.Matte, PotSoil)).To(0.2f, 0.4f).To(0f, 0.405f), 28);
            if (cracked)
            {
                m.Band(0.2925f, -0.44f, 0.4095f, 0.262f, 0.3f, VolumePaint.Of(VolumeFamily.Clay, PotCrack, clear: true), -0.12f, lift: 0.004f, segments: 28);
                m.Band(0.46f, 0.276f, 0.46f, 0.458f, 0.12f, VolumePaint.Of(VolumeFamily.Clay, PotCrack.Part(0.2f, 0f, 0.75f, 0.42f), clear: true), -0.13f, lift: 0.003f, segments: 28);
            }

            if (flowers && holds)
            {
                Daisies(m, look);
            }
            else if (holds)
            {
                // Seedlings that stay under the rim: something may stand on it.
                for (int i = 0; i < 3; i++)
                {
                    float x = (i - 1) * 0.19f, z = i == 1 ? -0.02f : 0.11f;
                    foreach (float s in new[] { -1f, 1f })
                    {
                        m.Leaf(x, 0.398f, z, s, 0.4f, -0.1f, -0.35f * s, 0.7f, -0.7f, 0.15f, 0.1f, VolumePaint.Of(VolumeFamily.Matte, PotLeaf), bend: 0.02f);
                    }
                }
            }
        }

        private static void Daisies(VolumeModelBuilder m, int look)
        {
            Daisy(m, 0f, 0.4f, 0f, 0.02f, 0.86f, -0.04f, 0.165f, look);
            Daisy(m, -0.1f, 0.4f, 0.02f, -0.25f, 0.71f, -0.08f, 0.135f, look);
            Daisy(m, 0.1f, 0.4f, 0.02f, 0.26f, 0.67f, -0.1f, 0.135f, look);
            for (int i = 0; i < 5; i++)
            {
                float a = (i - 2) * 0.62f, x = MathF.Sin(a), z = -MathF.Cos(a);
                m.Leaf(x * 0.08f, 0.4f, z * 0.06f, x, 0.75f, z * 0.5f, 0f, 0.5f, -1f, 0.32f, 0.13f, VolumePaint.Of(VolumeFamily.Matte, PotLeaf), bend: 0.1f);
            }
        }

        /// <summary>A daisy on its stem, its face toward the viewer and a little up.</summary>
        private static void Daisy(VolumeModelBuilder m, float x0, float y0, float z0, float x, float y, float z, float r, int look)
        {
            m.Tube(new[] { x0, y0, z0, (x0 * 0.35f) + (x * 0.65f), (y0 + y) / 2f, z0, x, y, z + 0.02f }, 0.016f, 0.013f, Green, -1f, 5, 2, LoftEnd.None, LoftEnd.None);
            var petals = VolumePaint.Of(VolumeFamily.Porcelain, PotDaisy[look], 0f, clear: true);
            const float Up = 0.3f;
            m.Push().At(x, y, z).Turn(0f, 1f, 0f, -x * 1.2f).Turn(1f, 0f, 0f, Up - (Pi / 2f));
            m.Disc(r, 0.004f, petals, dome: -0.18f * r, segments: 14);
            m.Push().At(0f, 0.012f, 0f).Ball(r * 0.3f, r * 0.2f, r * 0.3f, new VolumePaint(VolumeFamily.Satin, look == 2 ? C.WoodGrain : C.ButtonOrange), null, 2);
            m.Pop();
            m.Turn(1f, 0f, 0f, Pi).Disc(r, -0.002f, petals.With(C.IvyLeaf.Mix(Rgba.White, 0.72f)), segments: 14);
            m.Pop();
        }

        // ---- A honey pot ----

        private static readonly SheetLayout HoneyL = new SheetLayout(512);
        private static readonly VolumeRegion[] HoneySide = { HoneyL.Take(246, 182), HoneyL.Take(246, 182), HoneyL.Take(246, 182), HoneyL.Take(246, 182) };
        private static readonly VolumeRegion HoneyRope = HoneyL.Take(330, 14), HoneyTop = HoneyL.Take(90, 90), HoneyLidTop = HoneyL.Take(126, 126), HoneyLidSide = HoneyL.Take(330, 26);

        private static readonly Rgba Honey = C.MedalGold.Mix(C.ButtonOrange, 0.62f), HoneyGlaze = C.ButtonOrange.Mix(C.WoodDark, 0.5f), HoneyCream = C.CreamTop.Mix(C.WoodLight, 0.2f), RawClay = C.WoodLight.Mix(C.ButtonOrange, 0.28f);

        private static readonly VolumeSheet HoneySheet = HoneyL.Sheet("table/honey-pot", s =>
        {
            for (int k = 0; k < 4; k++)
            {
                // Two glazes, each whole and cracked.
                VolumeRegion r = HoneySide[k];
                bool cream = (k & 1) == 1, cracked = k >= 2;
                Rgba glaze = cream ? HoneyCream : HoneyGlaze;
                if (cream)
                {
                    Glazed(s, r, 5);
                    s.Each(r, (ref Texel px) => px.Mix(glaze, 0.7f));
                }
                else
                {
                    // Amber glaze: thin and bright on its shoulder, deep where it pooled (no grain: it is no wood).
                    Glazed(s, r, glaze, SlingshotPhysicsMatcaps.Tone(glaze, 0.66f, 0.08f, -4f), 5);
                }

                if (cream)
                {
                    // A band of honeycomb pressed round its foot.
                    s.Each(r, (ref Texel px) =>
                    {
                        float across = px.S * 10f, down = (px.T - 0.62f) * r.Height / (float)r.Width * 10f / 0.866f;
                        float row = MathF.Floor(down), fx = across + (0.5f * ((int)row & 1)), cell = MathF.Floor(fx), dx = fx - cell - 0.5f, dy = down - row - 0.5f;
                        float hex = MathF.Max(MathF.Abs(dx), (MathF.Abs(dx) * 0.5f) + (MathF.Abs(dy) * 0.9f));
                        float on = Smooth(0.615f, 0.625f, px.T) * Smooth(0.875f, 0.865f, px.T);
                        px.Mix(Honey.Lighten(0.15f * VolumeModelBuilder.Rand(5, (int)(cell + (row * 31f) + 400f))), 0.85f * on * Smooth(0.45f, 0.4f, hex));
                    });
                }

                s.Each(r, (ref Texel px) =>
                {
                    // Bare clay under a wavy glaze line.
                    float line = px.T - 0.9f - (0.02f * Noise.Fbm(px.Dx * 5f, 1f, px.Dz * 5f, 9, 2));
                    px.Light(-0.22f * Smooth(-0.05f, 0f, line));
                    px.Mix(RawClay, Smooth(-0.006f, 0.006f, line));
                });

                Bee(s, r, 0.5f, 0.57f, 0.17f);
                s.Drips(r, Honey, 4, 0.36f, 5);
                if (cracked)
                {
                    List<(float X, float Y, float X1, float Y1, float W0, float W1)> lines = CrackLines(0.62f, 0.95f, 9);
                    Rgba raw = RawClay.Lighten(0.35f), dark = C.WoodDarkLine.Darken(0.25f);
                    s.Each(r, (ref Texel px) =>
                    {
                        // Down from under the honey past the bee; it wells out of the break in a drop.
                        float x = px.X + 0.33f, core = CrackAt(lines, x, px.Y);
                        px.Mix(raw, 0.9f * Smooth(0.004f, -0.002f, CrackAt(lines, x - 0.012f, px.Y - 0.01f)));
                        px.Mix(dark, Smooth(0.003f, -0.003f, core));
                    });
                }
            }

            s.Rope(HoneyRope, C.WoodLight, 3, 12f);
            s.Fill(HoneyTop, Honey);
            s.Each(HoneyTop, (ref Texel px) => px.Light(0.2f * Noise.Fbm(px.X * 6f, px.Y * 6f, 1f, 3, 3)));

            // The lid: a turned round of light wood, its rings, a flower burnt into it.
            Rgba pine = C.WoodMid.Mix(C.ButtonOrange, 0.3f).Lighten(0.1f);
            s.EndGrain(HoneyLidTop, pine.Lighten(0.16f), 6);
            s.Each(HoneyLidTop, (ref Texel px) =>
            {
                float d = MathF.Sqrt((px.X * px.X) + (px.Y * px.Y)) / 0.328f;
                px.Light(-0.35f * Smooth(0.03f, 0.01f, MathF.Abs(d - 0.84f)));
                px.Light(0.25f * Smooth(0.03f, 0.01f, MathF.Abs(d - 0.88f)));
            });
            s.Stamp(HoneyLidTop, Flower, 0.5f, 0.5f, 0.17f, 0f, C.WoodDark, 0.018f);
            s.Stamp(HoneyLidTop, Round, 0.5f, 0.5f, 0.05f, 0f, C.WoodDark, 0.016f);
            s.Wood(HoneyLidSide, pine, 8, 0f);
        }, VolumeFamily.Honey, VolumeFamily.Porcelain, VolumeFamily.Glaze);

        /// <summary>A bee on a cream round.</summary>
        private static void Bee(SheetPainter s, VolumeRegion r, float x, float y, float size)
        {
            float w = r.Width / (float)VolumeSheet.TexelsPerCell, h = r.Height / (float)VolumeSheet.TexelsPerCell, k = size / 0.15f;
            Rgba ink = C.WoodDarkLine;
            s.Stamp(r, Round, x, y, size, 0f, C.CreamTop.Mix(Rgba.White, 0.4f));
            s.Stamp(r, Round, x, y, size, 0f, C.WoodDark, 0.012f);
            foreach (float side in new[] { -1f, 1f })
            {
                s.Stamp(r, LeafShape, x + (side * 0.034f * k / w), y - (0.06f * k / h), 0.062f * k, (Pi / 2f) - (side * 0.6f), C.StateLink2.Lighten(0.45f));
            }

            s.Stamp(r, Polar(24, a => 0.72f + (0.28f * MathF.Abs(MathF.Cos(a)))), x, y + (0.026f * k / h), 0.092f * k, 0f, C.MedalGold);
            foreach (float at in new[] { -0.035f, 0.012f })
            {
                s.Stamp(r, new[] { -0.17f, -0.8f, 0.17f, -0.8f, 0.17f, 0.8f, -0.17f, 0.8f }, x + (at * k / w), y + (0.026f * k / h), 0.078f * k, 0f, ink);
            }

            s.Stamp(r, Round, x + (0.066f * k / w), y + (0.012f * k / h), 0.013f * k, 0f, ink);
        }

        private static void HoneyPot(VolumeModelBuilder m, int look, bool open, bool holds, bool cracked)
        {
            // Its box 0.94 × 0.96 × 0.94: a round belly with honey run down it, a cord round its neck; a wooden lid, or its lid off
            // and the dipper in it.
            m.Sheet(HoneySheet);
            Rgba glaze = look == 1 ? HoneyCream : HoneyGlaze;
            var honey = new VolumePaint(VolumeFamily.Honey, Honey);
            VolumeProfile p = new VolumeProfile().Paint(new VolumePaint(VolumeFamily.Clay, RawClay)).To(0f, -0.462f).To(0.24f, -0.462f).To(0.255f, -0.48f).To(0.305f, -0.48f)
                .Paint(VolumePaint.Of(look == 1 ? VolumeFamily.Porcelain : VolumeFamily.Glaze, HoneySide[look + (cracked ? 2 : 0)], look == 1 ? 0.8f : 1f, 2)).Through(3, 0.312f, -0.474f, 0.43f, -0.335f, 0.47f, -0.152f, 0.44f, 0.049f, 0.315f, 0.222f);
            p.Paint(new VolumePaint(VolumeFamily.Glaze, glaze)).To(0.29f, 0.26f).To(0f, 0.26f);
            m.Push().Turn(0f, 1f, 0f, Aback).Lathe(p, 24);
            m.Pop();

            // The neck stands on the belly (a plane between them), honey over its lip.
            VolumeProfile neck = new VolumeProfile().Paint(new VolumePaint(VolumeFamily.Glaze, glaze)).To(0f, 0.2605f).To(0.285f, 0.2605f).To(0.285f, 0.31f).Paint(honey);
            if (open)
            {
                neck.Curve(0.332f, 0.325f, 0.324f, 0.385f, 4).Curve(0.31f, 0.425f, 0.278f, 0.415f, 3).To(0.268f, 0.37f).Paint(VolumePaint.Of(VolumeFamily.Honey, HoneyTop)).To(0f, 0.37f);
            }
            else
            {
                neck.Curve(0.329f, 0.315f, 0.326f, 0.352f, 4).To(0.3f, 0.362f).Paint(new VolumePaint(VolumeFamily.Matte, C.WoodDark)).To(0f, 0.362f);
            }

            m.Lathe(neck, 24);
            m.Hoop(0.286f, 0.264f, 0.286f, 0.306f, 0.026f, VolumePaint.Of(VolumeFamily.Wool, HoneyRope), 20);
            if (!open)
            {
                m.Lathe(new VolumeProfile().Paint(new VolumePaint(VolumeFamily.Wood, C.WoodDark)).To(0f, 0.364f).To(0.31f, 0.364f).Paint(VolumePaint.Of(VolumeFamily.Wood, HoneyLidSide)).Round(0.329f, 0.366f, 0.014f).To(0.329f, 0.45f)
                    .Round(0.326f, 0.48f, 0.026f).Paint(VolumePaint.Of(VolumeFamily.Wood, HoneyLidTop)).To(0f, 0.48f), 24);
                return;
            }

            if (holds)
            {
                Dipper(m);
            }
        }

        /// <summary>The dipper leaning in the honey: its grooved head half out of it, the honey still on its lower rings, a knob on its handle.</summary>
        private static void Dipper(VolumeModelBuilder m)
        {
            var wood = new VolumePaint(VolumeFamily.Wood, C.WoodMid.Mix(C.ButtonOrange, 0.3f).Lighten(0.12f));
            var honey = new VolumePaint(VolumeFamily.Honey, Honey);
            m.Push().At(-0.045f, 0.372f, -0.01f).Turn(0f, 0f, 1f, -0.42f);
            var p = new VolumeProfile().Paint(honey).To(0f, -0.02f).To(0.09f, -0.02f);
            for (int k = 0; k < 4; k++)
            {
                float y = 0.012f + (k * 0.052f), r = k == 3 ? 0.082f : k == 2 ? 0.1f : 0.106f;
                p.Paint(k < 2 ? honey : wood).To(0.062f, y).To(r, y + 0.012f).To(r, y + 0.034f).To(0.062f, y + 0.046f);
            }

            p.To(0.026f, 0.232f).To(0.021f, 0.42f).Curve(0.04f, 0.45f, 0.036f, 0.485f, 3).Curve(0.026f, 0.512f, 0f, 0.514f, 2);
            m.Lathe(p, 10);
            m.Pop();
        }

        // ---- A watering can ----

        private static readonly SheetLayout WaterL = new SheetLayout(512);
        private static readonly VolumeRegion[] WaterSide = { WaterL.Take(186, 122), WaterL.Take(186, 122), WaterL.Take(186, 122) };
        private static readonly VolumeRegion WaterInside = WaterL.Take(64, 30), WaterRose = WaterL.Take(48, 48);

        /// <summary>The cans' enamels: sky blue, poppy red, mint.</summary>
        private static readonly Rgba[] WaterPaint = { C.ButtonBlue.Mix(C.StateLink2, 0.2f), C.BadgeHard.Mix(C.LotusFill, 0.12f), C.StateLink.Mix(C.GardenLeaf3, 0.3f) };

        private static readonly VolumeSheet WaterSheet = WaterL.Sheet("table/watering-can", s =>
        {
            for (int i = 0; i < 3; i++)
            {
                VolumeRegion r = WaterSide[i];
                s.Enamel(r, WaterPaint[i], 9 + i, 0f);
                Rgba white = Rgba.White;
                s.Bands(r, 3, (0.1f, 0.135f, white), (0.865f, 0.9f, white));
                s.Groove(r, 0f, 0.985f, 1f, 0.985f, 0.02f, 0.8f);
                if (i == 1)
                {
                    for (int y = 0; y < 3; y++)
                    {
                        for (int x = 0; x < 6; x++)
                        {
                            s.Stamp(r, Round, (x + 0.25f + (0.5f * (y & 1))) / 6f, 0.28f + (y * 0.22f), 0.036f, 0f, white);
                        }
                    }
                }
                else
                {
                    Bloom(s, r, 0.5f, 0.45f, 0.17f, 0.1f, white, C.LawnLight);
                    Bloom(s, r, 0.06f, 0.5f, 0.08f, 0.4f, white, C.LawnLight);
                    Bloom(s, r, 0.94f, 0.5f, 0.08f, 0.4f, white, C.LawnLight);
                }
            }

            s.Tin(WaterInside, C.MedalSilver, 3);
            s.Shade(WaterInside, 2, 0.12f, 0.4f);
            s.Tin(WaterRose, C.MedalGold.Mix(C.MedalSilver, 0.35f), 4);
            for (int i = 0; i < 13; i++)
            {
                float a = i * 2.4f, ro = 0.36f * MathF.Sqrt(i / 13f);
                s.Stamp(WaterRose, Round, 0.5f + (ro * MathF.Cos(a)), 0.5f + (ro * MathF.Sin(a)), 0.011f, 0f, C.WoodDark.Darken(0.4f));
            }
        }, VolumeFamily.Lacquer, VolumeFamily.Metal, VolumeFamily.Honey);

        private static void WateringCan(VolumeModelBuilder m, int look)
        {
            // Its box 1.2 × 0.88 × 0.62: the body at the left, the spout to its right end, a handle from its front over to its back.
            m.Sheet(WaterSheet);
            var paint = new VolumePaint(VolumeFamily.Lacquer, WaterPaint[look]);
            var dark = new VolumePaint(VolumeFamily.Lacquer, SlingshotPhysicsMatcaps.Tone(WaterPaint[look], 0.86f, 0.04f));
            var brass = new VolumePaint(VolumeFamily.Metal, C.MedalGold.Mix(C.ButtonOrange, 0.12f), gloss: 0.8f);
            const float X = -0.24f, Foot = -0.44f, Rim = 0.176f;
            m.Push().At(X, 0f, 0f).Turn(0f, 1f, 0f, Aback);
            m.Lathe(new VolumeProfile().Paint(dark).To(0f, Foot + 0.014f).To(0.27f, Foot + 0.014f).Paint(brass).To(0.28f, Foot).Round(0.306f, Foot + 0.002f, 0.014f).To(0.304f, Foot + 0.05f)
                .Paint(VolumePaint.Of(VolumeFamily.Lacquer, WaterSide[look], 1f, 2)).To(0.284f, Rim - 0.045f)
                .Paint(brass).Curve(0.304f, Rim - 0.035f, 0.3f, Rim - 0.012f, 3).Curve(0.296f, Rim, 0.28f, Rim - 0.004f, 2)
                .Paint(VolumePaint.Of(VolumeFamily.Metal, WaterInside, 0.5f, 4)).To(0.268f, Rim - 0.15f)
                .Paint(new VolumePaint(VolumeFamily.Honey, C.StateLink2.Mix(C.ButtonBlue, 0.45f), gloss: 0.6f)).To(0f, Rim - 0.15f), 28);
            m.Pop();

            // The spout from low on the body up to its rose, and the strut that holds it.
            m.Tube(new[] { 0.03f, -0.285f, 0f, 0.15f, -0.2f, 0f, 0.29f, -0.01f, 0f, 0.42f, 0.16f, 0f, 0.487f, 0.23f, 0f }, 0.075f, 0.038f, paint, 0.05f, 10, 3, LoftEnd.None, LoftEnd.None);
            m.Push().At(0.487f, 0.23f, 0f).Turn(0f, 0f, 1f, -0.79f);
            m.Lathe(new VolumeProfile().Paint(paint).To(0.036f, -0.02f).Curve(0.045f, 0.03f, 0.094f, 0.045f, 3).Paint(brass).To(0.1f, 0.066f).Paint(VolumePaint.Of(VolumeFamily.Metal, WaterRose, 0.7f)).Curve(0.06f, 0.088f, 0f, 0.09f, 3), 16);
            m.Pop();
            m.Tube(new[] { 0.045f, 0.07f, 0f, 0.18f, 0.08f, 0f, 0.31f, 0.05f, 0f }, 0.014f, 0.014f, paint, -1f, 6, 2, LoftEnd.None, LoftEnd.None);

            // The handle: from the rim's front up over the top and down to low on its back.
            m.Tube(new[] { X + 0.262f, Rim - 0.03f, 0f, X + 0.2f, Rim + 0.12f, 0f, X + 0.02f, Rim + 0.225f, 0f, X - 0.2f, Rim + 0.17f, 0f, X - 0.325f, Rim - 0.02f, 0f, X - 0.33f, Rim - 0.17f, 0f, X - 0.283f, Rim - 0.27f, 0f }, 0.024f, 0.022f, paint, 0.03f, 8, 3, LoftEnd.None, LoftEnd.None, 1.4f);
        }

        // ---- A tin ----

        private static readonly SheetLayout CanL = new SheetLayout(512);
        private static readonly VolumeRegion[] CanLabel = { CanL.Take(212, 138), CanL.Take(212, 138), CanL.Take(212, 138), CanL.Take(212, 138) };
        private static readonly VolumeRegion CanLid = CanL.Take(120, 120), CanFoot = CanL.Take(90, 90), CanRim = CanL.Take(160, 10);

        private static readonly VolumeSheet CanSheet = CanL.Sheet("table/can", s =>
        {
            Rgba[] ground = { C.GardenLeaf3.Mix(C.Foliage, 0.35f), C.BadgeHard.Darken(0.04f), C.ButtonBlue.Mix(C.GardenGemT, 0.4f), C.StateLink.Mix(C.GardenLeaf1, 0.12f) };
            for (int i = 0; i < 4; i++)
            {
                VolumeRegion r = CanLabel[i];
                s.Fill(r, ground[i]);
                s.Each(r, (ref Texel px) =>
                {
                    // Printed paper: a hair of grain, its bottom shaded, a sunburst behind the picture.
                    float a = MathF.Atan2(px.Y, px.X);
                    px.Light(0.12f * Smooth(-0.1f, 0.1f, MathF.Sin(a * 12f)));
                    px.Light(0.03f * Noise.Fbm(px.X * 30f, px.Y * 30f, 1f, 3, 2));
                });
                s.Bands(r, 5, (0f, 0.075f, C.CreamTop), (0.075f, 0.105f, C.MedalGold), (0.895f, 0.925f, C.MedalGold), (0.925f, 1f, C.CreamTop));
                s.Stamp(r, Banner, 0.5f, 0.5f, 0.46f, 0f, C.MedalGold);
                s.Stamp(r, Banner, 0.5f, 0.5f, 0.42f, 0f, White);
                switch (i)
                {
                    case 0:
                        // An open pod with five peas.
                        s.Stamp(r, LeafShape, 0.5f, 0.53f, 0.31f, 0.12f, C.Foliage);
                        s.Stamp(r, LeafShape, 0.5f, 0.52f, 0.265f, 0.12f, C.LawnLight);
                        for (int k = 0; k < 5; k++)
                        {
                            float x = (k - 2) * 0.092f, size = k == 2 ? 0.062f : k == 1 || k == 3 ? 0.056f : 0.042f;
                            s.Stamp(r, Round, 0.5f + (x / 1.104f), 0.52f - (x * 0.12f / 0.72f), size, 0f, C.GardenLeaf1);
                            s.Stamp(r, Round, 0.5f + ((x - 0.016f) / 1.104f), 0.5f - (x * 0.12f / 0.72f), 0.014f, 0f, C.IvyLeaf.Lighten(0.6f), soft: 0.01f);
                        }

                        break;
                    case 1:
                        s.Stamp(r, Tomato, 0.5f, 0.54f, 0.185f, 0f, C.BadgeHard);
                        s.Stamp(r, Round, 0.44f, 0.46f, 0.036f, 0f, C.LotusTip, soft: 0.03f);
                        s.Stamp(r, Calyx, 0.5f, 0.35f, 0.105f, 0f, C.Foliage);
                        break;
                    case 2:
                        // A cob of corn out of its leaves.
                        s.Stamp(r, Polar(32, a => 1f / MathF.Sqrt(MathF.Pow(MathF.Cos(a), 2f) + (MathF.Pow(MathF.Sin(a), 2f) / 0.18f))), 0.5f, 0.48f, 0.27f, 0f, C.MedalGold);
                        s.Each(r, (ref Texel px) =>
                        {
                            float x = px.X, y = px.Y + 0.015f, d = MathF.Sqrt((x * x / (0.27f * 0.27f)) + (y * y / (0.114f * 0.114f)));
                            if (d < 0.97f)
                            {
                                float u = x * 26f, v = (y / MathF.Sqrt(MathF.Max(0.05f, 1f - (x * x / 0.0729f)))) * 30f, fu = u - MathF.Floor(u) - 0.5f, fv = v - MathF.Floor(v) - 0.5f;
                                px.Light(-0.3f * Smooth(0.3f, 0.5f, MathF.Max(MathF.Abs(fu), MathF.Abs(fv))));
                                px.Light(0.4f * Smooth(0.22f, 0.05f, MathF.Sqrt(((fu + 0.14f) * (fu + 0.14f)) + ((fv + 0.14f) * (fv + 0.14f)))));
                            }
                        });
                        s.Stamp(r, LeafShape, 0.39f, 0.6f, 0.19f, -0.25f, C.GardenLeaf3);
                        s.Stamp(r, LeafShape, 0.38f, 0.42f, 0.16f, 0.42f, C.FoliageLight);
                        break;
                    default:
                        // A peach and its leaf.
                        s.Stamp(r, LeafShape, 0.62f, 0.34f, 0.14f, 0.35f, C.GardenLeaf3);
                        s.Stamp(r, Round, 0.5f, 0.54f, 0.175f, 0f, C.ButtonOrange.Mix(C.BadgeHard, 0.4f).Lighten(0.12f));
                        s.Stamp(r, Round, 0.44f, 0.52f, 0.11f, 0f, C.MedalGold.WithAlpha(0.6f), soft: 0.06f);
                        s.Stamp(r, Crescent, 0.5f, 0.54f, 0.17f, 0f, C.BadgeHard.Mix(C.ButtonOrange, 0.45f));
                        break;
                }
            }

            // The lid: pressed rings and its ring to pull; the foot the same without it.
            foreach (VolumeRegion r in new[] { CanLid, CanFoot })
            {
                bool lid = r.X == CanLid.X && r.Y == CanLid.Y;
                float half = r.Width / (float)VolumeSheet.TexelsPerCell / 2f;
                s.Tin(r, C.MedalSilver, 5);
                s.Each(r, (ref Texel px) =>
                {
                    float d = MathF.Sqrt((px.X * px.X) + (px.Y * px.Y)) / half, slope = ((-px.X * 0.5f) - (px.Y * 0.8f)) / Math.Max(1e-4f, d * half);
                    foreach (float ring in new[] { 0.58f, 0.8f })
                    {
                        float x = (d - ring) / 0.045f;
                        px.Light(0.5f * slope * x * MathF.Exp(-x * x * 0.7f));
                    }

                    if (lid)
                    {
                        // The pull: a flat ring from the rivet toward the edge.
                        float rx = px.X, ry = px.Y - 0.055f, ring = MathF.Abs(MathF.Sqrt((rx * rx) + (ry * ry)) - 0.062f), rivet = MathF.Sqrt((px.X * px.X) + ((px.Y + 0.025f) * (px.Y + 0.025f)));
                        float tab = MathF.Min(ring - 0.017f, rivet - 0.034f);
                        px.Light(-0.35f * Smooth(0.022f, 0f, tab) * Smooth(-0.003f, 0.003f, tab));
                        px.Mix(C.MedalSilver.Lighten(0.55f), Smooth(0.003f, -0.003f, tab));
                        px.Light(-0.35f * Smooth(0.016f, 0.01f, rivet) * Smooth(0.004f, 0.01f, rivet));
                    }
                });
            }

            s.Tin(CanRim, C.MedalSilver.Lighten(0.2f), 8);
        }, VolumeFamily.Metal, VolumeFamily.Porcelain);

        private static void Can(VolumeModelBuilder m, int look, float turn)
        {
            // Its box 0.54 × 0.64 × 0.54: a rolled rim at each end, the label between them.
            m.Sheet(CanSheet);
            const int Segments = 26;
            const float R = 0.27f, H = 0.32f, Body = 0.2625f;
            VolumePaint rim = VolumePaint.Of(VolumeFamily.Metal, CanRim, 1f, 2), lid = VolumePaint.Of(VolumeFamily.Metal, CanLid, 0.6f), foot = VolumePaint.Of(VolumeFamily.Metal, CanFoot, 0.6f);
            m.Push().Turn(0f, 1f, 0f, Aback - turn);
            m.Lathe(new VolumeProfile().Paint(foot).To(0f, -H + 0.022f).To(0.244f, -H + 0.022f).Paint(rim).To(0.25f, -H).Round(R, -H, 0.012f).Round(R, -H + 0.034f, 0.01f).To(Body, -H + 0.04f)
                .Paint(VolumePaint.Of(VolumeFamily.Porcelain, CanLabel[look], 0.7f, 2)).To(Body, H - 0.04f)
                .Paint(rim).Round(R, H - 0.034f, 0.01f).Round(R, H, 0.012f).To(0.25f, H).To(0.244f, H - 0.022f).Paint(lid).To(0f, H - 0.022f), Segments);
            m.Pop();
        }
    }
}
