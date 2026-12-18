using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// Ladybug Match's page regions (<see cref="LadybugMatchLook.Page"/>): the header (info, close, the owner's logo), the
    /// checkpoints' bar and the time left under it, the caption line ("Find the pairs · 2 / 6"), the cards' board and the leaves'
    /// card at the bottom.
    /// </summary>
    public sealed record LadybugRegions(Box Info, Box Close, Box Logo, Box Bar, Box Timer, Box Caption, Box Board,
        float Card, float Gap, int Columns, int Rows, Box Leaves);

    /// <summary>
    /// Ladybug Match's page (the owner's pictures and preview of 2026-12-18; the plan's addendum 02 §3, game 05), engine-free:
    /// its layout over the owner's theatre, the cards' boxes and taps, and the moments of its motion: a card turning over, a
    /// miss held then turned back, a pair popping with its check, the golden pair showing the rest, and the passage between
    /// layouts (the owner's curtains of 2026-12-18, "the passage between the levels will be through the curtains; the curtains
    /// must show the next reward too, and a caption so the player understands": the theatre's two curtains close over the
    /// page, show the next scene, its reward and what wins it, and open on the next layout; addendum 02's binding rule: no
    /// popup between stages, the next layout playable at once).
    /// </summary>
    public static class LadybugMatchLook
    {
        /// <summary>
        /// The header's and rows' sizes in reference units (a 1080 px page; the garden's, the preview's proportions): the side
        /// margin and the gap over the buttons, the round buttons, the logo's height (its aspect <see cref="LogoAspect"/>), the
        /// bar's side margin and height, the timer's pill, the caption's line, the leaves' card, and the gaps.
        /// </summary>
        public const float HeaderSide = 24f, HeaderTop = 12f, ButtonSize = 112f, LogoHeight = 236f, BarSide = 40f, BarHeight = 150f,
            TimerWidth = 210f, TimerHeight = 60f, CaptionHeight = 72f, LeavesWidth = 236f, LeavesHeight = 214f, Gap = 14f, BottomGap = 26f;

        /// <summary>The owner's logo's aspect (768 × 310, <c>tools/ladybug-match/prepare_ladybug.py</c>).</summary>
        public const float LogoAspect = 768f / 310f;

        /// <summary>The biggest card (reference units), the gap between cards as a share of a card, and the board's share of the page's width.</summary>
        public const float MaxCard = 280f, GapShare = 0.1f, BoardShare = 0.9f;

        /// <summary>
        /// The page's regions for a layout of <paramref name="columns"/> × <paramref name="rows"/> cards in <paramref name="safe"/>
        /// (<paramref name="u"/> px a reference unit): the cards as big as the layout lets them up to <see cref="MaxCard"/> (the
        /// small layouts big, the last one filling the board), the board in the middle of the room between the caption and the
        /// leaves' card.
        /// </summary>
        public static LadybugRegions Page(Box safe, float u, int columns, int rows)
        {
            float top = safe.Top + (HeaderTop * u), side = HeaderSide * u, button = ButtonSize * u;
            Box info = new Box(safe.Left + side, top, safe.Left + side + button, top + button);
            Box close = new Box(safe.Right - side - button, top, safe.Right - side, top + button);
            float room = close.Left - info.Right - (24f * u);
            float logoH = Math.Min(LogoHeight * u, room / LogoAspect), logoW = logoH * LogoAspect;
            float logoTop = safe.Top + (Math.Max(0f, HeaderTop - 8f) * u);
            Box logo = new Box(safe.CenterX - (logoW / 2f), logoTop, safe.CenterX + (logoW / 2f), logoTop + logoH);
            float barTop = logo.Bottom + (2f * u) + (ProgressBarLook.PlaqueRise * BarHeight * u);
            Box bar = new Box(safe.Left + (BarSide * u), barTop, safe.Right - (BarSide * u), barTop + (BarHeight * u));
            float timerTop = bar.Bottom + (4f * u);
            Box timer = Box.FromCenter(safe.CenterX, timerTop + (TimerHeight * u / 2f), TimerWidth * u, TimerHeight * u);
            float captionTop = timer.Bottom + (Gap * u);
            Box caption = new Box(safe.Left + (BarSide * u), captionTop, safe.Right - (BarSide * u), captionTop + (CaptionHeight * u));

            float leavesBottom = safe.Bottom - (BottomGap * u), leavesW = LeavesWidth * u, leavesH = LeavesHeight * u;
            Box leaves = new Box(safe.CenterX - (leavesW / 2f), leavesBottom - leavesH, safe.CenterX + (leavesW / 2f), leavesBottom);
            float boardTop = caption.Bottom + (Gap * u * 2f), boardBottom = leaves.Top - (Gap * u * 2f);
            float availW = safe.Width * BoardShare, availH = Math.Max(1f, boardBottom - boardTop);
            float card = Math.Min(MaxCard * u, Math.Min(availW / (columns + ((columns - 1) * GapShare)), availH / (rows + ((rows - 1) * GapShare))));
            float gap = card * GapShare;
            float w = (columns * card) + ((columns - 1) * gap), h = (rows * card) + ((rows - 1) * gap);
            float left = safe.CenterX - (w / 2f), y = boardTop + ((availH - h) / 2f);
            Box board = new Box(left, y, left + w, y + h);
            return new LadybugRegions(info, close, logo, bar, timer, caption, board, card, gap, columns, rows, leaves);
        }

        /// <summary>Card <paramref name="i"/>'s box (reading order).</summary>
        public static Box Card(LadybugRegions r, int i)
        {
            int x = i % r.Columns, y = i / r.Columns;
            float left = r.Board.Left + (x * (r.Card + r.Gap)), top = r.Board.Top + (y * (r.Card + r.Gap));
            return new Box(left, top, left + r.Card, top + r.Card);
        }

        /// <summary>The card under a page point, or −1 (the gaps belong to no card).</summary>
        public static int CardAt(LadybugRegions r, float px, float py)
        {
            for (int i = 0; i < r.Columns * r.Rows; i++)
            {
                if (Contains(Card(r, i).Inset(-r.Gap * 0.45f), px, py))
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>The picture's box on a card's face (the preview's 76 %), and a found pair's check at its bottom right corner (27 %).</summary>
        public static Box Picture(Box card) => Box.FromCenter(card.CenterX, card.CenterY, card.Width * 0.76f, card.Height * 0.76f);

        public static Box Check(Box card)
        {
            float s = card.Width * 0.3f;
            return new Box(card.Right - (s * 0.92f), card.Bottom - (s * 0.92f), card.Right + (s * 0.08f), card.Bottom + (s * 0.08f));
        }

        /// <summary>The leaves' card: the well, the leaf in its upper part, the count over its foot and the "+" over the card's bottom right corner (the garden's shovel card).</summary>
        public static (Box Well, Box Icon, Box Plus, Box Count) Leaves(Box tile)
        {
            float s = Math.Min(tile.Width, tile.Height);
            float inset = s * 0.12f;
            Box well = tile.Inset(inset, inset);
            Box icon = Box.FromCenter(well.CenterX, well.Top + (well.Height * 0.42f), well.Height * 0.7f, well.Height * 0.7f);
            float plus = s * 0.32f;
            Box badge = Box.FromCenter(tile.Right - (plus * 0.36f), tile.Bottom - (plus * 0.36f), plus, plus);
            Box count = new Box(well.Left, well.Bottom - (well.Height * 0.36f), well.Right, well.Bottom + (well.Height * 0.04f));
            return (well, icon, badge, count);
        }

        private static bool Contains(Box b, float x, float y) => x >= b.Left && x <= b.Right && y >= b.Top && y <= b.Bottom;

        // ---- A card's motion --------------------------------------------------------------------------------------------------

        /// <summary>A card's turn over (seconds), a miss held up before it turns back, a pair's pop, and the golden pair's show.</summary>
        public const float TurnSeconds = 0.24f, MissHold = 0.8f, PopSeconds = 0.32f, RevealSeconds = 2f;

        /// <summary>
        /// A card turning over <paramref name="since"/> seconds ago: its width's share (1 → 0 on the old face, 0 → 1 on the new
        /// one), whether the new face shows, and a slight lift (its height's share over 1).
        /// </summary>
        public static (float Width, bool NewFace, float Lift) Turn(float since)
        {
            if (since < 0f || since >= TurnSeconds)
            {
                return (1f, since >= TurnSeconds, 1f);
            }

            float t = since / TurnSeconds;
            float lift = 1f + (0.06f * (float)Math.Sin(Math.PI * t));
            return t < 0.5f ? ((float)Math.Cos(Math.PI * t), false, lift) : ((float)-Math.Cos(Math.PI * t), true, lift);
        }

        /// <summary>A missed card's shake <paramref name="since"/> the miss (a share of its width): a small no-no half way through the hold.</summary>
        public static float Shake(float since)
        {
            float t = (since - 0.28f) / 0.32f;
            return t <= 0f || t >= 1f ? 0f : 0.05f * (float)Math.Sin(t * Math.PI * 4f) * (1f - t);
        }

        /// <summary>A found pair's scale <paramref name="since"/> it matched, and its check's growth (0–1, a little past full on the way).</summary>
        public static (float Scale, float Check) Pop(float since)
        {
            if (since < 0f)
            {
                return (1f, 0f);
            }

            float t = Math.Min(1f, since / PopSeconds);
            float check = t < 0.6f ? 1.2f * (t / 0.6f) : 1.2f - (0.2f * ((t - 0.6f) / 0.4f));
            return (1f + (0.12f * (float)Math.Sin(Math.PI * t)), since >= PopSeconds ? 1f : check);
        }

        /// <summary>Whether the golden pair's show <paramref name="since"/> its match shows the cards' faces (with the turns in and out).</summary>
        public static bool Revealing(float since) => since >= 0f && since < RevealSeconds;

        // ---- The passage between layouts: the curtains (the owner's curtain demo of 2026-12-18) -------------------------------

        /// <summary>
        /// The passage's moments after the last pair matched (seconds; the owner's demo: the curtains close in 0.52 s and open in
        /// 0.53 s, its easing <see cref="Ease"/>): the last pair's turn and pop seen first; the two curtains closing over the whole
        /// page from its sides; closed, the next scene, its reward and the caption popping in, held to be read and fading; the
        /// curtains opening on the next layout, which then takes taps. 2.5 s in all, the addendum's 1.5–2.5 s for a new map.
        /// </summary>
        public const float HoldSeconds = 0.25f, CloseSeconds = 0.52f, ShowSeconds = 1.2f, PrizeSeconds = 0.18f, OpenSeconds = 0.53f;

        /// <summary>When the curtains are closed: the next layout lies under them from here.</summary>
        public const float ClosedAt = HoldSeconds + CloseSeconds;

        /// <summary>When the curtains start opening (the scene's card gone).</summary>
        public const float OpenAt = ClosedAt + ShowSeconds;

        /// <summary>When the passage is over: the curtains open, the cards taking taps.</summary>
        public const float PassageSeconds = OpenAt + OpenSeconds;

        /// <summary>A curtain's width as a share of the page's (the demo's 50.1852 %: the two overlap a little at the middle).</summary>
        public const float DoorShare = 0.501852f;

        /// <summary>The demo's easing, cubic-bezier(.42, 0, .22, 1): slow off, quick through, settling.</summary>
        public static float Ease(float x)
        {
            if (x <= 0f)
            {
                return 0f;
            }

            if (x >= 1f)
            {
                return 1f;
            }

            // Solve the curve's x(s) = x for its parameter by bisection, then read its y(s).
            const float x1 = 0.42f, y1 = 0f, x2 = 0.22f, y2 = 1f;
            float lo = 0f, hi = 1f, s = x;
            for (int i = 0; i < 24; i++)
            {
                s = (lo + hi) / 2f;
                float bx = Bezier(s, x1, x2);
                if (bx < x)
                {
                    lo = s;
                }
                else
                {
                    hi = s;
                }
            }

            return Bezier(s, y1, y2);
        }

        private static float Bezier(float s, float a, float b)
        {
            float r = 1f - s;
            return (3f * r * r * s * a) + (3f * r * s * s * b) + (s * s * s);
        }

        /// <summary>How closed the curtains are at <paramref name="t"/> into the passage: 0 open, 1 closed.</summary>
        public static float Curtain(float t)
        {
            if (t < HoldSeconds || t >= PassageSeconds)
            {
                return 0f;
            }

            if (t < ClosedAt)
            {
                return Ease((t - HoldSeconds) / CloseSeconds);
            }

            return t < OpenAt ? 1f : 1f - Ease((t - OpenAt) / OpenSeconds);
        }

        /// <summary>The two curtains' boxes over <paramref name="screen"/> when <paramref name="closed"/> (each slides out past its own side, the demo's 101 %).</summary>
        public static (Box Left, Box Right) Doors(Box screen, float closed)
        {
            float w = screen.Width * DoorShare, shift = (1f - closed) * w * 1.01f;
            return (new Box(screen.Left - shift, screen.Top, screen.Left + w - shift, screen.Bottom),
                new Box(screen.Right - w + shift, screen.Top, screen.Right + shift, screen.Bottom));
        }

        /// <summary>The scene's card on the closed curtains at <paramref name="t"/>: its alpha and scale (the demo's .7 to 1 in 0.18 s, the same back before they open).</summary>
        public static (float Alpha, float Scale) Prize(float t)
        {
            float a;
            if (t < ClosedAt || t >= OpenAt)
            {
                return (0f, 0.7f);
            }

            if (t < ClosedAt + PrizeSeconds)
            {
                a = (t - ClosedAt) / PrizeSeconds;
            }
            else
            {
                a = Math.Min(1f, (OpenAt - t) / PrizeSeconds);
            }

            return (a, 0.7f + (0.3f * a));
        }

        /// <summary>
        /// The scene's card on the closed curtains (reference units over <paramref name="safe"/>): the running ladybug, the next
        /// scene's title ("Scene 3"), the label over its reward ("Next reward"), the reward big on a round medallion with its
        /// count, and the caption ("Find 6 pairs to win it!"), one under the other round the page's middle.
        /// </summary>
        public static (Box Runner, Box Title, Box Label, Box Reward, Box Caption) PrizeCard(Box safe, float u)
        {
            float runnerW = 230f * u, runnerH = runnerW * 280f / 320f, titleH = 130f * u, labelH = 64f * u, reward = 320f * u, captionH = 74f * u;
            float total = runnerH + titleH + (14f * u) + labelH + (12f * u) + reward + (22f * u) + captionH;
            float top = safe.Top + (safe.Height * 0.47f) - (total / 2f), x = safe.CenterX;
            var runner = new Box(x - (runnerW / 2f), top, x + (runnerW / 2f), top + runnerH);
            var title = new Box(safe.Left + (40f * u), runner.Bottom, safe.Right - (40f * u), runner.Bottom + titleH);
            var label = new Box(safe.Left + (60f * u), title.Bottom + (14f * u), safe.Right - (60f * u), title.Bottom + (14f * u) + labelH);
            Box gift = Box.FromCenter(x, label.Bottom + (12f * u) + (reward / 2f), reward, reward);
            var caption = new Box(safe.Left + (50f * u), gift.Bottom + (22f * u), safe.Right - (50f * u), gift.Bottom + (22f * u) + captionH);
            return (runner, title, label, gift, caption);
        }

        /// <summary>The ladybug's bob on the curtains at <paramref name="t"/> (a share of its height).</summary>
        public static float Bob(float t) => Math.Abs((float)Math.Sin((t - ClosedAt) * Math.PI * 2.4)) * 0.08f;
    }
}
