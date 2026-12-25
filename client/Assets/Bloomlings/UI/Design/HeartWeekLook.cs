using System;
using System.Collections.Generic;
using System.Globalization;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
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
        public static readonly IReadOnlyList<TrailSpot> Chests = new[]
        {
            new TrailSpot(511.5f, 507f, 225f, 182f, false),
            new TrailSpot(278f, 1373.5f, 204f, 165f, false),
            new TrailSpot(733f, 2238.5f, 204f, 165f, true),
            new TrailSpot(652f, 3198.5f, 204f, 165f, true),
            new TrailSpot(286f, 4183.5f, 204f, 165f, false),
            new TrailSpot(731f, 5198.5f, 204f, 165f, true),
            new TrailSpot(360f, 6123.5f, 204f, 165f, false),
            new TrailSpot(751f, 7053.5f, 204f, 165f, true),
            new TrailSpot(310f, 8128.5f, 204f, 165f, false),
            new TrailSpot(540f, 9157.5f, 354f, 265f, false),
        };

        /// <summary>The chests on the map, the grand chest the last.</summary>
        public static int ChestCount => Chests.Count;

        /// <summary>Tile <paramref name="index"/> from the top (0–3): its Decor picture.</summary>
        public static string Tile(int index) => "heartweek-map-" + (index + 1).ToString(CultureInfo.InvariantCulture) + ".jpg";

        /// <summary>Cloud picture <paramref name="index"/> (0–4).</summary>
        public static string Cloud(int index) => "heartweek-cloud-" + (index + 1).ToString(CultureInfo.InvariantCulture);

        /// <summary>The map as the shared page lays it out (<see cref="TrailLook"/>).</summary>
        public static readonly TrailMap Map = new TrailMap(Width, Height, new[] { Tile(0), Tile(1), Tile(2), Tile(3) }, LogoSize, Chests);
    }

    /// <summary>
    /// Heart Week's page (the owner's word of 2026-12-15, after Squeeze Pop's Rail Rush map: "background, chests, clouds to
    /// launch into flight, also the hot-air balloon and heart-shaped balloons; everything should move slowly and smoothly; the
    /// winged chest is the bubble icon; at the top the logo and the progress bar, the wins to the next chest, and at the bar's
    /// end the main chest; a red Level button with the number in a heart; a tap on a chest shows a tooltip with the prizes,
    /// any for now"), moved engine-free; the playtest's <c>HeartWeekEvent</c> draws it. Its page, view and glide are every trail event's
    /// (<see cref="TrailLook"/>, the names here thin calls over this map), its plan <see cref="TrailPlans.HeartWeek"/>; here are the
    /// chests' motion, the tooltip in its soft look and what moves over the map.
    /// </summary>
    public static class HeartWeekLook
    {
        /// <summary>When the season's window closes as the page shows it at <paramref name="localNow"/> (<see cref="TrailWindow.EndsAt"/>).</summary>
        public static DateTime EndsAt(DateTime localNow) => TrailPlans.HeartWeek.Window.EndsAt(localNow);

        /// <summary>
        /// Each chest's prizes (stand-ins until the owner decides, the owner's word of 2026-12-15: "any for now"): coins growing
        /// along the road and a booster's charge or two, the grand chest the most (<see cref="TrailPlans.Stop"/>).
        /// </summary>
        public static IReadOnlyList<HeartWeekPrize> Prizes(int chest, int chests) => TrailLook.Prizes(TrailPlans.Stop(chest, chests));

        /// <summary>The page's regions (<see cref="TrailLook.Page"/>) over Heart Week's map.</summary>
        public static TrailRegions Page(Box screen, Box safe, float u) => TrailLook.Page(HeartWeekMap.Map, screen, safe, u);

        /// <summary>The highest view (<see cref="TrailLook.MaxView"/>).</summary>
        public static float MaxView(TrailRegions r) => TrailLook.MaxView(r);

        /// <summary>The screen's y of the map's height <paramref name="yFromBottom"/> with the view at <paramref name="view"/>.</summary>
        public static float ScreenY(TrailRegions r, float view, float yFromBottom) => TrailLook.ScreenY(r, view, yFromBottom);

        /// <summary>The screen's x of the map's <paramref name="x"/>.</summary>
        public static float ScreenX(TrailRegions r, float x) => TrailLook.ScreenX(r, x);

        /// <summary>The view that puts chest <paramref name="chest"/> in the page's middle (<see cref="TrailLook.Focus"/>).</summary>
        public static float Focus(TrailRegions r, int chest) => TrailLook.Focus(r, chest);

        /// <summary>Where the map takes taps (<see cref="TrailLook.MapArea"/>).</summary>
        public static Box MapArea(TrailRegions r) => TrailLook.MapArea(r);

        /// <summary>Chest <paramref name="chest"/>'s box on the screen with the view at <paramref name="view"/>.</summary>
        public static Box ChestBox(TrailRegions r, float view, int chest) => TrailLook.StopBox(r, view, chest);

        /// <summary>The tile <paramref name="index"/>'s box (from the top) on the screen with the view at <paramref name="view"/>.</summary>
        public static Box TileBox(TrailRegions r, float view, int index) => TrailLook.TileBox(r, view, index);

        /// <summary>A share of a motion's way, eased in and out (<see cref="TrailLook.Ease"/>).</summary>
        public static float Ease(float seconds, float delay, float length) => TrailLook.Ease(seconds, delay, length);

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
        public static HeartWeekTipRegions Tip(TrailRegions r, Box chest, int prizes)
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
        public static TrailPose CloudAt(Cloud c, float seconds)
        {
            (int w, int h) = HeartWeekMap.CloudSizes[c.Picture % HeartWeekMap.CloudSizes.Count];
            float height = c.Width * h / w;
            float span = HeartWeekMap.Width + c.Width;
            float along = Wrap((c.Start * span) + (Math.Abs(c.Speed) * seconds), span);
            float left = c.Speed >= 0f ? -c.Width + along : HeartWeekMap.Width - along;
            float bob = 6f * (float)Math.Sin((seconds * 0.35f) + (c.Start * 6.283f));
            return new TrailPose(left + (c.Width / 2f), c.Y + bob, c.Width, height, 0f, c.Alpha);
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
        public static TrailPose BalloonAt(Rise b, int index, float seconds)
        {
            float range = Math.Max(1f, b.High - b.Low);
            float y = b.Low + Wrap((b.Start * range) + (b.Speed * seconds), range);
            float phase = index * 2.1f;
            float sway = (float)Math.Sin((seconds * 0.21f) + phase);
            float alpha = Math.Max(0f, Math.Min(1f, Math.Min(y - b.Low, b.High - y) / BalloonFade));
            (int w, int h) = HeartWeekMap.BalloonSize;
            return new TrailPose(b.X + (55f * sway), y, b.Width, b.Width * h / w, 3f * (float)Math.Cos((seconds * 0.21f) + phase), alpha);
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
        public static TrailPose HeartsAt(int index, float seconds)
        {
            (float x, float y, float width) = Hearts[index];
            float phase = index * 1.7f;
            (int w, int h) = HeartWeekMap.HeartsSize;
            return new TrailPose(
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
