using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// Bloom's Nectar's page regions (<see cref="BloomNectarLook.Page"/>): the header (info, close, the owner's logo), the
    /// checkpoints' bar and the time left under it, the owner's jar standing on the board's frame, the frame with its title
    /// and its cream panel, the grid of places (<see cref="Columns"/> a row, <see cref="Rows"/> rows shown), the tray of
    /// ingredients on the owner's plank (the take-back tile first), Mix, and the drops beside it.
    /// </summary>
    public sealed record BloomNectarRegions(Box Info, Box Close, Box Logo, Box Bar, Box Timer, Box Jar, Box Frame, Box Title,
        Box Panel, float GridLeft, float GridTop, float CellWidth, float CellHeight, float Gap, int Columns, int Rows, Box Tray,
        IReadOnlyList<Box> TrayTiles, IReadOnlyList<Box> TrayHits, Box Mix, Box Drops);

    /// <summary>
    /// Bloom's Nectar's page (the owner's mockup of 2026-12-16), engine-free: its layout from the safe area, the places' boxes,
    /// the owner's frame's and plank's 9-slices, the marks' colours and the moments of its motion (an ingredient popping into
    /// its place, a mixed row's places turning over one after another to show their marks, the jar glowing and hopping once the
    /// last recipe is guessed; between two recipes <see cref="BloomNectarPassage"/> plays).
    /// </summary>
    public static class BloomNectarLook
    {
        /// <summary>
        /// The header's and rows' sizes in reference units (a 1080 px page; the mockup measured): the side margin and the gap
        /// over the buttons, the round buttons, the logo's height (its aspect <see cref="LogoAspect"/>), the bar's side margin
        /// and height, the timer's pill, the jar's height (and its least on a short screen), the frame's side margin, the tray's
        /// side margin and height, Mix's size, the drops' badge, and the gaps.
        /// </summary>
        public const float HeaderSide = 24f, HeaderTop = 12f, ButtonSize = 112f, LogoHeight = 192f, BarSide = 14f, BarHeight = 164f,
            TimerWidth = 210f, TimerHeight = 60f, JarHeight = 200f, JarLeast = 120f, FrameSide = 34f, TraySide = 18f,
            TrayHeight = 190f, MixWidth = 470f, MixHeight = 136f, DropsSize = 150f, DropsSide = 26f, Gap = 14f, BottomGap = 24f;

        /// <summary>The owner's logo's aspect (768 × 298, <c>tools/bloom-nectar/prepare_nectar.py</c>).</summary>
        public const float LogoAspect = 768f / 298f;

        /// <summary>The owner's jar's aspect (512 × 515) and how far it stands into the frame's top (a share of its height).</summary>
        public const float JarAspect = 512f / 515f, JarSink = 0.04f;

        /// <summary>
        /// The owner's frame (<c>Decor/nectar-frame.png</c>, 1024 × 1393): the 9-slice's corners (px; the top ones take the
        /// leaves and the bar's knobs, kept whole), where its cream panel starts on each side (px), and its top bar's middle
        /// (px), where the title stands.
        /// </summary>
        public const float FrameWidth = 1024f, FrameHeight = 1393f, FrameCornerX = 380f, FrameTop = 225f, FrameBottom = 120f,
            PanelLeft = 61f, PanelTop = 225f, PanelRight = 62f, PanelBottom = 64f, BarMiddle = 160f, BarTop = 70f;

        /// <summary>
        /// The owner's plank (<c>Decor/nectar-tray.png</c>, 1024 × 210): its rounded ends kept whole (px) and its recess on each
        /// side (px), where the tiles stand.
        /// </summary>
        public const float TrayWidth = 1024f, TrayPictureHeight = 210f, TrayEnd = 105f, RecessLeft = 28f, RecessTop = 26f, RecessRight = 28f, RecessBottom = 32f;

        /// <summary>The grid: the soil left round it in the panel (reference units), a place's height to its width, and the rows shown (most, least).</summary>
        public const float GridPad = 26f, CellGap = 12f, CellAspect = 0.66f;

        public const int MostRows = 9, LeastRows = 5;

        /// <summary>The gap between the tray's tiles (reference units).</summary>
        public const float TileGap = 10f;

        /// <summary>
        /// The page's regions for a recipe of <paramref name="columns"/> places and <paramref name="kinds"/> ingredients in
        /// <paramref name="safe"/> (<paramref name="u"/> px a reference unit). A place's size fits the most places of the game
        /// (<paramref name="fitColumns"/>, <see cref="BloomNectarGame.FitSlots"/>), so it is one size in every recipe, the grid
        /// in the middle of the panel. The jar shrinks (to <see cref="JarLeast"/>) where the panel would show fewer than
        /// <see cref="LeastRows"/> rows.
        /// </summary>
        public static BloomNectarRegions Page(Box safe, float u, int columns, int kinds, int fitColumns = 0)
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

            // Mix and the drops at the bottom, the tray over them.
            float mixBottom = safe.Bottom - (BottomGap * u);
            Box mix = Box.FromCenter(safe.CenterX, mixBottom - (MixHeight * u / 2f), MixWidth * u, MixHeight * u);
            float drops = DropsSize * u;
            Box dropsBox = Box.FromCenter(safe.Right - (DropsSide * u) - (drops / 2f), mix.CenterY, drops, drops);
            Box tray = new Box(safe.Left + (TraySide * u), mix.Top - (Gap * u * 1.3f) - (TrayHeight * u), safe.Right - (TraySide * u), mix.Top - (Gap * u * 1.3f));
            (Box[] tiles, Box[] hits) = TrayLayout(tray, kinds + 1, u);

            // The frame between the timer and the tray, the jar standing on its top bar.
            float frameW = safe.Width - (2f * FrameSide * u), k = frameW / FrameWidth;
            float frameBottom = tray.Top - (Gap * u);
            float jarH = JarHeight * u;
            int fit = Math.Max(columns, fitColumns);
            float panelW = frameW - ((PanelLeft + PanelRight) * k);
            float cellW = (panelW - (2f * GridPad * u) - ((fit - 1) * CellGap * u)) / Math.Max(1, fit);
            float cellH = cellW * CellAspect;
            float pitch = cellH + (CellGap * u);
            float PanelHeight(float jar)
            {
                float frameTop = timer.Bottom + (6f * u) + (jar * (1f - JarSink)) - (BarTop * k);
                return frameBottom - frameTop - ((PanelTop + PanelBottom) * k);
            }

            float RowsIn(float panelH) => ((panelH - (2f * GridPad * u) + (CellGap * u)) / pitch);
            if (RowsIn(PanelHeight(jarH)) < LeastRows)
            {
                float need = (LeastRows * pitch) - (CellGap * u) + (2f * GridPad * u);
                jarH = Math.Max(JarLeast * u, jarH - ((need - PanelHeight(jarH)) / (1f - JarSink)));
            }

            float panelHeight = PanelHeight(jarH);
            int rows = Math.Max(LeastRows, Math.Min(MostRows, (int)Math.Floor(RowsIn(panelHeight))));
            if ((rows * pitch) - (CellGap * u) + (2f * GridPad * u) > panelHeight)
            {
                // Too short even with the least jar: the places flatten.
                cellH = Math.Max(1f, ((panelHeight - (2f * GridPad * u) + (CellGap * u)) / rows) - (CellGap * u));
                pitch = cellH + (CellGap * u);
            }

            float jarW = jarH * JarAspect;
            Box jar = new Box(safe.CenterX - (jarW / 2f), timer.Bottom + (6f * u), safe.CenterX + (jarW / 2f), timer.Bottom + (6f * u) + jarH);
            float frameTopY = jar.Bottom - (jarH * JarSink) - (BarTop * k);
            Box frame = new Box(safe.CenterX - (frameW / 2f), frameTopY, safe.CenterX + (frameW / 2f), frameBottom);
            Box panel = new Box(frame.Left + (PanelLeft * k), frame.Top + (PanelTop * k), frame.Right - (PanelRight * k), frame.Bottom - (PanelBottom * k));
            Box title = Box.FromCenter(frame.CenterX, frame.Top + (BarMiddle * k), frame.Width * 0.66f, Math.Max(80f * u, 104f * k));
            float gridW = (columns * cellW) + ((columns - 1) * CellGap * u);
            float gridH = (rows * cellH) + ((rows - 1) * CellGap * u);
            float gridLeft = panel.CenterX - (gridW / 2f);
            float areaTop = Math.Max(panel.Top, title.Bottom) + (GridPad * u), areaBottom = panel.Bottom - (GridPad * u);
            float gridTop = Math.Max(Math.Min(areaTop, areaBottom - gridH), areaTop + ((areaBottom - areaTop - gridH) / 2f));
            return new BloomNectarRegions(info, close, logo, bar, timer, jar, frame, title, panel, gridLeft, gridTop, cellW, cellH,
                CellGap * u, columns, rows, tray, tiles, hits, mix, dropsBox);
        }

        /// <summary>
        /// The tray's <paramref name="count"/> tiles (the take-back tile first) in the plank's recess, each as tall as it allows
        /// and as wide as its share; their touch boxes take each tile's whole share of the plank, a pixel apart.
        /// </summary>
        public static (Box[] Tiles, Box[] Hits) TrayLayout(Box tray, int count, float u)
        {
            float k = tray.Height / TrayPictureHeight;
            Box recess = new Box(tray.Left + (RecessLeft * k), tray.Top + (RecessTop * k), tray.Right - (RecessRight * k), tray.Bottom - (RecessBottom * k));
            float pitch = recess.Width / Math.Max(1, count);
            float gap = TileGap * u;
            float side = Math.Min(pitch - gap, recess.Height - (2f * gap * 0.8f));
            var tiles = new Box[count];
            var hits = new Box[count];
            for (int i = 0; i < count; i++)
            {
                float cx = recess.Left + ((i + 0.5f) * pitch);
                tiles[i] = Box.FromCenter(cx, recess.CenterY, side, side);
                hits[i] = new Box(recess.Left + (i * pitch) + 0.5f, tray.Top, recess.Left + ((i + 1) * pitch) - 0.5f, tray.Bottom);
            }

            return (tiles, hits);
        }

        /// <summary>The frame's scale on the page: page px a source px of the owner's frame.</summary>
        public static float FrameScale(BloomNectarRegions r) => r.Frame.Width / FrameWidth;

        /// <summary>Place <paramref name="column"/> of row <paramref name="row"/> (0 the top row shown).</summary>
        public static Box Cell(BloomNectarRegions r, int column, int row) =>
            new Box(r.GridLeft + (column * (r.CellWidth + r.Gap)), r.GridTop + (row * (r.CellHeight + r.Gap)),
                r.GridLeft + (column * (r.CellWidth + r.Gap)) + r.CellWidth, r.GridTop + (row * (r.CellHeight + r.Gap)) + r.CellHeight);

        /// <summary>The grid of places.</summary>
        public static Box Grid(BloomNectarRegions r) => new Box(r.GridLeft, r.GridTop,
            r.GridLeft + (r.Columns * r.CellWidth) + ((r.Columns - 1) * r.Gap), r.GridTop + (r.Rows * r.CellHeight) + ((r.Rows - 1) * r.Gap));

        /// <summary>
        /// Which mixes the grid shows and where the row being filled stands: the latest mixes that fit (the row being filled
        /// under them while the recipe is not guessed), so the grid never runs out of rows. Returns the first mix shown and the
        /// filled row's index on the grid (−1 when none shows).
        /// </summary>
        public static (int FirstMix, int RowAt) Shown(int rows, int mixes, bool open)
        {
            int need = mixes + (open ? 1 : 0);
            int first = Math.Max(0, need - rows);
            return (first, open ? mixes - first : -1);
        }

        /// <summary>An ingredient's picture inside a place or a tile (the owner's square pictures keep their own margin).</summary>
        public static Box Icon(Box box, float share = 0.98f)
        {
            float s = Math.Min(box.Width, box.Height) * share;
            return Box.FromCenter(box.CenterX, box.CenterY, s, s);
        }

        /// <summary>An ingredient's hue for its drawn stand-in while the owner's picture is missing (tokens of the kit).</summary>
        public static Rgba FallbackColor(NectarIngredient kind) => kind switch
        {
            NectarIngredient.Hibiscus => C.GardenGemL,
            NectarIngredient.Blueberries => C.GardenGemT,
            NectarIngredient.Lemon => C.GardenGemO,
            NectarIngredient.Honeycomb => C.GardenGemJ,
            NectarIngredient.Mint => C.GardenGemZ,
            NectarIngredient.Raspberry => C.LotusFill,
            NectarIngredient.Lavender => C.GardenGemS,
            NectarIngredient.Daisy => C.CreamTop,
            NectarIngredient.Coconut => C.WoodDark,
            NectarIngredient.Ginger => C.WoodMid,
            NectarIngredient.Pomegranate => C.ButtonOrange,
            _ => C.CreamLip,
        };

        /// <summary>A mark's colour: green in its place, yellow elsewhere, grey absent.</summary>
        public static Rgba MarkColor(NectarMark mark) => mark switch
        {
            NectarMark.Right => C.NectarRight,
            NectarMark.Elsewhere => C.NectarElsewhere,
            _ => C.NectarAbsent,
        };

        // ---- Motion -------------------------------------------------------------------------------------------------------

        /// <summary>An ingredient popping into its place, one after another place turning over when mixed, the jar's joy.</summary>
        public const float PutSeconds = 0.18f, RevealStep = 0.16f, FlipSeconds = 0.34f, BrewSeconds = 1.4f, BrewedDelay = 1.2f, ShakeSeconds = 0.4f;

        /// <summary>A put ingredient's scale <paramref name="since"/> it was put: from 0.6 over 1.08 to 1.</summary>
        public static float Put(float since)
        {
            if (since < 0f)
            {
                return 0f;
            }

            if (since >= PutSeconds)
            {
                return 1f;
            }

            float t = since / PutSeconds;
            return t < 0.6f ? 0.6f + (0.48f * (t / 0.6f)) : 1.08f - (0.08f * ((t - 0.6f) / 0.4f));
        }

        /// <summary>
        /// Place <paramref name="column"/> of a mix turning over <paramref name="since"/> the mix: its height's share (1 down to
        /// 0 at the turn and back up) and whether its mark shows yet.
        /// </summary>
        public static (float Scale, bool Shows) Flip(float since, int column)
        {
            float t = (since - (column * RevealStep)) / FlipSeconds;
            if (t <= 0f)
            {
                return (1f, false);
            }

            if (t >= 1f)
            {
                return (1f, true);
            }

            return t < 0.5f ? (1f - (t * 2f), false) : ((t - 0.5f) * 2f, true);
        }

        /// <summary>How long a mix of <paramref name="columns"/> places takes to show all its marks.</summary>
        public static float RevealSeconds(int columns) => ((Math.Max(1, columns) - 1) * RevealStep) + FlipSeconds;

        /// <summary>The jar's hop <paramref name="since"/> the last recipe showed guessed (a share of its height, up) and its glow (0–1).</summary>
        public static (float Hop, float Glow) Brew(float since)
        {
            if (since < 0f)
            {
                return (0f, 0f);
            }

            float hop = since < 0.5f ? (float)Math.Sin(since / 0.5f * Math.PI) * 0.12f : (since < 0.85f ? (float)Math.Sin((since - 0.5f) / 0.35f * Math.PI) * 0.05f : 0f);
            float glow = since < 0.3f ? since / 0.3f : Math.Max(0.45f, 1f - ((since - 0.3f) * 0.5f));
            return (hop, glow);
        }

        /// <summary>A sideways shake <paramref name="since"/> a refused tap (a share of the box's width).</summary>
        public static float Shake(float since)
        {
            if (since < 0f || since >= ShakeSeconds)
            {
                return 0f;
            }

            float t = since / ShakeSeconds;
            return (float)Math.Sin(t * Math.PI * 6) * (1f - t) * 0.05f;
        }

        /// <summary>The sparkles round the jar once the last recipe is guessed: sparkle <paramref name="i"/>'s offset (jar heights), size and alpha.</summary>
        public const int Sparkles = 10;

        public static (float Dx, float Dy, float Size, float Alpha) Sparkle(int i, float since)
        {
            if (since < 0f || since > BrewSeconds)
            {
                return (0f, 0f, 0f, 0f);
            }

            float t = since / BrewSeconds;
            double a = ((i * 137.5) % 360) * Math.PI / 180.0;
            float reach = 0.42f + (0.38f * t) + ((i % 3) * 0.06f);
            float alpha = t < 0.15f ? t / 0.15f : 1f - ((t - 0.15f) / 0.85f);
            return ((float)Math.Cos(a) * reach, ((float)Math.Sin(a) * reach * 0.8f) - (0.1f * t), 0.05f + ((i % 4) * 0.012f), Math.Max(0f, alpha));
        }
    }
}
