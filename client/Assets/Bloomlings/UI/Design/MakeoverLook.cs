using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// A makeover's page regions (<see cref="MakeoverLook.Page"/>): the scene (its box on the page and its scale), the
    /// header (info, close, the logo), the chests' bar with the currency's plaque at its right and the time left under them, the
    /// caption over the page's foot and the prototype's start over at it; the header's band (everything the page shows over the
    /// scene's top: the hands stay under it) and the footer's (an event that puts its buttons at the foot, Earth Day's since
    /// 2026-12-21: the hands and the caption stay over it; an empty box at the screen's bottom when there is none).
    /// </summary>
    public sealed record MakeoverRegions(Box Screen, Box Safe, Box Scene, float Scale, float Unit, Box Info, Box Close, Box Logo, Box Bar,
        Box Plaque, Box Timer, Box Caption, Box Again, Box Header, Box Footer);

    /// <summary>
    /// A chest's tooltip (<see cref="MakeoverLook.Tip"/>): the bubble, where its tail meets the chest and how tall the tail is,
    /// the title's lines, each prize's icon and its count's line over the icon's foot, and the "+" between two prizes.
    /// </summary>
    /// <summary>
    /// The sketch's card over the darkened page (<see cref="MakeoverLook.SketchCard"/>, the owner's example of 2026-12-21): the
    /// card's frame, its cream mat, the sketch in it, the red pin over its top edge (centre and radius), and the caption under it.
    /// </summary>
    public sealed record MakeoverSketchRegions(Box Card, Box Mat, Box Picture, float PinX, float PinY, float PinRadius, Box Caption);

    public sealed record MakeoverTipRegions(Box Bubble, float TailX, float Tail, Box Title, Box[] Icons, Box[] Counts, Box[] Pluses);

    /// <summary>
    /// A makeover's page (the plan's Bloom Makeover, catalogue game 23; Rooftop Romance's terrace first, <see cref="RooftopRomanceLook"/>),
    /// engine-free and for a scene of any size: the scene scaled as a whole (never a layer alone) across the screen's full width on
    /// a narrow screen, the free height going to the header (the scene stands on the screen's bottom), whole on a wider one; the
    /// header, the chests' bar and the currency's plaque over the scene's top; the pointing hands in their circles where pieces can
    /// be built, each with its price beside it (the owner's example of 2026-12-18: "where I can build something, a hand pointing its
    /// finger in a circle"; no green button) at anchors the event gives; the chests' tooltips; and the moments of its motion: an
    /// object appearing in 0.48 s (scale 0.80 → 1.04 → 1.00 about its foot, (0.5, 0.96) of its box, coming down 16 scene pixels,
    /// ease-out), fades, the sketch of what can be built breathing, the markers popping in and tapping.
    /// </summary>
    public static class MakeoverLook
    {
        /// <summary>
        /// The header's and rows' sizes in reference units (a 1080 px page; the other mini-games'): the side margin and the gap
        /// over the buttons, the round buttons, the logo's height and aspect, the bar's side margin and height, the currency's
        /// plaque at the bar's right (the owner's example: a small cream plaque with the icon and the count) and its gap, the
        /// timer's pill, the caption's line, the start over's button, and the gaps.
        /// </summary>
        public const float HeaderSide = 24f, HeaderTop = 12f, ButtonSize = 112f, LogoHeight = 190f, LogoAspect = 2.3f, BarSide = 16f,
            BarHeight = 176f, PlaqueWidth = 156f, PlaqueHeight = 80f, PlaqueGap = 50f, TimerWidth = 210f, TimerHeight = 60f,
            CaptionHeight = 76f, AgainWidth = 460f, AgainHeight = 120f, Gap = 14f, BottomGap = 40f, BarGap = 6f;

        /// <summary>
        /// The page's regions on <paramref name="screen"/> with its safe area <paramref name="safe"/> (<paramref name="u"/> px a
        /// reference unit) for a scene of <paramref name="sceneWidth"/> × <paramref name="sceneHeight"/> scene pixels. The scene: the
        /// owner's "scale the container as a whole; on a narrow screen keep the full width and give the free height to the
        /// interface", so as wide as the screen and standing on its bottom while that fits, else as tall as the screen in its middle.
        /// </summary>
        public static MakeoverRegions Page(Box screen, Box safe, float u, float sceneWidth, float sceneHeight)
        {
            float scale = Math.Min(screen.Width / sceneWidth, screen.Height / sceneHeight);
            float sw = sceneWidth * scale, sh = sceneHeight * scale;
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
            float plaqueRight = safe.Right - (BarSide * u), plaqueLeft = plaqueRight - (PlaqueWidth * u);
            var bar = new Box(safe.Left + (BarSide * u), barTop, plaqueLeft - (PlaqueGap * u), barTop + (BarHeight * u));
            Box plaque = Box.FromCenter((plaqueLeft + plaqueRight) / 2f, bar.CenterY, PlaqueWidth * u, PlaqueHeight * u);
            float timerTop = bar.Bottom + (4f * u);
            Box timer = Box.FromCenter(bar.CenterX, timerTop + (TimerHeight * u / 2f), TimerWidth * u, TimerHeight * u);

            float againBottom = safe.Bottom - (BottomGap * u);
            Box again = Box.FromCenter(safe.CenterX, againBottom - (AgainHeight * u / 2f), AgainWidth * u, AgainHeight * u);
            var caption = new Box(safe.Left + (BarSide * u), again.Top - ((Gap + CaptionHeight) * u), safe.Right - (BarSide * u), again.Top - (Gap * u));
            var header = new Box(screen.Left, screen.Top, screen.Right, Math.Max(timer.Bottom, plaque.Bottom));
            var footer = new Box(screen.Left, screen.Bottom, screen.Right, screen.Bottom);
            return new MakeoverRegions(screen, safe, scene, scale, u, info, close, logo, bar, plaque, timer, caption, again, header, footer);
        }

        // ---- The footer (the owner's word of 2026-12-21, Earth Day's first, then Rooftop Romance's) ---------------------------

        /// <summary>The footer's gap over its buttons and under them (reference units).</summary>
        public const float FooterOver = 20f, FooterUnder = 18f;

        /// <summary>
        /// The footer at the screen's foot (the owner's word of 2026-12-21: "move info, the magnifier and the close to the footer",
        /// "instead of the cross the red back; info and the magnifier to the right"): its band to the screen's bottom, the red back at
        /// its left, the time left in its middle, (i) at the right with the magnifier beside it (<see cref="Magnifier"/>).
        /// </summary>
        public static (Box Footer, Box Back, Box Timer, Box Info) Footer(Box screen, Box safe, float u)
        {
            float button = ButtonSize * u, buttonTop = safe.Bottom - ((FooterUnder * u) + button), edge = HeaderSide * u;
            var back = new Box(safe.Left + edge, buttonTop, safe.Left + edge + button, buttonTop + button);
            float infoLeft = safe.Right - edge - (2f * button) - edge;
            var info = new Box(infoLeft, buttonTop, infoLeft + button, buttonTop + button);
            Box timer = Box.FromCenter(safe.CenterX, info.CenterY, TimerWidth * u, TimerHeight * u);
            var footer = new Box(screen.Left, buttonTop - (FooterOver * u), screen.Right, screen.Bottom);
            return (footer, back, timer, info);
        }

        /// <summary>
        /// <paramref name="r"/> (<see cref="Page"/>) with its buttons and time in the footer (<see cref="Footer"/>): the header keeps the
        /// logo, the bar and the plaque over the scene's top, the caption and the start over stand over the footer.
        /// </summary>
        public static MakeoverRegions WithFooter(MakeoverRegions r)
        {
            float u = r.Unit;
            (Box footer, Box back, Box timer, Box info) = Footer(r.Screen, r.Safe, u);
            float gap = Gap * u;
            Box again = Box.FromCenter(r.Safe.CenterX, footer.Top - gap - (AgainHeight * u / 2f), AgainWidth * u, AgainHeight * u);
            var caption = new Box(r.Caption.Left, again.Top - gap - (CaptionHeight * u), r.Caption.Right, again.Top - gap);
            var header = new Box(r.Screen.Left, r.Screen.Top, r.Screen.Right, Math.Max(r.Bar.Bottom, r.Plaque.Bottom));
            return r with { Info = info, Close = back, Timer = timer, Caption = caption, Again = again, Header = header, Footer = footer };
        }

        /// <summary>The magnifier that opens the sketch: the info button's size, at its right.</summary>
        public static Box Magnifier(MakeoverRegions r) => r.Info.Offset(r.Info.Width + (HeaderSide * r.Unit), 0f);

        // ---- The sketch's card (the owner's example of 2026-12-21) ----------------------------------------------------------

        /// <summary>
        /// The sketch card's sizes in reference units: the card's share of the width, its frame and mat, their corners, the gaps
        /// over it and under the caption, the caption's lines and the pin's radius.
        /// </summary>
        public const float SketchCardShare = 0.86f, SketchFrame = 26f, SketchMat = 34f, SketchCorner = 40f, SketchTop = 70f, SketchBottom = 40f,
            SketchCaptionLine = 66f, SketchCaptionGap = 36f, SketchPin = 26f;

        /// <summary>The caption's lines under the card.</summary>
        public const int SketchCaptionLines = 3;

        /// <summary>The game's mark that the sketch was shown on the first entry (written once).</summary>
        public const string SketchSeen = "sketch_seen";

        /// <summary>The sketch's cross-fade in and out (seconds).</summary>
        public const float SketchSeconds = 0.3f;

        /// <summary>The sketch's opacity <paramref name="sinceOpen"/> seconds after it opened, or <paramref name="sinceClose"/> after it closed (−1: not closing).</summary>
        public static float SketchAlpha(float sinceOpen, float sinceClose) =>
            sinceClose >= 0f ? 1f - Math.Max(0f, Math.Min(1f, sinceClose / SketchSeconds)) : Math.Max(0f, Math.Min(1f, sinceOpen / SketchSeconds));

        /// <summary>
        /// The sketch's card on the page (the owner's example: the page darkened, the sketch in a light wooden frame with a cream mat
        /// and a red pin, a big caption under it): as wide as <see cref="SketchCardShare"/> of the screen for a sketch of
        /// <paramref name="pictureWidth"/> × <paramref name="pictureHeight"/>, smaller when the card and the caption would not fit
        /// the safe area's height, the two centred together.
        /// </summary>
        public static MakeoverSketchRegions SketchCard(MakeoverRegions r, float pictureWidth, float pictureHeight)
        {
            float u = r.Unit, pad = (SketchFrame + SketchMat) * u;
            float captionH = ((SketchCaptionLine * SketchCaptionLines) + SketchCaptionGap) * u;
            float room = r.Safe.Height - ((SketchTop + SketchBottom) * u) - captionH;
            float aspect = pictureHeight / Math.Max(1f, pictureWidth);
            float cardW = r.Screen.Width * SketchCardShare;
            float picW = cardW - (2f * pad), cardH = (picW * aspect) + (2f * pad);
            if (cardH > room)
            {
                picW = Math.Max(1f, (room - (2f * pad)) / aspect);
                cardW = picW + (2f * pad);
                cardH = room;
            }

            float top = r.Safe.Top + (SketchTop * u) + Math.Max(0f, (room - cardH) / 2f);
            var card = new Box(r.Screen.CenterX - (cardW / 2f), top, r.Screen.CenterX + (cardW / 2f), top + cardH);
            Box mat = card.Inset(SketchFrame * u);
            Box picture = card.Inset(pad);
            var caption = new Box(r.Safe.Left + (BarSide * u), card.Bottom + (SketchCaptionGap * u), r.Safe.Right - (BarSide * u), card.Bottom + captionH);
            return new MakeoverSketchRegions(card, mat, picture, card.CenterX, card.Top + (SketchFrame * u * 0.5f), SketchPin * u, caption);
        }

        /// <summary>A scene point (scene pixels) on the page.</summary>
        public static (float X, float Y) At(MakeoverRegions r, float x, float y) => (r.Scene.Left + (x * r.Scale), r.Scene.Top + (y * r.Scale));

        /// <summary>A box of the scene (scene pixels from its top left, a layer's) on the page.</summary>
        public static Box SceneBox(MakeoverRegions r, float x, float y, float w, float h)
        {
            (float px, float py) = At(r, x, y);
            return new Box(px, py, px + (w * r.Scale), py + (h * r.Scale));
        }

        /// <summary>The point an appearing object grows from: (0.5, 0.96) of its box, its foot (the owner's).</summary>
        public static (float X, float Y) Pivot(Box layer) => (layer.CenterX, layer.Top + (layer.Height * 0.96f));

        // ---- The motion --------------------------------------------------------------------------------------------------------

        /// <summary>An object's appearance and how far it comes down (scene pixels), the owner's.</summary>
        public const float AppearSeconds = 0.48f, Drop = 16f;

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

        /// <summary>Whether the purchase waits <paramref name="since"/> a piece was bought whose appearance takes <paramref name="seconds"/> (the owner's "block re-spending until it is done").</summary>
        public static bool Busy(float seconds, float since) => since >= 0f && since < seconds;

        // ---- The next step's sketch and the chapter's end ----------------------------------------------------------------------

        /// <summary>The next step's sketch: its objects faint in their places, breathing between these alphas in this period (seconds).</summary>
        public const float SketchLow = 0.16f, SketchHigh = 0.36f, SketchPeriod = 1.6f;

        /// <summary>The sketch's alpha at <paramref name="now"/>.</summary>
        public static float Sketch(float now) => SketchLow + ((SketchHigh - SketchLow) * 0.5f * (1f - (float)Math.Cos(2d * Math.PI * now / SketchPeriod)));

        /// <summary>A chapter's end: how long its caption shows after the step's appearance, and a shake on too little currency.</summary>
        public const float ChapterSeconds = 2.4f, ShakeSeconds = 0.4f;

        /// <summary>The currency's plaque's parts: its icon over its left end, the count, and the "+" at its right end while short (the prototype's test).</summary>
        public static (Box Icon, Box Count, Box Plus) PlaqueParts(Box plaque)
        {
            float h = plaque.Height;
            Box icon = Box.FromCenter(plaque.Left + (h * 0.16f), plaque.CenterY, h * 1.16f, h * 1.06f);
            var count = new Box(icon.Right + (h * 0.04f), plaque.Top, plaque.Right - (h * 0.22f), plaque.Bottom);
            Box plus = Box.FromCenter(plaque.Right - (h * 0.06f), plaque.Bottom - (h * 0.1f), h * 0.56f, h * 0.56f);
            return (icon, count, plus);
        }

        // ---- The chests on the bar and their tooltips ---------------------------------------------------------------------------

        /// <summary>
        /// Chapter <paramref name="chapter"/>'s chest's prizes on <paramref name="plan"/>, shown in its tooltip: the grand chest's
        /// contents for the last chapter, a chapter's own chest when the plan sets it, else stand-ins (as Heart Week's chests: coins
        /// growing along the chapters and a booster's charge or two), shown, not credited.
        /// </summary>
        public static IReadOnlyList<HeartWeekPrize> Prizes(MakeoverPlan plan, int chapter)
        {
            if (chapter >= plan.Chapters.Count - 1)
            {
                return MakeoverFinaleLook.Rewards(plan.Grand);
            }

            return chapter >= 0 && plan.Chapters[chapter].Chest is MakeoverChest chest
                ? MakeoverFinaleLook.Rewards(chest)
                : HeartWeekLook.Prizes(chapter, plan.Chapters.Count);
        }

        /// <summary>The chapters' chests in view at a time between the bar's start and the grand chest (the owner's word of 2026-12-18: one).</summary>
        public const int ChestsInView = 1;

        /// <summary>
        /// The bar's track for <paramref name="chapters"/> chapters: a chest a chapter, the grand chest fixed at the end,
        /// <see cref="ChestsInView"/> of the others in view, an opened one sliding out left past the bar's start and the next coming
        /// in from under the grand chest (it does not keep its place: with one in view the next would hide).
        /// </summary>
        public static CheckpointTrack Track(int chapters) => new CheckpointTrack(chapters, ChestsInView, keepReached: false);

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
        public static MakeoverTipRegions Tip(MakeoverRegions r, Box chest, int prizes, int lines, float titleWidth)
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

            return new MakeoverTipRegions(bubble, tailX, tail, title, icons, counts, pluses);
        }

        // ---- The grand chest's avatars in its tooltip -------------------------------------------------------------------------

        /// <summary>The two avatars in the grand chest's tooltip, one over the other's corner ("1 of 2"): their boxes in the prize's <paramref name="cell"/>.</summary>
        public static (Box Back, Box Front) AvatarPair(Box cell)
        {
            float s = cell.Width * 0.7f;
            return (new Box(cell.Left, cell.Top, cell.Left + s, cell.Top + s), new Box(cell.Right - s, cell.Bottom - s, cell.Right, cell.Bottom));
        }

        // ---- The pointing hands where pieces can be built -----------------------------------------------------------------------

        /// <summary>
        /// The marker's sizes in reference units (the owner's example: a white circle in a blue ring with a pointing hand, and a
        /// dark pill beside it with the price): the circle's diameter, the pill's height and how far it runs past the circle.
        /// </summary>
        public const float MarkerSize = 146f, PillHeight = 84f, PillRun = 150f;

        /// <summary>
        /// One marker on the page: its circle centred at (<paramref name="x"/>, <paramref name="y"/>) (page pixels) kept in the safe
        /// area, under the bar's row and over the caption, its price's pill at its right, or at its left near the right edge.
        /// </summary>
        public static (Box Circle, Box Pill, bool PillLeft, Box Touch) Place(MakeoverRegions r, float x, float y)
        {
            float u = r.Unit, d = MarkerSize * u, ph = PillHeight * u, run = PillRun * u;
            float margin = 16f * u, floor = r.Header.Bottom + (24f * u) + (d / 2f);
            float roof = Math.Min(r.Caption.Top, r.Footer.Top) - (d / 2f);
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
        /// player chooses what to build"): each on its piece's anchor (<paramref name="anchor"/>, scene pixels), and where two would
        /// touch the later one moved to the nearest free place round its anchor (half a marker at a time, down, up, then sideways),
        /// in <paramref name="steps"/>' order.
        /// </summary>
        public static List<(int Step, Box Circle, Box Pill, bool PillLeft, Box Touch)> Markers(MakeoverRegions r, IReadOnlyList<int> steps,
            Func<int, (float X, float Y)> anchor)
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
                (float ax, float ay) = anchor(piece);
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

        /// <summary>The price's pill's parts: the currency's icon and the count, in the part of the pill outside the circle.</summary>
        public static (Box Icon, Box Count) PillParts(Box circle, Box pill, bool left)
        {
            float h = pill.Height;
            Box free = left ? new Box(pill.Left, pill.Top, circle.Left, pill.Bottom) : new Box(circle.Right, pill.Top, pill.Right, pill.Bottom);
            float icon = h * 0.66f;
            Box iconBox = Box.FromCenter(free.Left + (h * 0.18f) + (icon / 2f), free.CenterY, icon, icon * 0.92f);
            var count = new Box(iconBox.Right + (h * 0.08f), free.Top, free.Right - (h * 0.2f), free.Bottom);
            return (iconBox, count);
        }

        /// <summary>The marker popping in <c>since</c> it was due (scale; 0 before), and its calm breathing and the finger's tap at <c>now</c>.</summary>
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
