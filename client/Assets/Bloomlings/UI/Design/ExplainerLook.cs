using System;
using System.Collections.Generic;
using System.Text;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>What a tap on an open explainer does (<see cref="ExplainerClock.Tap"/>).</summary>
    public enum ExplainerTap
    {
        /// <summary>The next element still to come shows at once (nothing is skipped unseen).</summary>
        Next,

        /// <summary>Everything has shown: the explainer closes.</summary>
        Close,

        /// <summary>"Tap to continue" has only just shown: the tap is swallowed (a quick double tap would close it unread).</summary>
        Wait,
    }

    /// <summary>
    /// The timing of an explainer (the info principle of the owner's other game, Squeeze Pop, the owner's word of
    /// 2026-12-15: "copy the whole mechanic, we will make such explanations on certain screens"): the elements are its items
    /// in order, then the warning band when there is one, then "Tap to continue". The first item shows
    /// <see cref="FirstSeconds"/> after the (i), each next one <see cref="StepSeconds"/> later, "Tap to continue"
    /// <see cref="TapGapSeconds"/> after the last. A tap while some are still to come shows the next one at once and the
    /// rest one after another from there; once all have shown, a tap closes it (not within <see cref="CloseGuardSeconds"/>
    /// of "Tap to continue" showing). Times are the screen clock's seconds. Engine-free.
    /// </summary>
    public sealed class ExplainerClock
    {
        /// <summary>The first item this long after the (i), then one every <see cref="StepSeconds"/>, "Tap to continue" <see cref="TapGapSeconds"/> after the last.</summary>
        public const float FirstSeconds = 0.3f, StepSeconds = 0.7f, TapGapSeconds = 0.6f;

        /// <summary>A tap closes only this long after "Tap to continue" showed; after closing, taps are swallowed <see cref="AfterCloseSeconds"/> (the second tap of a double tap would land on the page).</summary>
        public const float CloseGuardSeconds = 0.3f, AfterCloseSeconds = 0.35f;

        /// <summary>An element not scheduled yet.</summary>
        public const float Pending = float.MaxValue;

        private readonly float[] _at;

        public ExplainerClock(int items, bool warning, float openedAt)
        {
            Items = Math.Max(0, items);
            HasWarning = warning;
            OpenedAt = openedAt;
            _at = new float[Items + (warning ? 1 : 0) + 1];
            for (int i = 0; i < _at.Length; i++)
            {
                _at[i] = Pending;
            }

            Schedule(0, openedAt + FirstSeconds, openedAt);
        }

        /// <summary>When the (i) opened it (the veil and the logo pop in from here).</summary>
        public float OpenedAt { get; }

        /// <summary>The items' count.</summary>
        public int Items { get; }

        /// <summary>Whether a warning band follows the items.</summary>
        public bool HasWarning { get; }

        /// <summary>The elements: the items, the warning band, "Tap to continue".</summary>
        public int Count => _at.Length;

        /// <summary>The warning band's element, or −1.</summary>
        public int Warning => HasWarning ? Items : -1;

        /// <summary>"Tap to continue"'s element (the last).</summary>
        public int TapLine => _at.Length - 1;

        /// <summary>When element <paramref name="element"/> starts showing (<see cref="Pending"/> before it is scheduled).</summary>
        public float StartOf(int element) => _at[element];

        /// <summary>Seconds since element <paramref name="element"/> started showing (below 0: not yet).</summary>
        public float Since(int element, float now) => _at[element] >= Pending ? float.MinValue : now - _at[element];

        /// <summary>Whether element <paramref name="element"/> has started showing.</summary>
        public bool Shown(int element, float now) => _at[element] <= now;

        /// <summary>Whether everything has shown ("Tap to continue" too).</summary>
        public bool Finished(float now) => Shown(TapLine, now);

        /// <summary>A tap at <paramref name="now"/>: the next element at once, the end, or nothing yet.</summary>
        public ExplainerTap Tap(float now)
        {
            for (int j = 0; j < _at.Length; j++)
            {
                if (_at[j] > now)
                {
                    Schedule(j, now, now);
                    return ExplainerTap.Next;
                }
            }

            return now - _at[TapLine] >= CloseGuardSeconds ? ExplainerTap.Close : ExplainerTap.Wait;
        }

        /// <summary>When the next element is due after <paramref name="now"/>, or <see cref="Pending"/>.</summary>
        public float NextDue(float now)
        {
            float next = Pending;
            foreach (float at in _at)
            {
                if (at > now)
                {
                    next = Math.Min(next, at);
                }
            }

            return next;
        }

        /// <summary>The elements from <paramref name="from"/> on not shown by <paramref name="now"/> start at <paramref name="at"/>, one step after another.</summary>
        private void Schedule(int from, float at, float now)
        {
            int last = _at.Length - 1;
            float t = at;
            bool first = true;
            for (int j = from; j <= last; j++)
            {
                if (_at[j] <= now)
                {
                    continue;
                }

                if (!first)
                {
                    t += j == last ? TapGapSeconds : StepSeconds;
                }

                _at[j] = t;
                first = false;
            }
        }
    }

    /// <summary>A caption's ink: the plain white letters, a key word (sky blue, <c>*word*</c>) or a prize (gold, <c>^word^</c>).</summary>
    public enum ExplainerInk
    {
        Plain,
        Key,
        Prize,
    }

    /// <summary>A marked run of a caption line: its letters from <see cref="Start"/> to before <see cref="End"/> in <see cref="Ink"/>.</summary>
    public readonly struct ExplainerMark
    {
        public ExplainerMark(int start, int end, ExplainerInk ink)
        {
            Start = start;
            End = end;
            Ink = ink;
        }

        public int Start { get; }

        public int End { get; }

        public ExplainerInk Ink { get; }
    }

    /// <summary>One caption line: its letters without the marks, and its marked runs.</summary>
    public sealed class ExplainerLine
    {
        public ExplainerLine(string plain, IReadOnlyList<ExplainerMark> marks)
        {
            Plain = plain;
            Marks = marks;
        }

        public string Plain { get; }

        public IReadOnlyList<ExplainerMark> Marks { get; }
    }

    /// <summary>The side of a box an arrow lands on (the page's part) or leaves (its caption); <see cref="Auto"/>: the one facing the other end.</summary>
    public enum ExplainerEdge
    {
        Auto,
        Left,
        Right,
        Top,
        Bottom,
    }

    /// <summary>How an item's arrow is aimed: at a box's edge, at a round part's rim, or at a point along a way in.</summary>
    public enum ExplainerAim
    {
        ToBox,
        ToCircle,
        ToPoint,
    }

    /// <summary>
    /// An item's arrow as its page gives it (screen pixels; sizes in reference units): what it aims at and how, its bow and
    /// its size. <see cref="ExplainerArrow.Resolve"/> makes its way from the caption.
    /// </summary>
    public sealed class ExplainerArrowSpec
    {
        public ExplainerAim Aim { get; set; }

        /// <summary>The part's box (<see cref="ExplainerAim.ToBox"/>), or the round part's bounding box (<see cref="ExplainerAim.ToCircle"/>).</summary>
        public Box Target { get; set; }

        /// <summary>The part's edge the tip lands on (<see cref="ExplainerAim.ToBox"/>).</summary>
        public ExplainerEdge Onto { get; set; }

        /// <summary>The caption's side the tail leaves from.</summary>
        public ExplainerEdge Leave { get; set; }

        /// <summary>Where along the edge the tip lands (0 its left or top end, 1 its other end); for a round part, the rim's angle in degrees (0 right, 90 down, −90 up).</summary>
        public float Along { get; set; } = 0.5f;

        /// <summary>The point itself (<see cref="ExplainerAim.ToPoint"/>) and the way the arrow arrives there.</summary>
        public float ToX { get; set; }

        public float ToY { get; set; }

        public float InX { get; set; }

        public float InY { get; set; } = 1f;

        /// <summary>Bows the way further, a share of its length: above 0 to the left of the way from tail to tip.</summary>
        public float Bend { get; set; }

        /// <summary>The shaft's width at the head, reference units (the head is nearly twice as wide).</summary>
        public float SizeUnits { get; set; } = ExplainerLook.ArrowUnits;

        /// <summary>The room between the tip and its part, and between the caption and the tail (reference units).</summary>
        public float TipGapUnits { get; set; } = 6f;

        public float TailGapUnits { get; set; } = 12f;
    }

    /// <summary>An arrow's way, a cubic curve in screen pixels (tail, two control points, tip), and its width's share (thinner round a tight turn).</summary>
    public readonly struct ExplainerCurve
    {
        public ExplainerCurve(float x0, float y0, float x1, float y1, float x2, float y2, float x3, float y3, float widthShare)
        {
            X0 = x0;
            Y0 = y0;
            X1 = x1;
            Y1 = y1;
            X2 = x2;
            Y2 = y2;
            X3 = x3;
            Y3 = y3;
            WidthShare = widthShare;
        }

        public float X0 { get; }

        public float Y0 { get; }

        public float X1 { get; }

        public float Y1 { get; }

        public float X2 { get; }

        public float Y2 { get; }

        public float X3 { get; }

        public float Y3 { get; }

        public float WidthShare { get; }

        /// <summary>The curve's point at <paramref name="t"/> (0 the tail, 1 the tip).</summary>
        public (float X, float Y) At(float t)
        {
            float u = 1f - t, a = u * u * u, b = 3f * u * u * t, c = 3f * u * t * t, d = t * t * t;
            return ((a * X0) + (b * X1) + (c * X2) + (d * X3), (a * Y0) + (b * Y1) + (c * Y2) + (d * Y3));
        }
    }

    /// <summary>
    /// The explainer's thick 3D arrow (the reference's chunky yellow arrows): its way from an item's caption to the part of
    /// the page it is about (<see cref="Resolve"/>: the tip just off the part's edge, arriving square to it, the tail off the
    /// caption's side heading straight out, the way a round arc), and its outline (<see cref="Outline"/>: a quadratic-free
    /// polygon from a thin rounded tail swelling to the shaft's width, then a big head with rounded corners). Engine-free.
    /// </summary>
    public static class ExplainerArrow
    {
        /// <summary>The samples along the way.</summary>
        public const int Samples = 40;

        /// <summary>A buffer big enough for any outline's points (x, y pairs).</summary>
        public static float[] NewBuffer() => new float[2 * ((2 * (Samples + 1)) + (5 * RoundSteps) + 8)];

        private const int RoundSteps = 4;

        /// <summary>
        /// The way of <paramref name="spec"/>'s arrow from the caption block <paramref name="caption"/> (screen pixels;
        /// <paramref name="u"/> pixels a reference unit).
        /// </summary>
        public static ExplainerCurve Resolve(ExplainerArrowSpec spec, Box caption, float u)
        {
            float tx, ty, inX, inY;
            switch (spec.Aim)
            {
                case ExplainerAim.ToCircle:
                {
                    double a = spec.Along * Math.PI / 180.0;
                    float c = (float)Math.Cos(a), s = (float)Math.Sin(a), r = (spec.Target.Width / 2f) + (spec.TipGapUnits * u);
                    tx = spec.Target.CenterX + (c * r);
                    ty = spec.Target.CenterY + (s * r);
                    inX = -c;
                    inY = -s;
                    break;
                }

                case ExplainerAim.ToPoint:
                {
                    tx = spec.ToX;
                    ty = spec.ToY;
                    float l = (float)Math.Sqrt((spec.InX * spec.InX) + (spec.InY * spec.InY));
                    inX = l > 0f ? spec.InX / l : 0f;
                    inY = l > 0f ? spec.InY / l : 1f;
                    break;
                }

                default:
                {
                    ExplainerEdge e = spec.Onto != ExplainerEdge.Auto ? spec.Onto : Facing(spec.Target, caption.CenterX, caption.CenterY);
                    EdgePoint(spec.Target, e, spec.Along, out float ex, out float ey, out float nx, out float ny);
                    tx = ex + (nx * spec.TipGapUnits * u);
                    ty = ey + (ny * spec.TipGapUnits * u);
                    inX = -nx;
                    inY = -ny;
                    break;
                }
            }

            float fx, fy, ox, oy, g = spec.TailGapUnits * u;
            if (spec.Leave == ExplainerEdge.Auto)
            {
                // The caption's point nearest the tip, and straight out of it (from a corner, diagonally).
                float px = Clamp(tx, caption.Left, caption.Right), py = Clamp(ty, caption.Top, caption.Bottom);
                ox = tx - px;
                oy = ty - py;
                float l = (float)Math.Sqrt((ox * ox) + (oy * oy));
                ox = l > 0.5f ? ox / l : 0f;
                oy = l > 0.5f ? oy / l : -1f;
                fx = px + (ox * g);
                fy = py + (oy * g);
            }
            else
            {
                // The side's point nearest the tip (kept off its ends), straight out of the side.
                bool across = spec.Leave == ExplainerEdge.Top || spec.Leave == ExplainerEdge.Bottom;
                float a = across
                    ? (caption.Width > 0f ? (tx - caption.Left) / caption.Width : 0.5f)
                    : (caption.Height > 0f ? (ty - caption.Top) / caption.Height : 0.5f);
                EdgePoint(caption, spec.Leave, Clamp(a, across ? 0.12f : 0.3f, across ? 0.88f : 0.7f), out float px, out float py, out ox, out oy);
                fx = px + (ox * g);
                fy = py + (oy * g);
            }

            float dx = tx - fx, dy = ty - fy, len = Math.Max(1f, (float)Math.Sqrt((dx * dx) + (dy * dy)));
            float cx = dx / len, cy = dy / len;

            // The way out: the way in mirrored about the chord, so the arrow is a round arc, the turn shared by its two
            // ends; never back into the caption (at least a little out of its side).
            float dot = (inX * cx) + (inY * cy);
            float mx = (2f * dot * cx) - inX, my = (2f * dot * cy) - inY;
            float o = (mx * ox) + (my * oy);
            if (o < 0.35f)
            {
                mx += ox * (0.35f - o) * 1.6f;
                my += oy * (0.35f - o) * 1.6f;
            }

            float ml = (float)Math.Sqrt((mx * mx) + (my * my));
            ox = ml > 0.001f ? mx / ml : cx;
            oy = ml > 0.001f ? my / ml : cy;

            // The arc's arms: (4/3) tan(turn / 4) of its radius (a straight way: a third of it each).
            float turn = (float)Math.Acos(Clamp((ox * inX) + (oy * inY), -1f, 1f));
            float radius = turn > 0.05f ? len / (2f * (float)Math.Sin(turn / 2f)) : float.MaxValue;
            float arm = turn > 0.05f ? Math.Min(0.75f * len, 4f / 3f * (float)Math.Tan(turn / 4f) * radius) : len / 3f;
            float w = spec.SizeUnits * u;

            // A tight turn takes a thinner arrow (its inner edge would fold): its radius at least 1.4 shaft widths.
            float share = Clamp(radius / (1.4f * w), 0.62f, 1f);
            w *= share;

            // The way in at least the head's length and a bit, so the head sits on a straight last stretch.
            float arm1 = Math.Max(1.4f * w, arm);

            // Sideways (the bow): to the left of the way from tail to tip.
            float sx = dy * spec.Bend, sy = -dx * spec.Bend;
            return new ExplainerCurve(fx, fy, fx + (ox * arm) + sx, fy + (oy * arm) + sy, tx - (inX * arm1) + sx, ty - (inY * arm1) + sy, tx, ty, share);
        }

        /// <summary>
        /// The arrow's outline grown to <paramref name="grow"/> of its length (0–1), shaft <paramref name="width"/> pixels wide at
        /// the head, into <paramref name="points"/> as x, y pairs (<see cref="NewBuffer"/>): the shaft's left edge from the
        /// tail, the head with rounded corners, the right edge back and the tail's round end. Gives the points' count, the
        /// head's direction and the outline's vertical extent.
        /// </summary>
        public static int Outline(ExplainerCurve curve, float width, float grow, float[] points, out float axisX, out float axisY, out float top, out float bottom)
        {
            const int n = Samples;
            var xs = new float[n + 1];
            var ys = new float[n + 1];
            var ss = new float[n + 1];
            float total = 0f;
            for (int i = 0; i <= n; i++)
            {
                (xs[i], ys[i]) = curve.At(i / (float)n);
                if (i > 0)
                {
                    float ax = xs[i] - xs[i - 1], ay = ys[i] - ys[i - 1];
                    total += (float)Math.Sqrt((ax * ax) + (ay * ay));
                }

                ss[i] = total;
            }

            float w = width;
            float visible = Math.Max(1f, total * Clamp(grow, 0f, 1f));
            float headLen = 1.22f * w, headHalf = 0.92f * w, neckHalf = 0.5f * w, tailHalf = 0.3f * w;

            // A short arrow (or one still growing) keeps its proportions, smaller.
            float k = Math.Min(1f, visible / (headLen * 1.7f));
            headLen *= k;
            headHalf *= k;
            neckHalf *= k;
            tailHalf *= k;
            float neckAt = visible - headLen;
            Point(xs, ys, ss, visible, out float tipX, out float tipY, out _, out _);
            Point(xs, ys, ss, neckAt, out float neckX, out float neckY, out _, out _);
            float hx = tipX - neckX, hy = tipY - neckY, hl = (float)Math.Sqrt((hx * hx) + (hy * hy));
            if (hl < 0.001f)
            {
                hx = curve.X3 - curve.X0;
                hy = curve.Y3 - curve.Y0;
                hl = Math.Max(0.001f, (float)Math.Sqrt((hx * hx) + (hy * hy)));
            }

            hx /= hl;
            hy /= hl;
            axisX = hx;
            axisY = hy;
            float nx = hy, ny = -hx;

            var poly = new List<(float X, float Y, float R)>(2 * (n + 1) + 16);
            int last = 0;
            for (int i = 0; i <= n && ss[i] < neckAt; i++)
            {
                last = i;
            }

            Point(xs, ys, ss, 0f, out float t0x, out float t0y, out float d0x, out float d0y);
            float full = Math.Min(neckAt, 2.8f * w);
            for (int i = 0; i <= last; i++)
            {
                Normal(xs, ys, i, out float lx, out float ly);
                float h = ShaftHalf(ss[i], full, tailHalf, neckHalf);
                poly.Add((xs[i] + (lx * h), ys[i] + (ly * h), 0f));
            }

            // The neck, the head's corners and its tip.
            float notch = 0.14f * w * k, corner = 0.26f * w * k, tipR = 0.2f * w * k;
            poly.Add((neckX + (nx * neckHalf), neckY + (ny * neckHalf), notch));
            poly.Add((neckX + (nx * headHalf), neckY + (ny * headHalf), corner));

            // The rounded point reaches back half its cut: pushed on by that, the drawn point is the tip itself.
            float reach = 0.5f * tipR * headLen / Math.Max(0.001f, (float)Math.Sqrt((headLen * headLen) + (headHalf * headHalf)));
            poly.Add((tipX + (hx * reach), tipY + (hy * reach), tipR));
            poly.Add((neckX - (nx * headHalf), neckY - (ny * headHalf), corner));
            poly.Add((neckX - (nx * neckHalf), neckY - (ny * neckHalf), notch));
            for (int i = last; i >= 0; i--)
            {
                Normal(xs, ys, i, out float lx, out float ly);
                float h = ShaftHalf(ss[i], full, tailHalf, neckHalf);
                poly.Add((xs[i] - (lx * h), ys[i] - (ly * h), 0f));
            }

            // The tail's round end, behind it.
            float tl = (float)Math.Sqrt((d0x * d0x) + (d0y * d0y));
            float ux = tl > 0f ? d0x / tl : hx, uy = tl > 0f ? d0y / tl : hy;
            float lnx = uy, lny = -ux;
            for (int j = 1; j < 6; j++)
            {
                double a = (-Math.PI / 2.0) - (Math.PI * j / 6.0);
                float c = (float)Math.Cos(a), s = (float)Math.Sin(a);
                poly.Add((t0x + (((ux * c) + (lnx * s)) * tailHalf), t0y + (((uy * c) + (lny * s)) * tailHalf), 0f));
            }

            // The outline, its rounded corners flattened.
            int count = 0;
            top = float.MaxValue;
            bottom = float.MinValue;
            for (int i = 0; i < poly.Count; i++)
            {
                (float px, float py, float r) = poly[i];
                top = Math.Min(top, py);
                bottom = Math.Max(bottom, py);
                if (r <= 0f || i == 0)
                {
                    count = Put(points, count, px, py);
                    continue;
                }

                (float ax0, float ay0, _) = poly[i - 1];
                (float bx0, float by0, _) = poly[(i + 1) % poly.Count];
                float ax = ax0 - px, ay = ay0 - py, bx = bx0 - px, by = by0 - py;
                float la = (float)Math.Sqrt((ax * ax) + (ay * ay)), lb = (float)Math.Sqrt((bx * bx) + (by * by));
                if (la < 0.001f || lb < 0.001f)
                {
                    count = Put(points, count, px, py);
                    continue;
                }

                float cut = Math.Min(r, Math.Min(la, lb) * 0.45f);
                float sx = px + (ax / la * cut), sy = py + (ay / la * cut), ex = px + (bx / lb * cut), ey = py + (by / lb * cut);
                for (int q = 0; q <= RoundSteps; q++)
                {
                    float t = q / (float)RoundSteps, v = 1f - t;
                    count = Put(points, count, (v * v * sx) + (2f * v * t * px) + (t * t * ex), (v * v * sy) + (2f * v * t * py) + (t * t * ey));
                }
            }

            return count;
        }

        /// <summary>The side of <paramref name="r"/> that faces (<paramref name="x"/>, <paramref name="y"/>) most.</summary>
        public static ExplainerEdge Facing(Box r, float x, float y)
        {
            ExplainerEdge best = ExplainerEdge.Top;
            float bestScore = float.MinValue;
            foreach (ExplainerEdge e in Sides)
            {
                EdgePoint(r, e, 0.5f, out float mx, out float my, out float nx, out float ny);
                float dx = x - mx, dy = y - my, l = (float)Math.Sqrt((dx * dx) + (dy * dy));
                float score = l > 0f ? ((dx * nx) + (dy * ny)) / l : 0f;
                if (score > bestScore)
                {
                    bestScore = score;
                    best = e;
                }
            }

            return best;
        }

        /// <summary>The point <paramref name="along"/> side <paramref name="e"/> of <paramref name="r"/> (0: its left or top end) and the side's outward normal.</summary>
        public static void EdgePoint(Box r, ExplainerEdge e, float along, out float x, out float y, out float nx, out float ny)
        {
            float ax = r.Left + (r.Width * along), ay = r.Top + (r.Height * along);
            switch (e)
            {
                case ExplainerEdge.Left:
                    x = r.Left;
                    y = ay;
                    nx = -1f;
                    ny = 0f;
                    break;
                case ExplainerEdge.Right:
                    x = r.Right;
                    y = ay;
                    nx = 1f;
                    ny = 0f;
                    break;
                case ExplainerEdge.Bottom:
                    x = ax;
                    y = r.Bottom;
                    nx = 0f;
                    ny = 1f;
                    break;
                default:
                    x = ax;
                    y = r.Top;
                    nx = 0f;
                    ny = -1f;
                    break;
            }
        }

        private static readonly ExplainerEdge[] Sides = { ExplainerEdge.Top, ExplainerEdge.Bottom, ExplainerEdge.Left, ExplainerEdge.Right };

        private static int Put(float[] points, int count, float x, float y)
        {
            if ((2 * count) + 1 < points.Length)
            {
                points[2 * count] = x;
                points[(2 * count) + 1] = y;
                count++;
            }

            return count;
        }

        /// <summary>The shaft's half width at arc length <paramref name="s"/>: thin at the tail, swelling quickly to its full width at <paramref name="full"/>, then even.</summary>
        private static float ShaftHalf(float s, float full, float tail, float neck)
        {
            float q = full > 0f ? Clamp(s / full, 0f, 1f) : 1f;
            float e = 1f - ((1f - q) * (1f - q));
            return tail + ((neck - tail) * e);
        }

        /// <summary>The way's point and direction at arc length <paramref name="s"/> (from the samples).</summary>
        private static void Point(float[] xs, float[] ys, float[] ss, float s, out float x, out float y, out float dx, out float dy)
        {
            int n = xs.Length - 1, i = 1;
            while (i < n && ss[i] < s)
            {
                i++;
            }

            float seg = ss[i] - ss[i - 1];
            float f = seg > 0f ? Clamp((s - ss[i - 1]) / seg, 0f, 1f) : 0f;
            x = xs[i - 1] + ((xs[i] - xs[i - 1]) * f);
            y = ys[i - 1] + ((ys[i] - ys[i - 1]) * f);
            dx = xs[i] - xs[i - 1];
            dy = ys[i] - ys[i - 1];
        }

        /// <summary>The left normal (screen: (dy, −dx)) of the way at sample <paramref name="i"/>.</summary>
        private static void Normal(float[] xs, float[] ys, int i, out float nx, out float ny)
        {
            int a = Math.Max(0, i - 1), b = Math.Min(xs.Length - 1, i + 1);
            float dx = xs[b] - xs[a], dy = ys[b] - ys[a];
            float l = (float)Math.Sqrt((dx * dx) + (dy * dy));
            if (l < 0.0001f)
            {
                nx = 0f;
                ny = -1f;
                return;
            }

            nx = dy / l;
            ny = -dx / l;
        }

        private static float Clamp(float v, float lo, float hi) => v < lo ? lo : v > hi ? hi : v;
    }

    /// <summary>A part of the page lit through the veil (screen pixels): its lit box, its corners' radius, round or not.</summary>
    public readonly struct ExplainerHole
    {
        public ExplainerHole(Box box, float radius, bool round)
        {
            Box = box;
            Radius = radius;
            Round = round;
        }

        public Box Box { get; }

        public float Radius { get; }

        public bool Round { get; }
    }

    /// <summary>
    /// The look and motion of the explainer (the owner's word of 2026-12-15, after Squeeze Pop's (i): "the info that shows
    /// how a screen or a feature works"): the whole page dims under a dark veil (<c>ui.explainer.veil</c>), the page's logo
    /// comes back bright and a little larger on top, and the items pop in one after another down the page (<see
    /// cref="ExplainerClock"/>): a picture, a caption of one or two short lines in heavy white letters with a dark outline,
    /// its key words sky blue (<c>*word*</c>) or gold (<c>^word^</c>), the part of the page it is about lit through the veil
    /// in a yellow ring, and where there is a gap to cross a short thick yellow 3D arrow onto it (<see cref="ExplainerArrow"/>).
    /// A dark-red band may follow for a real caution, then "Tap to continue", breathing. Sizes in reference units, times in
    /// seconds. Engine-free; the playtest draws it (<c>Explainers</c>).
    /// </summary>
    public static class ExplainerLook
    {
        /// <summary>The captions' size, their line height (a share of the size) and their side margin (reference units).</summary>
        public const float CaptionUnits = 50f, LineShare = 1.22f, MarginUnits = 22f;

        /// <summary>The arrows' shaft width at the head (reference units): short, slim arrows.</summary>
        public const float ArrowUnits = 38f;

        /// <summary>The bright logo: this much larger about its box's centre and this much lower (reference units).</summary>
        public const float LogoScale = 1.15f, LogoShiftUnits = 16f;

        /// <summary>The warning band's height, its lines' size and its icon's share of the height (reference units).</summary>
        public const float BandUnits = 140f, BandTextUnits = 38f, BandIconShare = 0.84f;

        /// <summary>"Tap to continue"'s size and its centre line over the screen's bottom (reference units).</summary>
        public const float TapUnits = 44f, TapFromBottomUnits = 64f;

        /// <summary>A lit part: how much of the veil stays over it once lit, how long its light takes to open, and its rings' widths (reference units) and strengths.</summary>
        public const float SpotVeil = 0.22f, SpotSeconds = 0.32f, SpotGlowUnits = 12f, SpotLineUnits = 4f, SpotGlowAlpha = 0.24f, SpotLineAlpha = 0.9f;

        /// <summary>A lit part's default padding and corner radius (reference units).</summary>
        public const float SpotPadUnits = 10f, SpotRadiusUnits = 28f;

        /// <summary>The veil's picture is rendered at this share of the screen and stretched (the rings hide its soft edges).</summary>
        public const float VeilShare = 0.5f;

        /// <summary>An element's pop-in, the veil's fade-in and the arrow's growth after its item started (seconds).</summary>
        public const float PopSeconds = 0.42f, VeilSeconds = 0.22f, ArrowDelay = 0.17f, ArrowSeconds = 0.34f;

        /// <summary>A settled arrow pulls back this far (reference units) and pokes its part again, once every <see cref="NudgePeriod"/> seconds.</summary>
        public const float NudgeUnits = 7f, NudgePeriod = 1.3f;

        /// <summary>A settled picture floats up and down this far (reference units).</summary>
        public const float BobUnits = 4f;

        /// <summary>The caption's letters: their outline and extrusion (shares of the size) and their shadow.</summary>
        public const float OutlineEm = 0.085f, ExtrudeEm = 0.04f, ShadowAlpha = 0.45f;

        /// <summary>
        /// The caption's type: the game's round display letters (Lilita One, as the offers' and the bar's,
        /// <c>type.shop.*</c>), at <see cref="CaptionUnits"/>.
        /// </summary>
        public static readonly TypeStyle CaptionType = new TypeStyle("type.shop.explainer", CaptionUnits, true, false, 0f, 20f);

        /// <summary>The caption lines of <paramref name="text"/>: lines split at <c>|</c>, each parsed by <see cref="Parse"/>.</summary>
        public static IReadOnlyList<ExplainerLine> Lines(string text)
        {
            string[] parts = text.Split('|');
            var lines = new ExplainerLine[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                lines[i] = Parse(parts[i].Trim());
            }

            return lines;
        }

        /// <summary>
        /// A caption line without its marks and its marked runs: <c>*key*</c> sky blue, <c>^prize^</c> gold (a pair may
        /// take several words; an unclosed mark runs to the line's end; the other mark inside a run is a letter).
        /// </summary>
        public static ExplainerLine Parse(string line)
        {
            var plain = new StringBuilder(line.Length);
            var marks = new List<ExplainerMark>();
            int open = -1;
            char mark = '\0';
            foreach (char c in line)
            {
                if ((c == '*' || c == '^') && (open < 0 || c == mark))
                {
                    if (open < 0)
                    {
                        open = plain.Length;
                        mark = c;
                    }
                    else
                    {
                        if (plain.Length > open)
                        {
                            marks.Add(new ExplainerMark(open, plain.Length, mark == '^' ? ExplainerInk.Prize : ExplainerInk.Key));
                        }

                        open = -1;
                    }

                    continue;
                }

                plain.Append(c);
            }

            if (open >= 0 && plain.Length > open)
            {
                marks.Add(new ExplainerMark(open, plain.Length, mark == '^' ? ExplainerInk.Prize : ExplainerInk.Key));
            }

            return new ExplainerLine(plain.ToString(), marks);
        }

        /// <summary>A part's lit box (<paramref name="part"/> grown by <paramref name="pad"/> pixels each way) with its corners' radius, at most half its short side; round: the disc round it.</summary>
        public static ExplainerHole Spot(Box part, float pad, float radius, bool round)
        {
            Box box = part.Inset(-pad);
            if (round)
            {
                float r = (Math.Max(part.Width, part.Height) / 2f) + pad;
                box = Box.FromCenter(part.CenterX, part.CenterY, 2f * r, 2f * r);
                return new ExplainerHole(box, r, true);
            }

            return new ExplainerHole(box, Math.Min(radius, Math.Min(box.Width, box.Height) / 2f), false);
        }

        /// <summary>The veil picture's cache key for the lit parts <paramref name="holes"/> (in its pixels) on a screen of that size.</summary>
        public static string VeilKey(IReadOnlyList<ExplainerHole> holes, int width, int height)
        {
            var key = new StringBuilder("ui.explainer.veil/" + width + "x" + height);
            foreach (ExplainerHole h in holes)
            {
                key.Append('/').Append((int)h.Box.Left).Append(',').Append((int)h.Box.Top).Append(',').Append((int)h.Box.Right).Append(',').Append((int)h.Box.Bottom)
                    .Append(h.Round ? "o" : "r").Append((int)h.Radius);
            }

            return key.ToString();
        }

        /// <summary>The veil picture's size for a screen side.</summary>
        public static int VeilSize(float pixels) => Math.Max(8, (int)Math.Round(pixels * VeilShare));

        /// <summary>Back-out ease: 0 to 1 with a small overshoot past 1.</summary>
        public static float Back(float t)
        {
            t = Clamp01(t);
            const float C1 = 1.70158f, C3 = C1 + 1f;
            float u = t - 1f;
            return 1f + (C3 * u * u * u) + (C1 * u * u);
        }

        /// <summary>A soft ease-out.</summary>
        public static float EaseOut(float t)
        {
            t = Clamp01(t);
            return 1f - ((1f - t) * (1f - t) * (1f - t));
        }

        /// <summary>The veil's strength <paramref name="t"/> seconds after the (i).</summary>
        public static float Veil(float t) => Clamp01(t / VeilSeconds);

        /// <summary>The bright logo's scale (times its box) and alpha <paramref name="t"/> seconds after the (i).</summary>
        public static (float Scale, float Alpha) Logo(float t) => (LogoScale * (0.84f + (0.16f * Back(t / PopSeconds))), Clamp01(t / 0.16f));

        /// <summary>An item's fade-in <paramref name="t"/> seconds after it started.</summary>
        public static float ItemAlpha(float t) => Clamp01(t / 0.15f);

        /// <summary>An item's picture's scale: popping from 0.6 with a small overshoot.</summary>
        public static float ArtScale(float t) => 0.6f + (0.4f * Back(t / PopSeconds));

        /// <summary>A settled picture's float (reference units) <paramref name="clock"/> seconds after the (i), item <paramref name="index"/> out of step with the others.</summary>
        public static float Bob(float t, float clock, int index) => t < PopSeconds ? 0f : (float)Math.Sin((clock / 0.64) + (index * 1.9)) * BobUnits;

        /// <summary>A caption's scale and alpha: a moment after its picture, popping from 0.72.</summary>
        public static (float Scale, float Alpha) Caption(float t)
        {
            float p = Clamp01((t - 0.07f) / PopSeconds);
            return (0.72f + (0.28f * Back(p)), Clamp01((t - 0.07f) / 0.15f));
        }

        /// <summary>How much of its way the arrow has grown (0–1).</summary>
        public static float ArrowGrow(float t) => EaseOut((t - ArrowDelay) / ArrowSeconds);

        /// <summary>How far a settled arrow is drawn back from its part (reference units): it pokes the part again and again.</summary>
        public static float Nudge(float t)
        {
            float settled = t - ArrowDelay - ArrowSeconds;
            return settled <= 0f ? 0f : (float)(0.5 - (0.5 * Math.Cos(2.0 * Math.PI * settled / NudgePeriod))) * NudgeUnits;
        }

        /// <summary>A lit part's light (0–1): it opens with its item.</summary>
        public static float SpotLight(float t) => EaseOut(t / SpotSeconds);

        /// <summary>The band's opening (its height's share, from its centre line), alpha, its icon's pop and its lines' alpha <paramref name="t"/> seconds after it started.</summary>
        public static (float Open, float Alpha, float Icon, float Text) Band(float t) =>
            (0.35f + (0.65f * Back(t / 0.36f)), Clamp01(t / 0.16f), Back((t - 0.1f) / 0.38f), Clamp01((t - 0.14f) / 0.26f));

        /// <summary>"Tap to continue"'s scale and alpha: it fades in, then breathes.</summary>
        public static (float Scale, float Alpha) Tap(float t)
        {
            float a = Clamp01(t / 0.3f);
            if (t <= 0.3f)
            {
                return (1f, a);
            }

            double ph = 2.0 * Math.PI * (t - 0.3f) / 1.5;
            return (1f + (0.035f * (float)Math.Sin(ph)), a * (0.84f + (0.16f * (float)(0.5 + (0.5 * Math.Sin(ph))))));
        }

        private static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;
    }
}
