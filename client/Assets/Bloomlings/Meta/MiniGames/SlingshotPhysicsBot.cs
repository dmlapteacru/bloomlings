// The physics slingshot's bots: like the game, they need Aether.Physics2D (BLOOMLINGS_PHYSICS2D); Unity compiles them to nothing.
#if BLOOMLINGS_PHYSICS2D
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

        /// <summary>Each shot's targets gone (broken, or fallen off), the items knocked off the table, and the steps the shot took.</summary>
        public List<int> Broken { get; } = new List<int>();

        public List<int> Fallen { get; } = new List<int>();

        public List<int> Steps { get; } = new List<int>();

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

    /// <summary>
    /// The physics slingshot's bots, for its balance (product/plans/minigames-and-hero-rewards-2026-12-13.md §4.4): a simple
    /// one that strikes the lowest target in its middle, a casual one that strikes any target a little off its middle (a new
    /// player), and a greedy one that tries every target's middle, sides and foot on a replay of the stage and takes the strike
    /// that clears the most (a good player). All deterministic for a seed.
    /// </summary>
    public static class SlingshotPhysicsBot
    {
        /// <summary>The casual bot's shake: its point off the target's middle by up to this share of the target's size.</summary>
        public const float Shake = 0.3f;

        /// <summary>The targets standing (the scaffolding is not one).</summary>
        public static List<PhysicsItem> Targets(SlingshotPhysicsGame game)
        {
            var targets = new List<PhysicsItem>();
            foreach (PhysicsItem item in game.Items)
            {
                if (item.Spec.Target)
                {
                    targets.Add(item);
                }
            }

            return targets;
        }

        /// <summary>The simple bot: the lowest target's middle (what stands on it then falls), the one nearer the middle first.</summary>
        public static (float X, float Y) Simple(SlingshotPhysicsGame game)
        {
            PhysicsItem? pick = null;
            foreach (PhysicsItem item in Targets(game))
            {
                if (pick == null || item.Y < pick.Y - 0.05f || (Math.Abs(item.Y - pick.Y) <= 0.05f && Math.Abs(item.X - SlingshotPhysicsGame.PouchX) < Math.Abs(pick.X - SlingshotPhysicsGame.PouchX)))
                {
                    pick = item;
                }
            }

            pick ??= game.Items[0];
            return (pick.X, pick.Y);
        }

        /// <summary>The casual bot: any target, struck a little off its middle.</summary>
        public static (float X, float Y) Casual(SlingshotPhysicsGame game, Random random)
        {
            List<PhysicsItem> targets = Targets(game);
            PhysicsItem pick = targets.Count > 0 ? targets[random.Next(targets.Count)] : game.Items[random.Next(game.Items.Count)];
            float dx = (float)((random.NextDouble() * 2.0) - 1.0) * Shake * pick.Width;
            float dy = (float)((random.NextDouble() * 2.0) - 1.0) * Shake * pick.Height;
            float c = (float)Math.Cos(pick.Angle), s = (float)Math.Sin(pick.Angle);
            return (pick.X + (dx * c) - (dy * s), pick.Y + (dx * s) + (dy * c));
        }

        /// <summary>
        /// The greedy bot: every target's middle, its sides and its foot tried on a replay of the stage's shots so far; the strike
        /// that leaves the fewest targets, then breaks the most, then is the lowest.
        /// </summary>
        public static (float X, float Y) Greedy(SlingshotPhysicsGame game, IReadOnlyList<(float X, float Y)> history)
        {
            var tries = new List<(float X, float Y)>();
            foreach (PhysicsItem item in Targets(game))
            {
                float c = (float)Math.Cos(item.Angle), s = (float)Math.Sin(item.Angle);
                foreach ((float lx, float ly) in new[] { (0f, 0f), (-0.35f, 0f), (0.35f, 0f), (0f, -0.35f) })
                {
                    float dx = lx * item.Width, dy = ly * item.Height;
                    tries.Add((item.X + (dx * c) - (dy * s), item.Y + (dx * s) + (dy * c)));
                }
            }

            if (tries.Count == 0)
            {
                return Simple(game);
            }

            (float X, float Y) best = tries[0];
            int bestLeft = int.MaxValue, bestBroken = -1;
            float bestY = float.MaxValue;
            foreach ((float x, float y) in tries)
            {
                SlingshotPhysicsGame copy = Replay(game.Stages, game.Stage, history);
                copy.AddAcorns(1);
                copy.FireAt(x, y);
                copy.RunShot();
                int left = copy.TargetsLeft, broken = copy.Broken;
                if (left < bestLeft || (left == bestLeft && (broken > bestBroken || (broken == bestBroken && y < bestY))))
                {
                    best = (x, y);
                    bestLeft = left;
                    bestBroken = broken;
                    bestY = y;
                }
            }

            return best;
        }

        /// <summary>A fresh game on <paramref name="stage"/> with <paramref name="shots"/> played (the same build gives the same table).</summary>
        public static SlingshotPhysicsGame Replay(IReadOnlyList<PhysicsStage> stages, int stage, IReadOnlyList<(float X, float Y)> shots)
        {
            var game = new SlingshotPhysicsGame(stages, stage);
            game.AddAcorns(shots.Count);
            foreach ((float x, float y) in shots)
            {
                game.FireAt(x, y);
                game.RunShot();
            }

            return game;
        }

        /// <summary>
        /// Plays <paramref name="stage"/> from its start with a bot (<paramref name="pick"/> gets the game and the stage's shots
        /// so far) until no target is left or <paramref name="maxShots"/> are spent.
        /// </summary>
        public static PhysicsStageRun Play(IReadOnlyList<PhysicsStage> stages, int stage, Func<SlingshotPhysicsGame, IReadOnlyList<(float X, float Y)>, (float X, float Y)> pick, int maxShots = 60)
        {
            var game = new SlingshotPhysicsGame(stages, stage);
            var run = new PhysicsStageRun(stage);
            var shots = new List<(float X, float Y)>();
            while (!game.StageCleared && run.Shots < maxShots)
            {
                (float x, float y) = pick(game, shots);
                game.AddAcorns(1);
                int before = game.TargetsLeft, steps = game.Steps;
                var was = new Dictionary<int, (float X, float Y, float Angle)>();
                foreach (PhysicsItem item in game.Items)
                {
                    was[item.Id] = (item.X, item.Y, item.Angle);
                }

                game.FireAt(x, y);
                game.RunShot();
                int still = 0;
                foreach (PhysicsItem item in game.Items)
                {
                    (float wx, float wy, float wa) = was[item.Id];
                    float dx = item.X - wx, dy = item.Y - wy;
                    still += (dx * dx) + (dy * dy) < 0.33f * 0.33f && Math.Abs(item.Angle - wa) < 0.35f ? 1 : 0;
                }

                run.Moved.Add(was.Count - still);
                shots.Add((x, y));
                int fallen = 0;
                foreach (PhysicsHit hit in game.Hits)
                {
                    fallen += hit.Cause == PhysicsBreakCause.Fall ? 1 : 0;
                }

                run.Broken.Add(before - game.TargetsLeft);
                run.Fallen.Add(fallen);
                run.Steps.Add(game.Steps - steps);
            }

            run.Cleared = game.StageCleared;
            return run;
        }
    }
}
#endif
