using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The physics slingshot's page (the owner's comparison prototype of 2026-12-13, one table since the owner's word of the
    /// same day), engine-free: the precomputed version's header, bar, acorns, test button and hint (<see cref="SlingshotLook.Page"/>)
    /// over one table across the page, its top at the world's y = 0 and its left end at x = 0, the floor under it, and under
    /// the table Twig at the left, the slingshot in the middle (its pouch on the world's pouch) and the stage's reward at the
    /// right; the pull from the pouch and the point it aims at, the acorn's flight into the scene and its drop after the strike;
    /// the page's shake and the combo's pop. It knows nothing of the physics library (the game, <c>SlingshotPhysicsGame</c>,
    /// does). Since the 3D rework of 2026-12-14 its "world" is the view plane of <see cref="PhysicsView"/> (U along the table,
    /// V up the page): the game's points are projected onto it, and a tap or a pull aims at a point of it.
    /// </summary>
    public static class SlingshotPhysicsLook
    {
        /// <summary>The longest pull (cells; a longer drag holds there) and the shortest that shoots (a shorter one lets go).</summary>
        public const float MaxPull = 1.7f, MinPull = 0.3f;

        /// <summary>The aim's dotted arc: its dots from the pouch to the point it aims at.</summary>
        public const int AimDots = 9;

        /// <summary>The acorn's pop where it hit, and the wait after the last break before the cleared card.</summary>
        public const float PopSeconds = 0.35f, ClearedDelay = 0.7f;

        /// <summary>
        /// The view plane the page shows, in cells: the table's length (<see cref="PhysicsView.TableWidth"/>) and its overhang,
        /// its thickness, the floor under it and the sky over it (the tallest stage, about 4.6 high, and its lobs), the same on
        /// every phone.
        /// </summary>
        public const float TableWidth = PhysicsView.TableWidth, TableOverhang = 0.12f, TableThickness = PhysicsView.TableThickness, FloorY = PhysicsView.FloorY, SkyTop = 5.4f;

        /// <summary>
        /// The pouch at rest in the world, the same on every phone (the game's <c>PouchX</c>, <c>PouchY</c>): the slingshot is
        /// placed on the page from it, so a pull launches the same acorn whatever the screen's shape.
        /// </summary>
        public const float PouchX = TableWidth / 2f, PouchY = -1.3f;

        /// <summary>The page's shake: the knocks that move it, how long one shakes, how far a hard one moves it (cells), how fast it trembles.</summary>
        public const float ShakeFrom = 4f, ShakeSeconds = 0.32f, ShakeCells = 0.09f, ShakeHertz = 26f;

        /// <summary>The combo: the breaks in one shot that make it, and how long its pop shows.</summary>
        public const int ComboFrom = 3;

        public const float ComboSeconds = 1.1f;

        /// <summary>
        /// The page's regions: the precomputed version's header, bar, acorns, test button and hint, with the world laid over
        /// the rest (<see cref="SlingshotRegions.Shelves"/> the table's columns from the sky down to the table's top,
        /// <see cref="SlingshotRegions.Planks"/> the table's top board alone), the floor at the band's bottom, and Twig, the
        /// slingshot and the reward under the table.
        /// </summary>
        public static SlingshotRegions Page(Box safe, float u)
        {
            SlingshotRegions r = SlingshotLook.Page(safe, u);
            float areaTop = r.Acorns.Bottom + (20f * u);
            float floor = r.Hint.Top - (8f * u);
            float span = TableWidth + (2f * TableOverhang);
            float cell = Math.Min(safe.Width * 0.94f / span, (floor - areaTop) / (SkyTop - FloorY));
            float tableTop = floor + (FloorY * cell);
            float left = safe.CenterX - (TableWidth * cell / 2f);
            Box top = new Box(left - (TableOverhang * cell), tableTop, left + ((TableWidth + TableOverhang) * cell), tableTop + (TableThickness * cell));
            Box shelves = new Box(left, Math.Max(areaTop, tableTop - (SkyTop * cell)), left + (TableWidth * cell), tableTop);

            // Under the table: Twig at the left, the reward at the right, both standing on the floor; the slingshot from the pouch.
            float under = floor - top.Bottom;
            float heroH = Math.Min(r.Hero.Height, under * 0.92f);
            Box hero = new Box(r.Hero.Left, floor - heroH, r.Hero.Left + (heroH * 0.8f), floor);
            float rewardH = Math.Min(r.Reward.Height, under * 0.86f), rewardW = Math.Min(r.Reward.Width, rewardH * 0.95f);
            Box reward = new Box(r.Reward.Right - rewardW, floor - rewardH, r.Reward.Right, floor);
            (float px, float py) = (left + (PouchX * cell), tableTop - (PouchY * cell));
            float slingH = (floor - py) / 0.8f, slingW = Math.Min(slingH * 0.62f, cell * 1.3f);
            Box sling = new Box(px - (slingW / 2f), floor - slingH, px + (slingW / 2f), floor);
            return r with { Shelves = shelves, Planks = new[] { top }, Cell = cell, Hero = hero, Reward = reward, Sling = sling };
        }

        /// <summary>The floor's line on the page (the world's <see cref="FloorY"/>).</summary>
        public static float Floor(SlingshotRegions r) => ToScreen(r, 0f, FloorY).Y;

        /// <summary>A world point on the page.</summary>
        public static (float X, float Y) ToScreen(SlingshotRegions r, float x, float y) =>
            (r.Shelves.Left + (x * r.Cell), r.Planks[r.Planks.Length - 1].Top - (y * r.Cell));

        /// <summary>A page point in the world.</summary>
        public static (float X, float Y) ToWorld(SlingshotRegions r, float sx, float sy) =>
            ((sx - r.Shelves.Left) / r.Cell, (r.Planks[r.Planks.Length - 1].Top - sy) / r.Cell);

        /// <summary>The pouch at rest, in the world: where every acorn starts.</summary>
        public static (float X, float Y) Pouch(SlingshotRegions r) => (PouchX, PouchY);

        /// <summary>
        /// How far into the scene a full pull aims: the pull's length times this, the opposite way (cells of the world for a
        /// cell of pull), so the longest pull reaches over the tallest stage.
        /// </summary>
        public const float AimReach = (SkyTop - PouchY) / MaxPull;

        /// <summary>
        /// The pull of a finger at (<paramref name="fingerX"/>, <paramref name="fingerY"/>) on the page: the pouch pulled there
        /// (held at <see cref="MaxPull"/>), the world point it aims at (the opposite way, <see cref="AimReach"/> times as far,
        /// held over the table and under the sky), its strength (0–1) and whether it is long enough to shoot.
        /// </summary>
        public static (float PouchX, float PouchY, float TargetX, float TargetY, float Strength, bool Shoots) Pull(SlingshotRegions r, float fingerX, float fingerY)
        {
            (float ox, float oy) = Pouch(r);
            (float fx, float fy) = ToWorld(r, fingerX, fingerY);
            float dx = fx - ox, dy = fy - oy;
            float length = (float)Math.Sqrt((dx * dx) + (dy * dy));
            if (length > MaxPull)
            {
                dx *= MaxPull / length;
                dy *= MaxPull / length;
                length = MaxPull;
            }

            float tx = Math.Max(-TableOverhang - 0.5f, Math.Min(TableWidth + TableOverhang + 0.5f, ox - (dx * AimReach)));
            float ty = Math.Max(-1f, Math.Min(SkyTop, oy - (dy * AimReach)));
            (float px, float py) = ToScreen(r, ox + dx, oy + dy);
            return (px, py, tx, ty, length / MaxPull, length >= MinPull);
        }

        /// <summary>The finger point whose pull aims at the world point (tx, ty): the opposite way from the pouch (tests and the preview).</summary>
        public static (float X, float Y) FingerFor(SlingshotRegions r, float tx, float ty)
        {
            (float ox, float oy) = Pouch(r);
            return ToScreen(r, ox - ((tx - ox) / AimReach), oy - ((ty - oy) / AimReach));
        }

        /// <summary>
        /// The acorn's flight into the scene at <paramref name="t"/> (0–1) from the pouch on the page (x0, y0) to the point it
        /// strikes (x1, y1): a gentle arc rising over the straight line, the acorn shrinking as it goes in (its scale).
        /// </summary>
        public static (float X, float Y, float Scale) Flight(float x0, float y0, float x1, float y1, float t, float cell)
        {
            t = Math.Max(0f, Math.Min(1f, t));
            (float x, float y) = SlingshotLook.Arc(x0, y0, x1, y1, t);
            float rise = Math.Max(cell * 0.6f, Math.Abs(y1 - y0) * 0.12f);
            return (x, y - (rise * 4f * t * (1f - t)), 1f - (0.45f * t));
        }

        /// <summary>The spent acorn after the strike: how long it drops to the floor in front of the table, bouncing once, fading.</summary>
        public const float DropSeconds = 0.6f;

        /// <summary>
        /// The spent acorn <paramref name="since"/> seconds after it struck at (x, y) on the page: it drops to the floor's line
        /// (<paramref name="floor"/>) in front of the table, bounces once and fades; its alpha 0 when it is gone.
        /// </summary>
        public static (float X, float Y, float Alpha) Drop(float x, float y, float floor, float since, float cell)
        {
            if (since < 0f || since > DropSeconds)
            {
                return (x, y, 0f);
            }

            float fall = Math.Max(0f, floor - y);
            float t = since / DropSeconds;
            float landing = 0.7f;
            float dy = t < landing ? fall * (t / landing) * (t / landing) : fall - (cell * 0.5f * (float)Math.Sin(Math.PI * (t - landing) / (1f - landing)));
            float alpha = t < 0.75f ? 1f : 1f - ((t - 0.75f) / 0.25f);
            return (x + (cell * 0.6f * t), y + dy, alpha);
        }

        /// <summary>The item box (unturned) <paramref name="width"/> × <paramref name="height"/> cells whose middle is the world point (x, y).</summary>
        public static Box ItemBox(SlingshotRegions r, float x, float y, float width, float height)
        {
            (float sx, float sy) = ToScreen(r, x, y);
            return Box.FromCenter(sx, sy, width * r.Cell, height * r.Cell);
        }

        /// <summary>How far from an item's outline (cells) a tap still aims at it.</summary>
        public const float TapReach = 0.3f;

        /// <summary>The table's touch target: the world over the table, with a little room past its ends.</summary>
        public static Box ShelvesArea(SlingshotRegions r)
        {
            Box s = r.Shelves;
            return new Box(s.Left - (r.Cell * 0.3f), s.Top, s.Right + (r.Cell * 0.3f), r.Planks[0].Bottom);
        }

        /// <summary>The bounds of an item box turned by <paramref name="angle"/> radians (its touch target).</summary>
        public static Box TurnedBounds(Box box, float angle)
        {
            float c = Math.Abs((float)Math.Cos(angle)), s = Math.Abs((float)Math.Sin(angle));
            return Box.FromCenter(box.CenterX, box.CenterY, (box.Width * c) + (box.Height * s), (box.Width * s) + (box.Height * c));
        }

        /// <summary>
        /// How far (cells) a world point is from an item's box of <paramref name="width"/> × <paramref name="height"/> turned by
        /// <paramref name="angle"/> about its middle (x, y): 0 inside it.
        /// </summary>
        public static float DistanceToItem(float px, float py, float x, float y, float width, float height, float angle)
        {
            float c = (float)Math.Cos(-angle), s = (float)Math.Sin(-angle);
            float wx = px - x, wy = py - y;
            float lx = (wx * c) - (wy * s), ly = (wx * s) + (wy * c);
            float dx = Math.Max(0f, Math.Abs(lx) - (width / 2f)), dy = Math.Max(0f, Math.Abs(ly) - (height / 2f));
            return (float)Math.Sqrt((dx * dx) + (dy * dy));
        }

        /// <summary>A world turn (radians, counter-clockwise with y up) as the painter's clockwise degrees on the page.</summary>
        public static float Degrees(float angle) => -angle * 180f / (float)Math.PI;

        /// <summary>
        /// Where a finger takes the band: round the slingshot under the table, between Twig and the reward, from the table's
        /// bottom to the page's bottom. A drag that starts here aims; one that starts over the table is a tap.
        /// </summary>
        public static Box PullArea(SlingshotRegions r)
        {
            float half = Math.Max(r.Sling.Width * 1.1f, r.Cell * 1.2f);
            float left = Math.Max(r.Hero.Right, r.Sling.CenterX - half), right = Math.Min(r.Reward.Left, r.Sling.CenterX + half);
            return new Box(left, r.Planks[0].Bottom + (r.Cell * 0.1f), right, r.Hint.Bottom);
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
                float since = now - at;
                if (since < 0f || since > ShakeSeconds || strength < ShakeFrom)
                {
                    continue;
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
