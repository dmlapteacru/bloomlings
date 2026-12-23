using System;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// Butterfly Catch's page laid out on the screen (<see cref="ButterflyCatchLook.Page"/>): the owner's demo units
    /// (<see cref="ButterflyField"/>, 898 × 1751) scaled by <see cref="K"/> to the safe area's width (or its height on a wide
    /// screen), the top's controls hanging from the safe area's top, the tray's standing on its bottom, and the meadow (the
    /// insects, the nets, the aim) halfway between, so a taller phone gives the meadow its extra height. Engine-free.
    /// </summary>
    public readonly struct ButterflyRegions
    {
        public ButterflyRegions(Box screen, Box safe, float k, float originX, float topShift, float bottomShift)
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

        /// <summary>Screen pixels a demo unit.</summary>
        public float K { get; }

        /// <summary>The screen x of the demo's left edge.</summary>
        public float OriginX { get; }

        /// <summary>The screen y of the demo's top for the top's controls (the safe area's top).</summary>
        public float TopShift { get; }

        /// <summary>The screen y of the demo's top for the tray's controls (its bottom on the safe area's bottom).</summary>
        public float BottomShift { get; }

        /// <summary>The screen y of the demo's top for the meadow: the insects, the thrown nets and the aim.</summary>
        public float FieldShift { get; }

        /// <summary>A box of the demo's top part (x, y, width, height in demo units) on the screen.</summary>
        public Box Top(float x, float y, float w, float h) => new Box(OriginX + (x * K), TopShift + (y * K), OriginX + ((x + w) * K), TopShift + ((y + h) * K));

        /// <summary>A box of the demo's tray part on the screen.</summary>
        public Box Bottom(float x, float y, float w, float h) => new Box(OriginX + (x * K), BottomShift + (y * K), OriginX + ((x + w) * K), BottomShift + ((y + h) * K));

        /// <summary>A meadow point (field units) on the screen.</summary>
        public float ScreenX(float fx) => OriginX + (fx * K);

        public float ScreenY(float fy) => FieldShift + (fy * K);

        /// <summary>A screen point in field units.</summary>
        public float FieldX(float sx) => (sx - OriginX) / K;

        public float FieldY(float sy) => (sy - FieldShift) / K;

        /// <summary>The header's wooden plank (the owner's <c>ui/header</c>) and the title's line on it.</summary>
        public Box Header => Top(202f, 0f, 494f, 153f);

        public Box Title => Top(250f, 66f, 398f, 64f);

        /// <summary>The owner's back (closes the page) and (i) (the explainer).</summary>
        public Box Back => Top(51f, 37f, 92f, 93f);

        public Box Info => Top(755f, 37f, 92f, 93f);

        /// <summary>
        /// The progress bar's track (the owner's <c>ui/track</c>; his 604 × 42 made wider and taller by the owner's word of
        /// 2026-12-20, "the progress bar in the mini-games a bit taller and wider") and its fill's span.
        /// </summary>
        public Box Track => Top(94f, 171f, 710f, 56f);

        public Box FillSpan => Top(102f, 179f, 694f, 40f);

        /// <summary>
        /// A meadow's chest over the bar at its share of the fill's span, <paramref name="scale"/> of his size (<see cref="ButterflyCatchLook.ChestScale"/>): the
        /// square box it stands in (<see cref="ChestOpening.AtRest"/>), as wide and as high as his.
        /// </summary>
        public Box Chest(float share, bool final, float scale = 1f)
        {
            float side = (final ? 120f : 112f) * scale * K;
            return Box.FromCenter(FillSpan.Left + (FillSpan.Width * share), TopShift + (188f * K), side, side);
        }

        /// <summary>The goals' plaque (the owner's <c>ui/pill</c>): the meadow on its left, the butterfly and the catch on its right.</summary>
        public Box Goal => Top(170f, 236f, 558f, 88f);

        public Box GoalText => Top(200f, 250f, 210f, 64f);

        public Box GoalIcon => Top(425f, 247f, 84f, 84f);

        public Box GoalCount => Top(515f, 250f, 190f, 64f);

        /// <summary>Where a release throws (between the goals' plaque and the tray), else it cancels.</summary>
        public Box Meadow => new Box(Safe.Left, TopShift + (ButterflyField.ThrowTop * K), Safe.Right, BottomShift + (ButterflyField.ThrowBottom * K));

        /// <summary>The tray along the bottom (the owner's <c>ui/tray</c>).</summary>
        public Box Tray => Bottom(-20f, 1451f, 938f, 318f);

        /// <summary>The nets' stock: its plaque, the owner's bundle of nets and the count.</summary>
        public Box StockPill => Bottom(32f, 1550f, 276f, 115f);

        public Box StockIcon => Bottom(50f, 1572f, 104f, 77f);

        public Box StockCount => Bottom(160f, 1575f, 134f, 72f);

        /// <summary>The current net (<c>ButterflyNetArt</c> on the owner's handle, glowing while it waits) and the next one with "Next" and "‹".</summary>
        public Box Net => Bottom(286f, 1404f, 327f, 327f);

        public Box NextLabel => Bottom(688f, 1526f, 120f, 52f);

        public Box NextArrow => Bottom(589f, 1566f, 60f, 80f);

        public Box NextNet => Bottom(669f, 1575f, 158f, 158f);

        /// <summary>Where a thrown net leaves from (the current net's middle), on the screen.</summary>
        public (float X, float Y) ThrowFrom => (OriginX + (449f * K), BottomShift + (1550f * K));
    }

    /// <summary>
    /// Butterfly Catch's look (the owner's Butterfly_Catch.zip of 2026-12-19 and his flight brief "Полёт A+" of that day): the
    /// page's layout (<see cref="Page"/>), how an insect's pictures stand round its logical centre (his README's 512 × 512
    /// canvas: the wings at (0, 16) and (256, 16), 256 × 384 each, hinged at (256, 256), the body over them at (178, 43),
    /// 156 × 333; the bee's wings hinged at (220, 248), its body at (30, 96)), the bar's progress and the passage between
    /// meadows; a thrown net's timeline is <see cref="ButterflyNetThrow"/>, the nets' pictures <see cref="ButterflyNetArt"/>.
    /// Engine-free.
    /// </summary>
    public static class ButterflyCatchLook
    {
        /// <summary>An insect's canvas side in its own pixels.</summary>
        public const float Canvas = 512f;

        /// <summary>The body's middle on the butterfly's canvas: its logical centre, what a net tests (his README: "for hits take the body's centre").</summary>
        public const float BodyX = 256f;

        public const float BodyY = 43f + (333f / 2f);

        /// <summary>The wings' hinge on the butterfly's canvas.</summary>
        public const float HingeX = 256f;

        public const float HingeY = 256f;

        /// <summary>The bee body's middle on its canvas (its picture at (30, 96), 451 × 410): its logical centre.</summary>
        public const float BeeBodyX = 30f + (451f / 2f);

        public const float BeeBodyY = 96f + (410f / 2f);

        /// <summary>The bee's wing hinge, its wing's size and its offset from the hinge (his README).</summary>
        public const float BeeHingeX = 220f;

        public const float BeeHingeY = 248f;

        /// <summary>The bee's two wings' rest angles in degrees (his README: −19° and −49°).</summary>
        public static readonly float[] BeeWingRest = { -19f, -49f };

        /// <summary>
        /// How long the passage to the next meadow takes, how long the last catch is held before it, and when the camera pans: only once the meadow's
        /// chest has opened and what it held has been seen, and slowly (the owner's word of 2026-12-23 from the phone).
        /// </summary>
        public const float PassageSeconds = 4.3f;

        public const float PassageHold = 0.35f;

        public const float PanFrom = 2.25f;

        public const float PanTo = 3.80f;

        /// <summary>When the meadow's chest leaves the bar in the passage, once the fill has come to it, and when it is gone again from the page.</summary>
        public const float ChestAt = 0.08f, ChestGone = 2.45f;

        /// <summary>The next net coming into the hand after a throw.</summary>
        public const float NetInSeconds = 0.25f;

        /// <summary>The glow at the bar's head as a caught butterfly reaches it.</summary>
        public const float ArriveGlowSeconds = 0.45f;

        /// <summary>How long a throw's caption ("+20 bonus", "A bee!") shows.</summary>
        public const float CaptionSeconds = 1.1f;

        /// <summary>The page's layout on a screen: the demo's units at the width's scale (the height's on a wide screen).</summary>
        public static ButterflyRegions Page(Box screen, Box safe)
        {
            float k = Math.Min(safe.Width / ButterflyField.Width, safe.Height / ButterflyField.Height);
            float originX = safe.CenterX - (ButterflyField.Width * k / 2f);
            float bottomShift = safe.Bottom - (ButterflyField.Height * k);
            return new ButterflyRegions(screen, safe, k, originX, safe.Top, Math.Max(safe.Top, bottomShift));
        }

        /// <summary>
        /// A butterfly's pictures round its logical centre (<paramref name="cx"/>, <paramref name="cy"/>) before its turn, at
        /// <paramref name="scale"/> screen pixels a canvas pixel: each wing narrowed round the hinge by its width (the body never
        /// squeezed), the body over them. Turn the three round the centre by the pose's angle.
        /// </summary>
        public static (Box Left, Box Right, Box Body) Butterfly(float cx, float cy, float scale, float leftWidth, float rightWidth)
        {
            float x0 = cx - (BodyX * scale), y0 = cy - (BodyY * scale);
            float hinge = x0 + (HingeX * scale);
            float top = y0 + (16f * scale), bottom = y0 + (400f * scale);
            var left = new Box(hinge - (256f * scale * leftWidth), top, hinge, bottom);
            var right = new Box(hinge, top, hinge + (256f * scale * rightWidth), bottom);
            var body = new Box(x0 + (178f * scale), y0 + (43f * scale), x0 + (334f * scale), y0 + (376f * scale));
            return (left, right, body);
        }

        /// <summary>A whole butterfly or bee (its 512 canvas) round its logical centre: the goal's icon, the caught one in flight.</summary>
        public static Box Whole(float cx, float cy, float scale, bool bee) =>
            new Box(cx - ((bee ? BeeBodyX : BodyX) * scale), cy - ((bee ? BeeBodyY : BodyY) * scale), cx + ((Canvas - (bee ? BeeBodyX : BodyX)) * scale), cy + ((Canvas - (bee ? BeeBodyY : BodyY)) * scale));

        /// <summary>A bee's body and its wing hinge round its logical centre (mirror both round the centre when it faces left).</summary>
        public static (Box Body, float HingeX, float HingeY) Bee(float cx, float cy, float scale)
        {
            float x0 = cx - (BeeBodyX * scale), y0 = cy - (BeeBodyY * scale);
            var body = new Box(x0 + (30f * scale), y0 + (96f * scale), x0 + (481f * scale), y0 + (506f * scale));
            return (body, x0 + (BeeHingeX * scale), y0 + (BeeHingeY * scale));
        }

        /// <summary>A bee's wing at its hinge before its turn: 142 × 222, its hinge 71 from its left and 216 from its top.</summary>
        public static Box BeeWing(float hingeX, float hingeY, float scale) =>
            new Box(hingeX - (71f * scale), hingeY - (216f * scale), hingeX + (71f * scale), hingeY + (6f * scale));

        /// <summary>The chests' places on the bar: a meadow's done share of the fill's span (the owner's demo: 329, 510 and 708 on 153..743), for more meadows than his three evenly apart.</summary>
        public static float CheckpointShare(int meadow, int meadows) => meadow >= meadows - 1 ? 0.94f : meadows <= 3 ? (176f + ((357f - 176f) * meadow)) / 590f : 0.94f * (meadow + 1) / meadows;

        /// <summary>A chest's size on the bar beside his, smaller where many stand close.</summary>
        public static float ChestScale(int meadows) => Math.Min(1f, 0.94f * 694f / 98f / Math.Max(1, meadows));

        /// <summary>The bar's fill: the meadows done and the current one's catch, between its checkpoints (the last fills the span).</summary>
        public static float Progress(int meadow, int caught, int butterflies, int meadows)
        {
            if (meadows <= 0)
            {
                return 0f;
            }

            float from = meadow <= 0 ? 0f : CheckpointShare(meadow - 1, meadows);
            float to = meadow >= meadows - 1 ? 1f : CheckpointShare(meadow, meadows);
            float part = butterflies <= 0 ? 1f : Math.Max(0f, Math.Min(1f, caught / (float)butterflies));
            return from + ((to - from) * part);
        }

        /// <summary>The passage's camera pan (0 → 1, eased in and out) at its time <paramref name="t"/>.</summary>
        public static float Pan(float t) => t <= PanFrom ? 0f : t >= PanTo ? 1f : InOutCubic((t - PanFrom) / (PanTo - PanFrom));

        /// <summary>Quick then settling (0 → 1).</summary>
        public static float OutCubic(float x)
        {
            float u = 1f - Math.Max(0f, Math.Min(1f, x));
            return 1f - (u * u * u);
        }

        /// <summary>Slow, quick, slow (0 → 1).</summary>
        public static float InOutCubic(float x)
        {
            x = Math.Max(0f, Math.Min(1f, x));
            return x < 0.5f ? 4f * x * x * x : 1f - ((float)Math.Pow(-2f * x + 2f, 3) / 2f);
        }

        /// <summary>A pop's scale: up to 1.22 and back over <paramref name="seconds"/> (the chest reached, the goal turning).</summary>
        public static float Pop(float t, float seconds = 0.5f)
        {
            if (t < 0f || t >= seconds)
            {
                return 1f;
            }

            float x = t / seconds;
            return 1f + (0.22f * (float)Math.Sin(Math.PI * x) * (1f - (0.35f * x)));
        }

        /// <summary>The current net's breathing while it waits (a gentle 3 % over 1.6 s).</summary>
        public static float Breath(float now) => 1f + (0.03f * (float)Math.Sin(now * 2f * Math.PI / 1.6f));
    }
}
