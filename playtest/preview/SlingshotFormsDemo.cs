using System;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// Eight sample forms (<c>--slingshot-forms</c>): what the forms' engine can do and how a recipe is written, for the review
    /// only: a jar of jam (the jam's own body in a see-through one, a paper label, a gingham lid), a cup of tea, a rubber boot, an
    /// enamelled watering can, a crate of slats with apples, a honey pot, a birdhouse and a plate (four of them make a pile). Each
    /// keeps inside its kind's colliders but for a handle, a leaf or an apple's stalk.
    /// </summary>
    public sealed class SlingshotFormsDemo : IVolumeLook, IVolumeForms
    {
        private const float Pi = (float)Math.PI;

        public Rgba Shadow => C.MinigameShadow.WithAlpha(0.38f);

        public VolumeSkin Skin(in VolumeItem item, int part) => VolumeSkin.Of(VolumeFamily.Wood, C.WoodEdge, C.WoodLight, C.WoodDark);

        public void Decorate(VolumeBrush brush, in VolumeItem item, int part, VolumeLayer layer)
        {
        }

        public void DecorateSolid(VolumeBrush brush, int tag, VolumeLayer layer)
        {
        }

        public long FormKey(in VolumeItem item) => item.Kind switch
        {
            PhysicsItemKind.Jar or PhysicsItemKind.Cup or PhysicsItemKind.Boot or PhysicsItemKind.WateringCan or PhysicsItemKind.Crate
                or PhysicsItemKind.HoneyPot or PhysicsItemKind.Birdhouse or PhysicsItemKind.Plate or PhysicsItemKind.Brick => ((long)item.Kind * 10) + (item.Damage > 0 ? 1 : 0),
            _ => -1,
        };

        public void Form(VolumeModelBuilder m, in VolumeItem item)
        {
            switch (item.Kind)
            {
                case PhysicsItemKind.Jar:
                    Jar(m);
                    break;
                case PhysicsItemKind.Cup:
                    Cup(m);
                    break;
                case PhysicsItemKind.Boot:
                    Boot(m);
                    break;
                case PhysicsItemKind.WateringCan:
                    WateringCan(m);
                    break;
                case PhysicsItemKind.Crate:
                    Crate(m, item.Damage > 0);
                    break;
                case PhysicsItemKind.HoneyPot:
                    HoneyPot(m);
                    break;
                case PhysicsItemKind.Birdhouse:
                    Birdhouse(m);
                    break;
                case PhysicsItemKind.Plate:
                    Plate(m);
                    break;
                case PhysicsItemKind.Brick:
                    Brick(m);
                    break;
            }
        }

        /// <summary>Fresh sawn pine: the wood tokens' honey, a little more orange.</summary>
        private static readonly Rgba Pine = C.WoodMid.Mix(C.ButtonOrange, 0.34f).Lighten(0.12f);

        // ---- Shapes ----

        private static readonly float[] Flower = Make(40, a => 0.55f + (0.45f * MathF.Abs(MathF.Cos(2.5f * (a - (Pi / 2f))))));
        private static readonly float[] Round = Make(24, _ => 1f);
        private static readonly float[] LeafShape = { -1f, 0f, -0.6f, 0.26f, 0f, 0.4f, 0.6f, 0.26f, 1f, 0f, 0.6f, -0.26f, 0f, -0.4f, -0.6f, -0.26f };

        private static float[] Make(int n, Func<float, float> radius)
        {
            var p = new float[n * 2];
            for (int i = 0; i < n; i++)
            {
                float a = i * 2f * Pi / n;
                (p[i * 2], p[(i * 2) + 1]) = (radius(a) * MathF.Cos(a), radius(a) * MathF.Sin(a));
            }

            return p;
        }

        // ---- A jar of jam ----

        private static readonly SheetLayout JarL = new SheetLayout(512);
        private static readonly VolumeRegion JarJam = JarL.Take(420, 150), JarLabel = JarL.Take(300, 92), JarLidTop = JarL.Take(140, 140), JarLidSide = JarL.Take(440, 30), JarGlass = JarL.Take(48, 190), JarFoot = JarL.Take(130, 130);

        private static readonly Rgba Strawberry = C.BadgeHard.Darken(0.08f), Paper = C.CreamTop.Mix(Rgba.White, 0.45f);

        private static readonly VolumeSheet JarSheet = JarL.Sheet("demo/jar", s =>
        {
            s.Jam(JarJam, Strawberry, 5, C.MedalGold);
            s.Jam(JarFoot, Strawberry.Darken(0.06f), 9, C.MedalGold);
            s.Fill(JarLabel, Paper);
            s.Each(JarLabel, (ref Texel px) => px.Light(-0.05f * (1f + Noise.Fbm(px.X * 18f, px.Y * 18f, 1f, 3, 3))));
            s.Bands(JarLabel, 4, (0.05f, 0.1f, Strawberry), (0.9f, 0.95f, Strawberry));
            foreach (float x in new[] { 0.2f, 0.8f })
            {
                s.Stamp(JarLabel, LeafShape, x - 0.06f, 0.56f, 0.075f, 0.5f, C.StoneMoss);
                s.Stamp(JarLabel, LeafShape, x + 0.06f, 0.56f, 0.075f, -0.5f, C.StoneMoss);
                s.Stamp(JarLabel, Flower, x, 0.48f, 0.075f, 0f, Rgba.White);
                s.Stamp(JarLabel, Round, x, 0.48f, 0.024f, 0f, C.MedalGold);
            }

            float[] berry = Make(26, a => 0.82f + (0.2f * MathF.Max(0f, MathF.Sin(a))) - (0.16f * MathF.Max(0f, -MathF.Sin(a)) * MathF.Abs(MathF.Cos(a))));
            s.Stamp(JarLabel, berry, 0.5f, 0.54f, 0.13f, 0f, Strawberry.Lighten(0.05f));
            for (int i = 0; i < 9; i++)
            {
                s.Stamp(JarLabel, Round, 0.5f + (0.05f * MathF.Cos(i * 2.4f) * MathF.Sqrt(i / 9f) * 1.4f), 0.56f + (0.17f * MathF.Sin(i * 2.4f) * MathF.Sqrt(i / 9f) * 1.2f), 0.009f, 0f, C.MedalGold.Lighten(0.4f));
            }

            for (int i = -2; i <= 2; i++)
            {
                s.Stamp(JarLabel, LeafShape, 0.5f + (i * 0.017f), 0.36f - (0.02f * (2 - Math.Abs(i))), 0.05f, (Pi / 2f) + (i * -0.55f), C.StoneMoss.Darken(0.1f));
            }

            s.Cloth(JarLidTop, Rgba.White, C.BadgeHard, 6, 13f);
            s.Cloth(JarLidSide, Rgba.White, C.BadgeHard, 7, 13f);
            s.Each(JarLidSide, (ref Texel px) => px.Light(0.16f * MathF.Sin(px.X * 75f)));

            // The glass itself: nearly nothing, thicker at its foot (a bright line in it) and round its shoulder.
            s.Each(JarGlass, (ref Texel px) =>
            {
                px.Set(C.FxGlass.Mix(C.LotusTip, 0.3f));
                float foot = SheetPainter.Smooth(0.9f, 0.97f, px.T), line = SheetPainter.Smooth(0.02f, 0.006f, MathF.Abs(px.T - 0.925f)), shoulder = SheetPainter.Smooth(0.2f, 0.02f, px.T);
                px.Light(0.5f * line);
                px.A = 0.1f + (0.45f * foot) + (0.5f * line) + (0.32f * shoulder);
            });
        });

        private static void Jar(VolumeModelBuilder m)
        {
            m.Sheet(JarSheet);

            // The jam fills the glass to its neck: a hair inside it, its foot and its top with a picture of their own.
            VolumePaint jam = VolumePaint.Of(VolumeFamily.Honey, JarJam, 0f), foot = VolumePaint.Of(VolumeFamily.Honey, JarFoot, 0f);
            m.Lathe(new VolumeProfile().Paint(foot).To(0f, -0.446f).To(0.31f, -0.446f).Paint(jam).Round(0.384f, -0.446f, 0.07f).To(0.384f, 0.12f).Curve(0.384f, 0.25f, 0.322f, 0.29f, 4).Paint(foot).To(0f, 0.3f), 28);

            // The label under the glass's glints, then the glass.
            m.Band(0.395f, -0.3f, 0.395f, 0.08f, 0.62f, VolumePaint.Of(VolumeFamily.Porcelain, JarLabel, 0f), lift: 0f, segments: 28);
            var glass = VolumePaint.Of(VolumeFamily.Glass, JarGlass, 1f, 4, clear: true);
            m.Lathe(new VolumeProfile().Paint(new VolumePaint(VolumeFamily.Glass, C.FxGlass.Mix(C.LotusTip, 0.3f).WithAlpha(0.3f))).To(0f, -0.47f).To(0.31f, -0.478f).Paint(glass).Round(0.4f, -0.478f, 0.085f).To(0.4f, 0.13f).Curve(0.4f, 0.27f, 0.335f, 0.316f), 28);

            // The lid, closed underneath and standing on the glass (not sunk into it: a plane between them, so each turn knows which
            // is in front), and the gold string round it.
            m.Lathe(new VolumeProfile().Paint(new VolumePaint(VolumeFamily.Matte, C.BadgeHard.Mix(C.WoodDark, 0.45f))).To(0f, 0.318f).To(0.36f, 0.318f).Paint(VolumePaint.Of(VolumeFamily.Matte, JarLidSide)).Round(0.372f, 0.322f, 0.012f).Curve(0.36f, 0.39f, 0.352f, 0.455f, 3)
                .Round(0.34f, 0.478f, 0.02f).Paint(VolumePaint.Of(VolumeFamily.Matte, JarLidTop)).To(0f, 0.48f), 28);
            m.Hoop(0.362f, 0.37f, 0.359f, 0.4f, 0.02f, new VolumePaint(VolumeFamily.Matte, C.MedalGold), 28);
        }

        // ---- A cup of tea ----

        private static readonly SheetLayout CupL = new SheetLayout(512);
        private static readonly VolumeRegion CupSide = CupL.Take(420, 108), CupIn = CupL.Take(200, 30), CupTea = CupL.Take(130, 130);

        private static readonly VolumeSheet CupSheet = CupL.Sheet("demo/cup", s =>
        {
            Rgba white = Rgba.White.Mix(C.CreamTop, 0.2f), pink = C.LotusFill;
            s.Porcelain(CupSide, white, 3);
            s.Bands(CupSide, 5, (0.05f, 0.13f, pink), (0.165f, 0.185f, C.MedalGold), (0.9f, 1f, pink));
            for (int i = 0; i < 5; i++)
            {
                float x = 0.1f + (i * 0.2f), y = 0.53f + (0.05f * ((i & 1) == 0 ? 1f : -1f));
                s.Stamp(CupSide, LeafShape, x - 0.033f, y + 0.16f, 0.055f, 0.7f, C.StoneMoss);
                s.Stamp(CupSide, LeafShape, x + 0.033f, y + 0.16f, 0.055f, -0.7f, C.StoneMoss);
                s.Stamp(CupSide, Flower, x, y, 0.095f, i * 0.3f, pink);
                s.Stamp(CupSide, Round, x, y, 0.03f, 0f, C.MedalGold);
            }

            s.Porcelain(CupIn, white, 7);
            s.Shade(CupIn, 2, 0.06f, 0.25f);
            Rgba tea = C.WoodGrain.Mix(C.ButtonOrange, 0.42f);
            s.Each(CupTea, (ref Texel px) =>
            {
                float d = MathF.Sqrt((px.X * px.X) + (px.Y * px.Y)) / 0.34f;
                px.Set(tea);
                px.Mix(C.MedalGold, 0.55f * SheetPainter.Smooth(0.8f, 0.98f, d));
                px.Light(-0.22f * SheetPainter.Smooth(0.7f, 0f, d));
                px.Light(0.13f * SheetPainter.Smooth(0.35f, 0.7f, Noise.Fbm(px.X * 9f, px.Y * 22f, 1f, 5, 3)));
            });
        });

        private static void Cup(VolumeModelBuilder m)
        {
            m.Sheet(CupSheet);
            var side = VolumePaint.Of(VolumeFamily.Porcelain, CupSide);
            var white = new VolumePaint(VolumeFamily.Porcelain, Rgba.White.Mix(C.CreamTop, 0.2f));
            m.Lathe(new VolumeProfile().Paint(white).To(0f, -0.262f).To(0.17f, -0.262f).To(0.18f, -0.28f).To(0.205f, -0.28f).To(0.212f, -0.255f)
                .Paint(side).Curve(0.325f, -0.2f, 0.334f, 0.12f, 7).To(0.345f, 0.262f)
                .Paint(white).Curve(0.35f, 0.284f, 0.332f, 0.278f, 3)
                .Paint(VolumePaint.Of(VolumeFamily.Porcelain, CupIn, 0.6f)).To(0.31f, 0.18f)
                .Paint(VolumePaint.Of(VolumeFamily.Honey, CupTea, 0.55f)).To(0f, 0.18f), 32);
            m.Tube(new[] { 0.315f, 0.17f, 0f, 0.42f, 0.18f, 0f, 0.475f, 0.06f, 0f, 0.42f, -0.08f, 0f, 0.29f, -0.12f, 0f }, 0.034f, 0.03f, white, 0.036f, 10, 4, LoftEnd.None, LoftEnd.None, 0.72f);
        }

        // ---- A rubber boot ----

        private static readonly SheetLayout BootL = new SheetLayout(512);
        private static readonly VolumeRegion BootSkin = BootL.Take(400, 330), BootSole = BootL.Take(300, 30), BootLining = BootL.Take(60, 60);
        private static readonly Rgba Yellow = C.MedalGold.Mix(C.ButtonOrange, 0.08f);

        private static readonly VolumeSheet BootSheet = BootL.Sheet("demo/boot", s =>
        {
            s.Rubber(BootSkin, Yellow, 3);
            s.Rubber(BootSole, C.WoodDark.Mix(C.MinigameStoneCool, 0.35f), 5);
            s.Each(BootSole, (ref Texel px) => px.Light(-0.3f * SheetPainter.Smooth(0.1f, 0.5f, MathF.Sin(px.X * 90f))));
            s.Cloth(BootLining, C.CreamFace, C.LotusTip, 5, 12f);
        });

        private static void Boot(VolumeModelBuilder m)
        {
            // The shaft at the left, the toe to the right (its box: 0.84 × 1.04 × 0.42); the foot stands flat on its sole.
            m.Sheet(BootSheet);
            var rubber = VolumePaint.Of(VolumeFamily.Satin, BootSkin);
            m.Floor(-0.4f).Loft(new[]
            {
                new LoftSection(0.33f, -0.306f, 0f, 0.158f, 0.13f, 2.6f), new LoftSection(0.26f, -0.294f, 0f, 0.186f, 0.158f, 3f),
                new LoftSection(0.13f, -0.266f, 0f, 0.194f, 0.186f, 3.2f), new LoftSection(-0.02f, -0.215f, 0f, 0.186f, 0.226f, 3f), new LoftSection(-0.146f, -0.14f, 0f, 0.18f, 0.24f, 2.8f),
                new LoftSection(-0.18f, 0.03f, 0f, 0.176f, 0.212f, 2.4f), new LoftSection(-0.186f, 0.17f, 0f, 0.18f, 0.192f, 2.4f), new LoftSection(-0.186f, 0.34f, 0f, 0.19f, 0.208f, 2.4f), new LoftSection(-0.186f, 0.488f, 0f, 0.196f, 0.216f, 2.4f),
            }, rubber, LoftEnd.Round, LoftEnd.Open, 20, steps: 2, wall: 0.028f, depth: 0.16f, insidePaint: VolumePaint.Of(VolumeFamily.Matte, BootLining), fillPaint: new VolumePaint(VolumeFamily.Matte, C.WoodDark.Darken(0.3f)));

            m.NoFloor();

            // The rim's roll.
            var trim = new VolumePaint(VolumeFamily.Satin, Yellow.Mix(C.ButtonOrange, 0.55f));
            Ring(m, -0.186f, 0.47f, 0.2f, 0.225f, 0.026f, trim);

            // The sole: a flat outline with a heel under it.
            var outline = new float[28 * 2];
            for (int i = 0; i < 28; i++)
            {
                float a = i * 2f * Pi / 28f, c = MathF.Cos(a), sn = MathF.Sin(a);
                float x = 0.018f + (0.4f * MathF.Sign(c) * MathF.Pow(MathF.Abs(c), 0.72f)), wide = 0.166f + (0.032f * SheetPainter.Smooth(-0.1f, 0.25f, x)) - (0.018f * MathF.Exp(-((x + 0.04f) * (x + 0.04f)) / 0.008f));
                (outline[i * 2], outline[(i * 2) + 1]) = (x, wide * MathF.Sign(sn) * MathF.Pow(MathF.Abs(sn), 0.72f));
            }

            var sole = VolumePaint.Of(VolumeFamily.Matte, BootSole);
            m.Push().At(0f, -0.445f, 0f).Turn(1f, 0f, 0f, Pi / 2f).Panel(outline, 0.09f, 0.012f, new VolumePaint(VolumeFamily.Matte, C.WoodDark.Mix(C.MinigameStoneCool, 0.35f)), sole);
            m.Pop();
            m.Push().At(-0.225f, -0.505f, 0f).Box(0.3f, 0.03f, 0.31f, 0.012f, new VolumePaint(VolumeFamily.Matte, C.WoodDark.Mix(C.MinigameStoneCool, 0.35f)));
            m.Pop();

            // The pull tab at the back.
            m.Tube(new[] { -0.4f, 0.4f, 0f, -0.436f, 0.45f, 0f, -0.4f, 0.5f, 0f }, 0.012f, 0.012f, trim, -1f, 6, 4, flatten: 2.6f);
        }

        private static void Ring(VolumeModelBuilder m, float x, float y, float halfWidth, float halfHeight, float thick, VolumePaint paint)
        {
            var p = new float[17 * 3];
            for (int i = 0; i <= 16; i++)
            {
                float a = i * 2f * Pi / 16f, c = MathF.Cos(a), s = MathF.Sin(a);
                (p[i * 3], p[(i * 3) + 1], p[(i * 3) + 2]) = (x + (halfHeight * MathF.Sign(c) * MathF.Pow(MathF.Abs(c), 0.84f)), y, halfWidth * MathF.Sign(s) * MathF.Pow(MathF.Abs(s), 0.84f));
            }

            m.Tube(p, thick / 2f, thick / 2f, paint, -1f, 6, 2, LoftEnd.None, LoftEnd.None, 1f);
        }

        // ---- An enamelled watering can ----

        private static readonly SheetLayout CanL = new SheetLayout(512);
        private static readonly VolumeRegion CanSide = CanL.Take(430, 126), CanIn = CanL.Take(64, 24), CanTop = CanL.Take(140, 140), CanRose = CanL.Take(48, 48);

        private static readonly VolumeSheet CanSheet = CanL.Sheet("demo/watering-can", s =>
        {
            Rgba blue = C.ButtonBlue.Mix(C.StateLink2, 0.3f);
            s.Enamel(CanSide, blue, 9);
            s.Bands(CanSide, 3, (0.12f, 0.15f, Rgba.White.WithAlpha(0.9f)), (0.86f, 0.89f, Rgba.White.WithAlpha(0.9f)));
            for (int i = 0; i < 3; i++)
            {
                float x = 0.5f + ((i - 1) * 0.31f);
                s.Stamp(CanSide, LeafShape, x - 0.05f, 0.66f, 0.09f, 0.5f, C.StoneMoss.Lighten(0.12f));
                s.Stamp(CanSide, LeafShape, x + 0.05f, 0.66f, 0.09f, -0.5f, C.StoneMoss.Lighten(0.12f));
                s.Stamp(CanSide, Flower, x, 0.48f, 0.135f, 0.2f * i, Rgba.White);
                s.Stamp(CanSide, Round, x, 0.48f, 0.042f, 0f, C.MedalGold);
            }

            s.Tin(CanIn, C.MedalSilver, 3);
            s.Enamel(CanTop, blue, 13, 0.4f);
            s.Tin(CanRose, C.MedalGold.Mix(C.MedalSilver, 0.35f), 4);
            for (int i = 0; i < 13; i++)
            {
                float a = i * 2.4f, r = 0.36f * MathF.Sqrt(i / 13f);
                s.Stamp(CanRose, Round, 0.5f + (r * MathF.Cos(a)), 0.5f + (r * MathF.Sin(a)), 0.011f, 0f, C.WoodDark.Darken(0.4f));
            }
        });

        private static void WateringCan(VolumeModelBuilder m)
        {
            // Its box 1.2 × 0.88 × 0.62: the body at the left (0.72 across), the spout to the top right corner.
            m.Sheet(CanSheet);
            Rgba blue = C.ButtonBlue.Mix(C.StateLink2, 0.3f);
            var paint = new VolumePaint(VolumeFamily.Lacquer, blue);
            const float X = -0.24f, Foot = -0.44f, Rim = 0.2f;
            m.Push().At(X, 0f, 0f);
            m.Lathe(new VolumeProfile().Paint(paint).To(0f, Foot + 0.012f).To(0.3f, Foot + 0.012f).To(0.31f, Foot).Round(0.352f, Foot, 0.02f).To(0.35f, Foot + 0.05f)
                .Paint(VolumePaint.Of(VolumeFamily.Lacquer, CanSide)).To(0.31f, Rim - 0.03f)
                .Paint(paint).Curve(0.335f, Rim - 0.02f, 0.312f, Rim, 4).Curve(0.3f, Rim + 0.004f, 0.292f, Rim - 0.012f, 2)
                .Paint(VolumePaint.Of(VolumeFamily.Metal, CanIn, 0.5f, 4)).To(0.295f, Rim - 0.16f)
                .Paint(new VolumePaint(VolumeFamily.Honey, C.StateLink2.Mix(C.ButtonBlue, 0.45f), gloss: 0.6f)).To(0f, Rim - 0.16f), 32);

            // A half cover over its front, riveted.
            m.Pop();

            // The spout: from low on the body up to its rose.
            float[] spout = { 0.03f, -0.27f, 0f, 0.16f, -0.2f, 0f, 0.3f, 0.02f, 0f, 0.42f, 0.24f, 0f, 0.5f, 0.335f, 0f };
            m.Tube(spout, 0.082f, 0.042f, paint, 0.052f, 12, 4, LoftEnd.None, LoftEnd.None);
            m.Push().At(0.505f, 0.342f, 0f).Turn(0f, 0f, 1f, -0.86f);
            m.Lathe(new VolumeProfile().Paint(paint).To(0.04f, -0.03f).Curve(0.045f, 0.02f, 0.1f, 0.05f, 4).To(0.105f, 0.066f).Paint(VolumePaint.Of(VolumeFamily.Metal, CanRose, 0.7f)).Curve(0.06f, 0.092f, 0f, 0.094f, 3), 20);
            m.Pop();
            m.Tube(new[] { 0.08f, 0.03f, 0f, 0.2f, 0.06f, 0f, 0.3f, 0.06f, 0f }, 0.014f, 0.014f, paint, -1f, 6, 3, LoftEnd.None, LoftEnd.None);

            // The two handles: over the top, and at the back.
            m.Tube(new[] { X - 0.27f, Rim - 0.02f, 0f, X - 0.2f, Rim + 0.17f, 0f, X, Rim + 0.235f, 0f, X + 0.2f, Rim + 0.17f, 0f, X + 0.28f, Rim - 0.02f, 0f }, 0.022f, 0.022f, paint, 0.026f, 8, 4, LoftEnd.None, LoftEnd.None, 1.5f);
            m.Tube(new[] { X - 0.3f, Rim - 0.1f, 0f, X - 0.42f, Rim - 0.13f, 0f, X - 0.45f, -0.1f, 0f, X - 0.35f, -0.25f, 0f }, 0.02f, 0.02f, paint, 0.024f, 8, 4, LoftEnd.None, LoftEnd.None, 1.5f);
        }

        // ---- A crate of apples ----

        private static readonly SheetLayout CrateL = new SheetLayout(512);
        private static readonly VolumeRegion CrateBoard = CrateL.Take(460, 210), CrateApple = CrateL.Take(210, 140), CrateEnds = CrateL.Take(90, 60);

        private static readonly VolumeSheet CrateSheet = CrateL.Sheet("demo/crate", s =>
        {
            s.Wood(CrateBoard, Pine, 21, 1.2f, 1f, 0f);
            s.EndGrain(CrateEnds, Pine, 4);
            s.Apple(CrateApple, C.BadgeHard, C.MedalGold, C.StoneMoss.Lighten(0.2f), 8);
        });

        private static void Crate(VolumeModelBuilder m, bool cracked)
        {
            const float W = 1.04f, H = 0.94f, D = 1f, T = 0.055f, Post = 0.11f;
            m.Sheet(CrateSheet);
            VolumePaint wood = VolumePaint.Of(VolumeFamily.Wood, CrateBoard), ends = VolumePaint.Of(VolumeFamily.Wood, CrateEnds);
            int seed = 1;
            void Board(float x, float y, float z, float w, float h, float d, float shade = 1f, float tilt = 0f)
            {
                m.Push().At(x, y, z).Turn(0f, 0f, 1f, tilt);
                Rgba tone = SlingshotPhysicsMatcaps.Tone(Rgba.White, shade * (0.88f + (0.12f * VolumeModelBuilder.Rand(seed, 3))));
                m.Slat(w, h, d, 0.012f, wood.With(tone), ends.With(tone), seed++, 0.52f);
                m.Pop();
            }

            // The corner posts inside, the floor, then the slats round it with gaps between them.
            for (int i = 0; i < 4; i++)
            {
                Board(((i & 1) == 0 ? -1f : 1f) * ((W / 2f) - T - (Post / 2f)), -0.01f, ((i & 2) == 0 ? -1f : 1f) * ((D / 2f) - T - (Post / 2f)), Post, H - 0.02f, Post, 0.9f);
            }

            m.Push().At(0f, (-H / 2f) + 0.03f, 0f).Slat(W - (2f * T), 0.05f, D - (2f * T), 0.01f, wood.With(SlingshotPhysicsMatcaps.Tone(Rgba.White, 0.7f)), wood, 40, 0.52f);
            m.Pop();
            const int Rows = 3;
            const float High = 0.27f;
            for (int r = 0; r < Rows; r++)
            {
                float y = (-H / 2f) + (High / 2f) + (r * ((H - High) / (Rows - 1)));
                float tilt = cracked && r == 1 ? 0.07f : 0f;
                Board(0f, y, -(D / 2f) + (T / 2f), W, High, T, 1f, tilt);
                Board(0f, y, (D / 2f) - (T / 2f), W, High, T);
                Board(-(W / 2f) + (T / 2f), y, 0f, T, High, D - (2f * T) - 0.004f, 0.96f);
                Board((W / 2f) - (T / 2f), y, 0f, T, High, D - (2f * T) - 0.004f, 0.96f);
            }

            // Apples heaped in it.
            float[] at = { -0.26f, 0.21f, -0.2f, 0.09f, 0.22f, -0.23f, -0.2f, 0.22f, 0.23f, 0.26f, 0.21f, 0.18f, 0.01f, 0.32f, 0.02f };
            for (int i = 0; i < at.Length / 3; i++)
            {
                m.Push().At(at[i * 3], at[(i * 3) + 1], at[(i * 3) + 2]).Turn(0.3f, 0.2f * i, 1f, 0.35f * (i - 3)).Turn(0f, 1f, 0f, i * 1.7f);
                Apple(m, 0.17f, VolumePaint.Of(VolumeFamily.Fruit, CrateApple), 4);
                m.Pop();
            }
        }

        private static void Apple(VolumeModelBuilder m, float r, VolumePaint skin, int grid)
        {
            m.Ball(r, r, r, skin, (x, y, z) =>
            {
                float flat = MathF.Sqrt((x * x) + (z * z));
                float dimple = y > 0f ? 0.26f * SheetPainter.Smooth(0.5f, 0f, flat) : 0.12f * SheetPainter.Smooth(0.4f, 0f, flat);
                return 0.98f - dimple - (y < 0f ? 0.05f * -y : 0f);
            }, grid);
            m.Tube(new[] { 0f, r * 0.62f, 0f, r * 0.05f, r * 0.95f, 0f, r * 0.2f, r * 1.22f, 0f }, r * 0.05f, r * 0.08f, new VolumePaint(VolumeFamily.Wood, C.WoodDark), -1f, 5, 2, LoftEnd.None, LoftEnd.Flat);
        }

        // ---- A honey pot ----

        private static readonly SheetLayout HoneyL = new SheetLayout(512);
        private static readonly VolumeRegion HoneySide = HoneyL.Take(490, 190), HoneyTop = HoneyL.Take(110, 110), HoneyIn = HoneyL.Take(60, 30), HoneyRope = HoneyL.Take(300, 16);

        private static readonly VolumeSheet HoneySheet = HoneyL.Sheet("demo/honey-pot", s =>
        {
            Rgba glaze = C.ButtonOrange.Mix(C.WoodDarkTop, 0.38f), clay = C.WoodLight.Mix(C.ButtonOrange, 0.28f), honey = C.MedalGold.Mix(C.ButtonOrange, 0.62f);
            s.Clay(HoneySide, glaze, 5, 0f);
            s.Each(HoneySide, (ref Texel px) =>
            {
                // Bare clay under a wavy glaze line.
                float line = px.T - 0.83f - (0.03f * Noise.Fbm(px.Dx * 5f, 1f, px.Dz * 5f, 9, 2));
                px.Mix(clay, SheetPainter.Smooth(-0.006f, 0.006f, line));
                px.Light(-0.25f * SheetPainter.Smooth(-0.05f, 0f, line) * SheetPainter.Smooth(0.004f, 0f, line));
            });

            // A bee on its front.
            float x = 0.5f, y = 0.52f;
            s.Stamp(HoneySide, Round, x, y, 0.15f, 0f, C.CreamTop.Mix(C.MedalGold, 0.2f));
            s.Stamp(HoneySide, Round, x, y, 0.15f, 0f, C.WoodDark, 0.01f);
            foreach (float side in new[] { -1f, 1f })
            {
                s.Stamp(HoneySide, LeafShape, x + (side * 0.024f), y - 0.075f, 0.062f, (Pi / 2f) - (side * 0.7f), C.StateLink2.Lighten(0.6f));
            }

            float[] body = Make(24, a => 0.8f + (0.2f * MathF.Abs(MathF.Cos(a))));
            s.Stamp(HoneySide, body, x, y + 0.03f, 0.075f, 0f, C.MedalGold);
            s.Stamp(HoneySide, new[] { -0.16f, -0.8f, 0.14f, -0.8f, 0.14f, 0.8f, -0.16f, 0.8f }, x + 0.004f, y + 0.03f, 0.068f, 0f, C.WoodDark.Darken(0.3f));
            s.Stamp(HoneySide, new[] { -0.12f, -0.6f, 0.12f, -0.6f, 0.12f, 0.6f, -0.12f, 0.6f }, x - 0.06f / 2.5f, y + 0.03f, 0.075f, 0f, C.WoodDark.Darken(0.3f));
            s.Stamp(HoneySide, Round, x + 0.026f, y + 0.02f, 0.012f, 0f, C.WoodDark.Darken(0.5f));
            s.Drips(HoneySide, honey, 4, 0.34f, 9);
            s.Fill(HoneyTop, honey);
            s.Each(HoneyTop, (ref Texel px) => px.Light(0.2f * Noise.Fbm(px.X * 6f, px.Y * 6f, 1f, 3, 3)));
            s.Clay(HoneyIn, glaze.Darken(0.1f), 8, 0f);
            s.Rope(HoneyRope, C.WoodLight, 3, 12f);
        });

        private static void HoneyPot(VolumeModelBuilder m)
        {
            // Its box 0.88 each way: a round belly, a neck with a rope, a thick lip with honey running over it, a dipper.
            m.Sheet(HoneySheet);
            Rgba glaze = C.ButtonOrange.Mix(C.WoodDarkTop, 0.38f), honey = C.MedalGold.Mix(C.ButtonOrange, 0.62f);
            var lip = new VolumePaint(VolumeFamily.Honey, honey);
            m.Lathe(new VolumeProfile().Paint(new VolumePaint(VolumeFamily.Clay, C.WoodLight.Mix(C.ButtonOrange, 0.28f))).To(0f, -0.42f).To(0.2f, -0.42f).To(0.21f, -0.435f)
                .Paint(VolumePaint.Of(VolumeFamily.Glaze, HoneySide)).Round(0.245f, -0.435f, 0.02f).Curve(0.45f, -0.33f, 0.425f, -0.02f, 7).Curve(0.4f, 0.17f, 0.268f, 0.232f, 5)
                .Paint(new VolumePaint(VolumeFamily.Glaze, glaze)).Curve(0.252f, 0.262f, 0.276f, 0.29f, 3)
                .Paint(lip).Curve(0.325f, 0.32f, 0.302f, 0.365f, 5).Curve(0.27f, 0.385f, 0.252f, 0.35f, 3)
                .Paint(VolumePaint.Of(VolumeFamily.Glaze, HoneyIn, 0.4f, 4)).To(0.244f, 0.31f)
                .Paint(VolumePaint.Of(VolumeFamily.Honey, HoneyTop)).To(0f, 0.32f), 28);

            // Its cord round the neck, and drips over the lip that stand off it.
            var rope = VolumePaint.Of(VolumeFamily.Wool, HoneyRope);
            var ring = new float[17 * 3];
            for (int i = 0; i <= 16; i++)
            {
                float a = i * 2f * Pi / 16f;
                (ring[i * 3], ring[(i * 3) + 1], ring[(i * 3) + 2]) = (0.272f * MathF.Sin(a), 0.252f, -0.272f * MathF.Cos(a));
            }

            m.Tube(ring, 0.019f, 0.019f, rope, -1f, 5, 1, LoftEnd.None, LoftEnd.None);
            for (int i = 0; i < 7; i++)
            {
                float a = (i * 0.9f) + 0.3f, s = MathF.Sin(a), c = -MathF.Cos(a), low = 0.1f + (0.13f * VolumeModelBuilder.Rand(5, i));
                m.Tube(new[] { 0.29f * s, 0.355f, 0.29f * c, 0.318f * s, 0.3f, 0.318f * c, 0.31f * s, 0.24f, 0.31f * c, (0.345f + (0.05f * (0.23f - low) * 4f)) * s, low, (0.345f + (0.05f * (0.23f - low) * 4f)) * c }, 0.03f, 0.036f, lip, 0.026f, 6, 2, LoftEnd.None);
            }

            // The dipper, leaning.
            var wood = new VolumePaint(VolumeFamily.Wood, C.WoodMid);
            m.Tube(new[] { -0.05f, 0.3f, 0.02f, 0.12f, 0.5f, 0.05f, 0.27f, 0.66f, 0.08f }, 0.02f, 0.024f, wood, -1f, 7, 2);
        }

        // ---- A birdhouse ----

        private static readonly SheetLayout HouseL = new SheetLayout(512);
        private static readonly VolumeRegion HouseFront = HouseL.Take(160, 230), HouseBoard = HouseL.Take(300, 200), HouseShingle = HouseL.Take(200, 160), HouseEnds = HouseL.Take(70, 40);

        private static readonly VolumeSheet HouseSheet = HouseL.Sheet("demo/birdhouse", s =>
        {
            Rgba wood = Pine, roof = C.BadgeHard.Mix(C.WoodDark, 0.24f);
            s.Wood(HouseFront, wood, 7, 0.8f, 1f, 0.6f);
            foreach (float x in new[] { 0.34f, 0.67f })
            {
                s.Groove(HouseFront, x, 0f, x, 1f, 0.01f);
            }

            foreach (float x in new[] { 0.08f, 0.42f, 0.75f })
            {
                s.Nail(HouseFront, x, 0.94f, 0.013f);
            }

            s.Wood(HouseBoard, wood, 12, 1f, 1f, 0.5f);
            s.EndGrain(HouseEnds, wood, 5);

            // Painted shingles in courses, each its own tone, their lower edges lit and shading the next.
            s.Each(HouseShingle, (ref Texel px) =>
            {
                const float Course = 5f, Along = 6f;
                float y = px.T * Course, row = MathF.Floor(y), f = y - row, x = (px.S * Along) + (((int)row & 1) * 0.5f), column = MathF.Floor(x), g = x - column;
                float tone = VolumeModelBuilder.Rand(31, (int)(row * 17f) + (int)column);
                float round = f - (0.82f + (0.16f * MathF.Sqrt(Math.Max(0f, 1f - ((2f * g - 1f) * (2f * g - 1f))))));
                if (round > 0f)
                {
                    // Past this shingle's round end: the one of the next course under it, in its shade.
                    tone = VolumeModelBuilder.Rand(31, (int)((row + 1f) * 17f) + (int)MathF.Floor((px.S * Along) + (((int)(row + 1f) & 1) * 0.5f)));
                }

                px.Set(roof);
                px.Light(((tone - 0.5f) * 0.3f) + (0.13f * Noise.Fbm(px.X * 40f, px.Y * 7f, 1f, 5, 3)));
                px.Light(round > 0f ? -0.42f : 0.3f * SheetPainter.Smooth(-0.1f, -0.01f, round));
                px.Light(-0.38f * SheetPainter.Smooth(0.05f, 0.015f, Math.Min(g, 1f - g)) * (round > 0f ? 0f : 1f));
                px.Light(-0.22f * SheetPainter.Smooth(0.25f, 0f, f));
            });
        });

        private static void Birdhouse(VolumeModelBuilder m)
        {
            // Its box 1 × 1.12 × 0.9: walls 0.78 wide and 0.77 deep up to the eaves, a gable roof over all of it.
            m.Sheet(HouseSheet);
            const float H = 1.12f, Eaves = (H / 2f) - (H * 0.38f), Bottom = -H / 2f, Wide = 0.39f, Deep = 0.387f, T = 0.05f;
            VolumePaint front = VolumePaint.Of(VolumeFamily.Wood, HouseFront), board = VolumePaint.Of(VolumeFamily.Wood, HouseBoard), ends = VolumePaint.Of(VolumeFamily.Wood, HouseEnds);
            float peak = (H / 2f) - 0.12f;
            float[] gable = { -Wide, Bottom, Wide, Bottom, Wide, Eaves + 0.02f, 0f, peak, -Wide, Eaves + 0.02f };
            const float HoleY = -0.1f, Hole = 0.13f;
            m.Push().At(0f, 0f, -Deep + (T / 2f)).Panel(gable, T, 0.008f, front, ends, 0f, HoleY, Hole);
            m.Pop();
            m.Push().At(0f, 0f, Deep - (T / 2f)).Panel(gable, T, 0.008f, front, ends, 0f, HoleY);
            m.Pop();
            foreach (float side in new[] { -1f, 1f })
            {
                m.Push().At(side * (Wide - (T / 2f)), (Bottom + Eaves) / 2f, 0f).Slat(T, Eaves - Bottom, (2f * Deep) - (2f * T) - 0.002f, 0.008f, board, ends, side < 0f ? 3 : 4);
                m.Pop();
            }

            m.Push().At(0f, Bottom + 0.03f, 0f).Slat((2f * Wide) - (2f * T), 0.05f, (2f * Deep) - (2f * T), 0.006f, board, ends, 9);
            m.Pop();

            // The dark room behind the hole, its ring, the perch.
            m.Push().At(0f, HoleY, -Deep + T + 0.02f).Turn(1f, 0f, 0f, -Pi / 2f).Disc(Hole + 0.05f, 0f, new VolumePaint(VolumeFamily.Matte, C.WoodDark.Darken(0.45f)));
            m.Pop();
            m.Push().At(0f, HoleY, -Deep - 0.002f).Turn(1f, 0f, 0f, -Pi / 2f);
            m.Lathe(new VolumeProfile().Paint(new VolumePaint(VolumeFamily.Wood, C.WoodLight)).To(Hole + 0.034f, 0f).Curve(Hole + 0.03f, 0.026f, Hole + 0.012f, 0.026f, 3).Curve(Hole - 0.004f, 0.024f, Hole - 0.004f, 0f, 3), 28);
            m.Pop();
            m.Tube(new[] { 0f, HoleY - 0.24f, -Deep + 0.02f, 0f, HoleY - 0.235f, -Deep - 0.14f }, 0.02f, 0.022f, new VolumePaint(VolumeFamily.Wood, C.WoodDark), -1f, 9);

            // The roof: two slabs of shingles meeting at a ridge.
            float run = 0.5f, rise = (H * 0.38f), slope = MathF.Atan2(rise, run), length = MathF.Sqrt((run * run) + (rise * rise));
            VolumePaint shingle = VolumePaint.Of(VolumeFamily.Matte, HouseShingle);
            var under = new VolumePaint(VolumeFamily.Wood, C.WoodDark.Mix(C.WoodMid, 0.4f));
            foreach (float side in new[] { -1f, 1f })
            {
                m.Push().At(side * (run / 2f - 0.01f), Eaves + (rise / 2f) - 0.03f, 0f).Turn(0f, 1f, 0f, side < 0f ? Pi / 2f : -Pi / 2f).Turn(1f, 0f, 0f, -slope);
                m.Box(0.9f, 0.056f, length - 0.02f, 0.014f, new VolumeFaces { Top = shingle, Bottom = under, Front = under, Back = under, Left = under, Right = under });
                m.Pop();
            }

            m.Tube(new[] { 0f, (H / 2f) - 0.03f, -0.445f, 0f, (H / 2f) - 0.03f, 0.445f }, 0.034f, 0.034f, new VolumePaint(VolumeFamily.Wood, C.WoodDark), -1f, 9, 1, LoftEnd.Flat, LoftEnd.Flat);
        }

        // ---- A plate ----

        private static readonly SheetLayout PlateL = new SheetLayout(512);
        private static readonly VolumeRegion PlateFace = PlateL.Take(216, 216), PlateBack = PlateL.Take(100, 100);

        private static readonly VolumeSheet PlateSheet = PlateL.Sheet("demo/plate", s =>
        {
            Rgba white = Rgba.White.Mix(C.CreamTop, 0.18f), green = C.StoneMoss;
            s.Porcelain(PlateFace, white, 3);
            s.Each(PlateFace, (ref Texel px) =>
            {
                float d = MathF.Sqrt((px.X * px.X) + (px.Y * px.Y)) / 0.5625f, a = MathF.Atan2(px.Y, px.X);
                px.Mix(green, 0.95f * SheetPainter.Smooth(0.9f, 0.915f, d) * SheetPainter.Smooth(0.985f, 0.97f, d));
                px.Mix(C.MedalGold, 0.9f * SheetPainter.Smooth(0.015f, 0.006f, MathF.Abs(d - 0.875f)));
                float wave = 0.76f + (0.03f * MathF.Sin(a * 9f));
                px.Mix(green, 0.85f * SheetPainter.Smooth(0.017f, 0.008f, MathF.Abs(d - wave)));
            });
            for (int i = 0; i < 9; i++)
            {
                float a = (i * 2f * Pi / 9f) + 0.17f, r = 0.375f;
                s.Stamp(PlateFace, LeafShape, 0.5f + ((r + 0.012f) * MathF.Cos(a + 0.12f)), 0.5f + ((r + 0.012f) * MathF.Sin(a + 0.12f)), 0.042f, -a - 0.9f, green);
                s.Stamp(PlateFace, Flower, 0.5f + (r * MathF.Cos(a)), 0.5f + (r * MathF.Sin(a)), 0.046f, a, C.LotusFill);
                s.Stamp(PlateFace, Round, 0.5f + (r * MathF.Cos(a)), 0.5f + (r * MathF.Sin(a)), 0.015f, 0f, C.MedalGold);
            }

            s.Porcelain(PlateBack, white, 6);
        });

        private static void Plate(VolumeModelBuilder m)
        {
            // Its box 1.1 × 0.16 × 1.1.
            m.Sheet(PlateSheet);
            var white = new VolumePaint(VolumeFamily.Porcelain, Rgba.White.Mix(C.CreamTop, 0.18f));
            m.Lathe(new VolumeProfile().Paint(white).To(0f, -0.06f).To(0.24f, -0.06f).To(0.25f, -0.08f).To(0.29f, -0.08f).To(0.3f, -0.058f).Curve(0.42f, -0.05f, 0.54f, 0.058f, 5).Curve(0.553f, 0.076f, 0.536f, 0.079f, 3)
                .Paint(VolumePaint.Of(VolumeFamily.Porcelain, PlateFace, 0.8f)).Curve(0.42f, 0.01f, 0.36f, -0.012f, 5).Curve(0.33f, -0.026f, 0.3f, -0.026f, 3).To(0f, -0.026f), 40);
        }

        // ---- A brick ----

        private static readonly SheetLayout BrickL = new SheetLayout(512);
        private static readonly VolumeRegion BrickLong = BrickL.Take(176, 64), BrickTop = BrickL.Take(176, 88), BrickEnd = BrickL.Take(88, 64), BrickLong2 = BrickL.Take(176, 64);

        private static readonly VolumeSheet BrickSheet = BrickL.Sheet("demo/brick", s =>
        {
            Rgba red = C.BadgeHard.Mix(C.WoodDark, 0.4f).Mix(C.ButtonOrange, 0.16f);
            s.Brick(BrickLong, red, 3);
            s.Brick(BrickLong2, red, 5);
            s.Brick(BrickTop, red, 7, 1.3f);
            s.Brick(BrickEnd, red, 11);
        });

        private static void Brick(VolumeModelBuilder m)
        {
            m.Sheet(BrickSheet);
            VolumePaint P(VolumeRegion r) => VolumePaint.Of(VolumeFamily.Clay, r);
            m.Box(0.9f, 0.32f, 0.45f, 0.03f, new VolumeFaces { Front = P(BrickLong), Back = P(BrickLong2), Left = P(BrickEnd), Right = P(BrickEnd), Top = P(BrickTop), Bottom = P(BrickTop) }, 0.2f, 0.012f, 3);
        }
    }
}
