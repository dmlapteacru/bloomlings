using System;
using Cells = Bloomlings.Client.UI.Design.DropletPassageSheet;
using Way = Bloomlings.Client.UI.Design.DropletPassage;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// One passage over one page: its moments, places, writing and leaf worked out once, and everything of it that is triangles laid into a
    /// <see cref="DropletPassageMesh"/> layer by layer for any moment of it (<see cref="DropletPassage"/>). This part: the misted glass, a net of
    /// triangles with an alpha at its points while the breath spreads, then what the leaf has left of it, cut along the leaf's middle line and
    /// the upper bow; and when the leaf uncovers the page's things.
    /// </summary>
    public sealed partial class DropletPassageScene
    {
        /// <summary>The net's columns; its rows are as high as they are wide.</summary>
        private const int Columns = 18;

        private readonly int _across, _down;
        private readonly float[] _netX, _netY, _netU, _netV, _arrives, _netAlpha;
        private readonly bool[] _late;
        private readonly uint[] _netTint;
        private readonly float _zoneX, _zoneY, _zoneAcross, _zoneDown;
        private readonly float _startX, _startY;

        public DropletPassageScene(DropletPassageAnchors page, DropletPassageWriting? writing, int won, int coming)
        {
            Page = page;
            // Words with no strokes of their own keep the time of "Stage 2".
            Writing = writing ?? DropletPassageWriting.Of("Stage 2")!;
            Written = writing != null;
            At = new DropletPassageTimes(won, coming, Writing);
            Places = new DropletPassagePlaces(page, Writing, coming);
            Leaf = new DropletPassageLeaf(At, Places);
            Slots = Places.Slots();
            float u = page.Unit;

            // The clear place: a soft box round the checkpoint reached and the plaque.
            float left = Math.Min(page.Won.Left, page.Plaque.Left), right = Math.Max(page.Won.Right, page.Plaque.Right), top = Math.Min(page.Plaque.Top, page.Won.Top), bottom = page.Won.Bottom;
            (_zoneX, _zoneY, _zoneAcross, _zoneDown) = ((left + right) / 2f, (top + bottom) / 2f, ((right - left) / 2f) + (105f * u), ((bottom - top) / 2f) + (105f * u));
            (_startX, _startY) = (LetterX(Writing.Xs[0]), LetterY(Writing.Ys[0]));

            _across = Columns + 1;
            _down = (int)Math.Round(Columns * page.Height / page.Width) + 1;
            int n = _across * _down;
            (_netX, _netY, _netU, _netV, _arrives, _netAlpha, _netTint, _late) = (new float[n], new float[n], new float[n], new float[n], new float[n], new float[n], new uint[n], new bool[n]);
            for (int i = 0; i < n; i++)
            {
                float x = page.Width * (i % _across) / Columns, y = page.Height * (i / _across) / (_down - 1);
                (_netX[i], _netY[i]) = (x, y);
                (_netU[i], _netV[i]) = Glass(x, y);
                _arrives[i] = Arrives(x, y);
                _late[i] = Late(x, y) > 0.55f;
                _netTint[i] = EdgeTint(x, y);
            }

            Scatter();
            Uncover();
        }

        public DropletPassageAnchors Page { get; }

        public DropletPassageTimes At { get; }

        public DropletPassagePlaces Places { get; }

        /// <summary>What the drop writes, and whether it can (else the page writes the words in its own letters).</summary>
        public DropletPassageWriting Writing { get; }

        public bool Written { get; }

        public DropletPassageLeaf Leaf { get; }

        /// <summary>The next rewards' places in the window.</summary>
        public RewardPlace[] Slots { get; }

        private float LetterX(float ems) => Places.LineLeft + (ems * Places.Em);

        private float LetterY(float ems) => Places.LineY + (ems * Places.Em);

        // ---- The misted glass ----------------------------------------------------------------------------------------------

        /// <summary>A place's in the misted glass's picture (its pixels), which covers the page as the page's background does.</summary>
        private (float U, float V) Glass(float x, float y) =>
            ((x - Page.Cover.Left) / Page.Cover.Width * Cells.MistWidth, (y - Page.Cover.Top) / Page.Cover.Height * Cells.MistHeight);

        /// <summary>Darker toward the page's edges, laid on live, so that any screen has it.</summary>
        private uint EdgeTint(float x, float y)
        {
            float e = Way.Clamp((Way.Pow(Math.Abs((x / Page.Width * 2f) - 1f), 3.2f) * 0.62f) + (Way.Pow(Math.Abs((y / Page.Height * 2f) - 1.02f), 4f) * 0.60f));
            Rgba edge = DesignTokens.Colors.DropletMistEdge;
            return DropletPassageMesh.Tint(Way.Mix(1f, edge.R / 255f, e), Way.Mix(1f, edge.G / 255f, e), Way.Mix(1f, edge.B / 255f, e), 1f);
        }

        /// <summary>How far a place is from the clear place's middle, 1 on its edge.</summary>
        private float Zone(float x, float y) => Way.Pow(Way.Pow(Math.Abs((x - _zoneX) / _zoneAcross), 2.6f) + Way.Pow(Math.Abs((y - _zoneY) / _zoneDown), 2.6f), 1f / 2.6f);

        /// <summary>When the breath reaches a place: from where the writing starts first, then from the page's edges too; the clear place last.</summary>
        private float Arrives(float x, float y)
        {
            float u = Page.Unit, w = Page.Width, h = Page.Height, dx = x - _startX, dy = (y - _startY) * 0.8f;
            float start = (float)Math.Sqrt((dx * dx) + (dy * dy)) / (900f * u) * 1.02f, edge = Math.Min(Math.Min(x, w - x) / (w * 0.5f) * 0.85f, Math.Min(h - y, y + (200f * u)) / (h * 0.5f)) + 0.36f;
            float g = Way.Clamp(Math.Min(start, edge) + (0.10f * Way.Sin((x / (150f * u)) + 1f) * Way.Sin(y / (190f * u))) + (0.04f * Way.Sin((x / (61f * u)) + (y / (83f * u)))));
            return Way.Mix(At.Breath + (DropletPassageTimes.BreathFor * g), At.Zone + (0.10f * Way.Clamp(1.25f - Zone(x, y))), Late(x, y));
        }

        /// <summary>How much a place belongs to the clear place that mists over last (1 in it, 0 well out of it): nowhere the drop writes, also where a short screen brings the two close.</summary>
        private float Late(float x, float y) =>
            Way.Smooth(Way.Clamp((1.55f - Zone(x, y)) / 0.55f)) * (1f - Way.Smooth(Way.Clamp((y - (Places.LineY - (1.40f * Places.Em))) / (0.20f * Places.Em))));

        /// <summary>The misted glass at <paramref name="t"/>: nothing before the breath comes.</summary>
        public void Mist(DropletPassageMesh mesh, float t)
        {
            mesh.Begin(Cells.MistWidth, Cells.MistHeight);
            if (t < At.Breath || t >= At.Over2)
            {
                return;
            }

            if (t >= At.Come)
            {
                Left(mesh, t);
                return;
            }

            for (int i = 0; i < _netX.Length; i++)
            {
                float alpha = Way.Smooth(Way.Clamp((t - _arrives[i]) / (_late[i] ? DropletPassageTimes.ZoneFor : DropletPassageTimes.FadeFor)));
                _netAlpha[i] = alpha;
                mesh.Point(_netX[i], _netY[i], _netU[i], _netV[i], (_netTint[i] & 0xFFFFFFu) | ((uint)Math.Round(255f * alpha) << 24));
            }

            for (int row = 0; row + 1 < _down; row++)
            {
                for (int column = 0; column < Columns; column++)
                {
                    int a = (row * _across) + column, b = a + 1, c = a + _across, d = c + 1;
                    if (_netAlpha[a] + _netAlpha[b] + _netAlpha[c] + _netAlpha[d] > 0.004f)
                    {
                        mesh.Quad(a, b, c, d);
                    }
                }
            }
        }

        private const int CutRows = 14, CutColumns = 16, LineSteps = 64, LowerColumns = 38, BowColumns = 20, CornerColumns = 15;

        /// <summary>
        /// The upper edge of what the first bow leaves at <paramref name="x"/>: the bow, and at the page's right edge the leaf's turn, which wipes a
        /// strip down there on its way to the second bow, so that the clear glass never stops growing.
        /// </summary>
        public float Edge(float x, float t) => Places.Bow(x) + Turned(x, t);

        /// <summary>The strip along the right edge that the leaf's turn wipes, a little wider as the leaf comes back over it: its width never reaches the window.</summary>
        private float Strip(float t)
        {
            float u = Page.Unit, room = Math.Max(80f * u, Math.Min(260f * u, Page.Width - Places.WindowX - Places.WindowAcross - (24f * u)));
            return room * (0.40f + (0.25f * Way.Span(t, At.Over1 + 0.03f, At.Bow2 - At.Over1)));
        }

        /// <summary>The round corner between the bow and the strip, a quarter of an ellipse: how far it reaches back along the bow, over the window, and how deep it is.</summary>
        private float CornerAcross => (Places.WindowAcross > 400f * Page.Unit ? 170f : 230f) * Page.Unit;

        private float CornerDown => (Places.WindowAcross > 400f * Page.Unit ? 230f : 360f) * Page.Unit;

        /// <summary>How far down the turn has wiped the glass at <paramref name="x"/>: round from the bow into the way down, never farther than the leaf has come, which hides the end of it.</summary>
        private float Turned(float x, float t)
        {
            if (t <= At.Over1 - TurnAhead)
            {
                return 0f;
            }

            float v = 1f - ((Page.Width - Strip(t) - x) / CornerAcross);
            return v <= 0f ? 0f : Math.Min(TurnedDown(x, t), v >= 1f ? float.MaxValue : CornerDown * (1f - (float)Math.Sqrt(1f - (v * v))));
        }

        /// <summary>How far under the bow the turn has come at <paramref name="x"/>: to just over the leaf's under side there.</summary>
        private float TurnedDown(float x, float t)
        {
            float u = Page.Unit, down = TurnedTo * u * Way.Span(t, At.Over1 - TurnAhead, TurnAhead), full = Page.Height - Places.BowY;
            if (t >= At.Bow2)
            {
                return full;
            }

            return t > At.Over1 && Leaf.Pose(t) is DropletLeafPose leaf ? Math.Max(down, Math.Min(full, DropletPassageLeaf.Under(leaf, x) - Places.Bow(x) - (24f * u))) : down;
        }

        /// <summary>The points across the page the lower part's upper edge is laid through, from the left: along the bow, round the corner, along the strip's end.</summary>
        private float LowerX(int i, float t)
        {
            float side = Page.Width - Strip(t), from = side - CornerAcross, past = 0.5f * Page.Unit;
            return i <= BowColumns ? from * i / BowColumns
                : i <= BowColumns + CornerColumns ? from + (CornerAcross * Way.Sin(Way.Pi / 2f * (i - BowColumns) / CornerColumns))
                : side + past + ((Page.Width - side - past) * (i - BowColumns - CornerColumns - 1) / (LowerColumns - BowColumns - CornerColumns - 1));
        }

        /// <summary>How long before the first bow's end the leaf begins to turn down, and how far it has wiped by then (units).</summary>
        private const float TurnAhead = 0.03f, TurnedTo = 40f;

        /// <summary>
        /// The misted glass the leaf has left: above the upper bow what lies right of the leaf's middle line, under it all of the page until the
        /// second bow, then what lies left of the line; each as rows of triangles running from that line to the page's edge.
        /// </summary>
        private void Left(DropletPassageMesh mesh, float t)
        {
            DropletLeafPose? pose = Leaf.Pose(t);
            float w = Page.Width, h = Page.Height, far = 260f * Page.Unit;
            if (pose is DropletLeafPose p && t < At.Over1)
            {
                Rows(mesh, p, up: true, w + far, t);
            }

            if (t < At.Bow2)
            {
                for (int row = 0; row < CutRows; row++)
                {
                    for (int column = 0; column <= LowerColumns; column++)
                    {
                        float x = LowerX(column, t), top = Edge(x, t);
                        Laid(mesh, x, top + ((h + 1f - top) * row / (CutRows - 1)));
                    }
                }

                Net(mesh, mesh.Points - (CutRows * (LowerColumns + 1)), CutRows, LowerColumns + 1);
            }
            else if (pose is DropletLeafPose q)
            {
                Rows(mesh, q, up: false, -far, t);
            }
        }

        private void Laid(DropletPassageMesh mesh, float x, float y)
        {
            (float gu, float gv) = Glass(x, y);
            mesh.Point(x, y, gu, gv, EdgeTint(x, y));
        }

        private static void Net(DropletPassageMesh mesh, int first, int rows, int columns)
        {
            for (int row = 0; row + 1 < rows; row++)
            {
                for (int column = 0; column + 1 < columns; column++)
                {
                    int a = first + (row * columns) + column;
                    mesh.Quad(a, a + 1, a + columns, a + columns + 1);
                }
            }
        }

        private readonly float[] _lineX = new float[LineSteps + 1], _lineY = new float[LineSteps + 1];

        private void Rows(DropletPassageMesh mesh, in DropletLeafPose pose, bool up, float to, float t)
        {
            // The leaf's middle line past both its ends, in the order it leaves the bow's edge.
            int cross = -1;
            for (int i = 0; i <= LineSteps; i++)
            {
                float v = -0.3f + (1.6f * (up ? i : LineSteps - i) / LineSteps);
                (_lineX[i], _lineY[i]) = DropletPassageLeaf.Place(pose, v * DropletPassageLeaf.Length, DropletPassageLeaf.Middle(v));
                float past = _lineY[i] - Edge(_lineX[i], t);
                if (cross < 0 && i > 0 && (up ? past < 0f : past > 0f))
                {
                    cross = i;
                }
            }

            if (cross < 0)
            {
                return;
            }

            // Where the line meets the edge: halved again and again, for the turn's strip runs straight down.
            float before = 0f, after = 1f;
            for (int i = 0; i < 14; i++)
            {
                float k = (before + after) / 2f, past = Way.Mix(_lineY[cross - 1], _lineY[cross], k) - Edge(Way.Mix(_lineX[cross - 1], _lineX[cross], k), t);
                (before, after) = (up ? past < 0f : past > 0f) ? (before, k) : (k, after);
            }

            float x0 = Way.Mix(_lineX[cross - 1], _lineX[cross], after), y0 = Way.Mix(_lineY[cross - 1], _lineY[cross], after), nearest = x0;
            for (int i = cross; i <= LineSteps; i++)
            {
                nearest = up ? Math.Min(nearest, _lineX[i]) : Math.Max(nearest, _lineX[i]);
            }

            if (up ? nearest >= Page.Width : nearest <= 0f)
            {
                return;
            }

            // The second bow's columns stand where the lower part's edge has its points: round the turn's corner, whatever is left of it.
            int first = mesh.Points, columns = up ? CutColumns : LowerColumns + 1;
            for (int row = 0; row <= CutRows; row++)
            {
                int at = cross + ((LineSteps - cross) * (row - 1) / (CutRows - 1));
                float fx = row == 0 ? x0 : _lineX[at], fy = row == 0 ? y0 : _lineY[at], end = up ? Math.Max(to, fx + 1f) : Math.Min(to, fx - 1f), flat = 1f - (row / (float)CutRows);
                for (int column = 0; column <= columns; column++)
                {
                    float c = up ? column / (float)CutColumns : column == columns ? 1f : Way.Clamp((x0 - LowerX(LowerColumns - column, t)) / (x0 - to));
                    // The first row runs along the bow, the others less and less so; the upper part's a little under the lower one, whose points stand elsewhere on the bow.
                    Laid(mesh, Way.Mix(fx, end, c), fy + (c > 0f ? (Edge(Way.Mix(x0, to, c), t) - y0) * flat : 0f) + (up && row == 0 ? 3f * Page.Unit : 0f));
                }
            }

            Net(mesh, first, CutRows + 1, columns + 1);
        }

        /// <summary>
        /// What is left at <paramref name="t"/> of something at (x, y) on the misted glass: 1 where the leaf has not been, 0 behind its middle line.
        /// The <paramref name="letters"/> go with the first bow, also where they hang below its edge.
        /// </summary>
        private float Kept(in DropletLeafPose? pose, float t, float x, float y, bool letters = false)
        {
            if (t < At.Come)
            {
                return 1f;
            }

            bool upper = letters || y < Edge(x, t);
            float soft = 24f * Page.Unit;
            if (t < At.Over1)
            {
                return !upper ? 1f : pose is DropletLeafPose p ? Way.Clamp((DropletPassageLeaf.Side(p, x, y) / soft) + 0.5f) : 0f;
            }

            return upper ? 0f : t < At.Bow2 ? 1f : pose is DropletLeafPose q ? Way.Clamp((-DropletPassageLeaf.Side(q, x, y) / soft) + 0.5f) : 0f;
        }

        // ---- The page's own things: when the leaf uncovers them ------------------------------------------------------------

        private readonly float[] _swell = new float[6];

        /// <summary>When the next checkpoint answers with its light, and when the next milestone's points begin to count up on the bar: as the leaf has passed them.</summary>
        public float AnswersAt { get; private set; }

        public float CountsAt { get; private set; }

        /// <summary>How much of the next milestone's points stands on the bar.</summary>
        public float Counted(float t) => Way.Out2(Way.Span(t, CountsAt, 0.28f));

        private void Uncover()
        {
            for (int i = 0; i < _swell.Length; i++)
            {
                float lane = Page.Lanes[Math.Min(i, Page.Lanes.Length - 1)];
                _swell[i] = Math.Min(Bare(lane, Page.Hang + (40f * Page.Unit)) - 0.015f, At.Taps - SwellFor);
            }

            AnswersAt = Bare(Page.Next.CenterX, Page.Next.CenterY) - 0.01f;
            CountsAt = Bare(Page.Count, Page.Next.CenterY);
        }

        /// <summary>When the leaf's trailing edge is past (x, y) in its first bow or its turn.</summary>
        private float Bare(float x, float y)
        {
            const int steps = 160;
            for (int i = 0; i < steps; i++)
            {
                float t = Way.Mix(At.Come, At.Bow2, i / (steps - 1f));
                if (Leaf.Pose(t) is not DropletLeafPose p)
                {
                    continue;
                }

                float v = (((x - p.X) * p.AlongX) - ((y - p.Y) * p.AlongY)) / p.Size / DropletPassageLeaf.Length;
                if (DropletPassageLeaf.Side(p, x, y) < (v >= 0f && v <= 1f ? (DropletPassageLeaf.Edge(v, false) - DropletPassageLeaf.Middle(v)) * p.Size : 0f))
                {
                    return t;
                }
            }

            return At.Bow2;
        }

        private const float SwellFor = 0.24f;

        /// <summary>The lane whose drop comes down to write.</summary>
        public const int PenLane = 1;

        /// <summary>How big the drop hanging over <paramref name="lane"/> is: the one that writes is gone from the branch, then all six swell anew as the leaf uncovers them.</summary>
        public float Hanging(int lane, float t)
        {
            if (t < At.Come)
            {
                return lane == PenLane && t > At.Go - PenSwellFor ? 0f : 1f;
            }

            float v = Way.Span(t, _swell[lane], SwellFor);
            return v <= 0f ? 0f : Math.Max(0f, Way.Back(v, 1.9f));
        }

        /// <summary>The next checkpoint's soft light (0 to 1) and how big it is as it answers: it stays where it is and takes no check.</summary>
        public (float Light, float Scale) Answer(float t)
        {
            float light = Way.Span(t, AnswersAt, 0.36f), swell = Way.Span(t, AnswersAt, 0.32f);
            return (light <= 0f || light >= 1f ? 0f : Way.Pow(Way.Sin(Way.Pi * light), 0.8f), 1f + (0.15f * Way.Sin(Way.Pi * swell)));
        }

        /// <summary>A leaf of the field at (x, y) shaking the wet off as the big leaf has passed it (degrees).</summary>
        public float Shake(float x, float y, float t)
        {
            if (t < At.Come)
            {
                return 0f;
            }

            float across = Way.Clamp(x / Page.Width), at = y < Places.Bow(x) ? Way.Mix(At.Come, At.Over1, across) + 0.06f : Way.Mix(At.Bow2, At.Over2, 1f - across) + 0.04f;
            return Way.Spring(t - at, 17f, 12f, 30f) * (1f - Way.Span(t, At.Taps + 0.08f, 0.2f));
        }

        /// <summary>The page shows down to here under the first bow: nothing below need be drawn (the whole page once the leaf turns to the second one).</summary>
        public float ShownTo(float t) => t >= At.Come && t < At.Over1 - TurnAhead ? Math.Min(Page.Height, Places.Bow(0f) + (40f * Page.Unit)) : Page.Height;
    }
}
