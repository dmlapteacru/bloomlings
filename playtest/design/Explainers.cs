using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// What an explainer shows over its page (the owner's word of 2026-12-15: Squeeze Pop's (i), "the info that shows how a
    /// screen or a feature works; copy the whole mechanic, we will make such explanations on certain screens"), all in
    /// screen pixels from the page's own layout. The page builds it every frame (<see cref="DesignApp.OpenExplainer"/>), so
    /// it follows the page on any screen and after a size change; its items must keep their order.
    /// </summary>
    public sealed class Explainer
    {
        /// <summary>Draws the page's logo or title in its box as the page itself draws it; the explainer draws it bright over the veil, a little larger. Null: none.</summary>
        public Action<IPainter, Box>? Logo { get; set; }

        /// <summary>The page's logo box (the bright logo's pivot).</summary>
        public Box LogoBox { get; set; }

        /// <summary>The items in the order they show (zig-zag them down the page: left, right, left …).</summary>
        public List<ExplainItem> Items { get; } = new List<ExplainItem>();

        /// <summary>The red band after the items (only for a real caution), or null.</summary>
        public ExplainWarning? Warning { get; set; }

        /// <summary>The centre line of "Tap to continue" (screen pixels); NaN: <see cref="ExplainerLook.TapFromBottomUnits"/> over the safe area's bottom.</summary>
        public float TapY { get; set; } = float.NaN;
    }

    /// <summary>
    /// One item of an explainer: a picture (optional), a caption of one or two short lines (<c>|</c> breaks a line; <c>*key*</c>
    /// sky blue, <c>^prize^</c> gold), the parts of the page it is about lit through the veil, and an optional short arrow
    /// from the caption onto its part. The caption stands under the picture unless <see cref="At"/> puts it elsewhere.
    /// </summary>
    public sealed class ExplainItem
    {
        public ExplainItem(string caption)
        {
            Lines = ExplainerLook.Lines(caption);
        }

        public IReadOnlyList<ExplainerLine> Lines { get; }

        /// <summary>The caption's size (reference units; shrunk to fit the screen's width).</summary>
        public float CaptionUnits { get; set; } = ExplainerLook.CaptionUnits;

        public Box ArtBox { get; private set; }

        public Action<IPainter, Box>? DrawArt { get; private set; }

        /// <summary>The caption block's centre (screen pixels); NaN: centred under the picture.</summary>
        public float CaptionX { get; private set; } = float.NaN;

        public float CaptionY { get; private set; } = float.NaN;

        public ExplainerArrowSpec? Arrow { get; private set; }

        /// <summary>The lit parts: each part, its padding and corner radius (reference units), round or not.</summary>
        public List<(Box Part, float PadUnits, float RadiusUnits, bool Round)> Spots { get; } = new List<(Box, float, float, bool)>();

        /// <summary>A picture drawn by <paramref name="draw"/> in <paramref name="box"/> (screen pixels).</summary>
        public ExplainItem Art(Box box, Action<IPainter, Box> draw)
        {
            ArtBox = box;
            DrawArt = draw;
            return this;
        }

        /// <summary>Puts the caption block's centre at (<paramref name="x"/>, <paramref name="y"/>) (screen pixels; it is kept on the screen).</summary>
        public ExplainItem At(float x, float y)
        {
            CaptionX = x;
            CaptionY = y;
            return this;
        }

        /// <summary>
        /// An arrow from the caption onto the page's part <paramref name="target"/>: its tip just off the edge
        /// <paramref name="onto"/> at <paramref name="along"/> of it, arriving square to it; its tail off the caption's side
        /// <paramref name="leave"/> (<see cref="ExplainerEdge.Auto"/>: the facing ones). <paramref name="bend"/> bows it more.
        /// </summary>
        public ExplainItem ArrowTo(Box target, ExplainerEdge onto = ExplainerEdge.Auto, ExplainerEdge leave = ExplainerEdge.Auto, float along = 0.5f, float bend = 0f)
        {
            Arrow = new ExplainerArrowSpec { Aim = ExplainerAim.ToBox, Target = target, Onto = onto, Leave = leave, Along = along, Bend = bend };
            return this;
        }

        /// <summary>An arrow from the caption onto a round part (centre, radius): its tip off the rim at <paramref name="degrees"/> (0 right, 90 down, −90 up), arriving at the centre.</summary>
        public ExplainItem ArrowToCircle(float cx, float cy, float r, float degrees, ExplainerEdge leave = ExplainerEdge.Auto, float bend = 0f)
        {
            Arrow = new ExplainerArrowSpec { Aim = ExplainerAim.ToCircle, Target = Box.FromCenter(cx, cy, 2f * r, 2f * r), Along = degrees, Leave = leave, Bend = bend };
            return this;
        }

        /// <summary>An arrow from the caption to the point (<paramref name="x"/>, <paramref name="y"/>), arriving along (<paramref name="inX"/>, <paramref name="inY"/>): for a part that is not a box's edge.</summary>
        public ExplainItem ArrowAt(float x, float y, float inX, float inY, ExplainerEdge leave = ExplainerEdge.Auto, float bend = 0f)
        {
            Arrow = new ExplainerArrowSpec { Aim = ExplainerAim.ToPoint, ToX = x, ToY = y, InX = inX, InY = inY, Leave = leave, Bend = bend };
            return this;
        }

        /// <summary>Lights <paramref name="part"/> through the veil when the item shows: a rounded box <paramref name="padUnits"/> larger each way (lit parts must not overlap).</summary>
        public ExplainItem Spot(Box part, float padUnits = ExplainerLook.SpotPadUnits, float radiusUnits = ExplainerLook.SpotRadiusUnits)
        {
            Spots.Add((part, padUnits, radiusUnits, false));
            return this;
        }

        /// <summary>Lights a round part (centre, radius) through the veil: a disc <paramref name="padUnits"/> larger.</summary>
        public ExplainItem SpotCircle(float cx, float cy, float r, float padUnits = ExplainerLook.SpotPadUnits)
        {
            Spots.Add((Box.FromCenter(cx, cy, 2f * r, 2f * r), padUnits, 0f, true));
            return this;
        }
    }

    /// <summary>The full-width dark-red band after the items (a real caution only): an icon at its left and one or two lines.</summary>
    public sealed class ExplainWarning
    {
        public ExplainWarning(float centerY, string text)
        {
            CenterY = centerY;
            Lines = ExplainerLook.Lines(text);
        }

        /// <summary>The band's centre line (screen pixels).</summary>
        public float CenterY { get; }

        public IReadOnlyList<ExplainerLine> Lines { get; }

        /// <summary>Draws the band's icon in its square at the band's left, or null.</summary>
        public Action<IPainter, Box>? Icon { get; set; }
    }

    /// <summary>
    /// Draws an open explainer (<see cref="Explainer"/>, <see cref="ExplainerLook"/>) over its page: the veil with the parts
    /// of the items shown so far lit through it in a yellow ring, the page's logo bright on top, the items popping in one
    /// after another (picture, caption, arrow growing onto its part and poking it), the warning band unfolding, and "Tap to
    /// continue" breathing. It takes every tap (<paramref name="tap"/>); nothing in it is pressable.
    /// </summary>
    public static class Explainers
    {
        private static readonly float[] Buffer = ExplainerArrow.NewBuffer();

        public static void Draw(IPainter p, Explainer ex, ExplainerClock clock, float now, Action tap)
        {
            p.Mark("ui.explainer");
            p.Hit(new Box(0f, 0f, p.Width, p.Height), tap);
            float u = p.U(1f);
            float t = now - clock.OpenedAt;
            Veil(p, ex, clock, now, ExplainerLook.Veil(t));

            if (ex.Logo != null)
            {
                (float scale, float alpha) = ExplainerLook.Logo(t);
                Box b = ex.LogoBox;
                p.PushAlpha(alpha);
                p.PushTransform(0f, ExplainerLook.LogoShiftUnits * u, scale, b.CenterX, b.CenterY);
                ex.Logo(p, b);
                p.PopTransform();
                p.PopAlpha();
            }

            for (int i = 0; i < ex.Items.Count && i < clock.Items; i++)
            {
                float lt = clock.Since(i, now);
                if (lt >= 0f)
                {
                    Item(p, ex.Items[i], i, lt, t);
                }
            }

            if (ex.Warning != null && clock.HasWarning)
            {
                float lt = clock.Since(clock.Warning, now);
                if (lt >= 0f)
                {
                    Band(p, ex.Warning, lt);
                }
            }

            float tt = clock.Since(clock.TapLine, now);
            if (tt >= 0f)
            {
                TapLine(p, ex, tt);
            }
        }

        /// <summary>A caption's lines laid out: its size scale for <see cref="ExplainerLook.CaptionType"/>, its line height and its block (screen pixels).</summary>
        public static (float Scale, float Line, Box Block) Caption(IPainter p, ExplainItem item)
        {
            float margin = p.U(ExplainerLook.MarginUnits);
            float scale = Fit(p, item.Lines, item.CaptionUnits, p.Width - (2f * margin));
            float line = p.U(ExplainerLook.CaptionType.Size) * scale * ExplainerLook.LineShare;
            float half = Widest(p, item.Lines, scale) / 2f;
            float height = line * item.Lines.Count;
            float cx = float.IsNaN(item.CaptionX) ? item.ArtBox.CenterX : item.CaptionX;
            float top = float.IsNaN(item.CaptionY) ? item.ArtBox.Bottom + p.U(2f) : item.CaptionY - (height / 2f);
            cx = Math.Max(margin + half, Math.Min(Math.Max(margin + half, p.Width - margin - half), cx));
            return (scale, line, new Box(cx - half, top, cx + half, top + height));
        }

        /// <summary>The lit parts of the items shown so far, the veil with them cut out at its strength, and each part's thinning veil and ring.</summary>
        private static void Veil(IPainter p, Explainer ex, ExplainerClock clock, float now, float strength)
        {
            float u = p.U(1f);
            var holes = new List<ExplainerHole>();
            for (int i = 0; i < ex.Items.Count && i < clock.Items; i++)
            {
                if (!clock.Shown(i, now))
                {
                    continue;
                }

                foreach ((Box part, float pad, float radius, bool round) in ex.Items[i].Spots)
                {
                    holes.Add(ExplainerLook.Spot(part, pad * u, radius * u, round));
                }
            }

            float k = ExplainerLook.VeilShare;
            int pw = ExplainerLook.VeilSize(p.Width), ph = ExplainerLook.VeilSize(p.Height);
            float sx = pw / Math.Max(1f, p.Width), sy = ph / Math.Max(1f, p.Height);
            var scaled = new List<ExplainerHole>(holes.Count);
            foreach (ExplainerHole h in holes)
            {
                scaled.Add(new ExplainerHole(new Box(h.Box.Left * sx, h.Box.Top * sy, h.Box.Right * sx, h.Box.Bottom * sy), h.Radius * sx, h.Round));
            }

            p.PushAlpha(strength);
            p.PushTransform(0f, 0f, 1f / k, 0f, 0f);
            p.Picture(ExplainerLook.VeilKey(scaled, pw, ph), new Box(0f, 0f, p.Width * k, p.Height * k), (w, h) => UiRaster.ExplainerVeil(w, h, Rescale(scaled, w / (float)pw, h / (float)ph)));
            p.PopTransform();

            // Each lit part: the veil over it thinning as its item pops in, ringed in a soft yellow glow and a fine line.
            int at = 0;
            for (int i = 0; i < ex.Items.Count && i < clock.Items; i++)
            {
                if (!clock.Shown(i, now))
                {
                    continue;
                }

                float o = ExplainerLook.SpotLight(clock.Since(i, now));
                Rgba veil = C.ExplainerVeil.WithAlpha((C.ExplainerVeil.A / 255f) * (1f - (o * (1f - ExplainerLook.SpotVeil))));
                for (int j = 0; j < ex.Items[i].Spots.Count; j++, at++)
                {
                    ExplainerHole h = holes[at];
                    if (h.Round)
                    {
                        float cx = h.Box.CenterX, cy = h.Box.CenterY;
                        p.FillCircle(cx, cy, h.Radius, veil);
                        p.StrokeCircle(cx, cy, h.Radius, ExplainerLook.SpotGlowUnits * u, C.ExplainerSpot.WithAlpha(ExplainerLook.SpotGlowAlpha * o));
                        p.StrokeCircle(cx, cy, h.Radius, ExplainerLook.SpotLineUnits * u, C.ExplainerSpot.WithAlpha(ExplainerLook.SpotLineAlpha * o));
                    }
                    else
                    {
                        p.FillRound(h.Box, h.Radius, veil);
                        p.StrokeRound(h.Box, h.Radius, ExplainerLook.SpotGlowUnits * u, C.ExplainerSpot.WithAlpha(ExplainerLook.SpotGlowAlpha * o));
                        p.StrokeRound(h.Box, h.Radius, ExplainerLook.SpotLineUnits * u, C.ExplainerSpot.WithAlpha(ExplainerLook.SpotLineAlpha * o));
                    }
                }
            }

            p.PopAlpha();
        }

        private static IReadOnlyList<ExplainerHole> Rescale(List<ExplainerHole> holes, float sx, float sy)
        {
            if (Math.Abs(sx - 1f) < 0.001f && Math.Abs(sy - 1f) < 0.001f)
            {
                return holes;
            }

            var list = new List<ExplainerHole>(holes.Count);
            foreach (ExplainerHole h in holes)
            {
                list.Add(new ExplainerHole(new Box(h.Box.Left * sx, h.Box.Top * sy, h.Box.Right * sx, h.Box.Bottom * sy), h.Radius * sx, h.Round));
            }

            return list;
        }

        /// <summary>An item <paramref name="lt"/> seconds after it started: it fades in, its picture pops and then floats, its caption pops a moment later, its arrow grows onto its part and pokes it.</summary>
        private static void Item(IPainter p, ExplainItem item, int index, float lt, float clock)
        {
            float u = p.U(1f);
            p.PushAlpha(ExplainerLook.ItemAlpha(lt));
            (float scale, float line, Box block) = Caption(p, item);
            if (item.Arrow != null)
            {
                float grow = ExplainerLook.ArrowGrow(lt);
                if (grow > 0f)
                {
                    ExplainerCurve curve = ExplainerArrow.Resolve(item.Arrow, block, u);
                    Arrow(p, curve, item.Arrow.SizeUnits * u * curve.WidthShare, grow, grow < 1f ? 0f : ExplainerLook.Nudge(lt) * u);
                }
            }

            if (item.DrawArt != null && !item.ArtBox.IsEmpty)
            {
                Box art = item.ArtBox;
                p.PushTransform(0f, ExplainerLook.Bob(lt, clock, index) * u, ExplainerLook.ArtScale(lt), art.CenterX, art.CenterY);
                item.DrawArt(p, art);
                p.PopTransform();
            }

            (float cs, float ca) = ExplainerLook.Caption(lt);
            if (ca > 0f)
            {
                p.PushAlpha(ca);
                p.PushTransform(0f, 0f, cs, block.CenterX, block.CenterY);
                p.Mark("ui.explainer.caption");
                Lines(p, item.Lines, block.CenterX, block.Top, line, scale, CaptionLook);
                p.PopTransform();
                p.PopAlpha();
            }

            p.PopAlpha();
        }

        /// <summary>The caption's letters: white, a touch bluer at the bottom, in a thick dark navy outline over a short block and a soft shadow.</summary>
        private static readonly TextLook CaptionLook = new TextLook(C.ExplainerCaptionTop, C.ExplainerCaptionBottom, C.ExplainerOutline, ExplainerLook.OutlineEm, ExplainerLook.ExtrudeEm, ExplainerLook.ShadowAlpha);

        private static readonly TextLook KeyLook = new TextLook(C.ExplainerKeyTop, C.ExplainerKey, C.ExplainerKey, 0f, 0f, 0f);

        private static readonly TextLook PrizeLook = new TextLook(C.ExplainerPrizeTop, C.ExplainerPrize, C.ExplainerPrize, 0f, 0f, 0f);

        private static readonly TextLook BandLook = new TextLook(C.ExplainerCaptionTop, C.ExplainerCaptionTop, C.ExplainerBandOutline, 0.075f, 0.035f, 0.3f);

        private static readonly TextLook TapLook = new TextLook(C.ExplainerTapTop, C.ExplainerTapBottom, C.ExplainerTapOutline, ExplainerLook.OutlineEm, 0.035f, 0.4f);

        /// <summary>Caption lines centred on <paramref name="cx"/> from <paramref name="top"/>: each line whole in <paramref name="look"/>, then its marked words' faces over it.</summary>
        private static void Lines(IPainter p, IReadOnlyList<ExplainerLine> lines, float cx, float top, float line, float scale, TextLook look)
        {
            p.Mark("font.shop");
            TypeStyle type = ExplainerLook.CaptionType;
            for (int i = 0; i < lines.Count; i++)
            {
                string text = lines[i].Plain;
                if (text.Length == 0)
                {
                    continue;
                }

                float cy = top + (line * (i + 0.5f));
                p.Text(text, cx, cy, type, look.FillTop, 0f, scale, look);
                if (lines[i].Marks.Count == 0)
                {
                    continue;
                }

                float left = cx - (p.MeasureText(text, type, scale) / 2f);
                foreach (ExplainerMark m in lines[i].Marks)
                {
                    float x = left + (m.Start > 0 ? p.MeasureText(text.Substring(0, m.Start), type, scale) : 0f);
                    TextLook face = m.Ink == ExplainerInk.Prize ? PrizeLook : KeyLook;
                    p.TextLeft(text.Substring(m.Start, m.End - m.Start), x, cy, type, face.FillTop, 0f, scale, face);
                }
            }
        }

        /// <summary>The size scale (for <see cref="ExplainerLook.CaptionType"/>) of lines at <paramref name="units"/>, shrunk so the widest fits <paramref name="room"/>.</summary>
        private static float Fit(IPainter p, IReadOnlyList<ExplainerLine> lines, float units, float room)
        {
            float scale = units / ExplainerLook.CaptionType.Size;
            float widest = Widest(p, lines, scale);
            return widest > room && widest > 0f ? scale * room / widest : scale;
        }

        private static float Widest(IPainter p, IReadOnlyList<ExplainerLine> lines, float scale)
        {
            float max = 0f;
            foreach (ExplainerLine l in lines)
            {
                max = Math.Max(max, p.MeasureText(l.Plain, ExplainerLook.CaptionType, scale));
            }

            return max;
        }

        /// <summary>
        /// The thick 3D arrow, as the reference's: a soft dark shadow, a dark edge, an orange side under the face (the face
        /// lifted off it, so the side shows along the lower edges), a light rim and the yellow face, lighter on its upper part.
        /// <paramref name="nudge"/> draws it back from its tip along its head's direction.
        /// </summary>
        private static void Arrow(IPainter p, ExplainerCurve curve, float w, float grow, float nudge)
        {
            p.Mark("ui.explainer.arrow");
            int n = ExplainerArrow.Outline(curve, w, grow, Buffer, out float ax, out float ay, out float top, out float bottom);
            if (n < 3)
            {
                return;
            }

            float depth = 0.17f * w, slant = 0.22f, lift = 0.055f * w;
            float bx = (-ax * nudge) - (slant * lift), by = (-ay * nudge) - lift;
            for (int i = 0; i < 3; i++)
            {
                p.PushTransform(bx + (0.06f * w), by + (0.3f * w), 1f, 0f, 0f);
                Rgba shade = C.ExplainerShadow.WithAlpha((34f + (18f * i)) / 255f);
                p.FillPolygon(Buffer, 0, n, shade);
                p.StrokePolygon(Buffer, 0, n, (0.46f - (0.15f * i)) * w, shade);
                p.PopTransform();
            }

            for (int i = 0; i <= 3; i++)
            {
                float d = depth * i / 3f;
                p.PushTransform(bx + (slant * d), by + d, 1f, 0f, 0f);
                p.FillPolygon(Buffer, 0, n, C.ExplainerArrowEdge);
                p.StrokePolygon(Buffer, 0, n, 0.1f * w, C.ExplainerArrowEdge);
                p.PopTransform();
            }

            for (int i = 3; i >= 1; i--)
            {
                float d = depth * i / 3f;
                p.PushTransform(bx + (slant * d), by + d, 1f, 0f, 0f);
                p.FillPolygon(Buffer, 0, n, C.ExplainerArrowSide);
                p.PopTransform();
            }

            p.PushTransform(bx, by, 1f, 0f, 0f);
            p.FillPolygon(Buffer, 0, n, C.ExplainerArrowRim);
            p.PopTransform();

            // The face a little lower over the rim (the rim shows along the upper edges), lighter toward its top in soft steps.
            p.PushTransform(bx + (slant * lift), by + lift, 1f, 0f, 0f);
            p.FillPolygon(Buffer, 0, n, C.ExplainerArrow);
            const int Steps = 4;
            float span = bottom - top;
            for (int s = 0; s < Steps; s++)
            {
                float edge = top + (span * 0.55f * (Steps - s) / Steps);
                p.PushClip(new Box(-1e5f, top - span, 1e5f, edge));
                p.FillPolygon(Buffer, 0, n, C.ExplainerArrow.Mix(C.ExplainerArrowLight, (s + 1f) / Steps));
                p.PopClip();
            }

            p.PopTransform();
        }

        /// <summary>The red band: it unfolds from its centre line, its icon pops at its left, its lines beside it.</summary>
        private static void Band(IPainter p, ExplainWarning w, float lt)
        {
            p.Mark("ui.explainer.band");
            float u = p.U(1f);
            (float open, float alpha, float icon, float textAlpha) = ExplainerLook.Band(lt);
            float h = ExplainerLook.BandUnits * u, cy = w.CenterY;
            p.PushAlpha(alpha);
            p.PushSquash(1f, open, p.Width / 2f, cy);
            p.Picture("ui.explainer.band", new Box(0f, cy - (h / 2f), p.Width, cy + (h / 2f)), (pw, ph) => UiRaster.ExplainerBand(pw, ph));
            p.PopTransform();

            float side = h * ExplainerLook.BandIconShare, iconLeft = 36f * u;
            float textLeft = w.Icon != null ? iconLeft + side + (10f * u) : 30f * u, textRight = Math.Max(textLeft + u, p.Width - (30f * u));
            if (w.Icon != null && icon > 0f)
            {
                Box box = new Box(iconLeft, cy - (side / 2f), iconLeft + side, cy + (side / 2f));
                p.PushTransform(0f, 0f, 0.5f + (0.5f * icon), box.CenterX, box.CenterY);
                w.Icon(p, box);
                p.PopTransform();
            }

            if (textAlpha > 0f)
            {
                float scale = Fit(p, w.Lines, ExplainerLook.BandTextUnits, textRight - textLeft);
                float line = p.U(ExplainerLook.CaptionType.Size) * scale * ExplainerLook.LineShare;
                p.PushAlpha(textAlpha);
                Lines(p, w.Lines, (textLeft + textRight) / 2f, cy - (line * w.Lines.Count / 2f), line, scale, BandLook);
                p.PopAlpha();
            }

            p.PopAlpha();
        }

        /// <summary>"Tap to continue": it fades in, then breathes.</summary>
        private static void TapLine(IPainter p, Explainer ex, float lt)
        {
            p.Mark("ui.explainer.tap");
            float u = p.U(1f);
            float y = float.IsNaN(ex.TapY) ? p.Height - p.Insets.Bottom - (ExplainerLook.TapFromBottomUnits * u) : ex.TapY;
            (float s, float a) = ExplainerLook.Tap(lt);
            var lines = new[] { ExplainerLook.Parse(PlaytestText.T("explainer.tap")) };
            float scale = Fit(p, lines, ExplainerLook.TapUnits, p.Width - (60f * u));
            float line = p.U(ExplainerLook.CaptionType.Size) * scale * ExplainerLook.LineShare;
            p.PushAlpha(a);
            p.PushTransform(0f, 0f, s, p.Width / 2f, y);
            Lines(p, lines, p.Width / 2f, y - (line / 2f), line, scale, TapLook);
            p.PopTransform();
            p.PopAlpha();
        }
    }
}
