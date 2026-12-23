using System;
using Sheet = Bloomlings.Client.UI.Design.SprigGardenPassageSheet;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>The passage's earth: its face, the trench dug in it and that trench's four broken edges, the heap, the sprouts, the beetle, and what the bites throw.</summary>
    public static partial class SprigGardenPassage
    {
        /// <summary>The pull on what flies (units a second, a second).</summary>
        private const float Pull = 7400f;

        // ---- The trench: its four edges, each only ever one way ---------------------------------------------------------

        /// <summary>How far past the screen's edges the trench's go: nothing of its broken sides is left in view then (<see cref="Sheet.LipLeftIn"/> and the others).</summary>
        private const float AwayTop = 250f, AwayLeft = 170f, AwayBottom = 100f, AwayRight = 130f;

        /// <summary>
        /// The second bite breaks the side walls and the lower edge first: they are out of view by this share of its way, and then only the
        /// upper edge goes on up. So the side walls are never asked to be longer than their pictures, however tall the phone is.
        /// </summary>
        private const float SidesGone = 0.50f;

        /// <summary>
        /// The trench in the earth at <paramref name="t"/>, a box: a low split under the blade, torn open to the left over five frames by the
        /// first bite; it goes on giving way while the blade comes for the second, which takes all the rest. Null while there is none: before the first bite and
        /// once the earth is gone.
        /// </summary>
        public static Box? Hole(PassageScene s, float t)
        {
            if (t < BiteAt || t >= OpenAt)
            {
                return null;
            }

            Box one = s.Hole;
            float a = Span(t, BiteAt, 0.085f), c = Span(t, BiteAt + 0.06f, Bite2At - BiteAt - 0.06f), b = Span(t, Bite2At, OpenAt - Bite2At);
            a = (0.60f * a) + (0.40f * Smooth(a));
            b = (0.30f * b) + (0.30f * Out2(b)) + (0.40f * Smooth(b));
            float side = Math.Min(1f, b / SidesGone);
            return new Box(
                Mix(Mix(Mix(s.In1X - 170f, one.Left, a), one.Left - 78f, c), -AwayLeft, side), Mix(Mix(Mix(s.In1Y - 10f, one.Top, a), one.Top - 158f, c), -AwayTop, b),
                Mix(Mix(Mix(s.In1X - 40f, one.Right, a), one.Right + 34f, c), s.Width + AwayRight, side), Mix(Mix(Mix(s.In1Y + 60f, one.Bottom, a), one.Bottom + 18f, c), s.Height + AwayBottom, side));
        }

        /// <summary>
        /// How much of the page the trench has laid open, 0 to 1. It only grows, and never stands still, from the first bite until all of
        /// it is.
        /// </summary>
        public static float Opened(PassageScene s, float t)
        {
            if (Hole(s, t) is not Box h)
            {
                return t < BiteAt ? 0f : 1f;
            }

            return Math.Max(0f, Math.Min(s.Width, h.Right) - Math.Max(0f, h.Left)) * Math.Max(0f, Math.Min(s.Height, h.Bottom) - Math.Max(0f, h.Top)) / (s.Width * s.Height);
        }

        /// <summary>The earth's face is drawn up to so far outside the trench's box; the broken edges cover its cut and reach in from there.</summary>
        private const float FaceFrom = 20f;

        /// <summary>
        /// The box all of the page that still shows lies in: under the sliding earth's foot, then in the trench. The face covers the rest,
        /// so the page need not be drawn there; null where all of it shows, before the slide and once the earth is gone.
        /// </summary>
        public static Box? Seen(PassageScene s, float t)
        {
            if (t >= SlideAt && t < ShutAt)
            {
                return new Box(0f, Math.Max(0f, Math.Min(s.Height, FaceFoot(s, t)) - 2f), s.Width, s.Height);
            }

            return Hole(s, t) is Box h ? new Box(h.Left - FaceFrom - 2f, h.Top - FaceFrom - 2f, h.Right + FaceFrom + 2f, h.Bottom + FaceFrom + 2f) : (Box?)null;
        }

        /// <summary>The whole earth's shake: the sign's landing, the blade's stabs and the bites; small, for the whole screen goes with it (<see cref="Shaken"/>).</summary>
        public static (float X, float Y) Jolt(float t)
        {
            float x = Shake(t, SignHitAt, 2f, 1.2f, 62f) + Shake(t, StabAt, -10f, 1.2f, 62f) + Shake(t, BiteAt, 8f, 1.2f, 62f) + Shake(t, Stab2At, 6f, 1.2f, 62f) + Shake(t, Bite2At, 6f, 1.2f, 62f);
            float y = Shake(t, SignHitAt, 14f, 1.4f, 55f) + Shake(t, StabAt, 11f, 1.4f, 55f) + Shake(t, BiteAt, -8f, 1.4f, 55f) + Shake(t, Stab2At, 7f, 1.4f, 55f) + Shake(t, Bite2At, -7f, 1.4f, 55f);
            return (x, y);
        }

        private static float Shake(float t, float at, float size, float phase, float speed) => t > at && t < at + 0.4f ? Wave(t - at, size * Shaken, 13f, speed, phase) : 0f;

        /// <summary>How much of the blows' first size the shake has: a third since the owner's word of 2026-12-23 from the phone, "it ripples a lot".</summary>
        private const float Shaken = 0.33f;

        /// <summary>
        /// The earth's face: the upper left corner of its picture and its scale. It covers the screen with a little to spare for the shake,
        /// its foot just under the screen's; while the slide comes down it hangs from its moving foot (<see cref="FaceFoot"/>).
        /// </summary>
        public static (float Left, float Top, float Scale) Face(PassageScene s, float t)
        {
            float zoom = 1f + Wave(t - StabAt, 0.005f, 10f, 40f, 1.57f), k = Math.Max(s.Width * 1.03f / Sheet.EarthWidth, (s.Height + (2f * Spare)) / Sheet.EarthHeight);
            float middle = FaceFoot(s, t) - (Sheet.EarthHeight * k / 2f);
            (float jx, float jy) = Jolt(t);
            k *= zoom;
            return (Math.Min(0f, (s.Width / 2f) - (Sheet.EarthWidth * k / 2f) + jx), Math.Min(0f, middle - (Sheet.EarthHeight * k / 2f) + jy), k);
        }

        /// <summary>
        /// The boxes the face is drawn in, clipped to the screen, into <paramref name="boxes"/> (four at most), and how many: the whole
        /// screen, or all of it round the trench.
        /// </summary>
        public static int FaceBoxes(PassageScene s, Box? hole, Box[] boxes)
        {
            int n = 0;
            if (hole is not Box h)
            {
                boxes[n++] = new Box(0f, 0f, s.Width, s.Height);
                return n;
            }

            float left = h.Left - FaceFrom, top = h.Top - FaceFrom, right = h.Right + FaceFrom, bottom = h.Bottom + FaceFrom;
            Add(s, boxes, ref n, 0f, 0f, s.Width, top);
            Add(s, boxes, ref n, 0f, bottom, s.Width, s.Height);
            Add(s, boxes, ref n, 0f, top, left, bottom);
            Add(s, boxes, ref n, right, top, s.Width, bottom);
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

        /// <summary>A side's strip is cut so far beyond the trench's corner, where the next one lies over the cut (units).</summary>
        private const float Corner = 48f;

        /// <summary>How many pieces the trench's edges are at most.</summary>
        public const int LipPieces = 5;

        /// <summary>
        /// The trench's four broken edges into <paramref name="pieces"/> (of the edges' sheet), one over the end of the one before, and how
        /// many. Each keeps its own thickness: as the trench grows they move out with its sides and more of their length comes into use, so
        /// it is never a rim that stretches. The right one's lower end is laid once more over the bottom one's.
        /// </summary>
        public static int Lips(PassageScene s, Box hole, float t, PassagePiece[] pieces)
        {
            int n = 0;
            (float jx, float jy) = Jolt(t);
            (jx, jy) = (jx * 0.5f, jy * 0.5f);
            float across = hole.Width + (2f * Corner), down = hole.Height + (2f * Corner);
            float topLong = Sheet.LipTop.Source.Width * Sheet.EdgeScale, sideLong = Sheet.LipRight.Source.Height * Sheet.EdgeScale, rightWide = Sheet.LipRight.Source.Width * Sheet.EdgeScale, bottomTall = Sheet.LipBottom.Source.Height * Sheet.EdgeScale;
            float outLeft = hole.Left - Sheet.LipSoil + jx, outTop = hole.Top - Sheet.LipSoil + jy, outRight = hole.Right + Sheet.LipSoil + jx, outBottom = hole.Bottom + Sheet.LipSoil + jy;
            // While the trench is still low its upper wall hangs less far into it: beds and frame show in it from its first frames, never a dark pit.
            float raised = Math.Min(80f, Math.Max(0f, 140f - (0.3f * hole.Height)));
            Piece(s, pieces, ref n, Sheet.LipRight, outRight - rightWide, outBottom - sideLong, 0f, sideLong - Sheet.LipSoil - down + Corner - raised, rightWide, sideLong);
            Piece(s, pieces, ref n, Sheet.LipTop, outRight - topLong, outTop - raised, topLong - Sheet.LipSoil - across + Corner, 0f, topLong, float.MaxValue);
            Piece(s, pieces, ref n, Sheet.LipLeft, outLeft, outTop, 0f, 0f, float.MaxValue, Sheet.LipSoil + down - Corner);
            Piece(s, pieces, ref n, Sheet.LipBottom, outLeft, outBottom - bottomTall, 0f, 0f, Sheet.LipSoil + across - Corner, float.MaxValue);
            Piece(s, pieces, ref n, Sheet.LipRight, outRight - rightWide, outBottom - sideLong, 0f, sideLong - Sheet.LipSoil - Math.Min(240f, hole.Height - 20f), rightWide, sideLong);
            return n;
        }

        /// <summary>The part of a strip from (left, top) to (right, bottom), in units from its corner at (x, y): cut at its picture's whole pixels; none where it is off the screen.</summary>
        private static void Piece(PassageScene s, PassagePiece[] pieces, ref int n, PassageCell cell, float x, float y, float left, float top, float right, float bottom)
        {
            float k = cell.Scale, l = Math.Max(0f, (float)Math.Floor(left / k)), a = Math.Max(0f, (float)Math.Floor(top / k));
            float r = Math.Min(cell.Source.Width, (float)Math.Ceiling(right / k)), b = Math.Min(cell.Source.Height, (float)Math.Ceiling(bottom / k));
            var to = new Box(x + (l * k), y + (a * k), x + (r * k), y + (b * k));
            if (r > l && b > a && to.Right > 0f && to.Bottom > 0f && to.Left < s.Width && to.Top < s.Height)
            {
                pieces[n++] = new PassagePiece(new Box(cell.Source.Left + l, cell.Source.Top + a, cell.Source.Left + r, cell.Source.Top + b), to);
            }
        }

        // ---- The clods the first bite broke loose ------------------------------------------------------------------------

        /// <summary>Where they lie at the trench's edge (shares of its half axes from its middle), their size, turn, how late each comes and which of the sheet's five it is: no two alike, and none in a row.</summary>
        private static readonly (float X, float Y, float Size, float Turn, float Late, int Kind)[] Lying =
        {
            (-1.0f, -0.55f, 0.62f, -20f, 0.1f, 0), (-0.98f, 0.55f, 0.44f, 30f, 0.7f, 2), (-1.10f, 0.10f, 0.56f, 8f, 0.4f, 1), (1.06f, 0.70f, 0.40f, 40f, 0.5f, 2),
        };

        public const int LooseClods = 4;

        public static int LooseKind(int i) => Lying[i].Kind;

        /// <summary>A clod the first bite broke loose, carried off by the edge it lies at.</summary>
        public static PassagePose Loose(PassageScene s, int i, float t)
        {
            if (Hole(s, t) is not Box h)
            {
                return default;
            }

            (float x, float y, float size, float turn, float late, _) = Lying[i];
            float k = size * (t < Bite2At ? Math.Max(0f, Back(Span(t, BiteAt + 0.02f + (0.05f * late), 0.10f), 1.2f)) : 1f), lift = 40f * late * Sin((float)Math.PI * Span(t, Bite2At, 0.2f));
            (float jx, float jy) = Jolt(t);
            return new PassagePose(h.CenterX + (x * h.Width / 2f) + (jx * 0.5f), h.CenterY + (y * h.Height / 2f) + (jy * 0.5f) - lift, k, k,
                turn + (60f * Span(t, BiteAt, 0.2f) * (late - 0.5f)) + (80f * Span(t, Bite2At, 0.24f) * (x > 0f ? 1f : -1f) * (0.5f + late)));
        }

        /// <summary>
        /// The clods over the joints of the trench's edges, where one side's straight inner line would run on over the next one's soil: down
        /// the lower right corner, where the right side lies over the bottom one, and one over each of the others. The corner each lies at
        /// (-1 the left or upper side, 1 the right or lower one), its place from there (units), size, turn and which of the sheet's five it
        /// is, the one with grass among them.
        /// </summary>
        private static readonly (float X, float Y, float Aside, float Down, float Size, float Turn, int Kind)[] Jointed =
        {
            (1f, 1f, 34f, 170f, 0.54f, 38f, 2), (1f, 1f, -74f, 100f, 0.72f, -10f, 3), (1f, 1f, -40f, 14f, 0.56f, -24f, 0),
            (1f, -1f, 34f, -34f, 0.52f, 20f, 2), (-1f, -1f, -30f, -30f, 0.50f, 15f, 0), (-1f, 1f, -36f, 26f, 0.52f, -30f, 2),
        };

        public const int JointClods = 6;

        public static int JointKind(int i) => Jointed[i].Kind;

        /// <summary>A clod over a joint of the trench's edges: there with them from the first bite on, and carried off with its corner.</summary>
        public static PassagePose Joint(PassageScene s, int i, float t)
        {
            if (Hole(s, t) is not Box h)
            {
                return default;
            }

            (float x, float y, float aside, float down, float size, float turn, _) = Jointed[i];
            float k = size * Mix(0.6f, 1f, Span(t, BiteAt, 0.03f));
            (float jx, float jy) = Jolt(t);
            return new PassagePose(h.CenterX + (x * h.Width / 2f) + aside + (jx * 0.5f), h.CenterY + (y * h.Height / 2f) + down + (jy * 0.5f), k, k, turn + (12f * Span(t, BiteAt, Bite2At - BiteAt)));
        }

        // ---- What stands in the earth ---------------------------------------------------------------------------------------

        /// <summary>The heap the post stands in: it swells round the sign's foot, gives at its landing, rises under the blade and is eaten by the trench, never thrown.</summary>
        public static PassagePose Heap(PassageScene s, float t)
        {
            float m = Span(t, HeapAt, HeapFor);
            if (m <= 0f || t >= Bite2At)
            {
                return default;
            }

            float squash = t < BiteAt - 0.02f ? Wave(t - SignHitAt, 0.13f, 12f, 36f, 1.57f) + Wave(t - StabAt, 0.11f, 12f, 36f, 1.57f) : 0f;
            float e = Back(m, 1.4f), lift = In2(Span(t, LeverAt, BiteAt - LeverAt)) * (1f - Span(t, BiteAt, 0.08f));
            (float jx, float jy) = Jolt(t);
            return new PassagePose(s.FootX + jx - (14f * lift), s.FootY + 34f + jy - (20f * lift), Mix(0.45f, 1f, e) * (1f + (squash * 0.5f)), Math.Max(0.35f, e) * (1f - squash) * (1f + (0.20f * lift)));
        }

        /// <summary>
        /// The heap as the first bite bursts it: over the trench's fresh edges for three frames more, heaved up, spreading and thinning, so
        /// that it gives way to them and is not simply gone.
        /// </summary>
        public static PassagePose HeapBursts(PassageScene s, float t)
        {
            float m = Span(t, BiteAt, 0.058f);
            if (t < BiteAt || m >= 1f)
            {
                return default;
            }

            PassagePose at = Heap(s, BiteAt - 0.001f);
            return new PassagePose(at.X - (16f * m), at.Y - (34f * Out2(m)), at.ScaleX * (1f + (0.20f * Out2(m))), at.ScaleY * (1f + (0.12f * m)), 0f, 1f - (m * m * (0.4f + (0.6f * m))));
        }

        /// <summary>
        /// What is left of the heap round the trench into <paramref name="pieces"/> (four at most, of the sheet), and how many: all of it
        /// outside the trench's box; the broken edges lie over the cut.
        /// </summary>
        public static int HeapLeft(PassageScene s, Box hole, float t, PassagePiece[] pieces)
        {
            int n = 0;
            PassagePose at = Heap(s, t);
            if (!at.Shows)
            {
                return n;
            }

            Box cell = Sheet.Heap.Source;
            float x = at.X - (Sheet.Heap.AnchorX * at.ScaleX), y = at.Y - (Sheet.Heap.AnchorY * at.ScaleY);
            float left = Pixel((hole.Left - 14f - x) / at.ScaleX, cell.Width), right = Pixel((hole.Right + 14f - x) / at.ScaleX, cell.Width);
            float top = Pixel((hole.Top - 14f - y) / at.ScaleY, cell.Height), bottom = Pixel((hole.Bottom + 14f - y) / at.ScaleY, cell.Height);
            HeapPiece(pieces, ref n, at, x, y, 0f, 0f, cell.Width, top);
            HeapPiece(pieces, ref n, at, x, y, 0f, bottom, cell.Width, cell.Height);
            HeapPiece(pieces, ref n, at, x, y, 0f, top, left, bottom);
            HeapPiece(pieces, ref n, at, x, y, right, top, cell.Width, bottom);
            return n;
        }

        private static float Pixel(float v, float most) => Math.Max(0f, Math.Min(most, (float)Math.Round(v)));

        private static void HeapPiece(PassagePiece[] pieces, ref int n, PassagePose at, float x, float y, float left, float top, float right, float bottom)
        {
            Box cell = Sheet.Heap.Source;
            if (right > left && bottom > top)
            {
                pieces[n++] = new PassagePiece(new Box(cell.Left + left, cell.Top + top, cell.Left + right, cell.Top + bottom), new Box(x + (left * at.ScaleX), y + (top * at.ScaleY), x + (right * at.ScaleX), y + (bottom * at.ScaleY)));
            }
        }

        /// <summary>The earth the blade pushes up, lying over the end of what shows of it from its first moment to the bite: it swells as the blade goes in, over three or four frames.</summary>
        public static PassagePose Welt(PassageScene s, bool second, float t)
        {
            float stab = second ? Stab2At : StabAt, lever = second ? Lever2At : LeverAt, bite = second ? Bite2At : BiteAt;
            if (t < stab || t >= bite)
            {
                return default;
            }

            float lean = second ? Lean2 + 5f : Lean1, size = second ? 0.96f : 1.04f, a = Radians(lean);
            float k = size * Mix(0.30f, 1f, Out2(Span(t, stab, second ? 0.03f : 0.06f))), l = In2(Span(t, lever, bite - lever));
            (float jx, float jy) = Jolt(t);
            return new PassagePose((second ? s.In2X : s.In1X) + jx - (10f * l) + (46f * Cos(a)), (second ? s.In2Y : s.In1Y) + jy - (16f * l) + (46f * Sin(a)), k * (1f + (0.12f * l)), k * (1f + (0.22f * l)), lean + (8f * l));
        }

        /// <summary>The cracks the first stab runs through the earth, longer every frame, until it breaks along them.</summary>
        public static PassagePose Cracks(PassageScene s, float t)
        {
            float k = Mix(0.12f, 1.9f, Out2(Span(t, StabAt, 0.10f)));
            return t < StabAt || t >= BiteAt - 0.02f ? default : new PassagePose(s.In1X - 90f, s.In1Y + 66f, k, k, -38f, 0.95f);
        }

        /// <summary>What pushes up on the fresh earth round the post, from its foot (units), its size and how late it comes: three sprouts and a daisy.</summary>
        private static readonly (float X, float Y, float Size, float Late)[] Growing = { (-236f, 66f, 0.98f, 0f), (262f, 74f, 0.86f, 0.07f), (-148f, 104f, 0.50f, 0.12f), (-372f, 128f, 0.62f, 0.16f) };

        public const int Sprouts = 4;

        /// <summary>The daisy's picture, the owner's of his Earth Day park (the Decor folder), 267 × 378.</summary>
        public const string DaisyPicture = "earthday-daisy";

        /// <summary>Which of them is the owner's daisy; the others are the sheet's sprouts, the first its first and the rest its second.</summary>
        public const int Daisy = 2;

        /// <summary>The sprout where the blade goes in: it rides up on the bulge in front of the blade, and is thrown off it.</summary>
        public const int OnTheBulge = 1;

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
            if (i == OnTheBulge)
            {
                float up = Smooth(Span(t, StabAt, 0.07f)), heave = In2(Span(t, LeverAt, BiteAt - LeverAt));
                (x, y, turn) = (x + (26f * up) + (10f * heave), y - (44f * up) - (30f * heave), turn + (12f * up) + (16f * heave));
            }

            return new PassagePose(x, y, size * Mix(0.6f, 1f, e), size * e, turn);
        }

        /// <summary>The soft shade a sprout stands in, until it is flung away.</summary>
        public static PassagePose SproutShade(PassageScene s, int i, float t)
        {
            PassagePose p = Sprout(s, i, t);
            if (!p.Shows || t >= (i == OnTheBulge ? StabAt : BiteAt))
            {
                return default;
            }

            float k = Growing[i].Size * Clamp(Back(Span(t, SproutsAt + Growing[i].Late, 0.22f), 2.4f));
            return new PassagePose(p.X + 4f, p.Y + 2f, 1.25f * k, 0.28f * k, 0f, 0.55f);
        }

        /// <summary>
        /// A small green beetle walks in over the earth past the sign's foot, starts at the stab, turns about and runs: its body, and leg
        /// <paramref name="leg"/> of six (−1: the body), the first three behind it. It comes from beside the page, out of no hole:
        /// nothing in this earth is round and rimmed.
        /// </summary>
        public static PassagePose Beetle(PassageScene s, int leg, float t)
        {
            const float from = -90f, speed = 330f, hopFor = 0.10f;
            float walked = Math.Min(t, StabAt + 0.03f) - BeetleAt, d = t - StabAt - 0.03f;
            float run = d > 0.08f ? 3500f * (float)Math.Pow(d - 0.08f, 1.25) : 0f, x = from + (speed * walked) - run;
            if (t < BeetleAt || x < from - 30f)
            {
                return default;
            }

            float step = (walked * 17f) + (Math.Max(0f, d) * 46f), turned = Span(d, 0.04f, 0.06f), way = turned < 0.5f ? Mix(1f, BeetleThin, turned * 2f) : -Mix(BeetleThin, 1f, (turned * 2f) - 1f);
            float start = Sin((float)Math.PI * Span(d, 0f, hopFor)), y = s.FootY - 136f + (10f * Sin((x - from) * 0.02f)) - (Math.Abs(Sin(step)) * 5f) - (34f * start);
            (float jx, float jy) = Jolt(t);
            if (leg < 0)
            {
                return new PassagePose(x + jx, y + jy, way, 1f + (0.02f * Sin(2f * step)), way * ((2.2f * Sin(step)) - (9f * start)));
            }

            // Three and three in step, the far ones behind the body and a little higher.
            bool far = leg < 3;
            float dx = far ? -28f + (30f * leg) : -30f + (30f * (leg - 3)), beat = Sin(step + ((leg % 3) % 2 * (float)Math.PI) + (far ? (float)Math.PI : 0f));
            return new PassagePose(x + jx + (way * dx), y + jy - (far ? 24f : 18f), way, 1f, -way * 26f * beat);
        }

        public const int BeetleLegs = 6;

        /// <summary>The beetle turns about in its hop: it narrows to so much of its width, never to nothing, and is the other way round there.</summary>
        public const float BeetleThin = 0.45f;

        /// <summary>A star that lights a buried crystal now and then while the sign is read: when, where in the earth's picture (its pixels), and how big.</summary>
        private static readonly (float At, float X, float Y, float Size)[] Lights = { (0.765f, 205f, 440f, 1.5f), (1.005f, 972f, 975f, 1.4f), (1.205f, 840f, 475f, 1.5f), (0.905f, 402f, 2180f, 1.3f) };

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

        /// <summary>Whether (<paramref name="x"/>, <paramref name="y"/>) is on one of the stones in the earth's face, or nearer than <paramref name="near"/> to it, where the face is at <paramref name="t"/>.</summary>
        public static bool OnAStone(PassageScene s, float x, float y, float near, float t)
        {
            (float left, float top, float k) = Face(s, t);
            foreach ((float sx, float sy, float reach) in Sheet.Stones)
            {
                float dx = x - left - (sx * k), dy = y - top - (sy * k), r = (reach * k) + near;
                if ((dx * dx) + (dy * dy) < r * r)
                {
                    return true;
                }
            }

            return false;
        }

        // ---- What the blows throw -------------------------------------------------------------------------------------------

        /// <summary>A crumb thrown up, falling back and gone.</summary>
        public static PassagePose Crumb(PassageScene s, int i, float t)
        {
            PassageThrow c = s.Crumbs[i];
            float u = (t - c.At) / c.Time, k = t - c.At;
            if (c.Time <= 0f || u <= 0f || u >= 1f)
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
            return new PassagePose(c.X + (c.SpeedX * k), c.Y + (c.SpeedY * k) + (0.5f * Pull * k * k), size * (0.45f + (0.55f * Math.Abs(Cos((u * 5f) + c.Turn)))), size, c.Turn + (c.Spin * u));
        }

        /// <summary>So long the clods ride up on the blade before they fly off it.</summary>
        private const float Held = 0.055f;

        /// <summary>
        /// The clods the bites throw: the bite, how long after it each leaves the blade (none: at once), how long it flies, how fast, which of
        /// the sheet's five, its size, its spin, and where on the blade it rode (up from its tip, and aside); the first two of each bite
        /// hide the blade's tip as it comes out of the earth. The second bite's go up to the left, where the trench grows. Each flies on out of the
        /// screen at its full size: none shrinks away on it.
        /// </summary>
        private static readonly (bool Second, float Rides, float Time, float SpeedX, float SpeedY, int Kind, float Size, float Spin, float Up, float Aside)[] Thrown =
        {
            (false, Held, 0.24f, 2300f, -2900f, 1, 0.96f, 300f, 84f, -8f), (false, Held, 0.26f, 1900f, -3600f, 3, 0.70f, 260f, 176f, 34f),
            (false, 0f, 0.26f, -3300f, -1500f, 0, 0.76f, -300f, 60f, -190f), (false, 0f, 0.30f, -2300f, -3300f, 4, 0.58f, -330f, 20f, -250f),
            (true, Held, 0.21f, -4600f, -3900f, 1, 0.86f, -260f, 74f, 0f), (true, Held, 0.21f, -4500f, -5000f, 0, 0.56f, 260f, 165f, -30f),
            (true, 0f, 0.20f, -4000f, -3500f, 2, 0.66f, -330f, 40f, -150f), (true, 0f, 0.17f, -4600f, -2500f, 4, 0.44f, 300f, 20f, -230f),
        };

        public const int ThrownClods = 8;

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
            float grow = size * Math.Min(1f, 0.7f + ((t - bite) / 0.04f)) * (1f + (0.22f * u));
            return new PassagePose(x + (vx * s.Wide * k), y + (vy * k) + (0.5f * Pull * k * k), grow, grow, (blade.Lean * 0.3f) + (spin * k * 2f));
        }
    }
}
