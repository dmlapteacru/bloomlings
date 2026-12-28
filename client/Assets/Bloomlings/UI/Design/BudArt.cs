using System;
using System.Collections.Generic;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>One counted cube flying to the bud's counter: the cell it left and how far along its 0.6 s flight it is (0–1).</summary>
    public readonly struct BudSpark
    {
        public BudSpark(Box from, float k, Rgba color)
        {
            From = from;
            K = k;
            Color = color;
        }

        public Box From { get; }

        public float K { get; }

        public Rgba Color { get; }
    }

    /// <summary>
    /// The parts of the bud's look (<see cref="BudFrame.Layers"/>): the game draws the closed bud as a few still pictures moved
    /// by transforms (<c>BudLook</c>), so it asks for one part at a time; the opening's frames take every part but those the
    /// host draws itself (the counter's number, Bloom and the hearts and twinkles round him).
    /// </summary>
    [Flags]
    public enum BudLayers
    {
        None = 0,

        /// <summary>The leaf cushion, and as it opens its hole and the ring of light at its edge.</summary>
        Bed = 1,

        /// <summary>The soft rays behind the opening bud.</summary>
        Rays = 2,

        /// <summary>The bud: its shadow, its halo, its petals and its heart.</summary>
        Bud = 4,

        /// <summary>The counted cubes flying to the counter.</summary>
        Sparks = 8,

        /// <summary>The counter's left ribbon tail.</summary>
        TailLeft = 16,

        /// <summary>The counter's right ribbon tail.</summary>
        TailRight = 32,

        /// <summary>The counter's rosette and face.</summary>
        Medallion = 64,

        /// <summary>The counter's lights: the glow and rings at zero, the knot's sparkle and a count's flash.</summary>
        CounterFx = 128,

        /// <summary>The closed bud's drifting twinkles.</summary>
        Motes = 256,

        /// <summary>The opening's burst of light and its petal shower.</summary>
        Show = 512,

        /// <summary>The hearts and the twinkles round Bloom.</summary>
        HeroFx = 1024,

        /// <summary>Everything (the approved look drawn in one go).</summary>
        All = 2047,
    }

    /// <summary>Everything the bud's look needs for one frame (screen pixels, the board's cell size, seconds).</summary>
    public sealed class BudFrame
    {
        /// <summary>The covered patch: its cells' tops and the front band of its bottom row.</summary>
        public Box Area;

        /// <summary>The board's cell width and row pitch (a row is shorter than a column: the oblique view).</summary>
        public float Cell, RowPitch;

        /// <summary>The opening's share played, 0–1, or -1 while the bud is closed.</summary>
        public float Q = -1f;

        /// <summary>The work still to do (the counter's number), the whole count and the work done.</summary>
        public int Left, Start, Done;

        /// <summary>Seconds since the last counted cube (for the counter's bump); large when none is recent.</summary>
        public float SinceCount = 99f;

        /// <summary>The page's clock in seconds (for the closed bud's idle motion).</summary>
        public float Time;

        /// <summary>The level's colours (any of them counts).</summary>
        public IReadOnlyList<Rgba> Colors = Array.Empty<Rgba>();

        /// <summary>The counted cubes in flight to the counter.</summary>
        public List<BudSpark> Sparks = new List<BudSpark>();

        /// <summary>The counter's least radius (a readable number on a small patch), 0 for none.</summary>
        public float CounterLeast;

        /// <summary>Where Bloom may stand (the board's box): beside a patch at its right edge he comes from the left. Null: anywhere.</summary>
        public Box? Room;

        /// <summary>The parts drawn (<see cref="BudLayers.All"/>: the whole look).</summary>
        public BudLayers Layers = BudLayers.All;

        /// <summary>Whether <paramref name="layer"/> is drawn.</summary>
        public bool Has(BudLayers layer) => (Layers & layer) != 0;
    }

    /// <summary>
    /// The moving parts of one frame of the bud (<see cref="BudArt.PoseOf"/>), for a host that draws the closed bud from still
    /// pictures made at <see cref="BudFrame.Time"/> 0: the bud's tilt and breath about its foot, the counter's rise and bump,
    /// each tail's sway, where the number goes and at what alpha. Screen pixels, degrees.
    /// </summary>
    public readonly struct BudPose
    {
        public BudPose(float footX, float footY, float tilt, float restTilt, float sx, float sy, float counterX, float counterY, float restCounterY, float counterScale, float swayLeft, float swayRight, float restSwayLeft, float restSwayRight, Box number, float numberAlpha)
        {
            FootX = footX;
            FootY = footY;
            Tilt = tilt;
            RestTilt = restTilt;
            Sx = sx;
            Sy = sy;
            CounterX = counterX;
            CounterY = counterY;
            RestCounterY = restCounterY;
            CounterScale = counterScale;
            SwayLeft = swayLeft;
            SwayRight = swayRight;
            RestSwayLeft = restSwayLeft;
            RestSwayRight = restSwayRight;
            Number = number;
            NumberAlpha = numberAlpha;
        }

        /// <summary>The bud's foot: the point its tilt and breath turn and squash about.</summary>
        public float FootX { get; }

        public float FootY { get; }

        /// <summary>The bud's tilt now and in the still picture (Time 0), degrees clockwise.</summary>
        public float Tilt { get; }

        public float RestTilt { get; }

        /// <summary>The bud's breath: its squash across and up (1 at rest).</summary>
        public float Sx { get; }

        public float Sy { get; }

        /// <summary>The counter's middle now, and its height in the still picture.</summary>
        public float CounterX { get; }

        public float CounterY { get; }

        public float RestCounterY { get; }

        /// <summary>The counter's scale now (a counted cube's bump; 1 at rest).</summary>
        public float CounterScale { get; }

        /// <summary>Each tail's sway now and in the still picture, degrees.</summary>
        public float SwayLeft { get; }

        public float SwayRight { get; }

        public float RestSwayLeft { get; }

        public float RestSwayRight { get; }

        /// <summary>The counter's number box now and its alpha (0 once it has burst).</summary>
        public Box Number { get; }

        public float NumberAlpha { get; }
    }

    /// <summary>What a <see cref="BudSprite"/> is.</summary>
    public enum BudSpriteKind
    {
        /// <summary>A four-pointed twinkle (<see cref="BudArt.DrawTwinkle"/>).</summary>
        Twinkle,

        /// <summary>A little heart (<see cref="BudArt.DrawHeartlet"/>).</summary>
        Heart,

        /// <summary>A plain round dot of its colour (a spark's glitter).</summary>
        Dot,
    }

    /// <summary>A small thing the host draws over the bud (<see cref="BudArt.MoteItems"/>, <see cref="BudArt.HeroOf"/>, <see cref="BudArt.SparkOf"/>).</summary>
    public readonly struct BudSprite
    {
        public BudSprite(BudSpriteKind kind, float x, float y, float r, float alpha, Rgba color)
        {
            Kind = kind;
            X = x;
            Y = y;
            R = r;
            Alpha = alpha;
            Color = color;
        }

        public BudSpriteKind Kind { get; }

        public float X { get; }

        public float Y { get; }

        /// <summary>Its size (the twinkle's arm, the heart's half width, the dot's radius).</summary>
        public float R { get; }

        public float Alpha { get; }

        /// <summary>The twinkle's or the dot's colour.</summary>
        public Rgba Color { get; }
    }

    /// <summary>
    /// What the bud's look leaves to its host (<see cref="BudArt.Draw"/>): the counter's number in the painter's letters and
    /// Bloom's stock frame with its contact shadow. Each is called at its place in the drawing's order.
    /// </summary>
    public interface IBudOverlay
    {
        /// <summary>The counter's number <paramref name="left"/> filling <paramref name="box"/> (the pods' cube count look) at <paramref name="alpha"/>.</summary>
        void Number(Box box, int left, float alpha);

        /// <summary>Bloom's stock frame standing in <paramref name="hero"/> on the soft contact shadow <paramref name="shadow"/>, at <paramref name="alpha"/>.</summary>
        void Hero(Box shadow, Box hero, float alpha);
    }

    /// <summary>
    /// The look of Bloom's closed bud, variant A (the owner's choice of 2026-12-24: «Большой бутон на листьях, Bloom
    /// появляется, искры оставляем. Но надо красивее нарисовать»): a plump glossy storybook bud with a soft halo, standing in a
    /// scalloped cushion of layered leaves (lying in the board's oblique view, a few blossoms tucked in) that hides the patch; the
    /// counter is a golden rosette with ribbon tails nested at the bud's foot, its beads the level's colours, and the counted
    /// cubes dive into it as glossy comets of their own colour. At zero the rosette pulses and bursts at Bloom's tap, the bud
    /// squashes, and its petals unfurl ring after ring into a lotus round a golden seed cup (each closed outline morphing into
    /// its open petal), hold, then let go and tumble away in a petal shower while the leaves draw back, the inner ones first,
    /// and a ring of light shows where the cubes come back. Drawn on a vector canvas (<see cref="IVectorCanvas"/>): the kit's raster
    /// on the phone and in Unity, Skia in the preview (its mock and <c>--bud-parity</c>); flat 2D drawing only, lit from the upper left.
    /// </summary>
    public static class BudArt
    {
        // The bud.
        private static readonly Rgba PetalLight = new Rgba(255, 226, 240);
        private static readonly Rgba PetalMid = new Rgba(252, 128, 188);
        private static readonly Rgba PetalDeep = new Rgba(214, 64, 146);
        private static readonly Rgba PetalLine = new Rgba(160, 38, 106);
        private static readonly Rgba BackLight = new Rgba(250, 170, 220);
        private static readonly Rgba BackMid = new Rgba(222, 104, 182);
        private static readonly Rgba BackDeep = new Rgba(170, 58, 148);
        private static readonly Rgba InnerLight = new Rgba(255, 244, 214);
        private static readonly Rgba InnerMid = new Rgba(255, 196, 214);

        // The leaves, from the shadowy floor of the cushion up to the bright leaves round the bud.
        private static readonly Rgba Floor = new Rgba(66, 146, 66);
        private static readonly Rgba FloorDeep = new Rgba(40, 108, 52);
        private static readonly Pal LeafLow = new Pal(new Rgba(150, 216, 98), new Rgba(98, 182, 72), new Rgba(58, 142, 58), new Rgba(36, 106, 48));
        private static readonly Pal LeafMid = new Pal(new Rgba(172, 226, 100), new Rgba(112, 194, 72), new Rgba(62, 148, 58), new Rgba(38, 112, 46));
        private static readonly Pal LeafTop = new Pal(new Rgba(218, 246, 136), new Rgba(152, 216, 82), new Rgba(84, 166, 60), new Rgba(48, 124, 46));

        // The ribbon and its knot (the counter).
        private static readonly Pal Ribbon = new Pal(new Rgba(255, 246, 206), new Rgba(255, 214, 104), new Rgba(232, 156, 52), new Rgba(170, 98, 30));
        private static readonly Rgba Cream = new Rgba(255, 252, 240);
        private static readonly Rgba CreamDeep = new Rgba(246, 226, 186);
        private static readonly Rgba Gold = new Rgba(255, 210, 80);
        private static readonly Rgba Warm = new Rgba(255, 236, 160);

        private static readonly VPoint LightDir = Norm(-0.55f, -0.84f);

        /// <summary>The counter's box (where the sparks fly to).</summary>
        public static Box CounterBox(BudFrame f)
        {
            Geo g = Layout(f);
            return Box.FromCenter(g.Mx, g.My, g.Mr * 2f, g.Mr * 2f);
        }

        /// <summary>
        /// The whole look for one frame on <paramref name="cv"/>: the leaf cushion, the bud, the sparks diving under its counter,
        /// the counter, Bloom and the opening's show. The counter's number and Bloom are the host's (<paramref name="overlay"/>):
        /// the number is the painter's text, called between what lies under it and what goes over it (only plain draws over
        /// it, so a raster split there and the number between composes exactly), and Bloom is the stock hero frame.
        /// </summary>
        public static void Draw(IVectorCanvas cv, BudFrame f, IBudOverlay overlay)
        {
            float q = f.Q;
            if (q >= 1f)
            {
                return;
            }

            Geo g = Layout(f);
            float t = q < 0f ? f.Time : 0f;

            if (f.Has(BudLayers.Bed))
            {
                Bed(cv, g, q, t);
            }

            if (q >= 0f && f.Has(BudLayers.Rays))
            {
                Rays(cv, g, q);
            }

            if (f.Has(BudLayers.Bud))
            {
                Bud(cv, g, q, t);
            }

            if (q < 0f && f.Has(BudLayers.Sparks))
            {
                // The sparks dive in under the counter, so no trail ever crosses the number.
                foreach (BudSpark s in f.Sparks)
                {
                    Spark(cv, g, s);
                }
            }

            Counter(cv, g, f, q, t, overlay);

            if (q < 0f)
            {
                if (f.Has(BudLayers.Motes))
                {
                    Motes(cv, g, t);
                }
            }
            else
            {
                if (f.Has(BudLayers.Show))
                {
                    Flash(cv, g, q);
                    Shower(cv, g, q);
                }

                Hero(cv, g, q, overlay, f.Has(BudLayers.HeroFx));
            }
        }

        /// <summary>
        /// The moving parts of <paramref name="f"/> (its <see cref="BudFrame.Time"/> and its opening's share): what a host that
        /// draws the closed bud from still pictures made at Time 0 turns, squashes and moves them by, and the number's place.
        /// </summary>
        public static BudPose PoseOf(BudFrame f)
        {
            Geo g = Layout(f);
            float q = f.Q;
            float t = q < 0f ? f.Time : 0f;
            (float tilt, float sx, float sy) = Breath(q, t);
            (float restTilt, float _, float _) = Breath(q, 0f);
            (float my, float scale, float alpha) = CounterPose(g, f, q, t);
            float restMy = CounterPose(g, f, q, 0f).My;
            float fr = g.Mr * scale * FaceShare;
            Box number = Box.FromCenter(g.Mx, my + (fr * 0.04f), fr * 1.82f, fr * 1.36f);
            float pop = q < 0f ? 0f : Smooth((q - 0.23f) / 0.08f);
            return new BudPose(g.Bx, g.By, tilt, restTilt, sx, sy, g.Mx, my, restMy, scale, TailSway(q, t, -1, pop), TailSway(q, t, 1, pop), TailSway(q, 0f, -1, pop), TailSway(q, 0f, 1, pop), number, alpha > 0.003f ? alpha : 0f);
        }

        /// <summary>The counter's flash as a spark lands (<paramref name="f"/>'s <see cref="BudFrame.SinceCount"/> under 0.35 s): a white ring's middle, radius, width and alpha, or null.</summary>
        public static (float X, float Y, float R, float Width, float Alpha)? CountFlash(BudFrame f)
        {
            if (f.Q >= 0f || f.SinceCount >= 0.35f)
            {
                return null;
            }

            Geo g = Layout(f);
            float my = CounterPose(g, f, f.Q, f.Time).My;
            float k = f.SinceCount / 0.35f;
            return (g.Mx, my, g.Mr * (1.15f + (0.6f * EaseOut(k))), g.C * 0.2f * (1f - k), 0.85f * (1f - k));
        }

        // ------------------------------------------------------------------------------------------------ geometry

        private readonly struct Pal
        {
            public Pal(Rgba light, Rgba mid, Rgba deep, Rgba line)
            {
                Light = light;
                Mid = mid;
                Deep = deep;
                Line = line;
            }

            public Rgba Light { get; }

            public Rgba Mid { get; }

            public Rgba Deep { get; }

            public Rgba Line { get; }
        }

        private sealed class Geo
        {
            public Box A;
            public float C;
            public float Cx, Cy;

            // The bud: its base, size.
            public float Bx, By, W, H;

            // The medallion (counter).
            public float Mx, My, Mr;

            // A row's height over a column's width: the board's oblique view squashes what lies flat on it.
            public float Ys;

            // Bloom's place (BudFrame.Room).
            public Box? Room;
        }

        /// <summary>
        /// The bud's width and height and its counter's radius on <paramref name="area"/> for cells of <paramref name="cell"/>. A
        /// patch under eight rows gives the bud up to 0.6 of a cell more height, its tip over the leaves' own overhang; the
        /// counter is at least <paramref name="counterLeast"/>, but no wider than the patch carries.
        /// </summary>
        public static (float W, float H, float Counter) SizeOf(Box area, float cell, float counterLeast)
        {
            float low = Clamp01((8f - (area.Height / cell)) / 4f);
            float h = (area.Height * 0.80f) + (low * cell * 0.6f);
            float w = Math.Min(area.Width * 0.62f, h * 0.70f);
            float least = Math.Min(counterLeast, Math.Min(area.Width, area.Height) * 0.32f);
            return (w, h, Math.Max(w * 0.30f, least));
        }

        private static Geo Layout(BudFrame f)
        {
            Box a = f.Area;
            float c = Math.Max(4f, f.Cell);
            var g = new Geo { A = a, C = c, Cx = a.CenterX, Cy = a.CenterY };
            (g.W, g.H, g.Mr) = SizeOf(a, c, f.CounterLeast);
            g.Room = f.Room;
            g.Bx = a.CenterX;
            g.By = a.Bottom - (a.Height * 0.13f);
            g.Mx = g.Bx;
            g.My = g.By - (g.H * 0.27f);
            g.Ys = f.RowPitch > 0f && f.Cell > 0f ? Math.Max(0.6f, Math.Min(1f, f.RowPitch / f.Cell)) : 0.88f;
            return g;
        }

        /// <summary>A point of the bud in its own units: u across (−0.5 … 0.5 of its width), v up (0 … 1 of its height).</summary>
        private static VPoint B(Geo g, float u, float v) => new VPoint(g.Bx + (u * g.W), g.By - (v * g.H));

        // ------------------------------------------------------------------------------------------------ the bed

        private struct Leaf
        {
            public VPoint Base, Tip;
            public float Hw, Bend, Round;
            public int Layer;
            public float Phase;
            public VPoint Out;
        }

        /// <summary>The cushion of leaves: a floor that covers the whole patch, a ring of low leaves round its edge (a few lying
        /// along it), a ring of lighter leaves inside, bright leaves at the bud's foot and a few blossoms, all lying in the board's
        /// oblique view. At the opening the leaves draw back outwards, the inner ones first, each swelling a touch and shrinking
        /// away with a little turn, while a soft hole opens in the floor from the middle with a ring of light at its edge.</summary>
        private static void Bed(IVectorCanvas cv, Geo g, float q, float t)
        {
            float inner = q < 0f ? 0f : Clamp01((q - 0.47f) / 0.2f);
            float outer = q < 0f ? 0f : Clamp01((q - 0.53f) / 0.19f);
            float hole = q < 0f ? 0f : Clamp01((q - 0.52f) / 0.22f);
            if (outer >= 1f && hole >= 1f)
            {
                return;
            }

            float c = g.C;
            Box a = g.A;
            (List<VPoint> centers, List<VPoint> normals, float r) = Scallops(g);
            var big = new Box(a.Left - (c * 2f), a.Top - (c * 2f), a.Right + (c * 2f), a.Bottom + (c * 2f));

            // The floor: the union of the scallop circles and the patch, so every cube is hidden.
            VPath floor = FloorPath(a, centers, r, c);
            float holeR = EaseInOut(hole) * a.Width * 1.25f;
            if (hole < 1f)
            {
                cv.SaveLayer();
                {
                    var shadow = Fill(K(new Rgba(40, 30, 20), 0.28f));
                    shadow.Blurred(VBlur.Normal, c * 0.22f);
                    cv.Save();
                    cv.Translate(c * 0.06f, c * 0.18f);
                    cv.DrawPath(floor, shadow);
                    cv.Restore();
                }

                {
                    var shader = VGradient.RadialOf(new VPoint(g.Cx - (a.Width * 0.2f), g.Cy - (a.Height * 0.25f)), a.Width * 0.9f, new[] { K(Floor), K(FloorDeep) }, null);
                    var paint = VPaint.Gradient(shader);
                    cv.DrawPath(floor, paint);
                }

                {
                    var rim = Stroke(K(LeafLow.Line, 0.4f), c * 0.05f);
                    cv.DrawPath(floor, rim);
                }

                if (hole > 0f)
                {
                    // A soft hole opening from the middle outwards, lying flat in the board's view.
                    cv.Save();
                    cv.Scale(1f, g.Ys, g.Cx, g.Cy);
                    var shader = VGradient.RadialOf(new VPoint(g.Cx, g.Cy), Math.Max(1f, holeR), new[] { new Rgba(0, 0, 0, 255), new Rgba(0, 0, 0, 255), new Rgba(0, 0, 0, 0) }, new[] { 0f, 0.72f, 1f });
                    var cut = VPaint.Gradient(shader).In(VBlend.DstOut);
                    cv.DrawRect(new Box(big.Left, big.Top - (a.Height * 0.3f), big.Right, big.Bottom + (a.Height * 0.3f)), cut);
                    cv.Restore();
                }

                cv.Restore();
            }

            // The leaves, ring by ring, the farther (upper) ones first.
            List<Leaf> leaves = Leaves(g, centers, normals, r);
            float maxD = (float)Math.Sqrt((a.Width * a.Width * 0.25f) + (a.Height * a.Height * 0.25f));
            for (int layer = 0; layer < 3; layer++)
            {
                var ring = new List<Leaf>();
                foreach (Leaf l in leaves)
                {
                    if (l.Layer == layer)
                    {
                        ring.Add(l);
                    }
                }

                ring.Sort((x, y) => Math.Max(x.Tip.Y, x.Base.Y).CompareTo(Math.Max(y.Tip.Y, y.Base.Y)));
                Pal pal = layer == 0 ? LeafLow : layer == 1 ? LeafMid : LeafTop;
                float part = layer == 0 ? outer : inner;
                foreach (Leaf l in ring)
                {
                    int id = (int)(l.Phase * 100f);

                    // The idle rustle: a turn of a degree or two about the leaf's base.
                    float rustle = (float)Math.Sin((t * 1.7f) + l.Phase) * (layer == 0 ? 1.2f : 2.0f);
                    float alpha = 1f, dx = 0f, dy = 0f, spin = 0f, scale = 1f;
                    VPoint pivot = l.Base;
                    if (part > 0f)
                    {
                        // Drawing back: the nearer the middle, the sooner; a swell, then shrinking towards its outer end.
                        float dist = (float)Math.Sqrt(((l.Tip.X - g.Cx) * (l.Tip.X - g.Cx)) + ((l.Tip.Y - g.Cy) * (l.Tip.Y - g.Cy))) / maxD;
                        float delay = (0.3f * Clamp01(dist)) + (Hash(id, 63) * 0.1f);
                        float k = Clamp01((part - delay) / 0.6f);
                        float swell = 1f + (0.1f * Bell(k, 0f, 0.18f, 0.4f));
                        scale = swell * (1f - Smooth((k - 0.1f) / 0.7f));
                        spin = (Hash(id, 61) - 0.5f) * 40f * Smooth(k);
                        float push = c * 0.6f * Smooth(k);
                        dx = l.Out.X * push;
                        dy = l.Out.Y * push;
                        alpha = 1f - Smooth((k - 0.75f) / 0.25f);
                        pivot = l.Tip;
                    }

                    if (alpha <= 0.003f || scale <= 0.02f)
                    {
                        continue;
                    }

                    cv.Save();
                    cv.Translate(dx, dy);

                    // Lying in the board's oblique view: squashed up and down about its base.
                    cv.Scale(1f, g.Ys, l.Base.X, l.Base.Y);
                    cv.Rotate(rustle + spin, pivot.X, pivot.Y);
                    if (scale != 1f)
                    {
                        cv.Scale(scale, scale, pivot.X, pivot.Y);
                    }

                    float tone = Hash(id, 67);
                    Pal lp = layer == 0 ? Shade(pal, LeafMid, tone * 0.5f) : layer == 1 ? Shade(pal, LeafTop, tone * 0.35f) : pal;
                    LeafShape(cv, l.Base, l.Tip, l.Hw, l.Bend, l.Round, lp, c, alpha, layer == 0 ? 0.8f : 1f);
                    cv.Restore();
                }

                if (layer == 1)
                {
                    Blossoms(cv, g, q, t);
                }
            }

            // Dew drops resting on the leaves, catching the light now and then.
            float dew = 1f - Smooth(inner / 0.3f);
            if (dew > 0f)
            {
                Dew(cv, a.Left + (a.Width * 0.15f), a.Top + (a.Height * 0.3f), c * 0.34f, c, dew, t, 0);
                Dew(cv, a.Right - (a.Width * 0.12f), a.Top + (a.Height * 0.56f), c * 0.28f, c, dew, t, 1);
                Dew(cv, a.Left + (a.Width * 0.2f), a.Bottom - (a.Height * 0.2f), c * 0.24f, c, dew, t, 2);
                Dew(cv, a.Right - (a.Width * 0.3f), a.Top + (a.Height * 0.12f), c * 0.22f, c, dew, t, 3);
            }

            // Soft light: the sun warm and yellow-green on the upper left of the cushion, its edges sinking into a light shade.
            float sun = 1f - Smooth(Math.Max(inner, hole) / 0.4f);
            if (sun > 0f)
            {
                cv.Save();
                cv.ClipPath(floor);
                {
                    var shader = VGradient.RadialOf(new VPoint(a.Left + (a.Width * 0.16f), a.Top + (a.Height * 0.1f)), a.Width * 0.9f, new[] { K(new Rgba(236, 255, 150), 0.42f * sun), K(new Rgba(236, 255, 150), 0.12f * sun), K(new Rgba(236, 255, 150), 0f) }, new[] { 0f, 0.45f, 1f });
                    var paint = VPaint.Gradient(shader).In(VBlend.Screen);
                    cv.DrawRect(big, paint);
                }

                {
                    var shader = VGradient.RadialOf(new VPoint(g.Cx - (c * 0.8f), g.Cy - (c * 0.8f)), a.Width * 0.82f, new[] { K(FloorDeep, 0f), K(FloorDeep, 0f), K(FloorDeep, 0.26f * sun) }, new[] { 0f, 0.66f, 1f });
                    var paint = VPaint.Gradient(shader);
                    cv.DrawRect(big, paint);
                }

                cv.Restore();
            }

            // The ring of light at the edge of the clearing: where the playable cubes come back.
            if (hole > 0f && hole < 1f)
            {
                float ra = (float)Math.Sin(hole * Math.PI);
                cv.Save();
                cv.ClipPath(floor);
                cv.Scale(1f, g.Ys, g.Cx, g.Cy);
                VPaint ring = Stroke(K(new Rgba(255, 250, 214), 0.55f * ra), c * 0.3f);
                ring.Blurred(VBlur.Normal, c * 0.16f);
                cv.DrawCircle(g.Cx, g.Cy, holeR * 0.86f, ring);
                VPaint core = Stroke(K(Rgba.White, 0.45f * ra), c * 0.07f);
                core.Blurred(VBlur.Normal, c * 0.04f);
                cv.DrawCircle(g.Cx, g.Cy, holeR * 0.86f, core);
                cv.Restore();
            }
        }

        /// <summary>Three small blossoms tucked into the cushion as colour accents: they nod, and pop off as the leaves part.</summary>
        private static void Blossoms(IVectorCanvas cv, Geo g, float q, float t)
        {
            float c = g.C;
            Box a = g.A;
            (float X, float Y, float R, bool Lilac)[] spots =
            {
                (a.Left + (c * 1.2f), a.Top + (c * 1.3f), 0.72f, false),
                (a.Right - (c * 1.1f), a.Top + (c * 1.0f), 0.56f, true),
                (a.Left + (c * 0.9f), a.Bottom - (c * 3.4f), 0.6f, true),
            };

            // On a low patch the third one would lie on the first.
            int blossoms = a.Height < c * 7f ? 2 : spots.Length;
            for (int i = 0; i < blossoms; i++)
            {
                var s = spots[i];
                float sway = (float)Math.Sin((t * 1.3f) + (i * 1.7f)) * 6f;
                float pop = q < 0f ? 0f : Clamp01((q - (0.47f + (0.03f * i))) / 0.14f);
                float sc = pop < 0.3f ? 1f + (0.25f * (float)Math.Sin(pop / 0.3f * Math.PI * 0.5f)) : 1.25f * (1f - EaseInOut((pop - 0.3f) / 0.7f));
                if (sc <= 0.02f)
                {
                    continue;
                }

                cv.Save();
                cv.Scale(1f, g.Ys, s.X, s.Y);
                Blossom(cv, s.X, s.Y - (pop * c * 0.6f), c * s.R * sc, (i * 37f) + sway + (pop * 160f), s.Lilac ? BlossomLilac : BlossomBlush, c);
                cv.Restore();
            }
        }

        private static readonly Pal BlossomBlush = new Pal(new Rgba(255, 250, 252), new Rgba(255, 208, 230), new Rgba(244, 140, 190), new Rgba(190, 64, 124));
        private static readonly Pal BlossomLilac = new Pal(new Rgba(250, 242, 255), new Rgba(222, 192, 250), new Rgba(172, 128, 228), new Rgba(108, 66, 168));

        /// <summary>A small five-petalled blossom: round glossy petals and a golden middle.</summary>
        private static void Blossom(IVectorCanvas cv, float x, float y, float r, float rot, Pal tone, float c)
        {
            {
                var sh = Fill(K(new Rgba(20, 60, 30), 0.38f));
                sh.Blurred(VBlur.Normal, r * 0.2f);
                cv.DrawCircle(x + (r * 0.12f), y + (r * 0.25f), r * 0.95f, sh);
            }

            for (int k = 0; k < 5; k++)
            {
                double ang = (rot * Math.PI / 180.0) + (k * Math.PI * 2.0 / 5.0);
                float px = x + ((float)Math.Cos(ang) * r * 0.5f), py = y + ((float)Math.Sin(ang) * r * 0.5f);
                float pr = r * 0.5f;
                {
                    var shader = VGradient.RadialOf(new VPoint(px + (LightDir.X * pr * 0.45f), py + (LightDir.Y * pr * 0.45f)), pr * 1.5f, new[] { K(tone.Light), K(tone.Mid), K(tone.Deep) }, new[] { 0f, 0.5f, 1f });
                    var paint = VPaint.Gradient(shader);
                    cv.DrawCircle(px, py, pr, paint);
                }

                VPaint line = Stroke(K(tone.Line), Math.Max(1f, c * 0.055f));
                cv.DrawCircle(px, py, pr, line);
            }

            float cr = r * 0.3f;
            {
                var shader = VGradient.RadialOf(new VPoint(x - (cr * 0.3f), y - (cr * 0.35f)), cr * 1.3f, new[] { K(new Rgba(255, 250, 200)), K(Gold), K(new Rgba(232, 150, 40)) }, new[] { 0f, 0.5f, 1f });
                var paint = VPaint.Gradient(shader);
                cv.DrawCircle(x, y, cr, paint);
            }

            {
                VPaint line = Stroke(K(new Rgba(196, 110, 30)), Math.Max(1f, c * 0.045f));
                cv.DrawCircle(x, y, cr, line);
            }

            var hl = Fill(K(Rgba.White, 0.9f));
            cv.DrawCircle(x - (cr * 0.35f), y - (cr * 0.35f), cr * 0.3f, hl);
        }

        /// <summary>The circles along the patch's edge whose union (with the patch) is the cushion's scalloped outline: at
        /// most about 0.4 of a cell outside the patch, and never a dip inside it.</summary>
        private static (List<VPoint> Centers, List<VPoint> Normals, float R) Scallops(Geo g)
        {
            Box a = g.A;
            float c = g.C;
            float r = c * 1.30f;
            float d = c * 0.93f;
            var centers = new List<VPoint>();
            var normals = new List<VPoint>();
            float l = a.Left + d, rt = a.Right - d, tp = a.Top + d, bt = a.Bottom - d;
            void Edge(float x0, float y0, float x1, float y1, float nx, float ny)
            {
                float len = (float)Math.Sqrt(((x1 - x0) * (x1 - x0)) + ((y1 - y0) * (y1 - y0)));
                int n = Math.Max(1, (int)Math.Ceiling(len / (c * 1.55f)));
                for (int i = 0; i < n; i++)
                {
                    float k = (float)i / n;
                    centers.Add(new VPoint(x0 + ((x1 - x0) * k), y0 + ((y1 - y0) * k)));
                    normals.Add(new VPoint(nx, ny));
                }
            }

            Edge(l, tp, rt, tp, 0f, -1f);
            Edge(rt, tp, rt, bt, 1f, 0f);
            Edge(rt, bt, l, bt, 0f, 1f);
            Edge(l, bt, l, tp, -1f, 0f);

            // The corners point diagonally.
            for (int i = 0; i < centers.Count; i++)
            {
                VPoint p = centers[i];
                bool cornerX = Math.Abs(p.X - l) < 1f || Math.Abs(p.X - rt) < 1f;
                bool cornerY = Math.Abs(p.Y - tp) < 1f || Math.Abs(p.Y - bt) < 1f;
                if (cornerX && cornerY)
                {
                    normals[i] = Norm(p.X < g.Cx ? -1f : 1f, p.Y < g.Cy ? -1f : 1f);
                }
            }

            return (centers, normals, r);
        }

        /// <summary>Each scallop's radius: uneven, so the cushion's edge undulates (0.1 to 0.4 of a cell outside the patch).</summary>
        private static float ScallopR(int i, float c) => c * (1.24f + (0.12f * Hash(i, 81)));

        // The last few cushions' outlines (a level may have several buds; pictures are drawn on several threads).
        private static readonly List<(Box Area, float C, VPath Path)> FloorCache = new List<(Box Area, float C, VPath Path)>();

        /// <summary>The cushion's outline (cached for the patch: the union of its circles is the same every frame).</summary>
        private static VPath FloorPath(Box a, List<VPoint> centers, float r, float c)
        {
            lock (FloorCache)
            {
                foreach ((Box Area, float C, VPath Path) fc in FloorCache)
                {
                    if (fc.Area.Left == a.Left && fc.Area.Top == a.Top && fc.Area.Right == a.Right && fc.Area.Bottom == a.Bottom && fc.C == c)
                    {
                        return fc.Path;
                    }
                }
            }

            VPath path = new VPath().AddRoundRect(new Box(a.Left - (c * 0.04f), a.Top - (c * 0.04f), a.Right + (c * 0.04f), a.Bottom + (c * 0.04f)), c * 0.25f, c * 0.25f);
            for (int i = 0; i < centers.Count; i++)
            {
                VPoint p = centers[i];
                path = VPath.Union(path, new VPath().AddCircle(p.X, p.Y, ScallopR(i, c)));
            }

            lock (FloorCache)
            {
                FloorCache.Add((a, c, path));
                if (FloorCache.Count > 8)
                {
                    FloorCache.RemoveAt(0);
                }
            }

            return path;
        }

        private static List<Leaf> Leaves(Geo g, List<VPoint> centers, List<VPoint> normals, float r)
        {
            float c = g.C;
            Box a = g.A;
            var list = new List<Leaf>();

            // Layer 0: the low dark leaves, one in each scallop, pointing out.
            for (int i = 0; i < centers.Count; i++)
            {
                VPoint p = centers[i];
                VPoint radial = Norm(p.X - g.Cx, (p.Y - g.Cy) * 1.1f);
                VPoint n = Norm((normals[i].X * 0.7f) + (radial.X * 0.3f), (normals[i].Y * 0.7f) + (radial.Y * 0.3f));
                n = RotateAbout(n, new VPoint(0f, 0f), (Hash(i, 17) - 0.5f) * 34f);
                float reach = ScallopR(i, c) * (0.98f + (0.06f * Hash(i, 19)));
                var tip = new VPoint(p.X + (n.X * reach), p.Y + (n.Y * reach));
                var bas = new VPoint(p.X - (n.X * c * 1.7f), p.Y - (n.Y * c * 1.7f));
                list.Add(new Leaf { Base = bas, Tip = tip, Hw = c * (0.95f + (0.2f * Hash(i, 3))), Bend = (Hash(i, 7) - 0.5f) * 0.3f, Round = 0.08f + (0.22f * Hash(i, 15)), Layer = 0, Phase = Hash(i, 11) * 6.28f, Out = radial });
            }

            // A few low leaves lying along the edge at irregular spots, breaking the scallops' even rhythm.
            float[] along = { 0.04f, 0.19f, 0.33f, 0.47f, 0.61f, 0.79f, 0.9f };
            float per = 2f * (a.Width + a.Height);
            for (int i = 0; i < along.Length; i++)
            {
                float d = along[i] * per;
                VPoint pt, n, tg;

                // On a small patch these leaves would reach far past a corner: kept a leaf's length inside their edge.
                if (Math.Min(a.Width, a.Height) < c * 9f)
                {
                    d = OffCorners(d, a, c * 1.5f);
                }

                if (d < a.Width)
                {
                    pt = new VPoint(a.Left + d, a.Top);
                    n = new VPoint(0f, -1f);
                    tg = new VPoint(1f, 0f);
                }
                else if (d < a.Width + a.Height)
                {
                    pt = new VPoint(a.Right, a.Top + (d - a.Width));
                    n = new VPoint(1f, 0f);
                    tg = new VPoint(0f, 1f);
                }
                else if (d < (2f * a.Width) + a.Height)
                {
                    pt = new VPoint(a.Right - (d - a.Width - a.Height), a.Bottom);
                    n = new VPoint(0f, 1f);
                    tg = new VPoint(-1f, 0f);
                }
                else
                {
                    pt = new VPoint(a.Left, a.Bottom - (d - (2f * a.Width) - a.Height));
                    n = new VPoint(-1f, 0f);
                    tg = new VPoint(0f, -1f);
                }

                float dir = i % 2 == 0 ? 1f : -1f;
                float reach = c * (0.22f + (0.14f * Hash(i, 71)));
                var bas = new VPoint(pt.X - (n.X * c * 1.1f) - (tg.X * dir * c * 1.4f), pt.Y - (n.Y * c * 1.1f) - (tg.Y * dir * c * 1.4f));
                var tip = new VPoint(pt.X + (n.X * reach) + (tg.X * dir * c * 1.0f), pt.Y + (n.Y * reach) + (tg.Y * dir * c * 1.0f));
                list.Add(new Leaf { Base = bas, Tip = tip, Hw = c * (0.72f + (0.16f * Hash(i, 73))), Bend = dir * 0.12f, Round = 0.3f, Layer = 0, Phase = 3.1f + (Hash(i, 75) * 3f), Out = n });
            }

            // Layer 1: lighter leaves radiating from the middle, reaching about two thirds of the way to the edge.
            int m = 13;
            for (int i = 0; i < m; i++)
            {
                double ang = ((i + 0.5) * Math.PI * 2.0 / m) - (Math.PI / 2.0);
                float ux = (float)Math.Cos(ang), uy = (float)Math.Sin(ang);
                float edge = Math.Min((a.Width * 0.5f) / Math.Max(0.01f, Math.Abs(ux)), (a.Height * 0.5f) / Math.Max(0.01f, Math.Abs(uy)));
                float reach = (edge - (c * 0.9f)) * (0.86f + (0.1f * Hash(i, 5)));
                var bas = new VPoint(g.Cx + (ux * c * 0.8f), g.Cy + (uy * c * 0.8f));
                var tip = new VPoint(g.Cx + (ux * reach), g.Cy + (uy * reach));
                list.Add(new Leaf { Base = bas, Tip = tip, Hw = c * 1.25f, Bend = (Hash(i, 9) - 0.5f) * 0.3f, Round = 0.25f, Layer = 1, Phase = Hash(i, 13) * 6.28f, Out = new VPoint(ux, uy) });
            }

            // Layer 2: the bright leaves at the bud's foot, fanning out low on both sides.
            float fy = g.By + (c * 0.15f);
            void Front(float bx, float tx, float ty, float hw, float bend, int i)
            {
                var bas = new VPoint(bx, fy);
                var tip = new VPoint(tx, ty);
                list.Add(new Leaf { Base = bas, Tip = tip, Hw = hw, Bend = bend, Round = 0.15f, Layer = 2, Phase = i * 1.9f, Out = Norm(tx - bx, (ty - fy) + (c * 0.5f)) });
            }

            Front(g.Bx - (c * 0.4f), g.Bx - (g.W * 0.80f), g.By - (g.H * 0.26f), c * 0.95f, 0.14f, 3);
            Front(g.Bx + (c * 0.4f), g.Bx + (g.W * 0.82f), g.By - (g.H * 0.24f), c * 0.95f, -0.14f, 4);
            Front(g.Bx - (c * 0.3f), g.Bx - (g.W * 0.86f), g.By + (c * 0.45f), c * 1.15f, -0.12f, 1);
            Front(g.Bx + (c * 0.3f), g.Bx + (g.W * 0.88f), g.By + (c * 0.40f), c * 1.15f, 0.12f, 2);
            return list;
        }

        /// <summary>The place <paramref name="d"/> along the patch's outline (clockwise from its top left) kept <paramref name="room"/> from the ends of its edge.</summary>
        private static float OffCorners(float d, Box a, float room)
        {
            float from = 0f;
            for (int edge = 0; edge < 4; edge++)
            {
                float length = edge % 2 == 0 ? a.Width : a.Height;
                if (d < from + length || edge == 3)
                {
                    float r = Math.Min(room, length * 0.5f);
                    return Math.Max(from + r, Math.Min(from + length - r, d));
                }

                from += length;
            }

            return d;
        }

        /// <summary>One of the bud's bright top leaves on its own, from its base to its tip, for another look of Bloom's (<paramref name="c"/> its shades' unit).</summary>
        public static void OneLeaf(IVectorCanvas cv, VPoint from, VPoint tip, float halfWidth, float bend, float c) =>
            LeafShape(cv, from, tip, halfWidth, bend, 0.35f, LeafTop, c, 1f, 0.8f);

        /// <summary>A leaf from its base to its tip, shaded in the game's light: a soft shadow under it, the lit half lighter,
        /// the far half folded into shade, a crease of a vein, a glossy streak and a rim in a deeper green.</summary>
        private static void LeafShape(IVectorCanvas cv, VPoint b, VPoint tp, float hw, float bend, float round, Pal pal, float c, float alpha, float gloss)
        {
            float dx = tp.X - b.X, dy = tp.Y - b.Y;
            float len = Math.Max(1f, (float)Math.Sqrt((dx * dx) + (dy * dy)));
            float ux = dx / len, uy = dy / len, px = -uy, py = ux;
            float bl = bend * len;
            VPoint P(float along, float side) => new VPoint(b.X + (ux * along * len) + (px * side), b.Y + (uy * along * len) + (py * side));

            var path = new VPath();
            path.MoveTo(b);
            VPoint r1 = P(0.10f, (hw * 1.25f) + (bl * 0.5f)), r2 = P(0.78f - (round * 0.12f), (hw * (0.85f + (round * 0.45f))) + (bl * 0.9f));
            VPoint l1 = P(0.10f, (-hw * 1.25f) + (bl * 0.5f)), l2 = P(0.78f - (round * 0.12f), (-hw * (0.85f + (round * 0.45f))) + (bl * 0.9f));
            VPoint tip = P(1f, bl * 0.6f);
            path.CubicTo(r1, r2, tip);
            path.CubicTo(l2, l1, b);
            path.Close();

            bool layer = alpha < 0.999f;
            if (layer)
            {
                cv.SaveLayer(Clamp01(alpha));
            }

            // The shadow it casts on what lies under it.
            {
                var sh = Fill(K(new Rgba(10, 40, 20), 0.42f));
                sh.Blurred(VBlur.Normal, c * 0.16f);
                cv.Save();
                cv.Translate(c * 0.08f, c * 0.16f);
                cv.DrawPath(path, sh);
                cv.Restore();
            }

            // The body in the light from the upper left.
            VPoint mid = P(0.5f, bl * 0.5f);
            float span = (len * 0.55f) + hw;
            {
                var shader = VGradient.Linear(
                    new VPoint(mid.X + (LightDir.X * span), mid.Y + (LightDir.Y * span)),
                    new VPoint(mid.X - (LightDir.X * span), mid.Y - (LightDir.Y * span)),
                    new[] { K(pal.Light), K(pal.Mid), K(pal.Deep) },
                    new[] { 0.12f, 0.5f, 0.95f });
                var fill = VPaint.Gradient(shader);
                cv.DrawPath(path, fill);
            }

            cv.Save();
            cv.ClipPath(path);

            // The base sits in the shade of the leaves over it.
            {
                var shader = VGradient.Linear(b, P(0.55f, 0f), new[] { K(pal.Line, 0.55f), K(pal.Line, 0f) }, null);
                var occ = VPaint.Gradient(shader);
                cv.DrawPath(path, occ);
            }

            // The half turned away from the light, folded into shade along the vein.
            float side = (px * LightDir.X) + (py * LightDir.Y) > 0f ? -1f : 1f;
            {
                var fold = new VPath();
                fold.MoveTo(b);
                VPoint f1 = side > 0f ? r1 : l1, f2 = side > 0f ? r2 : l2;
                fold.CubicTo(f1, f2, tip);
                fold.CubicTo(P(0.7f, bl * 0.75f), P(0.3f, bl * 0.35f), b);
                fold.Close();
                var fp = Fill(K(pal.Deep, 0.38f));
                cv.DrawPath(fold, fp);
            }

            // The vein: a crease, dark on its shaded side, light on its lit side.
            {
                var vein = new VPath();
                vein.MoveTo(P(0.06f, 0f));
                vein.QuadTo(P(0.5f, bl * 0.62f), P(0.92f, bl * 0.6f));
                VPaint dark = Stroke(K(pal.Line, 0.45f), Math.Max(1f, c * 0.06f));
                cv.DrawPath(vein, dark);
                cv.Save();
                cv.Translate(-side * px * c * 0.05f, -side * py * c * 0.05f);
                VPaint lit = Stroke(K(pal.Light, 0.55f), Math.Max(0.8f, c * 0.04f));
                cv.DrawPath(vein, lit);
                cv.Restore();
            }

            // Side veins, faint.
            for (int i = 1; i <= 3; i++)
            {
                float k = 0.18f + (i * 0.17f);
                foreach (float s in new[] { -1f, 1f })
                {
                    var sv = new VPath();
                    VPoint o = P(k, bl * k * 0.9f);
                    sv.MoveTo(o);
                    sv.QuadTo(P(k + 0.08f, (bl * k) + (s * hw * 0.45f)), P(k + 0.2f, (bl * k) + (s * hw * 0.8f)));
                    VPaint vp = Stroke(K(pal.Line, 0.16f), Math.Max(0.6f, c * 0.035f));
                    cv.DrawPath(sv, vp);
                }
            }

            // The gloss on the lit half.
            if (gloss > 0f)
            {
                var streak = new VPath();
                streak.MoveTo(P(0.22f, (-side * hw * 0.42f) + (bl * 0.25f)));
                streak.QuadTo(P(0.45f, (-side * hw * 0.62f) + (bl * 0.45f)), P(0.66f, (-side * hw * 0.42f) + (bl * 0.62f)));
                VPaint sp = Stroke(K(Rgba.White, 0.42f * gloss), Math.Max(1f, hw * 0.16f));
                sp.Blurred(VBlur.Normal, c * 0.05f);
                cv.DrawPath(streak, sp);
            }

            cv.Restore();

            {
                VPaint edge = Stroke(K(pal.Line), Math.Max(1f, c * 0.075f));
                cv.DrawPath(path, edge);
            }

            if (layer)
            {
                cv.Restore();
            }
        }

        /// <summary>A drop of dew: clear water on a leaf, its shadow, the light passing through it and a bright glint that
        /// flares now and then.</summary>
        private static void Dew(IVectorCanvas cv, float x, float y, float r, float c, float alpha, float t, int i)
        {
            {
                var sh = Fill(K(new Rgba(16, 60, 30), 0.38f * alpha));
                sh.Blurred(VBlur.Normal, r * 0.3f);
                cv.DrawOval(new Box(x - (r * 0.85f), y + (r * 0.05f), x + (r * 1.1f), y + (r * 1.25f)), sh);
            }

            var oval = new Box(x - r, y - (r * 0.86f), x + r, y + (r * 0.86f));
            {
                var shader = VGradient.RadialOf(new VPoint(x + (r * 0.3f), y + (r * 0.4f)), r * 1.4f, new[] { K(new Rgba(236, 255, 220), 0.95f * alpha), K(new Rgba(160, 226, 146), 0.6f * alpha), K(new Rgba(40, 110, 60), 0.72f * alpha) }, new[] { 0f, 0.5f, 1f });
                var paint = VPaint.Gradient(shader);
                cv.DrawOval(oval, paint);
            }

            {
                VPaint edge = Stroke(K(new Rgba(30, 100, 50), 0.65f * alpha), Math.Max(0.8f, r * 0.1f));
                cv.DrawOval(oval, edge);
            }

            {
                var hl = Fill(K(Rgba.White, 0.95f * alpha));
                cv.DrawOval(new Box(x - (r * 0.62f), y - (r * 0.6f), x - (r * 0.12f), y - (r * 0.24f)), hl);
            }

            {
                var hl = Fill(K(Rgba.White, 0.7f * alpha));
                cv.DrawCircle(x + (r * 0.45f), y + (r * 0.42f), r * 0.12f, hl);
            }

            // The glint: a twinkle flaring on the drop now and then, each drop at its own moment.
            float period = 3.2f + (i * 0.7f);
            float ph = ((((t + (i * 1.13f)) % period) + period) % period) / 0.5f;
            if (ph < 1f)
            {
                Twinkle(cv, x - (r * 0.4f), y - (r * 0.45f), r * 1.3f * (float)Math.Sin(ph * Math.PI), alpha, Rgba.White);
            }
        }

        // ------------------------------------------------------------------------------------------------ the bud

        // The petals, back to front. Closed, only the outer pair and the two front halves show: the plump teardrop. Opening,
        // each turns from its closed pose into its place in an open lotus (its outline morphing as it turns), ring after ring:
        // the front halves fall towards the viewer, the outer pair opens sideways, the inner rings rise round a golden heart.
        private enum PK
        {
            TallL,
            TallR,
            OuterL,
            OuterR,
            MidL,
            MidR,
            CupL,
            CupR,
            FrontL,
            FrontR,
        }

        private static readonly PK[] BackPetals = { PK.TallL, PK.TallR, PK.OuterL, PK.OuterR, PK.MidL, PK.MidR };
        private static readonly PK[] FrontPetals = { PK.CupL, PK.CupR, PK.FrontL, PK.FrontR };

        // The open lotus's tones: cream at the root, blush at the tip, a raspberry line.
        private static readonly Tone ToneTall = new Tone(new Rgba(250, 214, 230), new Rgba(240, 140, 192), new Rgba(210, 64, 142), new Rgba(150, 32, 102));
        private static readonly Tone ToneOuter = new Tone(new Rgba(255, 230, 238), new Rgba(252, 160, 204), new Rgba(230, 76, 152), new Rgba(160, 38, 106));
        private static readonly Tone ToneMid = new Tone(new Rgba(255, 242, 240), new Rgba(255, 184, 214), new Rgba(240, 92, 162), new Rgba(166, 40, 108));
        private static readonly Tone ToneCup = new Tone(new Rgba(255, 250, 242), new Rgba(255, 204, 224), new Rgba(246, 112, 172), new Rgba(172, 44, 112));

        private readonly struct Tone
        {
            public Tone(Rgba root, Rgba mid, Rgba tip, Rgba line)
            {
                Root = root;
                Mid = mid;
                Tip = tip;
                Line = line;
            }

            public Rgba Root { get; }

            public Rgba Mid { get; }

            public Rgba Tip { get; }

            public Rgba Line { get; }
        }

        /// <summary>A petal's pose: its base on the screen, its turn (degrees from straight up, clockwise) and its outline in its
        /// own frame (13 points, four cubics: base, the left side, the tip, the right side, back to the base; y up is negative).</summary>
        private struct Pose
        {
            public VPoint Base;
            public float Ang;
            public VPoint[] P;
        }

        private static bool Hidden(PK k) => k == PK.TallL || k == PK.TallR || k == PK.MidL || k == PK.MidR || k == PK.CupL || k == PK.CupR;

        private static bool IsLeft(PK k) => k == PK.TallL || k == PK.OuterL || k == PK.MidL || k == PK.CupL || k == PK.FrontL;

        private static Tone ToneOf(PK k) => k switch
        {
            PK.TallL or PK.TallR => ToneTall,
            PK.OuterL or PK.OuterR => ToneOuter,
            PK.CupL or PK.CupR => ToneCup,
            _ => ToneMid,
        };

        /// <summary>When a petal starts to open and how long it takes (shares of the opening): the front halves first, the
        /// little cup round the heart last.</summary>
        private static (float Start, float Dur, float Leave) Timing(PK k) => k switch
        {
            PK.FrontL or PK.FrontR => (0.35f, 0.15f, 0.575f),
            PK.OuterL or PK.OuterR => (0.37f, 0.15f, 0.59f),
            PK.MidL or PK.MidR => (0.385f, 0.15f, 0.6f),
            PK.TallL or PK.TallR => (0.40f, 0.15f, 0.61f),
            _ => (0.415f, 0.14f, 0.6f),
        };

        private static VPath BodyPath(Geo g)
        {
            var path = new VPath();
            path.MoveTo(B(g, 0f, 0f));
            path.CubicTo(B(g, 0.34f, 0f), B(g, 0.52f, 0.16f), B(g, 0.5f, 0.40f));
            path.CubicTo(B(g, 0.48f, 0.66f), B(g, 0.2f, 0.84f), B(g, 0.03f, 1f));
            path.CubicTo(B(g, -0.18f, 0.84f), B(g, -0.48f, 0.66f), B(g, -0.5f, 0.40f));
            path.CubicTo(B(g, -0.52f, 0.16f), B(g, -0.34f, 0f), B(g, 0f, 0f));
            path.Close();
            return path;
        }

        /// <summary>The closed pose of a petal: the storybook bud's own outlines (the front halves and the outer pair), or a
        /// petal tucked inside it.</summary>
        private static Pose ClosedPose(Geo g, PK k)
        {
            VPoint[] s;
            switch (k)
            {
                case PK.FrontL:
                    s = Join(
                        new[] { B(g, 0f, 0f), B(g, -0.34f, 0f), B(g, -0.52f, 0.16f), B(g, -0.5f, 0.40f), B(g, -0.48f, 0.66f), B(g, -0.18f, 0.84f), B(g, 0.03f, 1f) },
                        Split(B(g, 0.03f, 1f), B(g, 0.16f, 0.72f), B(g, 0.18f, 0.28f), B(g, 0f, 0f)));
                    break;
                case PK.FrontR:
                    s = Join(
                        Split(B(g, 0.02f, 0f), B(g, -0.2f, 0.34f), B(g, -0.14f, 0.74f), B(g, 0.03f, 1f)),
                        new[] { B(g, 0.03f, 1f), B(g, 0.2f, 0.84f), B(g, 0.48f, 0.66f), B(g, 0.5f, 0.40f), B(g, 0.52f, 0.16f), B(g, 0.34f, 0f), B(g, 0.02f, 0f) });
                    break;
                case PK.OuterL:
                    s = Join(
                        Split(B(g, -0.06f, 0.04f), B(g, -0.6f, 0.02f), B(g, -0.8f, 0.46f), B(g, -0.5f, 0.82f)),
                        Split(B(g, -0.5f, 0.82f), B(g, -0.3f, 0.66f), B(g, -0.04f, 0.4f), B(g, -0.06f, 0.04f)));
                    break;
                case PK.OuterR:
                    s = Join(
                        Split(B(g, 0.06f, 0.04f), B(g, 0.04f, 0.4f), B(g, 0.32f, 0.66f), B(g, 0.52f, 0.82f)),
                        Split(B(g, 0.52f, 0.82f), B(g, 0.8f, 0.46f), B(g, 0.6f, 0.02f), B(g, 0.06f, 0.04f)));
                    break;
                default:
                {
                    // Tucked inside the closed bud, upright and slim.
                    float side = IsLeft(k) ? -1f : 1f;
                    float len = k == PK.TallL || k == PK.TallR ? 0.84f : k == PK.MidL || k == PK.MidR ? 0.76f : 0.6f;
                    return new Pose { Base = B(g, side * 0.015f, 0.03f), Ang = side * 3f, P = Gen(len * g.H, 0.17f * g.W, 0.15f * g.W, 0.45f, 0f) };
                }
            }

            VPoint b = s[0], tip = s[6];
            float ang = (float)(Math.Atan2(tip.X - b.X, b.Y - tip.Y) * 180.0 / Math.PI);
            var local = new VPoint[13];
            for (int i = 0; i < 13; i++)
            {
                local[i] = ToLocal(s[i], b, ang);
            }

            return new Pose { Base = b, Ang = ang, P = local };
        }

        /// <summary>The open pose of a petal in the lotus.</summary>
        private static Pose OpenPose(Geo g, PK k)
        {
            float m = IsLeft(k) ? -1f : 1f;
            (float u, float v, float ang, float len, float wo, float wi, float bend) = k switch
            {
                PK.TallL or PK.TallR => (0.035f, 0.18f, 13f, 0.74f, 0.21f, 0.19f, -0.015f),
                PK.OuterL or PK.OuterR => (0.09f, 0.11f, 60f, 0.50f, 0.24f, 0.22f, -0.05f),
                PK.MidL or PK.MidR => (0.05f, 0.14f, 35f, 0.64f, 0.23f, 0.21f, -0.03f),
                PK.CupL or PK.CupR => (0.07f, 0.09f, 34f, 0.3f, 0.14f, 0.12f, -0.01f),
                _ => (0.15f, 0.08f, 97f, 0.36f, 0.17f, 0.15f, -0.06f),
            };

            // Mirrored: a left petal's outer side is its left one.
            float wl = m < 0f ? wo : wi, wr = m < 0f ? wi : wo;
            return new Pose { Base = B(g, m * u, v), Ang = m * ang, P = Gen(len * g.H, wl * g.W, wr * g.W, 0.5f, -m * bend * g.W) };
        }

        /// <summary>A pointed, plump petal in its own frame: the base at (0, 0), the tip at (bend, −len), its widest at belly.</summary>
        private static VPoint[] Gen(float len, float wl, float wr, float belly, float bend)
        {
            float bm = bend * belly * belly;
            return new[]
            {
                new VPoint(0f, 0f),
                new VPoint(-wl * 0.62f, len * 0.03f),
                new VPoint(-wl * 1.04f, -len * belly * 0.45f),
                new VPoint(-wl + bm, -len * belly),
                new VPoint(-wl * 0.96f + (bend * 0.5f), -len * (belly + ((1f - belly) * 0.5f))),
                new VPoint(bend - (wl * 0.34f), -len * 0.95f),
                new VPoint(bend, -len),
                new VPoint(bend + (wr * 0.34f), -len * 0.95f),
                new VPoint(wr * 0.96f + (bend * 0.5f), -len * (belly + ((1f - belly) * 0.5f))),
                new VPoint(wr + bm, -len * belly),
                new VPoint(wr * 1.04f, -len * belly * 0.45f),
                new VPoint(wr * 0.62f, len * 0.03f),
                new VPoint(0f, 0f),
            };
        }

        /// <summary>The bud's tilt (degrees) and squash across and up about its foot: its idle breath closed, its squash, stretch and bloom opening.</summary>
        private static (float Tilt, float Sx, float Sy) Breath(float q, float t)
        {
            float sx = 1f, sy = 1f, tilt = 0f;
            if (q < 0f)
            {
                float br = (float)Math.Sin(t * 2.2f);
                sy = 1f + (0.014f * br);
                sx = 1f - (0.008f * br);
                tilt = 1.1f * (float)Math.Sin((t * 1.3f) + 0.7f);
            }
            else
            {
                float squash = Bell(q, 0.21f, 0.29f, 0.35f);
                float stretch = Bell(q, 0.33f, 0.37f, 0.45f);
                float bloom = Bell(q, 0.46f, 0.53f, 0.62f);
                sy = 1f - (0.12f * squash) + (0.07f * stretch) + (0.03f * bloom);
                sx = 1f + (0.08f * squash) - (0.04f * stretch) + (0.03f * bloom);
                tilt = q > 0.21f && q < 0.35f ? (float)Math.Sin((q - 0.21f) * 95f) * 2.2f * squash : 0f;
            }

            return (tilt, sx, sy);
        }

        /// <summary>The bud with its halo, its idle breath and glint, and its opening: a squash and a shiver, then the petals
        /// unfurl ring after ring past open and settle round a golden heart, hold a moment, and let go, tumbling and shrinking away.</summary>
        private static void Bud(IVectorCanvas cv, Geo g, float q, float t)
        {
            float c = g.C;

            // Squash and stretch about the bud's foot.
            (float tilt, float sx, float sy) = Breath(q, t);

            float openness = q < 0f ? 0f : Smooth((q - 0.36f) / 0.14f);

            // The glow inside: a warm light seeping out as it is about to open.
            if (q >= 0f)
            {
                float glow = Bell(q, 0.24f, 0.44f, 0.66f);
                if (glow > 0f)
                {
                    VPoint gc = B(g, 0f, 0.36f);
                    float gr = g.H * (0.42f + (0.18f * glow));
                    var shader = VGradient.RadialOf(gc, gr, new[] { K(new Rgba(255, 246, 220), 0.85f * glow), K(new Rgba(255, 214, 230), 0.35f * glow), K(new Rgba(255, 214, 230), 0f) }, new[] { 0f, 0.45f, 1f });
                    var gp = VPaint.Gradient(shader).In(VBlend.Screen);
                    cv.DrawCircle(gc, gr, gp);
                }
            }

            cv.Save();
            cv.Translate(g.Bx, g.By);
            cv.Rotate(tilt);
            cv.Scale(sx, sy);
            cv.Translate(-g.Bx, -g.By);

            {
                VPath body = BodyPath(g);
                // The bud's shadow on the leaves.
                float shade = 1f - openness;
                if (shade > 0f)
                {
                    var sh = Fill(K(new Rgba(12, 44, 22), 0.42f * shade));
                    sh.Blurred(VBlur.Normal, c * 0.35f);
                    cv.Save();
                    cv.Translate(c * 0.35f, c * 0.3f);
                    cv.DrawPath(body, sh);
                    cv.Restore();
                }

                // The halo hugging its outline, breathing: it lifts the pink off the leaves.
                float halo = q < 0f ? 0.5f + (0.14f * (float)Math.Sin((t * 2.2f) + 0.4f)) : 0.6f * (1f - Smooth((q - 0.3f) / 0.12f));
                if (halo > 0f)
                {
                    VPaint hs = Stroke(K(new Rgba(255, 232, 244), halo), c * 0.55f);
                    hs.Blurred(VBlur.Normal, c * 0.3f);
                    cv.DrawPath(body, hs);
                }
            }

            // The petals and the heart, in one layer so the light inside and the one light over the flower touch only them.
            cv.SaveLayer();
            foreach (PK k in BackPetals)
            {
                PetalDrawn(cv, g, k, q, t);
            }

            if (q >= 0f)
            {
                Heart(cv, g, q);
            }

            foreach (PK k in FrontPetals)
            {
                PetalDrawn(cv, g, k, q, t);
            }

            InnerGlow(cv, g, q, t);
            OneLight(cv, g, openness * (q < 0f ? 0f : 1f - Smooth((q - 0.6f) / 0.1f)));
            cv.Restore();

            Sepals(cv, g, q, openness);
            cv.Restore();
        }

        /// <summary>One petal at its moment: closed in place; opening, its outline turning and morphing into the lotus's
        /// petal, a touch past open and back; held; then let go, tossed out, tumbling and shrinking away.</summary>
        private static void PetalDrawn(IVectorCanvas cv, Geo g, PK k, float q, float t)
        {
            float c = g.C;
            bool hidden = Hidden(k);
            if (q < 0.3f && hidden)
            {
                return;
            }

            Pose a = ClosedPose(g, k);
            Pose pose = a;
            float shapeK = 0f, alpha = 1f, dx = 0f, dy = 0f, spin = 0f, scale = 1f, flip = 1f;
            if (q >= 0f)
            {
                (float start, float dur, float leave) = Timing(k);
                float kk = Clamp01((q - start) / dur);
                if (kk > 0f)
                {
                    Pose b = OpenPose(g, k);
                    // The front halves fall towards the viewer: shortening first (foreshortened), then turning down and out.
                    bool front = k == PK.FrontL || k == PK.FrontR;
                    float ea = front ? Back(Clamp01((kk - 0.12f) / 0.88f), 1.5f) : Back(kk, 1.5f);
                    shapeK = Smooth(Math.Min(1f, kk * (front ? 2.6f : k == PK.OuterL || k == PK.OuterR ? 2.2f : 1.5f)));
                    float eb = Smooth(kk);
                    var pts = new VPoint[13];
                    for (int i = 0; i < 13; i++)
                    {
                        pts[i] = new VPoint(a.P[i].X + ((b.P[i].X - a.P[i].X) * shapeK), a.P[i].Y + ((b.P[i].Y - a.P[i].Y) * shapeK));
                    }

                    // Held open, the flower breathes once.
                    float hold = Bell(q, 0.5f, 0.56f, 0.64f);
                    pose = new Pose
                    {
                        Base = new VPoint(a.Base.X + ((b.Base.X - a.Base.X) * eb), a.Base.Y + ((b.Base.Y - a.Base.Y) * eb)),
                        Ang = a.Ang + ((b.Ang - a.Ang) * ea) + (Math.Sign(b.Ang) * 3f * hold),
                        P = pts,
                    };
                }

                // Let go: tossed out along its direction and up, falling, tumbling and shrinking, gone while small.
                float d = Clamp01((q - leave) / 0.17f);
                if (d > 0f)
                {
                    double ra = pose.Ang * Math.PI / 180.0;
                    float ox = (float)Math.Sin(ra), oy = -(float)Math.Cos(ra);
                    float de = EaseOut(d);
                    dx = ox * c * 2.2f * de;
                    dy = (oy * c * 1.1f * de) - (c * 1.6f * de) + (c * 4.5f * d * d);
                    spin = (IsLeft(k) ? -1f : 1f) * 120f * de;
                    flip = 0.82f + (0.18f * (float)Math.Cos(d * Math.PI * 1.6f));
                    scale = 1f - (0.84f * EaseOut(Math.Min(1f, d * 1.35f)));
                    alpha = 1f - Smooth((d - 0.5f) / 0.45f);
                }
            }

            if (alpha <= 0.003f || scale <= 0.02f)
            {
                return;
            }

            VPath local = PathOf(pose.P);
            VPath screen = PathOf(Place(pose));
            VPoint mid = Place(pose.Base, pose.Ang, new VPoint(pose.P[6].X * 0.5f, pose.P[6].Y * 0.48f));

            cv.Save();
            if (dx != 0f || dy != 0f || spin != 0f || scale != 1f)
            {
                cv.Translate(dx, dy);
                cv.Rotate(spin, mid.X, mid.Y);
                cv.Scale(scale * flip, scale, mid.X, mid.Y);
            }

            bool layer = alpha < 0.999f;
            if (layer)
            {
                cv.SaveLayer(alpha);
            }

            // Closed, the storybook bud's own paint (in its closed frame, carried round with the petal); opening, the lotus's
            // translucent cream-to-blush paint over it.
            float closedness = hidden ? 0f : 1f - Smooth(shapeK / 0.6f);
            if (closedness > 0f)
            {
                cv.Save();
                cv.Translate(pose.Base.X, pose.Base.Y);
                cv.Rotate(pose.Ang - a.Ang);
                cv.Translate(-a.Base.X, -a.Base.Y);
                VPath inClosed = PathOf(Place(new Pose { Base = a.Base, Ang = a.Ang, P = pose.P }));
                PaintClosed(cv, g, inClosed, k, q, t);
                cv.Restore();
            }

            Tone tone = ToneOf(k);
            if (closedness < 1f)
            {
                cv.Save();
                cv.Translate(pose.Base.X, pose.Base.Y);
                cv.Rotate(pose.Ang);
                VPoint light = Rotate(LightDir, -pose.Ang);
                PaintOpen(cv, local, pose.P, tone, 1f - closedness, light, c);
                cv.Restore();
            }

            Rgba line = PetalLine.Mix(tone.Line, 1f - closedness);
            {
                VPaint edge = Stroke(K(line), Math.Max(1.2f, c * (0.09f - (0.015f * (1f - closedness)))));
                cv.DrawPath(screen, edge);
            }

            if (layer)
            {
                cv.Restore();
            }

            cv.Restore();
        }

        /// <summary>The storybook bud's paint of a petal (its closed frame): a juicy radial light from the upper left, the
        /// foot in shade, rim lights, fine lines, gloss and the glint passing over it now and then.</summary>
        private static void PaintClosed(IVectorCanvas cv, Geo g, VPath path, PK kind, float q, float t)
        {
            float c = g.C;
            bool back = kind == PK.OuterL || kind == PK.OuterR;
            Rgba light = back ? BackLight : PetalLight;
            Rgba mid = back ? BackMid : PetalMid;
            Rgba deep = back ? BackDeep : PetalDeep;

            // The front-right petal casts a soft shade over the left one along its edge.
            if (kind == PK.FrontR)
            {
                var sh = Fill(K(PetalLine, 0.42f));
                sh.Blurred(VBlur.Normal, c * 0.18f);
                cv.Save();
                VPath body = BodyPath(g);
                cv.ClipPath(body);
                cv.Translate(-c * 0.22f, c * 0.06f);
                cv.DrawPath(path, sh);
                cv.Restore();
            }

            VPoint hi = back ? B(g, kind == PK.OuterL ? -0.45f : 0.2f, 0.62f) : B(g, -0.26f, 0.74f);
            float rad = g.H * (back ? 0.7f : 0.85f);
            {
                var shader = VGradient.RadialOf(hi, rad, new[] { K(light), K(mid), K(deep) }, new[] { 0f, 0.4f, 1f });
                var paint = VPaint.Gradient(shader);
                cv.DrawPath(path, paint);
            }

            cv.Save();
            cv.ClipPath(path);

            // The foot in shade.
            {
                var shader = VGradient.Linear(B(g, 0f, 0f), B(g, 0f, 0.38f), new[] { K(PetalLine, 0.5f), K(PetalLine, 0f) }, null);
                var occ = VPaint.Gradient(shader);
                cv.DrawPath(path, occ);
            }

            // The light catching the upper-left contour.
            if (kind == PK.FrontL || kind == PK.OuterL)
            {
                VPaint rl = Stroke(K(new Rgba(255, 250, 252), 0.7f), c * 0.22f);
                rl.Blurred(VBlur.Normal, c * 0.07f);
                cv.Save();
                cv.Translate(c * 0.13f, c * 0.1f);
                cv.DrawPath(path, rl);
                cv.Restore();
            }

            if (!back)
            {
                // Fine lines along the petal, as on a real one.
                foreach (float u in kind == PK.FrontL ? new[] { -0.32f, -0.18f } : new[] { 0.12f, 0.28f })
                {
                    var line = new VPath();
                    line.MoveTo(B(g, u * 0.4f, 0.08f));
                    line.CubicTo(B(g, u * 1.15f, 0.3f), B(g, u * 1.1f, 0.62f), B(g, u * 0.35f, 0.9f));
                    VPaint lp = Stroke(K(PetalDeep, 0.2f), Math.Max(0.8f, c * 0.05f));
                    cv.DrawPath(line, lp);
                }

                // The rim light: a soft pale line inside the edge facing away from the light.
                {
                    var rim = Stroke(K(new Rgba(255, 214, 232), kind == PK.FrontR ? 0.75f : 0.35f), c * 0.22f);
                    rim.Blurred(VBlur.Normal, c * 0.1f);
                    cv.Save();
                    cv.Translate(-c * 0.12f, -c * 0.02f);
                    cv.DrawPath(path, rim);
                    cv.Restore();
                }

                // The gloss: a long soft streak and a bright spark, juicy.
                if (kind == PK.FrontL)
                {
                    var streak = new VPath();
                    streak.MoveTo(B(g, -0.3f, 0.4f));
                    streak.CubicTo(B(g, -0.36f, 0.55f), B(g, -0.3f, 0.7f), B(g, -0.14f, 0.85f));
                    VPaint sp = Stroke(K(Rgba.White, 0.72f), g.W * 0.09f);
                    sp.Blurred(VBlur.Normal, c * 0.14f);
                    cv.DrawPath(streak, sp);
                    var dot = Fill(K(Rgba.White, 0.95f));
                    cv.DrawCircle(B(g, -0.2f, 0.77f), g.W * 0.035f, dot);
                }
                else
                {
                    var streak = new VPath();
                    streak.MoveTo(B(g, 0.02f, 0.56f));
                    streak.CubicTo(B(g, 0f, 0.66f), B(g, 0.01f, 0.76f), B(g, 0.05f, 0.86f));
                    VPaint sp = Stroke(K(Rgba.White, 0.5f), g.W * 0.05f);
                    sp.Blurred(VBlur.Normal, c * 0.08f);
                    cv.DrawPath(streak, sp);
                }

                // The glint passing over the closed bud now and then.
                if (q < 0f)
                {
                    float ph = ((t % 4.6f) + 4.6f) % 4.6f;
                    float k = (ph - 0.25f) / 0.9f;
                    if (k > 0f && k < 1f)
                    {
                        float y = g.By - (g.H * (1.15f - (1.3f * EaseInOut(k))));
                        float x = g.Bx;
                        float a = (float)Math.Sin(k * Math.PI);
                        var shader = VGradient.Linear(new VPoint(x - g.W, y - (g.W * 0.35f)), new VPoint(x + g.W, y + (g.W * 0.35f)), new[] { K(Rgba.White, 0f), K(Rgba.White, 0f), K(Rgba.White, 0.55f * a), K(Rgba.White, 0f), K(Rgba.White, 0f) }, new[] { 0f, 0.42f, 0.5f, 0.58f, 1f });
                        var gp = VPaint.Gradient(shader).In(VBlend.Screen);
                        cv.Save();
                        cv.Rotate(-32f, x, y);
                        cv.DrawRect(new Box(x - (g.W * 2f), y - (g.H * 0.09f), x + (g.W * 2f), y + (g.H * 0.09f)), gp);
                        cv.Restore();
                    }
                }
            }
            else
            {
                VPaint sp = Stroke(K(Rgba.White, 0.38f), g.W * 0.05f);
                sp.Blurred(VBlur.Normal, c * 0.1f);
                var streak = new VPath();
                float s = kind == PK.OuterL ? -1f : 1f;
                streak.MoveTo(B(g, s * 0.44f, 0.3f));
                streak.QuadTo(B(g, s * 0.54f, 0.52f), B(g, s * 0.42f, 0.74f));
                cv.DrawPath(streak, sp);
            }

            cv.Restore();
        }

        /// <summary>The lotus's paint of a petal in its own frame (base at the origin, tip up): cream at the root, blush at the
        /// tip, cupped (its edge away from the light in shade), fine veins, the light coming through its edge and a soft gloss.</summary>
        private static void PaintOpen(IVectorCanvas cv, VPath path, VPoint[] pts, Tone tone, float alpha, VPoint light, float c)
        {
            float len = Math.Max(1f, -pts[6].Y);
            float bend = pts[6].X;
            float wl = Math.Max(1f, -pts[3].X), wr = Math.Max(1f, pts[9].X);
            float w = wl + wr;
            float yb = pts[3].Y;

            {
                var shader = VGradient.Linear(new VPoint(0f, 0f), new VPoint(bend, -len), new[] { K(tone.Root, alpha), K(tone.Mid, alpha), K(tone.Tip, alpha) }, new[] { 0.06f, 0.58f, 1f });
                var fill = VPaint.Gradient(shader);
                cv.DrawPath(path, fill);
            }

            cv.Save();
            cv.ClipPath(path);
            var box = new Box(-wl * 1.3f, -len * 1.1f, wr * 1.3f, len * 0.1f);

            // The blush gathered at the tip.
            {
                var blush = VGradient.RadialOf(new VPoint(bend, -len * 0.98f), len * 0.45f, new[] { K(tone.Tip, 0.7f * alpha), K(tone.Tip, 0f) }, null);
                var bp = VPaint.Gradient(blush);
                cv.DrawRect(box, bp);
            }

            // Cupped: both edges turn away, the one away from the light into shade.
            bool litLeft = light.X < 0f;
            float far = 0.52f * alpha, near = 0.16f * alpha;
            {
                var shade = VGradient.Linear(new VPoint(-wl * 1.05f, 0f), new VPoint(wr * 1.05f, 0f), new[] { K(tone.Line, litLeft ? near : far), K(tone.Line, 0f), K(tone.Line, 0f), K(tone.Line, litLeft ? far : near) }, new[] { 0f, 0.32f, 0.55f, 1f });
                var sp = VPaint.Gradient(shade);
                cv.DrawRect(box, sp);
            }

            // The root deep in the flower's shade.
            {
                var shader = VGradient.Linear(new VPoint(0f, 0f), new VPoint(0f, -len * 0.3f), new[] { K(tone.Line, 0.32f * alpha), K(tone.Line, 0f) }, null);
                var occ = VPaint.Gradient(shader);
                cv.DrawRect(box, occ);
            }

            // Fine veins fanning from the root.
            {
                VPaint vein = Stroke(K(tone.Tip, 0.24f * alpha), Math.Max(0.7f, c * 0.035f));
                for (int i = -3; i <= 3; i++)
                {
                    var vp = new VPath();
                    float sw = i < 0 ? wl : wr;
                    vp.MoveTo(i * w * 0.015f, -len * 0.06f);
                    vp.QuadTo((i * sw * 0.3f) + (bend * 0.2f), yb, (i * sw * 0.16f) + (bend * 0.85f), -len * 0.88f);
                    cv.DrawPath(vp, vein);
                }
            }

            // The light through the edge.
            {
                VPaint rim = Stroke(K(new Rgba(255, 240, 248), 0.8f * alpha), Math.Max(1f, w * 0.07f));
                rim.Blurred(VBlur.Normal, w * 0.02f);
                cv.DrawPath(path, rim);
            }

            // The gloss on the lit side, and a bright spark.
            float gx = (litLeft ? -wl * 0.42f : wr * 0.42f) + (bend * 0.35f);
            {
                var gloss = Fill(K(Rgba.White, 0.62f * alpha));
                gloss.Blurred(VBlur.Normal, w * 0.03f);
                cv.DrawOvalAt(gx, -len * 0.54f, w * 0.05f, len * 0.2f, gloss);
            }

            {
                var dot = Fill(K(Rgba.White, 0.9f * alpha));
                cv.DrawCircle(gx + (bend * 0.15f), -len * 0.7f, Math.Max(0.8f, w * 0.03f), dot);
            }

            cv.Restore();
        }

        /// <summary>The warm light inside the bud shining through its petals, breathing; stronger as it is about to open.</summary>
        private static void InnerGlow(IVectorCanvas cv, Geo g, float q, float t)
        {
            float pulse = 0.65f + (0.35f * (float)Math.Sin((t * 2.2f) + 0.4f));
            float a = q < 0f ? 0.3f * pulse : 0.6f * Bell(q, 0.1f, 0.33f, 0.46f);
            if (a <= 0f)
            {
                return;
            }

            VPoint gc = B(g, 0.02f, 0.5f);
            float r = g.W * 0.6f;
            var shader = VGradient.RadialOf(gc, r, new[] { K(new Rgba(255, 246, 222), a), K(new Rgba(255, 222, 234), 0.45f * a), K(new Rgba(255, 222, 234), 0f) }, new[] { 0f, 0.5f, 1f });
            var paint = VPaint.Gradient(shader).In(VBlend.SrcATop);
            cv.DrawCircle(gc, r, paint);
        }

        /// <summary>One light over the open flower: brighter on the upper left, a cool rose shade on the lower right.</summary>
        private static void OneLight(IVectorCanvas cv, Geo g, float a)
        {
            if (a <= 0f)
            {
                return;
            }

            VPoint lc = B(g, -0.35f, 0.82f);
            var shader = VGradient.RadialOf(lc, g.H * 1.1f, new[] { K(Rgba.White, 0.22f * a), K(Rgba.White, 0f), K(new Rgba(120, 24, 92), 0f), K(new Rgba(120, 24, 92), 0.24f * a) }, new[] { 0f, 0.35f, 0.62f, 1f });
            var paint = VPaint.Gradient(shader).In(VBlend.SrcATop);
            cv.DrawRect(new Box(g.A.Left - (g.C * 4f), g.A.Top - (g.C * 4f), g.A.Right + (g.C * 4f), g.A.Bottom + (g.C * 4f)), paint);
        }

        /// <summary>The green sepals cupping the bud's foot.</summary>
        private static void Sepals(IVectorCanvas cv, Geo g, float q, float open)
        {
            float c = g.C;
            float alpha = q < 0f ? 1f : 1f - Smooth((q - 0.3f) / 0.05f);
            if (alpha <= 0f)
            {
                return;
            }

            float spread = 1f + (0.5f * open);
            VPoint b0 = B(g, -0.02f, -0.02f), b1 = B(g, 0.02f, -0.02f);
            LeafShape(cv, b0, RotateAbout(B(g, -0.52f, 0.30f), b0, -18f * open), g.W * 0.12f, 0.12f, 0f, LeafTop, c, alpha, 1f);
            LeafShape(cv, b1, RotateAbout(B(g, 0.54f, 0.28f), b1, 18f * open), g.W * 0.12f, -0.12f, 0f, LeafTop, c, alpha, 1f);
            LeafShape(cv, B(g, -0.08f, -0.03f), B(g, -0.24f * spread, 0.2f), g.W * 0.1f, 0.05f, 0f, LeafTop, c, alpha, 1f);
            LeafShape(cv, B(g, 0.08f, -0.03f), B(g, 0.26f * spread, 0.19f), g.W * 0.1f, -0.05f, 0f, LeafTop, c, alpha, 1f);
        }

        /// <summary>The lotus's golden heart: a seed cup ringed with stamens, glowing, rising a little and bursting into pollen.</summary>
        private static void Heart(IVectorCanvas cv, Geo g, float q)
        {
            float c = g.C;
            float grow = Back(Clamp01((q - 0.39f) / 0.15f), 2f);
            float fade = 1f - Smooth((q - 0.62f) / 0.08f);
            float k = Math.Min(1f, grow) * fade;
            if (k <= 0f || grow <= 0f)
            {
                return;
            }

            float rise = Smooth((q - 0.56f) / 0.12f);
            VPoint hc = B(g, 0f, 0.3f + (0.03f * grow));
            float cx = hc.X, cy = hc.Y - (rise * c * 0.9f);
            float r = g.W * 0.19f * grow * (1f + (0.12f * rise)) * (0.55f + (0.45f * fade));
            {
                var glow = Fill(K(new Rgba(255, 238, 190), 0.85f * k));
                glow.Blurred(VBlur.Normal, r * 0.6f);
                glow.Blend = VBlend.Screen;
                cv.DrawOvalAt(cx, cy, r * 1.9f, r * 1.5f, glow);
            }

            // The stamens: a ring of golden threads with glossy tips, the far ones first.
            Rgba stem = new Rgba(232, 150, 40);
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 0; i < 20; i++)
                {
                    double a = (i / 20.0 * Math.PI * 2.0) + 0.1;
                    float sa = (float)Math.Sin(a);
                    if ((pass == 0) != (sa < 0f))
                    {
                        continue;
                    }

                    float sx0 = cx + ((float)Math.Cos(a) * r * 0.95f), sy0 = cy + (sa * r * 0.55f);
                    float ex = cx + ((float)Math.Cos(a) * r * 1.42f), ey = cy + (sa * r * 0.82f) - (r * 0.32f);
                    {
                        VPaint st = Stroke(K(stem, k), Math.Max(1f, c * 0.07f));
                        cv.DrawLine(sx0, sy0, ex, ey, st);
                    }

                    var tipDeep = Fill(K(new Rgba(240, 140, 30), k));
                    cv.DrawCircle(ex, ey, c * 0.15f, tipDeep);
                    var tipLit = Fill(K(new Rgba(255, 236, 130), k));
                    cv.DrawCircle(ex - (c * 0.04f), ey - (c * 0.05f), c * 0.09f, tipLit);
                }

                if (pass == 0)
                {
                    // The seed cup between the far and the near stamens.
                    {
                        var shader = VGradient.RadialOf(new VPoint(cx - (r * 0.3f), cy - (r * 0.25f)), r * 1.2f, new[] { K(new Rgba(255, 250, 176), k), K(new Rgba(246, 214, 70), k), K(new Rgba(214, 150, 30), k) }, new[] { 0f, 0.55f, 1f });
                        var fill = VPaint.Gradient(shader);
                        cv.DrawOvalAt(cx, cy, r, r * 0.6f, fill);
                    }

                    {
                        VPaint line = Stroke(K(new Rgba(170, 100, 24), k), Math.Max(1.2f, c * 0.07f));
                        cv.DrawOvalAt(cx, cy, r, r * 0.6f, line);
                    }

                    for (int i = 0; i < 7; i++)
                    {
                        double a = i / 7.0 * Math.PI * 2.0;
                        float rr = i == 0 ? 0f : r * 0.5f;
                        float px = cx + ((float)Math.Cos(a) * rr), py = cy + ((float)Math.Sin(a) * rr * 0.58f);
                        var hole = Fill(K(new Rgba(170, 110, 30), k));
                        cv.DrawOvalAt(px, py, c * 0.13f, c * 0.09f, hole);
                        var lit = Fill(K(new Rgba(255, 250, 200), 0.8f * k));
                        cv.DrawOvalAt(px - (c * 0.03f), py - (c * 0.03f), c * 0.05f, c * 0.035f, lit);
                    }
                }
            }
        }

        // ------------------------------------------------------------------------------------------------ the counter

        /// <summary>The counter: a golden rosette with two ribbon tails nested at the bud's foot, the number on its cream face
        /// in a ring of beads of the level's colours (any of them counts). At zero it pulses with rings of light, then Bloom's
        /// tap bursts it, the whole badge swelling and fading as one picture.</summary>
        private static void Counter(IVectorCanvas cv, Geo g, BudFrame f, float q, float t, IBudOverlay overlay)
        {
            float c = g.C;
            float pop = q < 0f ? 0f : Smooth((q - 0.23f) / 0.08f);
            (float my, float scale, float alpha) = CounterPose(g, f, q, t);
            bool fx = f.Has(BudLayers.CounterFx);

            // The "0": a warm glow and two rings of light before Bloom's tap.
            if (q >= 0f && fx)
            {
                float glow = Bell(q, 0f, 0.06f, 0.3f);
                if (glow > 0f)
                {
                    var shader = VGradient.RadialOf(new VPoint(g.Mx, my), g.Mr * 2.2f, new[] { K(Warm, 0.85f * glow), K(Gold, 0.35f * glow), K(Gold, 0f) }, new[] { 0f, 0.5f, 1f });
                    var gp = VPaint.Gradient(shader).In(VBlend.Screen);
                    cv.DrawCircle(g.Mx, my, g.Mr * 2.2f, gp);
                }

                for (int i = 0; i < 2; i++)
                {
                    float k = Clamp01((q - 0.02f - (i * 0.1f)) / 0.12f);
                    if (k > 0f && k < 1f)
                    {
                        VPaint ring = Stroke(K(new Rgba(255, 250, 220), 0.85f * (1f - k)), (c * 0.24f * (1f - k)) + 1f);
                        ring.Blurred(VBlur.Normal, c * 0.06f);
                        cv.DrawCircle(g.Mx, my, g.Mr * 1.15f * (1f + (0.8f * EaseOut(k))), ring);
                    }
                }
            }

            if (alpha > 0.003f)
            {
                bool layer = alpha < 0.999f;
                if (layer)
                {
                    cv.SaveLayer(alpha);
                }

                cv.Save();
                cv.Scale(scale, scale, g.Mx, my);
                for (int side = -1; side <= 1; side += 2)
                {
                    if (!f.Has(side < 0 ? BudLayers.TailLeft : BudLayers.TailRight))
                    {
                        continue;
                    }

                    cv.Save();
                    float sway = TailSway(q, t, side, pop);
                    cv.Rotate(sway, g.Mx, my);
                    Tail(cv, g, my, side);
                    cv.Restore();
                }

                cv.Restore();
                float mr = g.Mr * scale;
                if (f.Has(BudLayers.Medallion))
                {
                    Medallion(cv, g, g.Mx, my, mr, f.Colors);
                }

                if (layer)
                {
                    cv.Restore();
                }

                // The number last, on top of everything, faded by the painter as one label.
                float fr = mr * FaceShare;
                overlay.Number(Box.FromCenter(g.Mx, my + (fr * 0.04f), fr * 1.82f, fr * 1.36f), f.Left, alpha);
            }

            // The knot's sparkle as it bursts.
            if (q >= 0f && fx)
            {
                float k = Clamp01((q - 0.23f) / 0.2f);
                if (k > 0f && k < 1f)
                {
                    for (int i = 0; i < 10; i++)
                    {
                        double a = (i * Math.PI * 2.0 / 10) + 0.3;
                        float d = g.Mr * (0.7f + (1.7f * EaseOut(k))) * (0.8f + (0.4f * Hash(i, 51)));
                        Twinkle(cv, g.Mx + ((float)Math.Cos(a) * d), my + ((float)Math.Sin(a) * d * 0.85f), c * 0.36f * (1f - k), 1f - (k * k), i % 2 == 0 ? Rgba.White : Warm);
                    }
                }
            }

            // The count's flash: a ring spreading from the counter as a spark lands.
            if (q < 0f && f.SinceCount < 0.35f && fx)
            {
                float k = f.SinceCount / 0.35f;
                VPaint ring = Stroke(K(Rgba.White, 0.85f * (1f - k)), c * 0.2f * (1f - k));
                cv.DrawCircle(g.Mx, my, g.Mr * (1.15f + (0.6f * EaseOut(k))), ring);
            }
        }

        /// <summary>The counter's height (it rises and falls with the bud's breath), its scale (a count's bump, the beats at zero and the burst) and its alpha.</summary>
        private static (float My, float Scale, float Alpha) CounterPose(Geo g, BudFrame f, float q, float t)
        {
            float pop = q < 0f ? 0f : Smooth((q - 0.23f) / 0.08f);
            float alpha = 1f - pop;
            float breath = q < 0f ? 1f + (0.014f * (float)Math.Sin(t * 2.2f)) : 1f;
            float my = g.By - ((g.By - g.My) * breath);
            float bump = 1f + (0.2f * (float)Math.Sin(Clamp01(1f - (f.SinceCount / 0.28f)) * Math.PI));
            float beat = q < 0f ? 0f : (0.13f * Bell(q, 0f, 0.04f, 0.09f)) + (0.1f * Bell(q, 0.1f, 0.14f, 0.19f));
            float scale = (q < 0f ? bump : 1f + beat) + (0.45f * EaseOut(pop));
            return (my, scale, alpha);
        }

        /// <summary>A tail's sway (degrees): idle while closed, thrown aside as the counter bursts (<paramref name="pop"/>).</summary>
        private static float TailSway(float q, float t, int side, float pop) => q < 0f ? (float)Math.Sin((t * 1.9f) + side) * 3f : side * 12f * pop;

        /// <summary>A rosette's pleated ring: rounded pleats of the ribbon, lit from the upper left.</summary>
        private static void Frill(IVectorCanvas cv, Geo g, float x, float y, float r)
        {
            float c = g.C;
            int n = 14;
            var path = new VPath();
            for (int i = 0; i <= n; i++)
            {
                double a0 = i * Math.PI * 2.0 / n;
                double a1 = (i + 0.5) * Math.PI * 2.0 / n;
                double a2 = (i + 1) * Math.PI * 2.0 / n;
                var p0 = new VPoint(x + ((float)Math.Cos(a0) * r * 0.9f), y + ((float)Math.Sin(a0) * r * 0.9f));
                var p1 = new VPoint(x + ((float)Math.Cos(a1) * r * 1.12f), y + ((float)Math.Sin(a1) * r * 1.12f));
                var p2 = new VPoint(x + ((float)Math.Cos(a2) * r * 0.9f), y + ((float)Math.Sin(a2) * r * 0.9f));
                if (i == 0)
                {
                    path.MoveTo(p0);
                }

                if (i < n)
                {
                    path.QuadTo(p1, p2);
                }
            }

            path.Close();
            {
                var sh = Fill(K(new Rgba(90, 30, 50), 0.42f));
                sh.Blurred(VBlur.Normal, c * 0.18f);
                cv.Save();
                cv.Translate(c * 0.08f, c * 0.22f);
                cv.DrawPath(path, sh);
                cv.Restore();
            }

            {
                var shader = VGradient.Linear(new VPoint(x - (r * 0.7f), y - r), new VPoint(x + (r * 0.7f), y + r), new[] { K(Ribbon.Light), K(Ribbon.Mid), K(Ribbon.Deep) }, new[] { 0f, 0.45f, 1f });
                var paint = VPaint.Gradient(shader);
                cv.DrawPath(path, paint);
            }

            // The pleats' folds.
            for (int i = 0; i < n; i++)
            {
                double a = i * Math.PI * 2.0 / n;
                float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);
                VPaint fold = Stroke(K(Ribbon.Line, 0.4f), Math.Max(0.8f, c * 0.05f));
                cv.DrawLine(x + (ca * r * 0.82f), y + (sa * r * 0.82f), x + (ca * r * 0.94f), y + (sa * r * 0.94f), fold);
            }

            VPaint edge = Stroke(K(Ribbon.Line), Math.Max(1f, c * 0.07f));
            cv.DrawPath(path, edge);
        }

        private static void Tail(IVectorCanvas cv, Geo g, float my, int side)
        {
            float c = g.C;
            var k = new VPoint(g.Mx, my);
            float len = Math.Max(g.H * 0.33f, g.Mr * 1.25f);
            float wd = g.W * 0.13f;
            var end = new VPoint(g.Mx + (side * g.W * 0.34f), my + len);
            var path = new VPath();
            path.MoveTo(k.X - (wd * 0.5f), k.Y);
            path.CubicTo(new VPoint(k.X + (side * g.W * 0.02f) - (wd * 0.3f), k.Y + (len * 0.45f)), new VPoint(end.X - (side * g.W * 0.1f) - (wd * 0.5f), end.Y - (len * 0.35f)), new VPoint(end.X - (wd * 0.55f), end.Y));
            path.LineTo(end.X, end.Y - (wd * 0.5f));
            path.LineTo(end.X + (wd * 0.55f), end.Y + (wd * 0.05f));
            path.CubicTo(new VPoint(end.X - (side * g.W * 0.1f) + (wd * 0.5f), end.Y - (len * 0.35f)), new VPoint(k.X + (side * g.W * 0.02f) + (wd * 0.3f), k.Y + (len * 0.45f)), new VPoint(k.X + (wd * 0.5f), k.Y));
            path.Close();

            {
                var sh = Fill(K(new Rgba(40, 60, 20), 0.35f));
                sh.Blurred(VBlur.Normal, c * 0.12f);
                cv.Save();
                cv.Translate(c * 0.06f, c * 0.14f);
                cv.DrawPath(path, sh);
                cv.Restore();
            }

            {
                var shader = VGradient.Linear(new VPoint(k.X - (side * wd), k.Y), new VPoint(end.X + (side * wd), end.Y), new[] { K(Ribbon.Light), K(Ribbon.Mid), K(Ribbon.Deep) }, new[] { 0f, 0.4f, 1f });
                var paint = VPaint.Gradient(shader);
                cv.DrawPath(path, paint);
            }

            // A twist of the ribbon: its far half in shade.
            cv.Save();
            cv.ClipPath(path);
            {
                var shader = VGradient.Linear(new VPoint(k.X + (side * wd * 0.1f), 0f), new VPoint(k.X + (side * wd * 0.9f), 0f), new[] { K(Ribbon.Line, 0f), K(Ribbon.Line, side > 0 ? 0.35f : 0.12f) }, null);
                var paint = VPaint.Gradient(shader);
                cv.DrawPath(path, paint);
            }

            {
                VPaint hl = Stroke(K(Rgba.White, 0.55f), wd * 0.16f);
                hl.Blurred(VBlur.Normal, c * 0.04f);
                var hp = new VPath();
                hp.MoveTo(k.X - (side * wd * 0.15f), k.Y + (len * 0.15f));
                hp.CubicTo(new VPoint(k.X + (side * g.W * 0.02f) - (side * wd * 0.1f), k.Y + (len * 0.45f)), new VPoint(end.X - (side * g.W * 0.1f) - (side * wd * 0.15f), end.Y - (len * 0.35f)), new VPoint(end.X - (side * wd * 0.2f), end.Y - (wd * 0.2f)));
                cv.DrawPath(hp, hl);
            }

            cv.Restore();
            VPaint edge = Stroke(K(Ribbon.Line), Math.Max(1f, c * 0.07f));
            cv.DrawPath(path, edge);
        }

        private const float FaceShare = 0.71f;

        private static void Medallion(IVectorCanvas cv, Geo g, float x, float y, float r, IReadOnlyList<Rgba> colors)
        {
            float c = g.C;
            {
                var sh = Fill(K(new Rgba(90, 30, 50), 0.45f));
                sh.Blurred(VBlur.Normal, c * 0.16f);
                cv.DrawCircle(x + (c * 0.06f), y + (c * 0.2f), r * 1.02f, sh);
            }

            // The pleated rosette behind it.
            Frill(cv, g, x, y, r * 1.18f);

            // The gold rim.
            {
                var shader = VGradient.Linear(new VPoint(x - (r * 0.6f), y - r), new VPoint(x + (r * 0.6f), y + r), new[] { K(new Rgba(255, 246, 190)), K(Gold), K(new Rgba(214, 132, 36)) }, new[] { 0f, 0.45f, 1f });
                var paint = VPaint.Gradient(shader);
                cv.DrawCircle(x, y, r, paint);
            }

            // The colours of the level, as plump beads round the face, set in a groove.
            int n = colors.Count;
            float br = r * 0.86f;
            if (n > 0)
            {
                VPaint well = Stroke(K(Ribbon.Line, 0.5f), r * 0.24f);
                well.Blurred(VBlur.Normal, r * 0.03f);
                cv.DrawCircle(x, y, br, well);
                float rr = Math.Min(r * 0.12f, (float)(Math.PI * br / n) * 0.46f);
                for (int i = 0; i < n; i++)
                {
                    double a = (-Math.PI / 2.0) + ((i + 0.5) * Math.PI * 2.0 / n);
                    float bx = x + ((float)Math.Cos(a) * br), by = y + ((float)Math.Sin(a) * br);
                    var bd = Fill(K(Darken(colors[i], 0.55f)));
                    cv.DrawCircle(bx, by + (rr * 0.12f), rr * 1.08f, bd);
                    var bs = VGradient.RadialOf(new VPoint(bx - (rr * 0.35f), by - (rr * 0.4f)), rr * 1.3f, new[] { K(colors[i].Mix(Rgba.White, 0.6f)), K(colors[i]), K(Darken(colors[i], 0.8f)) }, new[] { 0f, 0.55f, 1f });
                    var bp = VPaint.Gradient(bs);
                    cv.DrawCircle(bx, by, rr, bp);
                    var bh = Fill(K(Rgba.White, 0.85f));
                    cv.DrawCircle(bx - (rr * 0.35f), by - (rr * 0.38f), rr * 0.28f, bh);
                }
            }

            // The cream face, sunk in the rim.
            float fr = r * FaceShare;
            {
                var shader = VGradient.RadialOf(new VPoint(x - (fr * 0.3f), y - (fr * 0.35f)), fr * 1.5f, new[] { K(Cream), K(Cream), K(CreamDeep) }, new[] { 0f, 0.45f, 1f });
                var paint = VPaint.Gradient(shader);
                cv.DrawCircle(x, y, fr, paint);
            }

            cv.Save();
            {
                var clip = new VPath();
                clip.AddCircle(x, y, fr);
                cv.ClipPath(clip);
                VPaint inner = Stroke(K(new Rgba(190, 120, 60), 0.35f), fr * 0.18f);
                inner.Blurred(VBlur.Normal, fr * 0.07f);
                cv.DrawCircle(x, y + (fr * 0.08f), fr * 1.04f, inner);
            }

            cv.Restore();

            {
                VPaint inner = Stroke(K(new Rgba(214, 150, 70)), Math.Max(1f, r * 0.045f));
                cv.DrawCircle(x, y, fr, inner);
            }

            {
                VPaint edge = Stroke(K(Ribbon.Line), Math.Max(1f, c * 0.08f));
                cv.DrawCircle(x, y, r, edge);
            }

            // The rim's gloss.
            {
                VPaint gl = Stroke(K(Rgba.White, 0.75f), r * 0.07f);
                gl.Blurred(VBlur.Normal, r * 0.02f);
                cv.DrawArc(new Box(x - (r * 0.93f), y - (r * 0.93f), x + (r * 0.93f), y + (r * 0.93f)), 195f, 60f, false, gl);
            }
        }

        // ------------------------------------------------------------------------------------------------ the sparks

        private static VPoint SparkAt(Geo g, BudSpark s, float k)
        {
            k = Clamp01(k);
            float e = EaseInOut(k);
            float x = s.From.CenterX + ((g.Mx - s.From.CenterX) * e);
            float y = s.From.CenterY + ((g.My - s.From.CenterY) * e) - ((float)Math.Sin(k * Math.PI) * g.C * 3f);
            return new VPoint(x, y);
        }

        /// <summary>A counted cube flying to the counter: a glossy orb of its own colour in a soft pink-white halo (so a white
        /// or cream one still reads on pale cubes), a smooth tapering comet's tail of its colour and a little glitter.</summary>
        private static void Spark(IVectorCanvas cv, Geo g, BudSpark s)
        {
            float c = g.C;
            float k = s.K;
            Rgba col = s.Color;
            Rgba deep = col.Mix(new Rgba(70, 24, 60), 0.55f);
            float rr = Math.Max(5f, c * 0.4f) * (1f - (0.25f * k * k));
            VPoint head = SparkAt(g, s, k);

            // The comet's tail: a smooth tapering ribbon along the arc, from nothing at its end to the orb's width.
            float span = Math.Min(k, 0.2f);
            if (span > 0.005f)
            {
                const int N = 14;
                var left = new VPoint[N + 1];
                var right = new VPoint[N + 1];
                for (int i = 0; i <= N; i++)
                {
                    float u = i / (float)N;
                    float kk = k - (span * (1f - u));
                    VPoint a = SparkAt(g, s, kk);
                    VPoint b = SparkAt(g, s, kk + 0.004f);
                    VPoint n = Norm(-(b.Y - a.Y), b.X - a.X);
                    float wdt = rr * 1.05f * (float)Math.Pow(u, 0.7);
                    left[i] = new VPoint(a.X + (n.X * wdt), a.Y + (n.Y * wdt));
                    right[i] = new VPoint(a.X - (n.X * wdt), a.Y - (n.Y * wdt));
                }

                var tail = new VPath();
                tail.MoveTo(left[0]);
                for (int i = 1; i <= N; i++)
                {
                    tail.LineTo(left[i]);
                }

                for (int i = N; i >= 0; i--)
                {
                    tail.LineTo(right[i]);
                }

                tail.Close();
                VPoint end = SparkAt(g, s, k - span);
                {
                    var halo = Fill(K(new Rgba(255, 170, 214), 0.6f));
                    halo.Blurred(VBlur.Normal, rr * 0.5f);
                    cv.DrawPath(tail, halo);
                }

                {
                    var shader = VGradient.Linear(end, head, new[] { K(col.Mix(Rgba.White, 0.5f), 0f), K(col.Mix(Rgba.White, 0.35f), 0.75f), K(col.Mix(Rgba.White, 0.2f), 0.95f) }, new[] { 0f, 0.6f, 1f });
                    var paint = VPaint.Gradient(shader);
                    cv.DrawPath(tail, paint);
                }

                // A light core down its middle.
                {
                    var core = new VPath();
                    core.MoveTo(SparkAt(g, s, k - (span * 0.7f)));
                    for (int i = 1; i <= 6; i++)
                    {
                        core.LineTo(SparkAt(g, s, k - (span * 0.7f * (1f - (i / 6f)))));
                    }

                    var shader = VGradient.Linear(SparkAt(g, s, k - (span * 0.7f)), head, new[] { K(Rgba.White, 0f), K(Rgba.White, 0.85f) }, null);
                    VPaint cp = Stroke(Rgba.White, rr * 0.35f);
                    cp.Shader = shader;
                    cv.DrawPath(core, cp);
                }

                // Glitter shed along the way.
                for (int i = 0; i < 5; i++)
                {
                    float kk = k - (span * (0.25f + (0.17f * i)));
                    if (kk <= 0f)
                    {
                        break;
                    }

                    VPoint d = SparkAt(g, s, kk);
                    float wob = (Hash(i + (int)(s.From.Left * 3f), 61) - 0.5f) * rr * 1.8f;
                    float fade = 1f - (i / 5f);
                    if (i % 2 == 0)
                    {
                        Twinkle(cv, d.X + wob, d.Y - wob, rr * 0.55f * fade, 0.9f * fade, Rgba.White);
                    }
                    else
                    {
                        var dot = Fill(K(col.Mix(Rgba.White, 0.55f), 0.9f * fade));
                        cv.DrawCircle(d.X + wob, d.Y - wob, rr * 0.16f, dot);
                    }
                }
            }

            // The orb in its halo.
            {
                var glow = Fill(K(new Rgba(255, 238, 248), 0.9f));
                glow.Blurred(VBlur.Normal, rr * 0.55f);
                cv.DrawCircle(head, rr * 1.5f, glow);
            }

            {
                var glow = Fill(K(new Rgba(255, 120, 190), 0.4f));
                glow.Blurred(VBlur.Outer, rr * 0.45f);
                cv.DrawCircle(head, rr * 1.15f, glow);
            }

            {
                var shader = VGradient.RadialOf(new VPoint(head.X - (rr * 0.35f), head.Y - (rr * 0.4f)), rr * 1.35f, new[] { K(col.Mix(Rgba.White, 0.75f)), K(col), K(col.Mix(new Rgba(40, 20, 30), 0.25f)) }, new[] { 0f, 0.5f, 1f });
                var orb = VPaint.Gradient(shader);
                cv.DrawCircle(head, rr, orb);
            }

            {
                VPaint line = Stroke(K(deep), Math.Max(1.2f, rr * 0.15f));
                cv.DrawCircle(head, rr, line);
            }

            {
                var hl = Fill(K(Rgba.White, 0.95f));
                cv.DrawCircle(head.X - (rr * 0.36f), head.Y - (rr * 0.38f), rr * 0.25f, hl);
            }

            Twinkle(cv, head.X + (rr * 0.75f), head.Y - (rr * 0.8f), rr * 0.9f * (0.65f + (0.35f * (float)Math.Sin(k * 20f))), 0.95f, Rgba.White);
        }

        /// <summary>
        /// A counted cube's flight at <paramref name="f"/>'s counter, for a host that draws it from still pictures
        /// (<see cref="DrawSparkTail"/>, <see cref="DrawSparkOrb"/>): its head and the orb's radius, the tail's far end (the head
        /// itself while it has none), and into <paramref name="glitter"/> the glitter it sheds and the twinkle on its orb.
        /// </summary>
        public static (VPoint Head, float R, VPoint TailEnd) SparkOf(BudFrame f, BudSpark s, List<BudSprite> glitter)
        {
            glitter.Clear();
            Geo g = Layout(f);
            float c = g.C;
            float k = s.K;
            Rgba col = s.Color;
            float rr = Math.Max(5f, c * 0.4f) * (1f - (0.25f * k * k));
            VPoint head = SparkAt(g, s, k);
            float span = Math.Min(k, 0.2f);
            VPoint end = head;
            if (span > 0.005f)
            {
                end = SparkAt(g, s, k - span);
                for (int i = 0; i < 5; i++)
                {
                    float kk = k - (span * (0.25f + (0.17f * i)));
                    if (kk <= 0f)
                    {
                        break;
                    }

                    VPoint d = SparkAt(g, s, kk);
                    float wob = (Hash(i + (int)(s.From.Left * 3f), 61) - 0.5f) * rr * 1.8f;
                    float fade = 1f - (i / 5f);
                    glitter.Add(i % 2 == 0
                        ? new BudSprite(BudSpriteKind.Twinkle, d.X + wob, d.Y - wob, rr * 0.55f * fade, 0.9f * fade, Rgba.White)
                        : new BudSprite(BudSpriteKind.Dot, d.X + wob, d.Y - wob, rr * 0.16f, 0.9f * fade, col.Mix(Rgba.White, 0.55f)));
                }
            }

            glitter.Add(new BudSprite(BudSpriteKind.Twinkle, head.X + (rr * 0.75f), head.Y - (rr * 0.8f), rr * 0.9f * (0.65f + (0.35f * (float)Math.Sin(k * 20f))), 0.95f, Rgba.White));
            return (head, rr, end);
        }

        /// <summary>
        /// A spark's tail lying along the X axis from (0, 0) to its head at (<paramref name="length"/>, 0): the smooth tapering
        /// ribbon of <paramref name="color"/> (<paramref name="r"/> the orb's radius) in its soft pink halo with its light core, as
        /// <see cref="Spark"/> draws it along its arc. A host turns and stretches it from the tail's end to the head.
        /// </summary>
        public static void DrawSparkTail(IVectorCanvas cv, float length, float r, Rgba color)
        {
            const int N = 14;
            var tail = new VPath();
            for (int i = 0; i <= N; i++)
            {
                float u = i / (float)N;
                float wdt = r * 1.05f * (float)Math.Pow(u, 0.7);
                if (i == 0)
                {
                    tail.MoveTo(0f, -wdt);
                }
                else
                {
                    tail.LineTo(u * length, -wdt);
                }
            }

            for (int i = N; i >= 0; i--)
            {
                float u = i / (float)N;
                tail.LineTo(u * length, r * 1.05f * (float)Math.Pow(u, 0.7));
            }

            tail.Close();
            {
                var halo = Fill(K(new Rgba(255, 170, 214), 0.6f));
                halo.Blurred(VBlur.Normal, r * 0.5f);
                cv.DrawPath(tail, halo);
            }

            {
                var shader = VGradient.Linear(new VPoint(0f, 0f), new VPoint(length, 0f), new[] { K(color.Mix(Rgba.White, 0.5f), 0f), K(color.Mix(Rgba.White, 0.35f), 0.75f), K(color.Mix(Rgba.White, 0.2f), 0.95f) }, new[] { 0f, 0.6f, 1f });
                cv.DrawPath(tail, VPaint.Gradient(shader));
            }

            {
                var core = new VPath();
                core.MoveTo(length * 0.3f, 0f);
                core.LineTo(length, 0f);
                VPaint cp = Stroke(Rgba.White, r * 0.35f);
                cp.Shader = VGradient.Linear(new VPoint(length * 0.3f, 0f), new VPoint(length, 0f), new[] { K(Rgba.White, 0f), K(Rgba.White, 0.85f) }, null);
                cv.DrawPath(core, cp);
            }
        }

        /// <summary>A spark's glossy orb of <paramref name="color"/> at (<paramref name="x"/>, <paramref name="y"/>) in its halo, <paramref name="r"/> its radius (as <see cref="Spark"/> draws it).</summary>
        public static void DrawSparkOrb(IVectorCanvas cv, float x, float y, float r, Rgba color)
        {
            Rgba deep = color.Mix(new Rgba(70, 24, 60), 0.55f);
            var head = new VPoint(x, y);
            {
                var glow = Fill(K(new Rgba(255, 238, 248), 0.9f));
                glow.Blurred(VBlur.Normal, r * 0.55f);
                cv.DrawCircle(head, r * 1.5f, glow);
            }

            {
                var glow = Fill(K(new Rgba(255, 120, 190), 0.4f));
                glow.Blurred(VBlur.Outer, r * 0.45f);
                cv.DrawCircle(head, r * 1.15f, glow);
            }

            {
                var shader = VGradient.RadialOf(new VPoint(x - (r * 0.35f), y - (r * 0.4f)), r * 1.35f, new[] { K(color.Mix(Rgba.White, 0.75f)), K(color), K(color.Mix(new Rgba(40, 20, 30), 0.25f)) }, new[] { 0f, 0.5f, 1f });
                cv.DrawCircle(head, r, VPaint.Gradient(shader));
            }

            cv.DrawCircle(head, r, Stroke(K(deep), Math.Max(1.2f, r * 0.15f)));
            cv.DrawCircle(x - (r * 0.36f), y - (r * 0.38f), r * 0.25f, Fill(K(Rgba.White, 0.95f)));
        }

        /// <summary>A four-pointed twinkle.</summary>
        private static void Twinkle(IVectorCanvas cv, float x, float y, float r, float alpha, Rgba color)
        {
            if (r <= 0.5f || alpha <= 0f)
            {
                return;
            }

            var path = new VPath();
            path.MoveTo(x, y - r);
            path.QuadTo(x, y, x + r, y);
            path.QuadTo(x, y, x, y + r);
            path.QuadTo(x, y, x - r, y);
            path.QuadTo(x, y, x, y - r);
            path.Close();
            {
                var glow = Fill(K(color, 0.5f * alpha));
                glow.Blurred(VBlur.Normal, r * 0.25f);
                cv.DrawPath(path, glow);
            }

            var fill = Fill(K(color, alpha));
            cv.DrawPath(path, fill);
        }

        /// <summary>A few tiny twinkles drifting up round the closed bud, each fading in and out at its own pace.</summary>
        private static void Motes(IVectorCanvas cv, Geo g, float t)
        {
            var items = new List<BudSprite>();
            MoteItems(g, t, items);
            foreach (BudSprite m in items)
            {
                Twinkle(cv, m.X, m.Y, m.R, m.Alpha, m.Color);
            }
        }

        private static void MoteItems(Geo g, float t, List<BudSprite> into)
        {
            float c = g.C;
            for (int i = 0; i < 5; i++)
            {
                float period = 2.6f + (Hash(i, 21) * 1.6f);
                float ph = (((t + (Hash(i, 23) * period)) % period) + period) % period / period;
                float a = (float)Math.Sin(ph * Math.PI);
                a = a * a;
                float u = (Hash(i, 25) - 0.5f) * 1.3f;
                float v = 0.4f + (Hash(i, 27) * 0.62f);
                VPoint pt = B(g, u, v);
                into.Add(new BudSprite(BudSpriteKind.Twinkle, pt.X + ((float)Math.Sin((ph * 5f) + i) * c * 0.2f), pt.Y - (ph * c * 0.9f), c * (0.22f + (0.12f * Hash(i, 29))), a * 0.9f, MoteColor));
            }
        }

        /// <summary>The motes' colour.</summary>
        public static readonly Rgba MoteColor = new Rgba(255, 250, 220);

        /// <summary>The pink twinkles' colour as Bloom pops away.</summary>
        public static readonly Rgba HeroTwinkle = new Rgba(255, 200, 220);

        /// <summary>Every colour a twinkle sprite is asked for in: a host makes them all ahead.</summary>
        public static readonly IReadOnlyList<Rgba> TwinkleColors = new[] { Rgba.White, MoteColor, HeroTwinkle };

        /// <summary>The closed bud's drifting twinkles at <paramref name="f"/>'s time (none while it opens), for a host that draws them itself.</summary>
        public static void MoteItems(BudFrame f, List<BudSprite> into)
        {
            into.Clear();
            if (f.Q < 0f)
            {
                MoteItems(Layout(f), f.Time, into);
            }
        }

        // ------------------------------------------------------------------------------------------------ the opening's show

        /// <summary>Soft light rays turning behind the opening bud.</summary>
        private static void Rays(IVectorCanvas cv, Geo g, float q)
        {
            float a = Bell(q, 0.34f, 0.52f, 0.72f);
            if (a <= 0f)
            {
                return;
            }

            VPoint cpt = B(g, 0f, 0.3f);
            float len = g.A.Width * (0.4f + (0.3f * EaseOut(Clamp01((q - 0.3f) / 0.3f))));
            cv.Save();
            {
                var clip = new VPath();
                float m = g.C * 0.5f;
                clip.AddRoundRect(new Box(g.A.Left - m, g.A.Top - m, g.A.Right + m, g.A.Bottom + m), g.C, g.C);
                cv.ClipPath(clip);
            }

            float turn = q * 60f;
            var shader = VGradient.RadialOf(cpt, len, new[] { K(new Rgba(255, 250, 230), 0.8f * a), K(new Rgba(255, 236, 200), 0.35f * a), K(new Rgba(255, 236, 200), 0f) }, new[] { 0f, 0.45f, 1f });
            var paint = VPaint.Gradient(shader).In(VBlend.Screen);
            var path = new VPath();
            int n = 12;
            for (int i = 0; i < n; i++)
            {
                double a0 = ((i * 360.0 / n) + turn) * Math.PI / 180.0;
                double w = (i % 2 == 0 ? 6.0 : 3.5) * Math.PI / 180.0;
                path.MoveTo(cpt);
                path.LineTo(cpt.X + ((float)Math.Cos(a0 - w) * len), cpt.Y + ((float)Math.Sin(a0 - w) * len));
                path.LineTo(cpt.X + ((float)Math.Cos(a0 + w) * len), cpt.Y + ((float)Math.Sin(a0 + w) * len));
                path.Close();
            }

            cv.DrawPath(path, paint);
            cv.Restore();
        }

        /// <summary>The burst of light as it opens.</summary>
        private static void Flash(IVectorCanvas cv, Geo g, float q)
        {
            float a = Bell(q, 0.40f, 0.52f, 0.72f);
            if (a <= 0f)
            {
                return;
            }

            VPoint cpt = B(g, 0f, 0.3f);
            float r = g.A.Width * (0.25f + (0.4f * EaseOut(Clamp01((q - 0.40f) / 0.3f))));
            var shader = VGradient.RadialOf(cpt, r, new[] { K(Rgba.White, 0.75f * a), K(Warm, 0.45f * a), K(Gold, 0f) }, new[] { 0f, 0.35f, 1f });
            var paint = VPaint.Gradient(shader).In(VBlend.Screen);
            cv.DrawCircle(cpt, r, paint);

            // A ring of light running out.
            float k = Clamp01((q - 0.56f) / 0.25f);
            if (k > 0f && k < 1f)
            {
                VPaint ring = Stroke(K(Rgba.White, 0.7f * (1f - k)), g.C * 0.35f * (1f - k));
                ring.Blurred(VBlur.Normal, g.C * 0.1f);
                cv.DrawOvalAt(cpt.X, cpt.Y, g.A.Width * 0.6f * EaseOut(k), g.A.Width * 0.5f * EaseOut(k), ring);
            }

            // At the bloom's peak, a burst of twinkles flying out of the heart.
            float b = Clamp01((q - 0.47f) / 0.17f);
            if (b > 0f && b < 1f)
            {
                VPoint hc = B(g, 0f, 0.34f);
                for (int i = 0; i < 12; i++)
                {
                    double ang = (i * Math.PI * 2.0 / 12) + (Hash(i, 91) * 0.4);
                    float d = g.A.Width * (0.12f + (0.3f * EaseOut(b))) * (0.75f + (0.35f * Hash(i, 93)));
                    float x = hc.X + ((float)Math.Cos(ang) * d), y = hc.Y + ((float)Math.Sin(ang) * d * g.Ys);
                    Twinkle(cv, x, y, g.C * (0.3f + (0.2f * Hash(i, 95))) * (1f - (0.6f * b)), 1f - Smooth((b - 0.5f) / 0.5f), i % 3 == 0 ? new Rgba(255, 214, 234) : i % 3 == 1 ? Warm : Rgba.White);
                }
            }
        }

        /// <summary>The petal shower and the pollen: small petals tossed up from the heart, falling with gravity, spinning
        /// and fluttering, and twinkles of pollen; all gone before the end.</summary>
        private static void Shower(IVectorCanvas cv, Geo g, float q)
        {
            float c = g.C;
            VPoint o = B(g, 0f, 0.35f);
            for (int i = 0; i < 30; i++)
            {
                float start = i < 10 ? 0.49f + (Hash(i, 31) * 0.05f) : 0.56f + (Hash(i, 31) * 0.08f);
                float life = 0.26f + (Hash(i, 33) * 0.1f);
                float k = (q - start) / life;
                if (k <= 0f || k >= 1f)
                {
                    continue;
                }

                double ang = (-Math.PI / 2.0) + ((Hash(i, 35) - 0.5) * Math.PI * 1.7);
                float speed = c * (7f + (7f * Hash(i, 37)));
                float tt = k * life * 1.8f;
                float off = c * 1.3f;
                float x = o.X + ((float)Math.Cos(ang) * ((speed * tt) + off)) + ((float)Math.Sin((tt * 9f) + i) * c * 0.4f * k);
                float y = o.Y + ((float)Math.Sin(ang) * ((speed * tt) + off) * 0.8f) + (0.5f * c * 26f * tt * tt);
                float a = (1f - Smooth((k - 0.55f) / 0.45f)) * (1f - Smooth((q - 0.88f) / 0.08f));
                if (i % 3 == 2)
                {
                    Twinkle(cv, x, y, c * (0.25f + (0.2f * Hash(i, 39))) * (1f - (0.5f * k)) * (0.4f + (0.6f * a)), a, new Rgba(255, 236, 140));
                    continue;
                }

                // Shrinking as they go, so none ends as a faint ghost on the cubes.
                float s = c * (0.55f + (0.35f * Hash(i, 41))) * (0.35f + (0.65f * a));
                float spin = (Hash(i, 43) * 360f) + (k * (Hash(i, 45) > 0.5f ? 520f : -520f));
                float flip = (float)Math.Cos((k * 9f) + i);
                cv.Save();
                cv.Translate(x, y);
                cv.Rotate(spin);
                cv.Scale(0.35f + (0.65f * Math.Abs(flip)), 1f);
                MiniPetal(cv, s, a, flip < 0f, i % 2 == 0);
                cv.Restore();
            }
        }

        private static void MiniPetal(IVectorCanvas cv, float s, float alpha, bool backSide, bool pale)
        {
            var path = new VPath();
            path.MoveTo(0f, s * 0.5f);
            path.CubicTo(s * 0.55f, s * 0.2f, s * 0.42f, -s * 0.42f, 0f, -s * 0.5f);
            path.CubicTo(-s * 0.42f, -s * 0.42f, -s * 0.55f, s * 0.2f, 0f, s * 0.5f);
            path.Close();
            Rgba top = pale ? PetalLight : InnerMid;
            Rgba bottom = backSide ? PetalDeep : PetalMid;
            {
                var shader = VGradient.Linear(new VPoint(-s * 0.3f, -s * 0.5f), new VPoint(s * 0.3f, s * 0.5f), new[] { K(top, alpha), K(bottom, alpha) }, null);
                var paint = VPaint.Gradient(shader);
                cv.DrawPath(path, paint);
            }

            VPaint edge = Stroke(K(PetalLine, 0.8f * alpha), Math.Max(0.8f, s * 0.08f));
            cv.DrawPath(path, edge);
        }

        /// <summary>Bloom: hops in from the right, lands with a squash, taps the bud, watches it open and hops away.</summary>
        private static void Hero(IVectorCanvas cv, Geo g, float q, IBudOverlay overlay, bool fx)
        {
            var items = new List<BudSprite>();
            (Box shadow, Box hero, float alpha, bool shown) = HeroPose(g, q, items);
            if (shown)
            {
                overlay.Hero(shadow, hero, alpha);
            }

            if (!fx)
            {
                return;
            }

            foreach (BudSprite s in items)
            {
                if (s.Kind == BudSpriteKind.Heart)
                {
                    Heartlet(cv, s.X, s.Y, s.R, s.Alpha);
                }
                else
                {
                    Twinkle(cv, s.X, s.Y, s.R, s.Alpha, s.Color);
                }
            }
        }

        /// <summary>
        /// Bloom at <paramref name="f"/>'s opening (none while closed): his contact shadow's and his picture's boxes, his alpha,
        /// whether he shows, and into <paramref name="items"/> the hearts and the twinkles drawn over him.
        /// </summary>
        public static (Box Shadow, Box Hero, float Alpha, bool Shown) HeroOf(BudFrame f, List<BudSprite> items)
        {
            items.Clear();
            return f.Q < 0f || f.Q >= 1f ? (default, default, 0f, false) : HeroPose(Layout(f), f.Q, items);
        }

        private static (Box Shadow, Box Hero, float Alpha, bool Shown) HeroPose(Geo g, float q, List<BudSprite> items)
        {
            Box area = g.A;
            float cell = g.C;

            // Smaller on a narrow patch and more beside it, so the flower stays in view; from the left where the right has no room.
            float narrow = Clamp01((8f - (area.Width / cell)) / 4f);
            float size = cell * (4.4f - (1.2f * narrow));
            float inside = size * (0.25f - (0.5f * narrow));
            float side = 1f;
            if (g.Room is Box room)
            {
                float right = room.Right - (area.Right - inside + (size * 0.5f)), left = area.Left + inside - (size * 0.5f) - room.Left;
                side = right < 0f && left > right ? -1f : 1f;
            }

            float into = Clamp01(q / 0.17f);
            float arc = (float)Math.Sin(into * Math.PI) * size * 0.35f;
            float land = Bell(q, 0.16f, 0.19f, 0.25f);
            float tap = Bell(q, 0.21f, 0.25f, 0.30f);
            float cheer = Bell(q, 0.50f, 0.57f, 0.64f);
            float cheerLand = Bell(q, 0.62f, 0.65f, 0.70f);
            float leave = Clamp01((q - 0.76f) / 0.16f);
            float hopOut = (float)Math.Sin(Math.Min(1f, leave * 1.4f) * Math.PI * 0.5f) * size * 0.45f;
            float poof = Smooth((leave - 0.45f) / 0.55f);
            float hx = (side > 0f ? area.Right : area.Left) + (side * (((1f - EaseOut(into)) * size * 1.4f) + (leave * size * 0.35f) - (tap * size * 0.12f) - inside));
            float bottom = area.Bottom + (size * 0.02f) - arc - hopOut - (cheer * size * 0.22f);
            float squash = land + cheerLand;
            float stretch = Bell(q, 0.0f, 0.08f, 0.16f) + (0.6f * cheer);
            float sc = 1f - poof;
            float w = size * (1f + (0.14f * squash) - (0.06f * stretch)) * sc;
            float h = size * (1f - (0.14f * squash) + (0.08f * stretch)) * sc;
            float cy = bottom - (size * 0.5f);
            var hero = new Box(hx - (w * 0.5f), cy + (size * 0.5f * sc) - h, hx + (w * 0.5f), cy + (size * 0.5f * sc));
            float alpha = Clamp01(q / 0.05f);
            Box shadow = sc > 0.02f ? RoundLook.HeroShadow(Box.FromCenter(hx, area.Bottom - (size * 0.48f), size * sc, size * sc)) : default;

            // Little hearts of joy as the flower opens; a puff of sparkles as Bloom pops away.
            if (cheer > 0f)
            {
                for (int i = 0; i < 3; i++)
                {
                    float k = Clamp01((q - 0.5f - (i * 0.03f)) / 0.18f);
                    if (k > 0f && k < 1f)
                    {
                        float hr = cell * 0.5f * (0.6f + (0.4f * EaseOut(k * 2f)));
                        float ha = 1f - Smooth((k - 0.5f) / 0.5f);
                        if (ha > 0f)
                        {
                            items.Add(new BudSprite(BudSpriteKind.Heart, hx + ((i - 1) * size * 0.28f), cy - (size * 0.55f) - (k * size * 0.35f), hr, ha, Rgba.White));
                        }
                    }
                }
            }

            if (leave > 0.4f)
            {
                float k = Clamp01((leave - 0.4f) / 0.6f);
                for (int i = 0; i < 8; i++)
                {
                    double a = (i * Math.PI * 2.0 / 8) + 0.2;
                    float d = size * 0.15f * (0.4f + (1.4f * EaseOut(k)));
                    float tr = cell * 0.35f * (1f - k);
                    float ta = 1f - (k * k);
                    if (tr > 0.5f && ta > 0f)
                    {
                        items.Add(new BudSprite(BudSpriteKind.Twinkle, hx + ((float)Math.Cos(a) * d), cy + ((float)Math.Sin(a) * d), tr, ta, i % 2 == 0 ? Rgba.White : HeroTwinkle));
                    }
                }
            }

            return (shadow, hero, alpha, sc > 0.02f);
        }

        /// <summary>A four-pointed twinkle at (<paramref name="x"/>, <paramref name="y"/>), its arms <paramref name="r"/> long (a host's cached sprite).</summary>
        public static void DrawTwinkle(IVectorCanvas cv, float x, float y, float r, float alpha, Rgba color) => Twinkle(cv, x, y, r, alpha, color);

        /// <summary>A little heart of joy at (<paramref name="x"/>, <paramref name="y"/>), <paramref name="r"/> its size (a host's cached sprite).</summary>
        public static void DrawHeartlet(IVectorCanvas cv, float x, float y, float r, float alpha) => Heartlet(cv, x, y, r, alpha);

        private static void Heartlet(IVectorCanvas cv, float x, float y, float r, float alpha)
        {
            if (alpha <= 0f)
            {
                return;
            }

            var path = new VPath();
            path.MoveTo(x, y + (r * 0.9f));
            path.CubicTo(x - (r * 1.3f), y + (r * 0.1f), x - (r * 0.9f), y - (r * 1.0f), x, y - (r * 0.35f));
            path.CubicTo(x + (r * 0.9f), y - (r * 1.0f), x + (r * 1.3f), y + (r * 0.1f), x, y + (r * 0.9f));
            path.Close();
            {
                var shader = VGradient.RadialOf(new VPoint(x - (r * 0.35f), y - (r * 0.4f)), r * 1.5f, new[] { K(new Rgba(255, 190, 214), alpha), K(new Rgba(255, 92, 150), alpha), K(new Rgba(214, 40, 110), alpha) }, new[] { 0f, 0.5f, 1f });
                var paint = VPaint.Gradient(shader);
                cv.DrawPath(path, paint);
            }

            VPaint edge = Stroke(K(new Rgba(160, 30, 90), alpha), Math.Max(0.8f, r * 0.14f));
            cv.DrawPath(path, edge);
            cv.DrawCircle(x - (r * 0.45f), y - (r * 0.35f), r * 0.16f, Fill(K(Rgba.White, 0.9f * alpha)));
        }

        // ------------------------------------------------------------------------------------------------ helpers

        /// <summary>A cubic split in half (de Casteljau): its seven points.</summary>
        private static VPoint[] Split(VPoint p0, VPoint p1, VPoint p2, VPoint p3)
        {
            VPoint M(VPoint a, VPoint b) => new VPoint((a.X + b.X) * 0.5f, (a.Y + b.Y) * 0.5f);
            VPoint a1 = M(p0, p1), b1 = M(p1, p2), c1 = M(p2, p3);
            VPoint a2 = M(a1, b1), b2 = M(b1, c1);
            VPoint m = M(a2, b2);
            return new[] { p0, a1, a2, m, b2, c1, p3 };
        }

        /// <summary>Two runs of seven points sharing their middle point: thirteen.</summary>
        private static VPoint[] Join(VPoint[] a, VPoint[] b)
        {
            var r = new VPoint[13];
            Array.Copy(a, 0, r, 0, 7);
            Array.Copy(b, 1, r, 7, 6);
            return r;
        }

        private static VPoint ToLocal(VPoint pt, VPoint b, float ang) => Rotate(new VPoint(pt.X - b.X, pt.Y - b.Y), -ang);

        private static VPoint Place(VPoint b, float ang, VPoint local)
        {
            VPoint r = Rotate(local, ang);
            return new VPoint(b.X + r.X, b.Y + r.Y);
        }

        private static VPoint[] Place(Pose pose)
        {
            var r = new VPoint[13];
            for (int i = 0; i < 13; i++)
            {
                r[i] = Place(pose.Base, pose.Ang, pose.P[i]);
            }

            return r;
        }

        /// <summary>Turns a vector clockwise (on the screen) by degrees.</summary>
        private static VPoint Rotate(VPoint v, float degrees)
        {
            double a = degrees * Math.PI / 180.0;
            float cs = (float)Math.Cos(a), sn = (float)Math.Sin(a);
            return new VPoint((v.X * cs) - (v.Y * sn), (v.X * sn) + (v.Y * cs));
        }

        private static VPath PathOf(VPoint[] p)
        {
            var path = new VPath();
            path.MoveTo(p[0]);
            for (int i = 1; i + 2 < p.Length; i += 3)
            {
                path.CubicTo(p[i], p[i + 1], p[i + 2]);
            }

            path.Close();
            return path;
        }

        private static Pal Shade(Pal a, Pal b, float k) => new Pal(a.Light.Mix(b.Light, k), a.Mid.Mix(b.Mid, k), a.Deep.Mix(b.Deep, k), a.Line.Mix(b.Line, k * 0.5f));

        private static VPoint RotateAbout(VPoint pt, VPoint o, float degrees)
        {
            double a = degrees * Math.PI / 180.0;
            float dx = pt.X - o.X, dy = pt.Y - o.Y;
            return new VPoint(o.X + (float)((dx * Math.Cos(a)) - (dy * Math.Sin(a))), o.Y + (float)((dx * Math.Sin(a)) + (dy * Math.Cos(a))));
        }

        private static VPoint Norm(float x, float y)
        {
            float l = (float)Math.Sqrt((x * x) + (y * y));
            return l < 1e-6f ? new VPoint(0f, -1f) : new VPoint(x / l, y / l);
        }

        private static float Hash(int i, int salt)
        {
            unchecked
            {
                uint h = (uint)((i * 374761393) + (salt * 668265263));
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                return (h & 0xFFFFFF) / (float)0x1000000;
            }
        }

        private static Rgba Darken(Rgba c, float k) => new Rgba((byte)(c.R * k), (byte)(c.G * k), (byte)(c.B * k), c.A);

        private static Rgba K(Rgba c, float alpha = 1f) => new Rgba(c.R, c.G, c.B, (byte)Math.Max(0, Math.Min(255, Math.Round(c.A * alpha))));

        private static VPaint Stroke(Rgba c, float width) => VPaint.Line(c, width);

        private static VPaint Fill(Rgba c) => VPaint.Fill(c);

        private static float Smooth(float t)
        {
            t = Clamp01(t);
            return t * t * (3f - (2f * t));
        }

        private static float EaseOut(float t)
        {
            t = Clamp01(t);
            return 1f - ((1f - t) * (1f - t) * (1f - t));
        }

        private static float EaseInOut(float t)
        {
            t = Clamp01(t);
            return t < 0.5f ? 4f * t * t * t : 1f - ((float)Math.Pow((-2f * t) + 2f, 3) / 2f);
        }

        /// <summary>Ease out with an overshoot past 1 and a settle (the "back" easing).</summary>
        private static float Back(float t, float s)
        {
            t = Clamp01(t) - 1f;
            return 1f + (t * t * (((s + 1f) * t) + s));
        }

        /// <summary>0 before <paramref name="a"/>, rising smoothly to 1 at <paramref name="m"/>, falling back to 0 at <paramref name="b"/>.</summary>
        private static float Bell(float q, float a, float m, float b)
        {
            if (q <= a || q >= b)
            {
                return 0f;
            }

            return q < m ? Smooth((q - a) / (m - a)) : 1f - Smooth((q - m) / (b - m));
        }

        private static float Clamp01(float t) => Math.Max(0f, Math.Min(1f, t));
    }
}
