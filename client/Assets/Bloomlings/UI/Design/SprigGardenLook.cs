using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// Sprig's Garden's page regions (<see cref="SprigGardenLook.Page"/>): the header (info, close, the owner's logo), the
    /// checkpoints' bar and the time left under it, the "Find:" panel, the board in the owner's wooden frame with its grid of
    /// beds, and the shovel at the bottom (no bomb and no radar since the owner's word of 2026-12-15).
    /// </summary>
    public sealed record SprigGardenRegions(Box Info, Box Close, Box Logo, Box Bar, Box Timer, Box Find, Box Board,
        float GridLeft, float GridTop, float Cell, int Columns, int Rows, Box Shovel);

    /// <summary>
    /// Sprig's Garden's page (the owner's mockup of 2026-12-15), engine-free: its layout from the safe area, the beds' boxes
    /// and taps, the owner's frame's 9-slice numbers, the gems' colours and the moments of its motion (a bed lifting off with
    /// crumbs of soil, a gem popping in, a found shape glowing).
    /// </summary>
    public static class SprigGardenLook
    {
        /// <summary>
        /// The header's and rows' sizes in reference units (a 1080 px page; the mockup measured): the side margin and the gap
        /// over the buttons, the round buttons, the logo's height (its aspect <see cref="LogoAspect"/>), the bar's side margin
        /// and height, the timer's pill, the "Find:" panel's side margin and height, the shovel's tile, and the gaps between the
        /// rows.
        /// </summary>
        public const float HeaderSide = 24f, HeaderTop = 12f, ButtonSize = 112f, LogoHeight = 236f, BarSide = 40f, BarHeight = 150f,
            TimerWidth = 210f, TimerHeight = 60f, FindSide = 60f, FindHeight = 196f, ToolWidth = 236f, ToolHeight = 214f,
            Gap = 14f, BottomGap = 26f;

        /// <summary>The owner's logo's aspect (768 × 336, <c>tools/sprig-garden/prepare_garden.py</c>).</summary>
        public const float LogoAspect = 768f / 336f;

        /// <summary>
        /// The owner's frame (<c>Decor/garden-frame.png</c>, 1024 × 974): the corner slice kept whole (px, past the corner
        /// blocks with their nails) and where its soil bed starts on each side (px), for the 9-slice.
        /// </summary>
        public const float FrameWidth = 1024f, FrameHeight = 974f, FrameCorner = 112f, SoilLeft = 89f, SoilTop = 95f, SoilRight = 91f, SoilBottom = 94f;

        /// <summary>The frame's soil inset on the page, in beds (its left side), and the soil left round the grid inside it, in beds.</summary>
        public const float InsetCells = 0.62f, PadCells = 0.1f;

        /// <summary>The biggest bed (reference units), so a small garden does not swell over the page.</summary>
        public const float MaxCell = 150f;

        /// <summary>
        /// The page's regions for a garden of <paramref name="columns"/> × <paramref name="rows"/> beds in <paramref name="safe"/>
        /// (<paramref name="u"/> px a reference unit). A bed's size fits the biggest garden of the game
        /// (<paramref name="fitColumns"/> × <paramref name="fitRows"/>, <see cref="SprigGardenGame.FitColumns"/>), so it is one
        /// size in every garden and the board in its frame is as big as its garden: a small garden small, the last one filling
        /// the page (the owner's word of 2026-12-15, "different sizes, so it is more interesting"). The board stands in the middle
        /// of the room between the "Find:" panel and the shovel.
        /// </summary>
        public static SprigGardenRegions Page(Box safe, float u, int columns, int rows, int fitColumns = 0, int fitRows = 0)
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
            float findTop = timer.Bottom + (Gap * u);
            Box find = new Box(safe.Left + (FindSide * u), findTop, safe.Right - (FindSide * u), findTop + (FindHeight * u));

            // The shovel on the page's bottom, the board between the panel and it.
            float toolBottom = safe.Bottom - (BottomGap * u), toolW = ToolWidth * u, toolH = ToolHeight * u;
            Box shovel = new Box(safe.CenterX - (toolW / 2f), toolBottom - toolH, safe.CenterX + (toolW / 2f), toolBottom);
            float boardTop = find.Bottom + (Gap * u * 1.5f), boardBottom = shovel.Top - (Gap * u * 1.5f);
            float availW = safe.Width * 0.92f, availH = Math.Max(1f, boardBottom - boardTop);
            float k = InsetCells / SoilLeft; // the frame's scale in beds a source px
            float frameW = (2f * PadCells) + ((SoilLeft + SoilRight) * k), frameH = (2f * PadCells) + ((SoilTop + SoilBottom) * k);
            float spanW = columns + frameW, spanH = rows + frameH;
            float fitW = Math.Max(columns, fitColumns) + frameW, fitH = Math.Max(rows, fitRows) + frameH;
            float cell = Math.Min(MaxCell * u, Math.Min(availW / fitW, availH / fitH));
            float boardW = spanW * cell, boardH = spanH * cell;
            float boardLeft = safe.CenterX - (boardW / 2f);
            float boardY = boardTop + ((availH - boardH) / 2f);
            Box board = new Box(boardLeft, boardY, boardLeft + boardW, boardY + boardH);
            float gridLeft = board.Left + ((SoilLeft * k) + PadCells) * cell;
            float gridTop = board.Top + ((SoilTop * k) + PadCells) * cell;
            return new SprigGardenRegions(info, close, logo, bar, timer, find, board, gridLeft, gridTop, cell, columns, rows, shovel);
        }

        /// <summary>The frame's scale on the page: page px a source px of the owner's frame.</summary>
        public static float FrameScale(SprigGardenRegions r) => InsetCells * r.Cell / SoilLeft;

        /// <summary>Bed (x, y)'s box.</summary>
        public static Box Cell(SprigGardenRegions r, int x, int y) =>
            new Box(r.GridLeft + (x * r.Cell), r.GridTop + (y * r.Cell), r.GridLeft + ((x + 1) * r.Cell), r.GridTop + ((y + 1) * r.Cell));

        /// <summary>The grid of beds.</summary>
        public static Box Grid(SprigGardenRegions r) => new Box(r.GridLeft, r.GridTop, r.GridLeft + (r.Columns * r.Cell), r.GridTop + (r.Rows * r.Cell));

        /// <summary>The bed under a page point, or null off the grid.</summary>
        public static (int X, int Y)? CellAt(SprigGardenRegions r, float px, float py)
        {
            int x = (int)Math.Floor((px - r.GridLeft) / r.Cell), y = (int)Math.Floor((py - r.GridTop) / r.Cell);
            return x >= 0 && y >= 0 && x < r.Columns && y < r.Rows ? (x, y) : null;
        }

        /// <summary>A bed's soil tile in its box (the beds touch with a hair between them), and a gem's block in it.</summary>
        public const float TileInset = 0.015f, GemInset = 0.08f;

        /// <summary>The "Find:" label's share of the panel's light well, and the shapes' slots' gap (reference units).</summary>
        public const float FindLabelShare = 0.2f, FindTileGap = 12f;

        /// <summary>
        /// The "Find:" panel's light well: the panel is the shovel's card (the owner's word of 2026-12-16, "for the find section
        /// the same plate as for the shovel"), its well inside the orange frame.
        /// </summary>
        public static Box FindWell(SprigGardenRegions r) => CardWell(r.Find);

        /// <summary>The "Find:" label's box (the well's left part).</summary>
        public static Box FindLabel(SprigGardenRegions r)
        {
            Box well = FindWell(r);
            return new Box(well.Left, well.Top, well.Left + (well.Width * FindLabelShare), well.Bottom);
        }

        /// <summary>The shapes' slots in the "Find:" panel for <paramref name="count"/> shapes: squares as tall as the well allows, in a row after the label.</summary>
        public static Box[] FindTiles(SprigGardenRegions r, int count, float u)
        {
            Box well = FindWell(r);
            float pad = well.Height * 0.03f, gap = FindTileGap * u;
            float left = FindLabel(r).Right, right = well.Right - pad;
            float h = well.Height - (2f * pad);
            float w = Math.Min(h * 1.05f, (right - left - ((count - 1) * gap)) / Math.Max(1, count));
            float total = (count * w) + ((count - 1) * gap);
            float x = left + ((right - left - total) / 2f);
            var tiles = new Box[count];
            for (int i = 0; i < count; i++)
            {
                tiles[i] = new Box(x + (i * (w + gap)), well.CenterY - (h / 2f), x + (i * (w + gap)) + w, well.CenterY + (h / 2f));
            }

            return tiles;
        }

        /// <summary>The blocks of a shape drawn in <paramref name="box"/> (turn 0, centred, blocks as big as fit 3 × 3 or the I's 4 wide), in reading order.</summary>
        public static Box[] ShapeBlocks(GardenShapeKind kind, Box box) => ShapeBlocks(GardenShapes.Cells(kind, 0), box);

        /// <summary>
        /// The blocks of a shape lying on <paramref name="beds"/> drawn in <paramref name="box"/>: turned as it lies on the beds
        /// (the owner's word of 2026-12-16: "the silhouette must match the shape on the beds"), centred, blocks as big as fit
        /// 3 × 3 or an I's 4; block k is bed k's.
        /// </summary>
        public static Box[] ShapeBlocks(IReadOnlyList<(int X, int Y)> beds, Box box)
        {
            int minX = int.MaxValue, minY = int.MaxValue;
            foreach ((int x, int y) in beds)
            {
                minX = Math.Min(minX, x);
                minY = Math.Min(minY, y);
            }

            var cells = new (int X, int Y)[beds.Count];
            for (int i = 0; i < cells.Length; i++)
            {
                cells[i] = (beds[i].X - minX, beds[i].Y - minY);
            }

            int w = 0, h = 0;
            foreach ((int x, int y) in cells)
            {
                w = Math.Max(w, x + 1);
                h = Math.Max(h, y + 1);
            }

            float block = Math.Min(box.Width / Math.Max(3, w), box.Height / Math.Max(3, h));
            float left = box.CenterX - (w * block / 2f), top = box.CenterY - (h * block / 2f);
            var blocks = new Box[cells.Length];
            for (int i = 0; i < cells.Length; i++)
            {
                blocks[i] = new Box(left + (cells[i].X * block), top + (cells[i].Y * block), left + ((cells[i].X + 1) * block), top + ((cells[i].Y + 1) * block));
            }

            return blocks;
        }

        /// <summary>A gem's colour by its shape's kind (<c>minigame.garden.gem.*</c>).</summary>
        public static Rgba GemColor(GardenShapeKind kind) => kind switch
        {
            GardenShapeKind.I => C.GardenGemI,
            GardenShapeKind.O => C.GardenGemO,
            GardenShapeKind.T => C.GardenGemT,
            GardenShapeKind.L => C.GardenGemL,
            GardenShapeKind.J => C.GardenGemJ,
            GardenShapeKind.S => C.GardenGemS,
            _ => C.GardenGemZ,
        };

        /// <summary>The light well inside a card (the shovel's or a shape's): the card less its orange frame's rim and a little air.</summary>
        public static Box CardWell(Box card)
        {
            float inset = Math.Min(card.Width, card.Height) * CardWellShare;
            return card.Inset(inset, inset);
        }

        /// <summary>The share of a card's shorter side its light well keeps clear of each edge.</summary>
        public const float CardWellShare = 0.12f;

        /// <summary>
        /// The shovel's tile (the offers' purchase card since the owner's word of 2026-12-15, "a proper plate, the popups have
        /// many new ones": the orange frame round a cream panel with a light well): the well inside the frame, the icon in its
        /// upper part, the count over its foot, and the green "+" over the tile's bottom right corner.
        /// </summary>
        public static (Box Well, Box Icon, Box Plus, Box Count) Tool(Box tile)
        {
            float s = Math.Min(tile.Width, tile.Height);
            Box well = CardWell(tile);
            Box icon = Box.FromCenter(well.CenterX, well.Top + (well.Height * 0.42f), well.Height * 0.74f, well.Height * 0.74f);
            float plus = s * 0.32f;
            Box badge = Box.FromCenter(tile.Right - (plus * 0.36f), tile.Bottom - (plus * 0.36f), plus, plus);
            Box count = new Box(well.Left, well.Bottom - (well.Height * 0.36f), well.Right, well.Bottom + (well.Height * 0.04f));
            return (well, icon, badge, count);
        }

        // ---- Motion -------------------------------------------------------------------------------------------------------

        /// <summary>A bed's lift-off after it is dug (seconds), a gem's pop, a found shape's glow, the wait before the garden's card.</summary>
        public const float DigSeconds = 0.34f, GemPopSeconds = 0.3f, FoundSeconds = 0.9f, ClearedDelay = 0.6f;

        /// <summary>
        /// The dug tile <paramref name="since"/> seconds after its dig: its scale (up a little), alpha (fading out) and rise
        /// (beds); gone (alpha 0) after <see cref="DigSeconds"/>.
        /// </summary>
        public static (float Scale, float Alpha, float Rise) Lift(float since)
        {
            if (since < 0f)
            {
                return (1f, 1f, 0f);
            }

            float t = Math.Min(1f, since / DigSeconds);
            return (1f + (0.18f * t), (1f - t) * (1f - t), 0.25f * t);
        }

        /// <summary>The crumbs of soil a dug bed throws: how many, and crumb <paramref name="i"/>'s offset from the bed's middle (beds), its size (beds) and alpha <paramref name="since"/> seconds after the dig.</summary>
        public const int Crumbs = 7;

        public static (float Dx, float Dy, float Size, float Alpha) Crumb(int i, float since)
        {
            if (since < 0f || since > DigSeconds * 1.6f)
            {
                return (0f, 0f, 0f, 0f);
            }

            double angle = (-Math.PI / 2.0) + ((i - ((Crumbs - 1) / 2.0)) * 0.42);
            float speed = 1.4f + (0.25f * (i % 3));
            float t = since;
            float dx = (float)Math.Cos(angle) * speed * t;
            float dy = ((float)Math.Sin(angle) * speed * t) + (4.5f * t * t);
            float alpha = 1f - (since / (DigSeconds * 1.6f));
            return (dx, dy, 0.09f + (0.03f * (i % 2)), alpha);
        }

        /// <summary>A gem's scale <paramref name="since"/> seconds after its bed was dug: from small, a little past full, back to full.</summary>
        public static float GemPop(float since)
        {
            if (since < 0f)
            {
                return 0f;
            }

            if (since >= GemPopSeconds)
            {
                return 1f;
            }

            float t = since / GemPopSeconds;
            return 0.55f + (0.45f * t) + (0.16f * (float)Math.Sin(Math.PI * t));
        }

        // ---- The find's flight (the owner's word of 2026-12-16: "after the find, the shape flies out of the beds and plops into
        // its place in the find section") -------------------------------------------------------------------------------------

        /// <summary>
        /// After a shape is found: the wait (it glows on the beds), then its blocks lift off one after another and fly to their
        /// places in its silhouette, each plopping in as it lands; the slot pops and takes the check once the last is in.
        /// </summary>
        public const float LiftDelay = 0.3f, FlySeconds = 0.6f, BlockStagger = 0.07f, PlopSeconds = 0.32f, SlotPopSeconds = 0.34f;

        /// <summary>When block <paramref name="k"/> of a found shape lifts off its bed, after the find.</summary>
        public static float FlightStart(int k) => LiftDelay + (k * BlockStagger);

        /// <summary>When block <paramref name="k"/> lands in its place, after the find.</summary>
        public static float LandAt(int k) => FlightStart(k) + FlySeconds;

        /// <summary>When the last of a shape's <paramref name="blocks"/> blocks lands, after the find.</summary>
        public static float LandedAfter(int blocks = 4) => LandAt(Math.Max(1, blocks) - 1);

        /// <summary>
        /// Block <paramref name="k"/> in flight <paramref name="since"/> the find, from its gem on the bed <paramref name="from"/>
        /// to its place in the silhouette <paramref name="to"/>: rising out of the bed first, then swinging over to its place,
        /// eased in and out, swelling a little on the way; null before it lifts and once it has landed.
        /// </summary>
        public static Box? FlyBox(Box from, Box to, int k, float since)
        {
            float t = (since - FlightStart(k)) / FlySeconds;
            if (t < 0f || t >= 1f)
            {
                return null;
            }

            float e = t * t * (3f - (2f * t));
            float cx = from.CenterX, cy = to.CenterY + ((from.CenterY - to.CenterY) * 0.22f);
            float a = 1f - e;
            float x = (a * a * from.CenterX) + (2f * a * e * cx) + (e * e * to.CenterX);
            float y = (a * a * from.CenterY) + (2f * a * e * cy) + (e * e * to.CenterY);
            float swell = 1f + (0.22f * (float)Math.Sin(Math.PI * t));
            float w = (from.Width + ((to.Width - from.Width) * e)) * swell, h = (from.Height + ((to.Height - from.Height) * e)) * swell;
            return Box.FromCenter(x, y, w, h);
        }

        /// <summary>A landed block's plop (x, y scale) <paramref name="since"/> it landed: squashed wide, springing up, settling.</summary>
        public static (float X, float Y) Plop(float since)
        {
            if (since < 0f || since >= PlopSeconds)
            {
                return (1f, 1f);
            }

            float t = since / PlopSeconds;
            float s = (1f - t) * (1f - t) * (float)Math.Cos(2.4 * Math.PI * t);
            return (1f + (0.26f * s), 1f - (0.24f * s));
        }

        /// <summary>The slot's pop (its scale) <paramref name="since"/> its shape's last block landed, and the check's growth (0–1).</summary>
        public static (float Scale, float Check) SlotPop(float since)
        {
            if (since < 0f)
            {
                return (1f, 0f);
            }

            float t = Math.Min(1f, since / SlotPopSeconds);
            float check = t < 0.6f ? 1.2f * (t / 0.6f) : 1.2f - (0.2f * ((t - 0.6f) / 0.4f));
            return (1f + (0.16f * (float)Math.Sin(Math.PI * t)), since >= SlotPopSeconds ? 1f : check);
        }

        /// <summary>A found shape's glow (0–1) <paramref name="since"/> seconds after it was found: two soft pulses, then none.</summary>
        public static float FoundGlow(float since)
        {
            if (since < 0f || since > FoundSeconds)
            {
                return 0f;
            }

            float t = since / FoundSeconds;
            return (float)Math.Abs(Math.Sin(2.0 * Math.PI * t)) * (1f - t);
        }
    }
}
