using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>The garden's tools at the page's bottom, left to right (the owner's mockup of 2026-12-15).</summary>
    public enum GardenToolKind
    {
        Shovel,
        Bomb,
        Radar,
    }

    /// <summary>
    /// Sprig's Garden's page regions (<see cref="SprigGardenLook.Page"/>): the header (info, close, the owner's logo), the
    /// checkpoints' bar and the time left under it, the "Find:" panel, the board in the owner's wooden frame with its grid of
    /// beds, and the three tools at the bottom.
    /// </summary>
    public sealed record SprigGardenRegions(Box Info, Box Close, Box Logo, Box Bar, Box Timer, Box Find, Box Board,
        float GridLeft, float GridTop, float Cell, int Columns, int Rows, Box[] Tools);

    /// <summary>
    /// Sprig's Garden's page (the owner's mockup of 2026-12-15), engine-free: its layout from the safe area, the beds' boxes
    /// and taps, the owner's frame's 9-slice numbers, the gems' colours and the moments of its motion (a bed lifting off with
    /// crumbs of soil, a gem popping in, a found shape glowing, a bomb's flash, a radar's ring).
    /// </summary>
    public static class SprigGardenLook
    {
        /// <summary>
        /// The header's and rows' sizes in reference units (a 1080 px page; the mockup measured): the side margin and the gap
        /// over the buttons, the round buttons, the logo's height (its aspect <see cref="LogoAspect"/>), the bar's side margin
        /// and height, the timer's pill, the "Find:" panel's side margin and height, the tools' size and gaps, and the gaps
        /// between the rows.
        /// </summary>
        public const float HeaderSide = 24f, HeaderTop = 12f, ButtonSize = 112f, LogoHeight = 236f, BarSide = 40f, BarHeight = 150f,
            TimerWidth = 210f, TimerHeight = 60f, FindSide = 60f, FindHeight = 168f, ToolWidth = 190f, ToolHeight = 168f, ToolGap = 34f,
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

        /// <summary>The page's regions for a garden of <paramref name="columns"/> × <paramref name="rows"/> beds in <paramref name="safe"/> (<paramref name="u"/> px a reference unit).</summary>
        public static SprigGardenRegions Page(Box safe, float u, int columns, int rows)
        {
            float top = safe.Top + (HeaderTop * u), side = HeaderSide * u, button = ButtonSize * u;
            Box info = new Box(safe.Left + side, top, safe.Left + side + button, top + button);
            Box close = new Box(safe.Right - side - button, top, safe.Right - side, top + button);
            float room = close.Left - info.Right - (24f * u);
            float logoH = Math.Min(LogoHeight * u, room / LogoAspect), logoW = logoH * LogoAspect;
            float logoTop = safe.Top + (Math.Max(0f, HeaderTop - 8f) * u);
            Box logo = new Box(safe.CenterX - (logoW / 2f), logoTop, safe.CenterX + (logoW / 2f), logoTop + logoH);
            float barTop = logo.Bottom + (2f * u);
            Box bar = new Box(safe.Left + (BarSide * u), barTop, safe.Right - (BarSide * u), barTop + (BarHeight * u));
            float timerTop = bar.Bottom + (4f * u);
            Box timer = Box.FromCenter(safe.CenterX, timerTop + (TimerHeight * u / 2f), TimerWidth * u, TimerHeight * u);
            float findTop = timer.Bottom + (Gap * u);
            Box find = new Box(safe.Left + (FindSide * u), findTop, safe.Right - (FindSide * u), findTop + (FindHeight * u));

            // The tools on the page's bottom, the board between the panel and them.
            float toolsBottom = safe.Bottom - (BottomGap * u), toolW = ToolWidth * u, toolH = ToolHeight * u, gap = ToolGap * u;
            var tools = new Box[3];
            float toolsLeft = safe.CenterX - (((3f * toolW) + (2f * gap)) / 2f);
            for (int i = 0; i < 3; i++)
            {
                float l = toolsLeft + (i * (toolW + gap));
                tools[i] = new Box(l, toolsBottom - toolH, l + toolW, toolsBottom);
            }

            float boardTop = find.Bottom + (Gap * u * 1.5f), boardBottom = tools[0].Top - (Gap * u * 1.5f);
            float availW = safe.Width * 0.92f, availH = Math.Max(1f, boardBottom - boardTop);
            float k = InsetCells / SoilLeft; // the frame's scale in beds a source px
            float spanW = columns + (2f * PadCells) + ((SoilLeft + SoilRight) * k);
            float spanH = rows + (2f * PadCells) + ((SoilTop + SoilBottom) * k);
            float cell = Math.Min(MaxCell * u, Math.Min(availW / spanW, availH / spanH));
            float boardW = spanW * cell, boardH = spanH * cell;
            float boardLeft = safe.CenterX - (boardW / 2f);
            float boardY = boardTop + ((availH - boardH) / 2f);
            Box board = new Box(boardLeft, boardY, boardLeft + boardW, boardY + boardH);
            float gridLeft = board.Left + ((SoilLeft * k) + PadCells) * cell;
            float gridTop = board.Top + ((SoilTop * k) + PadCells) * cell;
            return new SprigGardenRegions(info, close, logo, bar, timer, find, board, gridLeft, gridTop, cell, columns, rows, tools);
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

        /// <summary>The "Find:" label's share of the panel's width, and the shape tiles' gap (reference units).</summary>
        public const float FindLabelShare = 0.19f, FindTileGap = 12f;

        /// <summary>The "Find:" panel's label box (its left part).</summary>
        public static Box FindLabel(SprigGardenRegions r) => new Box(r.Find.Left, r.Find.Top, r.Find.Left + (r.Find.Width * FindLabelShare), r.Find.Bottom);

        /// <summary>The shape tiles of the "Find:" panel for <paramref name="count"/> shapes: squares as tall as the panel's inside allows, in a row after the label.</summary>
        public static Box[] FindTiles(SprigGardenRegions r, int count, float u)
        {
            float pad = r.Find.Height * 0.12f, gap = FindTileGap * u;
            float left = r.Find.Left + (r.Find.Width * FindLabelShare), right = r.Find.Right - pad;
            float h = r.Find.Height - (2f * pad);
            float w = Math.Min(h * 1.05f, (right - left - ((count - 1) * gap)) / Math.Max(1, count));
            float total = (count * w) + ((count - 1) * gap);
            float x = left + ((right - left - total) / 2f);
            var tiles = new Box[count];
            for (int i = 0; i < count; i++)
            {
                tiles[i] = new Box(x + (i * (w + gap)), r.Find.CenterY - (h / 2f), x + (i * (w + gap)) + w, r.Find.CenterY + (h / 2f));
            }

            return tiles;
        }

        /// <summary>The blocks of a shape drawn in <paramref name="box"/> (turn 0, centred, blocks as big as fit 3 × 3 or the I's 4 wide), in reading order.</summary>
        public static Box[] ShapeBlocks(GardenShapeKind kind, Box box)
        {
            (int X, int Y)[] cells = GardenShapes.Cells(kind, 0);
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

        /// <summary>A tool's icon box in its tile, the "+" badge over its top right, and its count's line over its foot.</summary>
        public static (Box Icon, Box Plus, Box Count) Tool(Box tile)
        {
            float s = Math.Min(tile.Width, tile.Height);
            Box icon = Box.FromCenter(tile.CenterX, tile.Top + (tile.Height * 0.4f), s * 0.7f, s * 0.7f);
            float plus = s * 0.36f;
            Box badge = Box.FromCenter(tile.Right - (plus * 0.3f), tile.Bottom - (plus * 0.3f), plus, plus);
            Box count = new Box(tile.Left, tile.Bottom - (tile.Height * 0.3f), tile.Right - (plus * 0.5f), tile.Bottom - (tile.Height * 0.04f));
            return (icon, badge, count);
        }

        // ---- Motion -------------------------------------------------------------------------------------------------------

        /// <summary>A bed's lift-off after it is dug (seconds), a gem's pop, a found shape's glow, a bomb's flash, a radar's ring, the wait before the garden's card.</summary>
        public const float DigSeconds = 0.34f, GemPopSeconds = 0.3f, FoundSeconds = 0.9f, BombSeconds = 0.45f, RadarSeconds = 0.7f, ClearedDelay = 0.9f;

        /// <summary>How long after the first bed a bomb's beds lift, each one further from its middle a little later (seconds).</summary>
        public const float BombStagger = 0.05f;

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

        /// <summary>A radar's ring <paramref name="since"/> seconds after its scan: its radius (beds, out to the 3 × 3's corner) and alpha.</summary>
        public static (float Radius, float Alpha) RadarRing(float since)
        {
            if (since < 0f || since > RadarSeconds)
            {
                return (0f, 0f);
            }

            float t = since / RadarSeconds;
            return (0.3f + (1.5f * t), 1f - t);
        }

        /// <summary>A bomb's flash <paramref name="since"/> seconds after it went off: its radius (beds) and alpha.</summary>
        public static (float Radius, float Alpha) BombFlash(float since)
        {
            if (since < 0f || since > BombSeconds)
            {
                return (0f, 0f);
            }

            float t = since / BombSeconds;
            return (0.6f + (1.4f * t), (1f - t) * (1f - t));
        }

        /// <summary>The delay of a bomb's bed at (x, y) after its middle at (cx, cy): the further, the later.</summary>
        public static float BombDelay(int x, int y, int cx, int cy) => BombStagger * Math.Max(Math.Abs(x - cx), Math.Abs(y - cy));
    }
}
