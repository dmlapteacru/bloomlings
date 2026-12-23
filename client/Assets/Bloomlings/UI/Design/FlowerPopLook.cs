using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// Flower Pop's page laid out on the screen (<see cref="FlowerPopLook.Page"/>): the owner's mockup units (900 × 1800 from the
    /// top left, his README) scaled evenly by <see cref="K"/> to the safe area's width or height, whichever is tighter; the top's
    /// controls hanging from the safe area's top, the can standing on its bottom, the pond (the pads, the flowers, the drop, the
    /// rays and the koi) halfway between, so a taller phone gives the pond its extra height. Engine-free.
    /// </summary>
    public readonly struct FlowerPopRegions
    {
        public FlowerPopRegions(Box screen, Box safe, float k, float originX, float topShift, float bottomShift)
        {
            Screen = screen;
            Safe = safe;
            K = k;
            OriginX = originX;
            TopShift = topShift;
            BottomShift = bottomShift;
            FieldShift = (topShift + bottomShift) / 2f;
        }

        public Box Screen { get; }

        public Box Safe { get; }

        /// <summary>Screen pixels a mockup unit.</summary>
        public float K { get; }

        /// <summary>The screen x of the mockup's left edge.</summary>
        public float OriginX { get; }

        /// <summary>The screen y of the mockup's top for the top's controls (the safe area's top).</summary>
        public float TopShift { get; }

        /// <summary>The screen y of the mockup's top for the can (its bottom on the safe area's bottom).</summary>
        public float BottomShift { get; }

        /// <summary>The screen y of the mockup's top for the pond.</summary>
        public float FieldShift { get; }

        /// <summary>A box of the mockup's top part (x, y, width, height in mockup units) on the screen.</summary>
        public Box Top(float x, float y, float w, float h) => new Box(OriginX + (x * K), TopShift + (y * K), OriginX + ((x + w) * K), TopShift + ((y + h) * K));

        /// <summary>A box of the mockup's bottom part (the can) on the screen.</summary>
        public Box Bottom(float x, float y, float w, float h) => new Box(OriginX + (x * K), BottomShift + (y * K), OriginX + ((x + w) * K), BottomShift + ((y + h) * K));

        /// <summary>A pond point (mockup units) on the screen.</summary>
        public float ScreenX(float fx) => OriginX + (fx * K);

        public float ScreenY(float fy) => FieldShift + (fy * K);

        /// <summary>His title plank (731 × 242 drawn 482 wide round (450, 86)) and the title's line on it (his label at y 105).</summary>
        public Box Title => Top(209f, 86f - (FlowerPopLook.TitleHeight / 2f), 482f, FlowerPopLook.TitleHeight);

        public Box TitleText => Top(262f, 70f, 376f, 72f);

        /// <summary>The game's (i) at the top left (his back's place) and the game's red round close at the top right (his info's).</summary>
        public Box Info => Top(41f, 44f, 94f, 94f);

        public Box Close => Top(765f, 44f, 94f, 94f);

        /// <summary>
        /// The bar's track (his 580 × 48 round (450, 205), wider and taller since the owner's word of 2026-12-20, "the progress
        /// bar in the mini-games a bit taller and wider": 680 × 60 round (450, 207)) and its fill's span.
        /// </summary>
        public Box Track => Top(110f, 177f, 680f, 60f);

        public Box FillSpan => Top(122f, 188f, 656f, 38f);

        /// <summary>
        /// A chest over the bar at its share of the fill's span, <paramref name="scale"/> of his size (<see cref="FlowerPopLook.ChestScale"/>): the
        /// square box it stands in (<see cref="ChestOpening.AtRest"/>), about as wide and as high as his.
        /// </summary>
        public Box Chest(float share, bool royal, float scale = 1f)
        {
            float side = (royal ? 118f : 104f) * scale * K;
            return Box.FromCenter(ScreenX(122f + (656f * share)), TopShift + (200f * K), side, side);
        }

        /// <summary>The plaque (his pill, 460 × 76 round (450, 287)): the stage, his cut, the flower and the flowers left.</summary>
        public Box Pill => Top(220f, 249f, 460f, 76f);

        public Box StageText => Top(244f, 260f, 212f, 56f);

        public Box Cut => Top(452f, 262f, 20f, 52f);

        public Box PillIcon => Top(491.5f, 255.5f, 61f, 61f);

        public Box PillCount => Top(560f, 260f, 106f, 56f);

        /// <summary>A pad's middle in the pond (his cells: 102 + 174 × column, 567 + 174 × row).</summary>
        public (float X, float Y) Cell(int index) =>
            (ScreenX(FlowerPopLook.CellX(index % FlowerPopRules.Side)), ScreenY(FlowerPopLook.CellY(index / FlowerPopRules.Side)));

        /// <summary>A pad's picture (his 154 units) round its middle.</summary>
        public Box Pad(int index)
        {
            (float x, float y) = Cell(index);
            return Box.FromCenter(x, y, FlowerPopLook.PadSize * K, FlowerPopLook.PadSize * K);
        }

        /// <summary>A pad's touch square (his 166 units: a tap within it chooses its flower).</summary>
        public Box Hit(int index)
        {
            (float x, float y) = Cell(index);
            return Box.FromCenter(x, y, FlowerPopLook.HitSize * K, FlowerPopLook.HitSize * K);
        }

        /// <summary>The pond's touch area: every pad with its touch square (a tap elsewhere in it clears the choice).</summary>
        public Box Pond => new Box(ScreenX(15f), ScreenY(480f), ScreenX(885f), ScreenY(1354f));

        /// <summary>His can (436 × 264 drawn 345 wide round (405, 1588)) and the count's plaque at its right (202 × 110 round (590, 1605)).</summary>
        public Box Can => Bottom(232.5f, 1588f - (FlowerPopLook.CanHeight / 2f), 345f, FlowerPopLook.CanHeight);

        public Box CanPill => Bottom(489f, 1550f, 202f, 110f);

        public Box CanCount => Bottom(528f, 1572f, 150f, 70f);

        /// <summary>Where the water leaves the can (his drop's start at (269, 1540)).</summary>
        public (float X, float Y) Spout => (ScreenX(269f), BottomShift + (1540f * K));

        /// <summary>The middle of the pond, where the sakura wave slows and the messages stand.</summary>
        public float PondMiddle => ScreenY(FlowerPopLook.CellY(2));
    }

    /// <summary>
    /// Flower Pop's look (the owner's Flower_Pop.md of 2026-12-19 and his demo): the page's layout (<see cref="Page"/>), his
    /// sizes, a flower's pop, the selection's arrows, the drop's arc from the can, a ray's petal, the koi under the pads, and the
    /// passage between stages ("the sakura wave": 0.42 s after the last ray, one pass from the top down in <see cref="FlowerPopLook.PassageSeconds"/>, slowing in the
    /// middle where it carries the plaque with the stage and its chest, the next pond's buds opening row by row behind its
    /// turquoise foam). Engine-free.
    /// </summary>
    public static class FlowerPopLook
    {
        /// <summary>His mockup's size.</summary>
        public const float Width = 900f, Height = 1800f;

        /// <summary>His sizes: the flower's diameter, the pad's, the touch square's, the ring's, an arrow's and its distance from the middle.</summary>
        public const float FlowerSize = 141f, PadSize = 154f, HitSize = 166f, RingSize = 190f, ArrowSize = 42f, ArrowReach = 87.5f;

        /// <summary>The number on a flower's core: its height and how far below the middle (his label at +3).</summary>
        public const float DigitSize = 48f, DigitDrop = 3f;

        /// <summary>A ray's petal and the drop (his 48 and 65 units wide).</summary>
        public const float PetalSize = 48f, DropSize = 65f;

        /// <summary>The drop's arc over its way (his 270 units up at the middle).</summary>
        public const float DropArc = 270f;

        /// <summary>The selected flower's swell (his 1.055).</summary>
        public const float SelectedScale = 1.055f;

        /// <summary>The title plank's and the can's heights at his widths.</summary>
        public const float TitleHeight = 482f * 242f / 731f, CanHeight = 345f * 264f / 436f;

        /// <summary>A pad's middle by its column and row (his 102 + 174 × column, 567 + 174 × row).</summary>
        public static float CellX(int column) => 102f + (174f * column);

        public static float CellY(int row) => 567f + (174f * row);

        /// <summary>The page's layout: the mockup's units at the tighter of the safe area's width and height.</summary>
        public static FlowerPopRegions Page(Box screen, Box safe)
        {
            float k = Math.Min(safe.Width / Width, safe.Height / Height);
            float originX = safe.CenterX - (Width * k / 2f);
            float bottomShift = safe.Bottom - (Height * k);
            return new FlowerPopRegions(screen, safe, k, originX, safe.Top, Math.Max(safe.Top, bottomShift));
        }

        /// <summary>A popping flower's scale at its pop's share <paramref name="p"/> (his 1 + 0.32 sin(pπ) − p: a swell, then gone).</summary>
        public static float PopScale(float p) => p <= 0f ? 1f : p >= 1f ? 0f : 1f + (0.32f * (float)Math.Sin(p * Math.PI)) - p;

        /// <summary>An arrow's or a ray petal's turn in degrees for direction <paramref name="d"/> (the arrow d × 45°, his petal (d − 1) × 45°).</summary>
        public static float ArrowDegrees(int d) => 45f * d;

        public static float PetalDegrees(int d) => 45f * (d - 1);

        /// <summary>The drop at the share <paramref name="q"/> of its flight from the spout to a flower: straight across, lifted by an arc.</summary>
        public static (float X, float Y) Drop(float fromX, float fromY, float toX, float toY, float q, float k)
        {
            q = Math.Max(0f, Math.Min(1f, q));
            return (fromX + ((toX - fromX) * q), fromY + ((toY - fromY) * q) - (DropArc * k * (float)Math.Sin(q * Math.PI)));
        }

        /// <summary>The ring's gentle breath round the chosen flower (3 % over 1.2 s).</summary>
        public static float Breath(float now) => 1f + (0.03f * (float)Math.Sin(now * 2f * Math.PI / 1.2f));

        // ---------------------------------------------------------------------------------------------------- the bar

        /// <summary>The bar's fill at <paramref name="stagesDone"/> of <paramref name="stages"/>: his chests' places at 2 and 4 of 6, the royal at the end.</summary>
        public static float Progress(int stagesDone, int stages)
        {
            if (stages <= 0)
            {
                return 0f;
            }

            if (stagesDone >= stages)
            {
                return 1f;
            }

            // The chests stand at their stages' ends: a stage's share runs linearly between the chests' places.
            float[] at = CheckpointShares(stages);
            float from = 0f;
            int fromStage = 0;
            for (int s = 0; s < stages; s++)
            {
                if (at[s] < 0f)
                {
                    continue;
                }

                int toStage = s + 1;
                if (stagesDone <= toStage)
                {
                    return from + ((at[s] - from) * (stagesDone - fromStage) / (toStage - fromStage));
                }

                from = at[s];
                fromStage = toStage;
            }

            return from;
        }

        /// <summary>Each stage's chest place on the fill's span (−1 for a stage without one): his chests at 303 and 488, the royal's end.</summary>
        public static float[] CheckpointShares(int stages)
        {
            var chests = new bool[stages];
            for (int s = 0; s < stages; s++)
            {
                chests[s] = FlowerPopPlanData.Reward(s) != null;
            }

            return CheckpointShares(chests);
        }

        /// <summary>The same for any stages (<paramref name="chests"/>: which have one): the last one's at the end, up to two before it at his places, more evenly apart.</summary>
        public static float[] CheckpointShares(IReadOnlyList<bool> chests)
        {
            var at = new float[chests.Count];
            int before = 0, chest = 0;
            for (int s = 0; s < chests.Count - 1; s++)
            {
                before += chests[s] ? 1 : 0;
            }

            for (int s = 0; s < at.Length; s++)
            {
                at[s] = !chests[s] ? -1f : s == at.Length - 1 ? 1f : before > 2 ? ChestPlace(1f) * ++chest / (before + 1) : ((chest++ == 0 ? 303f : 488f) - 170f) / 560f;
            }

            return at;
        }

        /// <summary>A chest's size on the bar beside his with <paramref name="chests"/> of them, smaller where many stand close.</summary>
        public static float ChestScale(int chests) => Math.Min(1f, ChestPlace(1f) * 656f / 92f / Math.Max(1, chests));

        /// <summary>Where a chest stands on the bar (the royal a little in from the end, his 704).</summary>
        public static float ChestPlace(float share) => share >= 1f ? (704f - 170f) / 560f : share;

        // ---------------------------------------------------------------------------------------------------- the koi

        /// <summary>
        /// A koi under the pads at <paramref name="now"/> (mockup units and its heading in degrees, 0 its head up): his two koi
        /// (<paramref name="which"/> 0 and 1) gliding slowly round the pond on their own loops, 46 s and 58 s a round.
        /// </summary>
        public static (float X, float Y, float Degrees) Koi(int which, float now)
        {
            float period = which == 0 ? 46f : 58f, phase = which == 0 ? 0.1f : 0.62f;
            float a = 2f * (float)Math.PI * ((now / period) + phase) * (which == 0 ? 1f : -1f);
            float x = 450f + (300f * (float)Math.Sin(a)), y = 960f + (390f * (float)Math.Sin(2f * a) * 0.5f) + (250f * (float)Math.Cos(a));
            float dx = 300f * (float)Math.Cos(a), dy = (390f * (float)Math.Cos(2f * a)) - (250f * (float)Math.Sin(a));
            if (which != 0)
            {
                dx = -dx;
                dy = -dy;
            }

            return (x, y, (float)(Math.Atan2(dx, -dy) * 180.0 / Math.PI));
        }

        // ---------------------------------------------------------------------------------------------------- the wave

        /// <summary>The wave's wait after the last ray lands, its pass (his 2.1 s, slower since his word of 2026-12-23 from the phone, so that what the chest gave is seen), and a bud's opening once the foam has gone over its row.</summary>
        public const float PassageDelay = 0.42f, PassageSeconds = 3.2f, BloomSeconds = 0.42f;

        /// <summary>When a stage's chest leaves the bar for the wave, and when it is gone with it (from the wave's start).</summary>
        public const float ChestAt = 0.06f, ChestGone = 2.80f;

        /// <summary>
        /// How much slower than his model times a watering plays on the page (the owner's word of 2026-12-20: "the drop's and the
        /// chain reaction's animation must be slower, else it isn't clear what happened; spectacular, beautiful, addictive"): each
        /// of the rules' milliseconds takes this many on the page. The rules and their times stay his.
        /// </summary>
        public const float ShowSlow = 2f;

        /// <summary>The page seconds a watering's model time <paramref name="ms"/> plays at.</summary>
        public static float ShowSeconds(int ms) => ms * ShowSlow / 1000f;

        /// <summary>The model milliseconds a watering has reached <paramref name="showSeconds"/> into its show.</summary>
        public static float PlanMs(float showSeconds) => showSeconds * 1000f / ShowSlow;

        /// <summary>The drop's trail: ghosts behind it, each this share of its arc earlier.</summary>
        public const int DropTrail = 5;

        public const float DropTrailStep = 0.055f;

        /// <summary>The splash where the drop lands (model ms) and the glow a ray leaves on a pad it reaches (model ms).</summary>
        public const float SplashMs = 260f, PadGlowMs = 380f;

        /// <summary>A pop's flash (model ms) and the chain's "×N" rising over a popped flower (model ms).</summary>
        public const float FlashMs = 150f, ChainMs = 560f;

        /// <summary>The petals trailing a ray's leading petal, each this share of its cell behind.</summary>
        public const int RayTrail = 3;

        public const float RayTrailStep = 0.22f;

        /// <summary>His petals along the foam and the foam's half height (his ±240 units).</summary>
        public const int WavePetals = 46;

        public const float FoamHalf = 240f;

        /// <summary>
        /// The foam's line at the pass's share <paramref name="q"/> (0 → 1): from above the screen's top to below its bottom,
        /// slowing in the pond's middle (his cubic, run top down as his README says: "one pass from the top down").
        /// </summary>
        public static float WaveY(float q, float middle, float span)
        {
            float x = (2f * Math.Max(0f, Math.Min(1f, q))) - 1f;
            return middle + (span * x * x * x);
        }

        /// <summary>The pass's share at which the foam's line crosses <paramref name="y"/> (inverse of <see cref="WaveY"/>).</summary>
        public static float WaveAt(float y, float middle, float span)
        {
            float v = span <= 0f ? 0f : (y - middle) / span;
            float x = (float)(Math.Sign(v) * Math.Pow(Math.Abs(v), 1.0 / 3.0));
            return Math.Max(0f, Math.Min(1f, (x + 1f) / 2f));
        }

        /// <summary>How far the wave runs past the pond's middle each way (so it starts and ends off the screen with its foam).</summary>
        public static float WaveSpan(FlowerPopRegions r) =>
            Math.Max(r.PondMiddle - r.Screen.Top, r.Screen.Bottom - r.PondMiddle) + (FoamHalf * r.K) + (40f * r.K);

        /// <summary>The wave's foam line's ripple at a screen x (his 42 sin(x / 130 + 6q) units).</summary>
        public static float Ripple(float x, float q, float k) => 42f * k * (float)Math.Sin((x / k / 130f) + (6f * q));

        /// <summary>A petal on the foam (his: across the width drifting, ±144 units round the line, turning): mockup x, its offset from the line, its turn in degrees.</summary>
        public static (float X, float Dy, float Degrees) WavePetal(int i, float q) =>
            ((((i * 151f) + (260f * q)) % 975f) - 39f, (float)Math.Sin((i * 47f) + (5f * q)) * 144f, (float)((i + (q * 6f)) * 180.0 / Math.PI));

        /// <summary>A bud's opening share (0 → 1, with a small overshoot) at <paramref name="since"/> seconds after the foam crossed its row.</summary>
        public static float Bloom(float since)
        {
            if (since <= 0f)
            {
                return 0f;
            }

            if (since >= BloomSeconds)
            {
                return 1f;
            }

            float u = (since / BloomSeconds) - 1f;
            return 1f + (u * u * ((2.6f * u) + 1.6f));
        }
    }
}
