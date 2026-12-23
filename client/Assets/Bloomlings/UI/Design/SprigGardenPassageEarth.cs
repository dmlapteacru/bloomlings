using System;
using Sheet = Bloomlings.Client.UI.Design.SprigGardenPassageSheet;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>The passage's earth: the hole in it, its face and the lip round the hole, the clods, the heap, the sprouts, the worm, and what the bites throw.</summary>
    public static partial class SprigGardenPassage
    {
        /// <summary>The pull on what flies (units a second, a second).</summary>
        private const float Pull = 7400f;

        // ---- The hole: its four edges, each only ever one way -------------------------------------------------------------

        /// <summary>How far past the screen's edges the hole's stand when nothing of its lip and shade shows: the corners' share of half the screen, and the shade.</summary>
        private const float AwayShare = 0.305f, AwayX = 105f, AwayY = 125f;

        /// <summary>
        /// The hole in the earth at <paramref name="t"/>: shutting from all sides round the screen's middle down onto the sign's foot (its
        /// sides a little later than its ends, so it shuts round), then opening bite by bite. Null while there is none: before the
        /// earth comes, while it is shut and once it is gone.
        /// </summary>
        public static Box? Hole(PassageScene s, float t)
        {
            float w = s.Width, h = s.Height, ax = (w / 2f * AwayShare) + AwayX, ay = (h / 2f * AwayShare) + AwayY;
            if (t >= EarthAt && t < ShutAt)
            {
                float e = Span(t, EarthAt, CreepFor), u = Span(t, SurgeAt, ShutAt - SurgeAt);
                e = (0.82f * Out2(e)) + (0.18f * e);
                u = Mix(In2(u), Smooth(u), 0.35f);
                float v = (float)Math.Pow(u, 1.7);
                float left = Mix(-ax, w * 0.018f, e), top = Mix(-ay, h * -0.012f, e), right = w - left, bottom = Mix(h + ay, h * 0.97f, e);
                return new Box(Mix(left, s.FootX - 8f, v), Mix(top, s.FootY - 26f, u), Mix(right, s.FootX + 8f, v), Mix(bottom, s.FootY + 6f, v));
            }

            if (t >= BiteAt && t < OpenAt)
            {
                float a = Span(t, BiteAt, 0.13f), b = Span(t, Bite2At, OpenAt - Bite2At);
                a = (0.93f * Out3(a)) + (0.07f * Span(t, BiteAt, Bite2At - BiteAt));
                b = (0.5f * Out2(b)) + (0.5f * (float)Math.Pow(b, 1.3));
                float x = s.In1X - 130f, y = s.In1Y + 96f;
                Box one = s.Hole;
                return new Box(Mix(Mix(x - 20f, one.Left, a), -ax, b), Mix(Mix(y - 12f, one.Top, a), -ay, b), Mix(Mix(x + 20f, one.Right, a), w + ax, b), Mix(Mix(y + 12f, one.Bottom, a), h + ay, b));
            }

            return null;
        }

        /// <summary>
        /// The box all of the page that shows through <paramref name="hole"/> lies in, two units over it: the face covers everything round it
        /// (<see cref="FaceBoxes"/>), so the page need not be drawn there.
        /// </summary>
        public static Box Opening(Box hole) => Box.FromCenter(hole.CenterX, hole.CenterY, (hole.Width * Sheet.PlusLong) + 4f, (hole.Height * Sheet.PlusLong) + 4f);

        /// <summary>The whole earth's shake: the sign's landing, the blade's stabs and the bites.</summary>
        public static (float X, float Y) Jolt(float t)
        {
            float x = Shake(t, SignHitAt, 2f, 1.2f, 62f) + Shake(t, StabAt, -10f, 1.2f, 62f) + Shake(t, BiteAt, 8f, 1.2f, 62f) + Shake(t, Stab2At, 6f, 1.2f, 62f) + Shake(t, Bite2At, 6f, 1.2f, 62f);
            float y = Shake(t, SignHitAt, 14f, 1.4f, 55f) + Shake(t, StabAt, 11f, 1.4f, 55f) + Shake(t, BiteAt, -8f, 1.4f, 55f) + Shake(t, Stab2At, 7f, 1.4f, 55f) + Shake(t, Bite2At, -7f, 1.4f, 55f);
            return (x, y);
        }

        private static float Shake(float t, float at, float size, float phase, float speed) => t > at && t < at + 0.4f ? Wave(t - at, size, 13f, speed, phase) : 0f;

        /// <summary>The earth's face, its picture covering the screen with a little to spare for the shake: its upper left corner and its scale.</summary>
        public static (float Left, float Top, float Scale) Face(PassageScene s, float t)
        {
            float zoom = 1f + (0.05f * (1f - Out3(Span(t, EarthAt, 0.80f)))) + Wave(t - StabAt, 0.005f, 10f, 40f, 1.57f);
            float k = Math.Max(s.Width / Sheet.EarthWidth, s.Height / Sheet.EarthHeight) * 1.03f * zoom;
            (float jx, float jy) = Jolt(t);
            return ((s.Width / 2f) - (Sheet.EarthWidth * k / 2f) + jx, (s.Height / 2f) - (Sheet.EarthHeight * k / 2f) + jy, k);
        }

        /// <summary>
        /// The boxes the face is drawn in, clipped to the screen, into <paramref name="boxes"/> (eight at most), and how many: the whole
        /// screen while the earth is shut, else round the plus sign inside the hole's lip (<see cref="Sheet.PlusLong"/>).
        /// </summary>
        public static int FaceBoxes(PassageScene s, Box? hole, Box[] boxes)
        {
            int n = 0;
            if (hole is not Box h)
            {
                boxes[n++] = new Box(0f, 0f, s.Width, s.Height);
                return n;
            }

            float cx = h.CenterX, cy = h.CenterY, a = h.Width / 2f, b = h.Height / 2f;
            float la = a * Sheet.PlusLong, lb = b * Sheet.PlusLong, sa = a * Sheet.PlusShort, sb = b * Sheet.PlusShort;
            Add(s, boxes, ref n, 0f, 0f, s.Width, cy - lb);
            Add(s, boxes, ref n, 0f, cy + lb, s.Width, s.Height);
            Add(s, boxes, ref n, 0f, cy - lb, cx - la, cy + lb);
            Add(s, boxes, ref n, cx + la, cy - lb, s.Width, cy + lb);
            Add(s, boxes, ref n, cx - la, cy - lb, cx - sa, cy - sb);
            Add(s, boxes, ref n, cx + sa, cy - lb, cx + la, cy - sb);
            Add(s, boxes, ref n, cx - la, cy + sb, cx - sa, cy + lb);
            Add(s, boxes, ref n, cx + sa, cy + sb, cx + la, cy + lb);
            return n;
        }

        private static void Add(PassageScene s, Box[] boxes, ref int n, float left, float top, float right, float bottom)
        {
            var box = new Box(Math.Max(0f, left), Math.Max(0f, top), Math.Min(s.Width, right), Math.Min(s.Height, bottom));
            if (!box.IsEmpty)
            {
                boxes[n++] = box;
            }
        }

        /// <summary>
        /// The lip's picture in four strips round the clear box in its middle, in its own pixels (whole ones, so the strips meet).
        /// </summary>
        public static readonly Box[] RingStrips = Strips();

        private static Box[] Strips()
        {
            float cx = Sheet.RingWidth / 2f, cy = Sheet.RingHeight / 2f;
            float left = (float)Math.Ceiling(cx - (Sheet.HoleA * Sheet.Clear / Sheet.RingScale)), right = (float)Math.Floor(cx + (Sheet.HoleA * Sheet.Clear / Sheet.RingScale));
            float top = (float)Math.Ceiling(cy - (Sheet.HoleB * Sheet.Clear / Sheet.RingScale)), bottom = (float)Math.Floor(cy + (Sheet.HoleB * Sheet.Clear / Sheet.RingScale));
            return new[] { new Box(0f, 0f, Sheet.RingWidth, top), new Box(0f, bottom, Sheet.RingWidth, Sheet.RingHeight), new Box(0f, top, left, bottom), new Box(right, top, Sheet.RingWidth, bottom) };
        }

        /// <summary>The lip round the hole: its middle and its scale across and down; the first bite's thin warm light has the same.</summary>
        public static PassagePose Ring(PassageScene s, Box hole, float t, bool light = false)
        {
            (float jx, float jy) = Jolt(t);
            float alpha = !light ? 1f : t < BiteAt ? 0f : 0.9f * (1f - Span(t, BiteAt + 0.03f, 0.09f));
            return new PassagePose(hole.CenterX + (light ? 0f : jx * 0.5f), hole.CenterY + (light ? 0f : jy * 0.5f), hole.Width / 2f / Sheet.HoleA, hole.Height / 2f / Sheet.HoleB, 0f, alpha);
        }

        // ---- The clods on the hole's edge ----------------------------------------------------------------------------------

        /// <summary>Where they pile up as the hole shuts: rows from the top, each its clods, the first of them, half its width and its height over the sign's foot.</summary>
        private static readonly (int Clods, int First, float Wide, float Y)[] Pile = { (5, 0, 74f, -84f), (8, 5, 146f, -52f), (10, 13, 206f, -18f), (9, 23, 232f, 14f) };

        /// <summary>
        /// Clod <paramref name="i"/> on the edge of <paramref name="hole"/>: always about its own size, rolling in with the edge, piling up where
        /// the hole shuts and sinking into the heap there; pushed out with it as it opens.
        /// </summary>
        public static PassagePose Clod(PassageScene s, int i, float t, Box? hole)
        {
            PassageClod c = s.Clods[i];
            bool shutting = t < BiteAt;
            if (!shutting && i % PassageScene.Spared == PassageScene.Spared - 1)
            {
                return default;
            }

            Box h = hole ?? new Box(s.FootX - 8f, s.FootY - 26f, s.FootX + 8f, s.FootY + 6f);
            float a = h.Width / 2f, b = h.Height / 2f, room = 2f * (float)(Math.PI * Math.Sqrt(((a * a) + (b * b)) / 2f)) / PassageScene.ClodCount;
            (float x, float y) = PassageScene.Edge(c.Place, a, b);
            float far = Math.Max(1e-3f, (float)Math.Sqrt((x * x) + (y * y))), k = Math.Min(1.4f, c.Size * Mix(0.66f, 1.26f, Clamp((room - 55f) / 180f)));
            float px, py, turn;
            if (shutting)
            {
                float pile = 1f - Clamp(Math.Min(a, b) / 250f);
                (float ox, float oy) = PassageScene.Edge(c.Place, s.Width * 0.75f, s.Height * 0.7f);
                float run = (float)Math.Sqrt(((ox - x) * (ox - x)) + ((oy - y) * (oy - y)));
                (int clods, int first, float wide, float high) = PileRow(i);
                k = Mix(k, 0.50f + (0.22f * c.Late), pile);
                float heapX = s.FootX + ((((i - first + 0.5f) / clods * 2f) - 1f) * wide) + ((c.Late - 0.5f) * 34f), heapY = s.FootY + high + ((c.Outward - 0.3f) * 24f);
                px = Mix(h.CenterX + x + (x / far * 168f * k * c.Outward), heapX, pile);
                py = Mix(h.CenterY + y + (y / far * 168f * k * c.Outward), heapY, pile);
                py -= Math.Abs(Sin((run * 0.011f) + c.Phase)) * (16f + (26f * c.Late)) * Clamp(Span(t, EarthAt, 0.15f) * 2f) * (1f - pile);
                turn = c.Turn + (Math.Min(70f, run * 0.07f) * (x > 0f ? -1f : 1f));
                float sink = Clamp((t - (ShutAt - 0.01f + (0.05f * c.Late))) / 0.09f);
                k *= 1f - Smooth(sink);
                py += 14f * sink;
            }
            else
            {
                float grow = t < Bite2At ? Clamp(Back(Span(t, BiteAt + (0.01f * c.Late), 0.10f), 1.2f)) : 1f, pushed = Span(t, Bite2At, 0.24f);
                k *= Mix(0.35f, 1f, grow);
                px = h.CenterX + x + (x / far * 168f * k * c.Outward);
                py = h.CenterY + y + (y / far * 168f * k * c.Outward) - (22f * Sin((float)Math.PI * Span(t, Bite2At, 0.2f)) * c.Late);
                turn = c.Turn + (60f * Span(t, BiteAt, 0.2f) * (c.Late - 0.5f)) + (70f * pushed * (x > 0f ? 1f : -1f) * (0.5f + c.Late));
            }

            (float jx, float jy) = Jolt(t);
            return new PassagePose(px + (jx * 0.5f), py + (jy * 0.5f), k, k, turn);
        }

        private static (int Clods, int First, float Wide, float Y) PileRow(int i)
        {
            foreach ((int Clods, int First, float Wide, float Y) row in Pile)
            {
                if (i < row.First + row.Clods)
                {
                    return row;
                }
            }

            return Pile[Pile.Length - 1];
        }

        // ---- What stands in the earth ---------------------------------------------------------------------------------------

        /// <summary>The heap the post stands in: it swells where the hole shut, gives at the sign's landing, rises under the blade and is flung with the first bite.</summary>
        public static PassagePose Heap(PassageScene s, float t)
        {
            float m = Span(t, HeapAt, 0.10f);
            if (m <= 0f || t >= BiteAt + 0.034f)
            {
                return default;
            }

            float squash = Wave(t - SignHitAt, 0.13f, 12f, 36f, 1.57f) + Wave(t - StabAt, 0.11f, 12f, 36f, 1.57f);
            float e = Back(m, 1.4f), lift = In2(Span(t, LeverAt, BiteAt - LeverAt)), gone = Span(t, BiteAt - 0.001f, 0.035f);
            (float jx, float jy) = Jolt(t);
            return new PassagePose(s.FootX + jx - (14f * lift), s.FootY + 34f + jy - (20f * lift), Mix(0.45f, 1f, e) * (1f + (squash * 0.5f)) * (1f + (0.20f * gone)), e * (1f - squash) * (1f + (0.20f * lift) + (0.30f * gone)), -3f * lift, 1f - gone);
        }

        /// <summary>The earth the blade pushes up, lying over the end of what shows of it from its first moment to the bite.</summary>
        public static PassagePose Welt(PassageScene s, bool second, float t)
        {
            float stab = second ? Stab2At : StabAt, lever = second ? Lever2At : LeverAt, bite = second ? Bite2At : BiteAt;
            if (t < stab || t >= bite)
            {
                return default;
            }

            float lean = second ? Lean2 + 5f : Lean1, size = second ? 0.96f : 1.04f, a = Radians(lean);
            float k = size * Back(Mix(0.35f, 1f, Span(t, stab, 0.06f)), 2f), l = In2(Span(t, lever, bite - lever));
            (float jx, float jy) = Jolt(t);
            return new PassagePose((second ? s.In2X : s.In1X) + jx - (10f * l) + (46f * Cos(a)), (second ? s.In2Y : s.In1Y) + jy - (16f * l) + (46f * Sin(a)), k * (1f + (0.12f * l)), k * (1f + (0.22f * l)), lean + (8f * l));
        }

        /// <summary>The cracks the first stab runs through the earth.</summary>
        public static PassagePose Cracks(PassageScene s, float t)
        {
            float k = Mix(0.7f, 1.9f, Out2(Span(t, StabAt, 0.07f)));
            return t < StabAt || t >= BiteAt + 0.03f ? default : new PassagePose(s.In1X - 90f, s.In1Y + 66f, k, k, -38f, 0.95f * (1f - Span(t, BiteAt, 0.03f)));
        }

        /// <summary>What pushes up on the fresh earth round the post, from its foot (units), its size and how late it comes: three sprouts and a daisy.</summary>
        private static readonly (float X, float Y, float Size, float Late)[] Growing = { (-236f, 66f, 0.98f, 0f), (262f, 74f, 0.86f, 0.07f), (-148f, 104f, 0.50f, 0.12f), (-372f, 128f, 0.62f, 0.16f) };

        public const int Sprouts = 4;

        /// <summary>The daisy's picture, the owner's of his Earth Day park (the Decor folder), 267 × 378.</summary>
        public const string DaisyPicture = "earthday-daisy";

        /// <summary>Which of them is the owner's daisy; the others are the sheet's sprouts, the first its first and the rest its second.</summary>
        public const int Daisy = 2;

        /// <summary>Sprout <paramref name="i"/>: pushing up, swaying, and flung away by the first bite.</summary>
        public static PassagePose Sprout(PassageScene s, int i, float t)
        {
            (float dx, float dy, float size, float late) = Growing[i];
            float u = Span(t, SproutsAt + late, 0.22f), gone = Span(t, BiteAt + (0.008f * i), 0.30f);
            if (u <= 0f || gone >= 1f)
            {
                return default;
            }

            float e = Back(u, 2.4f), d = t - SproutsAt - late, side = dx > 0f ? 1f : -1f;
            float turn = Wave(d, 13f, 7f, 21f) + (3.2f * Sin((d * 3.6f) + (i * 1.9f)) * Clamp(d * 2f)) + Wave(t - StabAt, 15f, 8f, 26f) + (260f * side * gone);
            (float jx, float jy) = t < BiteAt ? Jolt(t) : (0f, 0f);
            float w = gone * 0.30f, x = s.FootX + dx + jx + ((dx > 0f ? 2100f : -1900f) * w) + (dx * 0.6f * gone), y = s.FootY + dy + jy - (1900f * w) + (0.5f * Pull * w * w);
            float k = size * Mix(1f, 0.35f, Span(gone, 0.55f, 0.45f));
            return new PassagePose(x, y, k * Mix(0.6f, 1f, e), k * e, turn);
        }

        /// <summary>The soft shade a sprout stands in, until it is flung away.</summary>
        public static PassagePose SproutShade(PassageScene s, int i, float t)
        {
            PassagePose p = Sprout(s, i, t);
            if (!p.Shows || t >= BiteAt)
            {
                return default;
            }

            float k = Growing[i].Size * Clamp(Back(Span(t, SproutsAt + Growing[i].Late, 0.22f), 2.4f));
            return new PassagePose(p.X + 4f, p.Y + 2f, 1.25f * k, 0.28f * k, 0f, 0.55f);
        }

        /// <summary>
        /// A worm at the left: first the earth stirs, then its hole is there, then it looks out, sways, and ducks from the blade. Its hole,
        /// itself (<paramref name="hidden"/> of its height still under the earth, from its foot up, in the sheet's pixels), and the crumbs over its foot.
        /// </summary>
        public static (PassagePose Hole, PassagePose Worm, PassagePose Crumbs) Worm(PassageScene s, float t, out float hidden)
        {
            hidden = 0f;
            float stir = Span(t, WormAt - 0.16f, 0.16f);
            if (stir <= 0f || !Shut(t))
            {
                return default;
            }

            (float jx, float jy) = Jolt(t);
            float g = Back(stir, 1.8f), x = (150f * s.Width / 1080f) + jx, y = s.FootY - 205f + jy, d = t - WormAt;
            float up = Back(Span(t, WormAt, 0.24f), 1.6f) * (1f - In2(Span(t, StabAt, 0.08f)));
            PassagePose worm = default;
            if (d > 0f && up > 0.01f)
            {
                hidden = (1f - up) * Sheet.Worm.AnchorY;
                worm = new PassagePose(x - 4f, y + 12f + hidden, 1f, 1f, 6f * Sin(d * 6.5f) * up);
            }

            return (new PassagePose(x, y, 0.95f * g, 0.95f * g * Mix(0.8f, 1f, Clamp(up))), worm, new PassagePose(x, y + 13f, Mix(0.5f, 1f, g), g));
        }

        /// <summary>A star that lights a buried crystal now and then while the sign is read: when, where in the earth's picture (its pixels), and how big.</summary>
        private static readonly (float At, float X, float Y, float Size)[] Lights = { (1.54f, 205f, 440f, 1.5f), (1.78f, 972f, 975f, 1.4f), (1.98f, 806f, 1985f, 1.5f), (1.68f, 402f, 2180f, 1.3f) };

        public const int CrystalLights = 4;

        public static PassagePose CrystalLight(PassageScene s, int i, float t)
        {
            (float at, float x, float y, float size) = Lights[i];
            float u = Span(t, at, 0.32f);
            if (u <= 0f || u >= 1f)
            {
                return default;
            }

            (float left, float top, float k) = Face(s, t);
            float grow = size * Sin((float)Math.PI * u);
            return new PassagePose(left + (x * k), top + (y * k), grow, grow, 55f * u);
        }

        // ---- What the blows throw -------------------------------------------------------------------------------------------

        /// <summary>A crumb thrown up, falling back and gone.</summary>
        public static PassagePose Crumb(PassageScene s, int i, float t)
        {
            PassageThrow c = s.Crumbs[i];
            float u = (t - c.At) / c.Time, k = t - c.At;
            if (u <= 0f || u >= 1f)
            {
                return default;
            }

            float size = c.Size * Math.Min(1f, 0.4f + (u * 6f)) * (1f - In2(Span(u, 0.72f, 0.28f)));
            return new PassagePose(c.X + (c.SpeedX * k), c.Y + (c.SpeedY * k) + (0.5f * Pull * k * k), size, size, c.Spin * k);
        }

        /// <summary>A puff of the earth's dust, spreading and thinning.</summary>
        public static PassagePose Puff(PassageScene s, int i, float t)
        {
            PassageThrow c = s.Puffs[i];
            float u = (t - c.At) / c.Time;
            if (u <= 0f || u >= 1f)
            {
                return default;
            }

            float k = c.Size * Mix(0.45f, 1.2f, Out3(u));
            return new PassagePose(c.X, c.Y - (60f * Out2(u)), k, k * 0.85f, 20f * u, 0.95f * (float)Math.Pow(1f - u, 1.2));
        }

        /// <summary>A leaf thrown off the sign, turning over as it goes.</summary>
        public static PassagePose Leaf(PassageScene s, int i, float t)
        {
            PassageThrow c = s.Leaves[i];
            float k = t - c.At, u = k / c.Time;
            if (u <= 0f || u >= 1f)
            {
                return default;
            }

            float size = c.Size * Math.Min(1f, 0.3f + (u * 6f)) * (1f - Smooth(Span(u, 0.70f, 0.30f)));
            return new PassagePose(c.X + (c.SpeedX * k), c.Y + (c.SpeedY * k) + (0.5f * 4200f * k * k), size * (0.45f + (0.55f * Math.Abs(Cos((u * 5f) + c.Turn)))), size, c.Turn + (c.Spin * u));
        }

        /// <summary>So long the clods ride up on the blade before they fly off it.</summary>
        private const float Held = 0.055f;

        /// <summary>
        /// The clods the bites throw: the bite, how long after it each leaves the blade (none: at once), how long it flies, how fast, which of
        /// the sheet's five, its size, its spin, and where on the blade it rode (up from its tip, and aside); the first two of each bite
        /// hide the blade's tip as it comes out of the earth.
        /// </summary>
        private static readonly (bool Second, float Rides, float Time, float SpeedX, float SpeedY, int Kind, float Size, float Spin, float Up, float Aside)[] Thrown =
        {
            (false, Held, 0.24f, 1500f, -2300f, 1, 1.14f, 300f, 84f, -8f), (false, Held, 0.24f, 850f, -3000f, 3, 0.84f, 260f, 176f, 34f),
            (false, 0f, 0.23f, -3300f, -1500f, 0, 0.76f, -300f, 60f, -190f), (false, 0f, 0.23f, -1900f, -3300f, 4, 0.58f, -330f, 20f, -250f),
            (true, Held, 0.16f, 900f, -2900f, 2, 1.06f, 260f, 74f, 0f), (true, Held, 0.15f, 250f, -3400f, 0, 0.62f, -260f, 165f, -30f),
        };

        public const int ThrownClods = 6;

        /// <summary>Which of the sheet's clods thrown clod <paramref name="i"/> is.</summary>
        public static int ThrownKind(int i) => Thrown[i].Kind;

        public static PassagePose ThrownClod(PassageScene s, int i, float t)
        {
            (bool second, float rides, float time, float vx, float vy, _, float size, float spin, float up, float aside) = Thrown[i];
            float bite = second ? Bite2At : BiteAt, off = bite + rides, k = Math.Max(0f, t - off), u = k / time;
            if (t < bite || u >= 1f)
            {
                return default;
            }

            PassageTrowel blade = Trowel(s, Math.Min(t, off));
            float a = Radians(blade.Lean), x = blade.X + (Sin(a) * up) + (Cos(a) * aside), y = blade.Y - (Cos(a) * up) + (Sin(a) * aside);
            float grow = size * Math.Min(1f, 0.7f + ((t - bite) / 0.04f)) * (1f + (0.22f * u)) * (1f - Smooth(Span(u, 0.66f, 0.34f)));
            return new PassagePose(x + (vx * k), y + (vy * k) + (0.5f * Pull * k * k), grow, grow, (blade.Lean * 0.3f) + (spin * k * 2f));
        }
    }
}
