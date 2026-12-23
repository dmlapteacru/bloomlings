using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The table of Twig's Slingshot+ as an object of its own world (the owner's word of 2026-12-22: "now it is a picture, better to
    /// make it an object, so it looks more harmonious"): a thick top of honey planks with a painted band carved with daisies round
    /// its edge and an acorn medal in the middle of each side, on one turned leg that grows out of a tulip of leaves on a round
    /// foot. One design for any <see cref="PhysicsBoard"/> (wide, narrow, small, turned, higher or lower) in
    /// <see cref="Looks"/> colours of its paint; and the round patch of trodden earth it stands on. Drawn by the forms' own
    /// renderer, so it takes the same sun, the things' shadows and theirs.
    /// </summary>
    internal static class SlingshotFormsBoards
    {
        private const float Pi = (float)Math.PI;

        /// <summary>The paint's colours: poppy red, lotus pink, sky blue (never the lawn's own green).</summary>
        public const int Looks = 3;

        /// <summary>The paint of a stage's tables (from 0).</summary>
        public static int LookFor(int stage) => ((stage % Looks) + Looks) % Looks;

        /// <summary>The tags of a table's forms in the draw list: its top, its leg and foot.</summary>
        public const int TopTag = 1, LegTag = 3;

        private const int Flag = 1 << 30, Turned = 1 << 28, TopPart = 0, LegPart = 1, FootPart = 2;

        /// <summary>Sizes are kept in twentieths of a cell in a form's key.</summary>
        private const float Fine = 20f;

        /// <summary>
        /// Adds a table (its top, which catches the things' foot shadows, its leg and its foot, each at its own turn in the order,
        /// so what lies on the ground goes before and behind the leg) standing on the ground at <paramref name="floor"/>.
        /// </summary>
        public static void Add(VolumeRenderer r, in PhysicsBoard board, int look, float floor = PhysicsView.FloorY)
        {
            float thick = PhysicsView.TableThickness, under = board.Y - thick, height = under - floor;
            PhysicsRotation turn = PhysicsRotation.About(0f, 1f, 0f, board.Turn);
            int design = Flag | (Step(board.Width, 255) << 5) | (Step(board.Depth, 127) << 13) | (Step(height, 255) << 20) | (LookFor(look) << 2) | (Math.Abs(MathF.Sin(2f * board.Turn)) > 0.05f ? Turned : 0), whole = r.ItemCount;
            r.AddForm(new VolumeItem(VolumeItem.NoKind, board.X, board.Y - (thick / 2f), board.Z, turn, design: design | TopPart), new PhysicsPart(PhysicsPartShape.Box, 0f, 0f, 0f, board.Width, thick, board.Depth), 1f, TopTag, VolumeShadow.Catches);
            if (height < PhysicsBoard.FootHeight + 0.2f)
            {
                return;
            }

            float leg = height - PhysicsBoard.FootHeight, foot = PhysicsBoard.FootHeight, girth = board.Girth;
            r.AddForm(new VolumeItem(VolumeItem.NoKind, board.X, floor + foot + (leg / 2f), board.Z, turn, design: design | LegPart), new PhysicsPart(PhysicsPartShape.Cylinder, 0f, 0f, 0f, 2f * board.LegRadius, leg, 2f * board.LegRadius), 1f, LegTag, VolumeShadow.Lit, whole);
            r.AddForm(new VolumeItem(VolumeItem.NoKind, board.X, floor + (foot / 2f), board.Z, turn, design: design | FootPart), new PhysicsPart(PhysicsPartShape.Turned, 0f, 0f, 0f, 2f * board.FootRadius, foot, 2f * board.FootRadius, profile: FootOutline), 1f, LegTag, VolumeShadow.None, whole);
        }

        private static readonly PhysicsProfile FootOutline = new PhysicsProfile((1f, -1f), (0.98f, -0.2f), (0.42f, 1f));

        private static int Step(float cells, int most) => Math.Max(1, Math.Min(most, (int)MathF.Round(cells * Fine)));

        /// <summary>Whether an item is one of a table's forms.</summary>
        public static bool Draws(in VolumeItem item) => item.Kind == VolumeItem.NoKind && item.Design >= Flag;

        /// <summary>Whether it is a table's top, not its leg or foot.</summary>
        internal static bool IsTop(in VolumeItem item) => Draws(item) && (item.Design & 3) == TopPart;

        /// <summary>A form's key: above every kind's (the things that are no item are at bit 56).</summary>
        public static long Key(in VolumeItem item) => (1L << 57) | (long)item.Design;

        /// <summary>Asks for every form of a stage's tables ahead.</summary>
        public static void Prepare(IVolumeLook recipes, IReadOnlyList<PhysicsBoard> boards, int look)
        {
            var r = new VolumeRenderer(recipes);
            r.Begin();
            for (int i = 0; i < boards.Count; i++)
            {
                Add(r, boards[i], look);
            }
        }

        public static void Form(VolumeModelBuilder m, in VolumeItem item)
        {
            int d = item.Design & ~Flag, look = (d >> 2) & 7;
            float width = ((d >> 5) & 255) / Fine, depth = ((d >> 13) & 127) / Fine, height = ((d >> 20) & 255) / Fine;
            m.Sheet(Sheet);
            switch (d & 3)
            {
                case TopPart:
                    Top(m, width, depth, look, (d & Turned) != 0);
                    break;
                case LegPart:
                    Leg(m, height - PhysicsBoard.FootHeight, new PhysicsBoard(0f, 0f, 0f, width, depth).Girth, look);
                    break;
                default:
                    Foot(m, new PhysicsBoard(0f, 0f, 0f, width, depth).Girth, look);
                    break;
            }
        }

        // ---- The parts ----

        private static VolumePaint Wood(VolumeRegion region) => VolumePaint.Of(VolumeFamily.Wood, region);

        /// <summary>The planks with a rounded nose, the painted band set in under them, a second nose under it, and a medal in the middle of its front and its back (of every side when it stands turned).</summary>
        private static void Top(VolumeModelBuilder m, float width, float depth, int look, bool turned)
        {
            const float Deck = 0.12f, Band = 0.21f, Lip = 0.09f, Grid = 0.12f;
            float thick = PhysicsView.TableThickness, top = thick / 2f;
            VolumeRegion Mid(VolumeRegion r, float length) => r.Part(0.5f - (0.5f * Math.Min(1f, length / Long)), 0f, 0.5f + (0.5f * Math.Min(1f, length / Long)), 1f);
            VolumeRegion planks = Planks.Part(0.5f - (0.5f * Math.Min(1f, width / Long)), 0f, 0.5f + (0.5f * Math.Min(1f, width / Long)), Math.Min(1f, depth / Deep));
            var wood = new VolumeFaces { Top = Wood(planks), Bottom = Wood(Mid(Nose, width)), Front = Wood(Mid(Nose, width)), Back = Wood(Mid(Nose, width)), Left = Wood(Mid(Nose, depth)), Right = Wood(Mid(Nose, depth)) };

            m.Push().At(0f, top - Deck - Band - (Lip / 2f), 0f);
            VolumePaint low = Wood(Mid(Nose, width)).With(Shade(0.86f)), lowSide = Wood(Mid(Nose, depth)).With(Shade(0.86f));
            m.Box(width - 0.03f, Lip, depth - 0.03f, 0.03f, new VolumeFaces { Top = low, Bottom = low, Front = low, Back = low, Left = lowSide, Right = lowSide }, 0.6f, across: 0.6f);
            m.Pop();

            m.Push().At(0f, top - Deck - (Band / 2f), 0f);
            // Never to the very edge of its strip of the sheet: another paint's is beside it.
            VolumeRegion strip = Bands[look].Part(0f, 0.05f, 1f, 0.95f);
            // Of a glaze: set in as it is between two noses, its daisies stay white.
            VolumePaint paint = VolumePaint.Of(VolumeFamily.Porcelain, Mid(strip, width), 0f), side = VolumePaint.Of(VolumeFamily.Porcelain, Mid(strip, depth), 0f);
            // Sunk a hair into the wood over and under it, so its own edges never show.
            m.Box(width - 0.07f, Band + 0.03f, depth - 0.07f, 0.01f, new VolumeFaces { Top = paint, Bottom = paint, Front = paint, Back = paint, Left = side, Right = side }, 0.3f, across: 0.5f);
            m.Pop();

            m.Push().At(0f, top - (Deck / 2f), 0f);
            m.Box(width, Deck, depth, 0.042f, wood, Grid, across: Grid);
            m.Pop();

            for (int k = 0; k < 4; k += turned ? 1 : 2)
            {
                m.Push().Turn(0f, 1f, 0f, k * Pi / 2f).At(0f, top - Deck - (Band / 2f) + 0.005f, -((k & 1) == 0 ? depth : width) / 2f);
                Medal(m, look);
                m.Pop();
            }
        }

        /// <summary>A round medal of the top's own wood with an acorn carved on it, facing the frame's −z.</summary>
        private static void Medal(VolumeModelBuilder m, int look)
        {
            m.Push().Turn(1f, 0f, 0f, -Pi / 2f);
            m.Lathe(new VolumeProfile().Paint(Wood(Nose.Part(0.1f, 0f, 0.4f, 1f))).To(0f, -0.04f).To(0.2f, -0.04f).Round(0.2f, 0.035f, 0.022f).To(0.168f, 0.035f).Paint(new VolumePaint(VolumeFamily.Satin, C.CreamFace, gloss: 0.5f)).Curve(0.16f, 0.012f, 0.14f, 0.012f, 2).To(0f, 0.012f), 32);
            m.Pop();

            m.Push().At(0f, -0.038f, -0.016f);
            m.On();
            m.Ball(0.078f, 0.094f, 0.045f, new VolumePaint(VolumeFamily.Satin, C.MedalGold.Mix(C.ButtonOrange, 0.7f)), grid: 4);
            m.At(0f, 0.068f, -0.008f);
            m.On();
            m.Ball(0.096f, 0.05f, 0.054f, new VolumePaint(VolumeFamily.Wood, C.WoodDarkTop), grid: 4);
            m.At(0f, 0.052f, 0f);
            m.On();
            m.Ball(0.016f, 0.034f, 0.016f, new VolumePaint(VolumeFamily.Wood, C.WoodDark), grid: 2);
            m.Pop();
        }

        private static Rgba Shade(float light) => Rgba.Black.Mix(Rgba.White, light);

        /// <summary>The turned leg: a full belly under the top, a bead of paint between two gold ones, a waist held by a carved tulip of leaves.</summary>
        private static void Leg(VolumeModelBuilder m, float height, float girth, int look)
        {
            // The top's edge hides the leg's first quarter of a cell on the page: what is worth seeing starts under it.
            float h = height / 2f, k = girth, bead = h - Math.Min(0.36f, height * 0.36f), belly = bead - 0.17f, cup = Math.Min(0.4f, belly + h - 0.12f);
            VolumePaint wood = Wood(Turning), paint = new VolumePaint(VolumeFamily.Lacquer, Paints[look], gloss: 0.8f), gold = new VolumePaint(VolumeFamily.Satin, C.MedalGold.Mix(C.ButtonOrange, 0.25f), gloss: 0.8f), dark = Wood(Turning).With(Shade(0.8f));
            m.Lathe(new VolumeProfile()
                .Paint(wood).To(0f, -h).To(0.17f * k, -h)
                .Paint(VolumePaint.Of(VolumeFamily.Satin, Tulip, 0.5f)).Curve(0.225f * k, -h + 0.02f, 0.238f * k, -h + (cup * 0.3f), 4).Curve(0.245f * k, -h + (cup * 0.55f), 0.165f * k, -h + cup, 5)
                .Paint(wood).Curve(0.17f * k, belly - 0.13f, 0.215f * k, belly - 0.05f, 4).Curve(0.245f * k, belly + 0.02f, 0.2f * k, belly + 0.09f, 5)
                .Curve(0.17f * k, belly + 0.11f, 0.165f * k, bead - 0.05f, 2)
                .Paint(gold).Curve(0.2f * k, bead - 0.05f, 0.2f * k, bead - 0.03f, 2).Curve(0.2f * k, bead - 0.012f, 0.165f * k, bead - 0.01f, 2)
                .Paint(paint).Curve(0.245f * k, bead - 0.005f, 0.245f * k, bead + 0.045f, 4).Curve(0.245f * k, bead + 0.09f, 0.165f * k, bead + 0.095f, 4)
                .Paint(gold).Curve(0.2f * k, bead + 0.096f, 0.2f * k, bead + 0.115f, 2).Curve(0.2f * k, bead + 0.135f, 0.165f * k, bead + 0.137f, 2)
                .Paint(dark).Curve(0.19f * k, h - 0.07f, 0.42f * k, h - 0.05f, 4).To(0.42f * k, h).To(0f, h), 30);
        }

        /// <summary>The round foot: a step, a painted roll, a gold bead and the hill the leg stands on; blades of grass round it.</summary>
        private static void Foot(VolumeModelBuilder m, float girth, int look)
        {
            const float H = PhysicsBoard.FootHeight / 2f;
            float r = 0.72f * girth;
            VolumePaint wood = Wood(Turning), paint = VolumePaint.Of(VolumeFamily.Lacquer, FootBands[look], 0.8f), gold = new VolumePaint(VolumeFamily.Satin, C.MedalGold.Mix(C.ButtonOrange, 0.25f), gloss: 0.8f);
            m.Lathe(new VolumeProfile()
                .Paint(wood.With(Shade(0.9f))).To(0f, -H).To(r, -H).Round(r, -H + 0.075f, 0.02f).To(r - 0.045f, -H + 0.08f)
                .Paint(paint).Curve(r + 0.012f, -H + 0.09f, r - 0.012f, -H + 0.14f, 4).Curve(r - 0.03f, -H + 0.205f, r - 0.13f, -H + 0.21f, 4)
                .Paint(gold).Curve(r - 0.115f, -H + 0.222f, r - 0.125f, -H + 0.236f, 2).Curve(r - 0.14f, -H + 0.25f, r - 0.17f, -H + 0.248f, 2)
                .Paint(wood).Curve(r * 0.5f, H - 0.075f, 0.24f * girth, H - 0.04f, 5).Curve(0.2f * girth, H - 0.03f, 0.19f * girth, H, 2).To(0f, H), 40);

            // Grass where the foot stands on the earth.
            for (int i = 0; i < 26; i++)
            {
                float a = (i + (0.7f * VolumeModelBuilder.Rand(41, i))) * 2f * Pi / 26f, x = MathF.Sin(a), z = -MathF.Cos(a), away = r + 0.005f + (0.03f * VolumeModelBuilder.Rand(42, i)), lean = 0.35f + (0.7f * VolumeModelBuilder.Rand(43, i)), aside = 1.2f * (VolumeModelBuilder.Rand(44, i) - 0.5f);
                m.Leaf(x * away, -H - 0.004f, z * away, (x * lean) - (z * aside), 1f, (z * lean) + (x * aside), x, 0.4f, z, 0.1f + (0.09f * VolumeModelBuilder.Rand(45, i)), 0.045f, new VolumePaint(VolumeFamily.Matte, C.LawnDark.Mix(C.LawnLight, 0.75f * VolumeModelBuilder.Rand(46, i))), bend: 0.03f, fold: 0.2f, belly: 0.3f);
            }
        }

        // ---- The sheet ----

        /// <summary>The longest top a region is painted for (cells), and the deepest.</summary>
        private const float Long = PhysicsView.TableWidth, Deep = PhysicsView.TableDepth;

        private static readonly SheetLayout L = new SheetLayout(1024);

        // The top is seen flat on from the side: its boards need few texels across.
        private static readonly VolumeRegion Planks = L.Take(1008, 220), Turning = L.Take(420, 200), Tulip = L.Take(420, 110), Nose = L.Take(1008, 28);
        private static readonly VolumeRegion[] Bands = { L.Take(1008, 40), L.Take(1008, 40), L.Take(1008, 40) }, FootBands = { L.Take(840, 34), L.Take(840, 34), L.Take(840, 34) };

        private static readonly Rgba[] Paints =
        {
            C.BadgeHard.Mix(C.ButtonOrange, 0.12f), C.LotusFill.Mix(C.BadgeHard, 0.1f), C.ButtonBlue.Mix(C.GardenLeaf1, 0.12f),
        };

        /// <summary>The honey of its wood.</summary>
        private static readonly Rgba Honey = C.WoodEdge.Mix(C.ButtonOrange, 0.42f);

        private static readonly float[] Petal = Oval(0.6f, 1f), LeafShape = Oval(0.4f, 1f);

        private static float[] Oval(float wide, float tall)
        {
            var shape = new float[24];
            for (int i = 0; i < 12; i++)
            {
                float a = i * Pi / 6f;
                shape[i * 2] = wide / 2f * MathF.Cos(a);
                shape[(i * 2) + 1] = (tall / 2f) + (tall / 2f * MathF.Sin(a));
            }

            return shape;
        }

        /// <summary>The one picture the tables wear.</summary>
        internal static readonly VolumeSheet Sheet = L.Sheet("boards/table", Paint, VolumeFamily.Lacquer, VolumeFamily.Satin);

        private static void Paint(SheetPainter s)
        {
            // Five long planks, a dark seam between them, a nail at each end.
            const int Boards = 5;
            for (int i = 0; i < Boards; i++)
            {
                VolumeRegion board = Planks.Part(0f, i / (float)Boards, 1f, (i + 1f) / Boards);
                s.Wood(board, SlingshotPhysicsMatcaps.Tone(Honey, 1.03f + (0.1f * (VolumeModelBuilder.Rand(7, i) - 0.5f)), -0.02f), 31 + (i * 7), 0.4f, 0.8f, 0.6f);
            }

            for (int i = 1; i < Boards; i++)
            {
                s.Groove(Planks, 0f, i / (float)Boards, 1f, i / (float)Boards, 0.02f, 1.2f);
            }

            s.Wood(Nose, SlingshotPhysicsMatcaps.Tone(Honey, 1.05f, 0f), 77, 0f, 0.8f, 0f);
            s.Wood(Turning, SlingshotPhysicsMatcaps.Tone(Honey, 0.98f, 0.04f), 91, 0.3f, 0.85f, 0f);

            // The tulip round the waist: broad leaves carved in the wood and painted, five behind and five before them, each with a pale rib, its edge lit.
            s.Wood(Tulip, SlingshotPhysicsMatcaps.Tone(Honey, 0.98f, 0.04f), 91, 0f, 0.85f, 0f);
            Rgba leaf = C.GardenLeaf1.Mix(C.LawnLight, 0.3f), back = C.GardenLeaf1.Mix(C.LawnDark, 0.45f), rib = C.LawnLight.Mix(C.CreamTop, 0.65f);
            s.Each(Tulip, (ref Texel px) =>
            {
                for (int row = 0; row < 2; row++)
                {
                    float at = (px.S * 5f) + (row * 0.5f), off = Math.Abs(at - MathF.Floor(at) - 0.5f) * 2f, tip = row == 0 ? 0.04f : 0.2f;

                    // How far up the leaf reaches there: broad to its middle, then round in to its tip.
                    float top = tip + ((1f - tip) * 0.62f * MathF.Pow(off, 2.3f)), inside = px.T - top;
                    float edge = 0.03f, cover = SheetPainter.Smooth(-edge * 0.5f, edge * 0.5f, inside);
                    px.Light(-0.35f * SheetPainter.Smooth(-0.09f, 0f, inside) * (1f - cover));
                    if (cover <= 0f)
                    {
                        continue;
                    }

                    px.Mix(row == 0 ? back : leaf, cover);
                    px.Light(0.28f * cover * SheetPainter.Smooth(0.085f, 0.03f, inside));
                    px.Light(-0.08f * cover * SheetPainter.Smooth(0.6f, 1f, px.T));
                    px.Mix(rib, 0.75f * cover * SheetPainter.Smooth(0.09f, 0.05f, off) * SheetPainter.Smooth(0.02f, 0.12f, inside));
                }
            });
            for (int look = 0; look < Looks; look++)
            {
                Garland(s, Bands[look], Paints[look], 10, look);
                Garland(s, FootBands[look], Paints[look], 10, look);
            }
        }

        /// <summary>A painted band: daisies a step apart with a pair of leaves between them, pale against the paint, an even number of steps each side of the middle.</summary>
        private static void Garland(SheetPainter s, VolumeRegion band, Rgba paint, int steps, int look)
        {
            float high = band.Height / (float)VolumeSheet.TexelsPerCell;
            Rgba leaf = C.GardenLeaf1.Mix(C.LawnLight, 0.35f).Mix(C.CreamTop, 0.12f);
            s.Each(band, (ref Texel px) =>
            {
                px.Set(paint);
                px.A = 1f;
                px.Light(0.06f * Noise.Fbm(px.X * 6f, px.Y * 30f, 2f, 3 + look, 2));
                px.Light(-0.22f * SheetPainter.Smooth(0.22f, 0f, px.T));
            });
            for (int i = 0; i < steps; i++)
            {
                float at = (i + 0.5f) / steps, next = (i + 1f) / steps;
                for (int k = 0; k < 5; k++)
                {
                    s.Stamp(band, Petal, at, 0.5f, high * 0.4f, k * 2f * Pi / 5f, Rgba.White.Mix(C.CreamTop, 0.4f), soft: 0.003f);
                }

                s.Stamp(band, Dot, at, 0.5f, high * 0.14f, 0f, C.MedalGold.Mix(C.ButtonOrange, 0.35f), soft: 0.003f);
                if (i + 1 < steps)
                {
                    s.Stamp(band, LeafShape, next, 0.5f, high * 0.95f, Pi / 2.35f, leaf, soft: 0.003f);
                    s.Stamp(band, LeafShape, next, 0.5f, high * 0.95f, -Pi / 2.35f, leaf, soft: 0.003f);
                }
            }
        }

        private static readonly float[] Dot = Ngon(12);

        private static float[] Ngon(int n)
        {
            var shape = new float[n * 2];
            for (int i = 0; i < n; i++)
            {
                shape[i * 2] = MathF.Cos(i * 2f * Pi / n);
                shape[(i * 2) + 1] = MathF.Sin(i * 2f * Pi / n);
            }

            return shape;
        }

        // ---- The ground ----

        /// <summary>The patch's picture: so many texels, seen flat on, so fewer up than across.</summary>
        private const int EarthWidth = 900, EarthHeight = 250;

        /// <summary>How big it shows on the page (cells across and up) under the widest table: its rim is drawn in the page's measures, so its tufts stand up as the lawn's do.</summary>
        private const float EarthAcross = 5.6f, EarthUp = 1.12f;

        private static int s_earth = -1;

        /// <summary>The trodden earth's picture (<see cref="SlingshotPhysicsMatcaps.Get"/>).</summary>
        public static int Earth => s_earth >= 0 ? s_earth : s_earth = SlingshotPhysicsMatcaps.Sheet("sheet/boards/earth", EarthWidth, EarthHeight, EarthPixels);

        /// <summary>The ground of a stage: a round patch under its tables, a little wider than they are together, and the shadows on it and on the lawn round it.</summary>
        public static VolumeGround Ground(IReadOnlyList<PhysicsBoard> boards, float floor = PhysicsView.FloorY)
        {
            float x0 = float.MaxValue, x1 = float.MinValue, z0 = float.MaxValue, z1 = float.MinValue;
            for (int i = 0; i < boards.Count; i++)
            {
                PhysicsBoard b = boards[i];
                float reach = Math.Max(b.FootRadius + 1.2f, 0.42f * b.Width);
                x0 = Math.Min(x0, b.X - reach);
                x1 = Math.Max(x1, b.X + reach);
                z0 = Math.Min(z0, b.Z);
                z1 = Math.Max(z1, b.Z);
            }

            // More of it behind than before: there the sun throws the tables' shadows, and on earth they read best.
            // The shadows go on well behind the tables, where what flies off comes to lie.
            const float Rim = 0.45f, Before = 3.3f, Behind = 3.2f, Far = 9f;
            return new VolumeGround(floor, PhysicsView.Mid - 4.6f, PhysicsView.Mid + 4.6f, -4f, Far, Earth, x0 - Rim, x1 + Rim, z0 - Before, z1 + Behind, C.LawnDark.Mix(C.MinigameShadow, 0.62f).Darken(0.55f).WithAlpha(0.6f));
        }

        private static byte[] EarthPixels(int w, int h)
        {
            var bytes = new byte[w * h * 4];
            Rgba soil = C.StoneLip.Mix(C.ButtonOrange, 0.24f), light = C.WoodMid.Mix(C.ButtonOrange, 0.12f), deep = C.WoodDarkTop.Mix(C.StoneLip, 0.3f), grass = C.LawnLight.Mix(C.ButtonOrange, 0.17f), dark = C.LawnDark.Mix(C.LawnLight, 0.5f);
            const float A = EarthAcross * 0.47f, B = EarthUp * 0.405f, Blade = 0.055f, Room = 0.1f;
            UiRaster.Rows(w, h, y =>
            {
                float v = ((y + 0.5f) / h * 2f) - 1f;
                for (int x = 0; x < w; x++)
                {
                    float u = ((x + 0.5f) / w * 2f) - 1f, mx = u * EarthAcross / 2f, my = v * EarthUp / 2f, inside = Within(mx, my);
                    int at = ((y * w) + x) * 4;
                    if (inside < -0.16f)
                    {
                        // Clear, in the lawn's own colour: no dark fringe where the picture is drawn smaller.
                        (bytes[at], bytes[at + 1], bytes[at + 2]) = (grass.R, grass.G, grass.B);
                        continue;
                    }

                    float px = u * 4f, pz = v * 2.6f, broad = Noise.Fbm(px * 0.9f, pz * 1.3f, 4f, 21, 3), fine = Noise.Fbm(px * 9f, pz * 12f, 5f, 22, 2);
                    Texel t = default;
                    t.Set(soil);
                    t.Mix(light, SheetPainter.Smooth(-0.2f, 0.7f, broad + (0.5f * (1f - MathF.Sqrt((u * u) + (v * v))))));
                    t.Light((0.07f * fine) + (0.05f * broad));

                    // Pebbles and dents, few.
                    Noise.Cells(px * 3.1f, pz * 4.2f, 2f, 23, out float near, out _, out float id);
                    float stone = id > 0.72f ? SheetPainter.Smooth(0.13f, 0.09f, near) : 0f, under = id > 0.72f ? SheetPainter.Smooth(0.2f, 0.12f, near) : 0f;
                    t.Mix(deep, 0.5f * under * (1f - stone));
                    t.Mix(C.StoneFace.Mix(light, 0.35f), stone * 0.85f);

                    // Worn less toward its rim, and in the shade of the lawn's edge there.
                    t.Mix(deep, 0.3f * SheetPainter.Smooth(0.11f, 0.01f, inside + (0.02f * fine)));
                    float alpha = SheetPainter.Smooth(-0.012f, 0.008f, inside);

                    // The lawn's tufts stand up at its rim: over the earth at its near side, away from it at its far one. A blade grows where the rim is, tapering.
                    for (int row = 0; row < 3; row++)
                    {
                        float step = Blade * (1f + (0.13f * row)), column = (mx / step) + (0.37f * row);
                        for (int k = -1; k <= 1; k++)
                        {
                            int i = (int)MathF.Floor(column) + k + 400;
                            float r = VolumeModelBuilder.Rand(61 + row, i), foot = (i - 400 + 0.5f + (0.5f * (VolumeModelBuilder.Rand(64 + row, i) - 0.5f)) - (0.37f * row)) * step;
                            float half = MathF.Sqrt(Math.Max(0f, 1f - (foot * foot / (A * A)))) * B;
                            if (half <= 0f)
                            {
                                continue;
                            }

                            for (int side = -1; side <= 1; side += 2)
                            {
                                // The rim under this blade, found again from the ellipse with its bumps.
                                float rimY = side * half, off = Within(foot, rimY);
                                rimY += side * off;
                                float tall = Room * (0.45f + (0.55f * r)) * (side < 0 ? 0.55f : 1f), up = (rimY + (0.018f * (1f + row)) - my) / tall;
                                if (up is < -0.5f or > 1f)
                                {
                                    continue;
                                }

                                float lean = (VolumeModelBuilder.Rand(67 + row, i) - 0.5f) * 0.09f, wide = step * 0.62f * (1f - Math.Max(0f, up)) * (up < 0f ? 1f + (2f * up) : 1f), off2 = Math.Abs(mx - foot - (lean * up * up));
                                float cover = SheetPainter.Smooth(wide, wide - 0.012f, off2);
                                if (cover <= 0f)
                                {
                                    continue;
                                }

                                t.Mix(dark.Mix(grass, Math.Min(1f, 0.45f + (0.5f * Math.Max(0f, up)) + (0.35f * VolumeModelBuilder.Rand(70 + row, i)))), cover);
                                alpha = Math.Max(alpha, cover * SheetPainter.Smooth(-0.5f, 0f, up));
                            }
                        }
                    }

                    bytes[at] = SlingshotPhysicsMatcaps.B8(t.R);
                    bytes[at + 1] = SlingshotPhysicsMatcaps.B8(t.G);
                    bytes[at + 2] = SlingshotPhysicsMatcaps.B8(t.B);
                    bytes[at + 3] = SlingshotPhysicsMatcaps.B8(alpha);
                }
            });
            return bytes;

            // How far within the earth's rim a place is (cells of the page), its rim running a little in and out.
            static float Within(float px, float py)
            {
                float a = px / A, b = py / B, d = MathF.Sqrt((a * a) + (b * b)), slope = MathF.Sqrt((a * a / (A * A)) + (b * b / (B * B))) / Math.Max(1e-3f, d);
                float rx = px / Math.Max(0.05f, d), ry = py / Math.Max(0.05f, d);
                return ((1f - d) / Math.Max(1e-3f, slope)) + (0.05f * Noise.Fbm(rx * 1.7f, ry * 1.7f, 1f, 11, 2)) + (0.02f * Noise.Value(rx * 7f, ry * 7f, 3f, 12));
            }
        }
    }
}
