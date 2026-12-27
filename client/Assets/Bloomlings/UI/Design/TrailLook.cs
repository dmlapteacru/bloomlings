using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// A stop's place on a trail event's map (a chest's landing, an egg's nest): its middle from the map's left and bottom and its size in
    /// the map's pixels, mirrored when <see cref="Flip"/>.
    /// </summary>
    public readonly struct TrailSpot
    {
        public TrailSpot(float x, float yFromBottom, float width, float height, bool flip)
        {
            X = x;
            YFromBottom = yFromBottom;
            Width = width;
            Height = height;
            Flip = flip;
        }

        public float X { get; }

        public float YFromBottom { get; }

        public float Width { get; }

        public float Height { get; }

        public bool Flip { get; }
    }

    /// <summary>
    /// A picture moving over a trail event's map now (a cloud, a balloon, a butterfly): its middle from the map's left and bottom, its size
    /// in the map's pixels, its turn (degrees, clockwise) and its opacity.
    /// </summary>
    public readonly struct TrailPose
    {
        public TrailPose(float x, float y, float width, float height, float degrees, float alpha)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
            Degrees = degrees;
            Alpha = alpha;
        }

        public float X { get; }

        /// <summary>The middle's height from the map's bottom.</summary>
        public float Y { get; }

        public float Width { get; }

        public float Height { get; }

        public float Degrees { get; }

        public float Alpha { get; }
    }

    /// <summary>
    /// A trail event's map: its pixels, the tiles one under the other from the top (their Decor pictures' names, made once), the logo's
    /// size (the header is laid out round it) and the stops in play order, the grand one last. A page draws it across its width.
    /// </summary>
    public sealed class TrailMap
    {
        public TrailMap(float width, float height, IReadOnlyList<string> tiles, (int Width, int Height) logoSize, IReadOnlyList<TrailSpot> stops)
        {
            if (tiles.Count == 0 || stops.Count == 0)
            {
                throw new ArgumentException("A map has tiles and stops.", nameof(tiles));
            }

            Width = width;
            Height = height;
            Tiles = tiles;
            TileHeight = height / tiles.Count;
            LogoSize = logoSize;
            Stops = stops;
        }

        public float Width { get; }

        public float Height { get; }

        public IReadOnlyList<string> Tiles { get; }

        public float TileHeight { get; }

        public (int Width, int Height) LogoSize { get; }

        public IReadOnlyList<TrailSpot> Stops { get; }

        /// <summary>The grand stop's index.</summary>
        public int Last => Stops.Count - 1;
    }

    /// <summary>
    /// A trail event's page (Heart Week's of 2026-12-15 first, after the owner's word: "everything should move slowly and smoothly; at the top
    /// the logo and the progress bar, the wins to the next chest, and at the bar's end the main chest; a Level button with the number"; Egg
    /// Trail's next), laid out and moved engine-free over any map (<see cref="TrailMap"/>): the header, the bar, the Level button, the view
    /// scrolled up the map, the stops' and tiles' places, the bar's fill and the glide to the next stop. The playtest's <c>TrailScreen</c>
    /// draws it; what is an event's own is in its look (<see cref="HeartWeekLook"/>).
    /// </summary>
    public static class TrailLook
    {
        /// <summary>
        /// The header's and the bottom's sizes in reference units: as Slingshot+'s header (the info button at the left, the close
        /// at the right, the logo between them, the timer on a pill at its foot), then the bar with its plaque, the test button
        /// under it at the right, and the Level button on the page's bottom.
        /// </summary>
        public const float HeaderSide = 24f, HeaderTop = 12f, ButtonSize = 112f, LogoHeight = 230f, LogoGap = 16f, TimerWidth = 230f,
            TimerHeight = 56f, TimerOverLogo = 0.08f, BarSide = 30f, BarHeight = 150f, BarGap = 6f, TestWidthShare = 0.34f,
            TestHeight = 72f, LevelWidth = 560f, LevelHeight = 150f, LevelBottom = 44f;

        /// <summary>Where the next stop stands on the page when it opens: this share of the way from the bar's foot to the Level button.</summary>
        public const float FocusShare = 0.5f;

        /// <summary>
        /// The page's regions over <paramref name="map"/> on <paramref name="screen"/> (its safe area <paramref name="safe"/>,
        /// <paramref name="u"/> a reference unit): the map across the screen's width (its scale, screen pixels a map pixel), the header, the
        /// bar with room for its plaque over it, the test button, the Level button.
        /// </summary>
        public static TrailRegions Page(TrailMap map, Box screen, Box safe, float u)
        {
            float top = safe.Top + (HeaderTop * u), side = HeaderSide * u, button = ButtonSize * u;
            var info = new Box(safe.Left + side, top, safe.Left + side + button, top + button);
            var close = new Box(safe.Right - side - button, top, safe.Right - side, top + button);
            float aspect = map.LogoSize.Width / (float)map.LogoSize.Height;
            float room = close.Left - info.Right - (2f * LogoGap * u);
            float logoH = Math.Min(LogoHeight * u, room / aspect), logoW = logoH * aspect;
            float logoTop = safe.Top + (Math.Max(0f, HeaderTop - 4f) * u);
            var logo = new Box(safe.CenterX - (logoW / 2f), logoTop, safe.CenterX + (logoW / 2f), logoTop + logoH);
            float timerTop = logo.Bottom - (logoH * TimerOverLogo);
            var timer = new Box(safe.CenterX - (TimerWidth * u / 2f), timerTop, safe.CenterX + (TimerWidth * u / 2f), timerTop + (TimerHeight * u));
            float barH = BarHeight * u;
            float barTop = timer.Bottom + (BarGap * u) + (ProgressBarLook.PlaqueRise * barH);
            var bar = new Box(safe.Left + (BarSide * u), barTop, safe.Right - (BarSide * u), barTop + barH);
            // Clear of the bar's pictures, which take taps.
            float testTop = bar.Bottom + (36f * u);
            var test = new Box(safe.Right - side - (safe.Width * TestWidthShare), testTop, safe.Right - side, testTop + (TestHeight * u));
            float levelW = Math.Min(LevelWidth * u, safe.Width * 0.7f), levelH = LevelHeight * u;
            float levelBottom = safe.Bottom - (LevelBottom * u);
            var level = new Box(safe.CenterX - (levelW / 2f), levelBottom - levelH, safe.CenterX + (levelW / 2f), levelBottom);
            float scale = screen.Width / map.Width;
            return new TrailRegions(map, screen, safe, info, close, logo, timer, bar, test, level, scale);
        }

        /// <summary>The map pixels the grand stop's box keeps clear of the map's taps' top edge at the highest view.</summary>
        public const float TopClear = 24f;

        /// <summary>
        /// How far (map pixels) the view rises past the map's top: just enough for the grand stop, which stands near the map's
        /// top, to come out from under the header and the bar into the map's taps (<see cref="MapArea"/>), with
        /// <see cref="TopClear"/> to spare. The sky above the map continues its top edge.
        /// </summary>
        public static float Overshoot(TrailRegions r)
        {
            TrailSpot grand = r.Map.Stops[r.Map.Last];
            float fromTop = r.Map.Height - grand.YFromBottom - (grand.Height / 2f);
            float under = (MapArea(r).Top - r.Screen.Top) / r.Scale;
            return Math.Max(0f, under + TopClear - fromTop);
        }

        /// <summary>
        /// The highest view: the map's height (from its bottom) at the screen's bottom when the map's top meets the screen's top,
        /// plus the <see cref="Overshoot"/> that brings the grand stop clear of the header.
        /// </summary>
        public static float MaxView(TrailRegions r) => Math.Max(0f, r.Map.Height - (r.Screen.Height / r.Scale) + Overshoot(r));

        /// <summary>A view kept on the map: 0 (its bottom on the screen's bottom) to <see cref="MaxView"/> (a little past its top).</summary>
        public static float Clamp(TrailRegions r, float view) => Math.Max(0f, Math.Min(MaxView(r), view));

        /// <summary>The screen's y of the map's height <paramref name="yFromBottom"/> with the view at <paramref name="view"/>.</summary>
        public static float ScreenY(TrailRegions r, float view, float yFromBottom) => r.Screen.Bottom - ((yFromBottom - view) * r.Scale);

        /// <summary>The screen's x of the map's <paramref name="x"/>.</summary>
        public static float ScreenX(TrailRegions r, float x) => r.Screen.Left + (x * r.Scale);

        /// <summary>The view that puts stop <paramref name="stop"/> at <see cref="FocusShare"/> between the bar and the Level button.</summary>
        public static float Focus(TrailRegions r, int stop)
        {
            TrailSpot spot = r.Map.Stops[Math.Max(0, Math.Min(r.Map.Last, stop))];
            float want = r.Bar.Bottom + ((r.Level.Top - r.Bar.Bottom) * FocusShare);
            return Clamp(r, spot.YFromBottom - ((r.Screen.Bottom - want) / r.Scale));
        }

        /// <summary>
        /// Where the map takes taps: the safe area between the test button's foot and the Level button's top (a stop scrolled
        /// under the header or the button is out of reach until it comes back).
        /// </summary>
        public static Box MapArea(TrailRegions r) => new Box(r.Safe.Left, Math.Max(r.Bar.Bottom, r.Test.Bottom), r.Safe.Right, r.Level.Top);

        /// <summary>Stop <paramref name="stop"/>'s box on the screen with the view at <paramref name="view"/>.</summary>
        public static Box StopBox(TrailRegions r, float view, int stop)
        {
            TrailSpot spot = r.Map.Stops[stop];
            return Box.FromCenter(ScreenX(r, spot.X), ScreenY(r, view, spot.YFromBottom), spot.Width * r.Scale, spot.Height * r.Scale);
        }

        /// <summary>The tile <paramref name="index"/>'s box (from the top) on the screen with the view at <paramref name="view"/>.</summary>
        public static Box TileBox(TrailRegions r, float view, int index)
        {
            float topFromBottom = r.Map.Height - (index * r.Map.TileHeight);
            float top = ScreenY(r, view, topFromBottom);
            return new Box(r.Screen.Left, top, r.Screen.Left + (r.Map.Width * r.Scale), top + (r.Map.TileHeight * r.Scale));
        }

        /// <summary>
        /// The glide of the view to the next stop after a win reached one: its wait from the page's coming back, and how long it takes (eased
        /// in and out). An event with a longer show at the stop waits longer.
        /// </summary>
        public const float GlideDelay = 1.5f, GlideSeconds = 1.3f;

        /// <summary>The bar's fill growing after a win: its wait as the page comes back, and how long it takes.</summary>
        public const float FillDelay = 0.35f, FillSeconds = 0.8f;

        /// <summary>A share of the way <paramref name="seconds"/> into a motion of <paramref name="length"/> seconds after <paramref name="delay"/>, eased in and out.</summary>
        public static float Ease(float seconds, float delay, float length)
        {
            float t = Math.Max(0f, Math.Min(1f, (seconds - delay) / Math.Max(0.001f, length)));
            return t * t * (3f - (2f * t));
        }

        /// <summary>What a stop holds as its tooltip shows it: the coins, then the charges (Return, Shuffle, Extra Slot, Bloom Burst).</summary>
        public static IReadOnlyList<HeartWeekPrize> Prizes(MakeoverChest chest)
        {
            var prizes = new List<HeartWeekPrize>();
            if (chest.Coins > 0)
            {
                prizes.Add(HeartWeekPrize.OfCoins(chest.Coins));
            }

            void Add(string booster, int charges)
            {
                if (charges > 0)
                {
                    prizes.Add(HeartWeekPrize.OfBooster(booster, charges));
                }
            }

            Add("return", chest.Boosters.Return);
            Add("shuffle", chest.Boosters.Shuffle);
            Add("extra_slot", chest.Boosters.ExtraSlot);
            Add("bloom_burst", chest.Boosters.BloomBurst);
            return prizes;
        }
    }

    /// <summary>A trail event's page on the screen (<see cref="TrailLook.Page"/>) with the map it was laid out over.</summary>
    public sealed class TrailRegions
    {
        public TrailRegions(TrailMap map, Box screen, Box safe, Box info, Box close, Box logo, Box timer, Box bar, Box test, Box level, float scale)
        {
            Map = map;
            Screen = screen;
            Safe = safe;
            Info = info;
            Close = close;
            Logo = logo;
            Timer = timer;
            Bar = bar;
            Test = test;
            Level = level;
            Scale = scale;
        }

        public TrailMap Map { get; }

        public Box Screen { get; }

        public Box Safe { get; }

        public Box Info { get; }

        public Box Close { get; }

        public Box Logo { get; }

        public Box Timer { get; }

        /// <summary>The progress bar's checkpoints' row (its plaque rises over it).</summary>
        public Box Bar { get; }

        public Box Test { get; }

        /// <summary>The Level button.</summary>
        public Box Level { get; }

        /// <summary>Screen pixels a map pixel.</summary>
        public float Scale { get; }
    }
}
