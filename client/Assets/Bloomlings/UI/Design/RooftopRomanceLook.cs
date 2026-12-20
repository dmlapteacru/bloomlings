using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// One layer of the owner's Rooftop Romance scene (his scene.json, <see cref="RooftopScene.Layers"/>): its id, its picture, the
    /// step it comes with and the step it goes at (none stays), its box in scene pixels from the scene's top left (the box counts
    /// the sprite's transparent margin and is drawn stretched, never fitted), whether the picture is mirrored about the box's
    /// middle, its contact shadow's radius (scene pixels, 0 none) and the shadow's baked picture with its padding round the box
    /// (shares of the box's width and height).
    /// </summary>
    public sealed record RooftopLayer(string Id, string Picture, int Step, int? Until, float X, float Y, float W, float H, bool Flip,
        int Shadow, string? ShadowPicture, float ShadowPadX, float ShadowPadY)
    {
        /// <summary>
        /// Whether the layer shows at <paramref name="progress"/>: the owner's rule, "show it when step &lt;= progress and (until is
        /// null or progress &lt; until)".
        /// </summary>
        public bool Visible(int progress) => Shows(RooftopPlan.FirstPieces(progress));

        /// <summary>
        /// Whether the layer shows with the pieces <paramref name="built"/> (a set of bits, <see cref="RooftopPlan.Bit"/>) since the
        /// player chooses the order: its piece built (the empty terrace always) and the piece it goes at (the linen over the table) not.
        /// </summary>
        public bool Shows(int built) => (Step == 0 || (built & RooftopPlan.Bit(Step)) != 0) && (Until is not int until || (built & RooftopPlan.Bit(until)) == 0);

        /// <summary>Whether it covers the whole scene (the day or the night).</summary>
        public bool Background => X <= 0f && Y <= 0f && W >= RooftopScene.Width && H >= RooftopScene.Height;
    }

    /// <summary>The scene's rules beside its generated data (<c>RooftopScene.cs</c>).</summary>
    public static partial class RooftopScene
    {
        /// <summary>The step whose night fades in over the day under every object (the owner's 17, "Evening lights").</summary>
        public const int NightStep = 17;

        /// <summary>The step whose linen lays over the table, the table hidden once it has (the owner's 10, "Tablecloth").</summary>
        public const int LinenStep = 10;

        /// <summary>The layers that come with step <paramref name="step"/> (one action shows them all).</summary>
        public static IEnumerable<RooftopLayer> Of(int step)
        {
            foreach (RooftopLayer l in Layers)
            {
                if (l.Step == step)
                {
                    yield return l;
                }
            }
        }

        /// <summary>The layers that go at step <paramref name="step"/> (the table under the linen).</summary>
        public static IEnumerable<RooftopLayer> Leaving(int step)
        {
            foreach (RooftopLayer l in Layers)
            {
                if (l.Until == step)
                {
                    yield return l;
                }
            }
        }
    }

    /// <summary>
    /// Rooftop Romance's page regions (<see cref="RooftopRomanceLook.Page"/>): the scene (its box on the page and its scale), the
    /// header (info, close, the logo), the chests' bar with the hearts' plaque at its right and the time left under them, the
    /// caption over the page's foot and the prototype's start over at it.
    /// </summary>
    public sealed record RooftopRegions(Box Screen, Box Safe, Box Scene, float Scale, float Unit, Box Info, Box Close, Box Logo, Box Bar,
        Box Hearts, Box Timer, Box Caption, Box Again);

    /// <summary>
    /// A chest's tooltip (<see cref="RooftopRomanceLook.Tip"/>): the bubble, where its tail meets the chest and how tall the tail is,
    /// the title's lines, each prize's icon and its count's line over the icon's foot, and the "+" between two prizes.
    /// </summary>
    public sealed record RooftopTipRegions(Box Bubble, float TailX, float Tail, Box Title, Box[] Icons, Box[] Counts, Box[] Pluses);

    /// <summary>
    /// Rooftop Romance's page (the owner's Rooftop_Romance_Full.zip of 2026-12-18 and his README; the plan's Bloom Makeover,
    /// catalogue game 23), engine-free: the scene of 862 × 1825 scaled as a whole (never a layer alone) across the screen's full
    /// width on a narrow screen, the free height going to the header (the scene stands on the screen's bottom), whole on a wider
    /// one; each layer's box on the page and its contact shadow's; the header, the chests' bar and the hearts' plaque over the
    /// scene's sky; the pointing hand in its circle where the next piece goes, its price beside it (the owner's example of
    /// 2026-12-18: "where I can build something, a hand pointing its finger in a circle"; no green button); and the moments of
    /// its motion: an object appearing in 0.48 s (scale 0.80 → 1.04 → 1.00 about its foot, (0.5, 0.96)
    /// of its box, coming down 16 scene pixels, ease-out), the linen fading in over the table, which goes once it has, and the
    /// night fading in over the day in 0.95 s, all of a step's layers at once; the purchase waits until they have.
    /// </summary>
    public static class RooftopRomanceLook
    {
        /// <summary>
        /// The header's and rows' sizes in reference units (a 1080 px page; the other mini-games'): the side margin and the gap
        /// over the buttons, the round buttons, the logo's height and aspect, the bar's side margin and height, the hearts'
        /// plaque at the bar's right (the owner's example: a small cream plaque with the icon and the count) and its gap, the
        /// timer's pill, the caption's line, the start over's button, and the gaps.
        /// </summary>
        public const float HeaderSide = 24f, HeaderTop = 12f, ButtonSize = 112f, LogoHeight = 190f, LogoAspect = 2.3f, BarSide = 16f,
            BarHeight = 176f, HeartsWidth = 156f, HeartsHeight = 80f, HeartsGap = 50f, TimerWidth = 210f, TimerHeight = 60f,
            CaptionHeight = 76f, AgainWidth = 460f, AgainHeight = 120f, Gap = 14f, BottomGap = 40f, BarGap = 6f;

        /// <summary>
        /// The page's regions on <paramref name="screen"/> with its safe area <paramref name="safe"/> (<paramref name="u"/> px a
        /// reference unit). The scene: the owner's "scale the container as a whole; on a narrow screen keep the full width and give
        /// the free height to the interface", so as wide as the screen and standing on its bottom while that fits, else as tall as
        /// the screen in its middle.
        /// </summary>
        public static RooftopRegions Page(Box screen, Box safe, float u)
        {
            float scale = Math.Min(screen.Width / RooftopScene.Width, screen.Height / RooftopScene.Height);
            float sw = RooftopScene.Width * scale, sh = RooftopScene.Height * scale;
            var scene = new Box(screen.CenterX - (sw / 2f), screen.Bottom - sh, screen.CenterX + (sw / 2f), screen.Bottom);

            float top = safe.Top + (HeaderTop * u), side = HeaderSide * u, button = ButtonSize * u;
            var info = new Box(safe.Left + side, top, safe.Left + side + button, top + button);
            var close = new Box(safe.Right - side - button, top, safe.Right - side, top + button);
            float room = close.Left - info.Right - (24f * u);
            float logoH = Math.Min(LogoHeight * u, room / LogoAspect), logoW = logoH * LogoAspect;
            float logoTop = safe.Top + (Math.Max(0f, HeaderTop - 8f) * u);
            var logo = new Box(safe.CenterX - (logoW / 2f), logoTop, safe.CenterX + (logoW / 2f), logoTop + logoH);
            // No plaque over the bar (the owner's word of 2026-12-18, "without the stage plaque"): the bar right under the logo.
            float barTop = logo.Bottom + (BarGap * u);
            float heartsRight = safe.Right - (BarSide * u), heartsLeft = heartsRight - (HeartsWidth * u);
            var bar = new Box(safe.Left + (BarSide * u), barTop, heartsLeft - (HeartsGap * u), barTop + (BarHeight * u));
            Box hearts = Box.FromCenter((heartsLeft + heartsRight) / 2f, bar.CenterY, HeartsWidth * u, HeartsHeight * u);
            float timerTop = bar.Bottom + (4f * u);
            Box timer = Box.FromCenter(bar.CenterX, timerTop + (TimerHeight * u / 2f), TimerWidth * u, TimerHeight * u);

            float againBottom = safe.Bottom - (BottomGap * u);
            Box again = Box.FromCenter(safe.CenterX, againBottom - (AgainHeight * u / 2f), AgainWidth * u, AgainHeight * u);
            var caption = new Box(safe.Left + (BarSide * u), again.Top - ((Gap + CaptionHeight) * u), safe.Right - (BarSide * u), again.Top - (Gap * u));
            return new RooftopRegions(screen, safe, scene, scale, u, info, close, logo, bar, hearts, timer, caption, again);
        }

        /// <summary>A scene point (scene pixels) on the page.</summary>
        public static (float X, float Y) At(RooftopRegions r, float x, float y) => (r.Scene.Left + (x * r.Scale), r.Scene.Top + (y * r.Scale));

        /// <summary>A layer's box on the page.</summary>
        public static Box Layer(RooftopRegions r, RooftopLayer l)
        {
            (float x, float y) = At(r, l.X, l.Y);
            return new Box(x, y, x + (l.W * r.Scale), y + (l.H * r.Scale));
        }

        /// <summary>A layer's contact shadow on the page: its picture's box round the layer's, moved down by the radius (the owner's "offset down by r").</summary>
        public static Box Shadow(RooftopRegions r, RooftopLayer l)
        {
            Box b = Layer(r, l);
            float px = b.Width * l.ShadowPadX, py = b.Height * l.ShadowPadY, down = l.Shadow * r.Scale;
            return new Box(b.Left - px, b.Top - py + down, b.Right + px, b.Bottom + py + down);
        }

        /// <summary>The point an appearing object grows from: (0.5, 0.96) of its box, its foot (the owner's).</summary>
        public static (float X, float Y) Pivot(Box layer) => (layer.CenterX, layer.Top + (layer.Height * 0.96f));

        // ---- The motion --------------------------------------------------------------------------------------------------------

        /// <summary>An object's appearance, the night's fade, and how far it comes down (scene pixels), the owner's.</summary>
        public const float AppearSeconds = 0.48f, NightSeconds = 0.95f, Drop = 16f;

        /// <summary>The owner's ease-out (CSS's: cubic-bezier(0, 0, 0.58, 1)).</summary>
        public static float EaseOut(float x) => MiniGameDoors.Bezier(x, 0f, 0f, 0.58f, 1f);

        /// <summary>
        /// An object <paramref name="since"/> its step was bought: its alpha, its scale about <see cref="Pivot"/> and how far above
        /// its place it still is (scene pixels). The owner's three keys over the eased time, 0 → ½ → 1: alpha 0 → 1 → 1, scale
        /// 0.80 → 1.04 → 1.00, 16 px up → 0 → 0; settled after <see cref="AppearSeconds"/>.
        /// </summary>
        public static (float Alpha, float Scale, float Up) Appear(float since)
        {
            if (since >= AppearSeconds)
            {
                return (1f, 1f, 0f);
            }

            float e = EaseOut(Math.Max(0f, since) / AppearSeconds);
            if (e < 0.5f)
            {
                float k = e / 0.5f;
                return (k, 0.8f + (0.24f * k), Drop * (1f - k));
            }

            return (1f, 1.04f - (0.04f * ((e - 0.5f) / 0.5f)), 0f);
        }

        /// <summary>A fade <paramref name="since"/> it began over <paramref name="seconds"/>, eased out (the linen over the table, the night over the day).</summary>
        public static float Fade(float since, float seconds) => since >= seconds ? 1f : EaseOut(Math.Max(0f, since) / seconds);

        /// <summary>How long step <paramref name="step"/>'s appearance takes: the night's 0.95 s, else 0.48 s.</summary>
        public static float Seconds(int step) => step == RooftopScene.NightStep ? NightSeconds : AppearSeconds;

        /// <summary>Whether the purchase waits <paramref name="since"/> step <paramref name="step"/> was bought (the owner's "block re-spending until it is done").</summary>
        public static bool Busy(int step, float since) => since >= 0f && since < Seconds(step);

        /// <summary>
        /// Whether a layer shows at <paramref name="progress"/>, <paramref name="since"/> that step was bought: the owner's rule, and
        /// the table kept under the linen while the linen appears (his "keep the table while the linen appears over it, then hide it").
        /// </summary>
        public static bool Shown(RooftopLayer l, int progress, float since) =>
            Shown(l, RooftopPlan.FirstPieces(progress), progress, since);

        /// <summary>
        /// Whether a layer shows with the pieces <paramref name="built"/>, piece <paramref name="bought"/> bought <paramref name="since"/>
        /// seconds ago: its own rule, and the table kept under the linen while the linen appears.
        /// </summary>
        public static bool Shown(RooftopLayer l, int built, int bought, float since) =>
            l.Shows(built) || (l.Until == bought && (l.Step == 0 || (built & RooftopPlan.Bit(l.Step)) != 0) && since >= 0f && since < Seconds(bought));

        // ---- The next step's sketch and the chapter's end ----------------------------------------------------------------------

        /// <summary>The next step's sketch: its objects faint in their places, breathing between these alphas in this period (seconds).</summary>
        public const float SketchLow = 0.16f, SketchHigh = 0.36f, SketchPeriod = 1.6f;

        /// <summary>The sketch's alpha at <paramref name="now"/>.</summary>
        public static float Sketch(float now) => SketchLow + ((SketchHigh - SketchLow) * 0.5f * (1f - (float)Math.Cos(2d * Math.PI * now / SketchPeriod)));

        /// <summary>A chapter's end: how long its caption shows after the step's appearance, and a shake on too few hearts.</summary>
        public const float ChapterSeconds = 2.4f, ShakeSeconds = 0.4f;

        /// <summary>The hearts' plaque's parts: the heart over its left end, the count, and the "+" at its right end while short (the prototype's test).</summary>
        public static (Box Icon, Box Count, Box Plus) Hearts(Box plaque)
        {
            float h = plaque.Height;
            Box icon = Box.FromCenter(plaque.Left + (h * 0.16f), plaque.CenterY, h * 1.16f, h * 1.06f);
            var count = new Box(icon.Right + (h * 0.04f), plaque.Top, plaque.Right - (h * 0.22f), plaque.Bottom);
            Box plus = Box.FromCenter(plaque.Right - (h * 0.06f), plaque.Bottom - (h * 0.1f), h * 0.56f, h * 0.56f);
            return (icon, count, plus);
        }

        // ---- The chests on the bar and their tooltips ---------------------------------------------------------------------------

        /// <summary>
        /// Chapter <paramref name="chapter"/>'s chest's prizes (stand-ins until the owner sets them, as Heart Week's chests: coins
        /// growing along the chapters and a booster's charge or two, the grand chest the most), shown in its tooltip, not credited.
        /// </summary>
        public static IReadOnlyList<HeartWeekPrize> Prizes(int chapter) => chapter >= RooftopPlan.Chapters.Count - 1
            ? RooftopFinaleLook.Rewards(RooftopPlan.Grand)
            : HeartWeekLook.Prizes(chapter, RooftopPlan.Chapters.Count);

        /// <summary>The chapters' chests in view at a time between the bar's start and the grand chest (the owner's word of 2026-12-18: one).</summary>
        public const int ChestsInView = 1;

        /// <summary>
        /// The bar's track: a chest a chapter, the grand chest fixed at the end, <see cref="ChestsInView"/> of the others in view,
        /// an opened one sliding out left past the bar's start and the next coming in from under the grand chest (it does not keep
        /// its place: with one in view the next would hide).
        /// </summary>
        public static CheckpointTrack Track() => new CheckpointTrack(RooftopPlan.Chapters.Count, ChestsInView, keepReached: false);

        /// <summary>
        /// The chests on the bar as <see cref="ProgressBarLook.Parts"/> laid it out (<paramref name="parts"/>) with the window at
        /// <paramref name="offset"/>: each chapter's chest that shows (its index and box) and the grand chest at the end.
        /// </summary>
        public static List<(int Chapter, Box Box)> Chests(ProgressBarParts parts, CheckpointTrack track, float offset)
        {
            var chests = new List<(int, Box)>();
            for (int k = 0; k < track.Steps; k++)
            {
                if (track.Opacity(k, offset) > 0.5f)
                {
                    chests.Add((k, Box.FromCenter(parts.X(track.At(k, offset)), parts.Bar.CenterY, parts.Checkpoint, parts.Checkpoint)));
                }
            }

            chests.Add((track.Final, parts.Final));
            return chests;
        }

        /// <summary>
        /// The tooltip's sizes in reference units (the owner's example: a cream bubble in a blue line under the chest, its tail on
        /// the chest, "3 more tasks to earn:" over the prizes in a row joined by "+"): the side margin, the padding, the title's
        /// line, the biggest prize icon, the "+" and the gap beside it, the tail, the corner and the line.
        /// </summary>
        public const float TipMargin = 24f, TipPad = 30f, TipLine = 58f, TipIcon = 150f, TipPlus = 44f, TipGap = 10f, TipTail = 30f,
            TipRadius = 34f, TipStroke = 6f;

        /// <summary>
        /// Chapter's chest <paramref name="chest"/> (its box on the bar)'s tooltip holding <paramref name="prizes"/> prizes under a
        /// title of <paramref name="lines"/> lines: under the chest with its tail up to it, as wide as the prizes' row and the
        /// title need, the icons smaller when the row would be wider than the page, kept inside the safe area.
        /// </summary>
        public static RooftopTipRegions Tip(RooftopRegions r, Box chest, int prizes, int lines, float titleWidth)
        {
            float u = r.Unit, pad = TipPad * u, plus = TipPlus * u, gap = TipGap * u, tail = TipTail * u;
            float room = r.Safe.Width - (2f * TipMargin * u) - (2f * pad);
            int n = Math.Max(1, prizes);
            float icon = Math.Min(TipIcon * u, (room - ((n - 1) * (plus + (2f * gap)))) / n);
            float row = (n * icon) + ((n - 1) * (plus + (2f * gap)));
            float titleH = lines * TipLine * u;
            float width = Math.Min(room, Math.Max(row, titleWidth)) + (2f * pad);
            float height = (2f * pad) + titleH + (12f * u) + icon;
            float left = Math.Max(r.Safe.Left + (TipMargin * u), Math.Min(r.Safe.Right - (TipMargin * u) - width, chest.CenterX - (width / 2f)));
            float top = chest.Bottom + tail - (4f * u);
            var bubble = new Box(left, top, left + width, top + height);
            float tailX = Math.Max(bubble.Left + pad + tail, Math.Min(bubble.Right - pad - tail, chest.CenterX));
            var title = new Box(bubble.Left + pad, bubble.Top + pad, bubble.Right - pad, bubble.Top + pad + titleH);
            var icons = new Box[n];
            var counts = new Box[n];
            var pluses = new Box[Math.Max(0, n - 1)];
            float x = bubble.CenterX - (row / 2f), y = title.Bottom + (12f * u);
            for (int i = 0; i < n; i++)
            {
                icons[i] = new Box(x, y, x + icon, y + icon);
                counts[i] = new Box(x - (gap * 2f), y + (icon * 0.62f), x + icon + (gap * 2f), y + (icon * 1.02f));
                x += icon;
                if (i < n - 1)
                {
                    pluses[i] = Box.FromCenter(x + gap + (plus / 2f), y + (icon / 2f), plus, plus);
                    x += plus + (2f * gap);
                }
            }

            return new RooftopTipRegions(bubble, tailX, tail, title, icons, counts, pluses);
        }

        // ---- The grand chest's avatars in its tooltip -------------------------------------------------------------------------

        /// <summary>The two avatars in the grand chest's tooltip, one over the other's corner ("1 of 2"): their boxes in the prize's <paramref name="cell"/>.</summary>
        public static (Box Back, Box Front) AvatarPair(Box cell)
        {
            float s = cell.Width * 0.7f;
            return (new Box(cell.Left, cell.Top, cell.Left + s, cell.Top + s), new Box(cell.Right - s, cell.Bottom - s, cell.Right, cell.Bottom));
        }

        // ---- The pointing hand where the next piece goes ------------------------------------------------------------------------

        /// <summary>
        /// The marker's sizes in reference units (the owner's example: a white circle in a blue ring with a pointing hand, and a
        /// dark pill beside it with the price): the circle's diameter, the pill's height and how far it runs past the circle.
        /// </summary>
        public const float MarkerSize = 146f, PillHeight = 84f, PillRun = 150f;

        /// <summary>Where the night's marker stands (the night has no object of its own): over the town, left of the timer (scene pixels).</summary>
        public static readonly (float X, float Y) NightAnchor = (250f, 470f);

        /// <summary>
        /// Where step <paramref name="step"/>'s marker stands in the scene (scene pixels): the middle of its objects, or for a group
        /// spread wide (the lanterns along the balustrade, the petals over the floor) the middle of the one nearest that middle;
        /// the night's over the town.
        /// </summary>
        public static (float X, float Y) Anchor(int step)
        {
            var layers = new List<RooftopLayer>();
            foreach (RooftopLayer l in RooftopScene.Of(step))
            {
                if (!l.Background)
                {
                    layers.Add(l);
                }
            }

            if (layers.Count == 0)
            {
                return NightAnchor;
            }

            float left = float.MaxValue, topY = float.MaxValue, right = float.MinValue, bottom = float.MinValue;
            foreach (RooftopLayer l in layers)
            {
                left = Math.Min(left, l.X);
                topY = Math.Min(topY, l.Y);
                right = Math.Max(right, l.X + l.W);
                bottom = Math.Max(bottom, l.Y + l.H);
            }

            float cx = (left + right) / 2f, cy = (topY + bottom) / 2f;
            if (right - left <= SpreadWide)
            {
                return (cx, cy);
            }

            RooftopLayer best = layers[0];
            float bestD = float.MaxValue;
            foreach (RooftopLayer l in layers)
            {
                float dx = l.X + (l.W / 2f) - cx, dy = l.Y + (l.H / 2f) - cy, d = (dx * dx) + (dy * dy);
                if (d < bestD)
                {
                    bestD = d;
                    best = l;
                }
            }

            return (best.X + (best.W / 2f), best.Y + (best.H / 2f));
        }

        /// <summary>A step's objects spread wider than this (scene pixels) count as a spread group (<see cref="Anchor"/>).</summary>
        public const float SpreadWide = 420f;

        /// <summary>
        /// Step <paramref name="step"/>'s marker on the page: the circle on its anchor (kept in the safe area, under the bar's row),
        /// the price's pill beside it at its right, or at its left near the right edge (<paramref name="PillLeft"/>), and the whole
        /// touch box.
        /// </summary>
        public static (Box Circle, Box Pill, bool PillLeft, Box Touch) Marker(RooftopRegions r, int step)
        {
            (float ax, float ay) = Anchor(step);
            (float x, float y) = At(r, ax, ay);
            return Place(r, x, y);
        }

        /// <summary>
        /// One marker on the page: its circle centred at (<paramref name="x"/>, <paramref name="y"/>) (page pixels) kept in the safe
        /// area, under the bar's row and over the caption, its price's pill at its right, or at its left near the right edge.
        /// </summary>
        private static (Box Circle, Box Pill, bool PillLeft, Box Touch) Place(RooftopRegions r, float x, float y)
        {
            float u = r.Unit, d = MarkerSize * u, ph = PillHeight * u, run = PillRun * u;
            float margin = 16f * u, floor = Math.Max(r.Timer.Bottom, r.Hearts.Bottom) + (24f * u) + (d / 2f);
            float roof = r.Caption.Top - (d / 2f);
            y = Math.Max(floor, Math.Min(roof, y));
            bool left = x + (d / 2f) + run > r.Safe.Right - margin;
            x = left
                ? Math.Max(r.Safe.Left + margin + (d / 2f) + run, Math.Min(r.Safe.Right - margin - (d / 2f), x))
                : Math.Max(r.Safe.Left + margin + (d / 2f), x);
            Box circle = Box.FromCenter(x, y, d, d);
            Box pill = left
                ? new Box(circle.Left - run, y - (ph / 2f), circle.CenterX, y + (ph / 2f))
                : new Box(circle.CenterX, y - (ph / 2f), circle.Right + run, y + (ph / 2f));
            var touch = new Box(Math.Min(circle.Left, pill.Left), circle.Top, Math.Max(circle.Right, pill.Right), circle.Bottom);
            return (circle, pill, left, touch);
        }

        /// <summary>The gap kept between two markers (reference units).</summary>
        public const float MarkerGap = 14f;

        /// <summary>
        /// The markers of the pieces that can be built now, one each (the owner's word of 2026-12-19: "several hands at once, the
        /// player chooses what to build"): each on its piece's anchor, and where two would touch the later one moved to the nearest
        /// free place round its anchor (half a marker at a time, down, up, then sideways), in <paramref name="steps"/>' order.
        /// </summary>
        public static List<(int Step, Box Circle, Box Pill, bool PillLeft, Box Touch)> Markers(RooftopRegions r, IReadOnlyList<int> steps)
        {
            var placed = new List<(int Step, Box Circle, Box Pill, bool PillLeft, Box Touch)>();
            float u = r.Unit, step = MarkerSize * u * 0.5f, gap = MarkerGap * u;
            bool Clear(Box touch)
            {
                foreach (var other in placed)
                {
                    Box o = other.Touch.Inset(-gap);
                    if (touch.Left < o.Right && o.Left < touch.Right && touch.Top < o.Bottom && o.Top < touch.Bottom)
                    {
                        return false;
                    }
                }

                return true;
            }

            foreach (int piece in steps)
            {
                (float ax, float ay) = Anchor(piece);
                (float x, float y) = At(r, ax, ay);
                var best = Place(r, x, y);
                if (!Clear(best.Touch))
                {
                    bool found = false;
                    for (int k = 1; k <= 6 && !found; k++)
                    {
                        float o = k * step;
                        foreach ((float dx, float dy) in new[] { (0f, o), (0f, -o), (o, 0f), (-o, 0f), (o, o), (-o, o), (o, -o), (-o, -o) })
                        {
                            var candidate = Place(r, x + dx, y + dy);
                            if (Clear(candidate.Touch))
                            {
                                best = candidate;
                                found = true;
                                break;
                            }
                        }
                    }

                    // Crowded round its anchor (against the bar's row on a wide screen): the free place nearest it anywhere on the page.
                    if (!found)
                    {
                        float bestD = float.MaxValue;
                        for (float gy = r.Safe.Top; gy <= r.Safe.Bottom; gy += step * 0.5f)
                        {
                            for (float gx = r.Safe.Left; gx <= r.Safe.Right; gx += step * 0.5f)
                            {
                                var candidate = Place(r, gx, gy);
                                float cx = candidate.Circle.CenterX - x, cy = candidate.Circle.CenterY - y, d2 = (cx * cx) + (cy * cy);
                                if (d2 < bestD && Clear(candidate.Touch))
                                {
                                    bestD = d2;
                                    best = candidate;
                                }
                            }
                        }
                    }
                }

                placed.Add((piece, best.Circle, best.Pill, best.PillLeft, best.Touch));
            }

            return placed;
        }

        /// <summary>The price's pill's parts: the heart and the count, in the part of the pill outside the circle.</summary>
        public static (Box Heart, Box Count) PillParts(Box circle, Box pill, bool left)
        {
            float h = pill.Height;
            Box free = left ? new Box(pill.Left, pill.Top, circle.Left, pill.Bottom) : new Box(circle.Right, pill.Top, pill.Right, pill.Bottom);
            float heart = h * 0.66f;
            Box heartBox = Box.FromCenter(free.Left + (h * 0.18f) + (heart / 2f), free.CenterY, heart, heart * 0.92f);
            var count = new Box(heartBox.Right + (h * 0.08f), free.Top, free.Right - (h * 0.2f), free.Bottom);
            return (heartBox, count);
        }

        /// <summary>The marker popping in <paramref name="since"/> it was due (scale; 0 before), and its calm breathing and the finger's tap at <paramref name="now"/>.</summary>
        public const float MarkerPopSeconds = 0.32f, TapPeriod = 1.2f;

        public static float MarkerPop(float since)
        {
            if (since < 0f)
            {
                return 0f;
            }

            if (since >= MarkerPopSeconds)
            {
                return 1f;
            }

            float t = since / MarkerPopSeconds;
            return (float)(1d + (0.18d * Math.Sin(Math.PI * t))) * EaseOut(t);
        }

        /// <summary>The marker's breathing scale at <paramref name="now"/>.</summary>
        public static float MarkerBreath(float now) => 1f + (0.04f * (float)Math.Sin(2d * Math.PI * now / TapPeriod));

        /// <summary>The finger's tap at <paramref name="now"/>: how far it moves in along its point (a share of the circle), a quick press once a period.</summary>
        public static float FingerTap(float now)
        {
            float t = (now % TapPeriod) / TapPeriod;
            return t < 0.2f ? 0.06f * (float)Math.Sin(Math.PI * t / 0.2f) : 0f;
        }
    }
}
