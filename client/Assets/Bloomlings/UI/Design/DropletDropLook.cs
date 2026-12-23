using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// Droplet Drop's page regions (<see cref="DropletDropLook.Page"/>): the header (info, close, the owner's logo), the
    /// checkpoints' bar (the points to the next milestone on its plaque) and the time left under it, the owner's branch with a
    /// drop hanging over each lane, the leaves' rows (their middles), the pots on the owner's plank, and the drops' card.
    /// </summary>
    public sealed record DropletDropRegions(Box Info, Box Close, Box Logo, Box Bar, Box Timer, Box Branch,
        float BoardLeft, float Lane, float HangY, float DropHeight, IReadOnlyList<float> RowYs, float LeafWidth, float LeafHeight,
        IReadOnlyList<Box> Pots, Box Plank, Box Drops, IReadOnlyList<Box> StartHits);

    /// <summary>
    /// Droplet Drop's page (the owner's mockup of 2026-12-16), engine-free: its layout from the safe area, the lanes' and leaves'
    /// places, and the moments of its motion (a drop falling from its branch onto the first leaf, hopping from leaf to leaf, a
    /// struck leaf wiggling, the drop slipping over the pots' rim into its pot, the pot's pulse and its "+N").
    /// </summary>
    public static class DropletDropLook
    {
        /// <summary>
        /// The header's and rows' sizes in reference units (a 1080 px page; the mockup measured): the side margin and the gap
        /// over the buttons, the round buttons, the logo's height (its aspect <see cref="LogoAspect"/>), the bar's side margin
        /// and height (its plaque rising over it), the time left's pill, the board's side margin, the drops' card, and the gaps.
        /// </summary>
        public const float HeaderSide = 24f, HeaderTop = 12f, ButtonSize = 112f, LogoHeight = 200f, BarSide = 14f, BarHeight = 176f,
            TimerWidth = 210f, PillHeight = 60f, BoardSide = 24f, CardWidth = 236f, CardHeight = 200f, Gap = 14f, BottomGap = 24f;

        /// <summary>The owner's pictures' aspects (<c>tools/droplet-drop/prepare_droplet.py</c>): the logo, the branch, the drop, the leaf, the pot, the plank.</summary>
        public const float LogoAspect = 768f / 325f, BranchAspect = 977f / 184f, DropAspect = 256f / 346f, LeafAspect = 256f / 180f,
            PotAspect = 384f / 389f, PlankAspect = 1024f / 90f;

        /// <summary>The branch's rod (its middle, a share of the picture's height from its top), where the drops hang.</summary>
        public const float RodShare = 0.5f;

        /// <summary>A hanging drop's height and a pot's width, shares of a lane; a leaf's width, a share of a lane.</summary>
        public const float DropShare = 0.6f, PotShare = 0.88f, LeafShare = 0.46f;

        /// <summary>
        /// The page's regions in <paramref name="safe"/> (<paramref name="u"/> px a reference unit): six lanes across the board,
        /// the branch on top, the leaves' rows evenly between the hanging drops and the pots.
        /// </summary>
        public static DropletDropRegions Page(Box safe, float u)
        {
            float top = safe.Top + (HeaderTop * u), side = HeaderSide * u, button = ButtonSize * u;
            Box info = new Box(safe.Left + side, top, safe.Left + side + button, top + button);
            Box close = new Box(safe.Right - side - button, top, safe.Right - side, top + button);
            float room = close.Left - info.Right - (24f * u);
            float logoH = Math.Min(LogoHeight * u, room / LogoAspect), logoW = logoH * LogoAspect;
            float logoTop = safe.Top + (Math.Max(0f, HeaderTop - 8f) * u);
            Box logo = new Box(safe.CenterX - (logoW / 2f), logoTop, safe.CenterX + (logoW / 2f), logoTop + logoH);
            // One bar (the owner's word of 2026-12-16: "two progress bars on top, do it differently"): its plaque, the points to
            // the next milestone, rises over its top.
            float barTop = logo.Bottom + (2f * u) + (ProgressBarLook.PlaqueRise * BarHeight * u);
            Box bar = new Box(safe.Left + (BarSide * u), barTop, safe.Right - (BarSide * u), barTop + (BarHeight * u));
            float pillTop = bar.Bottom + (4f * u);
            Box timer = Box.FromCenter(safe.CenterX, pillTop + (PillHeight * u / 2f), TimerWidth * u, PillHeight * u);

            float boardW = safe.Width - (2f * BoardSide * u), lane = boardW / DropletBoard.Lanes, boardLeft = safe.Left + (BoardSide * u);
            float branchW = boardW + (2f * 12f * u), branchH = branchW / BranchAspect;
            Box branch = new Box(safe.CenterX - (branchW / 2f), timer.Bottom + (Gap * u), safe.CenterX + (branchW / 2f), timer.Bottom + (Gap * u) + branchH);
            float dropH = lane * DropShare;
            float hangY = branch.Top + (branchH * RodShare) + (dropH * 0.55f);

            // The drops' card at the bottom, the plank and the pots over it.
            float cardBottom = safe.Bottom - (BottomGap * u);
            Box card = new Box(safe.CenterX - (CardWidth * u / 2f), cardBottom - (CardHeight * u), safe.CenterX + (CardWidth * u / 2f), cardBottom);
            float plankH = boardW / PlankAspect;
            Box plank = new Box(boardLeft, card.Top - (Gap * u) - plankH, boardLeft + boardW, card.Top - (Gap * u));
            float potW = lane * PotShare, potH = potW / PotAspect;
            var pots = new Box[DropletBoard.Lanes];
            for (int i = 0; i < pots.Length; i++)
            {
                float cx = boardLeft + ((i + 0.5f) * lane);
                pots[i] = new Box(cx - (potW / 2f), plank.Top + (plankH * 0.3f) - potH, cx + (potW / 2f), plank.Top + (plankH * 0.3f));
            }

            float rowsTop = hangY + (dropH * 0.5f) + (Gap * u * 2f), rowsBottom = pots[0].Top - (Gap * u * 2f);
            float pitch = (rowsBottom - rowsTop) / DropletBoard.LeafRows;
            var rows = new float[DropletBoard.LeafRows];
            for (int r = 0; r < rows.Length; r++)
            {
                rows[r] = rowsTop + ((r + 0.5f) * pitch);
            }

            float leafW = Math.Min(lane * LeafShare, pitch * 0.95f * LeafAspect), leafH = leafW / LeafAspect;
            var hits = new Box[DropletBoard.Lanes];
            for (int i = 0; i < hits.Length; i++)
            {
                hits[i] = new Box(boardLeft + (i * lane) + 0.5f, branch.Top, boardLeft + ((i + 1) * lane) - 0.5f, Math.Max(hangY + (dropH * 0.6f), branch.Top + (140f * u)));
            }

            return new DropletDropRegions(info, close, logo, bar, timer, branch, boardLeft, lane, hangY, dropH, rows, leafW, leafH,
                pots, plank, card, hits);
        }

        /// <summary>A lane place's x on the page (lanes, a lane's middle a whole number).</summary>
        public static float X(DropletDropRegions r, float lane) => r.BoardLeft + ((lane + 0.5f) * r.Lane);

        /// <summary>A hanging drop's box over lane <paramref name="lane"/>.</summary>
        public static Box Hanging(DropletDropRegions r, int lane, float scale = 1f)
        {
            float h = r.DropHeight * scale;
            return Box.FromCenter(X(r, lane), r.HangY, h * DropAspect, h);
        }

        /// <summary>Leaf <paramref name="row"/> at lane place <paramref name="x"/>.</summary>
        public static Box Leaf(DropletDropRegions r, int row, float x) => Box.FromCenter(X(r, x), r.RowYs[row], r.LeafWidth, r.LeafHeight);

        // ---- Motion -------------------------------------------------------------------------------------------------------

        /// <summary>The fall from the branch onto the first leaf, a hop from leaf to leaf, the slip over the rim into the pot.</summary>
        public const float FallSeconds = 0.32f, HopSeconds = 0.2f, SinkSeconds = 0.3f, WiggleSeconds = 0.4f;

        /// <summary>A falling drop's height, a share of a hanging one's.</summary>
        public const float FallingShare = 0.8f;

        /// <summary>How long a drop takes from its tap to its pot.</summary>
        public static float FallTotal => FallSeconds + (DropletBoard.LeafRows * HopSeconds) + SinkSeconds;

        /// <summary>When a drop touches leaf row <paramref name="row"/> after its tap.</summary>
        public static float HitAt(int row) => FallSeconds + (row * HopSeconds);

        /// <summary>
        /// A falling drop's centre (page px) and its alpha <paramref name="since"/> its tap on the way <paramref name="path"/>:
        /// falling straight onto the first leaf, then each hop a little arc half a lane aside down to the next leaf, the last one
        /// over the pots' rim into its pot, where it sinks and fades. Null before the tap and once it is in the pot.
        /// </summary>
        public static (float X, float Y, float Alpha)? DropAt(DropletDropRegions r, IReadOnlyList<float> path, float since)
        {
            if (since < 0f || since >= FallTotal)
            {
                return null;
            }

            float falling = r.DropHeight * FallingShare;
            float Rest(int row) => r.RowYs[row] - (r.LeafHeight * 0.35f) - (falling * 0.42f);
            Box pot = r.Pots[(int)Math.Round(path[path.Count - 1])];
            float mouth = pot.Top + (pot.Height * 0.12f);
            if (since < FallSeconds)
            {
                float t = since / FallSeconds;
                return (X(r, path[0]), r.HangY + ((Rest(0) - r.HangY) * t * t), 1f);
            }

            float hop = (since - FallSeconds) / HopSeconds;
            int k = Math.Min(DropletBoard.LeafRows, (int)Math.Floor(hop));
            if (k < DropletBoard.LeafRows)
            {
                float s = hop - k;
                float y0 = Rest(k), y1 = k + 1 < DropletBoard.LeafRows ? Rest(k + 1) : mouth;
                float x = X(r, path[k]) + ((X(r, path[k + 1]) - X(r, path[k])) * s);
                float y = y0 + ((y1 - y0) * s * s) - ((float)Math.Sin(s * Math.PI) * (r.RowYs.Count > 1 ? (r.RowYs[1] - r.RowYs[0]) * 0.32f : 0f));
                return (x, y, 1f);
            }

            float sink = (since - FallSeconds - (DropletBoard.LeafRows * HopSeconds)) / SinkSeconds;
            float deep = 1f - ((1f - sink) * (1f - sink));
            return (X(r, path[path.Count - 1]), mouth + (pot.Height * DiveDepth * deep), 1f - (sink * sink * sink * sink));
        }

        /// <summary>A struck leaf's turn (degrees) <paramref name="since"/> it was struck: a quick wiggle settling back.</summary>
        public static float Wiggle(float since)
        {
            if (since < 0f || since >= WiggleSeconds)
            {
                return 0f;
            }

            float t = since / WiggleSeconds;
            return (float)Math.Sin(t * Math.PI * 3f) * (1f - t) * 16f;
        }

        // ---- The landing (the owner's word of 2026-12-16: "now the animation of the drop landing in the pot") ---------------

        /// <summary>The pot's opening in its picture, shares of its box: the ellipse a drop dives into.</summary>
        public const float MouthX = 0.5f, MouthY = 0.152f, MouthRx = 0.38f, MouthRy = 0.112f;

        /// <summary>How deep a drop dives below the pot's mouth, a share of the pot's height (out of sight behind its front lip).</summary>
        public const float DiveDepth = 0.62f;

        /// <summary>When a drop reaches its pot's mouth after its tap: its dive and the landing start.</summary>
        public static float EnterAt => FallTotal - SinkSeconds;

        /// <summary>
        /// The landing after the drop reached the mouth: the splash a moment later (the drop's foot in the water), the pot's
        /// squash and wobble, the crown round the mouth, the spray thrown up, the light behind the pot and the flash on it.
        /// </summary>
        public const float SplashDelay = 0.05f, SquashSeconds = 0.62f, CrownSeconds = 0.42f, SpraySeconds = 0.82f, BurstSeconds = 0.55f, FlashSeconds = 0.22f;

        /// <summary>How many drops the spray throws, and how many stand up round the mouth in the crown.</summary>
        public const int SprayDrops = 7, CrownDrops = 7;

        /// <summary>The opening of a pot drawn in <paramref name="pot"/>: its ellipse's centre and half axes (page px).</summary>
        public static (float X, float Y, float Rx, float Ry) Mouth(Box pot) =>
            (pot.Left + (pot.Width * MouthX), pot.Top + (pot.Height * MouthY), pot.Width * MouthRx, pot.Height * MouthRy);

        /// <summary>The diving drop's stretch (x, y scale) <paramref name="since"/> it reached the mouth: thinner and longer as it slips in.</summary>
        public static (float X, float Y) Dive(float since)
        {
            if (since <= 0f)
            {
                return (1f, 1f);
            }

            float t = Math.Min(1f, since / (SinkSeconds * 0.45f));
            float e = t * (2f - t);
            return (1f - (0.2f * e), 1f + (0.24f * e));
        }

        /// <summary>
        /// The pot's squash and stretch (x, y scale about its foot) <paramref name="since"/> the drop reached its mouth: squashed
        /// as the water lands, springing up taller and thinner, settling in a fading wobble.
        /// </summary>
        public static (float X, float Y) Squash(float since)
        {
            float t = since - SplashDelay;
            if (t <= 0f || t >= SquashSeconds)
            {
                return (1f, 1f);
            }

            float s = (float)(Math.Exp(-t / 0.17f) * Math.Sin(t / 0.26f * 2.0 * Math.PI));
            return (1f + (0.16f * s), 1f - (0.2f * s));
        }

        /// <summary>The crown of water round the mouth <paramref name="since"/> the drop reached it: its growth (0–1) and alpha.</summary>
        public static (float Grow, float Alpha) Crown(float since)
        {
            float t = (since - SplashDelay) / CrownSeconds;
            if (t <= 0f || t >= 1f)
            {
                return (0f, 0f);
            }

            return (1f - ((1f - t) * (1f - t)), t < 0.2f ? t / 0.2f : 1f - ((t - 0.2f) / 0.8f));
        }

        /// <summary>
        /// Spray drop <paramref name="k"/> (0 to <see cref="SprayDrops"/> − 1) <paramref name="since"/> the drop reached the mouth:
        /// thrown up out of the mouth in a fan and falling back, its offset from the mouth's centre and its size (shares of the
        /// pot's width), its turn (degrees, its tip trailing) and alpha; null outside its flight.
        /// </summary>
        public static (float Dx, float Dy, float Size, float Turn, float Alpha)? Spray(int k, float since)
        {
            float t = since - SplashDelay;
            if (k < 0 || k >= SprayDrops || t <= 0f || t >= SpraySeconds)
            {
                return null;
            }

            float side = (k / (float)(SprayDrops - 1)) - 0.5f;
            float angle = side * 1.35f;
            float speed = 4.5f + (0.9f * (((k * 5) + 2) % 4) / 3f) - (1.4f * Math.Abs(side));
            const float gravity = 13f;
            float vx = (float)Math.Sin(angle) * speed, vy = -(float)Math.Cos(angle) * speed;
            float dx = (vx * t) + (side * MouthRx * 0.8f), dy = (vy * t) + (0.5f * gravity * t * t);
            float turn = (float)(Math.Atan2(-vx, vy + (gravity * t)) * 180.0 / Math.PI);
            float u = t / SpraySeconds;
            float size = (0.21f + (0.06f * ((k * 2) % 3))) * (1f - (0.3f * u));
            return (dx, dy, size, turn, u < 0.65f ? 1f : 1f - ((u - 0.65f) / 0.35f));
        }

        /// <summary>
        /// Crown drop <paramref name="k"/> (0 to <see cref="CrownDrops"/> − 1) <paramref name="since"/> the drop reached the
        /// mouth: standing up round the back of the mouth's ellipse and leaning out, rising and sinking back; its foot's place on the ellipse
        /// (shares of its half axes from its centre), its height (a share of the pot's width) and its lean (degrees); null outside it.
        /// </summary>
        public static (float Ex, float Ey, float Height, float Lean)? CrownDrop(int k, float since)
        {
            float t = (since - SplashDelay) / CrownSeconds;
            if (k < 0 || k >= CrownDrops || t <= 0f || t >= 1f)
            {
                return null;
            }

            double around = Math.PI * (1.08 + (0.84 * k / (CrownDrops - 1)));
            float ex = (float)Math.Cos(around), ey = (float)Math.Sin(around);
            float spread = 1f + (0.2f * t);
            float rise = (float)Math.Pow(Math.Sin(Math.PI * Math.Min(1f, t * 1.15f)), 0.6);
            float tall = 0.17f + (0.07f * ((k * 4) % 3) / 2f);
            return (ex * spread, ey * spread, tall * rise, ex * 32f);
        }

        /// <summary>The light behind the pot <paramref name="since"/> the drop reached it: its growth (0–1) and alpha.</summary>
        public static (float Grow, float Alpha) Burst(float since)
        {
            float t = (since - SplashDelay) / BurstSeconds;
            if (t <= 0f || t >= 1f)
            {
                return (0f, 0f);
            }

            return (1f - ((1f - t) * (1f - t) * (1f - t)), (1f - t) * (1f - t));
        }

        /// <summary>The flash over the pot <paramref name="since"/> the water landed in it: its alpha.</summary>
        public static float Flash(float since)
        {
            float t = (since - SplashDelay) / FlashSeconds;
            return t <= 0f || t >= 1f ? 0f : (1f - t) * (1f - t);
        }

        // ---- The points' flight (the owner's word of 2026-12-16: "the +50 must fly beautifully as a drop into the progress
        // bar, and fill it, so the player sees where they go and why") ------------------------------------------------------

        /// <summary>
        /// After a drop sinks: its "+N" pops over its pot, then flies as a drop into the bar's fill end, splashes there, and the
        /// bar and its count fill with its points.
        /// </summary>
        public const float PopSeconds = 0.32f, FlySeconds = 0.72f, CountSeconds = 0.45f, SplashSeconds = 0.30f;

        /// <summary>When the flying "+N" reaches the bar, after its drop sank.</summary>
        public static float ArriveAfter => PopSeconds + FlySeconds;

        /// <summary>How long after its tap a drop's points are all counted on the bar.</summary>
        public static float CreditedAfter => FallTotal + ArriveAfter + CountSeconds;

        /// <summary>The flying drop's height, a share of a hanging one's (big enough to follow up the page).</summary>
        public const float FlightShare = 1.15f;

        /// <summary>The drop by the points left on the bar, a share of the channel's height, and how much the count bumps while points land.</summary>
        public const float BarDropShare = 1.05f, CountBump = 0.14f;

        /// <summary>The "+N"'s scale over its pot <paramref name="since"/> its drop sank: popping in past its size and settling; 0 once it flies.</summary>
        public static float Pop(float since)
        {
            if (since < 0f || since >= PopSeconds)
            {
                return 0f;
            }

            float t = since / PopSeconds;
            return t < 0.55f ? 1.2f * (t / 0.55f) : 1.2f - (0.2f * ((t - 0.55f) / 0.45f));
        }

        /// <summary>
        /// The flying "+N" drop <paramref name="since"/> its drop sank, from (<paramref name="x0"/>, <paramref name="y0"/>) over
        /// its pot to (<paramref name="x1"/>, <paramref name="y1"/>) on the bar: rising straight up first, then swinging over
        /// to the bar, eased in and out, shrinking a little; null outside the flight.
        /// </summary>
        public static (float X, float Y, float Scale)? Fly(float x0, float y0, float x1, float y1, float since)
        {
            float t = (since - PopSeconds) / FlySeconds;
            if (t < 0f || t >= 1f)
            {
                return null;
            }

            float e = t * t * (3f - (2f * t));
            float cx = x0, cy = y1 + ((y0 - y1) * 0.18f);
            float a = 1f - e;
            float x = (a * a * x0) + (2f * a * e * cx) + (e * e * x1);
            float y = (a * a * y0) + (2f * a * e * cy) + (e * e * y1);
            return (x, y, 1f - (0.3f * e));
        }

        /// <summary>The share of a drop's points counted on the bar <paramref name="since"/> it sank (0 until its "+N" arrives, 1 once counted).</summary>
        public static float Counted(float since) => Math.Max(0f, Math.Min(1f, (since - ArriveAfter) / CountSeconds));

        /// <summary>The splash at the bar where the "+N" arrives <paramref name="since"/> its drop sank: how far it is (0–1) and its light's alpha. It is over before the fill has come to a checkpoint.</summary>
        public static (float Grow, float Alpha) Splash(float since)
        {
            float t = (since - ArriveAfter) / SplashSeconds;
            if (t < 0f || t >= 1f)
            {
                return (0f, 0f);
            }

            return (t, 1f - t);
        }

        /// <summary>How many small drops spring up off the bar where the points land.</summary>
        public const int BarDrops = 7;

        /// <summary>
        /// Drop <paramref name="k"/> (0 to <see cref="BarDrops"/> − 1) of that splash, <paramref name="grow"/> of its time on: a low fan up and out of the
        /// place the points landed on, its offset and height (shares of the flying drop's height), its turn (degrees, its tip trailing) and alpha.
        /// </summary>
        public static (float Dx, float Dy, float Size, float Turn, float Alpha) BarSpray(int k, float grow)
        {
            float side = (k / (float)(BarDrops - 1)) - 0.5f, angle = side * 2.3f, speed = 1.25f + (0.45f * (((k * 5) + 2) % 4) / 3f);
            const float gravity = 2.1f;
            float vx = (float)Math.Sin(angle) * speed, vy = -(float)Math.Cos(angle) * speed;
            return ((vx * grow) + (side * 0.25f), (vy * grow) + (0.5f * gravity * grow * grow), (0.32f + (0.07f * ((k * 2) % 3))) * (1f - (0.45f * grow)),
                (float)(Math.Atan2(-vx, vy + (gravity * grow)) * 180.0 / Math.PI), grow < 0.55f ? 1f : 1f - ((grow - 0.55f) / 0.45f));
        }

        /// <summary>A sideways shake <paramref name="since"/> a refused tap (a share of the box's width).</summary>
        public static float Shake(float since)
        {
            if (since < 0f || since >= 0.4f)
            {
                return 0f;
            }

            float t = since / 0.4f;
            return (float)Math.Sin(t * Math.PI * 6) * (1f - t) * 0.06f;
        }

        /// <summary>A hanging drop's gentle sway (its turn in degrees) at the page's time <paramref name="now"/>, each lane its own phase.</summary>
        public static float Sway(int lane, float now) => (float)Math.Sin((now * 2.2f) + (lane * 1.3f)) * 4f;

        /// <summary>How long a milestone's card waits after the drop that reached it sank.</summary>
        public const float ReachedDelay = 0.8f;
    }
}
