using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>A cell of the passage's sheet (<see cref="SprigGardenPassageSheet"/>): its box in the sheet, the point of it that is placed and turned about (from the cell's corner), and how many page units one of its pixels is.</summary>
    public readonly struct PassageCell
    {
        public PassageCell(Box source, float anchorX, float anchorY, float scale)
        {
            Source = source;
            AnchorX = anchorX;
            AnchorY = anchorY;
            Scale = scale;
        }

        public Box Source { get; }

        public float AnchorX { get; }

        public float AnchorY { get; }

        public float Scale { get; }
    }

    /// <summary>A picture of the passage at a moment: where its anchor stands on the page (reference units), its scale across and down, its turn (degrees clockwise) and its alpha; one with no alpha is not drawn.</summary>
    public readonly struct PassagePose
    {
        public PassagePose(float x, float y, float scaleX, float scaleY, float turn = 0f, float alpha = 1f)
        {
            X = x;
            Y = y;
            ScaleX = scaleX;
            ScaleY = scaleY;
            Turn = turn;
            Alpha = alpha;
        }

        public float X { get; }

        public float Y { get; }

        public float ScaleX { get; }

        public float ScaleY { get; }

        public float Turn { get; }

        public float Alpha { get; }

        /// <summary>Whether anything of it is to be drawn.</summary>
        public bool Shows => Alpha > 0.004f && Math.Abs(ScaleX) > 0.003f && Math.Abs(ScaleY) > 0.003f;
    }

    /// <summary>
    /// Sprig's Garden's passage from one garden to the next, "dig through" (the owner's word of 2026-12-23: "in Ladybug Match there is a
    /// custom passage now, and we need a custom one made for this mini-game"; of three shown he took the first), engine-free. The
    /// garden's last gem lands on "Find:"; the reward it won springs out of the beds and flies into its checkpoint on the bar,
    /// which takes its check; then earth slides down over the page from the top in one go, a sign falls into it as it comes to rest:
    /// the next garden's number, "Next reward" with the reward, and "Find:" with the shapes carved in a small plank. The trowel comes in,
    /// stabs under the sign, heaves and flings it away with the first clods, and in the trench the next garden shows; a second bite,
    /// and the earth is gone. The trowel goes home to its card, "Stage 1/6" turns over to "Stage 2/6" and the shapes hop into "Find:".
    /// No popup and no button between gardens; the beds take taps as soon as they are clear (<see cref="TapsAt"/>), 2.6 s after the
    /// first motion.
    /// The slide replaced a hole that shut from the screen's edges (the owner's word of that day: it drew together, stood still for
    /// a fraction of a second and looked like something else; of three new coverings he took the slide). So nothing round and rimmed
    /// may ever draw together here, and neither the covering nor the opening may stand still from its start to its end:
    /// <see cref="Covered"/> and <see cref="Opened"/> say how far each is, and the tests hold them to it.
    /// Everything is a function of the seconds since the last gem landed and of the page's boxes (<see cref="PassageScene"/>), in
    /// reference units (a 1080 px wide page's pixels), y down; the pictures are <see cref="SprigGardenPassageSheet"/>'s, their
    /// shades, glints and crumbs <see cref="SprigGardenDigSheet"/>'s.
    /// </summary>
    public static partial class SprigGardenPassage
    {
        // ---- The moments, in seconds after the last gem landed on "Find:" ---------------------------------------------------

        /// <summary>The finished garden stands still; the won reward springs out of the beds, crouches, flies and lands in its checkpoint.</summary>
        public const float HoldEnds = 0.30f, CrouchAt = 0.42f, FlyAt = 0.46f, LandAt = 0.68f;

        /// <summary>The check on the checkpoint pops in from the landing; it stands whole for 0.15 s before the earth comes.</summary>
        public const float CheckFor = 0.09f, CheckWholeAt = LandAt + CheckFor;

        /// <summary>The earth comes in over the screen's top edge and slides down it; at <see cref="ShutAt"/> it covers the page and the garden changes under it.</summary>
        public const float SlideAt = 0.92f, SlideFor = 0.46f, ShutAt = 1.40f;

        /// <summary>The sign falls and stands in the earth as that comes to rest; the heap swells round its foot; its reward hops out on it.</summary>
        public const float SignFrom = 1.245f, HeapAt = 1.411f, HeapFor = 0.07f, SignHitAt = 1.415f, RewardFor = 0.13f, CountLate = 0.03f, SproutsAt = 1.505f, BeetleAt = 1.515f;

        /// <summary>From here to <see cref="StabAt"/> the sign stands still to be read.</summary>
        public const float ReadableAt = SignHitAt + RewardFor + CountLate;

        /// <summary>The trowel swoops in, stabs, heaves, and the first bite flings the sign away; the second stab, heave and bite come quick after it, the trench giving way all the time.</summary>
        public const float TrowelFrom = 2.225f, StabAt = 2.375f, LeverAt = 2.435f, BiteAt = 2.525f, Stab2At = 2.630f, Lever2At = 2.648f, Bite2At = 2.675f;

        /// <summary>The trench's edges are past the screen's everywhere.</summary>
        public const float OpenAt = 2.945f;

        /// <summary>The new garden's beds take taps.</summary>
        public const float TapsAt = 2.915f;

        /// <summary>"Stage 1/6" turns over to "Stage 2/6"; the shapes hop into "Find:" one after another; the trowel is back on its card.</summary>
        public const float StageTurnAt = 2.835f, StageTurnFor = 0.22f, ShapesAt = 2.845f, ShapeFor = 0.22f, CardAt = 3.10f;

        /// <summary>The next garden comes on for the bar so that its checkpoints begin to scroll on as the plaque turns over.</summary>
        public const float StageOnAt = StageTurnAt - SlingshotPhysicsCheckpoints.ScrollDelay;

        /// <summary>Everything of the passage is at rest and drawn by the page again.</summary>
        public const float Seconds = 3.36f;

        /// <summary>Whether the earth covers the whole page: nothing under it need be drawn.</summary>
        public static bool Shut(float t) => t >= ShutAt && t < BiteAt;

        // ---- Small tools ------------------------------------------------------------------------------------------------

        internal static float Clamp(float v) => v < 0f ? 0f : v > 1f ? 1f : v;

        internal static float Span(float t, float from, float time) => Clamp((t - from) / time);

        internal static float Mix(float a, float b, float k) => a + ((b - a) * k);

        internal static float Out2(float k) => 1f - ((1f - k) * (1f - k));

        internal static float Out3(float k) => 1f - ((1f - k) * (1f - k) * (1f - k));

        internal static float In2(float k) => k * k;

        internal static float Smooth(float k) => k * k * (3f - (2f * k));

        internal static float Sin(float v) => (float)Math.Sin(v);

        internal static float Cos(float v) => (float)Math.Cos(v);

        internal static float Radians(float degrees) => degrees * (float)(Math.PI / 180.0);

        /// <summary>Out past the end by <paramref name="over"/> and back to it.</summary>
        internal static float Back(float k, float over)
        {
            float u = k - 1f;
            return 1f + ((over + 1f) * u * u * u) + (over * u * u);
        }

        /// <summary>A shake that dies away from its start on: nothing before it.</summary>
        internal static float Wave(float t, float size, float decay, float speed, float phase = 0f) =>
            t > 0f ? size * (float)(Math.Exp(-decay * t) * Math.Sin((speed * t) + phase)) : 0f;

        internal static (float X, float Y) Turned(float x, float y, float degrees)
        {
            float a = Radians(degrees), c = Cos(a), s = Sin(a);
            return ((c * x) - (s * y), (s * x) + (c * y));
        }

        // ---- What the page itself draws -----------------------------------------------------------------------------------

        /// <summary>How big the check on the checkpoint is: popping in as the reward lands on it, over its size and back.</summary>
        public static float Check(float t) => t < LandAt ? 0f : t >= CheckWholeAt ? 1f + Wave(t - CheckWholeAt, 0.05f, 14f, 30f) : Math.Max(0f, Back(Span(t, LandAt, CheckFor), 3.2f));

        /// <summary>The page under the opening earth settles from a little larger, about the beds' middle.</summary>
        public static float PageScale(float t) => t < BiteAt || t >= BiteAt + 0.42f ? 1f : 1f + (0.035f * (1f - Out3(Span(t, BiteAt, 0.42f))));

        /// <summary>The bar's plaque turning over: its words' scale across and down, and whether they are the next garden's already.</summary>
        public static (float X, float Y, bool Next) StageTurn(float t)
        {
            float u = Span(t, StageTurnAt, StageTurnFor);
            float y = u <= 0f || u >= 1f ? 1f : u < 0.5f ? 1f - (2f * u) : Math.Max(0.01f, Back((2f * u) - 1f, 2.2f));
            return (1f + (0.06f * Sin((float)Math.PI * u)), y, t >= StageTurnAt + (StageTurnFor / 2f));
        }

        /// <summary>When shape <paramref name="shape"/> of <paramref name="count"/> sets off for its place on "Find:" (it stands there <see cref="ShapeFor"/> later): more shapes come in quicker one after another.</summary>
        public static float ShapeAt(int shape, int count) => ShapesAt + (shape * 0.045f * Math.Min(1f, 3f / Math.Max(1, count - 1)));

        /// <summary>
        /// Shape <paramref name="shape"/>'s silhouette hopping into its place on "Find:": its rise over it (reference units), its scale
        /// across and down about its foot and its turn; no scale before it comes. It overshoots by a twentieth at the most and hardly leans, so
        /// that no shape leaves its own place or runs into its neighbour.
        /// </summary>
        public static (float Rise, float X, float Y, float Turn) Shape(float t, int shape, int count)
        {
            float u = Span(t, ShapeAt(shape, count), ShapeFor);
            if (u <= 0f)
            {
                return (0f, 0f, 0f, 0f);
            }

            float e = Back(u, 1.1f);
            return (8f * Sin((float)Math.PI * Clamp(u * 1.4f)) * (1f - u), Mix(0.5f, 1f, e), Math.Max(0.02f, e), (shape % 2 == 0 ? -4f : 3.5f) * (1f - u) * (1f - u));
        }

        /// <summary>The shovel's card as the trowel lands on it: its squash about its foot, and the trowel's own hop (0 while it is away).</summary>
        public static (float X, float Y, float Trowel) Card(float t)
        {
            float c = t - CardAt;
            if (c < 0f)
            {
                return (1f, 1f, 0f);
            }

            float q = Wave(c, 0.13f, 17f, 32f);
            return (1f + (q * 0.5f), 1f - q, 1f + Wave(c, 0.22f, 13f, 26f, 0.6f));
        }

        // ---- The shapes carved in the plank -------------------------------------------------------------------------------

        /// <summary>The carved shapes' row: a bed's side and the gap between two shapes at most (reference units), the row's width at most, and the margin round it in its picture.</summary>
        private const float CarveCell = 40f, CarveRow = 680f, CarveMargin = 6f;

        /// <summary>The small plank's width; the page's own "Find:" burnt into it before the shapes: its letters' size, its width at most and the gap to the first shape (reference units).</summary>
        public const float PlankWidth = 980f, FindLetters = 64f, FindWidest = 150f, FindGap = 38f;

        /// <summary>
        /// "Find:" <paramref name="words"/> units wide and the carving <paramref name="carving"/> units wide (its picture's margins with it)
        /// one after the other in the middle of the plank: how far from its middle each one's is.
        /// </summary>
        public static (float Words, float Carving) PlankRow(float words, float carving)
        {
            float w = Math.Min(FindWidest, words), shapes = carving - (2f * CarveMargin), left = -(w + FindGap + shapes) / 2f;
            return (left + (w / 2f), left + w + FindGap + (shapes / 2f));
        }

        /// <summary>
        /// The row of shapes to find carved in the sign's plank: a bed's side and the gap for shapes <paramref name="columns"/> beds
        /// wide in all, so that six still fit, and the row's picture's size.
        /// </summary>
        public static (float Cell, float Gap, float Width, float Height) Carving(int shapes, int columns)
        {
            float gap = shapes <= 3 ? 84f : 30f;
            float cell = Math.Min(CarveCell, (CarveRow - (gap * (shapes - 1))) / Math.Max(1, columns));
            return (cell, gap, (columns * cell) + (gap * (shapes - 1)) + (2f * CarveMargin), (4f * cell) + (2f * CarveMargin));
        }

        /// <summary>
        /// The carving's picture, straight RGBA of <paramref name="w"/> × <paramref name="h"/> px for a box of the row's size:
        /// <paramref name="blocks"/> (reference units from the row's corner) cut into the wood as one hollow a shape, inlaid with cream
        /// so that they are read at a glance as what "Find:" will ask for, under the shade its upper left edge throws in it, a thread of light on
        /// its lower edge.
        /// </summary>
        public static byte[] Carved(int w, int h, Box[] blocks, float width, Rgba deep, Rgba floor, Rgba light)
        {
            var rgba = new byte[w * h * 4];
            float k = width / w;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float ux = (x + 0.5f) * k, uy = (y + 0.5f) * k;
                    float hollow = Cover(blocks, ux, uy, k), inner = Math.Min(hollow, Cover(blocks, ux - 1.5f, uy - 5f, k)), lit = Cover(blocks, ux, uy - 3f, k) * 0.8f;
                    float r = light.R * lit, g = light.G * lit, b = light.B * lit, a = lit;
                    Over(ref r, ref g, ref b, ref a, deep, hollow);
                    Over(ref r, ref g, ref b, ref a, floor, inner);
                    if (a <= 0.002f)
                    {
                        continue;
                    }

                    int i = ((y * w) + x) * 4;
                    rgba[i] = (byte)Math.Round(Math.Min(255f, r / a));
                    rgba[i + 1] = (byte)Math.Round(Math.Min(255f, g / a));
                    rgba[i + 2] = (byte)Math.Round(Math.Min(255f, b / a));
                    rgba[i + 3] = (byte)Math.Round(Clamp(a) * 255f);
                }
            }

            return rgba;
        }

        /// <summary>The blocks of a garden's shapes in the carving's row (reference units from its corner): each shape turned as it lies on the beds.</summary>
        public static Box[] CarvedBlocks(IReadOnlyList<GardenShape> shapes, out float width, out float height)
        {
            int columns = 0, count = 0;
            foreach (GardenShape shape in shapes)
            {
                (_, _, int w, _) = Reach(shape);
                columns += w;
                count += shape.Cells.Count;
            }

            (float cell, float gap, float across, float down) = Carving(shapes.Count, columns);
            var blocks = new Box[count];
            float left = CarveMargin;
            int n = 0;
            foreach (GardenShape shape in shapes)
            {
                (int x0, int y0, int w, int h) = Reach(shape);
                float top = (down - (h * cell)) / 2f;
                foreach ((int x, int y) in shape.Cells)
                {
                    blocks[n++] = new Box(left + ((x - x0) * cell), top + ((y - y0) * cell), left + ((x - x0 + 1) * cell), top + ((y - y0 + 1) * cell));
                }

                left += (w * cell) + gap;
            }

            width = across;
            height = down;
            return blocks;
        }

        private static (int X, int Y, int Width, int Height) Reach(GardenShape shape)
        {
            int x0 = int.MaxValue, y0 = int.MaxValue, x1 = 0, y1 = 0;
            foreach ((int x, int y) in shape.Cells)
            {
                x0 = Math.Min(x0, x);
                y0 = Math.Min(y0, y);
                x1 = Math.Max(x1, x);
                y1 = Math.Max(y1, y);
            }

            return (x0, y0, x1 - x0 + 1, y1 - y0 + 1);
        }

        /// <summary>How much of a pixel <paramref name="k"/> units wide at (x, y) the blocks cover, their edges a little soft.</summary>
        private static float Cover(Box[] blocks, float x, float y, float k)
        {
            float soft = Math.Max(1f, k * 1.2f), sum = 0f;
            foreach (Box b in blocks)
            {
                sum += Edge(x - b.Left, soft) * Edge(b.Right - x, soft) * Edge(y - b.Top, soft) * Edge(b.Bottom - y, soft);
            }

            return Math.Min(1f, sum);
        }

        /// <summary>A soft edge: two blocks side by side add up to one along it, so a shape has no seams.</summary>
        private static float Edge(float inside, float soft) => Clamp((inside / soft) + 0.5f);

        private static void Over(ref float r, ref float g, ref float b, ref float a, Rgba c, float cover)
        {
            r = (r * (1f - cover)) + (c.R * cover);
            g = (g * (1f - cover)) + (c.G * cover);
            b = (b * (1f - cover)) + (c.B * cover);
            a = (a * (1f - cover)) + cover;
        }
    }
}
