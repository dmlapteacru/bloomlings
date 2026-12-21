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

        // ---- Home's globe (the owner's word of 2026-12-21: "make it a bubble, with a small bounce and spin") ------------------

        /// <summary>
        /// The globe's size (share of the bubble's disc; the owner's word of 2026-12-21, "the globe is too big in the bubble": a
        /// round picture with no room round it fills the disc otherwise) and its middle (share of the disc from its top: in the
        /// part the label leaves free).
        /// </summary>
        public const float GlobeShare = 0.6f, GlobeMiddle = 0.42f;

        /// <summary>The globe's box in the bubble's <paramref name="disc"/>.</summary>
        public static Box GlobeBox(Box disc) =>
            Box.FromCenter(disc.CenterX, disc.Top + (disc.Height * GlobeMiddle), disc.Width * GlobeShare, disc.Width * GlobeShare);

        /// <summary>Seconds between the globe's bounces: calmer at rest, more often while a piece can be built.</summary>
        public const float GlobeEvery = 5f, GlobeCallingEvery = 3f;

        /// <summary>One bounce: a crouch, the hop with a whole turn, the landing's squash and a small rebound.</summary>
        public const float GlobeSeconds = 1.1f;

        /// <summary>The share of <see cref="GlobeSeconds"/> each part ends at.</summary>
        public const float GlobeCrouch = 0.12f, GlobeLand = 0.66f, GlobeSettle = 0.8f;

        /// <summary>The hop's height and the rebound's (shares of the picture's height), the squash's depth.</summary>
        public const float GlobeHop = 0.16f, GlobeRebound = 0.035f, GlobeSquash = 0.1f;

        /// <summary>
        /// The globe's life at <paramref name="seconds"/> (each bubble on its own <paramref name="phase"/>): the bubbles' slow bob,
        /// and every <see cref="GlobeEvery"/> (<see cref="GlobeCallingEvery"/> while <paramref name="calling"/>) seconds a bounce:
        /// it crouches, hops while it turns once round (eased in and out, so it starts and lands still), squashes on landing and
        /// rebounds a little. Returns the lift (share of its height, up positive), the squash about its feet and the spin in
        /// degrees about its middle (clockwise).
        /// </summary>
        public static (float Lift, float ScaleX, float ScaleY, float Spin) Globe(float seconds, float phase, bool calling)
        {
            float bob = 0.015f * (float)Math.Sin((seconds + phase) * Math.PI * 2 / 3.2);
            float every = calling ? GlobeCallingEvery : GlobeEvery;
            float t = (seconds + (phase * 1.7f)) % every;
            if (t < 0f)
            {
                t += every;
            }

            if (t >= GlobeSeconds)
            {
                return (bob, 1f, 1f, 0f);
            }

            float u = t / GlobeSeconds;
            if (u < GlobeCrouch)
            {
                float c = (float)Math.Sin(u / GlobeCrouch * Math.PI);
                return (bob, 1f + (GlobeSquash * 0.6f * c), 1f - (GlobeSquash * c), 0f);
            }

            if (u < GlobeLand)
            {
                float k = (u - GlobeCrouch) / (GlobeLand - GlobeCrouch);
                float eased = k * k * (3f - (2f * k));
                // Stretched a little rising and falling, round at the top and on the ground.
                float stretch = 0.05f * Math.Abs((float)Math.Sin(k * Math.PI * 2));
                return (bob + (GlobeHop * (float)Math.Sin(k * Math.PI)), 1f - stretch, 1f + stretch, 360f * eased);
            }

            if (u < GlobeSettle)
            {
                float s = (float)Math.Sin((u - GlobeLand) / (GlobeSettle - GlobeLand) * Math.PI);
                return (bob, 1f + (GlobeSquash * 0.8f * s), 1f - (GlobeSquash * s), 0f);
            }

            float r = (u - GlobeSettle) / (1f - GlobeSettle);
            return (bob + (GlobeRebound * (float)Math.Sin(r * Math.PI)), 1f, 1f, 0f);
        }

        // ---- The page (the owner's word of 2026-12-21) ---------------------------------------------------------------------

        /// <summary>
        /// The header's and the footer's sizes in reference units: the bar's gap under the safe area's top and the band's under the
        /// bar, the footer's gap over its buttons and under them, and how much of the park under the added sky may hide under the
        /// header before the scene is made smaller (its own sky; on a short phone the rest is kept and the sides are mirrored).
        /// </summary>
        public const float BandBarTop = 14f, BandUnder = 18f, MaxHidden = 0.18f;

        /// <summary>
        /// Earth Day's page (the owner's word of 2026-12-21: "the picture is not tall enough, so the header is stretched; put a solid
        /// background there, remove the logo, keep only the progress and the shovels at the top, move info, the magnifier and the
        /// close to the footer"; then "instead of the cross, the red back; info and the magnifier to the right"): a solid header with
        /// the chests' bar and the shovels' plaque only, a solid footer with the red back at the left, the time left in the middle and
        /// (i) and the magnifier at the right, and between them the scene as wide as the screen standing on the footer, its
        /// sky hidden under the header: the sky <paramref name="sky"/> the owner's taller parks of 2026-12-21 add, and at most
        /// <see cref="MaxHidden"/> of the park under it (else the scene is made smaller and its sides mirrored). No logo (an empty box
        /// under the header). The caption and the start over stand over the footer.
        /// </summary>
        public static MakeoverRegions Page(Box screen, Box safe, float u, float sceneWidth, float sceneHeight, float sky = 0f)
        {
            float side = MakeoverLook.BarSide * u;
            float barTop = safe.Top + (BandBarTop * u);
            float plaqueRight = safe.Right - side, plaqueLeft = plaqueRight - (MakeoverLook.PlaqueWidth * u);
            var bar = new Box(safe.Left + side, barTop, plaqueLeft - (MakeoverLook.PlaqueGap * u), barTop + (MakeoverLook.BarHeight * u));
            Box plaque = Box.FromCenter((plaqueLeft + plaqueRight) / 2f, bar.CenterY, MakeoverLook.PlaqueWidth * u, MakeoverLook.PlaqueHeight * u);
            var header = new Box(screen.Left, screen.Top, screen.Right, bar.Bottom + (BandUnder * u));

            // The red back at the left, the time, (i) and the magnifier at the right (the owner's word of 2026-12-21).
            (Box footer, Box close, Box timer, Box info) = MakeoverLook.Footer(screen, safe, u);

            float room = Math.Max(1f, footer.Top - header.Bottom);
            float scale = Math.Min(screen.Width / sceneWidth, room / ((sceneHeight - sky) * (1f - MaxHidden)));
            float sw = sceneWidth * scale, sh = sceneHeight * scale;
            var scene = new Box(screen.CenterX - (sw / 2f), footer.Top - sh, screen.CenterX + (sw / 2f), footer.Top);

            var logo = new Box(safe.CenterX, header.Bottom, safe.CenterX, header.Bottom);
            float gap = MakeoverLook.Gap * u;
            Box again = Box.FromCenter(safe.CenterX, footer.Top - gap - (MakeoverLook.AgainHeight * u / 2f), MakeoverLook.AgainWidth * u, MakeoverLook.AgainHeight * u);
            var caption = new Box(safe.Left + side, again.Top - gap - (MakeoverLook.CaptionHeight * u), safe.Right - side, again.Top - gap);
            return new MakeoverRegions(screen, safe, scene, scale, u, info, close, logo, bar, plaque, timer, caption, again, header, footer);
        }

        /// <summary>How tall the soft shade each band casts on the scene is (reference units).</summary>
        public const float BandShade = 26f;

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

            return Math.Max(seconds, step == EarthDayPlan.CleanupStep ? CleanupSeconds : 0f);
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
        public static readonly (float X, float Y) LawnAnchor = (444f, EarthDayScene.Sky + 1420f);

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

        /// <summary>
        /// The bin the litter is swept into (the owner's word and pictures of 2026-12-21: "too many taps to clear the litter; two or
        /// three taps for all of it; a broom sweeping, or the wind carrying it all into the bin"): its box in the scene (scene pixels),
        /// on the lawn at the path's right, standing on its foot; the litter drops into its mouth.
        /// </summary>
        public static readonly Box BinBox = Box.FromCenter(775f, EarthDayScene.Sky + 1575f - (BinHeight / 2f), BinWidth, BinHeight);

        /// <summary>The bin's size in the scene (its picture's 384 × 437).</summary>
        public const float BinWidth = 150f, BinHeight = 150f * 437f / 384f;

        /// <summary>The point inside the bin's rim the litter falls into (scene pixels).</summary>
        public static (float X, float Y) Mouth => (BinBox.CenterX, BinBox.Top + (BinBox.Height * 0.14f));

        /// <summary>The litter in three piles (the owner's "two or three taps"), each swept by one tap, the farthest from the bin first.</summary>
        public const int PileCount = 3;

        /// <summary>
        /// The cleanup's piles: its items by height in the park (the top, the middle and the bottom of the path, four each), each in
        /// the order the broom takes them, the farthest from the bin first.
        /// </summary>
        public static readonly string[][] Piles = MakePiles();

        private static string[][] MakePiles()
        {
            var items = new List<string>(EarthDayScene.Cleanup);
            items.Sort((a, b) => ItemCentre(a).Y.CompareTo(ItemCentre(b).Y));
            var piles = new string[PileCount][];
            int per = (items.Count + PileCount - 1) / PileCount;
            for (int k = 0; k < PileCount; k++)
            {
                int from = Math.Min(items.Count, k * per), to = Math.Min(items.Count, from + per);
                var pile = items.GetRange(from, to - from);
                pile.Sort((a, b) => DistanceToBin(b).CompareTo(DistanceToBin(a)));
                piles[k] = pile.ToArray();
            }

            return piles;
        }

        private static float DistanceToBin(string id)
        {
            (float x, float y) = ItemCentre(id);
            (float mx, float my) = Mouth;
            return (float)Math.Sqrt(((x - mx) * (x - mx)) + ((y - my) * (y - my)));
        }

        /// <summary>The pile holding <paramref name="id"/> (an empty one for an id that is no litter).</summary>
        public static IReadOnlyList<string> Pile(string id)
        {
            foreach (string[] pile in Piles)
            {
                if (Array.IndexOf(pile, id) >= 0)
                {
                    return pile;
                }
            }

            return Array.Empty<string>();
        }

        /// <summary>
        /// The sweep's timing (seconds): the broom coming in, each stroke (the broom moving onto the next item and flicking it), the
        /// item's flight in an arc into the bin after its stroke begins, the bin's bump on each landing, and the bin leaving once the
        /// last item is in.
        /// </summary>
        public const float BroomIn = 0.18f, Stroke = 0.2f, FlickAt = 0.06f, FlightSeconds = 0.55f, BumpSeconds = 0.25f, BinLeave = 0.45f;

        /// <summary>When item <paramref name="k"/> of a sweep leaves the ground (seconds after the tap).</summary>
        public static float FlightStart(int k) => BroomIn + (k * Stroke) + FlickAt;

        /// <summary>When item <paramref name="k"/> of a sweep lands in the bin.</summary>
        public static float Landing(int k) => FlightStart(k) + FlightSeconds;

        /// <summary>How long a sweep of <paramref name="count"/> items shows (taps and hands wait meanwhile).</summary>
        public static float SweepSeconds(int count) => Landing(Math.Max(1, count) - 1) + BumpSeconds;

        /// <summary>How long the cleanup's last tap shows: its sweep, then the bin leaving (the cleanup step's appearance).</summary>
        public static float CleanupSeconds => SweepSeconds(Piles[0].Length) + BinLeave;

        /// <summary>
        /// Item <paramref name="k"/> of a sweep <paramref name="t"/> seconds after its tap: in place before its flight (null: gone in
        /// the bin), else on an arc from (<paramref name="x"/>, <paramref name="y"/>) up and into the bin's mouth, turning and
        /// shrinking to 60 %; <c>Into</c> once it drops past the rim (drawn under the bin then).
        /// </summary>
        public static (float X, float Y, float Scale, float Turn, bool Into, float Shadow)? Flight(int k, float t, float x, float y)
        {
            float u = (t - FlightStart(k)) / FlightSeconds;
            if (u <= 0f)
            {
                return (x, y, 1f, 0f, false, 1f);
            }

            if (u >= 1f)
            {
                return null;
            }

            (float mx, float my) = Mouth;
            float dx = mx - x, dy = my - y, dist = (float)Math.Sqrt((dx * dx) + (dy * dy));
            float cx = (x + mx) / 2f, cy = Math.Min(y, my) - Math.Max(130f, dist * 0.38f);
            float e = u * u * (3f - (2f * u)) * 0.35f + (u * 0.65f);
            float a = 1f - e;
            float px = (a * a * x) + (2f * a * e * cx) + (e * e * mx), py = (a * a * y) + (2f * a * e * cy) + (e * e * my);
            float turn = (dx >= 0f ? 1f : -1f) * 300f * e;
            return (px, py, 1f - (0.4f * e), turn, u > 0.84f, Math.Max(0f, 1f - (u * 5f)));
        }

        /// <summary>
        /// The broom during a sweep of the items at <paramref name="points"/> (scene pixels, the broom's order) <paramref name="t"/>
        /// seconds after the tap: where its bristles are, its swing (degrees), its opacity and its size share (it pops in, moves onto
        /// each item in turn flicking it, then fades out on its way to the bin); null once it is gone.
        /// </summary>
        public static (float X, float Y, float Swing, float Alpha, float Scale)? Broom(IReadOnlyList<(float X, float Y)> points, float t)
        {
            int n = points.Count;
            if (n == 0 || t < 0f)
            {
                return null;
            }

            float end = BroomIn + (n * Stroke), fade = 0.3f;
            if (t >= end + fade)
            {
                return null;
            }

            if (t < BroomIn)
            {
                float a = t / BroomIn;
                return (points[0].X, points[0].Y, -18f * (1f - a), a, 0.7f + (0.3f * a));
            }

            if (t >= end)
            {
                float f = (t - end) / fade;
                (float mx, float my) = Mouth;
                (float lx, float ly) = points[n - 1];
                return (lx + ((mx - lx) * 0.25f * f), ly + ((my - ly) * 0.25f * f), 10f * f, 1f - f, 1f);
            }

            float st = (t - BroomIn) / Stroke;
            int k = Math.Min(n - 1, (int)st);
            float frac = st - k;
            (float fx, float fy) = k == 0 ? points[0] : points[k - 1];
            (float tx, float ty) = points[k];
            float m = Math.Min(1f, frac / 0.45f);
            m = m * m * (3f - (2f * m));
            float swing = -26f * (float)Math.Sin(frac * Math.PI * 2d) * (frac < 0.5f ? 1f : 0.6f);
            return (fx + ((tx - fx) * m), fy + ((ty - fy) * m), swing, 1f, 1f);
        }

        /// <summary>The bin's squash after a landing <paramref name="since"/> seconds ago: its width and height shares about its foot.</summary>
        public static (float X, float Y) Bump(float since)
        {
            if (since < 0f || since >= BumpSeconds)
            {
                return (1f, 1f);
            }

            float b = (float)Math.Sin(Math.PI * since / BumpSeconds) * (1f - (since / BumpSeconds));
            return (1f + (0.1f * b), 1f - (0.12f * b));
        }

        /// <summary>The bin leaving <paramref name="since"/> seconds after its last item landed: its scale and opacity (a little hop, then gone).</summary>
        public static (float Scale, float Alpha) Leave(float since)
        {
            if (since <= 0f)
            {
                return (1f, 1f);
            }

            float f = Clamp01(since / BinLeave);
            float scale = f < 0.3f ? 1f + (0.12f * (f / 0.3f)) : 1.12f * (1f - ((f - 0.3f) / 0.7f));
            return (Math.Max(0f, scale), 1f - (f * f));
        }

        /// <summary>A dust puff behind the broom's stroke <paramref name="since"/> seconds after it began: its rise (scene pixels), size share and opacity.</summary>
        public static (float Up, float Size, float Alpha)? Puff(float since)
        {
            const float seconds = 0.42f;
            if (since < 0f || since >= seconds)
            {
                return null;
            }

            float f = since / seconds;
            return (26f * f, 0.5f + (0.8f * f), 0.55f * (1f - f));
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
        public static readonly (float X, float Y) CleanupStart = (EarthDayScene.Width / 2f, EarthDayScene.Sky + ((EarthDayScene.Height - EarthDayScene.Sky) * 0.68f));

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

        /// <summary>The owner's sketch over the scene: his drawing is the park of his scene.json (887 × 1774), aligned with it under the sky his taller parks add.</summary>
        public static Box SketchBox(MakeoverRegions r) =>
            MakeoverLook.SceneBox(r, 0f, EarthDayScene.Sky, EarthDayScene.Width, EarthDayScene.Height - EarthDayScene.Sky);

        /// <summary>The magnifier: the info button's size, at its right (the footer's right corner).</summary>
        public static Box Magnifier(MakeoverRegions r) => MakeoverLook.Magnifier(r);

        /// <summary>The sketch's caption, a pill over the scene's foot (over the caption's place, above the page's bottom).</summary>
        public static Box SketchCaption(MakeoverRegions r) => r.Caption;
    }
}
