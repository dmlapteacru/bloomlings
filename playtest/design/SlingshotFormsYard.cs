using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The yard's things of Twig's Slingshot+ as whole forms (the owner's word of 2026-12-21: "so the objects look more like
    /// themselves"): what is wood, rubber, wool and stone. A crate of slats with apples, with eggs in straw or with carrots, or
    /// nailed shut; a plank; a birdhouse with its bird at home; a keg; a ball; a ball of yarn; a rubber boot; a hewn slab and a
    /// pillar; the boulder and the three sizes of stone; a brick; and the acorn that flies. Each keeps inside its kind's colliders
    /// (<see cref="PhysicsVolumes.Parts"/>) but for a perch, a bird's beak, a nail's head or a boot's loop. What comes in packs has several
    /// looks, chosen by the piece's id, so a wall of them is not a stamp; what cracks has a second form, broken where it shows.
    /// </summary>
    internal static class SlingshotFormsYard
    {
        private const float Pi = (float)Math.PI;

        /// <summary>The <see cref="VolumeItem.Design"/> of the acorn among the things that are no item (<see cref="VolumeItem.NoKind"/>).</summary>
        public const int Acorn = 1;

        /// <summary>And of what tumbles out of a broken thing (<see cref="VolumeThing"/>).</summary>
        private const int AppleThing = 2, EggThing = 3, CarrotThing = 4, StrawThing = 5, HoopThing = 6, LowHoopThing = 7;

        /// <summary>Added to a design for a break (<see cref="VolumeBreak.Bare"/>): the thing without what tumbles out of it.</summary>
        private const int BareDesign = 1000;

        /// <summary>How many looks each kind comes in.</summary>
        public static int Looks(PhysicsItemKind kind) => kind switch
        {
            PhysicsItemKind.Crate => 8,
            PhysicsItemKind.Plank => 4,
            PhysicsItemKind.Birdhouse => 3,
            PhysicsItemKind.Keg => 2,
            PhysicsItemKind.Ball => 3,
            PhysicsItemKind.Yarn => 4,
            PhysicsItemKind.Boot => 3,
            PhysicsItemKind.Slab => 2,
            PhysicsItemKind.Post => 2,
            PhysicsItemKind.Boulder => 2,
            PhysicsItemKind.Stone => 4,
            PhysicsItemKind.Brick => 5,
            _ => 1,
        };

        /// <summary>The sheet a kind wears (what is no item: the acorn's).</summary>
        public static VolumeSheet SheetOf(PhysicsItemKind kind) => kind switch
        {
            PhysicsItemKind.Crate => CrateSheet,
            PhysicsItemKind.Plank => PlankSheet,
            PhysicsItemKind.Birdhouse => HouseSheet,
            PhysicsItemKind.Keg => KegSheet,
            PhysicsItemKind.Ball => BallSheet,
            PhysicsItemKind.Yarn => YarnSheet,
            PhysicsItemKind.Boot => BootSheet,
            PhysicsItemKind.Slab => HewnSheet,
            PhysicsItemKind.Post => HewnSheet,
            PhysicsItemKind.Boulder => RockSheet,
            PhysicsItemKind.Stone => RockSheet,
            PhysicsItemKind.Brick => BrickSheet,
            _ => AcornSheet,
        };

        /// <summary>
        /// Which of its kind's looks a piece wears: its design's (<see cref="SlingshotFormsTable.Design(in PhysicsPlacement, IReadOnlyList{PhysicsPlacement})"/>:
        /// chosen among its neighbours'), else by its id, scattered; the first for a piece with neither.
        /// </summary>
        public static int Look(in VolumeItem item)
        {
            int looks = Looks(item.Kind), design = item.Design % BareDesign;
            if (design > 0)
            {
                return ((design - 1) / 2) % looks;
            }

            return item.Id < 0 ? 0 : Math.Min(looks - 1, (int)(VolumeModelBuilder.Rand(((int)item.Kind * 31) + 7, item.Id) * looks));
        }

        /// <summary>The design of a look (0 up to <see cref="Looks"/>): whether the thing stands open is in it.</summary>
        public static int DesignOf(int look, bool open) => 1 + (look * 2) + (open ? 1 : 0);

        /// <summary>Whether a crate stands open, what is in it showing: one with a design says so (a crate that carries something has a lid); one without does.</summary>
        private static bool Open(in VolumeItem item) => item.Design % BareDesign is int design && (design == 0 || (design & 1) == 0);

        /// <summary>How much two of a kind's looks are alike to the eye (1 the same): two crates of apples of another age are near enough.</summary>
        public static float Alike(PhysicsItemKind kind, int a, int b) => a == b ? 1f : kind == PhysicsItemKind.Crate && Holds(a) == Holds(b) ? 0.7f : 0f;

        /// <summary>A form's key (<see cref="IVolumeForms.FormKey"/>), or −1 for a kind that is not the yard's.</summary>
        public static long Key(in VolumeItem item)
        {
            if (item.Kind == VolumeItem.NoKind)
            {
                // Above every kind's keys, the table's (SlingshotFormsTable.Key: its kind from bit 40 on) too: one of them must never find an egg in a plate's place.
                return item.Design >= Acorn && item.Design <= LowHoopThing ? (1L << 56) | (long)item.Design : -1;
            }

            if (Looks(item.Kind) < 2)
            {
                return -1;
            }

            long span = PhysicsVolumes.TakesSpan(item.Kind) ? (long)MathF.Round(PhysicsVolumes.Size(item.Kind, item.Span).Width * 200f) : 0;
            bool breaks = item.Damage > 0 && item.Kind is PhysicsItemKind.Crate or PhysicsItemKind.Plank or PhysicsItemKind.Birdhouse or PhysicsItemKind.Keg or PhysicsItemKind.Brick;
            return (((long)item.Kind + 1L) << 32) | (span << 8) | (item.Design >= BareDesign ? 1L << 6 : 0L) | (item.Kind == PhysicsItemKind.Crate && !Open(item) ? 1L << 5 : 0L) | ((long)Look(item) << 1) | (breaks && item.Damage > 0 ? 1L : 0L);
        }

        /// <summary>Builds a piece's other forms ahead: its break's.</summary>
        public static void Prepare(IVolumeLook look, in VolumeItem item)
        {
            VolumeBreak broken = Break(item);
            if (broken.Bare > 0)
            {
                VolumeForms.Of(look, item.With(1, 1, 0f).Wearing(broken.Bare));
            }

            for (int i = 0; broken.Things != null && i < broken.Things.Count; i++)
            {
                VolumeForms.Of(look, new VolumeItem(VolumeItem.NoKind, 0f, 0f, 0f, PhysicsRotation.Identity, design: broken.Things[i].Design));
            }
        }

        // ---- How they break ----

        private static VolumeThing[] Fruits(params float[] at)
        {
            var things = new VolumeThing[at.Length / 4];
            for (int i = 0; i < things.Length; i++)
            {
                things[i] = new VolumeThing(AppleThing, at[i * 4], at[(i * 4) + 1], at[(i * 4) + 2], PhysicsRotation.About(0.4f, 0.2f, 1f, at[(i * 4) + 3]));
            }

            return things;
        }

        private static readonly VolumeThing[] Apples = Fruits(-0.27f, 0.24f, -0.22f, 0.5f, 0f, 0.26f, -0.25f, -0.4f, 0.27f, 0.23f, -0.2f, 0.9f, -0.16f, -0.02f, -0.2f, -0.8f, 0.17f, -0.05f, -0.2f, 0.2f, 0.02f, -0.24f, -0.2f, 1.2f);

        private static readonly VolumeThing[] Eggs =
        {
            new VolumeThing(StrawThing, -0.2f, 0.1f, -0.1f, PhysicsRotation.About(0f, 0f, 1f, 0.3f)), new VolumeThing(StrawThing, 0.2f, 0.02f, -0.1f, PhysicsRotation.About(0f, 0f, 1f, -0.5f)), new VolumeThing(StrawThing, 0f, -0.2f, -0.1f, PhysicsRotation.About(0f, 0f, 1f, 1.4f)),
            new VolumeThing(EggThing, -0.16f, 0.3f, -0.17f, PhysicsRotation.About(0f, 0f, 1f, 0.4f)), new VolumeThing(EggThing, 0.12f, 0.31f, -0.2f, PhysicsRotation.About(0f, 0f, 1f, -0.5f)), new VolumeThing(EggThing, 0.03f, 0.1f, -0.2f, PhysicsRotation.About(0f, 0f, 1f, 1f)),
        };

        private static readonly VolumeThing[] Carrots =
        {
            new VolumeThing(CarrotThing, -0.06f, 0.26f, -0.2f, PhysicsRotation.About(0f, 0f, 1f, 0.12f)), new VolumeThing(CarrotThing, 0.08f, 0.1f, -0.2f, PhysicsRotation.About(0f, 0f, 1f, 2.9f)),
            new VolumeThing(CarrotThing, -0.04f, -0.06f, -0.2f, PhysicsRotation.About(0f, 0f, 1f, -0.3f)), new VolumeThing(CarrotThing, 0.05f, -0.22f, -0.2f, PhysicsRotation.About(0f, 0f, 1f, 3.4f)),
        };

        // A keg's three hoops as they hang when it is struck (the fourth has sprung off): the outer two are a little narrower.
        private static readonly VolumeThing[] Hoops =
        {
            new VolumeThing(LowHoopThing, 0f, -0.42f, 0f, PhysicsRotation.Identity, 1f, true), new VolumeThing(HoopThing, 0f, -0.215f, 0f, PhysicsRotation.Identity, 1f, true), new VolumeThing(LowHoopThing, 0f, 0.42f, 0f, PhysicsRotation.Identity, 1f, true),
        };

        /// <summary>How each splits (made after the sheets their insides are cut from).</summary>
        private static class Grains
        {
            public static readonly VolumeGrain Slats = new VolumeGrain(false, new[] { -0.185f, 0.145f, 0.45f }, 0.5f, 0.065f, CrateSheet, CrateBoard, Shade(0.96f), around: true);
            public static readonly VolumeGrain Shut = new VolumeGrain(false, new[] { -0.33f, -0.02f, 0.29f, 0.45f }, 0.5f, 0.065f, CrateSheet, CrateBoard, Shade(0.96f), around: true);
            public static readonly VolumeGrain[] Planks = Array.ConvertAll(new[] { 0, 1, 2 }, k => new VolumeGrain(false, new[] { 0.21f }, 0.62f, 0.12f, PlankSheet, PlankTop[k == 2 ? 0 : k], Shade(0.94f)));
            public static readonly VolumeGrain House = new VolumeGrain(true, new[] { -0.13f, 0.13f }, 0.4f, 0.07f, HouseSheet, HouseBoard, SlingshotPhysicsMatcaps.Tone(Fresh, 0.92f, 0.08f), cap: (1.12f / 2f) - (1.12f * PhysicsVolumes.RoofShare));
            public static readonly VolumeGrain Keg = new VolumeGrain(true, Array.ConvertAll(new[] { -60f, -36f, -12f, 12f, 36f, 60f }, a => 0.5f * PhysicsVolumes.Size(PhysicsItemKind.Keg).Width * MathF.Sin(a * Pi / 180f)), 0.62f, 0.09f, KegSheet, KegInside, Rgba.White, round: true, cap: 0.44f);
        }

        /// <summary>What each is inside when it breaks for good: pale splintered wood along its boards and what was in it, or a brick's red halves and crumbs.</summary>
        public static VolumeBreak Break(in VolumeItem item)
        {
            if (item.Kind == VolumeItem.NoKind)
            {
                return default;
            }

            int look = Look(item), bare = BareDesign + DesignOf(look, Open(item));
            Rgba dust = C.WoodLight.Mix(C.WoodMid, 0.4f);
            switch (item.Kind)
            {
                case PhysicsItemKind.Crate:
                    return new VolumeBreak(Fresh, 0.055f, dust, 10, wet: false, bare: bare, grain: Holds(look) == 3 ? Grains.Shut : Grains.Slats, things: Holds(look) switch { 1 => Eggs, 2 => Carrots, _ => Apples });
                case PhysicsItemKind.Plank:
                    return new VolumeBreak(Fresh, 0.07f, dust, 14, wet: false, grain: Grains.Planks[look % PlankLooks]);
                case PhysicsItemKind.Birdhouse:
                    return new VolumeBreak(Fresh, 0.05f, dust, 10, wet: false, grain: Grains.House);
                case PhysicsItemKind.Keg:
                    return new VolumeBreak(Fresh, 0.045f, Juice, 18, bare: bare, grain: Grains.Keg, things: Hoops);
                case PhysicsItemKind.Brick:
                {
                    Rgba red = SlingshotPhysicsMatcaps.Tone(BrickRed, 1.18f, -0.1f, 6f);
                    return new VolumeBreak(red, 0.11f, SlingshotPhysicsMatcaps.Tone(red, 0.95f), 26, wet: false, seeds: 5);
                }

                default:
                    return default;
            }
        }

        /// <summary>Builds a form (<see cref="IVolumeForms.Form"/>): once a key.</summary>
        public static void Form(VolumeModelBuilder m, in VolumeItem item)
        {
            if (item.Kind == VolumeItem.NoKind)
            {
                Thing(m, item.Design);
                return;
            }

            int look = Look(item);
            bool cracked = item.Damage > 0, bare = item.Design >= BareDesign;
            (float w, float h, float d) = PhysicsVolumes.Size(item.Kind, item.Span);
            switch (item.Kind)
            {
                case PhysicsItemKind.Crate:
                    Crate(m, look, cracked, Open(item), bare);
                    break;
                case PhysicsItemKind.Plank:
                    Plank(m, w, h, d, look, cracked);
                    break;
                case PhysicsItemKind.Birdhouse:
                    Birdhouse(m, look, cracked);
                    break;
                case PhysicsItemKind.Keg:
                    Keg(m, look, cracked, bare);
                    break;
                case PhysicsItemKind.Ball:
                    Ball(m, w / 2f, look);
                    break;
                case PhysicsItemKind.Yarn:
                    Yarn(m, w / 2f, look);
                    break;
                case PhysicsItemKind.Boot:
                    Boot(m, look);
                    break;
                case PhysicsItemKind.Slab:
                    Slab(m, w, h, d, look);
                    break;
                case PhysicsItemKind.Post:
                    Post(m, w, h, d, look);
                    break;
                case PhysicsItemKind.Boulder:
                    Rock(m, w, h, d, look == 0 ? 4 : 5);
                    break;
                case PhysicsItemKind.Stone:
                    Rock(m, w, h, d, look);
                    break;
                case PhysicsItemKind.Brick:
                    Brick(m, w, h, d, look, cracked);
                    break;
            }
        }

        /// <summary>A thing that is no item: the acorn, or what tumbles out of a crate or off a keg.</summary>
        private static void Thing(VolumeModelBuilder m, int design)
        {
            switch (design)
            {
                case AppleThing:
                    m.Sheet(CrateSheet);
                    Fruit(m, 0.158f, VolumePaint.Of(VolumeFamily.Fruit, CrateApple), 4);
                    break;
                case EggThing:
                    m.Sheet(CrateSheet);
                    m.Ball(0.1f, 0.118f, 0.1f, VolumePaint.Of(VolumeFamily.Satin, CrateEgg, 0.6f), null, 4);
                    break;
                case CarrotThing:
                    m.Sheet(CrateSheet);
                    Carrot(m, 2);
                    break;
                case StrawThing:
                {
                    // A handful of stalks lying across one another.
                    m.Sheet(CrateSheet);
                    for (int i = 0; i < 7; i++)
                    {
                        float a = 1.1f * (Rand(5, i) - 0.5f), c = MathF.Cos(a) * (0.13f + (0.08f * Rand(9, i))), s = MathF.Sin(a) * 0.17f, y = 0.09f * (Rand(6, i) - 0.5f);
                        var stalk = new VolumePaint(VolumeFamily.Matte, SlingshotPhysicsMatcaps.Tone(C.MedalGold.Mix(C.WoodMid, 0.45f), 0.9f + (0.2f * Rand(7, i))));
                        m.Tube(new[] { -c, -s + y, 0.01f * i, 0.02f, (0.12f * (Rand(8, i) - 0.5f)) + y, 0.01f * i, c, s + y, 0.01f * i }, 0.012f, 0.009f, stalk, -1f, 4, 2, LoftEnd.Flat, LoftEnd.Flat);
                    }

                    break;
                }

                case HoopThing:
                case LowHoopThing:
                {
                    m.Sheet(KegSheet);
                    float r = (0.5f * PhysicsVolumes.Size(PhysicsItemKind.Keg).Width * (design == HoopThing ? 0.995f : 0.88f)) - 0.002f;
                    VolumePaint hoop = VolumePaint.Of(VolumeFamily.Metal, KegHoop, 0.5f);
                    var inside = new VolumePaint(VolumeFamily.Metal, C.TileStoneEdge.Darken(0.35f), default, 0.2f);
                    m.Lathe(new VolumeProfile().Paint(hoop).To(r, -0.036f).To(r, 0.036f).To(r - 0.014f, 0.036f).Paint(inside).To(r - 0.014f, -0.036f).To(r, -0.036f), 26);
                    break;
                }

                default:
                    AcornForm(m);
                    break;
            }
        }

        // ---- Colours ----

        /// <summary>Fresh sawn pine: the wood tokens' honey, a little more orange.</summary>
        private static readonly Rgba Pine = C.WoodMid.Mix(C.ButtonOrange, 0.6f).Mix(C.BadgeHard, 0.07f).Lighten(0.16f);

        /// <summary>Old oak: a keg's staves.</summary>
        private static readonly Rgba Oak = C.WoodGrain.Mix(C.ButtonOrange, 0.5f).Mix(C.BadgeHard, 0.12f);

        /// <summary>The pale inside of wood just broken.</summary>
        private static readonly Rgba Fresh = C.WoodLight.Mix(C.MedalGold, 0.2f).Lighten(0.12f);

        private static readonly Rgba Dark = C.WoodDarkLine.Mix(C.WoodDark, 0.25f);

        private static Rgba Shade(float by) => SlingshotPhysicsMatcaps.Tone(Rgba.White, by);

        // ---- Shapes ----

        private static readonly float[] Daisy = Make(40, a => 0.5f + (0.5f * MathF.Abs(MathF.Cos(4f * a))));
        private static readonly float[] Round = Make(24, _ => 1f);
        private static readonly float[] Star = Make(10, a => 1f, (i, r) => (i & 1) == 0 ? 1f : 0.46f, Pi / 2f);
        private static readonly float[] LeafShape = { -1f, 0f, -0.6f, 0.26f, 0f, 0.4f, 0.6f, 0.26f, 1f, 0f, 0.6f, -0.26f, 0f, -0.4f, -0.6f, -0.26f };
        private static readonly float[] IvyShape = { -1f, 0f, -0.75f, 0.42f, -0.35f, 0.62f, 0.05f, 0.5f, 0.55f, 0.26f, 1f, 0f, 0.55f, -0.26f, 0.05f, -0.5f, -0.35f, -0.62f, -0.75f, -0.42f };
        private static readonly float[] AppleShape = Make(28, a => 0.86f - (0.24f * MathF.Exp(-Sq(MathF.Sin(a) - 1f) * 9f)) - (0.08f * MathF.Exp(-Sq(MathF.Sin(a) + 1f) * 30f)));
        private static readonly float[] CarrotShape = { -1f, 0f, -0.3f, 0.16f, 0.35f, 0.26f, 0.55f, 0.2f, 0.6f, 0f, 0.55f, -0.2f, 0.35f, -0.26f, -0.3f, -0.16f };
        private static readonly float[] EggShape = Make(24, a => 0.78f + (0.1f * -MathF.Sin(a)) + (0.16f * MathF.Abs(MathF.Sin(a))));

        private static float[] Make(int n, Func<float, float> radius, Func<int, float, float>? each = null, float from = 0f)
        {
            var p = new float[n * 2];
            for (int i = 0; i < n; i++)
            {
                float a = from + (i * 2f * Pi / n), r = radius(a);
                r = each != null ? each(i, r) : r;
                (p[i * 2], p[(i * 2) + 1]) = (r * MathF.Cos(a), r * MathF.Sin(a));
            }

            return p;
        }

        /// <summary>A shape twice as wide.</summary>
        private static float[] Wide(float[] shape)
        {
            var wide = (float[])shape.Clone();
            for (int i = 0; i < wide.Length; i += 2)
            {
                wide[i] *= 1.95f;
            }

            return wide;
        }

        private static float Sq(float x) => x * x;

        private static float Smooth(float from, float to, float x) => SheetPainter.Smooth(from, to, x);

        private static float Rand(int seed, int i) => VolumeModelBuilder.Rand(seed, i);

        /// <summary>The middle of a long region, so wide as a surface of so many cells: what is painted in its middle stays in the surface's.</summary>
        private static VolumeRegion Middle(VolumeRegion r, float width)
        {
            int w = Math.Min(r.Width, Math.Max(2, (int)MathF.Round(width * VolumeSheet.TexelsPerCell)));
            return new VolumeRegion(r.X + ((r.Width - w) / 2), r.Y, w, r.Height);
        }

        // ================= A crate =================

        private const int Boards = 4;
        private static readonly SheetLayout CrateL = new SheetLayout(640);
        private static readonly VolumeRegion[] CrateFront = Take(CrateL, Boards, 200, 52), CrateMark = Take(CrateL, 3, 200, 52), CrateSide = Take(CrateL, 3, 170, 52);
        private static readonly VolumeRegion CrateBoard = CrateL.Take(400, 130), CrateEnds = CrateL.Take(90, 60);
        private static readonly VolumeRegion CrateApples = CrateL.Take(180, 170), CrateStraw = CrateL.Take(230, 210), CrateCarrots = CrateL.Take(180, 170);
        private static readonly VolumeRegion CrateApple = CrateL.Take(192, 128), CrateCarrot = CrateL.Take(110, 90), CrateEgg = CrateL.Take(96, 64), CratePanel = CrateL.Take(200, 184), CrateTip = CrateL.Take(40, 80);
        private static readonly VolumeRegion[] CratePale = Take(CrateL, 3, 200, 52), CratePaleSide = Take(CrateL, 2, 170, 52);

        private static VolumeRegion[] Take(SheetLayout layout, int count, int width, int height)
        {
            var all = new VolumeRegion[count];
            for (int i = 0; i < count; i++)
            {
                all[i] = layout.Take(width, height);
            }

            return all;
        }

        private static readonly VolumeSheet CrateSheet = CrateL.Sheet("yard/crate", s =>
        {
            for (int i = 0; i < Boards + 6; i++)
            {
                VolumeRegion r = i < Boards ? CrateFront[i] : i < Boards + 3 ? CrateMark[i - Boards] : CrateSide[i - Boards - 3];
                Wood(s, r, Pine, 41 + (i * 7), i is >= Boards and < Boards + 3 ? 0f : 1.3f, 1.05f, 1.25f);
                float inset = i < Boards + 3 ? 0.05f : 0.06f;
                foreach (float x in new[] { inset, 1f - inset })
                {
                    s.Nail(r, x, 0.27f, 0.014f);
                    s.Nail(r, x, 0.75f, 0.014f);
                }
            }

            // Boards painted white (a crate's colour is laid over them), one with an egg.
            foreach (VolumeRegion r in new[] { CratePale[0], CratePale[1], CratePale[2], CratePaleSide[0], CratePaleSide[1] })
            {
                Painted(s, r, Rgba.White.Mix(C.CreamTop, 0.3f), 70 + r.X + r.Y);
                foreach (float x in new[] { 0.055f, 0.945f })
                {
                    s.Nail(r, x, 0.27f, 0.014f);
                    s.Nail(r, x, 0.75f, 0.014f);
                }
            }

            // What is in it, burnt and painted on its middle board.
            Rgba ink = C.WoodDark.Darken(0.1f);
            s.Stamp(CrateMark[0], AppleShape, 0.5f, 0.54f, 0.092f, 0f, C.BadgeHard.Mix(C.WoodDark, 0.18f));
            s.Stamp(CrateMark[0], LeafShape, 0.535f, 0.17f, 0.045f, 0.6f, C.Foliage);
            foreach (VolumeRegion r in new[] { CrateMark[1], CratePale[2] })
            {
                s.Stamp(r, EggShape, 0.5f, 0.52f, 0.1f, 0f, r.Y == CratePale[2].Y && r.X == CratePale[2].X ? Rgba.White : C.WoodMid.Mix(C.CreamTop, 0.4f).Mix(C.MedalGold, 0.12f));
                s.Stamp(r, EggShape, 0.5f, 0.52f, 0.1f, 0f, ink, 0.011f);
            }

            s.Stamp(CrateMark[2], CarrotShape, 0.49f, 0.56f, 0.15f, 0.12f, C.ButtonOrange.Mix(C.BadgeHard, 0.42f));
            foreach (float a in new[] { 0.7f, 0.15f, -0.4f })
            {
                s.Stamp(CrateMark[2], LeafShape, 0.5f + (0.085f * 1.6f), 0.5f - (0.2f * a), 0.045f, a, C.Foliage);
            }

            foreach (VolumeRegion r in CrateMark)
            {
                // The mark worn with the board.
                s.Each(r, (ref Texel px) => px.Mix(Pine, 0.55f * Smooth(0.25f, 0.6f, Noise.Fbm(px.X * 9f, px.Y * 60f, 3f, 5, 3)) * Smooth(0.2f, 0.12f, MathF.Abs(px.X))));
            }

            Wood(s, CrateBoard, Pine, 21, 1.2f, 1f, 0f);
            s.EndGrain(CrateEnds, Pine, 4);
            s.Apple(CrateApple, C.BadgeHard, C.MedalGold, C.StoneMoss.Lighten(0.2f), 8);
            Heap(s, CrateApples, C.BadgeHard, C.WoodDarkLine, 3);
            Straw(s, CrateStraw, 5);
            Heap(s, CrateCarrots, C.ButtonOrange.Mix(C.BadgeHard, 0.38f), C.Foliage.Darken(0.4f), 9);

            // A carrot's skin: rings round it, a few of them deep.
            Rgba carrot = C.ButtonOrange.Mix(C.BadgeHard, 0.38f);
            s.Each(CrateCarrot, (ref Texel px) =>
            {
                px.Set(carrot);
                px.A = 1f;
                px.Light((0.12f * Noise.Fbm(px.S * 5f, px.T * 26f, 1f, 3, 3)) + (0.05f * Noise.Value(px.S * 3f, px.T * 60f, 2f, 4)));
                px.Light(-0.34f * Smooth(0.5f, 0.75f, Noise.Value(px.S * 6f, px.T * 30f, 7f, 6)));
                px.Mix(C.WoodGrain.Mix(C.Foliage, 0.3f), 0.6f * Smooth(0.9f, 1f, px.T));
            });
            s.Ball(CrateEgg, (ref Texel px) =>
            {
                px.Set(C.WoodMid.Mix(C.CreamTop, 0.42f).Mix(C.MedalGold, 0.12f));
                px.A = 1f;
                px.Light(0.05f * Noise.Fbm(px.Dx * 4f, px.Dy * 4f, px.Dz * 4f, 5, 3));
                Noise.Cells(px.Dx * 8f, px.Dy * 8f, px.Dz * 8f, 6, out float near, out _, out float id);
                px.Mix(C.WoodGrain, id > 0.55f ? 0.5f * Smooth(0.13f, 0.05f, near) : 0f);
            });

            // A side nailed shut: five upright boards.
            for (int i = 0; i < 5; i++)
            {
                Wood(s, CratePanel.Part(i / 5f, 0f, (i + 1) / 5f, 1f), SlingshotPhysicsMatcaps.Tone(Pine, 0.9f + (0.12f * Rand(7, i)), 0.03f), 60 + (i * 5), 1f, 1.1f, 0.6f);
            }

            for (int i = 1; i < 5; i++)
            {
                s.Groove(CratePanel, i / 5f, 0f, i / 5f, 1f, 0.016f, 1.1f);
            }

            s.LeafBlade(CrateTip, C.Foliage.Mix(C.IvyLeaf, 0.3f), 3);
        }, VolumeFamily.Fruit, VolumeFamily.Satin);

        /// <summary>A heap of round things seen through a crate's gaps: each a little ball in the shade, dark between them.</summary>
        private static void Heap(SheetPainter s, VolumeRegion r, Rgba color, Rgba dark, int seed) => s.Each(r, (ref Texel px) =>
        {
            Noise.Cells(px.X * 4.6f, px.Y * 4.6f, 1f, seed, out float near, out float second, out float id);
            px.Set(SlingshotPhysicsMatcaps.Tone(color, 0.62f + (0.16f * id)));
            px.A = 1f;
            px.Light(0.3f * Smooth(0.4f, 0f, near));
            px.Mix(dark, 0.92f * Smooth(0.2f, 0.02f, second - near));
        });

        /// <summary>Straw: stalks lying every way over one another, each lit along its back, dark between them.</summary>
        private static void Straw(SheetPainter s, VolumeRegion r, int seed)
        {
            Rgba straw = C.MedalGold.Mix(C.WoodMid, 0.2f).Lighten(0.1f), deep = C.WoodDarkTop.Mix(C.ButtonOrange, 0.5f), pale = C.CreamTop.Mix(C.MedalGold, 0.45f);
            s.Each(r, (ref Texel px) =>
            {
                px.Set(deep);
                px.A = 1f;
                for (int k = 0; k < 6; k++)
                {
                    // One layer: stalks near one way, bent a little, broken off here and there.
                    float a = (k * 1.05f) + (0.5f * Rand(seed, k)) + (0.35f * Noise.Value(px.X * 2.2f, px.Y * 2.2f, k * 5f, seed)), c = MathF.Cos(a), n = MathF.Sin(a);
                    float u = (px.X * c) + (px.Y * n), v = ((px.Y * c) - (px.X * n)) * 38f, row = MathF.Floor(v), f = v - row;
                    float here = Noise.Value((u * 3.4f) + (row * 7.7f), row * 3.1f, k, seed + 3);
                    if (here < 0.05f)
                    {
                        continue;
                    }

                    float round = MathF.Sin(f * Pi), cover = Smooth(0.05f, 0.35f, round) * Smooth(0.05f, 0.12f, here), tone = Rand(seed + 9, (int)(row * 13f) + k);
                    px.Mix(SlingshotPhysicsMatcaps.Tone(straw, 0.74f + (0.05f * k) + (0.14f * tone)), cover);
                    px.Mix(pale, 0.6f * cover * Smooth(0.7f, 1f, round) * (0.4f + (0.6f * tone)));
                }
            });
        }

        /// <summary>What a look's crate holds: 0 apples (three in eight), 1 eggs in straw (two), 2 carrots, 3 nobody sees (two nailed shut).</summary>
        private static int Holds(int look) => look switch { 0 or 3 or 6 => 0, 1 or 5 => 1, 2 => 2, _ => 3 };

        /// <summary>A crate; one that carries something (not <paramref name="open"/>) has three boards for a lid; <paramref name="bare"/>, as it breaks, nothing in it.</summary>
        private static void Crate(VolumeModelBuilder m, int look, bool cracked, bool open, bool bare)
        {
            const float W = 1.04f, H = 0.96f, D = 1f, T = 0.055f, Post = 0.11f, High = 0.26f, Top = 0.44f, Bottom = -H / 2f;

            int holds = Holds(look);
            m.Sheet(CrateSheet);
            VolumePaint Of(VolumeRegion r, Rgba tone) => VolumePaint.Of(VolumeFamily.Wood, r).With(tone);

            // Each crate its own age: fresh, honey, a little grey; and two of them painted, one mint for its eggs, one blue nailed shut.
            Rgba age = (look % 3) switch { 0 => Rgba.White, 1 => C.WoodMid.Mix(Rgba.White, 0.55f), _ => C.CreamFace.Mix(Rgba.White, 0.3f) };
            bool painted = look is 1 or 7;
            if (painted)
            {
                age = look == 1 ? SlingshotPhysicsMatcaps.Tone(C.StateLink, 1.16f, -0.02f) : C.StateLink2.Mix(C.ButtonBlue, 0.2f).Mix(Rgba.White, 0.1f);
            }

            VolumeRegion Front(int i) => painted ? CratePale[i % 2] : CrateFront[i % Boards];
            VolumeRegion Side(int i) => painted ? CratePaleSide[i % 2] : CrateSide[i % 3];
            int seed = 1 + (look * 40);
            Rgba Tone(float shade) => SlingshotPhysicsMatcaps.Tone(age, shade * (0.95f + (0.05f * Rand(seed, 3))));
            void Board(float x, float y, float z, float w, float h, float d, VolumeRegion region, float shade = 1f, float tilt = 0f, bool bare = false)
            {
                m.Push().At(x, y, z).Turn(0f, 0f, 1f, tilt);
                Rgba tone = bare && painted ? Shade(shade) : Tone(shade);
                m.Slat(w, h, d, 0.013f, Of(region, tone), painted && !bare ? new VolumePaint(VolumeFamily.Wood, tone) : Of(CrateEnds, tone), seed++, z < -0.3f && w > 0.5f ? 0.6f : 1.1f);
                m.Pop();
            }

            // A board across its front or back snapped in two, the halves hanging by their nails, pale inside.
            void Broken(float y, float z, VolumeRegion region)
            {
                Rgba tone = Tone(1f);
                float at = 0.04f + (0.1f * (Rand(seed, 9) - 0.5f)), low = -High / 2f, high = High / 2f, end = (W / 2f) - 0.018f;
                float[] left = { -end, low, at - 0.05f, low, at + 0.05f, low + 0.045f, at - 0.045f, low + 0.09f, at + 0.075f, low + 0.14f, at - 0.02f, low + 0.19f, at + 0.03f, high, -end, high };
                float[] right = { end, high, at + 0.13f, high, at + 0.07f, low + 0.2f, at + 0.15f, low + 0.145f, at + 0.045f, low + 0.095f, at + 0.13f, low + 0.05f, at + 0.03f, low, end, low };
                foreach ((float[] half, float side) in new[] { (left, -1f), (right, 1f) })
                {
                    float pin = side * (end - 0.06f), middle = side * 0.28f;
                    m.Push().At(pin, y, z).Turn(0f, 0f, 1f, side * 0.13f).At(-pin, 0f, 0f);
                    m.Panel(half, T, 0.008f, Of(region.Part(side < 0f ? 0f : 0.42f, 0f, side < 0f ? 0.58f : 1f, 1f), tone), Of(CrateEnds, tone), middle, 0f, edgeAt: (x, h) => MathF.Abs(x - at) < 0.16f && MathF.Abs(h) < (High / 2f) - 0.003f ? new VolumePaint(VolumeFamily.Wood, Fresh) : Of(CrateEnds, tone));
                    m.Pop();
                    seed++;
                }
            }

            if (holds == 3)
            {
                // Nailed shut: boards within, a frame round each side, a brace across the front and the back, three boards on top.
                const float F = 0.15f, In = 0.045f;
                m.Push().At(0f, -0.02f, 0f).Slat(W - (2f * T) + 0.02f, H - 0.09f, D - (2f * T) + 0.02f, 0.01f, Of(CratePanel, painted ? Shade(0.86f) : Tone(0.86f)), Of(CratePanel, painted ? Shade(0.86f) : Tone(0.86f)), seed++, 0.9f);
                m.Pop();
                foreach (float z in new[] { -1f, 1f })
                {
                    float at = z * ((D / 2f) - (In / 2f));
                    Board(0f, Bottom + (F / 2f), at, W, F, In, Front(look));
                    Board(0f, Top - (F / 2f), at, W, F, In, Front(look + 1));
                    float tall = Top - Bottom - (2f * F) - 0.004f, mid = (Top + Bottom) / 2f;
                    foreach (float x in new[] { -1f, 1f })
                    {
                        Board(x * ((W / 2f) - (F / 2f)), mid, at, F, tall, In, painted ? CratePale[0].Part(0.12f, 0f, 0.88f, 1f) : CrateBoard, 0.98f);
                    }

                    // The brace from corner to corner of the frame.
                    float half = (W / 2f) - F - 0.004f, h = tall / 2f, wide = 0.16f;
                    m.Push().At(0f, mid, at);
                    if (cracked)
                    {
                        float[] a = { -half, -h, -half + (wide * 0.7f), -h, -0.09f, -0.12f, -0.12f, -0.05f, -0.02f, -0.06f, -0.07f, 0.02f, -0.17f, 0.0f, -half, -h + wide };
                        m.Panel(a, In, 0.007f, Of(painted ? CratePale[1].Part(0.12f, 0f, 0.5f, 1f) : CrateBoard.Part(0f, 0.1f, 0.5f, 0.9f), Tone(1.02f)), new VolumePaint(VolumeFamily.Wood, Fresh), -half * 0.6f, -h * 0.55f);
                        m.Push().Turn(0f, 0f, 1f, 0.16f);
                        float[] b = { half, h, half - (wide * 0.7f), h, 0.12f, 0.14f, 0.17f, 0.07f, 0.06f, 0.06f, 0.13f, -0.01f, 0.2f, 0.02f, half, h - wide };
                        m.Panel(b, In, 0.007f, Of(painted ? CratePale[1].Part(0.5f, 0f, 0.88f, 1f) : CrateBoard.Part(0.5f, 0.1f, 1f, 0.9f), Tone(1.02f)), new VolumePaint(VolumeFamily.Wood, Fresh), half * 0.6f, h * 0.55f);
                        m.Pop();
                    }
                    else
                    {
                        float[] brace = { -half, -h, -half + (wide * 0.7f), -h, half, h - wide, half, h, half - (wide * 0.7f), h, -half, -h + wide };
                        m.Panel(brace, In, 0.009f, Of(painted ? CratePale[1].Part(0.12f, 0f, 0.88f, 1f) : CrateBoard.Part(0f, 0.1f, 0.8f, 0.9f), Tone(1.02f)), Of(painted ? CratePale[1].Part(0.12f, 0f, 0.88f, 0.4f) : CrateBoard.Part(0f, 0f, 1f, 0.3f), Tone(0.9f)));
                    }

                    m.Pop();
                }

                foreach (float x in new[] { -1f, 1f })
                {
                    float at = x * ((W / 2f) - (In / 2f)), deep = D - (2f * In) - 0.004f;
                    Board(at, Bottom + (F / 2f), 0f, In, F, deep, Side(look), 0.95f);
                    Board(at, Top - (F / 2f), 0f, In, F, deep, Side(look + 1), 0.95f);
                }

                Lid();
                return;
            }

            // Three boards across its top.
            void Lid()
            {
                for (int i = 0; i < 3; i++)
                {
                    Board(0f, (Top + (H / 2f)) / 2f, (i - 1) * (D / 3f), W, (H / 2f) - Top - 0.002f, (D / 3f) - 0.012f, Front(look + i), 1.02f);
                }
            }

            // The corner posts, a little taller than the slats (the next crate stands on them), then the slats with gaps between.
            for (int i = 0; i < 4; i++)
            {
                Board(((i & 1) == 0 ? -1f : 1f) * ((W / 2f) - T - (Post / 2f)), open ? 0f : (Top + Bottom) / 2f, ((i & 2) == 0 ? -1f : 1f) * ((D / 2f) - T - (Post / 2f)), Post, open ? H - 0.002f : Top - Bottom, Post, CrateBoard, 0.94f, 0f, true);
            }

            VolumeRegion within = holds == 0 ? CrateApples : holds == 1 ? CrateStraw : CrateCarrots;
            const float Full = 0.14f;
            m.Push().At(0f, Bottom + 0.022f, 0f).Slat(W - (2f * T) - 0.004f, 0.044f, D - (2f * T) - 0.004f, 0.006f, Of(CratePanel, Shade(0.84f)), Of(CrateBoard, Shade(0.84f)), 40, 0.9f);
            m.Pop();
            float inner = W - (2f * T) - 0.03f, deepIn = D - (2f * T) - 0.03f;
            var stuff = VolumePaint.Of(VolumeFamily.Matte, within);
            if (!bare)
            {
                m.Push().At(0f, (Bottom + 0.046f + Full) / 2f, 0f).Slat(inner, Full - Bottom - 0.046f, deepIn, 0.01f, stuff, stuff, 3, 0.9f);
                m.Pop();
            }

            for (int r = 0; r < 3; r++)
            {
                float y = Bottom + (High / 2f) + (r * ((Top - Bottom - High) / 2f));
                VolumeRegion front = r != 1 ? Front(look + r) : painted ? CratePale[2] : CrateMark[holds], back = Front(look + r + 1);
                float z = (D / 2f) - (T / 2f), x = (W / 2f) - (T / 2f);
                if (cracked && r == 1)
                {
                    Broken(y, -z, front);
                    Broken(y, z, back);
                }
                else
                {
                    Board(0f, y, -z, W, High, T, front, 1f, cracked && r == 2 ? 0.035f : 0f);
                    Board(0f, y, z, W, High, T, back);
                }

                Board(-x, y, 0f, T, High, D - (2f * T) - 0.004f, Side(look + r), 0.95f);
                Board(x, y, 0f, T, High, D - (2f * T) - 0.004f, Side(look + r + 1), 0.95f);
            }

            if (!open)
            {
                Lid();
            }

            if (bare || !open)
            {
                return;
            }

            if (holds == 0)
            {
                float[] at = { -0.27f, 0.28f, -0.24f, 0.0f, 0.285f, -0.27f, 0.27f, 0.28f, -0.23f, -0.15f, 0.285f, 0.1f, 0.16f, 0.29f, 0.12f };
                for (int i = 0; i < at.Length / 3; i++)
                {
                    m.Push().At(at[i * 3], at[(i * 3) + 1], at[(i * 3) + 2]).Turn(0.3f, 0.2f * i, 1f, 0.4f * (i - 2)).Turn(0f, 1f, 0f, (i * 1.7f) + look);
                    Fruit(m, 0.158f, VolumePaint.Of(VolumeFamily.Fruit, CrateApple), i == 0 || (i < 3 && !cracked) ? 4 : 3);
                    m.Pop();
                }
            }
            else if (holds == 1)
            {
                // A bed of straw with three eggs in it, stalks hanging out over its boards.
                m.Push().At(0f, (Full + 0.33f) / 2f, 0f).Box(inner - 0.01f, 0.33f - Full - 0.002f, deepIn - 0.01f, 0.09f, stuff, 0.5f, 0.03f, 5);
                m.Pop();
                float[] at = { -0.15f, -0.17f, 0.4f, 0.1f, -0.2f, -0.5f, 0.0f, 0.06f, 0.2f };
                for (int i = 0; i < 3; i++)
                {
                    m.Push().At(at[i * 3], 0.335f, at[(i * 3) + 1]).Turn(0f, 1f, 0f, i * 1.3f).Turn(0f, 0f, 1f, at[(i * 3) + 2]).Floor(-0.01f);
                    m.Ball(0.1f, 0.118f, 0.1f, VolumePaint.Of(VolumeFamily.Satin, CrateEgg, 0.6f), null, cracked ? 3 : 4);
                    m.NoFloor().Pop();
                }

                var stalk = new VolumePaint(VolumeFamily.Matte, C.MedalGold.Mix(C.WoodMid, 0.5f));
                float[] ends = { -0.33f, -0.36f, -0.42f, 0.07f, 0.24f, -0.36f, 0.33f, 0.08f, 0.39f, -0.2f, 0.42f, 0.06f, -0.38f, 0.1f, -0.42f, 0.08f };
                for (int i = 0; i < (cracked ? 3 : 4); i++)
                {
                    float x0 = ends[i * 4], z0 = ends[(i * 4) + 1], x1 = ends[(i * 4) + 2] * 1.05f, up = ends[(i * 4) + 3];
                    m.Tube(new[] { x0, 0.33f, z0, (x0 + x1) / 2f, 0.4f + (up * 0.6f), z0 - 0.05f, x1, 0.38f + (up * 0.2f), z0 - 0.12f }, 0.011f, 0.009f, stalk, -1f, 4, 2, LoftEnd.Flat, LoftEnd.Flat);
                }
            }
            else
            {
                // Carrots side by side, their greens at one end and the other.
                for (int i = 0; i < 4; i++)
                {
                    // Four of them, their greens fewer once the crate is broken.
                    float side = (i & 1) == 0 ? 1f : -1f, z = -0.3f + (i * 0.2f), y = 0.275f + (0.02f * (i & 1));
                    m.Push().At(0f, y, z).Turn(0f, 1f, 0f, (side < 0f ? Pi : 0f) + (0.09f * (i - 1.5f)));
                    Carrot(m, cracked ? 1 : 2);
                    m.Pop();
                }
            }
        }

        /// <summary>A carrot lying along x, its greens at the right.</summary>
        private static void Carrot(VolumeModelBuilder m, int greens)
        {
            m.Tube(new[] { -0.41f, -0.045f, 0f, -0.1f, -0.01f, 0f, 0.2f, 0f, 0f }, 0.02f, 0.1f, VolumePaint.Of(VolumeFamily.Matte, CrateCarrot), 0.074f, 8, 2, LoftEnd.Round, LoftEnd.Round);
            for (int k = 0; k < greens; k++)
            {
                m.Leaf(0.27f, 0.01f, 0f, 1f, 0.5f - (0.35f * k), 0.35f - (0.7f * k), -0.4f, 1f, 0f, 0.17f, 0.1f, VolumePaint.Of(VolumeFamily.Matte, CrateTip), 0.05f);
            }
        }

        private static void Fruit(VolumeModelBuilder m, float r, VolumePaint skin, int grid)
        {
            m.Ball(r, r, r, skin, (x, y, z) =>
            {
                float flat = MathF.Sqrt((x * x) + (z * z));
                float dimple = y > 0f ? 0.26f * Smooth(0.5f, 0f, flat) : 0.12f * Smooth(0.4f, 0f, flat);
                return 0.98f - dimple - (y < 0f ? 0.05f * -y : 0f);
            }, grid);
            m.Tube(new[] { 0f, r * 0.62f, 0f, r * 0.05f, r * 0.9f, 0f, r * 0.16f, r * 1.12f, 0f }, r * 0.05f, r * 0.08f, new VolumePaint(VolumeFamily.Wood, C.WoodDark), -1f, 5, 1, LoftEnd.None, LoftEnd.Flat);
        }

        // ================= A plank =================

        private const int PlankLooks = 3;
        private static readonly SheetLayout PlankL = new SheetLayout(1024);
        private static readonly VolumeRegion[] PlankTop = Take(PlankL, PlankLooks, 1000, 134), PlankSide = Take(PlankL, PlankLooks, 1000, 42), PlankEnd = Take(PlankL, PlankLooks, 134, 42), PlankTorn = Take(PlankL, PlankLooks, 1000, 134), PlankTornSide = Take(PlankL, PlankLooks, 1000, 42);
        private static readonly VolumeRegion PlankBreak = PlankL.Take(134, 42);

        private static readonly VolumeSheet PlankSheet = PlankL.Sheet("yard/plank", s =>
        {
            for (int k = 0; k < PlankLooks; k++)
            {
                Board(s, PlankTop[k], PlankSide[k], k);
                Board(s, PlankTorn[k], PlankTornSide[k], k);
                s.EndGrain(PlankEnd[k], k == 2 ? C.WoodEdge : Pine, 3 + k);
                Torn(s, PlankTorn[k], 11 + k);
                Torn(s, PlankTornSide[k], 17 + k);
            }

            Wood(s, PlankBreak, SlingshotPhysicsMatcaps.Tone(Fresh, 0.8f, 0.1f), 4, 0f, 1.4f, 0f);

            static void Board(SheetPainter s, VolumeRegion top, VolumeRegion side, int k)
            {
                Rgba wood = k == 0 ? Pine : k == 1 ? C.WoodEdge.Mix(C.ButtonOrange, 0.42f) : C.WoodMid.Mix(C.TileStone, 0.36f);
                Wood(s, top, wood, 5 + (k * 9), 0.75f, 1.15f, 1.3f);
                Wood(s, side, SlingshotPhysicsMatcaps.Tone(wood, 0.93f, 0.04f), 8 + (k * 9), 0.9f, 1.2f, 1.5f);
                if (k == 2)
                {
                    // An old stall's board: most of its paint still on it, rubbed off along the grain and at its edges.
                    Rgba paint = C.StateLink.Mix(C.CreamTop, 0.36f).Mix(C.StateLink2, 0.12f);
                    foreach (VolumeRegion r in new[] { top, side })
                    {
                        float high = r.Height / (float)VolumeSheet.TexelsPerCell;
                        s.Each(r, (ref Texel px) =>
                        {
                            float edge = Math.Min(px.T, 1f - px.T) * high;
                            float left = Noise.Fbm(px.X * 2.4f, px.Y * 26f, 2f, 71, 4) + (0.5f * Noise.Fbm(px.X * 1.2f, px.Y * 2f, 5f, 73, 2)) + 0.13f - (0.8f * Smooth(0.06f, 0f, edge));
                            float cover = Smooth(-0.02f, 0.03f, left);
                            px.Light(-0.22f * Smooth(-0.07f, -0.01f, left) * (1f - cover));
                            px.Mix(SlingshotPhysicsMatcaps.Tone(paint, 0.97f + (0.05f * Noise.Fbm(px.X * 3f, px.Y * 40f, 6f, 75, 3))), 0.94f * cover);
                            px.Light(0.16f * Smooth(0.05f, 0.02f, left) * cover);
                        });
                    }
                }
            }
        });

        /// <summary>A board torn across its middle: each fibre broken at a length of its own, pale where it tore, the dark between.</summary>
        private static void Torn(SheetPainter s, VolumeRegion r, int seed)
        {
            s.Each(r, (ref Texel px) =>
            {
                if (MathF.Abs(px.X) > 0.3f)
                {
                    return;
                }

                float bend = 0.03f * MathF.Sin((px.Y * 9f) + seed);
                float gap = 9f, pale = 0f;
                foreach (float side in new[] { -1f, 1f })
                {
                    float k = (px.Y * 19f) + (side * 0.4f), row = MathF.Floor(k), f = MathF.Abs(k - row - 0.5f) * 2f, end = 0.012f + (0.075f * Rand(seed, (int)(row * 2f) + (side > 0f ? 901 : 400))) * (0.45f + (0.55f * f));
                    float into = end - (side * (px.X - bend));
                    gap = Math.Min(gap, into);
                    float strip = 0.05f + (0.09f * Rand(seed + 1, (int)(row * 2f) + (side > 0f ? 901 : 400)));
                    pale = Math.Max(pale, side * (px.X - bend) > 0f ? Smooth(strip, strip * 0.45f, -into) : 0f);
                }

                px.Mix(Fresh, 0.85f * pale);
                px.Light(0.12f * pale * Noise.Value(px.X * 10f, px.Y * 90f, 1f, seed));
                px.Mix(C.WoodDark.Mix(C.WoodDarkLine, 0.45f), Smooth(-0.003f, 0.004f, gap));
            });
        }

        private static void Plank(VolumeModelBuilder m, float w, float h, float d, int look, bool cracked)
        {
            int k = look % PlankLooks, seed = 3 + look;
            m.Sheet(PlankSheet);
            Rgba tone = Shade(look == 3 ? 0.95f : 1f);
            VolumePaint Wood(VolumeRegion r) => VolumePaint.Of(VolumeFamily.Wood, r).With(tone);
            VolumeRegion Cut(VolumeRegion r, float wide, int at) => VolumeModelBuilder.Cut(r, wide, 9f, seed + at);
            float half = w / 2f;
            if (!cracked)
            {
                m.Box(w, h, d, 0.026f, new VolumeFaces
                {
                    Front = Wood(Cut(PlankSide[k], w, 1)), Back = Wood(Cut(PlankSide[k], w, 2)), Top = Wood(Cut(PlankTop[k], w, 3)), Bottom = Wood(Cut(PlankTop[k], w, 4)), Left = Wood(PlankEnd[k]), Right = Wood(PlankEnd[k]),
                }, Math.Max(0.34f, w / 7f), 0.014f, seed);
            }
            else
            {
                // Torn across: the two halves sag a little where they part.
                VolumeRegion top = Middle(PlankTorn[k], w), side = Middle(PlankTornSide[k], w);
                float tall = h - 0.022f, sag = 0.02f / half;
                foreach (float end in new[] { -1f, 1f })
                {
                    float s0 = end < 0f ? 0f : 0.5f, s1 = end < 0f ? 0.5f : 1f;
                    VolumePaint outer = Wood(PlankEnd[k]), inner = VolumePaint.Of(VolumeFamily.Wood, PlankBreak);
                    m.Push().At(end * half / 2f, 0f, 0f).Turn(0f, 0f, 1f, end * sag);
                    m.Box(half - 0.006f, tall, d, 0.022f, new VolumeFaces
                    {
                        Front = Wood(side.Part(s0, 0f, s1, 1f)), Back = Wood(side.Part(1f - s1, 0f, 1f - s0, 1f)), Top = Wood(top.Part(s0, 0f, s1, 1f)), Bottom = Wood(top.Part(s0, 0f, s1, 1f)), Left = end < 0f ? outer : inner, Right = end < 0f ? inner : outer,
                    }, Math.Max(0.34f, w / 7f), 0.014f, seed);
                    m.Pop();
                }
            }

            // Its nails.
            foreach (float x in new[] { -half + 0.09f, half - 0.09f })
            {
                foreach (float z in new[] { -d * 0.3f, d * 0.3f })
                {
                    m.Push().At(x, (h / 2f) - 0.009f, z);
                    Nail(m, 0.026f);
                    m.Pop();
                }
            }
        }

        /// <summary>A nail's head standing a hair over the wood.</summary>
        private static void Nail(VolumeModelBuilder m, float r) =>
            m.Lathe(new VolumeProfile().Paint(new VolumePaint(VolumeFamily.Matte, C.TileStoneEdge)).To(r, 0f).To(r, 0.01f).Curve(r * 0.7f, 0.018f, 0f, 0.019f, 1), 7);

        // ================= A birdhouse =================

        private static readonly SheetLayout HouseL = new SheetLayout(512);
        private static readonly VolumeRegion HouseShingle = HouseL.Take(200, 160), HouseFront = HouseL.Take(160, 230), HouseBroken = HouseL.Take(160, 230), HouseBoard = HouseL.Take(170, 150), HouseBird = HouseL.Take(120, 80);

        private static readonly VolumeSheet HouseSheet = HouseL.Sheet("yard/birdhouse", s =>
        {
            // Boards painted white (each house's colour is laid over them), the wood showing where they are worn.
            Rgba white = Rgba.White.Mix(C.CreamTop, 0.3f);
            foreach (VolumeRegion r in new[] { HouseFront, HouseBroken })
            {
                Painted(s, r, white, 7);
                foreach (float x in new[] { 0.34f, 0.67f })
                {
                    s.Groove(r, x, 0f, x, 1f, 0.012f);
                }

                foreach (float x in new[] { 0.08f, 0.42f, 0.75f })
                {
                    s.Nail(r, x, 0.94f, 0.014f);
                }
            }

            // Split from its foot up into the hole and from the hole to its eaves.
            s.Crack(HouseBroken, 0.36f, 1f, 0.46f, 0.6f, 5, 0.06f, 2);
            s.Crack(HouseBroken, 0.62f, 0.5f, 0.95f, 0.3f, 8, 0.05f, 1);

            Painted(s, HouseBoard, white, 12);

            // Shingles in courses, each its own tone, their lower edges lit and shading the next (their paint is laid over them).
            s.Each(HouseShingle, (ref Texel px) =>
            {
                const float Course = 5f, Along = 6f;
                float y = px.T * Course, row = MathF.Floor(y), f = y - row, x = (px.S * Along) + (((int)row & 1) * 0.5f), column = MathF.Floor(x), g = x - column;
                float tone = Rand(31, (int)(row * 17f) + (int)column);
                float round = f - (0.82f + (0.16f * MathF.Sqrt(Math.Max(0f, 1f - Sq((2f * g) - 1f)))));
                if (round > 0f)
                {
                    // Past this shingle's round end: the one of the next course under it, in its shade.
                    tone = Rand(31, (int)((row + 1f) * 17f) + (int)MathF.Floor((px.S * Along) + (((int)(row + 1f) & 1) * 0.5f)));
                }

                px.Set(Rgba.White.Darken(0.14f));
                px.A = 1f;
                px.Light(((tone - 0.5f) * 0.32f) + (0.13f * Noise.Fbm(px.X * 40f, px.Y * 7f, 1f, 5, 3)));
                px.Light(round > 0f ? -0.42f : 0.5f * Smooth(-0.1f, -0.01f, round));
                px.Light(-0.38f * Smooth(0.05f, 0.015f, Math.Min(g, 1f - g)) * (round > 0f ? 0f : 1f));
                px.Light(-0.22f * Smooth(0.25f, 0f, f));
            });

            // The bird's head, lying on its back as it is built (its front up, its cap toward +z): a blue cap, a white face, two bright eyes.
            s.Ball(HouseBird, (ref Texel px) =>
            {
                px.Set(C.ButtonBlue.Mix(C.StateLink2, 0.3f));
                px.A = 1f;
                px.Light(0.1f * Noise.Fbm(px.Dx * 12f, px.Dy * 5f, px.Dz * 12f, 4, 2));
                float up = px.Dz, face = px.Dy - 0.3f - (1.25f * Math.Max(0f, up - 0.12f)) + (0.3f * MathF.Abs(px.Dx)) + (0.3f * Math.Max(0f, -up));
                px.Mix(C.CreamTop.Mix(C.MedalGold, 0.16f), Smooth(-0.03f, 0.05f, face));
                float ex = MathF.Abs(px.Dx) - 0.46f, ey = up - 0.14f, eye = px.Dy > 0f ? MathF.Sqrt((ex * ex) + (ey * ey)) : 1f;
                px.Mix(C.InkBrown, Smooth(0.17f, 0.13f, eye));
                px.Mix(Rgba.White, Smooth(0.07f, 0.04f, MathF.Sqrt(Sq(ex + (px.Dx < 0f ? -0.05f : 0.05f)) + Sq(ey - 0.05f))) * (px.Dy > 0f ? 1f : 0f));
            });
        }, VolumeFamily.Satin);

        /// <summary>A sawn board (<see cref="SheetPainter.Wood"/>), as bright as its colour: its rings and pores take a sixth of its light, given back here (the fair's own wood behind it glows).</summary>
        private static void Wood(SheetPainter s, VolumeRegion r, Rgba color, int seed, float knots = 1f, float contrast = 1f, float worn = 1f)
        {
            s.Wood(r, color, seed, knots, contrast * 1.05f, worn);
            s.Each(r, (ref Texel px) =>
            {
                float gain = Math.Min(1.17f, 1f / Math.Max(1e-3f, Math.Max(px.R, Math.Max(px.G, px.B))));
                px.R *= gain;
                px.G *= gain;
                px.B *= gain;
            });
        }

        /// <summary>A board painted over: its grain faint under the paint, the paint rubbed thin at its edges.</summary>
        private static void Painted(SheetPainter s, VolumeRegion r, Rgba paint, int seed)
        {
            Wood(s, r, Pine, seed, 0.8f, 1f, 0f);
            float w = r.Width / (float)VolumeSheet.TexelsPerCell, h = r.Height / (float)VolumeSheet.TexelsPerCell;
            bool upright = h > w;
            s.Each(r, (ref Texel px) =>
            {
                float edge = Math.Min(Math.Min(px.S, 1f - px.S) * w, Math.Min(px.T, 1f - px.T) * h), along = upright ? px.Y : px.X, across = upright ? px.X : px.Y;
                float worn = Noise.Fbm(along * 3f, across * 24f, 2f, seed + 3, 4) - 0.36f + (0.5f * Smooth(0.03f, 0f, edge));
                float grain = 0.05f * Noise.Fbm(along * 3f, across * 60f, 5f, seed + 9, 3);
                px.Mix(SlingshotPhysicsMatcaps.Tone(paint, 1f + grain), 0.97f * Smooth(0.03f, -0.03f, worn));
            });
        }

        private static void Birdhouse(VolumeModelBuilder m, int look, bool cracked)
        {
            // Its box 1 × 1.12 × 0.9: walls 0.78 wide and 0.77 deep up to the eaves, a gable roof over all of it.
            m.Sheet(HouseSheet);
            (float w, float h, float d) = PhysicsVolumes.Size(PhysicsItemKind.Birdhouse);
            float roof = h * PhysicsVolumes.RoofShare, eaves = (h / 2f) - roof, bottom = -h / 2f, wide = w * 0.39f, deep = d * 0.43f;
            const float T = 0.05f, HoleY = -0.1f, Hole = 0.13f;

            // A cream house under a red roof, a mint one under an orange one, a pink one under a blue one.
            Rgba wall = look switch { 1 => SlingshotPhysicsMatcaps.Tone(C.StateLink, 1.18f, 0.02f), 2 => C.LotusTip.Mix(C.LotusFill, 0.3f), _ => C.CreamTop.Mix(C.MedalGold, 0.24f) };
            Rgba tiles = look switch { 1 => C.ButtonOrange.Mix(C.BadgeHard, 0.5f), 2 => C.ButtonBlue.Mix(C.MinigameStoneCool, 0.35f), _ => C.BadgeHard.Mix(C.WoodDark, 0.05f) };
            VolumePaint front = VolumePaint.Of(VolumeFamily.Wood, cracked ? HouseBroken : HouseFront).With(wall), back = VolumePaint.Of(VolumeFamily.Wood, HouseFront).With(wall);
            VolumePaint board = VolumePaint.Of(VolumeFamily.Wood, HouseBoard).With(wall), ends = new VolumePaint(VolumeFamily.Wood, wall.Mix(C.CreamTop, 0.2f));
            float peak = (h / 2f) - 0.12f;
            const float Plinth = 0.1f;

            // Its walls stand on a plinth, which takes the shade of what it stands on (a wall's few corners would draw it all the way up).
            var plinth = new VolumePaint(VolumeFamily.Wood, look == 0 ? C.WoodGrain.Mix(C.ButtonOrange, 0.4f) : C.CreamTop);
            foreach (float z in new[] { -1f, 1f })
            {
                m.Push().At(0f, bottom + (Plinth / 2f), z * (deep - (T / 2f))).Slat((2f * wide) + 0.04f, Plinth, T + 0.02f, 0.01f, plinth, plinth, 5, 0.4f);
                m.Pop();
                m.Push().At(z * (wide - (T / 2f) + 0.01f), bottom + (Plinth / 2f), 0f).Slat(T + 0.02f, Plinth, (2f * deep) - (2f * T) - 0.022f, 0.01f, plinth, plinth, 6, 0.4f);
                m.Pop();
            }

            bottom += Plinth;
            float[] gable = { -wide, bottom, wide, bottom, wide, eaves + 0.02f, 0f, peak, -wide, eaves + 0.02f };
            m.Push().At(0f, 0f, -deep + (T / 2f)).Panel(gable, T, 0.008f, front, ends, 0f, HoleY);
            m.Pop();
            m.Push().At(0f, 0f, deep - (T / 2f)).Panel(gable, T, 0.008f, back, ends, 0f, HoleY);
            m.Pop();
            foreach (float side in new[] { -1f, 1f })
            {
                m.Push().At(side * (wide - (T / 2f)), (bottom + eaves) / 2f, 0f).Slat(T, eaves - bottom, (2f * deep) - (2f * T) - 0.002f, 0.008f, board, ends, side < 0f ? 3 : 4, 0.4f);
                m.Pop();
            }

            m.Push().At(0f, bottom - Plinth + 0.03f, 0f).Slat((2f * wide) - (2f * T) - 0.022f, 0.05f, (2f * deep) - (2f * T) - 0.022f, 0.006f, board, ends, 9, 0.6f);
            m.Pop();

            // The dark of its hole, a ring round it, the perch, and the bird looking out while its house is whole: each before the
            // other from the wall out, so every turn knows which is in front.
            m.Push().At(0f, HoleY, -deep - 0.004f).Turn(1f, 0f, 0f, -Pi / 2f);
            m.Disc(Hole + 0.004f, 0f, new VolumePaint(VolumeFamily.Matte, Dark), segments: 20);
            m.Lathe(new VolumeProfile().Paint(new VolumePaint(VolumeFamily.Wood, C.CreamTop)).To(Hole + 0.034f, 0f).Curve(Hole + 0.034f, 0.034f, Hole + 0.012f, 0.034f, 2).Curve(Hole - 0.004f, 0.034f, Hole - 0.004f, 0.002f, 2), 24);
            if (!cracked)
            {
                m.Push().At(0f, 0.005f, -0.012f).Floor(0f);
                m.Ball(0.1f, 0.088f, 0.1f, VolumePaint.Of(VolumeFamily.Matte, HouseBird), null, 5);
                m.NoFloor().Tube(new[] { 0f, 0.08f, -0.012f, 0f, 0.145f, -0.026f }, 0.026f, 0.004f, new VolumePaint(VolumeFamily.Satin, C.ButtonOrange), -1f, 7, 1, LoftEnd.None, LoftEnd.Flat);
                m.Pop();
            }

            m.Pop();
            m.Tube(new[] { 0f, HoleY - 0.235f, -deep + 0.01f, 0f, HoleY - 0.23f, -deep - 0.13f }, 0.02f, 0.022f, new VolumePaint(VolumeFamily.Wood, C.WoodDark), -1f, 8);

            // The roof: two slabs of shingles meeting at a ridge.
            float run = w / 2f, slope = MathF.Atan2(roof, run), length = MathF.Sqrt((run * run) + (roof * roof));
            VolumePaint shingle = VolumePaint.Of(VolumeFamily.Matte, HouseShingle).With(tiles);
            var under = new VolumePaint(VolumeFamily.Wood, C.WoodDark.Mix(C.WoodMid, 0.4f));
            foreach (float side in new[] { -1f, 1f })
            {
                m.Push().At(side * ((run / 2f) - 0.01f), eaves + (roof / 2f) - 0.03f, 0f).Turn(0f, 1f, 0f, side < 0f ? Pi / 2f : -Pi / 2f).Turn(1f, 0f, 0f, -slope);
                m.Box(d, 0.056f, length - 0.02f, 0.014f, new VolumeFaces { Top = shingle, Bottom = under, Front = under, Back = under, Left = under, Right = under }, 0.4f);
                m.Pop();
            }

            m.Tube(new[] { 0f, (h / 2f) - 0.034f, -(d / 2f) + 0.004f, 0f, (h / 2f) - 0.034f, (d / 2f) - 0.004f }, 0.033f, 0.033f, new VolumePaint(VolumeFamily.Wood, C.WoodDark), -1f, 9, 1, LoftEnd.Flat, LoftEnd.Flat);
        }

        // ================= A keg =================

        private const int Staves = 15;
        private const float KegHigh = 0.96f;

        /// <summary>Its hoops, from its foot up: each one's lower and upper edge.</summary>
        private static readonly (float Low, float High)[] KegHoops = { (-0.455f, -0.385f), (-0.25f, -0.18f), (0.18f, 0.25f), (0.385f, 0.455f) };
        private static readonly SheetLayout KegL = new SheetLayout(512);
        private static readonly VolumeRegion KegSide = KegL.Take(495, 184), KegBroken = KegL.Take(495, 184), KegHead = KegL.Take(130, 130), KegHoop = KegL.Take(300, 16), KegChime = KegL.Take(300, 16), KegInside = KegL.Take(170, 60);

        /// <summary>The staves in the middle of a struck keg's holes, one on each side of it.</summary>
        private static readonly int[] KegHoles = { 7, 3, 11, 0 };

        /// <summary>Where a stave beside (−1, 1) or in the middle of a hole is gone: from and to (cells from the keg's top); one beside it higher and one lower, so the break runs aslant, never like a mouth.</summary>
        private static (float Up, float Down) KegGap(int which, int stave)
        {
            float shift = 0.03f * (Rand(which + 21, stave + 2) - 0.5f);
            return stave == 0 ? (0.27f + shift, 0.57f + shift) : stave == (which % 2 == 0 ? 1 : -1) ? (0.47f + shift, 0.665f + shift) : (0.2f + shift, 0.35f + shift);
        }

        /// <summary>What was in a keg.</summary>
        private static readonly Rgba Juice = C.BadgeHard.Mix(C.LotusLine, 0.55f);

        private static readonly VolumeSheet KegSheet = KegL.Sheet("yard/keg", s =>
        {
            foreach (VolumeRegion r in new[] { KegSide, KegBroken })
            {
                for (int i = 0; i < Staves; i++)
                {
                    Wood(s, r.Part(i / (float)Staves, 0f, (i + 1f) / Staves, 1f), SlingshotPhysicsMatcaps.Tone(Oak, 0.9f + (0.2f * Rand(3, i)), 0.05f * (Rand(4, i) - 0.5f)), 30 + (i * 3), i % 4 == 1 ? 0.7f : 0f, 1.1f, 0.5f);
                }

                for (int i = 0; i <= Staves; i++)
                {
                    s.Groove(r, i / (float)Staves, 0f, i / (float)Staves, 1f, 0.011f, 1f);
                }

                s.Shade(r, 0, 0.12f, 0.16f);
                s.Shade(r, 2, 0.12f, 0.2f);
            }

            // The hoops' shade on the staves, so a hoop's edge never stands bright against the wood.
            foreach (VolumeRegion r in new[] { KegSide, KegBroken })
            {
                s.Each(r, (ref Texel px) =>
                {
                    float y = 0.5f - px.T, near = 9f;
                    for (int i = 0; i < KegHoops.Length; i++)
                    {
                        // The third has sprung off a struck one: its pale mark is left.
                        bool gone = r.Y == KegBroken.Y && i == 2;
                        float low = KegHoops[i].Low / KegHigh, high = KegHoops[i].High / KegHigh;
                        near = gone ? near : Math.Min(near, (Math.Max(low - y, y - high)) * KegHigh);
                        px.Light(gone ? 0.16f * Smooth(0.004f, -0.006f, Math.Max(low - y, y - high) * KegHigh) : 0f);
                    }

                    px.Light(-0.42f * Smooth(0.042f, 0.004f, near));
                });
            }

            // Stove in on each side of it: three staves snapped, each at heights of its own, their torn ends long, pale and splintered;
            // in the gaps the far staves in the shade; what was in it runs out over the hoop.
            Rgba juice = Juice, inner = C.WoodDark.Mix(C.WoodDarkTop, 0.55f);
            s.Each(KegBroken, (ref Texel px) =>
            {
                float at = px.S * Staves, near = 99f;
                int which = 0;
                foreach (int place in KegHoles)
                {
                    float off = at - place - 0.5f;
                    off = off > Staves / 2f ? off - Staves : off;
                    if (MathF.Abs(off) < MathF.Abs(near))
                    {
                        (near, which) = (off, place);
                    }
                }

                // Across it in staves, down it in cells.
                const float Wide = 2.58f / Staves;
                float x = near, y = px.T * KegHigh;
                int stave = (int)MathF.Round(x);
                float middle = 0.12f + (0.1f * MathF.Sin(which)), run = 0.034f - (MathF.Abs(x - middle + (0.05f * MathF.Sin(y * 16f))) * Wide), second = 0.02f - (MathF.Abs(x + 0.62f) * Wide);
                run = Math.Max(run, y < 0.86f ? second : -1f);
                float wet = Smooth(-0.003f, 0.003f, run) * Smooth(0.6f, 0.64f, y);
                px.Mix(juice, 0.95f * wet);
                px.Light(0.5f * wet * Smooth(0.012f, 0.004f, MathF.Abs(run - 0.022f)));
                if (stave is < -1 or > 1)
                {
                    return;
                }

                // Where this stave is gone: from its upper torn end to its lower one, in teeth along the grain.
                (float up, float down) = KegGap(which, stave);
                float across = x - stave, k = (across + 0.5f) * 3.4f, f = k - MathF.Floor(k), tooth = 1f - MathF.Abs((2f * f) - 1f);
                float upper = up + (0.075f * tooth * (0.4f + (0.6f * Rand(which + 3, (stave * 7) + (int)k)))), lower = down - (0.075f * tooth * (0.4f + (0.6f * Rand(which + 13, (stave * 7) + (int)k))));
                float hole = Math.Min(Math.Min(y - upper, lower - y), (0.5f - MathF.Abs(across)) * Wide);

                // Torn wood is pale a good way up the grain.
                float torn = Math.Max(Smooth(0.075f, 0.01f, upper - y) * (y < upper ? 1f : 0f), Smooth(0.075f, 0.01f, y - lower) * (y > lower ? 1f : 0f)) * Smooth(0.5f, 0.44f, MathF.Abs(across));
                px.Mix(Fresh, 0.95f * torn);
                px.Light(torn * ((0.16f * Noise.Value(x * 14f, y * 7f, 2f, 8)) - (0.1f * tooth)));
                if (hole <= 0f)
                {
                    return;
                }

                var deep = new Texel();
                float far = MathF.Abs(((x * 1.3f) + 7.3f) - MathF.Round((x * 1.3f) + 7.3f)), low = Math.Max(0f, Math.Min(1f, (y - up) / Math.Max(0.05f, down - up)));
                deep.Set(inner);
                deep.Light(-0.52f + (0.4f * low));
                deep.Light(-0.3f * Smooth(0.09f, 0.02f, far));
                float cover = Smooth(0.001f, 0.007f, hole);
                px.R += (deep.R - px.R) * cover;
                px.G += (deep.G - px.G) * cover;
                px.B += (deep.B - px.B) * cover;
            });

            // A stave from within, darker with what stood against it.
            Wood(s, KegInside, SlingshotPhysicsMatcaps.Tone(Oak, 0.86f, 0.04f), 9, 0.4f, 1.1f, 0f);

            // The head: boards across, an acorn burnt into them.
            Wood(s, KegHead, Oak.Lighten(0.12f), 8, 0.5f, 1.1f, 0f);
            foreach (float y in new[] { 0.2f, 0.4f, 0.6f, 0.8f })
            {
                s.Groove(KegHead, 0f, y, 1f, y, 0.012f);
            }

            Rgba burnt = C.WoodDarkLine.Mix(C.WoodDark, 0.35f);
            float[] cap = Make(20, a => MathF.Sin(a) >= -0.05f ? 1f : 0.98f * MathF.Abs(0.12f / Math.Min(-0.12f, MathF.Sin(a))));
            float[] nut = Make(24, a => 0.82f + (0.26f * MathF.Exp(-Sq(MathF.Sin(a) + 1f) * 22f)));
            s.Stamp(KegHead, nut, 0.5f, 0.55f, 0.13f, 0f, burnt.WithAlpha(0.75f), 0.022f);
            s.Stamp(KegHead, cap, 0.5f, 0.5f, 0.15f, 0f, burnt.WithAlpha(0.8f));
            s.Stamp(KegHead, new[] { -0.15f, 0f, 0.15f, 0f, 0.3f, 1f, 0f, 1f }, 0.5f, 0.31f, 0.075f, 0f, burnt.WithAlpha(0.8f));

            // Hammered iron, a rivet where its ends meet.
            s.Tin(KegHoop, C.TileStoneEdge.Mix(C.MinigameStoneCool, 0.4f), 5, 0.5f, 0f);
            s.Each(KegHoop, (ref Texel px) =>
            {
                float edge = Math.Min(px.T, 1f - px.T);
                px.Light((-0.5f * Smooth(0.26f, 0.04f, edge)) + (0.2f * Smooth(0.2f, 0.06f, MathF.Abs(px.T - 0.4f))));
            });
            s.Nail(KegHoop, 0.56f, 0.3f, 0.01f);
            s.Nail(KegHoop, 0.56f, 0.7f, 0.01f);
            for (int i = 0; i < Staves; i++)
            {
                s.EndGrain(KegChime.Part(i / (float)Staves, 0f, (i + 1f) / Staves, 1f), Oak.Lighten(0.08f), 50 + i);
            }
        }, VolumeFamily.Metal);

        private static void Keg(VolumeModelBuilder m, int look, bool cracked, bool bare)
        {
            m.Sheet(KegSheet);
            (float w, float h, _) = PhysicsVolumes.Size(PhysicsItemKind.Keg);
            float half = h / 2f, wide = w / 2f;
            Rgba tone = look == 0 ? Rgba.White : C.WoodMid.Mix(Rgba.White, 0.5f);

            // Its staves' bulge: the collider's own outline, a hair inside; the hoops stand off it.
            const float Off = 0.012f;
            float R(float y)
            {
                float t = MathF.Abs(y / half);
                float share = t < 0.3f ? 1f : t < 0.62f ? 1f - (0.05f * (t - 0.3f) / 0.32f) : 0.95f - (0.1f * (t - 0.62f) / 0.38f);
                return (wide * share) - Off - 0.001f;
            }

            VolumeRegion side = cracked ? KegBroken : KegSide;
            VolumePaint head = VolumePaint.Of(VolumeFamily.Wood, KegHead).With(tone), hoop = VolumePaint.Of(VolumeFamily.Metal, KegHoop, 0.5f), chime = VolumePaint.Of(VolumeFamily.Wood, KegChime).With(tone);
            const float Deep = 0.05f, Wall = 0.045f;
            VolumeProfile p = new VolumeProfile().Paint(head).To(0f, -half + Deep).To(R(half) - Wall, -half + Deep).Paint(chime).To(R(half) - Wall, -half).To(R(half) - 0.004f, -half);

            // From its foot up: staves, a hoop, staves...
            (float Low, float High)[] hoops = KegHoops;
            float from = -half;
            for (int i = 0; i <= hoops.Length; i++)
            {
                if ((cracked && i == 2) || (bare && i < hoops.Length))
                {
                    // This hoop has sprung (all of them as it breaks).
                    continue;
                }

                float to = i < hoops.Length ? hoops[i].Low : half;
                p.Paint(VolumePaint.Of(VolumeFamily.Wood, side.Part(0f, 0.5f - (to / h), 1f, 0.5f - (from / h))).With(tone));
                int steps = to - from > 0.6f ? 9 : to - from > 0.3f ? 4 : to - from > 0.15f ? 1 : 0;
                for (int k = 1; k <= steps; k++)
                {
                    float y = from + ((to - from) * k / (steps + 1f));
                    p.To(R(y), y);
                }

                p.To(R(to), to);
                if (i == hoops.Length)
                {
                    break;
                }

                (float low, float high) = hoops[i];
                p.Paint(hoop).Curve(R(low) + (Off / 2f), low, R(low + 0.01f) + Off, low + 0.01f, 1).To(R(high - 0.01f) + Off, high - 0.01f).Curve(R(high) + (Off / 2f), high, R(high), high, 1);
                from = high;
            }

            p.Paint(chime).To(R(half) - Wall, half).Paint(chime).To(R(half) - Wall, half - Deep).Paint(head).To(0f, half - Deep);
            m.Lathe(p, cracked ? 26 : 30);
            if (!cracked)
            {
                return;
            }

            // The snapped staves' ends sprung out of the holes: one down from above, one up from below, their tips pale and splintered.
            var fresh = new VolumePaint(VolumeFamily.Wood, Fresh);
            foreach (int hole in KegHoles)
            {
                float round = Pi - (2f * Pi * (hole + 0.5f) / Staves), stave = 2f * Pi / Staves, bit = 0.055f;
                for (int k = 0; k < 2; k++)
                {
                    int beside = k == 0 ? 0 : hole % 2 == 0 ? 1 : -1;
                    (float up, float down) = KegGap(hole, beside);
                    float end = k == 0 ? half - up + 0.05f : half - down - 0.05f, way = k == 0 ? -1f : 1f, l = k == 0 ? 0.25f : 0.2f;
                    float[] tip = { -bit, 0f, -bit, way * l * 0.62f, -bit * 0.45f, way * l, -bit * 0.1f, way * l * 0.7f, bit * 0.35f, way * l * 0.92f, bit * 0.62f, way * l * 0.55f, bit, way * l * 0.74f, bit, 0f };
                    if (way < 0f)
                    {
                        Turned(tip);
                    }

                    VolumePaint wood = VolumePaint.Of(VolumeFamily.Wood, KegSide.Part((5.12f + k) / Staves, 0.36f, (5.88f + k) / Staves, 0.6f)).With(tone);
                    m.Push().Turn(0f, 1f, 0f, round - (beside * stave)).At(0f, end, -R(end) - 0.004f).Turn(1f, 0f, 0f, -way * 0.3f).Turn(0f, 0f, 1f, k == 0 ? 0.1f : -0.14f);
                    m.Panel(tip, 0.024f, 0.004f, wood, fresh, 0f, way * l * 0.3f, edgeAt: (x, y) => MathF.Abs(y) < l * 0.35f ? wood : fresh);
                    m.Pop();
                }
            }

            static void Turned(float[] points)
            {
                for (int i = 0, j = (points.Length / 2) - 1; i < j; i++, j--)
                {
                    (points[i * 2], points[j * 2]) = (points[j * 2], points[i * 2]);
                    (points[(i * 2) + 1], points[(j * 2) + 1]) = (points[(j * 2) + 1], points[(i * 2) + 1]);
                }
            }
        }

        // ================= A ball =================

        private const int BallLooks = 3;
        private static readonly SheetLayout BallL = new SheetLayout(512);
        private static readonly VolumeRegion[] BallSkin = { BallL.Ball(0.62f), BallL.Ball(0.62f), BallL.Ball(0.62f) };

        private static readonly VolumeSheet BallSheet = BallL.Sheet("yard/ball", s =>
        {
            for (int k = 0; k < BallLooks; k++)
            {
                int look = k;
                Rgba blue = C.ButtonBlue, red = C.BadgeHard, gold = C.MedalGold, white = C.CreamTop;
                s.Ball(BallSkin[k], (ref Texel px) =>
                {
                    float x = px.Dx, y = px.Dy, z = px.Dz, seam = 1f;
                    px.A = 1f;
                    if (look == 0)
                    {
                        // Two colours with a white belt between gold lines, a star on top and one below.
                        px.Set(y > 0f ? blue : red);
                        float belt = MathF.Abs(y);
                        px.Mix(white, Smooth(0.215f, 0.205f, belt));
                        px.Mix(gold, Smooth(0.265f, 0.255f, belt) * Smooth(0.215f, 0.225f, belt));
                        seam = Math.Min(MathF.Abs(belt - 0.21f), MathF.Abs(belt - 0.26f));
                        float lon = MathF.Atan2(x, -z) / (2f * Pi) * 6f;
                        lon -= MathF.Floor(lon) + 0.5f;
                        px.Mix(red, StarAt(lon * 1.02f, y, 0.15f));
                    }
                    else if (look == 1)
                    {
                        // A beach ball's six gores and its two round ends.
                        float lon = (MathF.Atan2(x, -z) / (2f * Pi) * 6f) + 6.5f;
                        int gore = (int)MathF.Floor(lon) % 6;
                        px.Set(gore switch { 0 => red, 2 => gold, 4 => blue, _ => white });
                        float flat = MathF.Sqrt((x * x) + (z * z)), edge = (0.5f - MathF.Abs(lon - MathF.Floor(lon) - 0.5f)) * flat * 1.05f;
                        px.Mix(white, Smooth(0.27f, 0.255f, flat));
                        seam = Math.Min(flat > 0.27f ? edge : 1f, MathF.Abs(flat - 0.262f));
                    }
                    else
                    {
                        // Green with big white dots.
                        px.Set(C.StateLink.Mix(C.ButtonPrimary, 0.3f));
                        float dot = 9f;
                        for (int i = 0; i < 14; i++)
                        {
                            float dy = 1f - (((2f * i) + 1f) / 14f), a = i * 2.4f, r = MathF.Sqrt(1f - (dy * dy));
                            dot = Math.Min(dot, MathF.Acos(Math.Max(-1f, Math.Min(1f, (x * r * MathF.Cos(a)) + (y * dy) + (z * r * MathF.Sin(a))))));
                        }

                        px.Mix(white, Smooth(0.235f, 0.225f, dot));
                    }

                    // The mould's seams, a sunk line lit under it; rubber's bloom, a few scuffs.
                    px.Light(-0.24f * Smooth(0.012f, 0.003f, seam));
                    px.Light(0.06f * Noise.Fbm(x * 3f, y * 3f, z * 3f, 3, 3));
                    float scuff = Smooth(0.3f, 0.7f, Noise.Fbm(x * 4f, y * 4f, z * 4f, 7, 3)) * Smooth(0.1f, 0.6f, Noise.Value((x * 40f) + (y * 12f), y * 12f, z * 40f, 9));
                    px.Mix(C.WoodLight, 0.4f * scuff);
                });
            }
        }, VolumeFamily.Lacquer);

        /// <summary>How much of a star of so big a radius covers a point (y up).</summary>
        private static float StarAt(float x, float y, float r)
        {
            float a = MathF.Atan2(x, y), d = MathF.Sqrt((x * x) + (y * y)), k = ((a / (2f * Pi)) * 5f) + 5f;
            k = MathF.Abs(k - MathF.Floor(k) - 0.5f) * 2f;
            float edge = r * (0.44f + (0.56f * MathF.Pow(k, 1.35f)));
            return Smooth(0.008f, -0.008f, d - edge);
        }

        private static void Ball(VolumeModelBuilder m, float r, int look)
        {
            m.Sheet(BallSheet);
            m.Turn(0f, 0f, 1f, 0.32f).Turn(1f, 0f, 0f, -0.18f).Ball(r, r, r, VolumePaint.Of(VolumeFamily.Lacquer, BallSkin[look], 0.8f), null, 8);
        }

        // ================= Yarn =================

        private static readonly SheetLayout YarnL = new SheetLayout(512);
        private static readonly VolumeRegion YarnBall = YarnL.Ball(0.72f), YarnCord = YarnL.Take(300, 24);

        // White wool, dyed by its look.
        private static readonly VolumeSheet YarnSheet = YarnL.Sheet("yard/yarn", s =>
        {
            s.Wool(YarnBall, Rgba.White, 12, 13, 9f);
            s.Rope(YarnCord, Rgba.White, 3, 13f);
            s.Ball(YarnBall, (ref Texel px) => px.Light(0.4f));
            s.Each(YarnCord, (ref Texel px) => px.Light(0.5f));
        });

        private static void Yarn(VolumeModelBuilder m, float r, int look)
        {
            m.Sheet(YarnSheet);
            Rgba dye = look switch { 1 => C.BadgeSuperHard.Mix(Rgba.White, 0.34f), 2 => C.StateLink.Mix(C.StateLink2, 0.3f).Lighten(0.08f), 3 => C.ButtonOrange.Lighten(0.1f), _ => C.LotusFill.Lighten(0.06f) };
            const float Cord = 0.02f;
            float core = r - Cord - 0.016f;
            m.Ball(core, core, core, VolumePaint.Of(VolumeFamily.Wool, YarnBall).With(dye), null, 7);
            VolumePaint cord = VolumePaint.Of(VolumeFamily.Wool, YarnCord).With(dye);

            // The last turns of the yarn standing off it: side by side in pairs, one pair over the other, then its end.
            (float X, float Y, float Z, float Off)[] turns = { (0.25f, 1f, 0.3f, -0.05f), (0.25f, 1f, 0.3f, 0.055f), (1f, 0.35f, -0.3f, 0.02f), (1f, 0.35f, -0.3f, 0.125f) };
            for (int i = 0; i < turns.Length; i++)
            {
                // Its outer half alone, turned round its own axis: what of it is seen always lies over the ball.
                (float ax, float ay, float az, float off) = turns[i];
                float l = MathF.Sqrt((ax * ax) + (ay * ay) + (az * az)), over = core + (0.016f * (i / 2)), ring = MathF.Sqrt((over * over) - (off * off));
                var p = new VolumeProfile().Paint(cord);
                const int Bends = 6;
                for (int k = 0; k <= Bends; k++)
                {
                    float a = Pi * 1.16f * ((k / (float)Bends) - 0.5f), c = Cord * MathF.Cos(a) / over, n = Cord * MathF.Sin(a) / over;
                    p.To(ring + (c * ring) - (n * off), off + (c * off) + (n * ring));
                }

                m.Push().Turn(az, 0f, -ax, MathF.Acos(ay / l));
                m.Lathe(p, 30);
                m.Pop();
            }

            m.Tube(new[] { 0.15f, -0.23f, -0.14f, 0.21f, -0.275f, -0.19f, 0.29f, -0.305f, -0.16f, 0.315f, -0.305f, -0.06f, 0.265f, -0.305f, 0.01f }, Cord, Cord * 0.9f, cord, -1f, 6, 3, LoftEnd.None, LoftEnd.Round);
        }

        // ================= A rubber boot =================

        private static readonly SheetLayout BootL = new SheetLayout(512);
        private static readonly VolumeRegion[] BootSkin = Take(BootL, 3, 500, 250);
        private static readonly VolumeRegion BootSole = BootL.Take(400, 20), BootLining = BootL.Take(120, 40), BootTread = BootL.Take(170, 90);

        private static readonly Rgba[] BootColors = { C.MedalGold.Mix(C.ButtonOrange, 0.08f), C.BadgeHard.Mix(C.LotusFill, 0.12f), C.ButtonBlue.Mix(C.StateLink2, 0.25f) };
        private static readonly Rgba[] BootTrims = { C.ButtonOrange.Mix(C.BadgeHard, 0.45f), C.CreamTop, C.MedalGold };

        private static readonly VolumeSheet BootSheet = BootL.Sheet("yard/boot", s =>
        {
            for (int k = 0; k < 3; k++)
            {
                Rgba skin = BootColors[k], trim = BootTrims[k];
                VolumeRegion r = BootSkin[k];
                s.Rubber(r, skin, 3 + k);

                // Its trims: a strip round its foot over the sole, one round its top; the seam down its back and front.
                s.Bands(r, 5, (0.94f, 1f, trim), (0f, 0.085f, trim));
                s.Each(r, (ref Texel px) =>
                {
                    px.Light(-0.3f * Smooth(0.012f, 0.002f, MathF.Abs(px.T - 0.936f)));
                    px.Light(-0.3f * Smooth(0.012f, 0.002f, MathF.Abs(px.T - 0.093f)));

                    // Mud and grass splashed on it from below.
                    float splash = Noise.Fbm(px.Dx * 7f, px.Y * 7f, px.Dz * 7f, 21, 4) - (1.9f * Smooth(0.98f, 0.62f, px.T)) + 0.12f;
                    px.Mix(C.WoodDark.Mix(C.WoodGrain, 0.4f), 0.75f * Smooth(0.0f, 0.12f, splash) * Smooth(0.6f, 0.75f, px.T));
                });
                foreach (float x in new[] { 0.235f, 0.765f })
                {
                    // The picture is drawn together round the shaft: what is round there is twice as wide here.
                    if (k == 1)
                    {
                        for (int i = 0; i < 9; i++)
                        {
                            s.Stamp(r, Wide(Round), x + (0.075f * ((i % 3) - 1)) + (0.0375f * ((i / 3) & 1)), 0.19f + (0.125f * (i / 3)), 0.03f, 0f, C.CreamTop);
                        }

                        continue;
                    }

                    s.Stamp(r, Wide(Daisy), x, 0.3f, 0.12f, 0f, C.CreamTop);
                    s.Stamp(r, Wide(Round), x, 0.3f, 0.042f, 0f, k == 0 ? C.ButtonOrange.Mix(C.BadgeHard, 0.3f) : C.MedalGold);
                }
            }

            Rgba gum = C.WoodDark.Mix(C.MinigameStoneCool, 0.22f);
            s.Rubber(BootSole, gum, 5);
            s.Each(BootSole, (ref Texel px) => px.Light(-0.34f * Smooth(0.2f, 0.7f, MathF.Sin(px.X * 80f)) * Smooth(0.35f, 0.5f, px.T)));
            s.Rubber(BootTread, gum, 7);
            s.Each(BootTread, (ref Texel px) => px.Light(-0.45f * Smooth(0.2f, 0.8f, MathF.Sin((px.X + (0.5f * MathF.Abs(px.Y))) * 70f))));
            s.Cloth(BootLining, C.CreamFace, C.WoodMid, 5, 12f);
        }, VolumeFamily.Satin);

        /// <summary>The boot's level outline at a height: how far back and forward it reaches, its half width, how square it is, and how much it is a foot (1) or a shaft (0).</summary>
        private static readonly (float Y, float Back, float Front, float Half, float Square, float Foot)[] BootRings =
        {
            (-0.405f, -0.382f, 0.392f, 0.186f, 2.5f, 1f),
            (-0.36f, -0.396f, 0.408f, 0.197f, 2.5f, 1f),
            (-0.29f, -0.4f, 0.411f, 0.202f, 2.4f, 1f),
            (-0.22f, -0.395f, 0.385f, 0.2f, 2.35f, 0.95f),
            (-0.165f, -0.39f, 0.325f, 0.196f, 2.3f, 0.8f),
            (-0.115f, -0.386f, 0.235f, 0.192f, 2.25f, 0.6f),
            (-0.065f, -0.384f, 0.148f, 0.189f, 2.2f, 0.35f),
            (-0.01f, -0.385f, 0.078f, 0.188f, 2.1f, 0.15f),
            (0.06f, -0.39f, 0.035f, 0.19f, 2f, 0f),
            (0.18f, -0.396f, 0.018f, 0.2f, 2f, 0f),
            (0.32f, -0.402f, 0.022f, 0.211f, 2f, 0f),
            (0.415f, -0.406f, 0.026f, 0.216f, 2f, 0f),
            (0.44f, -0.418f, 0.038f, 0.228f, 2f, 0f),
            (0.472f, -0.418f, 0.038f, 0.228f, 2f, 0f),
        };

        private static float[] BootRing(float y, float back, float front, float half, float square, float foot, int count)
        {
            var p = new float[count * 3];
            float middle = (back + front) / 2f, reach = (front - back) / 2f, e = 2f / square;
            for (int i = 0; i < count; i++)
            {
                // From its heel round by the back (+z) to the toe and home by the front: the toe in the picture's middle.
                float a = Pi - (i * 2f * Pi / count), c = MathF.Cos(a), n = MathF.Sin(a);
                float x = middle + (reach * MathF.Sign(c) * MathF.Pow(MathF.Abs(c), e)), z = half * MathF.Sign(n) * MathF.Pow(MathF.Abs(n), e);

                // A foot's plan: a narrow waist behind a broad ball.
                float along = (x + 0.4f) / 0.8f, plan = 0.88f + (0.12f * Smooth(0.35f, 0.72f, along)) + (0.02f * Smooth(0.35f, 0.1f, along)) - (0.05f * MathF.Exp(-Sq((along - 0.4f) / 0.16f)));
                (p[i * 3], p[(i * 3) + 1], p[(i * 3) + 2]) = (x, y, z * (1f + ((plan - 1f) * foot)));
            }

            return p;
        }

        private static void Boot(VolumeModelBuilder m, int look)
        {
            // Its box 0.84 × 0.96 × 0.46: the shaft at the left, the toe to the right, one skin from its foot to its top.
            const int Count = 30;
            m.Sheet(BootSheet);
            var rubber = VolumePaint.Of(VolumeFamily.Satin, BootSkin[look]);
            var rings = new List<float[]>();
            foreach ((float y, float back, float front, float half, float square, float foot) in BootRings)
            {
                rings.Add(BootRing(y, back, front, half, square, foot, Count));
            }

            // Over its lip, then down its lining to the dark.
            (_, float b, float f, float wide, _, _) = BootRings[BootRings.Length - 1];
            const float Top = 0.478f, Wall = 0.034f;
            rings.Add(BootRing(Top, b + 0.01f, f - 0.01f, wide - 0.01f, 2f, 0f, Count));
            rings.Add(BootRing(Top, b + Wall - 0.01f, f - Wall + 0.01f, wide - Wall + 0.01f, 2f, 0f, Count));
            rings.Add(BootRing(Top - 0.014f, b + Wall, f - Wall, wide - Wall, 2f, 0f, Count));
            m.Skin(rings, rubber, cut: 8);
            m.Skin(new[] { BootRing(Top - 0.014f, b + Wall, f - Wall, wide - Wall, 2f, 0f, Count), BootRing(0.2f, b + Wall + 0.012f, f - Wall - 0.006f, wide - Wall - 0.006f, 2f, 0f, Count) }, VolumePaint.Of(VolumeFamily.Matte, BootLining), true);
            float cx = (b + f) / 2f;
            var dark = new float[Count * 3];
            for (int i = 0; i < Count; i++)
            {
                (dark[i * 3], dark[(i * 3) + 1], dark[(i * 3) + 2]) = (cx, 0.188f, 0f);
            }

            m.Skin(new[] { BootRing(0.2f, b + Wall + 0.012f, f - Wall - 0.006f, wide - Wall - 0.006f, 2f, 0f, Count), dark }, new VolumePaint(VolumeFamily.Matte, Dark), true);

            // Its sole, standing out a little, with a heel and a tread under it.
            float[] Outline(float grow, float from, float to)
            {
                float[] ring = BootRing(0f, -0.4f - grow, 0.406f + grow, 0.196f + grow, 2.5f, 1f, 24);
                var p = new List<float>();
                for (int i = 0; i < 24; i++)
                {
                    p.Add(Math.Max(from, Math.Min(to, ring[i * 3])));
                    p.Add(ring[(i * 3) + 2]);
                }

                return p.ToArray();
            }

            VolumePaint edge = VolumePaint.Of(VolumeFamily.Matte, BootSole), tread = VolumePaint.Of(VolumeFamily.Matte, BootTread);
            m.Push().At(0f, -0.426f, 0f).Turn(1f, 0f, 0f, Pi / 2f).Panel(Outline(0.012f, -9f, 9f), 0.042f, 0.01f, tread, edge);
            m.Pop();
            m.Push().At(0f, -0.4635f, 0f).Turn(1f, 0f, 0f, Pi / 2f).Panel(Outline(0.002f, -9f, -0.12f), 0.033f, 0.006f, tread, edge, -0.26f, 0f);
            m.Pop();
            m.Push().At(0f, -0.4635f, 0f).Turn(1f, 0f, 0f, Pi / 2f).Panel(Outline(0.002f, 0.0f, 9f), 0.033f, 0.006f, tread, edge, 0.2f, 0f);
            m.Pop();

            // The loop at its back.
            m.Tube(new[] { -0.412f, 0.3f, 0f, -0.448f, 0.36f, 0f, -0.416f, 0.43f, 0f }, 0.012f, 0.012f, new VolumePaint(VolumeFamily.Satin, BootTrims[look]), -1f, 6, 3, flatten: 2.4f);
        }

        // ================= Hewn stone: the slab and the post =================

        private static readonly Rgba Sand = C.StoneTop.Mix(C.MedalGold, 0.24f).Mix(C.LotusTip, 0.1f).Lighten(0.08f);
        private static readonly Rgba Moss = C.LawnLight.Mix(C.StoneMoss, 0.4f);
        private static readonly SheetLayout HewnL = new SheetLayout(1024);
        private static readonly VolumeRegion HewnTop = HewnL.Take(1000, 165), HewnFront = HewnL.Take(1000, 100), HewnPlain = HewnL.Take(1000, 100), HewnFoot = HewnL.Take(500, 165);
        private static readonly VolumeRegion[] HewnEnd = Take(HewnL, 2, 165, 100);
        private static readonly VolumeRegion[] PostSide = Take(HewnL, 2, 100, 200), PostBlock = Take(HewnL, 3, 115, 42);
        private static readonly VolumeRegion PostTop = HewnL.Take(100, 115);

        private static readonly VolumeSheet HewnSheet = HewnL.Sheet("yard/hewn", s =>
        {
            s.Masonry(HewnTop, Sand, 3);
            Mossy(s, HewnTop, 11, 0.13f);
            foreach (VolumeRegion r in new[] { HewnFront, HewnPlain, HewnEnd[0], HewnEnd[1] })
            {
                Hewn(s, r, Sand, 5 + r.Y);
            }

            Carve(s, HewnFront);
            foreach (VolumeRegion r in new[] { HewnFront, HewnPlain, HewnEnd[0], HewnEnd[1] })
            {
                Fringe(s, r, 7 + r.X + r.Y, 0.1f);
            }

            s.Masonry(HewnFoot, SlingshotPhysicsMatcaps.Tone(Sand, 0.9f), 9);
            foreach (VolumeRegion r in PostSide)
            {
                Hewn(s, r, Sand, 8 + r.X);
            }

            // The pillar's flower.
            Flower(s, PostSide[0], 0.5f, 0.42f, 0.13f);
            foreach (VolumeRegion r in PostBlock)
            {
                Hewn(s, r, SlingshotPhysicsMatcaps.Tone(Sand, 1.02f), 3 + r.X);
            }

            Fringe(s, PostBlock[1], 5, 0.09f);

            // Ivy: up a pillar's side, and trailing along a plain slab.
            Ivy(s, PostSide[1], 0.3f, 1f, 0.62f, 0.02f, 0.05f, 3, 2);
            for (int i = 0; i < 5; i++)
            {
                Ivy(s, HewnPlain, 0.02f + (i * 0.2f), 0.2f, 0.17f + (i * 0.2f), 0.42f + (0.2f * Rand(6, i)), 0.05f, 11 + (i * 7), 1 + (i & 1));
            }

            s.Masonry(PostTop, Sand, 6);
            Mossy(s, PostTop, 17, 0.14f);
        });

        /// <summary>A block's face dressed by hand: a smooth margin round it, slanting tool marks within.</summary>
        private static void Hewn(SheetPainter s, VolumeRegion r, Rgba color, int seed)
        {
            s.Masonry(r, color, seed);
            float w = r.Width / (float)VolumeSheet.TexelsPerCell, h = r.Height / (float)VolumeSheet.TexelsPerCell;
            s.Each(r, (ref Texel px) =>
            {
                float edge = Math.Min(Math.Min(px.S, 1f - px.S) * w, Math.Min(px.T, 1f - px.T) * h) + (0.006f * Noise.Value(px.X * 12f, px.Y * 12f, 1f, seed));
                float within = Smooth(0.05f, 0.062f, edge);
                float k = ((px.X * 0.8f) + px.Y + (0.03f * Noise.Fbm(px.X * 5f, px.Y * 5f, 2f, seed, 2))) * 26f, f = k - MathF.Floor(k);
                float mark = Smooth(-0.15f, 0.3f, Noise.Value(px.X * 9f, MathF.Floor(k) * 3.3f, 4f, seed + 3));
                px.Light(within * mark * ((-0.1f * Smooth(0.5f, 0.1f, f)) + (0.09f * Smooth(0.55f, 0.95f, f))));
                px.Light(-0.2f * Smooth(0.045f, 0.054f, edge) * Smooth(0.066f, 0.056f, edge));
                px.Light(-0.09f * Smooth(0.7f, 1f, px.T));

                // Honey in its shade, not mauve.
                px.Light(0.2f);
                px.R = Math.Min(1f, px.R * 1.04f);
                px.G = Math.Min(1f, px.G * 1.018f);
                px.B *= 0.93f;
            });
        }

        /// <summary>
        /// Moss: little round cushions, each lit on its upper left and deeper where it sinks to the next, small leaves on them. Big enough
        /// (about a tenth of a cell) to be cushions at the game's size, where blades would be a flicker.
        /// </summary>
        private static void MossTexel(ref Texel px, float x, float y, float z, int seed)
        {
            const float Cushions = 9f, Leaves = 26f;
            float broad = Noise.Fbm(x * 3f, y * 3f, z * 3f, seed + 9, 2);
            x += 0.035f * Noise.Value(x * 11f, y * 11f, z * 11f, seed + 5);
            y += 0.03f * Noise.Value(x * 11f, y * 11f, z * 11f, seed + 6);
            Noise.Cells(x * Cushions, y * Cushions, z * Cushions, seed, out float near, out _, out float id);
            Noise.Cells((x - 0.02f) * Cushions, (y + 0.03f) * Cushions, (z - 0.01f) * Cushions, seed, out float toward, out _, out _);
            Noise.Cells(x * Leaves, y * Leaves, z * Leaves, seed + 3, out float leaf, out float beside, out float which);
            float lit = toward - near + (0.16f * (which - 0.5f)), leaves = Smooth(0.5f, 0.1f, leaf);
            px.Set(Moss);
            px.A = 1f;
            px.Mix(C.Foliage.Mix(C.StoneMoss, 0.55f), (0.4f * Smooth(0.45f, 1f, id)) + (0.3f * Smooth(0f, 0.5f, -broad)));
            px.Mix(C.IvyLeaf.Mix(C.MedalGold, 0.22f), Math.Min(1f, 0.95f * Smooth(-0.02f, 0.3f, lit) * (0.6f + (0.4f * leaves))));
            px.Mix(C.Foliage, 0.6f * Smooth(0.02f, 0.3f, -lit));
            px.Mix(C.Foliage, 0.4f * Smooth(0.62f, 0.86f, near));
            px.Light(-0.16f * Smooth(0.14f, 0.02f, beside - leaf));
        }

        /// <summary>Moss hanging over a face's upper edge in tongues, its shade under it.</summary>
        private static void Fringe(SheetPainter s, VolumeRegion r, int seed, float reach)
        {
            float high = r.Height / (float)VolumeSheet.TexelsPerCell;
            s.Each(r, (ref Texel px) =>
            {
                float down = px.T * high, tongue = 0.5f + (0.5f * Noise.Fbm(px.X * 2.6f, 1f, seed, seed, 2)), small = MathF.Abs(MathF.Sin((px.X * 22f) + (2f * Noise.Value(px.X * 5f, 2f, 1f, seed))));
                float line = (reach * ((0.3f + (1.1f * tongue)) * (0.55f + (0.45f * small)))) - down;
                px.Light(-0.3f * Smooth(-0.04f, 0f, line));
                float cover = Smooth(-0.003f, 0.004f, line);
                if (cover > 0f)
                {
                    var moss = new Texel();
                    MossTexel(ref moss, px.X, -px.Y, 0f, seed);
                    moss.Light(-0.25f * Smooth(0.022f, 0f, line));
                    px.R += (moss.R - px.R) * cover;
                    px.G += (moss.G - px.G) * cover;
                    px.B += (moss.B - px.B) * cover;
                }
            });
        }

        /// <summary>
        /// Ivy over a face: a stem from one place to another (shares of the region) winding by <paramref name="wind"/> cells, its
        /// leaves by turns on its two sides, a pink flower here and there.
        /// </summary>
        private static void Ivy(SheetPainter s, VolumeRegion r, float s0, float t0, float s1, float t1, float wind, int seed, int flowers)
        {
            float w = r.Width / (float)VolumeSheet.TexelsPerCell, h = r.Height / (float)VolumeSheet.TexelsPerCell, dx = (s1 - s0) * w, dy = (t1 - t0) * h, length = MathF.Sqrt((dx * dx) + (dy * dy));
            int count = Math.Max(3, (int)(length / 0.085f));
            (float X, float Y) At(float k)
            {
                float off = wind * MathF.Sin((k * length * 9f) + seed);
                return (((s0 - 0.5f) * w) + (dx * k) - (dy / length * off), ((t0 - 0.5f) * h) + (dy * k) + (dx / length * off));
            }

            Rgba stem = C.Foliage.Mix(C.WoodDark, 0.45f), leaf = C.Foliage.Mix(C.StoneMoss, 0.5f), light = C.IvyLeaf.Mix(C.StoneMoss, 0.3f);
            s.Each(r, (ref Texel px) =>
            {
                float near = 9f;
                for (int i = 0; i < 24; i++)
                {
                    (float ax, float ay) = At(i / 24f);
                    (float bx, float by) = At((i + 1) / 24f);
                    float ex = bx - ax, ey = by - ay, k = Math.Max(0f, Math.Min(1f, (((px.X - ax) * ex) + ((px.Y - ay) * ey)) / Math.Max(1e-6f, (ex * ex) + (ey * ey))));
                    near = Math.Min(near, MathF.Sqrt(Sq(px.X - ax - (ex * k)) + Sq(px.Y - ay - (ey * k))));
                }

                px.Light(-0.2f * Smooth(0.03f, 0.006f, near));
                px.Mix(stem, Smooth(0.0095f, 0.006f, near));
            });
            float run = MathF.Atan2(-dy, dx);
            for (int i = 0; i < count; i++)
            {
                float k = (i + 0.5f) / count, side = (i & 1) == 0 ? 1f : -1f, size = 0.05f + (0.018f * Rand(seed, i));
                (float x, float y) = At(k);
                float turn = run + (side * (1f + (0.4f * Rand(seed, 40 + i)))), cx = x + (MathF.Cos(turn) * size * 0.95f), cy = y - (MathF.Sin(turn) * size * 0.95f);
                float ls = 0.5f + (cx / w), lt = 0.5f + (cy / h);
                s.Stamp(r, IvyShape, ls + (0.012f / w), lt + (0.016f / h), size, turn, C.WoodDark.WithAlpha(0.35f), soft: 0.012f);
                s.Stamp(r, IvyShape, ls, lt, size, turn, Rand(seed, 80 + i) > 0.45f ? leaf : light);
                s.Stamp(r, new[] { -0.8f, 0.05f, 0.7f, 0.05f, 0.7f, -0.05f, -0.8f, -0.05f }, ls, lt, size, turn, C.IvyLeaf.Lighten(0.3f).WithAlpha(0.8f));
            }

            float[] petals = Make(40, a => 0.62f + (0.38f * MathF.Abs(MathF.Cos(2.5f * a))));
            for (int i = 0; i < flowers; i++)
            {
                (float x, float y) = At((i + 0.5f + (0.3f * (Rand(seed, 120 + i) - 0.5f))) / flowers);
                float ls = 0.5f + (x / w), lt = 0.5f + (y / h), turn = Rand(seed, 130 + i) * 6f;
                s.Stamp(r, petals, ls + (0.008f / w), lt + (0.012f / h), 0.06f, turn, C.WoodDark.WithAlpha(0.35f), soft: 0.012f);
                s.Stamp(r, petals, ls, lt, 0.058f, turn, (i & 1) == 0 ? C.LotusFill.Lighten(0.2f) : C.CreamTop);
                s.Stamp(r, Round, ls, lt, 0.02f, 0f, C.MedalGold);
            }
        }

        /// <summary>Moss in patches over a level face, thicker toward its edges, stone showing between them.</summary>
        private static void Mossy(SheetPainter s, VolumeRegion r, int seed, float bare)
        {
            // The moss painted whole once, then the stone let through it.
            float w = r.Width / (float)VolumeSheet.TexelsPerCell, h = r.Height / (float)VolumeSheet.TexelsPerCell;
            var stone = new Dictionary<(int, int), (float, float, float)>();
            s.Each(r, (ref Texel px) => stone[Place(px)] = (px.R, px.G, px.B));
            s.Each(r, (ref Texel px) => MossTexel(ref px, px.X, -px.Y * 0.6f, 0f, seed));
            s.Each(r, (ref Texel px) =>
            {
                float edge = Math.Min(Math.Min(px.S, 1f - px.S) * w, Math.Min(px.T, 1f - px.T) * h);
                float cover = (0.8f * Noise.Fbm(px.X * 2.2f, px.Y * 2.8f, 3f, seed + 5, 3)) + (0.5f * Noise.Fbm(px.X * 16f, px.Y * 16f, 4f, seed + 6, 3)) + (0.45f * Smooth(0.2f, 0f, edge)) - bare;
                float moss = Smooth(-0.03f, 0.06f, cover);
                (float pr, float pg, float pb) = stone[Place(px)];
                float shade = 1f - (0.3f * Smooth(-0.1f, -0.01f, cover));
                px.R = (px.R * moss) + (pr * (1f - moss) * (1f - ((1f - shade) * 0.8f)));
                px.G = (px.G * moss) + (pg * (1f - moss) * shade);
                px.B = (px.B * moss) + (pb * (1f - moss) * shade);
            });

            static (int, int) Place(in Texel px) => ((int)MathF.Round(px.S * 4000f), (int)MathF.Round(px.T * 4000f));
        }

        /// <summary>A flower cut into the stone.</summary>
        private static void Flower(SheetPainter s, VolumeRegion r, float x, float y, float size)
        {
            Rgba cut = SlingshotPhysicsMatcaps.Tone(Sand, 0.62f, 0.1f, -4f);
            float[] petals = Make(40, a => 0.6f + (0.4f * MathF.Abs(MathF.Cos(2.5f * (a - (Pi / 2f))))));
            float off = 0.007f;
            s.Stamp(r, petals, x + (off * VolumeSheet.TexelsPerCell / r.Width), y + (off * VolumeSheet.TexelsPerCell / r.Height), size, 0f, C.CreamTop.WithAlpha(0.6f), 0.016f);
            s.Stamp(r, petals, x, y, size, 0f, cut, 0.018f);
            s.Stamp(r, Round, x, y, size * 0.26f, 0f, cut, 0.015f);
        }

        /// <summary>The slab's front: a flower in its middle and a leafy stem running out from it on both sides.</summary>
        private static void Carve(SheetPainter s, VolumeRegion r)
        {
            Rgba cut = SlingshotPhysicsMatcaps.Tone(Sand, 0.62f, 0.1f, -4f), lit = C.CreamTop.WithAlpha(0.6f);
            float w = r.Width / (float)VolumeSheet.TexelsPerCell;
            s.Each(r, (ref Texel px) =>
            {
                // The stem the leaves grow on.
                float far = MathF.Abs(px.X);
                if (far < 0.115f || far > 0.52f)
                {
                    return;
                }

                float at = 0.035f + (0.03f * MathF.Sin((far - 0.115f) * 21f)), off = MathF.Abs(px.Y - at);
                px.Mix(lit, 0.6f * Smooth(0.007f, 0.003f, MathF.Abs(px.Y - at - 0.01f)));
                px.Mix(cut, Smooth(0.0085f, 0.005f, off));
            });
            Flower(s, r, 0.5f, 0.56f, 0.105f);
            foreach (float side in new[] { -1f, 1f })
            {
                for (int i = 0; i < 3; i++)
                {
                    float x = 0.5f + (side * (0.2f + (0.12f * i)) / w), y = 0.56f + ((i & 1) == 0 ? -0.13f : 0.2f), turn = side * ((i & 1) == 0 ? 0.55f : -0.55f);
                    s.Stamp(r, LeafShape, x + 0.0012f, y + 0.012f, 0.055f, turn, lit, 0.013f);
                    s.Stamp(r, LeafShape, x, y, 0.055f, turn, cut, 0.015f);
                }
            }
        }

        private static void Slab(VolumeModelBuilder m, float w, float h, float d, int look)
        {
            m.Sheet(HewnSheet);
            int seed = 5 + look + (int)(w * 10f);
            VolumePaint P(VolumeRegion r, VolumeFamily f = VolumeFamily.Stone) => VolumePaint.Of(f, r);
            m.Box(w, h, d, 0.05f, new VolumeFaces
            {
                Front = P(look == 0 ? Middle(HewnFront, w) : VolumeModelBuilder.Cut(HewnPlain, w, 9f, seed)), Back = P(VolumeModelBuilder.Cut(HewnPlain, w, 9f, seed + 1)),
                Top = P(VolumeModelBuilder.Cut(HewnTop, w, 9f, seed + 2), VolumeFamily.Moss), Bottom = P(HewnFoot), Left = P(HewnEnd[0]), Right = P(HewnEnd[1]),
            }, Math.Max(0.2f, w / 11f), 0.042f, seed, 0.22f);
        }

        private static void Post(VolumeModelBuilder m, float w, float h, float d, int look)
        {
            // A pillar: its foot, its shaft with a flower cut in it, its head with moss on it.
            m.Sheet(HewnSheet);
            VolumePaint P(VolumeRegion r, VolumeFamily f = VolumeFamily.Stone) => VolumePaint.Of(f, r);
            const float Foot = 0.24f, Head = 0.2f, In = 0.035f;
            int seed = 3 + look;
            VolumePaint low = P(PostBlock[0]), high = P(PostBlock[1]), shaft = P(PostSide[look == 0 ? 0 : 1]), side = P(PostSide[1]), flat = new VolumePaint(VolumeFamily.Stone, Sand);
            m.Push().At(0f, (-h / 2f) + (Foot / 2f), 0f).Box(w, Foot, d, 0.035f, VolumeFaces.Of(low, flat, P(VolumeModelBuilder.Cut(HewnFoot, w, d, seed))), 0.4f, 0.02f, seed);
            m.Pop();
            m.Push().At(0f, (Foot - Head) / 2f, 0f).Box(w - (2f * In), h - Foot - Head, d - (2f * In), 0.03f, new VolumeFaces { Front = shaft, Back = shaft, Left = side, Right = side, Top = flat, Bottom = flat }, 0.24f, 0.018f, seed + 1);
            m.Pop();
            m.Push().At(0f, (h / 2f) - (Head / 2f), 0f).Box(w, Head, d, 0.035f, VolumeFaces.Of(high, P(PostTop, VolumeFamily.Moss), flat), 0.26f, 0.022f, seed + 2);
            m.Pop();
        }

        // ================= Stones =================

        /// <summary>A stone's own shape: the planes it was broken and worn along, how sharp its edges are, its colour and what grows on it.</summary>
        private sealed class RockShape
        {
            private readonly (float X, float Y, float Z, float D)[] _planes;
            private readonly float _sharp;

            public RockShape(int seed, int planes, float sharp, float near, float far)
            {
                Seed = seed;
                _sharp = sharp;
                _planes = new (float, float, float, float)[planes + 2];

                // Its flat top and foot (the collider's), then planes every way: a few broad ones near in, small ones far out between them.
                _planes[0] = (0f, 1f, 0f, PhysicsVolumes.StoneCut);
                _planes[1] = (0f, -1f, 0f, PhysicsVolumes.StoneCut);
                for (int i = 0; i < planes; i++)
                {
                    float y = (1f - (((2f * i) + 1f) / planes)) * 0.75f, a = (i * 2.39996f) + seed + (1.5f * Rand(seed, i)), r = MathF.Sqrt(1f - (y * y));
                    y += 0.5f * (Rand(seed, 40 + i) - 0.5f);
                    float x = r * MathF.Cos(a), z = r * MathF.Sin(a), l = MathF.Sqrt((x * x) + (y * y) + (z * z));
                    _planes[i + 2] = (x / l, y / l, z / l, near + ((far - near) * Sq(Rand(seed, 80 + i))));
                }
            }

            public int Seed { get; }

            /// <summary>How far the stone reaches along a direction (a share of its whole ellipsoid's), and which plane it lies on, how near the next.</summary>
            public float At(float x, float y, float z, out int plane, out float edge)
            {
                float sum = 1f, first = 0f, second = 0f;
                plane = 0;
                for (int i = 0; i < _planes.Length; i++)
                {
                    (float px, float py, float pz, float d) = _planes[i];
                    float k = ((x * px) + (y * py) + (z * pz)) / d;
                    if (k <= 0f)
                    {
                        continue;
                    }

                    sum += MathF.Pow(k, _sharp);
                    if (k > first)
                    {
                        (second, first, plane) = (first, k, i);
                    }
                    else if (k > second)
                    {
                        second = k;
                    }
                }

                edge = first - Math.Max(second, 0f);
                return MathF.Pow(sum, -1f / _sharp);
            }

            public float Reach(float x, float y, float z) => At(x, y, z, out _, out _) * (1f - (0.014f * (1f + Noise.Fbm(x * 4.5f, y * 4.5f, z * 4.5f, Seed, 2))));
        }

        // Four stones (from a river's round one to a split one) and the boulder's two.
        private static readonly RockShape[] Rocks =
        {
            new RockShape(3, 12, 34f, 0.8f, 1.02f), new RockShape(8, 10, 34f, 0.8f, 1.02f), new RockShape(14, 9, 12f, 0.88f, 1.02f), new RockShape(23, 11, 34f, 0.79f, 1.02f),
            new RockShape(31, 13, 38f, 0.8f, 1.02f), new RockShape(47, 14, 38f, 0.8f, 1.02f),
        };

        private static readonly SheetLayout RockL = new SheetLayout(1024);
        private static readonly VolumeRegion[] RockSkin = { RockL.Ball(0.72f), RockL.Ball(0.72f), RockL.Ball(0.72f), RockL.Ball(0.72f), RockL.Ball(1f), RockL.Ball(1f) };

        private static readonly VolumeSheet RockSheet = RockL.Sheet("yard/rock", s =>
        {
            // The fair's own pebbles: warm pinkish greys and lavender ones, light.
            Rgba stone = C.MedalSilver.Mix(C.CreamLip, 0.3f), warm = C.CreamFace.Mix(C.MedalSilver, 0.4f).Mix(C.LotusTip, 0.3f), blue = C.MedalSilver.Mix(C.BadgeSuperHard, 0.09f).Mix(C.StateLink2, 0.14f);
            Rgba[] colors = { stone, warm, blue, C.CreamLip.Mix(C.MedalSilver, 0.3f).Lighten(0.12f), stone.Mix(blue, 0.4f), warm };
            float[] moss = { 2f, 0.62f, 2f, 0.86f, 0.42f, 0.5f };
            Rgba lichen = C.MedalGold.Mix(C.CreamTop, 0.42f), pale = C.CreamTop.Mix(C.StoneMoss, 0.22f);
            for (int k = 0; k < Rocks.Length; k++)
            {
                RockShape shape = Rocks[k];
                int which = k;
                float size = k < 4 ? 1f : 1.35f;
                s.Stone(RockSkin[k], colors[k], 5 + (k * 3), k == 2 ? 1.3f : 0.7f);
                s.Ball(RockSkin[k], (ref Texel px) =>
                {
                    shape.At(px.Dx, px.Dy, px.Dz, out int plane, out float edge);
                    float rough = 0.012f * Noise.Fbm(px.Dx * 14f, px.Dy * 14f, px.Dz * 14f, 9, 3);

                    // Each face its own tone, its edges worn pale here and there (all round, they would be a football's seams).
                    px.Light(0.24f * (Rand(shape.Seed, 200 + plane) - 0.5f));
                    float sharp = which == 2 ? 0.3f : 1f, wear = Smooth(0.02f, 0.4f, Noise.Fbm(px.Dx * 5f, px.Dy * 5f, px.Dz * 5f, shape.Seed + 21, 3));
                    px.Light(sharp * 0.16f * wear * Smooth(0.075f, 0.01f, edge + rough));

                    // Broken away along its layers: short steps, each lit on its upper lip.
                    float layer = (px.Dy * 7.5f * size) + (1.5f * px.Dx) + (0.9f * Noise.Fbm(px.Dx * 2f, px.Dy * 2f, px.Dz * 2f, shape.Seed + 31, 3)), step = layer - MathF.Floor(layer);
                    float there = sharp * Smooth(0.02f, 0.35f, Noise.Fbm(px.Dx * 3.2f, px.Dy * 5f, px.Dz * 3.2f, shape.Seed + 33, 3));
                    px.Light(there * ((-0.13f * Smooth(0.34f, 0.02f, step)) + (0.12f * Smooth(0.7f, 0.98f, step))));

                    // Cracks and layers.
                    float v = MathF.Abs(Noise.Fbm((px.Dx * 1.1f * size) + 3f, (px.Dy * 2.4f * size) + (0.6f * px.Dx), px.Dz * 1.1f * size, shape.Seed + 5, 3));
                    px.Light(-0.34f * sharp * Smooth(0.026f, 0.006f, v) * Smooth(0.12f, 0.36f, Noise.Fbm(px.Dx * 2f, px.Dy * 2f, px.Dz * 2f, shape.Seed + 6, 2)));

                    // Lichen: round crusts, gold ones and pale green ones, each with a lighter rim.
                    Noise.Cells(px.Dx * 2.6f * size, px.Dy * 2.6f * size, px.Dz * 2.6f * size, shape.Seed + 9, out float near, out _, out float id);
                    if (id > 0.6f)
                    {
                        float r = MathF.Sqrt(near) + (0.07f * Noise.Fbm(px.Dx * 13f, px.Dy * 13f, px.Dz * 13f, 5, 3)), big = 0.12f + (0.5f * (id - 0.6f));
                        float cover = Smooth(big, big - 0.03f, r) * Smooth(-0.35f, 0.1f, Noise.Fbm(px.Dx * 22f, px.Dy * 22f, px.Dz * 22f, 8, 2));
                        px.Mix(id > 0.8f ? lichen : pale, 0.72f * cover);
                        px.Light(0.2f * cover * Smooth(big - 0.07f, big - 0.02f, r));
                    }
                });
                if (moss[k] < 1f)
                {
                    Cushion(s, RockSkin[k], shape, moss[k], 60 + k);
                }
            }
        });

        /// <summary>Moss on a stone: over its top from a wavy height, reaching down along its edges.</summary>
        private static void Cushion(SheetPainter s, VolumeRegion r, RockShape shape, float from, int seed)
        {
            var stone = new List<(float, float, float)>();
            s.Ball(r, (ref Texel px) => stone.Add((px.R, px.G, px.B)));
            s.Ball(r, (ref Texel px) => MossTexel(ref px, px.Dx * 0.5f, px.Dy * 0.5f, px.Dz * 0.5f, seed));
            int at = 0;
            s.Ball(r, (ref Texel px) =>
            {
                shape.At(px.Dx, px.Dy, px.Dz, out _, out float edge);
                float line = px.Dy - from + (0.42f * Noise.Fbm(px.Dx * 2.4f, px.Dy * 2.4f, px.Dz * 2.4f, seed + 3, 3)) + (0.12f * Noise.Fbm(px.Dx * 11f, px.Dy * 11f, px.Dz * 11f, seed + 4, 2)) + (0.12f * Smooth(0.09f, 0f, edge)) + (0.12f * px.Dx);
                float cover = Smooth(0f, 0.035f, line), shade = 1f - (0.34f * Smooth(-0.13f, 0f, line));
                (float pr, float pg, float pb) = stone[at++];
                float rim = 0.78f + (0.22f * Smooth(0f, 0.12f, line));
                px.R = (px.R * cover * rim) + (pr * (1f - cover) * (1f - ((1f - shade) * 0.8f)));
                px.G = (px.G * cover * rim) + (pg * (1f - cover) * shade);
                px.B = (px.B * cover * rim) + (pb * (1f - cover) * shade);
            });
        }

        private static void Rock(VolumeModelBuilder m, float w, float h, float d, int which)
        {
            m.Sheet(RockSheet);
            RockShape shape = Rocks[which];
            m.Ball(w / 2f, h / 2f / PhysicsVolumes.StoneCut, d / 2f, VolumePaint.Of(VolumeFamily.Grey, RockSkin[which]), shape.Reach, which < 4 ? (w < 0.5f ? 7 : 9) : 12);
        }

        // ================= A brick =================

        private static readonly Rgba BrickRed = C.BadgeHard.Mix(C.WoodDark, 0.12f).Mix(C.ButtonOrange, 0.34f).Lighten(0.08f);
        private static readonly SheetLayout BrickL = new SheetLayout(512);
        private static readonly VolumeRegion[] BrickLong = Take(BrickL, 3, 176, 64), BrickEnd = Take(BrickL, 2, 88, 64);
        private static readonly VolumeRegion BrickTop = BrickL.Take(176, 88), BrickStamp = BrickL.Take(176, 88), BrickCore = BrickL.Take(88, 64), BrickTorn = BrickL.Take(176, 64), BrickTornTop = BrickL.Take(176, 88);

        private static readonly VolumeSheet BrickSheet = BrickL.Sheet("yard/brick", s =>
        {
            Rgba red = BrickRed;
            for (int i = 0; i < 3; i++)
            {
                s.Brick(BrickLong[i], red, 3 + (i * 4));
            }

            s.Brick(BrickEnd[0], red, 11);
            s.Brick(BrickEnd[1], red, 17);
            s.Brick(BrickTop, red, 7, 1.3f);
            s.Brick(BrickStamp, red, 9, 0.8f);

            s.Brick(BrickTorn, red, 3);
            s.Brick(BrickTornTop, red, 7, 1.3f);
            Split(s, BrickTorn, red, 5);
            Split(s, BrickTornTop, red, 9);

            // Three holes right through it.
            for (int i = -1; i <= 1; i++)
            {
                s.Stamp(BrickStamp, Round, 0.5f + (0.27f * i) + 0.006f, 0.53f, 0.088f, 0f, C.CreamTop.WithAlpha(0.4f));
                s.Stamp(BrickStamp, Round, 0.5f + (0.27f * i), 0.5f, 0.086f, 0f, Dark);
            }

            s.Brick(BrickCore, SlingshotPhysicsMatcaps.Tone(red, 1.02f, 0f, 2f), 21, 0f);
        });

        /// <summary>A brick broken across its middle: a jagged dark gap, its lips chipped to the pale red inside, a hair of a crack running off.</summary>
        private static void Split(SheetPainter s, VolumeRegion r, Rgba red, int seed)
        {
            Rgba inside = SlingshotPhysicsMatcaps.Tone(red, 1.3f, -0.16f, 8f);
            s.Crack(r, 0.52f, 0.45f, 0.86f, 0.1f + (0.07f * (seed % 3)), seed + 3, 0.02f, 1);
            s.Each(r, (ref Texel px) =>
            {
                float zig = (px.Y * 9f) + (seed * 0.37f), k = MathF.Floor(zig), a = Rand(seed, (int)k + 50) - 0.5f, b = Rand(seed, (int)k + 51) - 0.5f;
                float bend = 0.13f * (a + ((b - a) * (zig - k))), off = MathF.Abs(px.X - bend) + (0.008f * Noise.Fbm(px.X * 30f, px.Y * 30f, 1f, seed, 2));
                float lip = 0.05f + (0.05f * Noise.Fbm(px.X * 9f, px.Y * 9f, 2f, seed + 1, 2));
                px.Mix(inside, 0.8f * Smooth(lip, lip * 0.75f, off));
                px.Light(0.14f * Smooth(lip, lip * 0.9f, off) * Smooth(lip * 0.7f, lip * 0.85f, off));
                px.Mix(Dark.Darken(0.2f), Smooth(0.027f, 0.019f, off));
            });
        }

        private static void Brick(VolumeModelBuilder m, float w, float h, float d, int look, bool cracked)
        {
            m.Sheet(BrickSheet);

            // Each from another corner of the kiln.
            Rgba fired = look switch { 0 => Rgba.White, 1 => Shade(0.8f), 2 => C.CreamFace.Mix(Rgba.White, 0.3f), 3 => C.WoodMid.Mix(Rgba.White, 0.2f).Darken(0.06f), _ => C.LotusTip.Mix(C.MedalSilver, 0.6f) };
            VolumePaint P(VolumeRegion r) => VolumePaint.Of(VolumeFamily.Clay, r).With(fired);
            VolumePaint front = P(BrickLong[look % 3]), back = P(BrickLong[(look + 1) % 3]), top = P((look & 1) == 0 ? BrickStamp : BrickTop), foot = P(BrickTop);
            if (!cracked)
            {
                m.Box(w, h, d, 0.026f, new VolumeFaces { Front = front, Back = back, Left = P(BrickEnd[look & 1]), Right = P(BrickEnd[1 - (look & 1)]), Top = top, Bottom = foot }, 0.24f, 0.016f, 3 + look);
                return;
            }

            // Broken in two, the halves slipped a little from each other.
            foreach (float side in new[] { -1f, 1f })
            {
                float s0 = side < 0f ? 0f : 0.5f, s1 = s0 + 0.5f;
                VolumePaint end = P(BrickEnd[look & 1]), inner = P(BrickCore), torn = P(BrickTornTop.Part(s0, 0f, s1, 1f));
                m.Push().At(side * w / 4f, side < 0f ? 0f : -0.002f, side * 0.004f).Turn(0f, 0f, 1f, side * 0.022f).Turn(0f, 1f, 0f, side * 0.025f);
                m.Box((w / 2f) - 0.012f, h - 0.014f, d - 0.02f, 0.024f, new VolumeFaces { Front = P(BrickTorn.Part(s0, 0f, s1, 1f)), Back = P(BrickTorn.Part(1f - s1, 0f, 1f - s0, 1f)), Left = side < 0f ? end : inner, Right = side < 0f ? inner : end, Top = torn, Bottom = torn }, 0.24f, 0.016f, 3 + look + (int)side);
                m.Pop();
            }
        }

        // ================= The acorn =================

        private static readonly SheetLayout AcornL = new SheetLayout(512);
        private static readonly VolumeRegion AcornNut = AcornL.Take(300, 130), AcornCap = AcornL.Take(360, 110), AcornUnder = AcornL.Take(60, 60);

        private static readonly VolumeSheet AcornSheet = AcornL.Sheet("yard/acorn", s =>
        {
            Rgba nut = C.ButtonOrange.Mix(C.WoodDarkTop, 0.4f), deep = C.WoodDark, cap = C.WoodDarkTop.Mix(C.WoodDark, 0.6f);
            s.Each(AcornNut, (ref Texel px) =>
            {
                // Fine streaks from its cap to its tip, paler under the cap, deeper at the tip.
                float streak = Noise.Fbm(px.Dx * 26f, px.Y * 1.2f, px.Dz * 26f, 3, 3), broad = Noise.Fbm(px.Dx * 5f, px.Y * 0.8f, px.Dz * 5f, 7, 2);
                px.Set(nut);
                px.A = 1f;
                px.Mix(C.MedalGold, 0.5f * Smooth(0.22f, 0f, px.T));
                px.Mix(deep, 0.5f * Smooth(0.62f, 1f, px.T));
                px.Light((0.2f * streak) + (0.12f * broad));
            });

            // Scales lapping one another in rows, their tips toward the rim.
            s.Each(AcornCap, (ref Texel px) =>
            {
                const float Rows = 5f, Along = 12f;
                float y = px.T * Rows, row = MathF.Floor(y), f = y - row, x = (px.S * Along) + (((int)row & 1) * 0.5f), column = MathF.Floor(x), g = (2f * (x - column)) - 1f;
                float tip = f - (1.02f - (0.62f * MathF.Pow(MathF.Abs(g), 1.5f))), tone = Rand(5, (int)(row * 31f) + ((int)column % (int)Along));
                if (tip > 0f)
                {
                    float under = (px.S * Along) + (((int)(row + 1f) & 1) * 0.5f);
                    tone = Rand(5, (int)((row + 1f) * 31f) + ((int)MathF.Floor(under) % (int)Along));
                }

                px.Set(cap);
                px.A = 1f;
                px.Light(0.3f * (tone - 0.45f));
                px.Light(tip > 0f ? -0.46f * Smooth(0.45f, 0f, tip) : 0.26f * Smooth(-0.4f, -0.04f, tip));
                px.Light(tip > 0f ? 0f : -0.24f * Smooth(0.45f, 0f, f));
                px.Light(0.08f * Noise.Fbm(px.X * 40f, px.Y * 40f, 1f, 6, 2));
            });
            s.Fill(AcornUnder, C.WoodDark.Mix(C.WoodDarkLine, 0.4f));
        }, VolumeFamily.Glaze);

        /// <summary>The acorn, one cell across, its middle its frame's: a glossy nut with a tip, its cap of scales, a bent stalk.</summary>
        private static void AcornForm(VolumeModelBuilder m)
        {
            m.Sheet(AcornSheet);
            const float Seat = 0.06f;
            VolumePaint nut = VolumePaint.Of(VolumeFamily.Glaze, AcornNut), under = VolumePaint.Of(VolumeFamily.Matte, AcornUnder);
            m.Lathe(new VolumeProfile().Paint(new VolumePaint(VolumeFamily.Wood, C.WoodDark)).To(0f, -0.62f).Curve(0.03f, -0.6f, 0.05f, -0.545f, 2)
                .Paint(nut).Curve(0.17f, -0.52f, 0.29f, -0.38f, 4).Curve(0.43f, -0.2f, 0.42f, Seat, 5).Paint(under).To(0f, Seat), 24);
            m.Lathe(new VolumeProfile().Paint(under).To(0f, Seat).To(0.43f, Seat).Paint(VolumePaint.Of(VolumeFamily.Wood, AcornCap)).Curve(0.52f, Seat, 0.5f, 0.15f, 3).Curve(0.46f, 0.35f, 0.2f, 0.42f, 5).To(0f, 0.445f), 24);
            m.Tube(new[] { 0f, 0.41f, 0f, 0.01f, 0.52f, 0f, 0.07f, 0.62f, 0f }, 0.055f, 0.06f, new VolumePaint(VolumeFamily.Wood, C.WoodDark), 0.045f, 8, 2, LoftEnd.None, LoftEnd.Flat);
        }
    }
}
