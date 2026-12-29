using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>One step of a page's "How to play?": a picture and the caption under it.</summary>
    public sealed class ExplainStep
    {
        public ExplainStep(Action<IPainter, Box> picture, string caption, bool wide)
        {
            Picture = picture;
            Lines = ExplainerLook.Lines(caption);
            Wide = wide;
        }

        public Action<IPainter, Box> Picture { get; }

        public string[] Lines { get; }

        /// <summary>The last step's picture is wide: the prize.</summary>
        public bool Wide { get; }
    }

    /// <summary>
    /// A page's explainer, "How to play?" (the owner's word and screenshot of 2026-12-28): its steps in order and a note. It knows nothing of the
    /// page it is opened from: nothing there can move it. The pages' own are in <see cref="HowToPlay"/>.
    /// </summary>
    public sealed class Explainer
    {
        private ExplainerShape[]? _shapes;

        public List<ExplainStep> Steps { get; } = new List<ExplainStep>();

        /// <summary>What the game has to add after the steps, or null.</summary>
        public string[]? Note { get; private set; }

        public Explainer Step(Action<IPainter, Box> picture, string caption)
        {
            Steps.Add(new ExplainStep(picture, caption, false));
            return this;
        }

        /// <summary>The last step: what all of it is for, its picture wide.</summary>
        public Explainer Prize(Action<IPainter, Box> picture, string caption)
        {
            Steps.Add(new ExplainStep(picture, caption, true));
            return this;
        }

        public Explainer WithNote(string note)
        {
            Note = ExplainerLook.Lines(note);
            return this;
        }

        public ExplainerPage Layout(IPainter p)
        {
            _shapes ??= Steps.ConvertAll(s => new ExplainerShape(s.Lines.Length, s.Wide)).ToArray();
            return ExplainerLook.Layout(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f), _shapes, Note?.Length ?? 0);
        }
    }

    /// <summary>
    /// Draws an open explainer (<see cref="Explainer"/>, <see cref="ExplainerLook"/>) over its page: one dark veil, the title, the steps popping in one
    /// after another with the arrows between them, the note, and "Tap to continue" breathing. It takes every tap (<paramref name="tap"/>).
    /// </summary>
    public static class Explainers
    {
        private static readonly float[] Buffer = ExplainerArrow.NewBuffer();

        public static void Draw(IPainter p, Explainer ex, ExplainerClock clock, float now, Action tap)
        {
            p.Mark("ui.explainer");
            var screen = new Box(0f, 0f, p.Width, p.Height);
            p.Hit(screen, tap);
            float t = now - clock.OpenedAt;
            p.FillRect(screen, C.ExplainerVeil.WithAlpha(ExplainerLook.Veil(t)));
            ExplainerPage page = ex.Layout(p);
            Warm(p, ex, page, t);

            // Whatever is not there yet comes in when it is: the page is never held for it.
            if (p is ITransientPictures transient)
            {
                transient.Transient(() => Steps(p, ex, page, clock, now, t));
            }
            else
            {
                Steps(p, ex, page, clock, now, t);
            }
        }

        /// <summary>Every line block of it as it stands once all is shown, and how much it was shrunk to fit (1: not), for the checks: the title, the captions, the note, "Tap to continue".</summary>
        public static IEnumerable<(string What, Box Box, float Shrunk)> Blocks(IPainter p, Explainer ex)
        {
            ExplainerPage page = ex.Layout(p);
            float v = page.V;
            yield return Block(p, s_title, page.X, page.TitleY - (0.5f * Line(ExplainerLook.TitleUnits, v)), ExplainerLook.TitleUnits * v, p.Width * 0.94f);
            for (int i = 0; i < ex.Steps.Count; i++)
            {
                yield return Block(p, ex.Steps[i].Lines, page.Pictures[i].CenterX, page.Captions[i], ExplainerLook.CaptionUnits * v, Room(p, ex.Steps[i], page.Pictures[i], v));
            }

            if (ex.Note != null)
            {
                yield return Block(p, ex.Note, page.X, page.NoteTop, ExplainerLook.NoteUnits * v, p.Width - (40f * v));
            }

            yield return Block(p, s_tap, page.X, page.TapY - (0.5f * Line(ExplainerLook.TapUnits, v)), ExplainerLook.TapUnits * v, p.Width * 0.9f);
        }

        private static (string What, Box Box, float Shrunk) Block(IPainter p, string[] lines, float x, float top, float size, float room)
        {
            float widest = Widest(p, lines, size / p.U(ExplainerLook.CaptionType.Size)), shrunk = Math.Min(1f, room / widest);
            float half = 0.5f * widest * shrunk;
            return (string.Join(" ", lines), new Box(x - half, top, x + half, top + (size * ExplainerLook.LineShare * lines.Length)), shrunk);
        }

        private static float Widest(IPainter p, string[] lines, float letters)
        {
            float widest = 1f;
            foreach (string text in lines)
            {
                widest = Math.Max(widest, p.MeasureText(text, ExplainerLook.CaptionType, letters));
            }

            return widest;
        }

        /// <summary>The room of a step's caption: its own, and no more than the screen has round the picture's middle.</summary>
        private static float Room(IPainter p, ExplainStep step, Box picture, float v) =>
            Math.Min((step.Wide ? ExplainerLook.WideRoom : ExplainerLook.Room) * v, 2f * (Math.Min(picture.CenterX, p.Width - picture.CenterX) - (14f * v)));

        private const float WarmSeconds = 1f;

        /// <summary>The pictures of all the steps asked for as it opens, a moment before the first comes.</summary>
        private static void Warm(IPainter p, Explainer ex, ExplainerPage page, float t)
        {
            if (t < WarmSeconds && p is IPictureWarmer warmer && warmer.WarmsPictures)
            {
                warmer.Warm(() =>
                {
                    for (int i = 0; i < ex.Steps.Count; i++)
                    {
                        ex.Steps[i].Picture(p, page.Pictures[i]);
                    }
                });
            }
        }

        private static void Steps(IPainter p, Explainer ex, ExplainerPage page, ExplainerClock clock, float now, float t)
        {
            float v = page.V;
            Words(p, s_title, page.X, page.TitleY - (0.5f * Line(ExplainerLook.TitleUnits, v)), ExplainerLook.TitleUnits * v, p.Width * 0.94f, ExplainerLook.Title(t));
            for (int i = 0; i < ex.Steps.Count; i++)
            {
                float since = clock.Since(i, now);
                float grow = i == 0 ? 0f : ExplainerLook.ArrowGrow(since);
                if (grow > 0f)
                {
                    Arrow(p, page.Arrows[i - 1], ExplainerLook.ArrowUnits * v, grow);
                }

                float scale = ExplainerLook.Picture(since);
                if (scale <= 0f)
                {
                    continue;
                }

                ExplainStep step = ex.Steps[i];
                Box picture = page.Pictures[i];
                p.PushTransform(0f, ExplainerLook.Bob(since, t, i) * v, scale, picture.CenterX, picture.CenterY);
                p.Mark("ui.explainer.picture");
                step.Picture(p, picture);
                p.PopTransform();

                Words(p, step.Lines, picture.CenterX, page.Captions[i], ExplainerLook.CaptionUnits * v, Room(p, step, picture, v), ExplainerLook.Caption(since));
            }

            if (ex.Note != null)
            {
                Words(p, ex.Note, page.X, page.NoteTop, ExplainerLook.NoteUnits * v, p.Width - (40f * v), ExplainerLook.Caption(clock.Since(clock.Note, now)));
            }

            p.Mark("ui.explainer.tap");
            Words(p, s_tap, page.X, page.TapY - (0.5f * Line(ExplainerLook.TapUnits, v)), ExplainerLook.TapUnits * v, p.Width * 0.9f, ExplainerLook.Tap(clock.Since(clock.TapLine, now)));
        }

        private static readonly string[] s_title = { PlaytestText.T("explainer.title") }, s_tap = { PlaytestText.T("explainer.tap") };

        private static float Line(float letters, float v) => letters * v * ExplainerLook.LineShare;

        /// <summary>Lines of letters <paramref name="size"/> pixels big from <paramref name="top"/> down, shrunk together so that the widest fits <paramref name="room"/>, all at <paramref name="scale"/> about their middle.</summary>
        private static void Words(IPainter p, string[] lines, float x, float top, float size, float room, float scale)
        {
            if (scale <= 0f)
            {
                return;
            }

            p.Mark("ui.explainer.caption");
            p.Mark("font.shop");
            float letters = size / p.U(ExplainerLook.CaptionType.Size), line = size * ExplainerLook.LineShare;
            letters *= Math.Min(1f, room / Widest(p, lines, letters));
            p.PushTransform(0f, 0f, scale, x, top + (0.5f * line * lines.Length));
            for (int i = 0; i < lines.Length; i++)
            {
                p.Text(lines[i], x, top + (line * (i + 0.5f)), ExplainerLook.CaptionType, ExplainerLook.Letters.FillTop, 0f, letters, ExplainerLook.Letters);
            }

            p.PopTransform();
        }

        /// <summary>
        /// The thick 3D arrow: a soft dark shadow, a dark edge, an orange side under the face (the face
        /// lifted off it, so the side shows along the lower edges), a light rim and the yellow face, lighter on its upper part.
        /// </summary>
        private static void Arrow(IPainter p, ExplainerCurve curve, float w, float grow)
        {
            p.Mark("ui.explainer.arrow");
            int n = ExplainerArrow.Outline(curve, w, grow, Buffer, out _, out _, out float top, out float bottom);
            if (n < 3)
            {
                return;
            }

            float depth = 0.17f * w, slant = 0.22f, lift = 0.055f * w;
            float bx = -slant * lift, by = -lift;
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
            const int Shades = 4;
            float span = bottom - top;
            for (int s = 0; s < Shades; s++)
            {
                float edge = top + (span * 0.55f * (Shades - s) / Shades);
                p.PushClip(new Box(-1e5f, top - span, 1e5f, edge));
                p.FillPolygon(Buffer, 0, n, C.ExplainerArrow.Mix(C.ExplainerArrowLight, (s + 1f) / Shades));
                p.PopClip();
            }

            p.PopTransform();
        }
    }
}
