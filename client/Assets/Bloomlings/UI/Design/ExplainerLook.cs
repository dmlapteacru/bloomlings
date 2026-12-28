using System;
using System.Collections.Generic;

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
    /// in order, then the note when there is one, then "Tap to continue". The first step shows
    /// <see cref="FirstSeconds"/> after the (i), each next one <see cref="StepSeconds"/> later, "Tap to continue"
    /// <see cref="TapGapSeconds"/> after the last. A tap while some are still to come shows the next one at once and the
    /// rest one after another from there; once all have shown, a tap closes it (not within <see cref="CloseGuardSeconds"/>
    /// of "Tap to continue" showing). Times are the screen clock's seconds. Engine-free.
    /// </summary>
    public sealed class ExplainerClock
    {
        /// <summary>The first step this long after the (i), then one every <see cref="StepSeconds"/>, "Tap to continue" <see cref="TapGapSeconds"/> after the last.</summary>
        public const float FirstSeconds = 0.3f, StepSeconds = 0.7f, TapGapSeconds = 0.6f;

        /// <summary>A tap closes only this long after "Tap to continue" showed; after closing, taps are swallowed <see cref="AfterCloseSeconds"/> (the second tap of a double tap would land on the page).</summary>
        public const float CloseGuardSeconds = 0.3f, AfterCloseSeconds = 0.35f;

        /// <summary>An element not scheduled yet.</summary>
        public const float Pending = float.MaxValue;

        private readonly float[] _at;

        public ExplainerClock(int items, bool note, float openedAt)
        {
            Items = Math.Max(0, items);
            HasNote = note;
            OpenedAt = openedAt;
            _at = new float[Items + (note ? 1 : 0) + 1];
            for (int i = 0; i < _at.Length; i++)
            {
                _at[i] = Pending;
            }

            Schedule(0, openedAt + FirstSeconds, openedAt);
        }

        /// <summary>When the (i) opened it (the dark and the title come in from here).</summary>
        public float OpenedAt { get; }

        /// <summary>The steps' count.</summary>
        public int Items { get; }

        /// <summary>Whether a note follows the steps.</summary>
        public bool HasNote { get; }

        /// <summary>The elements: the steps, the note, "Tap to continue".</summary>
        public int Count => _at.Length;

        /// <summary>The note's element, or −1.</summary>
        public int Note => HasNote ? Items : -1;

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
    /// The explainer's thick 3D arrow (chunky, yellow): its outline along its way (<see cref="Outline"/>: a closed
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

    /// <summary>One step of a page's "How to play?" for its layout: how many lines its caption has, and whether its picture is a wide one (the last, the prize).</summary>
    public readonly struct ExplainerShape
    {
        public ExplainerShape(int lines, bool wide)
        {
            Lines = lines;
            Wide = wide;
        }

        public int Lines { get; }

        public bool Wide { get; }
    }

    /// <summary>
    /// Where a "How to play?" stands on a screen (<see cref="ExplainerLook.Layout"/>): the title, each step's picture and caption, the arrows
    /// between the steps, the note and "Tap to continue". <see cref="V"/> is its unit in pixels: the page's, or smaller where the screen is short.
    /// </summary>
    public sealed class ExplainerPage
    {
        internal ExplainerPage(float v, float x, float titleY, Box[] pictures, float[] captions, ExplainerCurve[] arrows, float noteTop, float tapY)
        {
            V = v;
            X = x;
            TitleY = titleY;
            Pictures = pictures;
            Captions = captions;
            Arrows = arrows;
            NoteTop = noteTop;
            TapY = tapY;
        }

        public float V { get; }

        /// <summary>The middle across the screen.</summary>
        public float X { get; }

        public float TitleY { get; }

        public IReadOnlyList<Box> Pictures { get; }

        /// <summary>The top of each step's caption (its lines in the middle under its picture, kept on the screen).</summary>
        public IReadOnlyList<float> Captions { get; }

        /// <summary>The arrow from step i to step i + 1.</summary>
        public IReadOnlyList<ExplainerCurve> Arrows { get; }

        public float NoteTop { get; }

        public float TapY { get; }
    }

    /// <summary>
    /// The look and motion of a page's explainer, "How to play?" (the owner's word and screenshot of 2026-12-28: "the info is tied to what is on
    /// the screen, the moment something scrolls it all slides off; make every info so that it does not look at the screen at all"; before it,
    /// since 2026-12-15, captions pointed at the page's own parts): the page dims under one dark veil (<c>ui.explainer.veil</c>) and three or four steps come one after another
    /// (<see cref="ExplainerClock"/>), left, right, left, and the prize last, wide: each a picture of the game's own and a short caption under it, a
    /// short thick yellow arrow (<see cref="ExplainerArrow"/>) from one to the next, then a note, if the game has something to add, and "Tap to
    /// continue", breathing. Nothing of it is measured on the page: only the screen's size counts. Sizes in reference units, times in seconds.
    /// Engine-free; the playtest draws it (<c>Explainers</c>).
    /// </summary>
    public static class ExplainerLook
    {
        /// <summary>The title's, a caption's, the note's and "Tap to continue"'s letters, and a line's height (a share of its letters).</summary>
        public const float TitleUnits = 104f, CaptionUnits = 56f, NoteUnits = 48f, TapUnits = 84f, LineShare = 1.16f;

        /// <summary>A picture's side, a wide one's width, and the steps' middles from the screen's: left, right, and the wide one of four and of three.</summary>
        public const float PictureUnits = 336f, WideUnits = 620f, SideUnits = 262f, WideFourUnits = 122f, WideThreeUnits = -40f;

        /// <summary>A caption under its picture: the gap, and the most room its lines have (a wide picture's, any other's).</summary>
        public const float CaptionGap = 12f, WideRoom = 760f, Room = 500f;

        /// <summary>The arrows' shaft width.</summary>
        public const float ArrowUnits = 54f;

        /// <summary>The title's middle under the safe area's top, the first picture's top, how much lower the second one is, and the gaps under a caption, over the note, over "Tap to continue" and under it.</summary>
        private const float TitleAt = 78f, FirstAt = 186f, SecondLower = 196f, UnderCaption = 34f, OverNote = 44f, OverTap = 96f, UnderTap = 74f;

        /// <summary>How dark the page gets under it.</summary>
        public const float Dark = 0.9f;

        /// <summary>A step's pop-in, the dark's fade-in, and an arrow's growth, which begins before its step does (seconds).</summary>
        public const float PopSeconds = 0.42f, VeilSeconds = 0.22f, ArrowBefore = 0.2f, ArrowSeconds = 0.34f;

        /// <summary>A settled picture floats up and down this far (reference units).</summary>
        public const float BobUnits = 4f;

        /// <summary>The letters: soft light ones in a thick dark outline, the chests' "Tap to open" ones.</summary>
        public static readonly TextLook Letters = ChestOpening.WordsLook;

        /// <summary>The type of every line of it: the game's round display letters.</summary>
        public static readonly TypeStyle CaptionType = new TypeStyle("type.shop.explainer", CaptionUnits, true, false, 0f, 20f);

        /// <summary>A text's lines, parted by <c>|</c>.</summary>
        public static string[] Lines(string text)
        {
            string[] lines = text.Split('|');
            for (int i = 0; i < lines.Length; i++)
            {
                lines[i] = lines[i].Trim();
            }

            return lines;
        }

        /// <summary>
        /// The steps on a screen's safe area <paramref name="safe"/>, <paramref name="u"/> pixels a unit, with <paramref name="note"/> lines of note (0: none): as large as
        /// the page's unit where they fit, else smaller; the height left over goes between the rows.
        /// </summary>
        public static ExplainerPage Layout(Box safe, float u, IReadOnlyList<ExplainerShape> steps, int note)
        {
            float need = Place(steps, note, 0f, null, null, out _, out _), v = Math.Min(u, Math.Min(safe.Height / need, safe.Width / 1060f));
            float slack = Math.Min(48f, Math.Max(0f, (safe.Height / v) - need) / (steps.Count + 3f));
            var tops = new float[steps.Count];
            var captions = new float[steps.Count];
            float height = Place(steps, note, slack, tops, captions, out float noteTop, out float tapY), top = safe.Top + (0.35f * Math.Max(0f, safe.Height - (height * v)));
            var pictures = new Box[steps.Count];
            for (int i = 0; i < steps.Count; i++)
            {
                float w = (steps[i].Wide ? WideUnits : PictureUnits) * v, x = safe.CenterX + (Middle(steps, i) * v);
                pictures[i] = new Box(x - (w / 2f), top + (tops[i] * v), x + (w / 2f), top + ((tops[i] + PictureUnits) * v));
                captions[i] = top + (captions[i] * v);
            }

            var arrows = new ExplainerCurve[Math.Max(0, steps.Count - 1)];
            for (int i = 0; i < arrows.Length; i++)
            {
                arrows[i] = Between(pictures[i], pictures[i + 1], steps[i + 1].Wide, v);
            }

            return new ExplainerPage(v, safe.CenterX, top + (TitleAt * v), pictures, captions, arrows, top + (noteTop * v), top + (tapY * v));
        }

        private static float Middle(IReadOnlyList<ExplainerShape> steps, int i) =>
            steps[i].Wide ? (i % 2 == 1 ? WideFourUnits : WideThreeUnits) : i % 2 == 0 ? -SideUnits : SideUnits;

        /// <summary>The rows from the title down, in units from the top, each gap <paramref name="slack"/> wider: the pictures' tops, their captions' and the rest. Gives the whole height.</summary>
        private static float Place(IReadOnlyList<ExplainerShape> steps, int note, float slack, float[]? tops, float[]? captions, out float noteTop, out float tapY)
        {
            float left = FirstAt + slack, right = left + SecondLower, end = 0f;
            for (int i = 0; i < steps.Count; i++)
            {
                // Each side goes on under its own last caption; a wide one lies under both.
                float at = i == 0 ? left : i == 1 && !steps[i].Wide ? right : steps[i].Wide ? Math.Max(left, right) : i % 2 == 0 ? left : right;
                float caption = at + PictureUnits + CaptionGap, below = caption + (steps[i].Lines * CaptionUnits * LineShare) + UnderCaption + slack;
                if (tops != null && captions != null)
                {
                    tops[i] = at;
                    captions[i] = caption;
                }

                if (i % 2 == 0)
                {
                    left = below;
                    right = Math.Max(right, at + SecondLower);
                }
                else
                {
                    right = below;
                    left = Math.Max(left, at + SecondLower);
                }

                end = Math.Max(end, below - UnderCaption - slack);
            }

            noteTop = end + OverNote + slack;
            float noteEnd = note > 0 ? noteTop + (note * NoteUnits * LineShare) : end;
            tapY = noteEnd + OverTap + slack;
            return tapY + UnderTap;
        }

        /// <summary>The short way from a picture to the next one: out of the side that faces it, bending down onto it.</summary>
        private static ExplainerCurve Between(Box from, Box to, bool wide, float v)
        {
            bool right = to.CenterX > from.CenterX;
            float side = right ? 1f : -1f, x0 = (right ? from.Right : from.Left) + (side * 4f * v), y0 = from.Top + (0.62f * from.Height);
            if (wide)
            {
                // Short, down onto the wide picture, beside the caption between them.
                float y3 = to.Top - (4f * v);
                x0 += side * 72f * v;
                y0 = Math.Max(y0, y3 - (196f * v));
                float x3 = x0 + (side * 98f * v);
                return new ExplainerCurve(x0, y0, x0 + (side * 62f * v), y0 + (2f * v), x3 - (side * 4f * v), y3 - (104f * v), x3, y3, 1f);
            }

            float tx = (right ? to.Left : to.Right) + (side * (right ? 6f : -8f) * v), ty = to.Top + ((right ? 0.24f : 0.10f) * to.Height);
            return new ExplainerCurve(x0, y0, x0 + (side * 84f * v), y0 - (12f * v), tx - (side * 62f * v), ty - (66f * v), tx, ty, 1f);
        }

        /// <summary>Back-out ease: 0 to 1 with a small overshoot past 1.</summary>
        public static float Back(float t) => Motion.Back(t);

        /// <summary>The dark's strength <paramref name="t"/> seconds after the (i).</summary>
        public static float Veil(float t) => Dark * Motion.Clamp01(t / VeilSeconds);

        /// <summary>The title's scale <paramref name="t"/> seconds after the (i): it pops up from nothing.</summary>
        public static float Title(float t) => t <= 0f ? 0f : Motion.Back(t / PopSeconds);

        /// <summary>A picture's scale <paramref name="t"/> seconds after its step started.</summary>
        public static float Picture(float t) => t <= 0f ? 0f : Motion.Back(t / PopSeconds);

        /// <summary>A settled picture's float (reference units) <paramref name="clock"/> seconds after the (i), step <paramref name="index"/> out of step with the others; none until it has settled.</summary>
        public static float Bob(float t, float clock, int index) => BobUnits * Motion.Smooth((t - PopSeconds) / 0.5f) * (float)Math.Sin((clock / 0.64) + (index * 1.9));

        /// <summary>A caption's (and the note's) scale: a moment after its picture.</summary>
        public static float Caption(float t) => t <= 0.08f ? 0f : Motion.Back((t - 0.08f) / PopSeconds);

        /// <summary>How much of its way the arrow to a step has grown (0–1), <paramref name="t"/> seconds after that step started: it points there before the step comes.</summary>
        public static float ArrowGrow(float t) => Motion.Out((t + ArrowBefore) / ArrowSeconds);

        /// <summary>"Tap to continue"'s scale: it pops up, then breathes.</summary>
        public static float Tap(float t) => t <= 0f ? 0f : Motion.Back(t / 0.3f) * (1f + (0.035f * (float)Math.Sin(2.0 * Math.PI * (t - 0.3f) / 1.5) * Motion.Smooth((t - 0.3f) / 0.3f)));
    }
}
