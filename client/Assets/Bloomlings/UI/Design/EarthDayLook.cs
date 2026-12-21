using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// How a layer of the Earth Day park is drawn at a moment of its step's appearance (<see cref="EarthDayLook.Appear"/>): its
    /// opacity, its scale across and down about its pivot, and how far it is lifted (scene pixels); <see cref="CrossFade"/> when it
    /// fades in over the picture it replaces (the park's light, the wet pond over the dry one) instead of growing.
    /// </summary>
    public readonly struct EarthDayPose
    {
        public EarthDayPose(float alpha, float scaleX, float scaleY, float up, bool crossFade)
        {
            Alpha = alpha;
            ScaleX = scaleX;
            ScaleY = scaleY;
            Up = up;
            CrossFade = crossFade;
        }

        public float Alpha { get; }

        public float ScaleX { get; }

        public float ScaleY { get; }

        public float Up { get; }

        public bool CrossFade { get; }

        /// <summary>Whether it is drawn as it stands (nothing to animate).</summary>
        public bool Still => Alpha >= 1f && ScaleX == 1f && ScaleY == 1f && Up == 0f;
    }

    /// <summary>
    /// The Earth Day park's look (the owner's pack of 2026-12-20, his Preview.html): the event's window, each step's appearance
    /// (his: every layer of the step after its delay, fading in over its first third while it grows from its pivot with a soft
    /// overshoot; the fence's boards dropping in and its rails stretching out; the park's light and the wet pond fading over the
    /// pictures they replace; the bud fading as the lotus opens), the cleanup (a tap on an item within its ellipse, the item lifting,
    /// shrinking and fading in 0.33 s; the hint ring round the hand's item), the water's loop over the wet pond (tools/water-flow:
    /// baked overlay frames, cross-faded), the sketch over the scene and the magnifier that opens it.
    /// </summary>
    public static class EarthDayLook
    {
        /// <summary>The event's window (Earth Day week 2027, 16 to 23 April), the end excluded.</summary>
        public static readonly DateTime Starts = new DateTime(2027, 4, 16), Ends = new DateTime(2027, 4, 24);

        /// <summary>
        /// When the event's window closes as the page shows it at <paramref name="localNow"/>: its end inside the window, else the
        /// playtest's stand-in, the next Monday's start (at least a day away), as Heart Week's (<see cref="HeartWeekLook.EndsAt"/>).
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

        // ---- The steps' appearance -------------------------------------------------------------------------------------------

        /// <summary>The fence (step 2, its boards and rails one after another) and the lotus (step 19, the last): their own lengths.</summary>
        public const int FenceStep = 2, LotusStep = 19;

        /// <summary>How long one layer of step <paramref name="step"/> takes to appear after its delay (the owner's: 360 ms for the fence, 825 ms for the lotus, else 500 ms).</summary>
        public static float LayerSeconds(int step) => step == FenceStep ? 0.36f : step == LotusStep ? 0.825f : 0.5f;

        /// <summary>How far a board falls into its place (scene pixels).</summary>
        public const float BoardDrop = 72f;

        /// <summary>The bud fading as the lotus opens over it (the owner's 390 ms).</summary>
        public const float BudSeconds = 0.39f;

        /// <summary>
        /// How long step <paramref name="step"/>'s appearance takes (the purchase waits meanwhile): its own length (the owner's
        /// <c>durationMs</c>) or its last layer's delay and appearance if they run longer (the daisies' and tulips' rows).
        /// </summary>
        public static float Seconds(int step)
        {
            float seconds = step >= 0 && step < EarthDayScene.StepMs.Length ? EarthDayScene.StepMs[step] / 1000f : 0f;
            foreach (MakeoverLayer l in EarthDayScene.Layers)
            {
                if (l.Step == step && l.Step > 0)
                {
                    seconds = Math.Max(seconds, (l.Delay / 1000f) + LayerSeconds(step));
                }
            }

            return Math.Max(seconds, step == EarthDayPlan.CleanupStep ? RemovalSeconds : 0f);
        }

        /// <summary>Whether <paramref name="l"/> fades in over the picture it replaces (the park's light, the wet pond) rather than grows.</summary>
        public static bool CrossFades(MakeoverLayer l) => l.Group == ParkGroup || l.Id == EarthDayScene.WaterLayer;

        /// <summary>The park pictures' group (morning, day, sunset).</summary>
        public const string ParkGroup = "park";

        /// <summary>
        /// Layer <paramref name="l"/> of the step being built, <paramref name="since"/> seconds after it was built (the owner's
        /// Preview.html): before its delay unseen; then, over <see cref="LayerSeconds"/>, a grown layer's opacity rises over its first
        /// third while its scale eases out from 0 with an overshoot of 9 % (a = 1 − (1 − t)³, scale a + 0.09 sin²(πt)) about its
        /// pivot, a board scaling only down its height and falling <see cref="BoardDrop"/> into place, a rail only along it; a
        /// cross-faded one's opacity is t itself, over the picture it replaces.
        /// </summary>
        public static EarthDayPose Appear(MakeoverLayer l, float since)
        {
            float t = Clamp01((since - (l.Delay / 1000f)) / LayerSeconds(l.Step));
            if (CrossFades(l))
            {
                return new EarthDayPose(t, 1f, 1f, 0f, true);
            }

            if (t >= 1f)
            {
                return new EarthDayPose(1f, 1f, 1f, 0f, false);
            }

            float a = 1f - ((1f - t) * (1f - t) * (1f - t));
            float wave = (float)Math.Sin(Math.PI * t);
            float scale = a + (0.09f * wave * wave);
            bool board = l.Id.StartsWith("board_", StringComparison.Ordinal), rail = l.Id.StartsWith("rail_", StringComparison.Ordinal);
            return new EarthDayPose(Math.Min(1f, t * 3f), board ? 1f : scale, rail ? 1f : scale, board ? BoardDrop * (1f - a) : 0f, false);
        }

        /// <summary>The bud's opacity <paramref name="since"/> seconds after the lotus was bought (it fades out under the opening flower).</summary>
        public static float Bud(float since) => Math.Max(0f, 1f - (Math.Max(0f, since) / BudSeconds));

        /// <summary>The layer that <paramref name="l"/> replaces in its group (the morning under the day, the dry pond under the wet one), if any.</summary>
        public static MakeoverLayer? Replaced(MakeoverLayer l)
        {
            foreach (MakeoverLayer other in EarthDayScene.Layers)
            {
                if (other.Group == l.Group && other.Until == l.Step && other != l)
                {
                    return other;
                }
            }

            return null;
        }

        /// <summary>The layer with id <paramref name="id"/> (null when the scene has none).</summary>
        public static MakeoverLayer? Layer(string id)
        {
            foreach (MakeoverLayer l in EarthDayScene.Layers)
            {
                if (l.Id == id)
                {
                    return l;
                }
            }

            return null;
        }

        /// <summary>A layer's pivot in scene pixels (where it grows from: its own shares of its box).</summary>
        public static (float X, float Y) Pivot(MakeoverLayer l) => (l.X + (l.W * l.Px), l.Y + (l.H * l.Py));

        private static float Clamp01(float x) => x < 0f ? 0f : x > 1f ? 1f : x;

        // ---- The hands ---------------------------------------------------------------------------------------------------------

        /// <summary>Where the lawn's hand stands (step 3 has no object of its own, only the day's park): on the grass under the pond (scene pixels).</summary>
        public static readonly (float X, float Y) LawnAnchor = (444f, 1420f);

        /// <summary>A step's objects spread wider than this (scene pixels) count as a spread group (<see cref="Anchor"/>).</summary>
        public const float SpreadWide = 420f;

        /// <summary>
        /// Where step <paramref name="step"/>'s hand stands in the scene (scene pixels; not the cleanup's, which stands over its
        /// item, <see cref="HandAt"/>): the middle of its objects (shadows and the park's light left out), or for a group spread wide
        /// (the daisies and the tulips on both sides) the middle of the one nearest that middle; the lawn's on the grass.
        /// </summary>
        public static (float X, float Y) Anchor(int step)
        {
            float left = float.MaxValue, top = float.MaxValue, right = float.MinValue, bottom = float.MinValue;
            int count = 0;
            foreach (MakeoverLayer l in EarthDayScene.Layers)
            {
                if (l.Step != step || l.Shadow || l.Group == ParkGroup)
                {
                    continue;
                }

                count++;
                left = Math.Min(left, l.X);
                top = Math.Min(top, l.Y);
                right = Math.Max(right, l.X + l.W);
                bottom = Math.Max(bottom, l.Y + l.H);
            }

            if (count == 0)
            {
                return LawnAnchor;
            }

            float cx = (left + right) / 2f, cy = (top + bottom) / 2f;
            if (right - left <= SpreadWide)
            {
                return (cx, cy);
            }

            (float X, float Y) best = (cx, cy);
            float bestD = float.MaxValue;
            foreach (MakeoverLayer l in EarthDayScene.Layers)
            {
                if (l.Step != step || l.Shadow || l.Group == ParkGroup)
                {
                    continue;
                }

                float dx = l.X + (l.W / 2f) - cx, dy = l.Y + (l.H / 2f) - cy, d = (dx * dx) + (dy * dy);
                if (d < bestD)
                {
                    bestD = d;
                    best = (l.X + (l.W / 2f), l.Y + (l.H / 2f));
                }
            }

            return best;
        }

        // ---- The cleanup -----------------------------------------------------------------------------------------------------

        /// <summary>An item's removal (the owner's 330 ms): it lifts by <see cref="RemovalLift"/> × u², shrinks by 85 % and fades.</summary>
        public const float RemovalSeconds = 0.33f, RemovalLift = 78f, RemovalShrink = 0.85f;

        /// <summary>
        /// A cleanup item's layer <paramref name="since"/> seconds after its tap: its opacity, its lift (scene pixels; a shadow stays
        /// on the ground) and its scale about its box's middle; null once it is gone.
        /// </summary>
        public static (float Alpha, float Up, float Scale)? Removal(float since, bool shadow)
        {
            float u = Clamp01(since / RemovalSeconds);
            if (u >= 1f)
            {
                return null;
            }

            return (1f - u, shadow ? 0f : RemovalLift * u * u, 1f - (RemovalShrink * u));
        }

        /// <summary>The tap's ellipse round an item: at least these radii (scene pixels), else these shares of its box.</summary>
        public const float HitRadiusX = 74f, HitRadiusY = 66f, HitShareX = 0.72f, HitShareY = 0.71f;

        /// <summary>
        /// The cleanup item a tap at (<paramref name="x"/>, <paramref name="y"/>) (scene pixels) takes among those
        /// <paramref name="remains"/> keeps (the owner's: inside an ellipse of radii max(74, w × 0.72), max(66, h × 0.71) about the
        /// item's middle, the nearest by that measure); null when it misses them all.
        /// </summary>
        public static string? HitItem(float x, float y, Func<string, bool> remains)
        {
            string? best = null;
            float bestD = 1f;
            foreach (MakeoverLayer l in EarthDayScene.Layers)
            {
                if (l.Id != l.Group || l.Shadow || !IsCleanup(l.Id) || !remains(l.Id))
                {
                    continue;
                }

                float u = (x - l.X - (l.W / 2f)) / Math.Max(HitRadiusX, l.W * HitShareX);
                float v = (y - l.Y - (l.H / 2f)) / Math.Max(HitRadiusY, l.H * HitShareY);
                float d = (u * u) + (v * v);
                if (d < bestD)
                {
                    bestD = d;
                    best = l.Id;
                }
            }

            return best;
        }

        /// <summary>Whether <paramref name="id"/> is one of the cleanup's items.</summary>
        public static bool IsCleanup(string id) => Array.IndexOf(EarthDayScene.Cleanup, id) >= 0;

        /// <summary>A cleanup item's middle (scene pixels; its own layer's box), or the scene's middle for an unknown id.</summary>
        public static (float X, float Y) ItemCentre(string id) =>
            Layer(id) is MakeoverLayer l ? (l.X + (l.W / 2f), l.Y + (l.H / 2f)) : (EarthDayScene.Width / 2f, EarthDayScene.Height / 2f);

        /// <summary>How far over its item the cleanup's hand stands (scene pixels from the item's top), so the item shows under it.</summary>
        public const float HandOver = 66f;

        /// <summary>Where the cleanup's hand stands for item <paramref name="id"/> (scene pixels): just over the item, pointing at it.</summary>
        public static (float X, float Y) HandAt(string id) =>
            Layer(id) is MakeoverLayer l ? (l.X + (l.W / 2f), l.Y - HandOver) : ItemCentre(id);

        /// <summary>The point the cleanup's hand starts nearest to (scene pixels): the path in the park's middle, clear of the header.</summary>
        public static readonly (float X, float Y) CleanupStart = (EarthDayScene.Width / 2f, EarthDayScene.Height * 0.68f);

        /// <summary>
        /// Which of the <paramref name="remaining"/> litter the cleanup's hand points at: the one whose hand stands nearest
        /// <see cref="CleanupStart"/> (the player's eye starts on the path, and on a short phone the explainer's captions under
        /// the header keep clear of it); any piece may be tapped, the hand only suggests one. Null when none remains.
        /// </summary>
        public static string? CleanupHand(IReadOnlyList<string> remaining)
        {
            string? best = null;
            float bestD = float.MaxValue;
            foreach (string id in remaining)
            {
                (float x, float y) = HandAt(id);
                float dx = x - CleanupStart.X, dy = y - CleanupStart.Y, d = (dx * dx) + (dy * dy);
                if (d < bestD)
                {
                    best = id;
                    bestD = d;
                }
            }

            return best;
        }

        /// <summary>
        /// The hint ring round the hand's item (the owner's glow): 1.25 s long, its radius 69 + 5 sin(9 t) scene pixels and its
        /// opacity sin(π t) for t from 0 to 1; it plays after <see cref="HintAfter"/> seconds without a tap, then every
        /// <see cref="HintEvery"/> seconds, while the cleanup remains.
        /// </summary>
        public const float HintSeconds = 1.25f, HintAfter = 1.2f, HintEvery = 3.2f, HintRadius = 69f, HintWobble = 5f;

        /// <summary>The hint's phase (0 to 1) <paramref name="idle"/> seconds after the last tap or the page's opening, or −1 between two.</summary>
        public static float Hint(float idle)
        {
            if (idle < HintAfter)
            {
                return -1f;
            }

            float t = ((idle - HintAfter) % HintEvery) / HintSeconds;
            return t < 1f ? t : -1f;
        }

        /// <summary>The hint ring's radius (scene pixels) and opacity at phase <paramref name="t"/>.</summary>
        public static (float Radius, float Alpha) HintRing(float t) =>
            (HintRadius + (HintWobble * (float)Math.Sin(t * 9f)), (float)Math.Sin(t * Math.PI));

        // ---- The water -------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Where the water's frames go (scene pixels): their crop of the wet pond's native picture (<see cref="EarthDayScene.WaterCropX"/>
        /// and on) mapped into the pond layer's box, mirrored with it when the layer is flipped (the frames then drawn mirrored too).
        /// </summary>
        public static Box WaterBox(MakeoverLayer pond)
        {
            float kx = pond.W / EarthDayScene.WaterNativeWidth, ky = pond.H / EarthDayScene.WaterNativeHeight;
            float cropX = pond.Flip ? EarthDayScene.WaterNativeWidth - EarthDayScene.WaterCropX - EarthDayScene.WaterCropW : EarthDayScene.WaterCropX;
            float left = pond.X + (cropX * kx), top = pond.Y + (EarthDayScene.WaterCropY * ky);
            return new Box(left, top, left + (EarthDayScene.WaterCropW * kx), top + (EarthDayScene.WaterCropH * ky));
        }

        /// <summary>
        /// The water's loop at <paramref name="seconds"/> (any clock): the frame shown, the next one, and how far the cross-fade into
        /// it has come (the first drawn at 1 − mix, the next at mix), round the 6 s loop (the last frame fades into the first).
        /// </summary>
        public static (int First, int Second, float Mix) Water(double seconds)
        {
            double loop = EarthDayScene.WaterSeconds;
            double at = seconds % loop;
            if (at < 0d)
            {
                at += loop;
            }

            double f = at / loop * EarthDayScene.WaterFrames;
            int first = Math.Min(EarthDayScene.WaterFrames - 1, (int)Math.Floor(f));
            return (first, (first + 1) % EarthDayScene.WaterFrames, (float)(f - first));
        }

        private static readonly string[] WaterNames = MakeNames("earthday-water-", EarthDayScene.WaterFrames);

        /// <summary>A water frame's picture name (<c>earthday-water-001</c> for index 0), made once.</summary>
        public static string WaterName(int index) => WaterNames[Math.Max(0, Math.Min(WaterNames.Length - 1, index))];

        private static string[] MakeNames(string prefix, int count)
        {
            var names = new string[count];
            for (int i = 0; i < count; i++)
            {
                names[i] = prefix + (i + 1).ToString("000", System.Globalization.CultureInfo.InvariantCulture);
            }

            return names;
        }

        // ---- The sketch and the magnifier ------------------------------------------------------------------------------------

        /// <summary>The sketch's cross-fade in and out (seconds).</summary>
        public const float SketchSeconds = 0.3f;

        /// <summary>The sketch's opacity <paramref name="sinceOpen"/> seconds after it opened, or <paramref name="sinceClose"/> after it closed (−1: not closing).</summary>
        public static float SketchAlpha(float sinceOpen, float sinceClose) =>
            sinceClose >= 0f ? 1f - Clamp01(sinceClose / SketchSeconds) : Clamp01(sinceOpen / SketchSeconds);

        /// <summary>The owner's sketch over the scene: his drawing is the scene's whole 887 × 1774, aligned with it.</summary>
        public static Box SketchBox(MakeoverRegions r) => r.Scene;

        /// <summary>The magnifier in the header: the info button's size, beside it towards the logo.</summary>
        public static Box Magnifier(MakeoverRegions r)
        {
            float gap = MakeoverLook.HeaderSide * r.Unit;
            return r.Info.Offset(r.Info.Width + gap, 0f);
        }

        /// <summary>The sketch's caption, a pill over the scene's foot (over the caption's place, above the page's bottom).</summary>
        public static Box SketchCaption(MakeoverRegions r) => r.Caption;
    }
}
