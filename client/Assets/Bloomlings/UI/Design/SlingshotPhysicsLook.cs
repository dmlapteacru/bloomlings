using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The physics slingshot's page (the owner's comparison prototype of 2026-12-13; laid out like the owner's storyboard since
    /// the 3D rework of 2026-12-14), engine-free: the precomputed version's header, bar, acorns, test button and hint
    /// (<see cref="SlingshotLook.Page"/>) over one scene seen from the one fixed viewpoint of <see cref="PhysicsView"/> (no
    /// perspective): the table across the page's width in its upper middle with room over it for the tallest stage and a
    /// little sky, the garden's ground in front of and under it where what falls lands, and on the page's bottom Twig at the
    /// left, the slingshot in the middle and the stage's reward at the right. One <see cref="VolumeViewport"/> (<see cref="View"/>)
    /// maps the view plane (U along the table, V up; cells) to the page; a tap or a pull aims at a point of it. It also holds
    /// the pull and the point it aims at, the acorn's flight into the scene and its drop after the strike, what falls behind
    /// the table fading out of sight, the page's shake and the combo's pop. It knows nothing of the physics library (the game,
    /// <c>SlingshotPhysicsGame</c>, does).
    /// </summary>
    public static class SlingshotPhysicsLook
    {
        /// <summary>The longest pull across and down (cells; a longer drag holds there) and the shortest that shoots (a shorter one lets go).</summary>
        public const float MaxPull = 1.7f, MinPull = 0.3f;

        /// <summary>The aim's dotted arc: its dots from the pouch to the point it aims at.</summary>
        public const int AimDots = 9;

        /// <summary>The acorn's pop where it hit, and the wait after the last break before the cleared card.</summary>
        public const float PopSeconds = 0.35f, ClearedDelay = 0.7f;

        /// <summary>The world's table and floor (<see cref="PhysicsView"/>): the table's length and thickness, the floor's height.</summary>
        public const float TableWidth = PhysicsView.TableWidth, TableThickness = PhysicsView.TableThickness, FloorY = PhysicsView.FloorY;

        /// <summary>The table's share of the page's width: the whole table (x from 0 to <see cref="TableWidth"/>) shows, as wide as it fits.</summary>
        public const float TableShare = 0.94f;

        /// <summary>
        /// The view plane's top kept clear over the table, in cells: the tallest stage (about 4.6 high; its back row shows a
        /// little higher, <see cref="PhysicsView.Back"/> · sin of the pitch) and a breath of sky under the acorns.
        /// </summary>
        public const float SkyTop = 5.2f;

        /// <summary>
        /// The least of the page under the table's top line, in cells: the table's legs down to the ground in front of it (about
        /// 2.8), the near edge of the ground where things land, and the slingshot standing in front of it.
        /// </summary>
        public const float MinBelow = 5f;

        /// <summary>The share of the page's spare height (on a taller phone) the sky takes, and at most how much (cells); the ground takes the rest.</summary>
        public const float SkyShare = 0.3f, MaxExtraSky = 1.4f;

        /// <summary>The slingshot's height and Twig's, in cells, standing on the page's bottom.</summary>
        public const float SlingCells = 1.9f, HeroCells = 2.3f;

        /// <summary>The garden's horizon behind the table (the far edge of its lawn), as a height of the view plane.</summary>
        public const float HorizonV = 1.5f;

        /// <summary>The pouch under the table's middle (the game's <c>PouchX</c>): the slingshot stands under the table's middle on every phone.</summary>
        public const float PouchX = PhysicsView.Mid;

        /// <summary>
        /// Where the aim starts (a height of the view plane under the table's front edge, over the table's middle) and how far
        /// into the scene a pull aims: the opposite way from there, <see cref="AimReach"/> cells of the view plane up for a cell of pull down and
        /// <see cref="AimReachU"/> cells across for a cell of pull across (the pull held in a square of <see cref="MaxPull"/>),
        /// so the shortest pull that shoots reaches the table's front edge, the longest over the tallest stage, and a pull across
        /// both ends of the table.
        /// </summary>
        public const float AimBaseV = -1.6f;

        public const float AimReach = (SkyTop - AimBaseV) / MaxPull, AimReachU = ((TableWidth / 2f) + 0.5f) / MaxPull;

        /// <summary>The page's shake: the knocks that move it, how long one shakes, how far a hard one moves it (cells), how fast it trembles.</summary>
        public const float ShakeFrom = 4f, ShakeSeconds = 0.32f, ShakeCells = 0.09f, ShakeHertz = 26f;

        /// <summary>The combo: the breaks in one shot that make it, and how long its pop shows.</summary>
        public const int ComboFrom = 3;

        public const float ComboSeconds = 1.1f;

        /// <summary>The acorn's size in the pouch (cells, as <c>SlingshotScreen.AcornSize</c>) and its size where it strikes, as a share of it.</summary>
        public const float AcornCells = 0.42f, AcornFar = 0.72f;

        private static readonly float PitchCos = (float)Math.Cos(PhysicsView.Pitch), PitchSin = (float)Math.Sin(PhysicsView.Pitch);

        /// <summary>
        /// The page's regions: the precomputed version's header, bar, acorns, test button and hint;
        /// <see cref="SlingshotRegions.Shelves"/> the view plane over the table (its left and right the table's ends, its bottom
        /// the view plane's V = 0, its top the sky kept clear), <see cref="SlingshotRegions.Planks"/> the table's front band (its
        /// top on V = 0), <see cref="SlingshotRegions.Cell"/> the pixels a cell; and on the page's bottom line
        /// (<see cref="Floor"/>) Twig at the left, the slingshot in the middle under the table's middle and the reward at the
        /// right. The table fills <see cref="TableShare"/> of the width (fit by width) unless the page is too short for the scene
        /// (clamped by height); a taller phone's spare height goes to the sky (<see cref="SkyShare"/>, at most
        /// <see cref="MaxExtraSky"/> cells) and the ground.
        /// </summary>
        public static SlingshotRegions Page(Box safe, float u)
        {
            SlingshotRegions r = SlingshotLook.Page(safe, u);
            float areaTop = r.Acorns.Bottom + (12f * u);
            float stand = r.Hint.Top - (4f * u);
            float room = Math.Max(1f, stand - areaTop);
            float cell = Math.Min(safe.Width * TableShare / TableWidth, room / (SkyTop + MinBelow));
            float spare = Math.Max(0f, room - (cell * (SkyTop + MinBelow)));
            float sky = Math.Min(spare * SkyShare, MaxExtraSky * cell);
            float zero = areaTop + (SkyTop * cell) + sky;
            float left = safe.CenterX - (TableWidth * cell / 2f);
            float right = left + (TableWidth * cell);
            Box shelves = new Box(left, zero - (SkyTop * cell), right, zero);

            // The table's front band on the page: from the view plane's V = 0 down past its top's front face.
            float front = -(PhysicsView.Front * PitchSin) + TableThickness;
            Box planks = new Box(left, zero, right, zero + (front * cell));

            // On the page's bottom line: Twig at the left, the reward at the right, the slingshot under the table's middle.
            float heroH = HeroCells * cell;
            Box hero = new Box(safe.Left + (24f * u), stand - heroH, safe.Left + (24f * u) + (heroH * 0.8f), stand);
            float rewardW = Math.Min(safe.Width * 0.2f, 1.7f * cell), rewardH = rewardW * 1.08f;
            Box reward = new Box(safe.Right - (24f * u) - rewardW, stand - rewardH, safe.Right - (24f * u), stand);
            float slingH = SlingCells * cell, slingW = slingH * 0.62f;
            float pouch = left + (PouchX * cell);
            Box sling = new Box(pouch - (slingW / 2f), stand - slingH, pouch + (slingW / 2f), stand);
            return r with { Shelves = shelves, Planks = new[] { planks }, Cell = cell, Hero = hero, Reward = reward, Sling = sling };
        }

        /// <summary>The viewport of the scene: the view plane's origin (the table's left end on V = 0) and the pixels a cell.</summary>
        public static VolumeViewport View(SlingshotRegions r) => new VolumeViewport(r.Shelves.Left, r.Shelves.Bottom, r.Cell);

        /// <summary>The page's bottom line, where Twig, the slingshot and the reward stand.</summary>
        public static float Floor(SlingshotRegions r) => r.Sling.Bottom;

        /// <summary>A view-plane point (cells) on the page.</summary>
        public static (float X, float Y) ToScreen(SlingshotRegions r, float u, float v) =>
            (r.Shelves.Left + (u * r.Cell), r.Shelves.Bottom - (v * r.Cell));

        /// <summary>The view-plane point (cells) under a page point.</summary>
        public static (float X, float Y) ToWorld(SlingshotRegions r, float sx, float sy) =>
            ((sx - r.Shelves.Left) / r.Cell, (r.Shelves.Bottom - sy) / r.Cell);

        /// <summary>A world point (<see cref="PhysicsView"/>) on the page.</summary>
        public static (float X, float Y) Project(SlingshotRegions r, float x, float y, float z)
        {
            (float pu, float pv, _) = PhysicsView.Project(x, y, z);
            return ToScreen(r, pu, pv);
        }

        /// <summary>The pouch at rest on the page, as a view-plane point: where every acorn starts and every pull is measured from.</summary>
        public static (float X, float Y) Pouch(SlingshotRegions r)
        {
            (float px, float py) = SlingshotLook.Pouch(r.Sling, 0f);
            return ToWorld(r, px, py);
        }

        /// <summary>
        /// The pull of a finger at (<paramref name="fingerX"/>, <paramref name="fingerY"/>) on the page: the pouch pulled there
        /// (held within <see cref="MaxPull"/> across and down, on the page), the view-plane point it aims at (the opposite way
        /// from the table's middle at <see cref="AimBaseV"/>, <see cref="AimReachU"/> and <see cref="AimReach"/> times as far,
        /// held over the table and under the sky), its strength (0–1) and whether it is long enough to shoot.
        /// </summary>
        public static (float PouchX, float PouchY, float TargetX, float TargetY, float Strength, bool Shoots) Pull(SlingshotRegions r, float fingerX, float fingerY)
        {
            (float ox, float oy) = Pouch(r);
            (float fx, float fy) = ToWorld(r, fingerX, fingerY);
            float dx = Math.Max(-MaxPull, Math.Min(MaxPull, fx - ox)), dy = Math.Max(-MaxPull, Math.Min(MaxPull, fy - oy));
            float length = (float)Math.Sqrt((dx * dx) + (dy * dy));
            float tx = Math.Max(-0.5f, Math.Min(TableWidth + 0.5f, PouchX - (dx * AimReachU)));
            float ty = Math.Max(AimBaseV - 0.1f, Math.Min(SkyTop, AimBaseV - (dy * AimReach)));
            (float px, float py) = ToScreen(r, ox + dx, oy + dy);
            return (px, py, tx, ty, Math.Max(Math.Abs(dx), Math.Abs(dy)) / MaxPull, length >= MinPull);
        }

        /// <summary>The finger point whose pull aims at the view-plane point (tx, ty) (tests and the preview).</summary>
        public static (float X, float Y) FingerFor(SlingshotRegions r, float tx, float ty)
        {
            (float ox, float oy) = Pouch(r);
            return ToScreen(r, ox + ((PouchX - tx) / AimReachU), oy + ((AimBaseV - ty) / AimReach));
        }

        /// <summary>
        /// The acorn's flight into the scene at <paramref name="t"/> (0–1), as a world point: on the page it runs from the pouch
        /// (the view-plane point (u0, v0)) to the point it strikes (x1, y1, z1) in a gentle arc rising over the straight line,
        /// while it goes into the scene from <paramref name="depth0"/> (the game's pouch's depth, in front of everything) to the
        /// strike's depth; and its size as a share of its size in the pouch (shrinking a little as it goes in).
        /// </summary>
        public static (float X, float Y, float Z, float Scale) Flight(float u0, float v0, float depth0, float x1, float y1, float z1, float t)
        {
            t = Math.Max(0f, Math.Min(1f, t));
            (float u1, float v1, float depth1) = PhysicsView.Project(x1, y1, z1);
            float rise = Rise(v0, v1);
            float u = u0 + ((u1 - u0) * t);
            float v = v0 + ((v1 - v0) * t) + (rise * 4f * t * (1f - t));
            float depth = depth0 + ((depth1 - depth0) * t);
            (float x, float y, float z) = PhysicsView.Unproject(u, v, depth);
            return (x, y, z, 1f - ((1f - AcornFar) * t));
        }

        /// <summary>How far the flight's arc rises over its straight line on the page, from the pouch's height to the point's.</summary>
        private static float Rise(float v0, float v1) => Math.Max(0.5f, Math.Abs(v1 - v0) * 0.1f);

        /// <summary>How far a missed acorn carries on past the point it was aimed at, in flights (its flight's length and time), fading out as it goes.</summary>
        public const float MissCarry = 0.6f;

        /// <summary>
        /// A missed acorn <paramref name="t"/> flights after it left the pouch (as <see cref="Flight"/>; past 1 it is past the
        /// point it was aimed at, where nothing stood): it carries on along its flight's way into the scene, slowing, shrinking
        /// and fading out over <see cref="MissCarry"/> flights, never bouncing off thin air; its alpha 0 when it is gone.
        /// </summary>
        public static (float X, float Y, float Z, float Scale, float Alpha) FlightOn(float u0, float v0, float depth0, float x1, float y1, float z1, float t)
        {
            float s = Math.Max(0f, t - 1f);
            if (s >= MissCarry)
            {
                return (x1, y1, z1, AcornFar, 0f);
            }

            // On along the flight's way as it ends (its tangent per flight), slowing to a stop as it fades.
            (float u1, float v1, float depth1) = PhysicsView.Project(x1, y1, z1);
            float go = s * (1f - (s / (2f * MissCarry)));
            float u = u1 + ((u1 - u0) * go);
            float v = v1 + (((v1 - v0) - (4f * Rise(v0, v1))) * go);
            float depth = depth1 + ((depth1 - depth0) * go);
            (float x, float y, float z) = PhysicsView.Unproject(u, v, depth);
            float k = s / MissCarry;
            return (x, y, z, AcornFar * (1f - (0.35f * k)), 1f - k);
        }

        /// <summary>The spent acorn's fall (cells a second squared), the ground it lands on in front of the table (z), and its radius.</summary>
        public const float DropGravity = 9f, DropFront = 0.75f, DropRadius = 0.12f;

        /// <summary>The spent acorn's bounce off what it struck, its hop where it lands, and how long it lies there fading.</summary>
        public const float DropBounce = 0.2f, DropHop = 0.24f, DropLinger = 0.32f;

        /// <summary>How long the spent acorn shows after a strike at the height <paramref name="y"/>: its bounce, its fall, its hop and its fade.</summary>
        public static float SpentSeconds(float y) => DropBounce + DropFall(y) + DropHop + DropLinger;

        /// <summary>The top of the spent acorn's bounce over a strike at the height <paramref name="y"/>.</summary>
        private static float DropPeak(float y) => Math.Max(y, 0.35f) + 0.28f;

        /// <summary>How long it falls from the top of its bounce to the ground.</summary>
        private static float DropFall(float y) => (float)Math.Sqrt(2f * Math.Max(0.01f, DropPeak(y) - (FloorY + DropRadius)) / DropGravity);

        /// <summary>
        /// The spent acorn <paramref name="since"/> seconds after it struck at the world point (x, y, z): it bounces off toward
        /// the viewer and up a little, past the table's front edge (so it never sinks into the table), drops to the ground
        /// (<see cref="FloorY"/>) in front of the table, hops once and fades; its alpha 0 when it is gone
        /// (<see cref="SpentSeconds"/>), and its spin (radians).
        /// </summary>
        public static (float X, float Y, float Z, float Alpha, float Spin) Spent(float x, float y, float z, float since)
        {
            float total = SpentSeconds(y);
            if (since < 0f || since > total)
            {
                return (x, y, z, 0f, 0f);
            }

            float frontZ = PhysicsView.Front - 0.35f, groundZ = PhysicsView.Front - DropFront;
            float peakY = DropPeak(y), fall = DropFall(y);
            float drift = (x < PouchX ? -1f : 1f) * 0.3f;
            float px, py, pz;
            if (since < DropBounce)
            {
                // Off the struck surface toward the viewer and up, past the table's front edge.
                float t = since / DropBounce;
                float ease = 1f - ((1f - t) * (1f - t));
                px = x + (drift * 0.4f * t);
                pz = z + ((frontZ - z) * ease);
                py = y + ((peakY - y) * (float)Math.Sin(t * Math.PI / 2.0));
            }
            else
            {
                float t = since - DropBounce;
                float ground = FloorY + DropRadius;
                px = x + (drift * 0.4f) + (drift * Math.Min(t, fall + DropHop));
                pz = frontZ + ((groundZ - frontZ) * Math.Min(1f, t / Math.Max(0.01f, fall)));
                if (t < fall)
                {
                    py = peakY - (0.5f * DropGravity * t * t);
                }
                else
                {
                    // One small hop where it lands.
                    float h = (t - fall) / DropHop;
                    py = h < 1f ? ground + (0.22f * 4f * h * (1f - h)) : ground;
                }
            }

            float alpha = since < total - DropLinger ? 1f : (total - since) / DropLinger;
            return (px, py, pz, alpha, since * 11f * (x < PouchX ? 1f : -1f));
        }

        /// <summary>
        /// How much of an item shows (its alpha), decided on the page: what has gone behind the table (its middle past the table's
        /// back edge, nothing of it over the top's plane, all of it within the table's length) shows whole while any of it still
        /// shows over the table's back edge on the page (<see cref="BackV"/>), however low it has sunk, and fades out once the
        /// table's top hides all of it, over <see cref="BehindFade"/> cells more of its fall, gone before it could show under the
        /// table between its legs; everything else shows whole. Its solids are <paramref name="parts"/>
        /// (<see cref="PhysicsVolumes.Parts"/>) turned by <paramref name="rotation"/> round its box's middle (x, y, z).
        /// </summary>
        public static float Shown(IReadOnlyList<PhysicsPart> parts, float x, float y, float z, PhysicsRotation rotation)
        {
            if (z <= PhysicsView.Back)
            {
                return 1f;
            }

            // Some of it at or over the top's plane stands on the table (or goes over its edge): it shows.
            VolumeRenderer.Extent(parts, x, y, z, rotation, 0f, 1f, 0f, out _, out float top);
            if (top >= 0f)
            {
                return 1f;
            }

            // Past either end of the table it shows beside it.
            VolumeRenderer.Extent(parts, x, y, z, rotation, 1f, 0f, 0f, out float left, out float right);
            if (left < 0f || right > TableWidth)
            {
                return 1f;
            }

            // Its highest point on the page: over the table's back edge it shows; under it, the table's top hides it all.
            VolumeRenderer.Extent(parts, x, y, z, rotation, 0f, PitchCos, PitchSin, out _, out float topV);
            return Math.Max(0f, Math.Min(1f, 1f - ((BackV - topV) / BehindFade)));
        }

        /// <summary>
        /// The table's back edge on the page (the view plane's V of its top's back edge): what lies behind the table under it is
        /// hidden by the table's top. And how far (cells of the page) what is hidden sinks under it while it fades out.
        /// </summary>
        public static readonly float BackV = PhysicsView.Back * PitchSin;

        public const float BehindFade = 0.25f;

        /// <summary>
        /// Whether a world point is hidden behind the table on the page (past its back edge, under its top's plane, in its length,
        /// and under the table's back edge on the page): a break or a fall there shows no debris.
        /// </summary>
        public static bool BehindTable(float x, float y, float z) =>
            z > PhysicsView.Back && y < 0f && x >= -0.05f && x <= TableWidth + 0.05f && (y * PitchCos) + (z * PitchSin) < BackV;

        /// <summary>How far from an item's outline (cells) a tap still aims at it.</summary>
        public const float TapReach = 0.3f;

        /// <summary>The scene's touch target: the view plane over the table and a little past its ends, down to under its front edge.</summary>
        public static Box ShelvesArea(SlingshotRegions r)
        {
            Box s = r.Shelves;
            return new Box(s.Left - (r.Cell * 0.4f), s.Top, s.Right + (r.Cell * 0.4f), s.Bottom + (r.Cell * 1.1f));
        }

        /// <summary>
        /// Where a finger takes the band: round the slingshot on the page's bottom, between Twig and the reward, from a little
        /// over the slingshot to the page's bottom. A drag that starts here aims; one that starts over the table is a tap.
        /// </summary>
        public static Box PullArea(SlingshotRegions r)
        {
            float half = Math.Max(r.Sling.Width * 1.2f, r.Cell * 1.4f);
            float left = Math.Max(r.Hero.Right, r.Sling.CenterX - half), right = Math.Min(r.Reward.Left, r.Sling.CenterX + half);
            float top = Math.Max(ShelvesArea(r).Bottom + (r.Cell * 0.1f), r.Sling.Top - (r.Cell * 0.8f));
            return new Box(left, top, right, r.Hint.Bottom);
        }

        /// <summary>
        /// The garden's ground on the page (the owner's storyboard's patch of earth in front of the table): its lawn's top (the
        /// horizon behind the table, <see cref="HorizonV"/>), and the patch of soil round the table's feet where what falls
        /// lands, an ellipse (its middle and half axes) from under the table to well in front of it, a little wider than the
        /// table, reaching most of the way to the slingshot's fork.
        /// </summary>
        public static (float Horizon, float Cx, float Cy, float Rx, float Ry) Ground(SlingshotRegions r)
        {
            (_, float horizon) = ToScreen(r, 0f, HorizonV);
            (_, float back) = ToScreen(r, 0f, -1.6f);
            (_, float feet) = Project(r, 0f, FloorY, PhysicsView.Front);
            float near = feet + Math.Max(r.Cell * 0.9f, (Floor(r) - (SlingCells * r.Cell * 0.5f) - feet) * 0.6f);
            float rx = (TableWidth + 1.2f) * r.Cell / 2f;
            return (horizon, r.Shelves.CenterX, (back + near) / 2f, rx, (near - back) / 2f);
        }

        /// <summary>
        /// The page's shake at <paramref name="now"/> (the game's clock), in cells: each knock harder than
        /// <see cref="ShakeFrom"/> (its strength in cells a second, times its weight share 0–1) trembles the page for
        /// <see cref="ShakeSeconds"/>, dying away; the strongest one at a moment wins.
        /// </summary>
        public static (float Dx, float Dy) Shake(IEnumerable<(float At, float Strength, float Weight)> knocks, float now)
        {
            float amount = 0f, phase = 0f;
            foreach ((float at, float strength, float weight) in knocks)
            {
                Knock(ref amount, ref phase, at, strength, weight, now);
            }

            return Tremble(amount, phase);
        }

        /// <summary>One knock of the shake (the page adds every knock without building a list): the strongest so far and its age.</summary>
        public static void Knock(ref float amount, ref float phase, float at, float strength, float weight, float now)
        {
            float since = now - at;
            if (since < 0f || since > ShakeSeconds || strength < ShakeFrom)
            {
                return;
            }

            float power = Math.Min(1f, (strength - ShakeFrom) / 10f) * Math.Max(0f, Math.Min(1f, weight));
            float fade = 1f - (since / ShakeSeconds);
            float a = power * fade * fade;
            if (a > amount)
            {
                amount = a;
                phase = since;
            }
        }

        /// <summary>The page's offset (cells) for the strongest knock's amount and age.</summary>
        public static (float Dx, float Dy) Tremble(float amount, float phase)
        {
            if (amount <= 0f)
            {
                return (0f, 0f);
            }

            double w = 2.0 * Math.PI * ShakeHertz * phase;
            return ((float)(Math.Sin(w) * amount * ShakeCells), (float)(Math.Cos(w * 1.3) * amount * ShakeCells * 0.6));
        }

        /// <summary>
        /// The combo's pop <paramref name="since"/> seconds after the break that made it: its scale (a quick overshoot to 1),
        /// its alpha (fading at the end) and how far it has risen (cells).
        /// </summary>
        public static (float Scale, float Alpha, float Rise) Combo(float since)
        {
            if (since < 0f || since > ComboSeconds)
            {
                return (0f, 0f, 0f);
            }

            float t = since / ComboSeconds;
            float grow = Math.Min(1f, since / 0.16f);
            float scale = grow < 1f ? 0.4f + (0.8f * grow) : 1f + (0.2f * (float)Math.Exp(-(since - 0.16f) * 14f));
            float alpha = t < 0.7f ? 1f : 1f - ((t - 0.7f) / 0.3f);
            return (scale, alpha, 0.5f * t);
        }
    }
}
