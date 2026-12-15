using System;
using System.Collections.Generic;
using System.Globalization;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// One chest's landing on Heart Week's map as the owner's <c>Checkpoints.json</c> gives it (2026-12-15): its middle from
    /// the map's left and bottom and its size in the map's pixels, mirrored when <see cref="Flip"/>.
    /// </summary>
    public readonly struct HeartWeekSpot
    {
        public HeartWeekSpot(float x, float yFromBottom, float width, float height, bool flip)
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

    /// <summary>A prize in a chest: coins, or charges of a booster (its id: <c>return</c>, <c>shuffle</c>, <c>extra_slot</c>, <c>bloom_burst</c>).</summary>
    public readonly struct HeartWeekPrize
    {
        public HeartWeekPrize(string? booster, int amount)
        {
            Booster = booster;
            Amount = amount;
        }

        /// <summary>The booster's id, null for coins.</summary>
        public string? Booster { get; }

        public int Amount { get; }

        public bool Coins => Booster == null;

        public static HeartWeekPrize OfCoins(int amount) => new HeartWeekPrize(null, amount);

        public static HeartWeekPrize OfBooster(string id, int amount) => new HeartWeekPrize(id, amount);
    }

    /// <summary>
    /// A picture moving over Heart Week's map now: its middle from the map's left and bottom, its size in the map's pixels, its
    /// turn (degrees, clockwise) and its opacity.
    /// </summary>
    public readonly struct HeartWeekPose
    {
        public HeartWeekPose(float x, float y, float width, float height, float degrees, float alpha)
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
    /// Heart Week's map (the owner's pictures of 2026-12-15, <c>tools/heartweek/</c>): four 1080 × 2400 tiles one under the
    /// other, a pink road winding up through ten landings, a chest on each (the grand chest under the arch at the top), the
    /// start at the bottom of the fourth. Everything is in the map's pixels; a page draws it across its width.
    /// </summary>
    public static class HeartWeekMap
    {
        public const float Width = 1080f, Height = 9600f, TileHeight = 2400f;

        public const int Tiles = 4;

        /// <summary>The Decor pictures: the chests, the logo, the hot-air balloon, the heart balloons and Home's bubble (the winged chest).</summary>
        public const string Chest = "heartweek-chest", GrandChest = "heartweek-grand-chest", Logo = "heartweek-logo",
            Balloon = "heartweek-balloon", Hearts = "heartweek-hearts", Bubble = "bubble-heartweek";

        /// <summary>The pictures' sizes as delivered (the logo, the balloons and the bubble as made by <c>tools/heartweek/prepare.py</c>).</summary>
        public static readonly (int Width, int Height) ChestSize = (563, 456), GrandChestSize = (923, 691), LogoSize = (1200, 348),
            BalloonSize = (452, 640), HeartsSize = (492, 640);

        /// <summary>The clouds' sizes as delivered (<c>heartweek-cloud-1..5</c>).</summary>
        public static readonly IReadOnlyList<(int Width, int Height)> CloudSizes = new[] { (552, 257), (694, 135), (446, 341), (693, 305), (702, 266) };

        /// <summary>
        /// The chests' landings in play order, the grand chest last (<c>Checkpoints.json</c>: centerX, centerYFromBottom,
        /// width, height, flipX).
        /// </summary>
        public static readonly IReadOnlyList<HeartWeekSpot> Chests = new[]
        {
            new HeartWeekSpot(511.5f, 507f, 225f, 182f, false),
            new HeartWeekSpot(278f, 1373.5f, 204f, 165f, false),
            new HeartWeekSpot(733f, 2238.5f, 204f, 165f, true),
            new HeartWeekSpot(652f, 3198.5f, 204f, 165f, true),
            new HeartWeekSpot(286f, 4183.5f, 204f, 165f, false),
            new HeartWeekSpot(731f, 5198.5f, 204f, 165f, true),
            new HeartWeekSpot(360f, 6123.5f, 204f, 165f, false),
            new HeartWeekSpot(751f, 7053.5f, 204f, 165f, true),
            new HeartWeekSpot(310f, 8128.5f, 204f, 165f, false),
            new HeartWeekSpot(540f, 9157.5f, 354f, 265f, false),
        };

        /// <summary>The chests on the map, the grand chest the last.</summary>
        public static int ChestCount => Chests.Count;

        /// <summary>Tile <paramref name="index"/> from the top (0–3): its Decor picture.</summary>
        public static string Tile(int index) => "heartweek-map-" + (index + 1).ToString(CultureInfo.InvariantCulture) + ".jpg";

        /// <summary>Cloud picture <paramref name="index"/> (0–4).</summary>
        public static string Cloud(int index) => "heartweek-cloud-" + (index + 1).ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Heart Week's trail (the owner's word of 2026-12-15: "we divide the number of levels by the checkpoints"): the season's
    /// levels played one after another, the chests reached at even shares of them (the k-th of n chests after
    /// round(k · levels / n) wins, half away from zero), the last chest the grand one after the last level. Engine-free.
    /// </summary>
    public sealed class HeartWeekTrail
    {
        private readonly int[] _bounds;

        /// <summary>A trail of <paramref name="levels"/> levels and <paramref name="chests"/> chests (at least one level a chest).</summary>
        public HeartWeekTrail(int levels, int chests)
        {
            if (chests < 1)
            {
                throw new ArgumentException("A trail needs a chest.", nameof(chests));
            }

            if (levels < chests)
            {
                throw new ArgumentException("A trail needs at least one level a chest.", nameof(levels));
            }

            Levels = levels;
            Chests = chests;
            _bounds = new int[chests];
            for (int k = 0; k < chests; k++)
            {
                _bounds[k] = (int)Math.Round((k + 1) * (double)levels / chests, MidpointRounding.AwayFromZero);
            }
        }

        public int Levels { get; }

        public int Chests { get; }

        /// <summary>The wins that reach chest <paramref name="chest"/> (0-based).</summary>
        public int Bound(int chest) => _bounds[Math.Max(0, Math.Min(Chests - 1, chest))];

        /// <summary>The chests reached after <paramref name="wins"/> wins.</summary>
        public int Reached(int wins)
        {
            int reached = 0;
            while (reached < Chests && _bounds[reached] <= wins)
            {
                reached++;
            }

            return reached;
        }

        /// <summary>The wins toward the next chest and the wins it takes (the last chest's when every chest is reached).</summary>
        public (int Done, int Need) Toward(int wins)
        {
            int next = Math.Min(Reached(wins), Chests - 1);
            int start = next == 0 ? 0 : _bounds[next - 1];
            int need = _bounds[next] - start;
            return (Math.Max(0, Math.Min(need, wins - start)), need);
        }

        /// <summary>How far along: the chests reached plus the share of the way to the next (a checkpoint track's progress).</summary>
        public float Progress(int wins)
        {
            int reached = Reached(wins);
            if (reached >= Chests)
            {
                return Chests;
            }

            (int done, int need) = Toward(wins);
            return reached + (need > 0 ? done / (float)need : 0f);
        }

        /// <summary>The level the Level button plays after <paramref name="wins"/> wins (1-based; the last once all are won).</summary>
        public int NextLevel(int wins) => Math.Max(1, Math.Min(Levels, wins + 1));

        /// <summary>Whether every level is won.</summary>
        public bool Done(int wins) => wins >= Levels;
    }

    /// <summary>
    /// Heart Week's page (the owner's word of 2026-12-15, after Squeeze Pop's Rail Rush map: "background, chests, clouds to
    /// launch into flight, also the hot-air balloon and heart-shaped balloons; everything should move slowly and smoothly; the
    /// winged chest is the bubble icon; at the top the logo and the progress bar, the wins to the next chest, and at the bar's
    /// end the main chest; a red Level button with the number in a heart; a tap on a chest shows a tooltip with the prizes,
    /// any for now"), laid out and moved engine-free; the playtest's <c>HeartWeekScreen</c> draws it.
    /// </summary>
    public static class HeartWeekLook
    {
        /// <summary>The season's window (liveops plan 2027-02-07, §7: Friday 5 February to Monday 15 February 2027), local days.</summary>
        public static readonly DateTime Starts = new DateTime(2027, 2, 5), Ends = new DateTime(2027, 2, 16);

        /// <summary>
        /// When the season's window closes as the page shows it at <paramref name="localNow"/>: its end inside the window, else
        /// the playtest's stand-in, the next Monday's start (at least a day away), so the timer counts before the calendar.
        /// </summary>
        public static DateTime EndsAt(DateTime localNow)
        {
            if (localNow >= Starts && localNow < Ends)
            {
                return Ends;
            }

            DateTime day = localNow.Date.AddDays(1);
            while (day.DayOfWeek != DayOfWeek.Monday || (day - localNow).TotalDays < 1d)
            {
                day = day.AddDays(1);
            }

            return day;
        }

        /// <summary>
        /// Each chest's prizes (stand-ins until the owner decides, the owner's word of 2026-12-15: "any for now"): coins growing
        /// along the road and a booster's charge or two, the grand chest the most.
        /// </summary>
        public static IReadOnlyList<HeartWeekPrize> Prizes(int chest, int chests)
        {
            if (chest >= chests - 1)
            {
                return new[]
                {
                    HeartWeekPrize.OfCoins(500), HeartWeekPrize.OfBooster("return", 2), HeartWeekPrize.OfBooster("shuffle", 2),
                    HeartWeekPrize.OfBooster("extra_slot", 2), HeartWeekPrize.OfBooster("bloom_burst", 2),
                };
            }

            int coins = 50 + (25 * chest);
            string[] boosters = { "return", "shuffle", "extra_slot", "bloom_burst" };
            string booster = boosters[chest % boosters.Length];
            if (chest % 3 == 2)
            {
                return new[] { HeartWeekPrize.OfCoins(coins), HeartWeekPrize.OfBooster(booster, 1), HeartWeekPrize.OfBooster(boosters[(chest + 1) % boosters.Length], 1) };
            }

            return new[] { HeartWeekPrize.OfCoins(coins), HeartWeekPrize.OfBooster(booster, 1) };
        }

        /// <summary>
        /// The header's and the bottom's sizes in reference units: as Slingshot+'s header (the info button at the left, the close
        /// at the right, the logo between them, the timer on a pill at its foot), then the bar with its plaque, the test button
        /// under it at the right, and the red Level button on the page's bottom.
        /// </summary>
        public const float HeaderSide = 24f, HeaderTop = 12f, ButtonSize = 112f, LogoHeight = 230f, LogoGap = 16f, TimerWidth = 230f,
            TimerHeight = 56f, TimerOverLogo = 0.08f, BarSide = 30f, BarHeight = 150f, BarGap = 6f, TestWidthShare = 0.34f,
            TestHeight = 72f, LevelWidth = 560f, LevelHeight = 150f, LevelBottom = 44f;

        /// <summary>Where the next chest stands on the page when it opens: this share of the way from the bar's foot to the Level button.</summary>
        public const float FocusShare = 0.5f;

        /// <summary>
        /// The page's regions on <paramref name="screen"/> (its safe area <paramref name="safe"/>, <paramref name="u"/> a
        /// reference unit): the map across the screen's width (its scale, screen pixels a map pixel), the header, the bar with
        /// room for its plaque over it, the test button, the Level button.
        /// </summary>
        public static HeartWeekRegions Page(Box screen, Box safe, float u)
        {
            float top = safe.Top + (HeaderTop * u), side = HeaderSide * u, button = ButtonSize * u;
            var info = new Box(safe.Left + side, top, safe.Left + side + button, top + button);
            var close = new Box(safe.Right - side - button, top, safe.Right - side, top + button);
            float aspect = HeartWeekMap.LogoSize.Width / (float)HeartWeekMap.LogoSize.Height;
            float room = close.Left - info.Right - (2f * LogoGap * u);
            float logoH = Math.Min(LogoHeight * u, room / aspect), logoW = logoH * aspect;
            float logoTop = safe.Top + (Math.Max(0f, HeaderTop - 4f) * u);
            var logo = new Box(safe.CenterX - (logoW / 2f), logoTop, safe.CenterX + (logoW / 2f), logoTop + logoH);
            float timerTop = logo.Bottom - (logoH * TimerOverLogo);
            var timer = new Box(safe.CenterX - (TimerWidth * u / 2f), timerTop, safe.CenterX + (TimerWidth * u / 2f), timerTop + (TimerHeight * u));
            float barH = BarHeight * u;
            float barTop = timer.Bottom + (BarGap * u) + (ProgressBarLook.PlaqueRise * barH);
            var bar = new Box(safe.Left + (BarSide * u), barTop, safe.Right - (BarSide * u), barTop + barH);
            float testTop = bar.Bottom + (6f * u);
            var test = new Box(safe.Right - side - (safe.Width * TestWidthShare), testTop, safe.Right - side, testTop + (TestHeight * u));
            float levelW = Math.Min(LevelWidth * u, safe.Width * 0.7f), levelH = LevelHeight * u;
            float levelBottom = safe.Bottom - (LevelBottom * u);
            var level = new Box(safe.CenterX - (levelW / 2f), levelBottom - levelH, safe.CenterX + (levelW / 2f), levelBottom);
            float scale = screen.Width / HeartWeekMap.Width;
            return new HeartWeekRegions(screen, safe, info, close, logo, timer, bar, test, level, scale);
        }

        /// <summary>The map pixels the grand chest's box keeps clear of the map's taps' top edge at the highest view.</summary>
        public const float TopClear = 24f;

        /// <summary>
        /// How far (map pixels) the view rises past the map's top: just enough for the grand chest, which stands near the map's
        /// top, to come out from under the header and the bar into the map's taps (<see cref="MapArea"/>), with
        /// <see cref="TopClear"/> to spare. The sky above the map continues its top edge.
        /// </summary>
        public static float Overshoot(HeartWeekRegions r)
        {
            HeartWeekSpot grand = HeartWeekMap.Chests[HeartWeekMap.ChestCount - 1];
            float fromTop = HeartWeekMap.Height - grand.YFromBottom - (grand.Height / 2f);
            float under = (MapArea(r).Top - r.Screen.Top) / r.Scale;
            return Math.Max(0f, under + TopClear - fromTop);
        }

        /// <summary>
        /// The highest view: the map's height (from its bottom) at the screen's bottom when the map's top meets the screen's top,
        /// plus the <see cref="Overshoot"/> that brings the grand chest clear of the header.
        /// </summary>
        public static float MaxView(HeartWeekRegions r) => Math.Max(0f, HeartWeekMap.Height - (r.Screen.Height / r.Scale) + Overshoot(r));

        /// <summary>A view kept on the map: 0 (its bottom on the screen's bottom) to <see cref="MaxView"/> (a little past its top).</summary>
        public static float Clamp(HeartWeekRegions r, float view) => Math.Max(0f, Math.Min(MaxView(r), view));

        /// <summary>The screen's y of the map's height <paramref name="yFromBottom"/> with the view at <paramref name="view"/>.</summary>
        public static float ScreenY(HeartWeekRegions r, float view, float yFromBottom) => r.Screen.Bottom - ((yFromBottom - view) * r.Scale);

        /// <summary>The screen's x of the map's <paramref name="x"/>.</summary>
        public static float ScreenX(HeartWeekRegions r, float x) => r.Screen.Left + (x * r.Scale);

        /// <summary>The view that puts chest <paramref name="chest"/> at <see cref="FocusShare"/> between the bar and the Level button.</summary>
        public static float Focus(HeartWeekRegions r, int chest)
        {
            HeartWeekSpot spot = HeartWeekMap.Chests[Math.Max(0, Math.Min(HeartWeekMap.ChestCount - 1, chest))];
            float want = r.Bar.Bottom + ((r.Level.Top - r.Bar.Bottom) * FocusShare);
            return Clamp(r, spot.YFromBottom - ((r.Screen.Bottom - want) / r.Scale));
        }

        /// <summary>
        /// Where the map takes taps: the safe area between the test button's foot and the Level button's top (a chest scrolled
        /// under the header or the button is out of reach until it comes back).
        /// </summary>
        public static Box MapArea(HeartWeekRegions r) => new Box(r.Safe.Left, Math.Max(r.Bar.Bottom, r.Test.Bottom), r.Safe.Right, r.Level.Top);

        /// <summary>Chest <paramref name="chest"/>'s box on the screen with the view at <paramref name="view"/>.</summary>
        public static Box ChestBox(HeartWeekRegions r, float view, int chest)
        {
            HeartWeekSpot spot = HeartWeekMap.Chests[chest];
            return Box.FromCenter(ScreenX(r, spot.X), ScreenY(r, view, spot.YFromBottom), spot.Width * r.Scale, spot.Height * r.Scale);
        }

        /// <summary>The tile <paramref name="index"/>'s box (from the top) on the screen with the view at <paramref name="view"/>.</summary>
        public static Box TileBox(HeartWeekRegions r, float view, int index)
        {
            float topFromBottom = HeartWeekMap.Height - (index * HeartWeekMap.TileHeight);
            float top = ScreenY(r, view, topFromBottom);
            return new Box(r.Screen.Left, top, r.Screen.Left + (HeartWeekMap.Width * r.Scale), top + (HeartWeekMap.TileHeight * r.Scale));
        }

        /// <summary>The glide of the view to the next chest after a win reached one: its wait, and how long it takes (eased in and out).</summary>
        public const float GlideDelay = 1.5f, GlideSeconds = 1.3f;

        /// <summary>The bar's fill growing after a win: its wait as the page comes back, and how long it takes.</summary>
        public const float FillDelay = 0.35f, FillSeconds = 0.8f;

        /// <summary>A share of the way <paramref name="seconds"/> into a motion of <paramref name="length"/> seconds after <paramref name="delay"/>, eased in and out.</summary>
        public static float Ease(float seconds, float delay, float length)
        {
            float t = Math.Max(0f, Math.Min(1f, (seconds - delay) / Math.Max(0.001f, length)));
            return t * t * (3f - (2f * t));
        }

        /// <summary>The next chest's hop: one gentle hop every this many seconds, this long.</summary>
        public const float HopEvery = 2.6f, HopSeconds = 0.5f;

        /// <summary>
        /// The next chest's motion <paramref name="seconds"/> into the page: its breath (<see cref="GardenLook.Breathe"/>), its
        /// hop as a share of its height (up is negative) and its glow's alpha (<see cref="GardenLook.Glow"/>).
        /// </summary>
        public static (float Scale, float Hop, float Glow) NextChest(float seconds)
        {
            float t = seconds % HopEvery;
            float hop = t < HopSeconds ? -0.08f * (float)Math.Sin(Math.PI * t / HopSeconds) : 0f;
            return (GardenLook.Breathe(seconds), hop, GardenLook.Glow(seconds));
        }

        /// <summary>A chest reached on the page: its pop, <paramref name="since"/> seconds after (as the bar's, <see cref="CheckpointTrack.Pop"/>, a little longer).</summary>
        public static float ReachedPop(float since) => since < 0f || since >= 0.6f ? 1f : 1f + (0.22f * (float)Math.Sin(Math.PI * since / 0.6f));

        /// <summary>
        /// The tooltip of a chest at <paramref name="chest"/> on the screen holding <paramref name="prizes"/> prizes: the guides'
        /// parchment bubble over the chest with its tail on the chest's top (under it when the bar leaves no room above), the
        /// prizes as big icons in rows of three with their amounts under them, kept inside the safe area.
        /// </summary>
        public static HeartWeekTipRegions Tip(HeartWeekRegions r, Box chest, int prizes)
        {
            float w = r.Safe.Width;
            float pad = 0.035f * w, icon = 0.13f * w, gap = 0.04f * w, numH = 0.06f * w, rowGap = 0.012f * w, tail = 0.04f * w;
            int cols = Math.Max(1, Math.Min(3, prizes)), rows = Math.Max(1, (prizes + 2) / 3);
            float width = (2f * pad) + (cols * icon) + ((cols - 1) * gap);
            float height = (2f * pad) + (rows * (icon + numH)) + ((rows - 1) * rowGap);
            float left = Math.Max(r.Safe.Left + (0.03f * w), Math.Min(r.Safe.Right - (0.03f * w) - width, chest.CenterX - (width / 2f)));
            bool below = chest.Top - tail - height < r.Bar.Bottom + (0.02f * w);
            float top = below ? chest.Bottom + tail : chest.Top - tail - height;
            var bubble = new Box(left, top, left + width, top + height);
            float tailX = Math.Max(bubble.Left + (0.06f * w), Math.Min(bubble.Right - (0.06f * w), chest.CenterX));
            var icons = new Box[prizes];
            var texts = new Box[prizes];
            for (int i = 0; i < prizes; i++)
            {
                int row = i / 3, inRow = Math.Min(3, prizes - (row * 3)), col = i % 3;
                float rowWidth = (inRow * icon) + ((inRow - 1) * gap);
                float x = bubble.CenterX - (rowWidth / 2f) + (col * (icon + gap));
                float y = bubble.Top + pad + (row * (icon + numH + rowGap));
                icons[i] = new Box(x, y, x + icon, y + icon);
                texts[i] = new Box(x - (gap / 2f), y + icon, x + icon + (gap / 2f), y + icon + numH);
            }

            return new HeartWeekTipRegions(bubble, tailX, tail, below, icons, texts);
        }

        /// <summary>
        /// The tooltip's soft look (reference units; the owner's word of 2026-12-15, "the outline is quite thick, softer"): its
        /// corner radius, its thin rose line, and its faint shadow's drop and strength.
        /// </summary>
        public const float TipRadius = 26f, TipLine = 2.5f, TipShadowDrop = 7f, TipShadowAlpha = 0.16f;

        /// <summary>The tooltip's pop <paramref name="seconds"/> after it opened: its scale about the tail, from 0.85 to 1, eased.</summary>
        public static float TipPop(float seconds) => 0.85f + (0.15f * Ease(seconds, 0f, 0.18f));

        // ---- The map's motion (the owner: "everything should move slowly and smoothly") ----

        /// <summary>A cloud drifting across the map: its picture, its height from the map's bottom, its width, speed (map pixels a second, minus to the left), start (a share of its way) and opacity.</summary>
        public readonly struct Cloud
        {
            public Cloud(int picture, float y, float width, float speed, float start, float alpha)
            {
                Picture = picture;
                Y = y;
                Width = width;
                Speed = speed;
                Start = start;
                Alpha = alpha;
            }

            public int Picture { get; }

            public float Y { get; }

            public float Width { get; }

            public float Speed { get; }

            public float Start { get; }

            public float Alpha { get; }
        }

        /// <summary>The clouds, one band between each two landings and some more, drawn behind the chests (the owner's README).</summary>
        public static readonly IReadOnlyList<Cloud> Clouds = new[]
        {
            new Cloud(0, 250f, 460f, 11f, 0.10f, 0.95f),
            new Cloud(3, 980f, 520f, -9f, 0.55f, 0.92f),
            new Cloud(1, 1820f, 500f, 14f, 0.30f, 0.9f),
            new Cloud(2, 2700f, 380f, -12f, 0.80f, 0.92f),
            new Cloud(4, 3600f, 540f, 10f, 0.62f, 0.9f),
            new Cloud(0, 4500f, 430f, -13f, 0.20f, 0.92f),
            new Cloud(3, 5560f, 500f, 9f, 0.95f, 0.9f),
            new Cloud(1, 6450f, 470f, -15f, 0.40f, 0.9f),
            new Cloud(2, 7300f, 360f, 12f, 0.70f, 0.92f),
            new Cloud(4, 7900f, 520f, -10f, 0.05f, 0.9f),
            new Cloud(0, 8700f, 440f, 13f, 0.48f, 0.92f),
            new Cloud(3, 9450f, 560f, -8f, 0.85f, 0.95f),
        };

        /// <summary>
        /// Cloud <paramref name="c"/> <paramref name="seconds"/> into the page: drifting at its speed across the map's width and
        /// back in from the other side once wholly out.
        /// </summary>
        public static HeartWeekPose CloudAt(Cloud c, float seconds)
        {
            (int w, int h) = HeartWeekMap.CloudSizes[c.Picture % HeartWeekMap.CloudSizes.Count];
            float height = c.Width * h / w;
            float span = HeartWeekMap.Width + c.Width;
            float along = Wrap((c.Start * span) + (Math.Abs(c.Speed) * seconds), span);
            float left = c.Speed >= 0f ? -c.Width + along : HeartWeekMap.Width - along;
            float bob = 6f * (float)Math.Sin((seconds * 0.35f) + (c.Start * 6.283f));
            return new HeartWeekPose(left + (c.Width / 2f), c.Y + bob, c.Width, height, 0f, c.Alpha);
        }

        /// <summary>A hot-air balloon rising through a band of the map: the band's bottom and top, its middle's x, width, speed (map pixels a second) and start (a share of the band).</summary>
        public readonly struct Rise
        {
            public Rise(float low, float high, float x, float width, float speed, float start)
            {
                Low = low;
                High = high;
                X = x;
                Width = width;
                Speed = speed;
                Start = start;
            }

            public float Low { get; }

            public float High { get; }

            public float X { get; }

            public float Width { get; }

            public float Speed { get; }

            public float Start { get; }
        }

        /// <summary>The hot-air balloons, one rising through each third of the map, beside the road.</summary>
        public static readonly IReadOnlyList<Rise> Balloons = new[]
        {
            new Rise(250f, 3300f, 900f, 200f, 24f, 0.15f),
            new Rise(3350f, 6400f, 160f, 190f, 21f, 0.55f),
            new Rise(6500f, 9500f, 920f, 200f, 23f, 0.35f),
        };

        /// <summary>How far a balloon fades in at its band's bottom and out at its top (map pixels).</summary>
        public const float BalloonFade = 320f;

        /// <summary>
        /// Balloon <paramref name="b"/> <paramref name="seconds"/> into the page: rising slowly through its band, swaying from
        /// side to side and tilting with the sway, fading in at the bottom and out at the top before it starts again.
        /// </summary>
        public static HeartWeekPose BalloonAt(Rise b, int index, float seconds)
        {
            float range = Math.Max(1f, b.High - b.Low);
            float y = b.Low + Wrap((b.Start * range) + (b.Speed * seconds), range);
            float phase = index * 2.1f;
            float sway = (float)Math.Sin((seconds * 0.21f) + phase);
            float alpha = Math.Max(0f, Math.Min(1f, Math.Min(y - b.Low, b.High - y) / BalloonFade));
            (int w, int h) = HeartWeekMap.BalloonSize;
            return new HeartWeekPose(b.X + (55f * sway), y, b.Width, b.Width * h / w, 3f * (float)Math.Cos((seconds * 0.21f) + phase), alpha);
        }

        /// <summary>The heart balloons, a bunch floating beside the road in five places (their middles and widths, map pixels).</summary>
        public static readonly IReadOnlyList<(float X, float Y, float Width)> Hearts = new[]
        {
            (930f, 2420f, 150f),
            (120f, 3880f, 140f),
            (955f, 5420f, 150f),
            (110f, 7380f, 140f),
            (935f, 8520f, 150f),
        };

        /// <summary>
        /// Heart bunch <paramref name="index"/> <paramref name="seconds"/> into the page: bobbing gently up and down, drifting a
        /// little and rocking on its strings.
        /// </summary>
        public static HeartWeekPose HeartsAt(int index, float seconds)
        {
            (float x, float y, float width) = Hearts[index];
            float phase = index * 1.7f;
            (int w, int h) = HeartWeekMap.HeartsSize;
            return new HeartWeekPose(
                x + (8f * (float)Math.Sin((seconds * 0.5f) + phase)),
                y + (16f * (float)Math.Sin((seconds * 0.9f) + phase)),
                width,
                width * h / w,
                4f * (float)Math.Sin((seconds * 0.7f) + phase),
                1f);
        }

        private static float Wrap(float value, float span)
        {
            float r = value % span;
            return r < 0f ? r + span : r;
        }
    }

    /// <summary>Heart Week's page on the screen (<see cref="HeartWeekLook.Page"/>).</summary>
    public sealed class HeartWeekRegions
    {
        public HeartWeekRegions(Box screen, Box safe, Box info, Box close, Box logo, Box timer, Box bar, Box test, Box level, float scale)
        {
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

        public Box Screen { get; }

        public Box Safe { get; }

        public Box Info { get; }

        public Box Close { get; }

        public Box Logo { get; }

        public Box Timer { get; }

        /// <summary>The progress bar's checkpoints' row (its plaque rises over it).</summary>
        public Box Bar { get; }

        public Box Test { get; }

        /// <summary>The red Level button.</summary>
        public Box Level { get; }

        /// <summary>Screen pixels a map pixel.</summary>
        public float Scale { get; }
    }

    /// <summary>A chest's tooltip (<see cref="HeartWeekLook.Tip"/>): the bubble, its tail's middle and size, whether it hangs under the chest, and each prize's icon and amount.</summary>
    public sealed class HeartWeekTipRegions
    {
        public HeartWeekTipRegions(Box bubble, float tailX, float tail, bool below, IReadOnlyList<Box> icons, IReadOnlyList<Box> texts)
        {
            Bubble = bubble;
            TailX = tailX;
            Tail = tail;
            Below = below;
            Icons = icons;
            Texts = texts;
        }

        public Box Bubble { get; }

        public float TailX { get; }

        public float Tail { get; }

        public bool Below { get; }

        public IReadOnlyList<Box> Icons { get; }

        public IReadOnlyList<Box> Texts { get; }
    }
}
