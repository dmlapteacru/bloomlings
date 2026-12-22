// The physics slingshot's bots: like the game, they need Jitter2 (BLOOMLINGS_PHYSICS3D); Unity compiles them to nothing.
#if BLOOMLINGS_PHYSICS3D
using System;
using System.Collections.Generic;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>How one stage went for a bot: the acorns it took, and what each shot did (for the balance and the spectacle numbers).</summary>
    public sealed class PhysicsStageRun
    {
        public PhysicsStageRun(int stage)
        {
            Stage = stage;
        }

        public int Stage { get; }

        /// <summary>Whether the table was cleared within the bot's shots.</summary>
        public bool Cleared { get; internal set; }

        /// <summary>The acorns it took (its shots).</summary>
        public int Shots => Broken.Count;

        /// <summary>Each shot's items gone (broken, or knocked off), the ones knocked off the table, and the steps the shot took.</summary>
        public List<int> Broken { get; } = new List<int>();

        public List<int> Fallen { get; } = new List<int>();

        public List<int> Steps { get; } = new List<int>();

        /// <summary>Of the ones knocked off, those that went over the front edge, before the viewer's eyes.</summary>
        public List<int> Forward { get; } = new List<int>();

        /// <summary>Each shot's items set moving: gone, or moved more than a third of a cell, or turned more than 20 degrees.</summary>
        public List<int> Moved { get; } = new List<int>();

        /// <summary>The shots that broke the most at once.</summary>
        public int MostAtOnce
        {
            get
            {
                int most = 0;
                foreach (int n in Broken)
                {
                    most = Math.Max(most, n);
                }

                return most;
            }
        }
    }

    /// <summary>How a table went for a player in a hurry (<see cref="SlingshotPhysicsBot.PlayQuick"/>).</summary>
    public sealed class PhysicsQuickRun
    {
        public bool Cleared { get; internal set; }

        /// <summary>The acorns shot, those of them that struck nothing, and the taps no acorn went for (nothing was left there).</summary>
        public int Shots { get; internal set; }

        public int Misses { get; internal set; }

        public int Kept { get; internal set; }

        /// <summary>The acorns that came back, still in the air as the table was emptied (not among <see cref="Shots"/>).</summary>
        public int Forgiven { get; internal set; }

        /// <summary>The whole table in fixed steps, waits and all, from the first tap to the table empty and still.</summary>
        public int Steps { get; internal set; }

        /// <summary>The longest time after a strike with no shot after it that the tables were still busy (seconds).</summary>
        public float LongestSettle { get; internal set; }

        /// <summary>The most acorns about at once, in the air and on the tables, and the longest combo.</summary>
        public int MostAcorns { get; internal set; }

        public int BestCombo { get; internal set; }
    }

    /// <summary>
    /// The physics slingshot's bots, for its balance (product/plans/minigames-and-hero-rewards-2026-12-13.md §4.4–4.6), all
    /// aiming at points of the view plane (<see cref="PhysicsView"/>) as a player's finger does: a simple one that strikes the
    /// item holding the most up (high on its face, so it goes over backwards), a casual one that strikes any item it sees with a
    /// shaky aim (a new player), a good one that takes the best of a few such shots, and a greedy one that tries points on every
    /// item on a replay of the stage and takes the strike that leaves the fewest on the table (perfect play). Every item
    /// counts: the goal is an empty table. All deterministic for a seed.
    /// </summary>
    public static class SlingshotPhysicsBot
    {
        /// <summary>The casual bot's shake: its point off the item's middle by up to this share of its size on the page.</summary>
        public const float Shake = 0.3f;

        /// <summary>
        /// The simple bot, a player who has got the idea: the item it sees that holds the most up (what stands on it then falls;
        /// ties: the higher one, then the one nearer an end of the table), struck high on its face so it goes over backwards (a
        /// thing that pops at one hit, in its middle); never a thing pinned under a heavier one, nor where its last two shots went.
        /// </summary>
        public static (float U, float V) Simple(SlingshotPhysicsGame game, IReadOnlyList<(float U, float V)>? history = null)
        {
            (float U, float V)? pick = null;
            float bestHeld = float.MinValue;
            float bestFoot = float.MinValue, bestEnd = -1f;
            foreach (PhysicsItem item in game.Items)
            {
                // High on its face (in its middle for what pops at one hit), else wherever it shows; never where the last two
                // shots went (they changed little there).
                bool pops = item.Spec.Breakable && item.Hp <= 1;
                (float U, float V)? aim = null;
                foreach ((float fu, float fv) in new[] { (0f, pops ? 0f : 0.3f), (0f, 0f), (0f, -0.3f), (-0.3f, 0f), (0.3f, 0f) })
                {
                    if (Visible(game, item, fu, fv) is { } at && !Again(history, at))
                    {
                        aim = at;
                        break;
                    }
                }

                if (aim == null)
                {
                    continue;
                }

                // A thing a heavier one rests on hardly moves when struck: the player strikes what it holds up instead.
                float held = Held(game, item) - (!pops && Pinned(game, item) ? 100f : 0f);
                float foot = Bounds(item).Bottom;
                float end = Math.Abs(item.X - game.Nearest(item.X).X);
                if (held > bestHeld + 0.01f || (Math.Abs(held - bestHeld) <= 0.01f && (foot > bestFoot + 0.05f || (Math.Abs(foot - bestFoot) <= 0.05f && end > bestEnd))))
                {
                    pick = aim;
                    bestHeld = held;
                    bestFoot = foot;
                    bestEnd = end;
                }
            }

            if (pick is { } p)
            {
                return p;
            }

            PhysicsItem first = game.Items[0];
            (float u, float v, _) = PhysicsView.Project(first.X, first.Y, first.Z);
            return (u, v);
        }

        /// <summary>Whether <paramref name="aim"/> is where one of the last two shots went (it changed little there).</summary>
        private static bool Again(IReadOnlyList<(float U, float V)>? history, (float U, float V) aim)
        {
            if (history == null)
            {
                return false;
            }

            for (int i = Math.Max(0, history.Count - 2); i < history.Count; i++)
            {
                float du = history[i].U - aim.U, dv = history[i].V - aim.V;
                if ((du * du) + (dv * dv) < 0.15f * 0.15f)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// The casual bot: any item it sees, struck a little off its middle (the shake may miss it); with <paramref name="standing"/> one that
        /// stands, as long as any it sees does (a player in a hurry rarely goes for what is on its way down).
        /// </summary>
        public static (float U, float V) Casual(SlingshotPhysicsGame game, Random random, bool standing = false)
        {
            var seen = new List<(PhysicsItem Item, float U, float V)>();
            foreach (PhysicsItem item in game.Items)
            {
                if ((!standing || (item.Vx * item.Vx) + (item.Vy * item.Vy) + (item.Vz * item.Vz) < 0.25f) && Visible(game, item, 0f, 0f) is { } aim)
                {
                    seen.Add((item, aim.U, aim.V));
                }
            }

            if (seen.Count == 0 && standing)
            {
                return Casual(game, random);
            }

            if (seen.Count == 0)
            {
                PhysicsItem any = game.Items[random.Next(game.Items.Count)];
                (float u0, float v0, _) = PhysicsView.Project(any.X, any.Y, any.Z);
                return (u0, v0);
            }

            (PhysicsItem pick, float u, float v) = seen[random.Next(seen.Count)];
            (float left, float right, float bottom, float top) = Bounds(pick);
            float du = (float)((random.NextDouble() * 2.0) - 1.0) * Shake * (right - left);
            float dv = (float)((random.NextDouble() * 2.0) - 1.0) * Shake * (top - bottom);
            return (u + du, v + dv);
        }

        /// <summary>
        /// A good player: of <see cref="Ideas"/> shots a new player would take, the one that leaves the fewest items, tried on a
        /// replay of the stage's shots so far (no perfect aim, no perfect plan: the greedy bot's).
        /// </summary>
        public static (float U, float V) Good(SlingshotPhysicsGame game, IReadOnlyList<(float U, float V)> history, Random random)
        {
            (float U, float V) best = default;
            int fewest = int.MaxValue;
            for (int i = 0; i < Ideas; i++)
            {
                (float u, float v) = Casual(game, random);
                using SlingshotPhysicsGame copy = Replay(game.Stages, game.Stage, history);
                copy.AddAcorns(1);
                copy.FireAt(u, v);
                copy.RunShot();
                if (copy.Items.Count < fewest)
                {
                    best = (u, v);
                    fewest = copy.Items.Count;
                }
            }

            return best;
        }

        /// <summary>The shots a good player (<see cref="Good"/>) weighs before each.</summary>
        public const int Ideas = 4;

        /// <summary>
        /// The greedy bot: every item's middle, its top and its foot, and its sides, tried on a replay of the stage's shots so
        /// far; the strike that leaves the fewest items, then takes the most, then is the lowest.
        /// </summary>
        public static (float U, float V) Greedy(SlingshotPhysicsGame game, IReadOnlyList<(float U, float V)> history)
        {
            var tries = new List<(float U, float V)>();
            foreach (PhysicsItem item in game.Items)
            {
                foreach ((float fu, float fv) in new[] { (0f, 0f), (0f, 0.35f), (0f, -0.35f), (-0.3f, 0f), (0.3f, 0f) })
                {
                    if (Visible(game, item, fu, fv) is { } aim)
                    {
                        tries.Add(aim);
                    }
                }
            }

            if (tries.Count == 0)
            {
                return Simple(game, history);
            }

            (float U, float V) best = tries[0];
            int bestLeft = int.MaxValue, bestBroken = -1;
            float bestV = float.MaxValue;
            foreach ((float u, float v) in tries)
            {
                using SlingshotPhysicsGame copy = Replay(game.Stages, game.Stage, history);
                copy.AddAcorns(1);
                copy.FireAt(u, v);
                copy.RunShot();
                int left = copy.Items.Count, broken = copy.Broken;
                if (left < bestLeft || (left == bestLeft && (broken > bestBroken || (broken == bestBroken && v < bestV))))
                {
                    best = (u, v);
                    bestLeft = left;
                    bestBroken = broken;
                    bestV = v;
                }
            }

            return best;
        }

        /// <summary>
        /// The view-plane point on <paramref name="item"/> at the shares (<paramref name="fu"/>, <paramref name="fv"/>) of its
        /// outline on the page from its middle (−0.5 to 0.5), when a strike there meets the item first; null: something else
        /// stands in front of it there.
        /// </summary>
        public static (float U, float V)? Visible(SlingshotPhysicsGame game, PhysicsItem item, float fu, float fv)
        {
            (float left, float right, float bottom, float top) = Bounds(item);
            float u = ((left + right) / 2f) + (fu * (right - left));
            float v = ((bottom + top) / 2f) + (fv * (top - bottom));
            return game.ItemAt(u, v) is { } hit && hit.Item == item ? (u, v) : null;
        }

        /// <summary>The outline of an item's turned box on the view plane: its left and right (u), its bottom and top (v).</summary>
        public static (float Left, float Right, float Bottom, float Top) Bounds(PhysicsItem item)
        {
            float left = float.MaxValue, right = float.MinValue, bottom = float.MaxValue, top = float.MinValue;
            PhysicsRotation turn = item.Rotation;
            for (int corner = 0; corner < 8; corner++)
            {
                float lx = (corner & 1) == 0 ? -item.Width / 2f : item.Width / 2f;
                float ly = (corner & 2) == 0 ? -item.Height / 2f : item.Height / 2f;
                float lz = (corner & 4) == 0 ? -item.Depth / 2f : item.Depth / 2f;
                (float wx, float wy, float wz) = turn.Rotate(lx, ly, lz);
                (float u, float v, _) = PhysicsView.Project(item.X + wx, item.Y + wy, item.Z + wz);
                left = Math.Min(left, u);
                right = Math.Max(right, u);
                bottom = Math.Min(bottom, v);
                top = Math.Max(top, v);
            }

            return (left, right, bottom, top);
        }

        /// <summary>
        /// How much stands on <paramref name="item"/>: everything resting on it, and on that, each shared among what it rests
        /// on (a slab on two posts is half each post's), so the item whose fall takes the most with it scores highest. By count,
        /// or by mass (<paramref name="byMass"/>).
        /// </summary>
        private static float Held(SlingshotPhysicsGame game, PhysicsItem item, bool byMass = false)
        {
            var load = new Dictionary<PhysicsItem, float>();
            var order = new List<PhysicsItem>(game.Items);
            order.Sort((a, b) => b.Y.CompareTo(a.Y) != 0 ? b.Y.CompareTo(a.Y) : a.Id.CompareTo(b.Id));
            foreach (PhysicsItem upper in order)
            {
                // From the top down: its load (itself and its share of what is on it) goes to what it rests on.
                float carried = (byMass ? upper.Mass : 1f) + (load.TryGetValue(upper, out float l) ? l : 0f);
                var under = new List<PhysicsItem>();
                foreach (PhysicsItem lower in game.Items)
                {
                    if (lower != upper && RestsOn(upper, lower))
                    {
                        under.Add(lower);
                    }
                }

                foreach (PhysicsItem lower in under)
                {
                    load[lower] = (load.TryGetValue(lower, out float had) ? had : 0f) + (carried / under.Count);
                }
            }

            return load.TryGetValue(item, out float held) ? held : 0f;
        }

        /// <summary>Whether more weight stands on <paramref name="item"/> than it weighs itself (a post under a slab): a strike hardly moves it.</summary>
        private static bool Pinned(SlingshotPhysicsGame game, PhysicsItem item) => Held(game, item, byMass: true) > item.Mass;

        /// <summary>Whether <paramref name="upper"/>'s foot lies on <paramref name="lower"/>'s top, their outlines over each other.</summary>
        private static bool RestsOn(PhysicsItem upper, PhysicsItem lower)
        {
            (float uw, float uh, float ud) = Extents(upper);
            (float lw, float lh, float ld) = Extents(lower);
            float foot = upper.Y - (uh / 2f), top = lower.Y + (lh / 2f);
            return Math.Abs(foot - top) < 0.15f && Math.Abs(upper.X - lower.X) < (uw + lw) / 2f - 0.05f && Math.Abs(upper.Z - lower.Z) < (ud + ld) / 2f - 0.05f;
        }

        /// <summary>An item's turned box's extents along x, y and z.</summary>
        private static (float W, float H, float D) Extents(PhysicsItem item)
        {
            PhysicsRotation turn = item.Rotation;
            (float ax, float ay, float az) = turn.Rotate(item.Width, 0f, 0f);
            (float bx, float by, float bz) = turn.Rotate(0f, item.Height, 0f);
            (float cx, float cy, float cz) = turn.Rotate(0f, 0f, item.Depth);
            return (Math.Abs(ax) + Math.Abs(bx) + Math.Abs(cx), Math.Abs(ay) + Math.Abs(by) + Math.Abs(cy), Math.Abs(az) + Math.Abs(bz) + Math.Abs(cz));
        }

        /// <summary>A fresh game on <paramref name="stage"/> with <paramref name="shots"/> played (the same build gives the same table).</summary>
        public static SlingshotPhysicsGame Replay(IReadOnlyList<PhysicsStage> stages, int stage, IReadOnlyList<(float U, float V)> shots)
        {
            var game = new SlingshotPhysicsGame(stages, stage);
            game.AddAcorns(shots.Count);
            foreach ((float u, float v) in shots)
            {
                game.FireAt(u, v);
                game.RunShot();
            }

            return game;
        }

        /// <summary>
        /// Plays <paramref name="stage"/> from its start with a bot (<paramref name="pick"/> gets the game and the stage's shots
        /// so far) until the table is empty or <paramref name="maxShots"/> are spent.
        /// </summary>
        public static PhysicsStageRun Play(IReadOnlyList<PhysicsStage> stages, int stage, Func<SlingshotPhysicsGame, IReadOnlyList<(float U, float V)>, (float U, float V)> pick, int maxShots = 60)
        {
            using var game = new SlingshotPhysicsGame(stages, stage);
            var run = new PhysicsStageRun(stage);
            var shots = new List<(float U, float V)>();
            while (!game.StageCleared && run.Shots < maxShots)
            {
                (float u, float v) = pick(game, shots);
                game.AddAcorns(1);
                int before = game.Items.Count, steps = game.Steps;
                var was = new Dictionary<int, (float X, float Y, float Z, PhysicsRotation Turn)>();
                foreach (PhysicsItem item in game.Items)
                {
                    was[item.Id] = (item.X, item.Y, item.Z, item.Rotation);
                }

                game.FireAt(u, v);
                game.RunShot();
                int still = 0;
                foreach (PhysicsItem item in game.Items)
                {
                    (float wx, float wy, float wz, PhysicsRotation wt) = was[item.Id];
                    float dx = item.X - wx, dy = item.Y - wy, dz = item.Z - wz;
                    still += (dx * dx) + (dy * dy) + (dz * dz) < 0.33f * 0.33f && Turned(wt, item.Rotation) < 0.35f ? 1 : 0;
                }

                run.Moved.Add(was.Count - still);
                shots.Add((u, v));
                int fallen = 0, forward = 0;
                foreach (PhysicsHit hit in game.Hits)
                {
                    fallen += hit.Cause == PhysicsBreakCause.Fall ? 1 : 0;
                    forward += hit.Cause == PhysicsBreakCause.Fall && hit.Z < game.Nearest(hit.X).Z ? 1 : 0;
                }

                run.Broken.Add(before - game.Items.Count);
                run.Fallen.Add(fallen);
                run.Forward.Add(forward);
                run.Steps.Add(game.Steps - steps);
            }

            run.Cleared = game.StageCleared;
            return run;
        }

        /// <summary>
        /// Plays <paramref name="stage"/> as a player in a hurry does: a tap every second or so whatever still falls (the time to the next one
        /// from <paramref name="every"/>, never sooner than <paramref name="reload"/>), the acorn leaving <paramref name="windUp"/> after it as on the page: at the thing
        /// tapped where it is by then, or not at all when nothing is left there (<see cref="SlingshotPhysicsGame.Renew"/>).
        /// <paramref name="step"/> is told after every step (null: nobody).
        /// </summary>
        public static PhysicsQuickRun PlayQuick(IReadOnlyList<PhysicsStage> stages, int stage, Func<SlingshotPhysicsGame, (float U, float V)> pick, Func<float> every, float windUp = 0.32f, float reload = 0.9f, float reach = 0.3f, int maxShots = 60, Action<SlingshotPhysicsGame>? step = null)
        {
            using var game = new SlingshotPhysicsGame(stages, stage);
            var run = new PhysicsQuickRun();
            float tapAt = 0f;
            PhysicsAim? aim = null;
            int start = game.Acorns, given = 0;
            while (!game.StageCleared && (run.Shots < maxShots || game.Busy))
            {
                float now = run.Steps * SlingshotPhysicsGame.Step;
                if (aim is { } taken && now >= tapAt + windUp)
                {
                    game.AddAcorns(1);
                    given++;
                    if (game.Items.Count > 0 && game.Renew(taken, SlingshotPhysicsGame.FlightSeconds, reach) is { } still && game.FireAt(still))
                    {
                        run.Shots++;
                    }
                    else
                    {
                        run.Kept++;
                    }

                    aim = null;
                    tapAt += Math.Max(reload, every());
                }
                else if (aim == null && now >= tapAt && game.Items.Count > 0 && run.Shots < maxShots)
                {
                    (float u, float v) = pick(game);
                    aim = game.Aim(u, v);
                }

                game.Advance(SlingshotPhysicsGame.Step);
                run.Steps++;
                run.MostAcorns = Math.Max(run.MostAcorns, game.Acting.Count + (game.Flying ? 1 : 0));
                run.BestCombo = Math.Max(run.BestCombo, game.Combo.Count);
                if (game.Busy && game.Strike is { Struck: true } strike)
                {
                    run.LongestSettle = Math.Max(run.LongestSettle, game.Time - strike.StrikeAt);
                    if (Math.Abs(game.Time - strike.StrikeAt - 0.5f) < SlingshotPhysicsGame.Step / 2f)
                    {
                        run.Misses += game.StruckId < 0 ? 1 : 0;
                    }
                }

                step?.Invoke(game);
            }

            // What was in the air as the table was emptied came back.
            run.Forgiven = run.Shots - (start + given - game.Acorns);
            run.Shots -= run.Forgiven;
            run.Cleared = game.StageCleared;
            return run;
        }

        /// <summary>The angle (radians) between two rotations.</summary>
        public static float Turned(PhysicsRotation a, PhysicsRotation b)
        {
            float dot = Math.Abs((a.X * b.X) + (a.Y * b.Y) + (a.Z * b.Z) + (a.W * b.W));
            return 2f * (float)Math.Acos(Math.Min(1f, dot));
        }
    }
}
#endif
