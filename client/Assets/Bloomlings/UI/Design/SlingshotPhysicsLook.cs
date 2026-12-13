using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The physics slingshot's page (the owner's comparison prototype of 2026-12-13), engine-free: the precomputed version's
    /// regions (<see cref="SlingshotLook.Page"/>) with the physics world laid over them. World units are cells, y up, the
    /// lower plank's top at y = 0 and the shelves' left end at x = 0; the pull from the pouch and its launch; the area a
    /// finger pulls the band in. It knows nothing of the physics library (the game, <c>SlingshotPhysicsGame</c>, does).
    /// </summary>
    public static class SlingshotPhysicsLook
    {
        /// <summary>The longest pull (cells; a longer drag holds there) and the shortest that shoots (a shorter one lets go).</summary>
        public const float MaxPull = 1.7f, MinPull = 0.3f;

        /// <summary>The aim's dotted arc: its length in seconds of flight and the time between two dots.</summary>
        public const float TrajectorySeconds = 0.6f, DotEvery = 0.05f;

        /// <summary>The acorn's pop where it hit, and the wait after the last break before the cleared card.</summary>
        public const float PopSeconds = 0.35f, ClearedDelay = 0.6f;

        /// <summary>The item box's share of a cell (the drawing's, the same as the precomputed version's).</summary>
        public const float ItemWidth = SlingshotLook.ItemWidthShare, ItemHeight = SlingshotLook.ItemHeightShare;

        /// <summary>
        /// The pouch at rest in the world, the same on every phone (the game's <c>PouchX</c>, <c>PouchY</c>): the slingshot is
        /// placed on the page from it, so a pull launches the same acorn whatever the screen's shape.
        /// </summary>
        public const float PouchX = 3f, PouchY = -1.3f;

        /// <summary>
        /// The page's regions (<see cref="SlingshotLook.Page"/>) with the slingshot moved so that its pouch rests on the world's
        /// pouch: its foot stays where it was, its top follows the pouch.
        /// </summary>
        public static SlingshotRegions Page(Box safe, float u)
        {
            SlingshotRegions r = SlingshotLook.Page(safe, u);
            (float x, float y) = ToScreen(r, PouchX, PouchY);

            // The pouch rests a fifth of the way down the slingshot's box (SlingshotLook.Fork).
            float height = (r.Sling.Bottom - y) / 0.8f;
            Box sling = new Box(x - (r.Sling.Width / 2f), r.Sling.Bottom - height, x + (r.Sling.Width / 2f), r.Sling.Bottom);
            return r with { Sling = sling };
        }

        /// <summary>A world point on the screen.</summary>
        public static (float X, float Y) ToScreen(SlingshotRegions r, float x, float y) =>
            (r.Shelves.Left + (x * r.Cell), r.Planks[r.Planks.Length - 1].Top - (y * r.Cell));

        /// <summary>A screen point in the world.</summary>
        public static (float X, float Y) ToWorld(SlingshotRegions r, float sx, float sy) =>
            ((sx - r.Shelves.Left) / r.Cell, (r.Planks[r.Planks.Length - 1].Top - sy) / r.Cell);

        /// <summary>The pouch at rest, in the world: where every acorn starts.</summary>
        public static (float X, float Y) Pouch(SlingshotRegions r) => (PouchX, PouchY);

        /// <summary>
        /// The pull of a finger at (<paramref name="fingerX"/>, <paramref name="fingerY"/>) on the screen: the pouch pulled there
        /// (held at <see cref="MaxPull"/>), the launch velocity it gives (the opposite way, a full pull at
        /// <paramref name="maxSpeed"/>), its strength (0–1) and whether it is long enough to shoot.
        /// </summary>
        public static (float PouchX, float PouchY, float Vx, float Vy, float Strength, bool Shoots) Pull(SlingshotRegions r, float fingerX, float fingerY, float maxSpeed)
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

            float strength = length / MaxPull;
            float speed = strength * maxSpeed;
            float vx = length > 1e-4f ? -dx / length * speed : 0f, vy = length > 1e-4f ? -dy / length * speed : 0f;
            (float px, float py) = ToScreen(r, ox + dx, oy + dy);
            return (px, py, vx, vy, strength, length >= MinPull);
        }

        /// <summary>The item box (unturned) whose middle is the world point (x, y).</summary>
        public static Box ItemBox(SlingshotRegions r, float x, float y)
        {
            (float sx, float sy) = ToScreen(r, x, y);
            return Box.FromCenter(sx, sy, ItemWidth * r.Cell, ItemHeight * r.Cell);
        }

        /// <summary>How far from an item's middle (cells) a tap still aims at it.</summary>
        public const float TapReach = 0.75f;

        /// <summary>The shelves' touch target: both shelves with a little room past their ends and over the upper one's items.</summary>
        public static Box ShelvesArea(SlingshotRegions r)
        {
            Box s = r.Shelves;
            return new Box(s.Left - (r.Cell * 0.3f), s.Top - (r.Cell * 0.2f), s.Right + (r.Cell * 0.3f), s.Bottom);
        }

        /// <summary>The bounds of an item box turned by <paramref name="angle"/> radians (its touch target).</summary>
        public static Box TurnedBounds(Box box, float angle)
        {
            float c = Math.Abs((float)Math.Cos(angle)), s = Math.Abs((float)Math.Sin(angle));
            return Box.FromCenter(box.CenterX, box.CenterY, (box.Width * c) + (box.Height * s), (box.Width * s) + (box.Height * c));
        }

        /// <summary>A world turn (radians, counter-clockwise with y up) as the painter's clockwise degrees on the screen.</summary>
        public static float Degrees(float angle) => -angle * 180f / (float)Math.PI;

        /// <summary>
        /// Where a finger takes the band: round the slingshot, from the shelves' bottom to the page's bottom, between Twig and
        /// the reward chip. A drag that starts here aims; one that starts on an item is a tap.
        /// </summary>
        public static Box PullArea(SlingshotRegions r)
        {
            float half = Math.Max(r.Sling.Width * 1.1f, r.Cell * 1.2f);
            float left = Math.Max(r.Hero.Right, r.Sling.CenterX - half), right = Math.Min(r.Reward.Left, r.Sling.CenterX + half);
            return new Box(left, Math.Max(r.Planks[r.Planks.Length - 1].Bottom + (r.Cell * 0.15f), r.Sling.Top - (r.Sling.Height * 0.25f)), right, r.Hint.Top);
        }
    }
}
