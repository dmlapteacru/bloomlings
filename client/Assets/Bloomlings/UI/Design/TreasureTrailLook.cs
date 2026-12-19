using System;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The board's one transform (the brief's §3: "apply one transform with fill and edge cropping to the sea and the shore"): the
    /// owner's 512 × 1024 layout units (<see cref="TreasureTrailLayout"/>) scaled to cover the screen, the sides cropped on a narrow
    /// phone, the top and bottom on a wide one, Twig's line kept near the screen's lower third. Engine-free.
    /// </summary>
    public readonly struct TreasureWorld
    {
        public TreasureWorld(float scale, float left, float top)
        {
            Scale = scale;
            Left = left;
            Top = top;
        }

        /// <summary>Pixels a layout unit, and where the layout's origin lands.</summary>
        public float Scale { get; }

        public float Left { get; }

        public float Top { get; }

        public float X(float u) => Left + (u * Scale);

        public float Y(float v) => Top + (v * Scale);

        /// <summary>A layout box (centre, width, height) on the screen.</summary>
        public Box Box(float cx, float cy, float w, float h) => Design.Box.FromCenter(X(cx), Y(cy), w * Scale, h * Scale);

        /// <summary>A layout box given as the config's [centre x, centre y, width, height].</summary>
        public Box Box(float[] xywh) => Box(xywh[0], xywh[1], xywh[2], xywh[3]);

        /// <summary>The screen point's layout units.</summary>
        public float U(float x) => (x - Left) / Scale;

        public float V(float y) => (y - Top) / Scale;
    }

    /// <summary>A cell on the board this frame (layout units): its centre and its width (a platform is <see cref="TreasureTrailLook.PlatformAspect"/> of it tall).</summary>
    public readonly struct TreasureCellPose
    {
        public TreasureCellPose(float x, float y, float w)
        {
            X = x;
            Y = y;
            W = w;
        }

        public float X { get; }

        public float Y { get; }

        public float W { get; }
    }

    /// <summary>
    /// Treasure Trail's page (<see cref="TreasureTrailLook.Page"/>): the header (the game's blue info button, the owner's logo, the
    /// red round close), the time left under the logo, the bottom row (the map's scroll in the game's round button, Roll on the
    /// green pill with the die, the dice left), the die's face over Roll while a roll runs, and the board's transform.
    /// </summary>
    public sealed record TreasureRegions(Box Screen, Box Safe, TreasureWorld World, Box Info, Box Close, Box Logo, Box Timer,
        Box Scroll, Box Roll, Box Count, Box Face, Box Empty);

    /// <summary>
    /// The map popup (<see cref="TreasureTrailLook.Map"/>): the owner's layout units fitted to the safe area (the parchment whole
    /// with a margin), the parchment, the title, the red round close, the count at the bottom.
    /// </summary>
    public sealed record TreasureMapRegions(TreasureWorld Frame, Box Parchment, Box Title, Box Close, Box Count);

    /// <summary>
    /// Treasure Trail · Pirate Adventure (the owner's pack "V5 Light" of 2026-12-19; his brief TreasureTrail_Agent.md §3–§5, his
    /// motion demo Preview.html), engine-free: the Light board (a static sea and shore, a region's change cross-faded, the ship
    /// bobbing in the day's regions), the perspective path (the demo's <c>point</c>: cells ahead squeezed to the horizon, behind
    /// spread down, their offsets alternating between regions; a fork's two branches side by side), Twig's hop (0.59 s, an arc and
    /// a squash), the fog, the reward island and its chest on the approach, the page's regions, the map's frame, its dashed route
    /// split by arc length and the marker's place, and the timings of the chest's opening and the final.
    /// </summary>
    public static class TreasureTrailLook
    {
        // ---- The board ------------------------------------------------------------------------------------------------------

        /// <summary>Twig's feet in layout units (the demo's 647) and the cells' line (650).</summary>
        public const float FeetY = 647f, LineY = 650f;

        /// <summary>The demo's perspective: the horizon's rise, its curve, the cells' spread behind, a cell's width at Twig and its drop a step, the widest, the offsets' squeeze.</summary>
        public const float Rise = 490f, Curve = 2.1f, Behind = 105f, Width0 = 150f, WidthStep = 10.9f, WidthMax = 189f, Squeeze = 0.59f, Ahead = 10f;

        /// <summary>A platform's height share of its width (the brief's "about 56%", the demo's .558), a bridge's width share (42%).</summary>
        public const float PlatformAspect = 0.558f, BridgeShare = 0.415f;

        /// <summary>A fork's two branches: how far each stands from their middle (a share of the cell's width), their middle drawn toward the board's.</summary>
        public const float BranchSpread = 0.6f, BranchPull = 0.45f;

        /// <summary>Twig's height in layout units, his breath, his hop's lift and squash, his place beside a chest.</summary>
        public const float TwigHeight = 145f, Breath = 2f, Lift = 89f, Squash = 9f, BesideChest = 82f, BesideChestUp = 12f;

        /// <summary>The landing's squash after a hop, and Twig's wave every 6 s for 1.55 s.</summary>
        public const float LandSquashSeconds = 0.16f, WaveCycle = 6f, WaveSeconds = 1.55f;

        /// <summary>The smooth step of the demo (<c>ease</c>).</summary>
        public static float Ease(float x)
        {
            float c = Clamp01(x);
            return c * c * (3f - (2f * c));
        }

        public static float Clamp01(float x) => x < 0f ? 0f : x > 1f ? 1f : x;

        /// <summary>
        /// The board's transform on a <paramref name="screen"/>: the layout covering it (<c>max</c> of the two scales), centred across,
        /// and down so that Twig's line falls about 0.66 of the way down, never leaving a gap at the top or the bottom.
        /// </summary>
        public static TreasureWorld World(Box screen)
        {
            float s = Math.Max(screen.Width / TreasureTrailLayout.Width, screen.Height / TreasureTrailLayout.Height);
            float left = screen.Left + ((screen.Width - (TreasureTrailLayout.Width * s)) / 2f);
            float top = (screen.Top + (screen.Height * 0.66f)) - (LineY * s);
            float lowest = screen.Bottom - (TreasureTrailLayout.Height * s);
            top = Math.Min(screen.Top, Math.Max(lowest, top));
            return new TreasureWorld(s, left, top);
        }

        /// <summary>
        /// A cell's sideways place on the path before the perspective (the demo's <c>pathX</c>): the board's middle plus the region's
        /// offset of the cell's place in it, its sign alternating from one region to the next (a chest's step belongs to the next).
        /// </summary>
        public static float PathX(TreasureExpedition route, int step)
        {
            int z = 0, start = 0;
            for (int k = 0; k < route.Stages.Count; k++)
            {
                if (route.Stages[k].End <= step)
                {
                    z = k + 1;
                    start = route.Stages[k].End;
                }
            }

            float[] offsets = TreasureTrailLayout.OffsetX;
            int i = ((step - start) % offsets.Length + offsets.Length) % offsets.Length;
            return (TreasureTrailLayout.Width / 2f) + ((z % 2 == 1 ? -1f : 1f) * offsets[i]);
        }

        /// <summary>
        /// Cell <paramref name="step"/> seen from Twig at <paramref name="p"/> (his step plus the hop's eased share; the brief's §3):
        /// with d = step − p and k = clamp01(d / 10), y = 650 − 490 (1 − (1 − k)^2.1) ahead and 650 − 105 d behind, the width
        /// min(189, 150 − 10.9 d), the offset from the middle times (1 − 0.59 k).
        /// </summary>
        public static TreasureCellPose Point(TreasureExpedition route, int step, float p)
        {
            float d = step - p, k = Clamp01(d / Ahead);
            float y = d < 0f ? LineY - (d * Behind) : LineY - (Rise * (1f - (float)Math.Pow(1f - k, Curve)));
            float w = Math.Min(WidthMax, Width0 - (WidthStep * d));
            float mid = TreasureTrailLayout.Width / 2f;
            float x = mid + ((PathX(route, step) - mid) * (1f - (Squeeze * k)));
            return new TreasureCellPose(x, y, w);
        }

        /// <summary>
        /// A cell on a branch: a fork's cells stand side by side round their middle (drawn toward the board's), the left branch's
        /// to the left; off a fork, or on no branch, the path's cell.
        /// </summary>
        public static TreasureCellPose Point(TreasureExpedition route, int step, TreasureBranch branch, float p)
        {
            TreasureCellPose c = Point(route, step, p);
            if (branch == TreasureBranch.None || route.ForkHolding(step) < 0)
            {
                return c;
            }

            float mid = TreasureTrailLayout.Width / 2f;
            float middle = mid + ((c.X - mid) * BranchPull);
            float side = (branch == TreasureBranch.Left ? -1f : 1f) * c.W * BranchSpread;
            return new TreasureCellPose(middle + side, c.Y, c.W);
        }

        /// <summary>A platform's box (layout units).</summary>
        public static (float X, float Y, float W, float H) Platform(TreasureCellPose c) => (c.X, c.Y, c.W, c.W * PlatformAspect);

        /// <summary>
        /// A cell's alpha at <paramref name="p"/> (the demo's: cells rise out of the horizon as they come within ten steps, the
        /// ones further hidden).
        /// </summary>
        public static float CellAlpha(int step, float p) => Ease((Ahead - step + p) / 2f);

        /// <summary>A prize's alpha on its cell: gone as Twig lands on it.</summary>
        public static float PrizeAlpha(int step, float p) => 1f - Ease(p - step + 1f);

        /// <summary>Whether a cell <paramref name="step"/> shows its prize from <paramref name="position"/> (the next <see cref="TreasureTrailConfig.RevealAhead"/>), else the unknown sign.</summary>
        public static bool Revealed(int step, int position) => step - position <= TreasureTrailConfig.RevealAhead;

        /// <summary>The fog's strength over the horizon (the demo's): thick while the region's chest is more than three steps off, gone near it, back during the cross-fade.</summary>
        public static float Fog(float end, float p, float cross) => Clamp01(((end - p - 3f) / 3f) + cross);

        /// <summary>The two fog bands (layout units, centre, width, height) and their alphas at full fog.</summary>
        public static readonly float[] FogNear = { 256f, 182f, 667f, 174f }, FogFar = { 256f, 146f, 660f, 137f };

        public const float FogNearAlpha = 0.88f, FogFarAlpha = 0.53f;

        // ---- The hop --------------------------------------------------------------------------------------------------------

        /// <summary>A hop's share done <paramref name="since"/> its start, eased (the path moves by it).</summary>
        public static float HopShare(float since) => Ease(since / TreasureTrailLayout.HopSeconds);

        /// <summary>Twig's lift (a share: 4u(1 − u), the arc) <paramref name="since"/> the hop's start.</summary>
        public static float HopLift(float since)
        {
            float u = Clamp01(since / TreasureTrailLayout.HopSeconds);
            return 4f * u * (1f - u);
        }

        /// <summary>
        /// Twig's squash (layout units off his height): the crouch of the take-off (the demo's first fifth of the hop) and a short
        /// one on landing (<see cref="LandSquashSeconds"/>).
        /// </summary>
        public static float HopSquash(float sinceHop, float sinceLand)
        {
            float s = 0f;
            if (sinceHop >= 0f && sinceHop < TreasureTrailLayout.HopSeconds)
            {
                s = (float)Math.Sin(Clamp01(sinceHop / TreasureTrailLayout.HopSeconds * 5f) * Math.PI);
            }

            if (sinceLand >= 0f && sinceLand < LandSquashSeconds)
            {
                s = Math.Max(s, (float)Math.Sin(sinceLand / LandSquashSeconds * Math.PI));
            }

            return Squash * s;
        }

        // ---- The ship -------------------------------------------------------------------------------------------------------

        /// <summary>The ship's bob (layout units) and roll (degrees) at <paramref name="t"/> seconds: ±2 and ±1.5° over 5.6 s, the roll a little ahead.</summary>
        public static (float Bob, float Roll) Ship(float t)
        {
            double a = 2.0 * Math.PI * t / TreasureTrailLayout.ShipPeriod;
            return (TreasureTrailLayout.ShipBob * (float)Math.Sin(a), TreasureTrailLayout.ShipRoll * (float)Math.Sin(a + 0.45));
        }

        /// <summary>Whether a region's sea carries the ship.</summary>
        public static bool HasShip(string regionId) => Array.IndexOf(TreasureTrailLayout.ShipRegions, regionId) >= 0;

        /// <summary>A region's sea box (layout units).</summary>
        public static float[] Sea(string regionId) => regionId switch
        {
            "Cove" => TreasureTrailLayout.SeaCove,
            "Moon" => TreasureTrailLayout.SeaMoon,
            _ => TreasureTrailLayout.SeaBay,
        };

        // ---- The reward island --------------------------------------------------------------------------------------------

        /// <summary>The island's widest (layout units) and its pictures' aspects are their own.</summary>
        public const float IslandWidth = 478f;

        /// <summary>
        /// The reward island at a chest's cell <paramref name="c"/>, <paramref name="d"/> steps ahead (the demo's <c>island</c>): its
        /// scale growing from 0.24 as it comes within seven steps, its alpha, its centre, and the chest's place and width on it.
        /// </summary>
        public static (float Scale, float Alpha, float X, float Y, float W, float ChestX, float ChestY, float ChestW) Island(TreasureCellPose c, float d)
        {
            float scale = 0.24f + (0.76f * Ease(1f - (Math.Max(0f, d) / 7f)));
            float w = IslandWidth * scale;
            float alpha = Ease((8f - d) / 2f) * Ease((d + 3f) / 1.6f);
            float cy = c.Y - (w * 0.205f);
            float chestX = c.X + (scale * Ease(1f - d) * 42f);
            float chestY = cy - (w * 0.027f);
            return (scale, alpha, c.X, cy, w, chestX, chestY, w * 0.32f);
        }

        // ---- A chest's opening and the final ------------------------------------------------------------------------------

        /// <summary>
        /// A chest's moments from Twig's landing at it (the demo's): its hop between <see cref="ChestHopFrom"/> and
        /// <see cref="ChestHopTo"/>, the closed picture turning open at <see cref="OpenAt"/>, the prizes flying out until
        /// <see cref="FlyTo"/>, the reward popup with Claim at <see cref="PopupAt"/>.
        /// </summary>
        public const float ChestHopFrom = 0.47f, ChestHopTo = 0.95f, OpenAt = 0.79f, FlyTo = 1.64f, PopupAt = 1.66f, ChestHopHeight = 23f;

        /// <summary>The final's: its sparkles at the opening, Twig's joy, its reward window a little later.</summary>
        public const float FinalPopupAt = 2.2f;

        /// <summary>The chest's hop (0–1) <paramref name="since"/> the landing.</summary>
        public static float ChestHop(float since) => since < ChestHopFrom || since > ChestHopTo ? 0f
            : (float)Math.Sin(Math.PI * Clamp01((since - ChestHopFrom) / (ChestHopTo - ChestHopFrom)));

        /// <summary>
        /// Prize <paramref name="i"/> of <paramref name="count"/> flying out of the chest <paramref name="since"/> the landing: its
        /// offset (layout units, from the chest's middle), its alpha and its scale; null before the opening and after the flight.
        /// </summary>
        public static (float Dx, float Dy, float Alpha, float Scale)? Fly(int i, int count, float since)
        {
            float u = (since - OpenAt) / (FlyTo - OpenAt);
            if (u < 0f || u > 1f)
            {
                return null;
            }

            float spread = count <= 1 ? 0f : ((i / (float)(count - 1)) - 0.5f) * 2f;
            float dx = spread * 120f * Ease(u * 1.4f);
            float dy = -(float)Math.Sin(Math.PI * Math.Min(1f, u * 1.2f)) * (110f + (30f * (i % 2))) - (u * 24f);
            float alpha = 1f - (float)Math.Pow(u, 4);
            return (dx, dy, alpha, 0.7f + (0.4f * Ease(u * 2f)));
        }

        // ---- The die --------------------------------------------------------------------------------------------------------

        /// <summary>The die's moments: its spin and the pause before the first hop (the demo's .46 and .65 s).</summary>
        public const float SpinSeconds = 0.46f, DiceSeconds = 0.65f;

        /// <summary>The face shown <paramref name="since"/> the roll (1–4: spinning through them, then the roll's) and its turn (degrees).</summary>
        public static (int Face, float Degrees) Face(int roll, float since)
        {
            float z = Clamp01(since / SpinSeconds);
            int face = z < 1f ? 1 + ((int)(z * 10f) % 4) : roll;
            return (face, 360f * Ease(z));
        }

        // ---- The page -------------------------------------------------------------------------------------------------------

        /// <summary>
        /// The header's and the bottom row's sizes in reference units (a 1080 px page): the side margin and the gap over the
        /// buttons, the round buttons, the logo's highest, the timer's pill, Roll's pill, the scroll's round button, the dice's pill,
        /// the die's face and the gap under the bottom row.
        /// </summary>
        public const float HeaderSide = 24f, HeaderTop = 12f, ButtonSize = 112f, LogoHeight = 250f, TimerWidth = 330f, TimerHeight = 76f,
            RollWidth = 540f, RollHeight = 168f, ScrollSize = 196f, CountWidth = 210f, CountHeight = 96f, FaceSize = 210f, BottomGap = 34f;

        /// <summary>The owner's logo's aspect (1536 × 480 as shipped).</summary>
        public const float LogoAspect = 1536f / 480f;

        /// <summary>The page's regions on a <paramref name="screen"/> with its <paramref name="safe"/> area (<paramref name="u"/> px a reference unit).</summary>
        public static TreasureRegions Page(Box screen, Box safe, float u)
        {
            float top = safe.Top + (HeaderTop * u), side = HeaderSide * u, button = ButtonSize * u;
            var info = new Box(safe.Left + side, top, safe.Left + side + button, top + button);
            var close = new Box(safe.Right - side - button, top, safe.Right - side, top + button);
            float room = close.Left - info.Right - (24f * u);
            float logoH = Math.Min(LogoHeight * u, room / LogoAspect), logoW = logoH * LogoAspect;
            float logoTop = safe.Top + (Math.Max(0f, HeaderTop - 6f) * u);
            var logo = new Box(safe.CenterX - (logoW / 2f), logoTop, safe.CenterX + (logoW / 2f), logoTop + logoH);
            Box timer = Box.FromCenter(safe.CenterX, logo.Bottom + ((4f + (TimerHeight / 2f)) * u), TimerWidth * u, TimerHeight * u);

            float bottom = safe.Bottom - (BottomGap * u);
            float rowY = bottom - (Math.Max(RollHeight, ScrollSize) * u / 2f);
            Box roll = Box.FromCenter(safe.CenterX + (20f * u), rowY, RollWidth * u, RollHeight * u);
            Box scroll = Box.FromCenter(safe.Left + side + (ScrollSize * u / 2f), rowY, ScrollSize * u, ScrollSize * u);
            Box count = Box.FromCenter(safe.Right - side - (CountWidth * u / 2f), rowY, CountWidth * u, CountHeight * u);
            Box face = Box.FromCenter(roll.CenterX, rowY - (8f * u), FaceSize * u, FaceSize * u);
            var empty = new Box(safe.Left + side, roll.Top - (96f * u), safe.Right - side, roll.Top - (20f * u));
            return new TreasureRegions(screen, safe, World(screen), info, close, logo, timer, scroll, roll, count, face, empty);
        }

        // ---- The map --------------------------------------------------------------------------------------------------------

        /// <summary>The map's parchment's share of the safe area at most, and its unfolding from the scroll (seconds; the brief's 0.25).</summary>
        public const float MapWidthShare = 0.98f, MapHeightShare = 0.94f, MapSeconds = 0.25f;

        /// <summary>The map's pieces in its layout units (Preview.html's): an island's mini, its label, its chest and their marks, the marker, the title, the close and the count.</summary>
        public const float MiniWidth = 267f, LabelDy = 88f, LabelWidth = 221f, LabelHeight = 50f, ChestDy = 18f, ChestWidth = 84f, CheckDx = 66f, CheckDy = 37f,
            CheckSize = 48f, CrossDx = 65f, CrossDy = 35f, CrossWidth = 43f, MarkerWidth = 77f, MarkerTip = 37f, TitleX = 242f, TitleY = 171f, TitleSize = 37f,
            CloseX = 455f, CloseY = 151f, CloseSize = 58f, CountY = 877f, CountSize = 41f;

        /// <summary>The map popup over <paramref name="safe"/>: the layout's units scaled so the parchment fits, centred on the safe area.</summary>
        public static TreasureMapRegions Map(Box safe)
        {
            float[] m = TreasureTrailLayout.Map;
            float s = Math.Min(safe.Width * MapWidthShare / m[2], safe.Height * MapHeightShare / m[3]);
            float left = safe.CenterX - (m[0] * s), top = safe.CenterY - (m[1] * s);
            var frame = new TreasureWorld(s, left, top);
            return new TreasureMapRegions(frame, frame.Box(m), frame.Box(TitleX, TitleY, 330f, TitleSize * 1.2f), frame.Box(CloseX, CloseY, CloseSize, CloseSize),
                frame.Box(TreasureTrailLayout.Width / 2f, CountY, 240f, CountSize * 1.2f));
        }

        /// <summary>The map's unfolding (0 folded in the scroll, 1 open) <paramref name="since"/> it was opened, or closing.</summary>
        public static float Unfold(float since) => Ease(since / MapSeconds);

        /// <summary>Island <paramref name="stage"/>'s place on the map (layout units; the first at the bottom).</summary>
        public static (float X, float Y) Slot(int stage) => (TreasureTrailLayout.Slots[2 * stage], TreasureTrailLayout.Slots[(2 * stage) + 1]);

        /// <summary>A map chest's touch box in map units (the mini's chest and its label: the demo's 110 × 80 round the island's middle).</summary>
        public static (float X, float Y, float W, float H) ChestTouch(int stage)
        {
            (float x, float y) = Slot(stage);
            return (x, y + 10f, 150f, 120f);
        }

        /// <summary>The route's segment Twig is on (the start to the first island, then island to island) and his share of it (the brief's §4.4: (step − start) / its length).</summary>
        public static (int Segment, float Fraction) MarkerPlace(TreasureExpedition route, int step, bool lastClaimed)
        {
            int k = route.StageOf(step);
            TreasureStage stage = route.Stages[k];
            if (step == stage.End && lastClaimed && k < route.Stages.Count - 1)
            {
                k++;
                stage = route.Stages[k];
            }

            float fraction = stage.Length <= 0 ? 0f : Clamp01((step - stage.Start) / (float)stage.Length);
            return (Math.Min(k, (TreasureTrailLayout.Curves.Length / 8) - 1), fraction);
        }

        /// <summary>A point of route segment <paramref name="segment"/>'s cubic curve at its parameter <paramref name="t"/> (map units).</summary>
        public static (float X, float Y) Bezier(int segment, float t)
        {
            float[] c = TreasureTrailLayout.Curves;
            int o = segment * 8;
            float a = 1f - t, b0 = a * a * a, b1 = 3f * a * a * t, b2 = 3f * a * t * t, b3 = t * t * t;
            return ((b0 * c[o]) + (b1 * c[o + 2]) + (b2 * c[o + 4]) + (b3 * c[o + 6]), (b0 * c[o + 1]) + (b1 * c[o + 3]) + (b2 * c[o + 5]) + (b3 * c[o + 7]));
        }

        /// <summary>The samples each curve is measured by (its arc length), and each curve's lengths at them.</summary>
        public const int CurveSamples = 96;

        private static readonly float[][] Lengths = BuildLengths();

        private static float[][] BuildLengths()
        {
            int n = TreasureTrailLayout.Curves.Length / 8;
            var all = new float[n][];
            for (int s = 0; s < n; s++)
            {
                var len = new float[CurveSamples + 1];
                (float px, float py) = Bezier(s, 0f);
                for (int i = 1; i <= CurveSamples; i++)
                {
                    (float x, float y) = Bezier(s, i / (float)CurveSamples);
                    len[i] = len[i - 1] + (float)Math.Sqrt(((x - px) * (x - px)) + ((y - py) * (y - py)));
                    px = x;
                    py = y;
                }

                all[s] = len;
            }

            return all;
        }

        /// <summary>Route segment <paramref name="segment"/>'s length (map units).</summary>
        public static float ArcLength(int segment) => Lengths[segment][CurveSamples];

        /// <summary>The point <paramref name="distance"/> along segment <paramref name="segment"/>'s arc (map units), the curve's parameter found by its lengths.</summary>
        public static (float X, float Y) AlongArc(int segment, float distance)
        {
            float[] len = Lengths[segment];
            float d = Math.Max(0f, Math.Min(len[CurveSamples], distance));
            int lo = 0, hi = CurveSamples;
            while (hi - lo > 1)
            {
                int mid = (lo + hi) / 2;
                if (len[mid] < d)
                {
                    lo = mid;
                }
                else
                {
                    hi = mid;
                }
            }

            float span = len[hi] - len[lo];
            float t = (lo + (span > 0f ? (d - len[lo]) / span : 0f)) / CurveSamples;
            return Bezier(segment, t);
        }

        /// <summary>The marker's tip: the point at the share <paramref name="fraction"/> of segment <paramref name="segment"/>'s arc.</summary>
        public static (float X, float Y) Marker(int segment, float fraction) => AlongArc(segment, ArcLength(segment) * Clamp01(fraction));

        /// <summary>The dashes (the brief's §4.1): 10 units drawn, 8 left, 5 wide, round ends, dark brown.</summary>
        public const float Dash = 10f, Gap = 8f, DashWidth = 5f;

        /// <summary>
        /// Every dash of the route, split by arc length from each curve's start (map units): three points a dash (its start, middle
        /// and end on the curve: <c>x0, y0, x1, y1, x2, y2</c>), made once.
        /// </summary>
        public static float[] Dashes { get; } = BuildDashes();

        private static float[] BuildDashes()
        {
            var points = new System.Collections.Generic.List<float>();
            for (int s = 0; s < TreasureTrailLayout.Curves.Length / 8; s++)
            {
                float length = ArcLength(s);
                for (float at = 0f; at < length; at += Dash + Gap)
                {
                    float end = Math.Min(length, at + Dash);
                    (float x0, float y0) = AlongArc(s, at);
                    (float x1, float y1) = AlongArc(s, (at + end) / 2f);
                    (float x2, float y2) = AlongArc(s, end);
                    points.Add(x0);
                    points.Add(y0);
                    points.Add(x1);
                    points.Add(y1);
                    points.Add(x2);
                    points.Add(y2);
                }
            }

            return points.ToArray();
        }

        // ---- The tooltip (a map chest's contents) --------------------------------------------------------------------------

        /// <summary>The tooltip's sizes in reference units: its padding, an icon, the gap between icons, its title's line, its tail.</summary>
        public const float TipPad = 34f, TipIcon = 120f, TipGap = 30f, TipTitle = 58f, TipTail = 34f;

        /// <summary>
        /// A map chest's tooltip over (or under, near the parchment's top) the chest at <paramref name="chest"/> on the screen: the
        /// bubble, its title's line, <paramref name="items"/> icon boxes in a row and where its tail points.
        /// </summary>
        public static (Box Bubble, Box Title, Box[] Icons, float TailX, bool Below) Tip(Box safe, Box chest, int items, float u)
        {
            float icon = TipIcon * u, gap = TipGap * u, pad = TipPad * u, title = TipTitle * u;
            float w = Math.Max(420f * u, (items * icon) + ((items - 1) * gap) + (2f * pad));
            float h = pad + title + (gap * 0.6f) + icon + (icon * 0.35f) + pad;
            bool below = chest.Top - h - (TipTail * u) < safe.Top + (300f * u);
            float cx = Math.Max(safe.Left + (w / 2f) + (12f * u), Math.Min(safe.Right - (w / 2f) - (12f * u), chest.CenterX));
            float topY = below ? chest.Bottom + (TipTail * u) : chest.Top - (TipTail * u) - h;
            var bubble = new Box(cx - (w / 2f), topY, cx + (w / 2f), topY + h);
            var titleBox = new Box(bubble.Left + pad, bubble.Top + pad, bubble.Right - pad, bubble.Top + pad + title);
            var icons = new Box[items];
            float rowW = (items * icon) + ((items - 1) * gap), x = bubble.CenterX - (rowW / 2f), y = titleBox.Bottom + (gap * 0.6f);
            for (int i = 0; i < items; i++)
            {
                icons[i] = new Box(x, y, x + icon, y + icon);
                x += icon + gap;
            }

            return (bubble, titleBox, icons, Math.Max(bubble.Left + (40f * u), Math.Min(bubble.Right - (40f * u), chest.CenterX)), below);
        }

        /// <summary>The tooltip's pop (0.85 → 1 in 0.18 s, Heart Week's).</summary>
        public static float TipPop(float seconds) => 0.85f + (0.15f * Ease(seconds / 0.18f));

        /// <summary>The number of items a prize shows (its coins, its dice, each booster it holds).</summary>
        public static int Items(TreasurePrize prize)
        {
            int n = (prize.Coins > 0 ? 1 : 0) + (prize.Dice > 0 ? 1 : 0);
            foreach (string id in TreasurePrize.BoosterIds)
            {
                if (prize.BoosterCount(id) > 0)
                {
                    n++;
                }
            }

            return n;
        }
    }
}
