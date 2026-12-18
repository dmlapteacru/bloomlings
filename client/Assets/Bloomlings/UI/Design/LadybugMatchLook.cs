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
    /// layouts ("the ladybug": it runs along the board's top edge to a dew drop holding the next reward, the owner's leaf
    /// turns over the board and the new cards are dealt in rows, face down; addendum 02's binding rule: no popup between
    /// stages, the next layout playable at once).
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

        // ---- The passage between layouts ("the ladybug", addendum 02 §3) -----------------------------------------------------

        /// <summary>
        /// The passage's moments after the last pair matched (seconds): the pair's pop held; the ladybug's run along the board's
        /// top edge to the dew drop; the owner's leaf turning over the board (covering, then turning away); the new cards dealt
        /// in rows, each row a little after the one above; the whole of it about 2 s (the addendum's 1.5–2.5 s for a new map).
        /// </summary>
        public const float HoldSeconds = 0.45f, RunSeconds = 0.8f, CoverAt = 1.15f, CoverSeconds = 0.3f, RowStagger = 0.07f, DealSeconds = 0.3f;

        /// <summary>When the leaf covers the whole board: the new layout is under it from here.</summary>
        public const float SwapAt = CoverAt + CoverSeconds;

        /// <summary>When the passage is over for a layout of <paramref name="rows"/> rows: its last row dealt, the cards tappable.</summary>
        public static float PassageSeconds(int rows) => SwapAt + (Math.Max(0, rows - 1) * RowStagger) + DealSeconds;

        /// <summary>
        /// The ladybug at <paramref name="t"/> into the passage, running along the top edge of <paramref name="board"/> from its
        /// left to the dew drop at its right (its middle, its height as a share of a card's, a hop as a share of its height), or
        /// null before it comes out and once it reached the drop (it then rides the leaf over).
        /// </summary>
        public static (float X, float Y, float Hop)? Runner(Box board, float card, float t)
        {
            float u = (t - HoldSeconds) / RunSeconds;
            if (u < 0f || u > 1f)
            {
                return null;
            }

            float e = u * u * (3f - (2f * u));
            float from = board.Left + (card * 0.25f), to = board.Right - (card * 0.55f);
            float hop = Math.Abs((float)Math.Sin(u * Math.PI * 5f)) * 0.16f;
            return (from + ((to - from) * e), board.Top - (card * 0.28f), hop);
        }

        /// <summary>The dew drop over the board's top right holding the next reward: its centre and size (a share of a card) for <paramref name="board"/>.</summary>
        public static Box Dew(Box board, float card) => Box.FromCenter(board.Right - (card * 0.2f), board.Top - (card * 0.32f), card * 0.62f, card * 0.62f);

        /// <summary>The dew drop's scale at <paramref name="t"/> into the passage: popping in as the ladybug sets off, swelling as it arrives, gone under the leaf.</summary>
        public static float DewScale(float t)
        {
            if (t < HoldSeconds || t >= SwapAt)
            {
                return 0f;
            }

            float pop = Math.Min(1f, (t - HoldSeconds) / 0.2f);
            float arrive = t >= HoldSeconds + RunSeconds ? (float)Math.Sin(Math.Min(1f, (t - HoldSeconds - RunSeconds) / 0.25f) * Math.PI) * 0.22f : 0f;
            float fade = t > CoverAt ? 1f - ((t - CoverAt) / CoverSeconds) : 1f;
            return ((1f - ((1f - pop) * (1f - pop))) + arrive) * Math.Max(0f, fade);
        }

        /// <summary>
        /// The owner's leaf turning over the board at <paramref name="t"/> into the passage: its width's share (0 → 1 covering,
        /// 1 → 0 turning away), or 0 when it is not over the board.
        /// </summary>
        public static float Cover(float t)
        {
            if (t < CoverAt || t >= SwapAt + CoverSeconds)
            {
                return 0f;
            }

            float u = t < SwapAt ? (t - CoverAt) / CoverSeconds : 1f - ((t - SwapAt) / CoverSeconds);
            return (float)Math.Sin(u * Math.PI / 2.0);
        }

        /// <summary>
        /// A new card of row <paramref name="row"/> being dealt at <paramref name="t"/> into the passage: its alpha, its drop (a
        /// share of a card, from above) and its scale; (0, …) before it comes, (1, 0, 1) once it lies.
        /// </summary>
        public static (float Alpha, float Drop, float Scale) Deal(int row, float t)
        {
            float u = (t - SwapAt - (row * RowStagger)) / DealSeconds;
            if (u <= 0f)
            {
                return (0f, 0.6f, 0.7f);
            }

            if (u >= 1f)
            {
                return (1f, 0f, 1f);
            }

            float e = 1f - ((1f - u) * (1f - u));
            float settle = (float)Math.Sin(u * Math.PI) * 0.06f;
            return (Math.Min(1f, u * 2.5f), 0.6f * (1f - e), 0.7f + (0.3f * e) + settle);
        }
    }
}
