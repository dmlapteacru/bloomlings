using System;
using System.Collections.Generic;
using System.Globalization;
using Bloomlings.Core.Rounds;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>One plank of the boarded-up place: its box before the turn, the turn round the box's middle, alpha and seed.</summary>
    public readonly struct RepairPlank
    {
        public RepairPlank(Box box, float degrees, float alpha, int seed)
        {
            Box = box;
            Degrees = degrees;
            Alpha = alpha;
            Seed = seed;
        }

        /// <summary>The plank's box, unturned (its length along X), centred where it lies.</summary>
        public Box Box { get; }

        /// <summary>The plank's turn round its middle, degrees.</summary>
        public float Degrees { get; }

        /// <summary>Its alpha (it fades as it pops off).</summary>
        public float Alpha { get; }

        /// <summary>The seed of its wood picture (<see cref="RepairLook.PlankKey"/>).</summary>
        public int Seed { get; }
    }

    /// <summary>
    /// Twig's repair of the fifth place (17 §8 «Twig Ремонт пятого места», spec 006 FR-071), the owner's look B of 2026-12-13
    /// («B — место заколочено досками крест-накрест»; the mock's frames in <c>product/previews/repair-place-2026-12-13/</c>): while
    /// broken the place at the row's right is an empty plate dimmed under two crossed honey planks with nails, and a tag on a nail
    /// in their crossing shows the repair's material as a cube with the count still to clear (<see cref="RoundAnimator.RepairLeft"/>),
    /// popping as each counted cube's spark lands. At the repair (<see cref="RoundAnimator.RepairSince"/>, <see cref="Seconds"/>):
    /// the tag fades up, Twig hops in from the right, two taps of his hammer, the planks pop off one after the other with dust, a
    /// glow, and Twig steps aside and fades. Presentation only: the place takes pods from the rules' event on. Positions are
    /// screen pixels from the place's plate box; both builds draw these poses (the playtest's <c>Kit.RepairPlace</c> /
    /// <c>Kit.RepairOver</c>, Unity's <c>RepairView</c>).
    /// </summary>
    public static class RepairLook
    {
        /// <summary>The asset slot of the boarded-up place and its repair.</summary>
        public const string Slot = "board.repair";

        /// <summary>How long the repair plays (seconds of display time, <see cref="RoundAnimator.RepairUs"/>).</summary>
        public const float Seconds = RoundAnimator.RepairUs / 1_000_000f;

        /// <summary>How long a counted cube's spark flies to the tag.</summary>
        public const float SparkSeconds = 0.6f;

        /// <summary>How long the tag pops after a counted cube.</summary>
        public const float PopSeconds = 0.25f;

        /// <summary>The planks' turn from level, degrees (one each way).</summary>
        public const float PlankDegrees = 38f;

        /// <summary>The hammer's two taps: from and to as shares of the repair.</summary>
        public const float HammerFrom = 0.18f;

        public const float HammerTo = 0.62f;

        public const int HammerTaps = 2;

        /// <summary>The repair's progress 0–1 from <paramref name="since"/> seconds (-1 before it, or with no repair playing).</summary>
        public static float Progress(float since) => since < 0f ? -1f : Clamp01(since / Seconds);

        /// <summary>How far the planks have popped off at <paramref name="q"/> (0 nailed, 1 gone).</summary>
        public static float PlanksOff(float q) => q < 0f ? 0f : Clamp01((q - 0.22f) / 0.45f);

        /// <summary>The dark veil over the boarded-up plate at <paramref name="q"/> (it lifts as the planks go).</summary>
        public static float Veil(float q) => 0.3f * (1f - Smooth(PlanksOff(q)));

        /// <summary>The plate's corner radius for the veil and the glow.</summary>
        public static float Radius(Box plate) => Math.Min(plate.Width, plate.Height) * 0.2f;

        /// <summary>Plank <paramref name="k"/> (0 or 1) over <paramref name="plate"/> at <paramref name="off"/>: lifting, turning and fading as it pops.</summary>
        public static RepairPlank Plank(Box plate, int k, float off)
        {
            float sz = Math.Min(plate.Width, plate.Height);
            float len = (float)Math.Sqrt((plate.Width * plate.Width) + (plate.Height * plate.Height)) * 0.92f;
            float th = sz * 0.24f;
            float t = Clamp01((off - (k * 0.18f)) / 0.7f);
            float side = k == 0 ? -1f : 1f;
            float lift = Smooth(t) * sz * 0.9f;
            float dx = side * Smooth(t) * sz * 0.7f;
            float degrees = (k == 0 ? PlankDegrees : -PlankDegrees) + (side * t * 40f);
            return new RepairPlank(Box.FromCenter(plate.CenterX + dx, plate.CenterY - lift, len, th), degrees, 1f - t, k + 1);
        }

        /// <summary>A plank's two nails along its length (shares of its length from its middle).</summary>
        public static readonly float[] NailsAlong = { -0.4f, 0.4f };

        /// <summary>A plank nail's radius over <paramref name="plate"/>.</summary>
        public static float PlankNail(Box plate) => Math.Max(2f, Math.Min(plate.Width, plate.Height) * 0.03f);

        /// <summary>The cache key of plank <paramref name="seed"/>'s wood picture.</summary>
        public static string PlankKey(int seed) => Slot + "/plank/" + seed.ToString(CultureInfo.InvariantCulture);

        /// <summary>Plank <paramref name="seed"/>'s wood picture (honey laminate, <see cref="UiRaster.Plank"/>).</summary>
        public static byte[] PlankPicture(int width, int height, int seed) =>
            UiRaster.Plank(width, height, Math.Min(width, height) * 0.22f, Math.Max(1f, Math.Min(width, height) * 0.06f), WoodTone.Light, seed);

        /// <summary>The tag's cube at rest over <paramref name="plate"/>: in the planks' crossing, a little low.</summary>
        public static Box Tag(Box plate)
        {
            float sz = Math.Min(plate.Width, plate.Height);
            return Box.FromCenter(plate.CenterX, plate.CenterY + (sz * 0.06f), sz * 0.46f, sz * 0.46f);
        }

        /// <summary>The nail the tag hangs from (screen point).</summary>
        public static (float X, float Y) Nail(Box plate)
        {
            Box tag = Tag(plate);
            return (tag.CenterX, tag.Top - (tag.Height * 0.3f));
        }

        /// <summary>The tag nail's radius.</summary>
        public static float NailSize(Box plate) => Math.Max(3f, Math.Min(plate.Width, plate.Height) * 0.035f);

        /// <summary>The strings' width.</summary>
        public static float StringWidth(Box plate) => Math.Max(1.5f, Math.Min(plate.Width, plate.Height) * 0.02f);

        /// <summary>The tag's sway at <paramref name="seconds"/>, degrees round the nail.</summary>
        public static float Sway(float seconds) => (float)Math.Sin(seconds * 1.7) * 4f;

        /// <summary>The tag's scale <paramref name="sinceCount"/> seconds after a counted cube (a pop).</summary>
        public static float TagScale(float sinceCount)
        {
            float pop = sinceCount >= 0f && sinceCount < PopSeconds ? 1f - (sinceCount / PopSeconds) : 0f;
            return 1f + (0.2f * (float)Math.Sin(pop * Math.PI));
        }

        /// <summary>The tag's alpha at <paramref name="q"/> (it fades early in the repair).</summary>
        public static float TagAlpha(float q) => q < 0f ? 1f : 1f - Clamp01(q / 0.18f);

        /// <summary>The tag's lift at <paramref name="q"/> (pixels up, as it fades).</summary>
        public static float TagLift(Box plate, float q) => q < 0f ? 0f : Smooth(q / 0.18f) * Math.Min(plate.Width, plate.Height) * 0.4f;

        /// <summary>
        /// A counted cube's spark <paramref name="since"/> seconds after its clear (null outside <see cref="SparkSeconds"/>): from
        /// its cell <paramref name="from"/> on an arc to the tag over <paramref name="plate"/>, shrinking a little; the board's
        /// <paramref name="cell"/> size.
        /// </summary>
        public static Box? Spark(Box plate, Box from, float since, float cell)
        {
            float k = since / SparkSeconds;
            if (k < 0f || k > 1f)
            {
                return null;
            }

            Box tag = Tag(plate);
            float e = Smooth(k);
            float x = from.CenterX + ((tag.CenterX - from.CenterX) * e);
            float y = from.CenterY + ((tag.CenterY - from.CenterY) * e) - ((float)Math.Sin(k * Math.PI) * cell * 3f);
            float r = Math.Max(5f, cell * 0.34f) * (1f - (0.35f * k)) * 1.4f;
            return Box.FromCenter(x, y, r * 2f, r * 2f);
        }

        /// <summary>The sparks of <paramref name="a"/>'s counted cubes flying now to the tag over <paramref name="plate"/> (none once the repair plays).</summary>
        public static void Sparks(RoundAnimator a, Box plate, RoundBoardLayout board, List<Box> into)
        {
            into.Clear();
            if (Progress(a.RepairSince()) >= 0f)
            {
                return;
            }

            foreach (int cell in a.RepairCells)
            {
                long at = a.ClearedAt(cell);
                if (at < 0 || at > a.Now)
                {
                    continue;
                }

                Box? spark = Spark(plate, board.CellBox(cell), (a.Now - at) / 1_000_000f, board.Cell);
                if (spark.HasValue)
                {
                    into.Add(spark.Value);
                }
            }

            // A jump into one of Drop's wells counts too: its spark leaves the well.
            foreach (RoundDelivery d in a.Deliveries)
            {
                Box? spark = d.Material == RoundMaterial.IndexOf(a.Level.Repair!.Code) && d.At <= a.Now ? Spark(plate, board.CellBox(d.Cell), (a.Now - d.At) / 1_000_000f, board.Cell) : null;
                if (spark.HasValue)
                {
                    into.Add(spark.Value);
                }
            }
        }

        /// <summary>Seconds since <paramref name="a"/>'s repair last counted a cube (negative: none yet).</summary>
        public static float SinceCount(RoundAnimator a)
        {
            long counted = a.RepairCountedAt;
            return counted < 0 ? -1f : (a.Now - counted) / 1_000_000f;
        }

        /// <summary>The cache key of a spark of material <paramref name="code"/> (<see cref="UiRaster.ShutterSpark"/>).</summary>
        public static string SparkKey(char code) => Slot + "/spark/" + code;

        /// <summary>Twig's box and alpha at <paramref name="q"/>: hopping in from the right, then stepping aside and fading (none before).</summary>
        public static (Box Hero, float Alpha) Hero(Box plate, float q)
        {
            if (q < 0f)
            {
                return (default, 0f);
            }

            Box cell = RoundLook.HeroCell(plate);
            float came = Smooth(q / 0.2f);
            float hop = (float)Math.Sin(came * Math.PI) * plate.Height * 0.12f;
            float f = Clamp01((q - 0.7f) / 0.3f);
            float e = Smooth(f);
            float sx = 0.6f * e;
            float sy = 0.08f * (float)Math.Sin(Math.PI * f);
            float dx = ((1f - came) * plate.Width * 0.9f) + (sx * plate.Width);
            float dy = -hop - (sy * plate.Height);
            return (cell.Offset(dx, dy), came * (1f - e));
        }

        /// <summary>The hammer's length over <paramref name="plate"/>.</summary>
        public static float HammerSize(Box plate) => Math.Min(plate.Width, plate.Height) * 0.4f;

        /// <summary>
        /// The hammer at <paramref name="q"/>: its angle (degrees from upright, round the hand), alpha (0 outside its taps) and
        /// the strike (0–1: 1 on the plank, else 0) that throws chips.
        /// </summary>
        public static (float Degrees, float Alpha, float Strike) Hammer(float q)
        {
            if (q < HammerFrom - 0.06f || q > HammerTo + 0.08f)
            {
                return (0f, 0f, 0f);
            }

            float t = Clamp01((q - HammerFrom) / (HammerTo - HammerFrom));
            // 1 raised (25°), 0 on the plank (120°): raised at the start and the end, down HammerTaps times between.
            float swing = (float)Math.Abs(Math.Cos(t * HammerTaps * Math.PI));
            float degrees = 25f + (95f * (1f - swing));
            float alpha = Clamp01(1f - ((Math.Abs(q - ((HammerFrom + HammerTo) / 2f)) - ((HammerTo - HammerFrom) / 2f)) / 0.06f));
            float strike = swing < 0.15f && t > 0.02f && t < 0.98f ? 1f - (swing / 0.15f) : 0f;
            return (degrees, alpha, strike);
        }

        /// <summary>The hammer's handle and head boxes (unturned: upright from the hand at (<paramref name="x"/>, <paramref name="y"/>)).</summary>
        public static (Box Handle, Box Head) HammerParts(float x, float y, float size)
        {
            float hw = size * 0.12f;
            return (new Box(x - (hw / 2f), y - (size * 0.85f), x + (hw / 2f), y + (size * 0.15f)),
                new Box(x - (size * 0.3f), y - (size * 1.0f), x + (size * 0.3f), y - (size * 0.72f)));
        }

        /// <summary>The chips of a strike: five stone crumbs round the hammer's head at (<paramref name="x"/>, <paramref name="y"/>).</summary>
        public static void Chips(float x, float y, Box plate, float strike, List<(float X, float Y, float R)> into)
        {
            into.Clear();
            if (strike <= 0f)
            {
                return;
            }

            float sz = Math.Min(plate.Width, plate.Height);
            for (int i = 0; i < 5; i++)
            {
                double ang = (i * Math.PI * 2.0 / 5.0) + 0.3;
                float d = sz * (0.1f + (0.12f * strike));
                into.Add((x + (float)(Math.Cos(ang) * d), y + (float)(Math.Sin(ang) * d * 0.6f), Math.Max(2f, sz * 0.025f)));
            }
        }

        /// <summary>Where the hammer's head strikes, for the hand at (<paramref name="x"/>, <paramref name="y"/>) turned <paramref name="degrees"/>.</summary>
        public static (float X, float Y) HammerTip(float x, float y, float size, float degrees)
        {
            double ra = (degrees - 90f) * Math.PI / 180.0;
            return (x + ((float)Math.Cos(ra) * size * 0.86f), y + ((float)Math.Sin(ra) * size * 0.86f));
        }

        /// <summary>The puffs of dust as the planks pop off (<paramref name="off"/>), round the plate.</summary>
        public static void Dust(Box plate, float off, List<ShutterBit> into)
        {
            into.Clear();
            if (off <= 0f || off >= 1f)
            {
                return;
            }

            float sz = Math.Min(plate.Width, plate.Height);
            float e = Smooth(off);
            for (int i = 0; i < 6; i++)
            {
                double ang = (i * Math.PI * 2.0 / 6.0) + 0.5;
                float d = sz * (0.2f + (0.45f * e));
                float r = sz * (0.16f + (0.1f * e));
                float x = plate.CenterX + (float)(Math.Cos(ang) * d);
                float y = plate.CenterY + (float)(Math.Sin(ang) * d * 0.7f) - (sz * 0.2f * e);
                into.Add(new ShutterBit(Box.FromCenter(x, y, r * 2f, r * 2f), 0f, 0.8f * (1f - e)));
            }
        }

        /// <summary>The glow over the place at <paramref name="q"/> (0–1, peaking as the planks are off).</summary>
        public static float Glow(float q) => q < 0f ? 0f : Math.Max(0f, 1f - Math.Abs((q - 0.6f) / 0.18f));

        private static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;

        private static float Smooth(float t)
        {
            t = Clamp01(t);
            return t * t * (3f - (2f * t));
        }
    }
}
