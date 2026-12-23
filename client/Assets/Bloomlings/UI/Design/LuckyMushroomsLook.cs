using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// Lucky Mushrooms' page regions (<see cref="LuckyMushroomsLook.Page"/>): the header (info, close, the owner's logo), the saved
    /// coins and the baskets left, the glade's title, the snails among the closed mushrooms, the glade's possible finds (before
    /// its basket), the mushrooms, the long basket with Twig peeking over it and the plate of what it holds, and the button.
    /// </summary>
    public sealed record LuckyRegions(Box Info, Box Close, Box Logo, Box Saved, Box Baskets, Box Title, Box Risk, Box Finds,
        Box Board, float Cell, float Gap, int Columns, int Rows, Box Basket, Box Twig, Box Plate, Box Action);

    /// <summary>
    /// Lucky Mushrooms' page (the owner's pictures and preview of 2026-12-18; the plan's addendum 02 §3, game 09), engine-free: its
    /// layout over the owner's cave after his preview (the logo, the saved coins, "Glade N", the snails among the closed mushrooms,
    /// the mushrooms on their mossy stones in three or four columns, the long basket with Twig's head over it and the plate of
    /// what it holds, the button under it), the mushrooms' boxes and taps, and the moments of its motion: a mushroom lifting off
    /// its find, the find popping, the basket shaking when the snail comes out, the coins flying into the saved coins when the
    /// basket is taken, and the passage between glades (the owner's rock walls closing over the page with the next glade's
    /// sign: its mushrooms, snails and possible finds, then opening on it, waiting for its basket).
    /// </summary>
    public static class LuckyMushroomsLook
    {
        /// <summary>
        /// The header's and rows' sizes in reference units (a 1080 px page): the side margin and the gap over the buttons, the
        /// round buttons, the logo's height (its aspect <see cref="LogoAspect"/>), the pills' height and widths, the title's line,
        /// the risk pill, the finds' row, the button, and the gaps.
        /// </summary>
        public const float HeaderSide = 24f, HeaderTop = 12f, ButtonSize = 112f, LogoHeight = 236f, PillHeight = 84f, SavedWidth = 330f,
            BasketsWidth = 250f, PillGap = 26f, TitleHeight = 78f, RiskWidth = 300f, RiskHeight = 74f, FindsHeight = 70f,
            ActionWidth = 700f, ActionHeight = 124f, BottomGap = 30f, Gap = 12f;

        /// <summary>The owner's logo's aspect (768 × 256, <c>tools/lucky-mushrooms/prepare_lucky.py</c>), the long basket's (1024 × 248) and Twig's head's (320 × 413).</summary>
        public const float LogoAspect = 768f / 256f, BasketAspect = 1024f / 248f, TwigAspect = 320f / 413f;

        /// <summary>The biggest mushroom's cell (reference units), the gap between cells as a share of a cell, and the board's share of the page's width.</summary>
        public const float MaxCell = 300f, GapShare = 0.06f, BoardShare = 0.9f;

        /// <summary>
        /// The page's regions for a glade of <paramref name="columns"/> × <paramref name="rows"/> mushrooms in <paramref name="safe"/>
        /// (<paramref name="u"/> px a reference unit): the header and the rows at the top, the button, the basket and Twig at the
        /// bottom (the preview's shares), the mushrooms as big as fit between them up to <see cref="MaxCell"/>.
        /// </summary>
        public static LuckyRegions Page(Box safe, float u, int columns, int rows)
        {
            float top = safe.Top + (HeaderTop * u), side = HeaderSide * u, button = ButtonSize * u;
            var info = new Box(safe.Left + side, top, safe.Left + side + button, top + button);
            var close = new Box(safe.Right - side - button, top, safe.Right - side, top + button);
            float room = close.Left - info.Right - (24f * u);
            // The logo gives way on a short screen (a tablet), so the mushrooms keep their room.
            float logoH = Math.Min(Math.Min(LogoHeight * u, room / LogoAspect), safe.Height * 0.11f), logoW = logoH * LogoAspect;
            float logoTop = safe.Top + (Math.Max(0f, HeaderTop - 8f) * u);
            var logo = new Box(safe.CenterX - (logoW / 2f), logoTop, safe.CenterX + (logoW / 2f), logoTop + logoH);

            float pillsTop = logo.Bottom + (6f * u), pillH = PillHeight * u;
            float pillsW = (SavedWidth + PillGap + BasketsWidth) * u, pillsLeft = safe.CenterX - (pillsW / 2f);
            var saved = new Box(pillsLeft, pillsTop, pillsLeft + (SavedWidth * u), pillsTop + pillH);
            var baskets = new Box(saved.Right + (PillGap * u), pillsTop, saved.Right + ((PillGap + BasketsWidth) * u), pillsTop + pillH);
            var title = new Box(safe.Left + (60f * u), saved.Bottom + (Gap * u), safe.Right - (60f * u), saved.Bottom + ((Gap + TitleHeight) * u));
            Box risk = Box.FromCenter(safe.CenterX, title.Bottom + ((4f + (RiskHeight / 2f)) * u), RiskWidth * u, RiskHeight * u);
            var finds = new Box(safe.Left + (80f * u), risk.Bottom + (Gap * u), safe.Right - (80f * u), risk.Bottom + ((Gap + FindsHeight) * u));

            float actionBottom = safe.Bottom - (BottomGap * u);
            Box action = Box.FromCenter(safe.CenterX, actionBottom - (ActionHeight * u / 2f), ActionWidth * u, ActionHeight * u);
            // The preview's shares of a phone's width (the basket 96 %, Twig 26 %, the plate 58 %), no bigger on a wide screen.
            float basketW = Math.Min(safe.Width * 0.96f, 1036f * u), basketH = basketW / BasketAspect, basketBottom = action.Top - (22f * u);
            var basket = new Box(safe.CenterX - (basketW / 2f), basketBottom - basketH, safe.CenterX + (basketW / 2f), basketBottom);
            float twigW = basketW * 0.24f, twigH = twigW / TwigAspect, twigX = basket.Left + (basket.Width * 0.21f), twigBottom = basket.Bottom - (basket.Height * 0.47f);
            var twig = new Box(twigX - (twigW / 2f), twigBottom - twigH, twigX + (twigW / 2f), twigBottom);
            float plateW = basketW * 0.6f, plateH = plateW / 3.8f, plateRight = basket.Right - (basket.Width * 0.052f), plateBottom = basket.Bottom - (basket.Height * 0.2f);
            var plate = new Box(plateRight - plateW, plateBottom - plateH, plateRight, plateBottom);

            float boardTop = finds.Bottom + (Gap * u * 1.5f), boardBottom = twig.Top - (Gap * u);
            float availW = safe.Width * BoardShare, availH = Math.Max(1f, boardBottom - boardTop);
            float cell = Math.Min(MaxCell * u, Math.Min(availW / (columns + ((columns - 1) * GapShare)), availH / (rows + ((rows - 1) * GapShare))));
            float gap = cell * GapShare;
            float w = (columns * cell) + ((columns - 1) * gap), h = (rows * cell) + ((rows - 1) * gap);
            float left = safe.CenterX - (w / 2f), y = boardTop + ((availH - h) / 2f);
            var board = new Box(left, y, left + w, y + h);
            return new LuckyRegions(info, close, logo, saved, baskets, title, risk, finds, board, cell, gap, columns, rows, basket, twig, plate, action);
        }

        /// <summary>Mushroom <paramref name="i"/>'s cell (reading order; a short last row in the middle).</summary>
        public static Box Cell(LuckyRegions r, int i, int count)
        {
            int x = i % r.Columns, y = i / r.Columns;
            int inRow = Math.Min(r.Columns, count - (y * r.Columns));
            float rowW = (inRow * r.Cell) + ((inRow - 1) * r.Gap);
            float left = r.Board.CenterX - (rowW / 2f) + (x * (r.Cell + r.Gap)), top = r.Board.Top + (y * (r.Cell + r.Gap));
            return new Box(left, top, left + r.Cell, top + r.Cell);
        }

        /// <summary>The mushroom under a page point, or −1.</summary>
        public static int CellAt(LuckyRegions r, int count, float px, float py)
        {
            for (int i = 0; i < count; i++)
            {
                Box c = Cell(r, i, count).Inset(-r.Gap * 0.45f);
                if (px >= c.Left && px <= c.Right && py >= c.Top && py <= c.Bottom)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>A cell's mossy stone (its bottom, 94 % wide, the picture's 384 × 170) and what stands on it (the preview's 82 %, its foot 14 % up).</summary>
        public static Box Stone(Box cell)
        {
            float w = cell.Width * 0.94f, h = w * 170f / 384f;
            return new Box(cell.CenterX - (w / 2f), cell.Bottom - h, cell.CenterX + (w / 2f), cell.Bottom);
        }

        public static Box Standing(Box cell)
        {
            float w = cell.Width * 0.82f, bottom = cell.Bottom - (cell.Height * 0.14f);
            return new Box(cell.CenterX - (w / 2f), bottom - w, cell.CenterX + (w / 2f), bottom);
        }

        // ---- A mushroom's motion -----------------------------------------------------------------------------------------------

        /// <summary>A mushroom lifting off its find, and the find popping in.</summary>
        public const float LiftSeconds = 0.24f, PopSeconds = 0.32f;

        /// <summary>The opened mushroom <paramref name="since"/> its tap: its rise (a share of the cell), its alpha and its scale; gone after <see cref="LiftSeconds"/>.</summary>
        public static (float Rise, float Alpha, float Scale) Lift(float since)
        {
            if (since < 0f)
            {
                return (0f, 1f, 1f);
            }

            float t = Math.Min(1f, since / LiftSeconds);
            return (0.35f * t, 1f - t, 1f + (0.15f * t));
        }

        /// <summary>The find's scale <paramref name="since"/> the tap: from nothing up a little past full and back.</summary>
        public static float Pop(float since)
        {
            float t = (since - (LiftSeconds * 0.4f)) / PopSeconds;
            if (t <= 0f)
            {
                return 0f;
            }

            return t >= 1f ? 1f : (float)(Math.Sin(t * Math.PI * 0.5) + (0.18f * Math.Sin(t * Math.PI)));
        }

        /// <summary>The basket's shake (a share of its width) <paramref name="since"/> the snail came out.</summary>
        public static float Shake(float since)
        {
            float t = (since - PopSeconds) / 0.5f;
            return t <= 0f || t >= 1f ? 0f : 0.02f * (float)Math.Sin(t * Math.PI * 6f) * (1f - t);
        }

        // ---- The saved coins' flight --------------------------------------------------------------------------------------------

        /// <summary>The coins flying from the plate to the saved coins: how many, how far apart, each one's flight.</summary>
        public const int FlightCoins = 6;

        public const float FlightGap = 0.07f, FlightSeconds = 0.6f;

        /// <summary>When the last coin landed (the count has run up).</summary>
        public const float FlightTotal = ((FlightCoins - 1) * FlightGap) + FlightSeconds;

        /// <summary>
        /// Coin <paramref name="k"/>'s place <paramref name="since"/> the basket was saved, from <paramref name="from"/> to
        /// <paramref name="to"/> in an arc, or null before it leaves and once it landed.
        /// </summary>
        public static (float X, float Y, float Scale)? Flight(int k, float since, Box from, Box to)
        {
            float t = (since - (k * FlightGap)) / FlightSeconds;
            if (t < 0f || t >= 1f)
            {
                return null;
            }

            float e = t * t * (3f - (2f * t));
            float x0 = from.CenterX + ((k - ((FlightCoins - 1) / 2f)) * from.Width * 0.08f), y0 = from.CenterY;
            float x = x0 + ((to.CenterX - x0) * e), y = y0 + ((to.CenterY - y0) * e) - ((float)Math.Sin(t * Math.PI) * from.Height * 1.2f);
            return (x, y, 1f - (0.35f * e));
        }

        /// <summary>The saved coins shown <paramref name="since"/> the basket was saved: they run up from before to after as the coins land.</summary>
        public static int Shown(int before, int after, float since)
        {
            if (since < 0f || since >= FlightTotal)
            {
                return after;
            }

            float t = Math.Max(0f, (since - FlightSeconds) / (FlightTotal - FlightSeconds));
            return before + (int)Math.Round((after - before) * t);
        }

        // ---- The passage between glades: the owner's rock walls ----------------------------------------------------------------

        /// <summary>
        /// The passage's moments after "Next glade" (seconds; the owner's preview closed the walls in 0.55 s, ease-in-out, 0.7 s since his word of 2026-12-23 from the phone, the passages "a bit smoother, a bit slower"): the
        /// walls closing over the whole page; closed, the next glade's sign popping in, held to be read and fading, the next glade
        /// laid under them; the walls opening on it, which then waits for its basket.
        /// </summary>
        public const float CloseSeconds = 0.70f, ShowSeconds = 1.35f, SignSeconds = 0.26f, OpenSeconds = 0.70f;

        public const float ClosedAt = CloseSeconds, OpenAt = ClosedAt + ShowSeconds, PassageSeconds = OpenAt + OpenSeconds;

        /// <summary>How closed the walls are at <paramref name="t"/> into the passage: 0 open, 1 closed.</summary>
        public static float Walls(float t)
        {
            if (t < 0f || t >= PassageSeconds)
            {
                return 0f;
            }

            if (t < ClosedAt)
            {
                return MiniGameDoors.EaseInOut(t / CloseSeconds);
            }

            return t < OpenAt ? 1f : 1f - MiniGameDoors.EaseInOut((t - OpenAt) / OpenSeconds);
        }

        /// <summary>The sign on the closed walls at <paramref name="t"/>: its alpha and scale (.7 to 1 in <see cref="SignSeconds"/>, back before they open).</summary>
        public static (float Alpha, float Scale) Sign(float t)
        {
            if (t < ClosedAt || t >= OpenAt)
            {
                return (0f, 0.7f);
            }

            float a = t < ClosedAt + SignSeconds ? (t - ClosedAt) / SignSeconds : Math.Min(1f, (OpenAt - t) / SignSeconds);
            return (a, 0.7f + (0.3f * a));
        }

        /// <summary>The sign's sizes in reference units: the snail's icon, each reward's, the gap between them, the plate's padding, and the rewards a row.</summary>
        public const float SignSnail = 230f, SignIcon = 190f, SignGap = 34f, SignPad = 56f;

        public const int SignColumns = 3;

        /// <summary>
        /// The next glade's sign on the closed walls (reference units over <paramref name="safe"/>; the owner's word of 2026-12-18:
        /// "only icons, a bit bigger, with ×1, ×2 or the coins' amount; the snail alone at the very top, it is the antagonist, how
        /// many there are, then the rewards in a few rows and columns"): the owner's plate round the page's middle, its snail at
        /// the top, and <paramref name="rewards"/> icons under it, <see cref="SignColumns"/> a row, a short last row in the middle.
        /// </summary>
        public static (Box Plate, Box Snail, Box[] Rewards) SignCard(Box safe, float u, int rewards)
        {
            int columns = Math.Max(1, Math.Min(SignColumns, rewards)), rows = (rewards + SignColumns - 1) / SignColumns;
            float icon = SignIcon * u, gap = SignGap * u, pad = SignPad * u, snail = SignSnail * u;
            float w = Math.Max((columns * icon) + ((columns - 1) * gap), snail * 1.6f) + (2f * pad);
            float h = pad + snail + (gap * 1.4f) + (rows * icon) + (Math.Max(0, rows - 1) * gap) + pad;
            Box plate = Box.FromCenter(safe.CenterX, safe.Top + (safe.Height * 0.46f), w, h);
            Box snailBox = Box.FromCenter(plate.CenterX, plate.Top + pad + (snail / 2f), snail, snail);
            var boxes = new Box[rewards];
            float top = snailBox.Bottom + (gap * 1.4f);
            for (int i = 0; i < rewards; i++)
            {
                int row = i / SignColumns, inRow = Math.Min(SignColumns, rewards - (row * SignColumns)), x = i % SignColumns;
                float rowW = (inRow * icon) + ((inRow - 1) * gap), left = plate.CenterX - (rowW / 2f) + (x * (icon + gap));
                float y = top + (row * (icon + gap));
                boxes[i] = new Box(left, y, left + icon, y + icon);
            }

            return (plate, snailBox, boxes);
        }
    }
}
