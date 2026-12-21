using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The finale's chest screen (<see cref="MakeoverFinaleLook.Layout"/>): "Event Complete!" over the chest in its rays, "Tap to
    /// Open" under it; once open, the rewards in rows with their counts, the line asking for an avatar over the two avatars with
    /// their names, and Collect; the video's Skip at the top right.
    /// </summary>
    public sealed record MakeoverFinaleRegions(Box Title, Box Chest, float RaysRadius, Box Hint, Box[] Rewards, Box[] Counts, Box Pick,
        Box[] Avatars, Box[] Names, Box Collect, Box Skip);

    /// <summary>
    /// A makeover's finale video (Rooftop Romance's <c>rooftop-finale-001</c> on, 241 frames at 24 a second): its frames' picture
    /// names (<paramref name="Prefix"/> and the frame's number from 1 in three digits), their count and their rate.
    /// </summary>
    public sealed record MakeoverVideo(string Prefix, int Frames, float Fps)
    {
        /// <summary>The video's length (its frames at its rate).</summary>
        public float Seconds => Frames / Fps;

        /// <summary>A video frame's picture name (the prefix and <c>001</c> the first).</summary>
        public string FrameName(int index) =>
            Prefix + (Math.Max(0, Math.Min(Frames - 1, index)) + 1).ToString("000", System.Globalization.CultureInfo.InvariantCulture);

        /// <summary>
        /// A frame's backdrop (the prefix, <c>bg-</c> and the frame's number): the same frame small and blurred
        /// (<c>tools/makeover/finale_backdrops.py</c>), stretched round the video shown at the screen's width (<see cref="MakeoverFinaleLook.Fit"/>).
        /// </summary>
        public string BackdropName(int index) =>
            Prefix + "bg-" + (Math.Max(0, Math.Min(Frames - 1, index)) + 1).ToString("000", System.Globalization.CultureInfo.InvariantCulture);

        /// <summary>The frame due <paramref name="videoTime"/> seconds into the video (the first before it, the last after it).</summary>
        public int Frame(float videoTime) => Math.Max(0, Math.Min(Frames - 1, (int)Math.Floor(videoTime * Fps)));
    }

    /// <summary>
    /// A makeover's finale (the owner's Makeover_Finale.md of 2026-12-18, first with his video of the heroes' date on Rooftop
    /// Romance's done terrace, <see cref="RooftopFinaleLook"/>), engine-free: the moments of its sequence and the chest screen's
    /// layout; the video itself is the event's (<see cref="MakeoverVideo"/>). From the tap that bought the last step:
    /// the piece placed (0–1 s); the bar filling to the end, a gold glint along it and the grand chest growing to 120 % and back,
    /// still closed (1–2.5 s); the interface fading and the done scene zooming in by 4 % (2.5–4 s); black in 0.4 s, held 0.2 s,
    /// the video's first frame showing in 0.4 s (4–5 s); then the video with its sound, its Skip at the top right after 2 s. From
    /// the video's end (or Skip, or a missing video, the still with the heroes in its place): its last frame held 0.5 s, then
    /// blurred and darkened by 60 %, the closed chest coming on in the middle in 1 s with gold rays and "Event Complete!", then
    /// "Tap to Open" waiting for a tap anywhere. A tap shakes the chest and opens it (1.6 s); the rewards come out 0.2 s apart, the
    /// most valuable last (the coins, the boosters, then the two avatars to pick from), then Collect. After Collect the done
    /// scene comes back with back and Watch Again, which plays the video again (black, the video, back to the scene).
    /// </summary>
    public static class MakeoverFinaleLook
    {
        /// <summary>The sequence's moments in seconds from the tap that bought the last step (the owner's table).</summary>
        public const float PlaceEnd = 1f, FillEnd = 2.5f, HideEnd = 4f, VideoStart = 5f;

        /// <summary>The fill's run to the end (from <see cref="PlaceEnd"/>), the glint's sweep and the chest's pulse to 120 %.</summary>
        public const float FillSeconds = 0.9f, GlintAt = 1.5f, GlintSeconds = 0.6f, PulseAt = 1.95f, PulseSeconds = 0.55f, PulseScale = 1.2f;

        /// <summary>The interface's fade (from <see cref="FillEnd"/>) and the scene's zoom (to <see cref="HideEnd"/>).</summary>
        public const float UiFadeSeconds = 0.4f, Zoom = 0.04f;

        /// <summary>To black, held, then the video's first frame showing (from <see cref="HideEnd"/>), and Skip's delay into the video.</summary>
        public const float BlackIn = 0.4f, BlackHold = 0.2f, BlackOut = 0.4f, SkipAfter = 2f;

        /// <summary>From the video's end: its last frame held, the blur and the dark coming in, the chest coming on, and the dark's share.</summary>
        public const float FinalHold = 0.5f, BlurSeconds = 0.4f, EnterSeconds = 1f, Darken = 0.6f;

        /// <summary>From the tap on the chest: its shake, its burst, the first reward, the rewards' step and Collect after the last.</summary>
        public const float ShakeSeconds = 1f, BurstAt = 1.05f, BurstSeconds = 0.55f, FirstReward = 1.35f, RewardStep = 0.2f,
            RewardPop = 0.35f, CollectDelay = 0.35f;

        /// <summary>The chest screen fading back to the scene after Collect, and the video's to the scene after Watch Again.</summary>
        public const float BackSeconds = 0.5f;

        private static float Clamp01(float x) => x < 0f ? 0f : x > 1f ? 1f : x;

        private static float Smooth(float x)
        {
            x = Clamp01(x);
            return x * x * (3f - (2f * x));
        }

        // ---- The sequence, t seconds from the purchase ------------------------------------------------------------------------

        /// <summary>How far the bar's fill has run from where the last chapter stood to the end (0–1).</summary>
        public static float Fill(float t) => MakeoverLook.EaseOut(Clamp01((t - PlaceEnd) / FillSeconds));

        /// <summary>The gold glint's place along the bar (0 its start, 1 its end), or −1 when none sweeps.</summary>
        public static float Glint(float t) => t < GlintAt || t > GlintAt + GlintSeconds ? -1f : Smooth((t - GlintAt) / GlintSeconds);

        /// <summary>The grand chest's scale: to 120 % and back once, closed.</summary>
        public static float Pulse(float t)
        {
            float k = (t - PulseAt) / PulseSeconds;
            return k <= 0f || k >= 1f ? 1f : 1f + ((PulseScale - 1f) * (float)Math.Sin(k * Math.PI));
        }

        /// <summary>The interface's opacity: whole until the bar is full, then fading.</summary>
        public static float UiAlpha(float t) => 1f - Smooth((t - FillEnd) / UiFadeSeconds);

        /// <summary>The done scene's scale: easing in by <see cref="Zoom"/> from the fill's end to the black.</summary>
        public static float ZoomAt(float t) => 1f + (Zoom * Smooth((t - FillEnd) / (HideEnd - FillEnd)));

        /// <summary>The black over the page: in from <see cref="HideEnd"/>, held, then out over the video's first frame.</summary>
        public static float Black(float t)
        {
            float k = t - HideEnd;
            if (k <= 0f)
            {
                return 0f;
            }

            if (k < BlackIn)
            {
                return Smooth(k / BlackIn);
            }

            if (k < BlackIn + BlackHold)
            {
                return 1f;
            }

            return 1f - Smooth((k - BlackIn - BlackHold) / BlackOut);
        }

        /// <summary>Whether the video's first frame is up under the black (from the hold's end).</summary>
        public static bool VideoUp(float t) => t >= HideEnd + BlackIn + BlackHold;

        /// <summary>Watch Again's black (from its tap): in, held, then out over the first frame; the video plays from <see cref="WatchVideo"/>.</summary>
        public static float WatchBlack(float w) => Black(w + HideEnd);

        public static float WatchVideo => BlackIn + BlackHold + BlackOut;

        // ---- The chest, c seconds from the video's end ------------------------------------------------------------------------

        /// <summary>The blur's and the dark's share coming in after the last frame's hold.</summary>
        public static float Blur(float c) => Smooth((c - FinalHold) / BlurSeconds);

        /// <summary>When the chest starts coming on, and when "Tap to Open" waits.</summary>
        public static float EnterAt => FinalHold + BlurSeconds;

        public static float ReadyAt => EnterAt + EnterSeconds;

        /// <summary>The chest's (and its rays' and title's) coming on: its scale with a small overshoot, and its opacity.</summary>
        public static (float Scale, float Alpha) Enter(float c)
        {
            float k = Clamp01((c - EnterAt) / EnterSeconds);
            if (k <= 0f)
            {
                return (0f, 0f);
            }

            // Back-out ease: 0 → 1.08 → 1.
            const float s = 1.9f;
            float x = k - 1f;
            float scale = 1f + (x * x * (((s + 1f) * x) + s));
            return (Math.Max(0f, scale), Clamp01(k * 2.5f));
        }

        // ---- The opening, o seconds from the tap on the chest -----------------------------------------------------------------

        /// <summary>The chest's shake: its tilt in degrees, quicker and wider toward the burst, none after it.</summary>
        public static float Shake(float o)
        {
            if (o <= 0f || o >= ShakeSeconds)
            {
                return 0f;
            }

            float k = o / ShakeSeconds;
            return (float)Math.Sin(o * Math.PI * 2 * (4f + (4f * k))) * (4f + (8f * k));
        }

        /// <summary>The chest's burst: it swells and fades away, the light flashing out of it.</summary>
        public static (float Scale, float Alpha, float Flash) Burst(float o)
        {
            if (o < BurstAt)
            {
                return (1f + (0.06f * Smooth(o / ShakeSeconds)), 1f, 0f);
            }

            float k = Clamp01((o - BurstAt) / BurstSeconds);
            float flash = k < 0.25f ? k / 0.25f : 1f - ((k - 0.25f) / 0.75f);
            return (1.06f + (0.4f * MakeoverLook.EaseOut(k)), 1f - Smooth(k * 1.4f), Clamp01(flash));
        }

        /// <summary>When reward <paramref name="index"/> comes out, and how far its pop has gone (0 before, 1 landed).</summary>
        public static float RewardAt(int index) => FirstReward + (index * RewardStep);

        public static float RewardIn(int index, float o) => Clamp01((o - RewardAt(index)) / RewardPop);

        /// <summary>When Collect shows after <paramref name="rewards"/> rewards (the avatars counting as one, the last).</summary>
        public static float CollectAt(int rewards) => RewardAt(Math.Max(0, rewards - 1)) + RewardPop + CollectDelay;

        /// <summary>A reward's pop: from the chest's middle to its place, growing with a small overshoot.</summary>
        public static float RewardScale(float k)
        {
            if (k <= 0f)
            {
                return 0f;
            }

            const float s = 2.2f;
            float x = Clamp01(k) - 1f;
            return 1f + (x * x * (((s + 1f) * x) + s));
        }

        // ---- The rewards ------------------------------------------------------------------------------------------------------

        /// <summary>
        /// A chest's rewards in the order they come out, the most valuable last (the owner's), by the game's own prices: the coins,
        /// then each booster's charges (Shuffle, Extra Slot, Return, Bloom Burst, the dearest a charge), and (as one reward, the last)
        /// the avatars to pick from; a reward of none is left out.
        /// </summary>
        public static IReadOnlyList<HeartWeekPrize> Rewards(MakeoverChest chest)
        {
            var list = new List<HeartWeekPrize>();
            void Booster(string id, int n)
            {
                if (n > 0)
                {
                    list.Add(HeartWeekPrize.OfBooster(id, n));
                }
            }

            if (chest.Coins > 0)
            {
                list.Add(HeartWeekPrize.OfCoins(chest.Coins));
            }

            Booster("shuffle", chest.Boosters.Shuffle);
            Booster("extra_slot", chest.Boosters.ExtraSlot);
            Booster("return", chest.Boosters.Return);
            Booster("bloom_burst", chest.Boosters.BloomBurst);
            return list;
        }

        /// <summary>The rewards to come out, the avatars counting as one more when the chest has any.</summary>
        public static int Count(MakeoverChest chest) => Rewards(chest).Count + (chest.Avatars.Count > 0 ? 1 : 0);

        // ---- The layout -------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Sizes in reference units: the title's height and its gap under the safe top, the chest's size and its middle's lift over
        /// the screen's, the rays' radius, the hint's height, a reward's tile, its gap and the rewards a row, the pick line, an
        /// avatar's tile, its gap and its name's line, Collect, and Skip's pill.
        /// </summary>
        public const float TitleHeight = 150f, TitleTop = 170f, ChestSize = 560f, ChestLift = 60f, RaysRadius = 640f, HintHeight = 86f,
            RewardTile = 210f, RewardGap = 44f, RewardsARow = 3, PickHeight = 70f, AvatarTile = 270f, AvatarGap = 70f, NameHeight = 56f,
            CollectWidth = 520f, CollectHeight = 140f, SkipWidth = 230f, SkipHeight = 96f, Side = 40f, Gap = 30f;

        /// <summary>
        /// The chest screen on <paramref name="screen"/> (its safe area <paramref name="safe"/>, <paramref name="u"/> px a reference
        /// unit) for <paramref name="rewards"/> rewards and <paramref name="avatars"/> avatars: the title under the safe top, the
        /// chest a little over the middle with the hint under it; once open the rewards in rows of three under the title, the pick
        /// line, the avatars side by side with their names and Collect under them; everything scaled down together when the
        /// screen is short.
        /// </summary>
        public static MakeoverFinaleRegions Layout(Box screen, Box safe, float u, int rewards, int avatars)
        {
            float side = Side * u;
            float k = 1f;
            int rows = (rewards + (int)RewardsARow - 1) / (int)RewardsARow;
            // The opened screen's column: the title, the rewards, the pick, the avatars and their names, and Collect.
            float column = TitleTop + TitleHeight + Gap + (rows * RewardTile) + (Math.Max(0, rows - 1) * RewardGap) + (2f * Gap) + PickHeight
                + Gap + (avatars > 0 ? AvatarTile + NameHeight + Gap : 0f) + Gap + CollectHeight + Gap;
            if (column * u > safe.Height)
            {
                k = safe.Height / (column * u);
            }

            float v = u * k;
            float top = safe.Top + (TitleTop * v);
            Box title = Box.FromCenter(safe.CenterX, top + (TitleHeight * v / 2f), safe.Width - (2f * side), TitleHeight * v);
            float chestSize = Math.Min(ChestSize * v, safe.Width - (2f * side));
            Box chest = Box.FromCenter(safe.CenterX, safe.CenterY - (ChestLift * v), chestSize, chestSize);
            Box hint = Box.FromCenter(safe.CenterX, chest.Bottom + (Gap * v) + (HintHeight * v / 2f), safe.Width - (2f * side), HintHeight * v);

            var tiles = new Box[rewards];
            var counts = new Box[rewards];
            float y = title.Bottom + (Gap * v);
            float tile = RewardTile * v, gap = RewardGap * v;
            for (int row = 0; row < rows; row++)
            {
                int first = row * (int)RewardsARow;
                int n = Math.Min((int)RewardsARow, rewards - first);
                float width = (n * tile) + ((n - 1) * gap);
                float x = safe.CenterX - (width / 2f);
                for (int i = 0; i < n; i++)
                {
                    var box = new Box(x + (i * (tile + gap)), y, x + (i * (tile + gap)) + tile, y + tile);
                    tiles[first + i] = box;
                    counts[first + i] = new Box(box.Left - (gap * 0.4f), box.Bottom - (tile * 0.3f), box.Right + (gap * 0.4f), box.Bottom + (tile * 0.06f));
                }

                y += tile + (row < rows - 1 ? gap : 0f);
            }

            y += 2f * Gap * v;
            var pick = new Box(safe.Left + side, y, safe.Right - side, y + (PickHeight * v));
            y = pick.Bottom + (Gap * v);
            var avatarBoxes = new Box[avatars];
            var names = new Box[avatars];
            if (avatars > 0)
            {
                float at = AvatarTile * v, ag = AvatarGap * v;
                float width = (avatars * at) + ((avatars - 1) * ag);
                float x = safe.CenterX - (width / 2f);
                for (int i = 0; i < avatars; i++)
                {
                    avatarBoxes[i] = new Box(x + (i * (at + ag)), y, x + (i * (at + ag)) + at, y + at);
                    names[i] = new Box(avatarBoxes[i].Left - (ag * 0.45f), avatarBoxes[i].Bottom + (8f * v), avatarBoxes[i].Right + (ag * 0.45f), avatarBoxes[i].Bottom + (8f * v) + (NameHeight * v));
                }

                y = names[0].Bottom + (Gap * v);
            }

            Box collect = Box.FromCenter(safe.CenterX, y + (Gap * v) + (CollectHeight * v / 2f), CollectWidth * v, CollectHeight * v);
            float skipTop = safe.Top + (24f * u);
            var skip = new Box(safe.Right - side - (SkipWidth * u), skipTop, safe.Right - side, skipTop + (SkipHeight * u));
            return new MakeoverFinaleRegions(title, chest, RaysRadius * v, hint, tiles, counts, pick, avatarBoxes, names, collect, skip);
        }

        /// <summary>
        /// The video's box on the page: the frame covering <paramref name="screen"/> about its middle (its aspect is the scene's, so a
        /// phone loses a sliver at its sides), as the scene covers it.
        /// </summary>
        public static Box Cover(Box screen, int width, int height)
        {
            float k = Math.Max(screen.Width / Math.Max(1, width), screen.Height / Math.Max(1, height));
            return Box.FromCenter(screen.CenterX, screen.CenterY, width * k, height * k);
        }

        /// <summary>
        /// The video's box (the owner's word of 2026-12-21: "full width without zooming; then darken the top, so it is not much seen
        /// that it is cut to the screen"): the whole frame in the screen about its middle, as wide as the screen on a phone (a 9:16
        /// video on a taller phone leaves a band above and under it), never cut. Round it the same frame blurred
        /// (<see cref="MakeoverVideo.BackdropName"/>) covers the screen darkened by <see cref="BackdropDarken"/>, and the video's
        /// edges facing a band fade into it over <see cref="FeatherShare"/> of its size.
        /// </summary>
        public static Box Fit(Box screen, int width, int height)
        {
            float k = Math.Min(screen.Width / Math.Max(1, width), screen.Height / Math.Max(1, height));
            return Box.FromCenter(screen.CenterX, screen.CenterY, width * k, height * k);
        }

        /// <summary>How dark the blurred backdrop round the video is (the black's alpha over it).</summary>
        public const float BackdropDarken = 0.45f;

        /// <summary>The further shade at the screen's top and bottom edge, fading out toward the video (the owner: "darken the top").</summary>
        public const float EdgeDarken = 0.5f;

        /// <summary>How far the video's edge fades into the backdrop (a share of its height, or width at its sides).</summary>
        public const float FeatherShare = 0.08f;

        /// <summary>The fade's rows (pixels): two, so its steps of opacity stay under 1.5 % and draw no line where they meet.</summary>
        public const int FeatherRow = 2;

        /// <summary>The video's opacity at <paramref name="t"/> (0 at its edge, 1 inside the fade): eased, so no step shows.</summary>
        public static float Feather(float t)
        {
            float x = Math.Max(0f, Math.Min(1f, t));
            return x * x * (3f - (2f * x));
        }
    }
}
