using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The page of Twig's Slingshot (the owner's prototype of 2026-12-13): the header (back, the title on the wooden sign, the
    /// time left), the shelf bar, the acorns left and the test button under it, the two shelves, Twig at the left of his slingshot
    /// at the bottom with the shelf's reward at the right, and the hint. Slingshot+'s page (<see cref="SlingshotPhysicsLook.Page"/>)
    /// has its own header: <see cref="Back"/> is its close at the top right, <see cref="Info"/> its info button at the top left,
    /// <see cref="Title"/> the owner's logo between them, <see cref="Timer"/> a pill under the logo and <see cref="Bar"/> the
    /// checkpoints' progress bar.
    /// </summary>
    public sealed record SlingshotRegions(Box Back, Box Title, Box Timer, Box Bar, Box Shelves, Box[] Planks, float Cell,
        Box Sling, Box Hero, Box Acorns, Box Reward, Box Test, Box Hint)
    {
        /// <summary>Slingshot+'s info button at the header's top left (empty on the precomputed page).</summary>
        public Box Info { get; init; }
    }

    /// <summary>One item as drawn at a moment of a shot: where it stands (a level, between levels while it falls), its hits left, whether it shows.</summary>
    public readonly struct ShelfItemPose
    {
        public ShelfItemPose(int id, ShelfItemKind kind, float level, int hp, bool shown, float flash)
        {
            Id = id;
            Kind = kind;
            Level = level;
            Hp = hp;
            Shown = shown;
            Flash = flash;
        }

        public int Id { get; }

        public ShelfItemKind Kind { get; }

        public float Level { get; }

        public int Hp { get; }

        public bool Shown { get; }

        /// <summary>A short white flash (1 → 0) after a hit or a crack.</summary>
        public float Flash { get; }
    }

    /// <summary>A break to draw: the item's kind and level, and the seconds since it broke (shards fly for <see cref="SlingshotLook.ShardSeconds"/>).</summary>
    public readonly struct ShelfBreak
    {
        public ShelfBreak(int id, ShelfItemKind kind, int level, float since)
        {
            Id = id;
            Kind = kind;
            Level = level;
            Since = since;
        }

        public int Id { get; }

        public ShelfItemKind Kind { get; }

        public int Level { get; }

        public float Since { get; }
    }

    /// <summary>
    /// Twig's Slingshot's layout and motion, engine-free (both builds): the page's regions, an item's box at a level, the
    /// acorn's arc, and a shot's pose at a moment (<see cref="Pose"/>): the steps of the chain worked out by
    /// <see cref="SlingshotGame"/> played back in time: the pull, the acorn's flight, the hit, then each step's fall (it
    /// speeds up, as a fall does) and its landing.
    /// </summary>
    public static class SlingshotLook
    {
        /// <summary>The band's pull before the shot, the acorn's flight, a fall of one level (and each more), the pause after a landing, the shards' flight.</summary>
        public const float PullSeconds = 0.14f, FlightSeconds = 0.42f, FallSeconds = 0.16f, FallPerLevel = 0.05f, LandPause = 0.08f,
            ShardSeconds = 0.6f, FlashSeconds = 0.25f, SettleSeconds = 0.35f;

        /// <summary>An item's box inside its cell: a little narrower than the cell, standing on its floor.</summary>
        public const float ItemWidthShare = 0.78f, ItemHeightShare = 0.92f;

        /// <summary>The plank's thickness, as a share of a cell.</summary>
        public const float PlankShare = 0.2f;

        /// <summary>The page's regions in the safe area <paramref name="safe"/>, <paramref name="u"/> one reference unit.</summary>
        public static SlingshotRegions Page(Box safe, float u)
        {
            float w = safe.Width;
            float top = safe.Top + (16f * u);
            Box back = new Box(safe.Left + (24f * u), top, safe.Left + (24f * u) + (112f * u), top + (112f * u));
            Box timer = new Box(safe.Right - (24f * u) - (170f * u), top + (20f * u), safe.Right - (24f * u), top + (92f * u));
            Box title = new Box(back.Right + (20f * u), top, timer.Left - (20f * u), top + (112f * u));
            Box bar = new Box(safe.Left + (w * 0.08f), back.Bottom + (26f * u), safe.Right - (w * 0.08f), back.Bottom + (26f * u) + (52f * u));

            // The bottom: the hint, then Twig, the slingshot and the reward in one band.
            Box hint = new Box(safe.Left, safe.Bottom - (70f * u), safe.Right, safe.Bottom - (10f * u));
            float bandHeight = Math.Min(w * 0.42f, safe.Height * 0.22f);
            Box band = new Box(safe.Left, hint.Top - bandHeight, safe.Right, hint.Top);

            // The shelves between: six columns, two shelves of four levels each with its plank.
            // Under the bar: the acorns left at the left, the test button at the right.
            float pillH = 84f * u;
            Box acorns = new Box(safe.Left + (24f * u), bar.Bottom + (20f * u), safe.Left + (24f * u) + (w * 0.26f), bar.Bottom + (20f * u) + pillH);
            Box test = new Box(safe.Right - (24f * u) - (w * 0.36f), acorns.Top + (6f * u), safe.Right - (24f * u), acorns.Bottom - (6f * u));
            float areaTop = acorns.Bottom + (20f * u), areaBottom = band.Top - (10f * u);
            float levels = (2f * SlingshotGame.MaxStack) + (2f * PlankShare) + 1.1f;
            float cell = Math.Min(w * 0.9f / SlingshotGame.Columns, (areaBottom - areaTop) / levels);
            float shelfWidth = cell * SlingshotGame.Columns;
            float left = safe.CenterX - (shelfWidth / 2f);
            float used = cell * levels;
            float y = areaTop + Math.Max(0f, (areaBottom - areaTop - used) / 2f) + (cell * 0.4f);
            var planks = new Box[SlingshotGame.Shelves];
            for (int s = 0; s < SlingshotGame.Shelves; s++)
            {
                float plankTop = y + (cell * SlingshotGame.MaxStack);
                planks[s] = new Box(left - (cell * 0.18f), plankTop, left + shelfWidth + (cell * 0.18f), plankTop + (cell * PlankShare));
                y = planks[s].Bottom + (cell * 0.5f);
            }

            Box shelves = new Box(left, planks[0].Top - (cell * SlingshotGame.MaxStack), left + shelfWidth, planks[SlingshotGame.Shelves - 1].Bottom);
            float slingW = band.Height * 0.5f;
            Box sling = new Box(band.CenterX - (slingW / 2f), band.Top + (band.Height * 0.12f), band.CenterX + (slingW / 2f), band.Bottom - (14f * u));
            float heroH = band.Height * 0.95f;
            Box hero = new Box(safe.Left + (24f * u), band.Bottom - heroH, safe.Left + (24f * u) + (heroH * 0.8f), band.Bottom);
            Box reward = new Box(safe.Right - (24f * u) - (w * 0.2f), band.Top + (band.Height * 0.3f), safe.Right - (24f * u), band.Bottom - (8f * u));
            return new SlingshotRegions(back, title, timer, bar, shelves, planks, cell, sling, hero, acorns, reward, test, hint);
        }

        /// <summary>The cell of <paramref name="level"/> (fractional while falling) in <paramref name="column"/> on <paramref name="shelf"/>.</summary>
        public static Box Cell(SlingshotRegions r, int shelf, int column, float level)
        {
            float bottom = r.Planks[shelf].Top - (level * r.Cell);
            float left = r.Shelves.Left + (column * r.Cell);
            return new Box(left, bottom - r.Cell, left + r.Cell, bottom);
        }

        /// <summary>An item's own box in its cell: narrower, standing on the cell's floor.</summary>
        public static Box Item(Box cell) =>
            new Box(cell.CenterX - (cell.Width * ItemWidthShare / 2f), cell.Bottom - (cell.Height * ItemHeightShare), cell.CenterX + (cell.Width * ItemWidthShare / 2f), cell.Bottom);

        /// <summary>The slingshot's fork (its two tips) and the pouch at rest, in its box.</summary>
        public static (float LeftX, float RightX, float TipY, float PouchX, float PouchY) Fork(Box sling) =>
            (sling.Left + (sling.Width * 0.12f), sling.Right - (sling.Width * 0.12f), sling.Top + (sling.Height * 0.12f), sling.CenterX, sling.Top + (sling.Height * 0.2f));

        /// <summary>The pouch pulled back (0–1).</summary>
        public static (float X, float Y) Pouch(Box sling, float pull)
        {
            (_, _, _, float x, float y) = Fork(sling);
            return (x, y + (pull * sling.Height * 0.32f));
        }

        /// <summary>The acorn at <paramref name="t"/> (0–1) of its flight from the pouch to the target: a gentle arc rising over the straight line.</summary>
        public static (float X, float Y) Arc(float x0, float y0, float x1, float y1, float t)
        {
            float rise = Math.Max(Math.Abs(y1 - y0) * 0.35f, 40f);
            float x = x0 + ((x1 - x0) * t);
            float y = y0 + ((y1 - y0) * t) - (rise * 4f * t * (1f - t));
            return (x, y);
        }

        /// <summary>When the acorn hits, after the tap.</summary>
        public static float HitAt => PullSeconds + FlightSeconds;

        /// <summary>How long one step's fall takes for its longest drop.</summary>
        public static float FallTime(ShotStep step)
        {
            int drop = 0;
            foreach (ShelfFall f in step.Falls)
            {
                drop = Math.Max(drop, f.From - f.To);
            }

            return drop == 0 ? 0f : FallSeconds + ((drop - 1) * FallPerLevel);
        }

        /// <summary>When each step lands (the first, the hit, at <see cref="HitAt"/>).</summary>
        public static float[] StepTimes(SlingshotShot shot)
        {
            var times = new float[shot.Steps.Count];
            float t = HitAt;
            for (int i = 0; i < shot.Steps.Count; i++)
            {
                if (i > 0)
                {
                    t += LandPause + FallTime(shot.Steps[i]);
                }

                times[i] = t;
            }

            return times;
        }

        /// <summary>The shot's whole length: its last landing and the settle after.</summary>
        public static float Duration(SlingshotShot shot)
        {
            float[] times = StepTimes(shot);
            return (times.Length == 0 ? HitAt : times[times.Length - 1]) + SettleSeconds;
        }

        /// <summary>
        /// The column the shot hit at <paramref name="since"/> seconds after the tap: each item's level (falling between
        /// levels, speeding up), hits left and flash, and the breaks so far.
        /// </summary>
        public static (List<ShelfItemPose> Items, List<ShelfBreak> Breaks) Pose(SlingshotShot shot, float since)
        {
            var level = new Dictionary<int, float>();
            var hp = new Dictionary<int, int>();
            var kind = new Dictionary<int, ShelfItemKind>();
            var flash = new Dictionary<int, float>();
            var order = new List<int>();
            foreach (ShelfItem item in shot.Before)
            {
                level[item.Id] = item.Level;
                hp[item.Id] = item.Hp;
                kind[item.Id] = item.Kind;
                order.Add(item.Id);
            }

            var breaks = new List<ShelfBreak>();
            float[] times = StepTimes(shot);
            for (int i = 0; i < shot.Steps.Count; i++)
            {
                ShotStep step = shot.Steps[i];
                float land = times[i];
                float fall = FallTime(step);
                float start = land - fall;
                if (since < start)
                {
                    break;
                }

                foreach (ShelfFall f in step.Falls)
                {
                    if (since >= land || fall <= 0f)
                    {
                        level[f.Id] = f.To;
                    }
                    else
                    {
                        // From rest, speeding up: the drop goes with the square of the time.
                        float u = (since - start) / fall;
                        level[f.Id] = f.From - ((f.From - f.To) * u * u);
                    }
                }

                if (since < land)
                {
                    break;
                }

                foreach (ShelfDamage d in step.Damage)
                {
                    hp[d.Id] = d.HpAfter;
                    flash[d.Id] = Math.Max(0f, 1f - ((since - land) / FlashSeconds));
                    if (d.HpAfter == 0)
                    {
                        breaks.Add(new ShelfBreak(d.Id, kind[d.Id], (int)Math.Round(level[d.Id]), since - land));
                    }
                }
            }

            var items = new List<ShelfItemPose>();
            foreach (int id in order)
            {
                items.Add(new ShelfItemPose(id, kind[id], level[id], hp[id], hp[id] > 0, flash.TryGetValue(id, out float f) ? f : 0f));
            }

            return (items, breaks);
        }

        /// <summary>
        /// The shards of a break at <paramref name="since"/> seconds: <paramref name="count"/> pieces flung up and out from the
        /// item's middle and falling, each its offset (in cells) and its turn; the same for the same item id every time.
        /// </summary>
        public static IEnumerable<(float Dx, float Dy, float Size, float Turn)> Shards(int id, float since, int count = 7)
        {
            var random = new Random(id * 7919 + 17);
            for (int i = 0; i < count; i++)
            {
                float angle = (float)(-Math.PI / 2 + ((random.NextDouble() - 0.5) * 2.4));
                float speed = 1.4f + (float)random.NextDouble() * 1.6f;
                float vx = (float)Math.Cos(angle) * speed, vy = (float)Math.Sin(angle) * speed;
                float dx = vx * since, dy = (vy * since) + (4.5f * since * since);
                float size = 0.12f + (float)random.NextDouble() * 0.12f;
                yield return (dx, dy, size, (float)(random.NextDouble() * 360) + (since * 400f));
            }
        }

        /// <summary>
        /// The clay pot's outline for <c>IPainter.ShapeOf</c> (x and y in −1…1 of its box, negative inside): a body narrowing to
        /// its foot under a wider rim.
        /// </summary>
        public static float PotSdf(float x, float up)
        {
            // The mask's y grows upwards: the rim on top, the body narrowing to its foot.
            float y = -up;
            float rim = Math.Max(Math.Abs(x) - 0.98f, Math.Abs(y + 0.78f) - 0.2f);
            float half = 0.86f - (0.24f * (y + 0.6f) / 1.6f);
            float body = Math.Max(Math.Abs(x) - half, Math.Abs(y - 0.2f) - 0.8f);
            return Math.Min(rim, body);
        }

        /// <summary>The prototype's stage reward key and amount text: the strings the screen shows.</summary>
        public static string RewardKey(SlingshotStage stage) => stage.Reward switch
        {
            SlingshotRewardKind.Coins => "minigame.reward.coins",
            SlingshotRewardKind.Booster => "minigame.reward.booster",
            SlingshotRewardKind.CoinRush => "minigame.reward.coin_rush",
            _ => "minigame.reward.coins",
        };
    }
}
