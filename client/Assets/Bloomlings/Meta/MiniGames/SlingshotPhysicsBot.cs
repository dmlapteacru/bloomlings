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

        /// <summary>Each shot's items gone (broken, or fallen off), the ones knocked off the table, and the steps the shot took.</summary>
        public List<int> Broken { get; } = new List<int>();

        public List<int> Fallen { get; } = new List<int>();

        public List<int> Steps { get; } = new List<int>();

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
    /// one that shoots the lowest item it can reach (the old bot), a casual one that shoots any item it can reach with a slightly
    /// shaky aim (a new player), and a greedy one that tries every target on a replay of the stage and takes the shot that
    /// clears the most (a good player). All deterministic for a seed.
    /// </summary>
    public static class SlingshotPhysicsBot
    {
        public const float X = SlingshotPhysicsGame.PouchX, Y = SlingshotPhysicsGame.PouchY;

        /// <summary>The casual bot's shake: its speed off by up to this share, its direction by up to this many radians.</summary>
        public const float SpeedShake = 0.05f, AngleShake = 0.05f;

        /// <summary>The targets an arc reaches before any other item.</summary>
        public static List<PhysicsItem> Reachable(SlingshotPhysicsGame game)
        {
            var reachable = new List<PhysicsItem>();
            foreach (PhysicsItem item in game.Items)
            {
                if (game.Reachable(item, X, Y))
                {
                    reachable.Add(item);
                }
            }

            return reachable;
        }

        /// <summary>The simple bot: at the lowest item it can reach first (falls then do the most), else the first item.</summary>
        public static (float Vx, float Vy) Simple(SlingshotPhysicsGame game)
        {
            PhysicsItem? pick = null;
            foreach (PhysicsItem item in Reachable(game))
            {
                if (pick == null || item.Y < pick.Y - 1e-3f)
                {
                    pick = item;
                }
            }

            return game.AimAtItem(pick ?? game.Items[0], X, Y);
        }

        /// <summary>The casual bot: at any item it can reach, its aim shaken a little.</summary>
        public static (float Vx, float Vy) Casual(SlingshotPhysicsGame game, Random random)
        {
            List<PhysicsItem> reachable = Reachable(game);
            PhysicsItem pick = reachable.Count > 0 ? reachable[random.Next(reachable.Count)] : game.Items[random.Next(game.Items.Count)];
            (float vx, float vy) = game.AimAtItem(pick, X, Y);
            return Shake(vx, vy, random);
        }

        /// <summary>An aim shaken as a finger shakes it: its speed and direction a little off.</summary>
        public static (float Vx, float Vy) Shake(float vx, float vy, Random random)
        {
            double speed = Math.Sqrt((vx * vx) + (vy * vy)) * (1.0 + ((random.NextDouble() * 2.0) - 1.0) * SpeedShake);
            double angle = Math.Atan2(vy, vx) + (((random.NextDouble() * 2.0) - 1.0) * AngleShake);
            return ((float)(Math.Cos(angle) * speed), (float)(Math.Sin(angle) * speed));
        }

        /// <summary>
        /// The greedy bot: every target it can reach (and each a little high and a little low) tried on a replay of the stage's
        /// shots so far; the shot that leaves the fewest items, then the most broken, then the lowest target.
        /// </summary>
        public static (float Vx, float Vy) Greedy(SlingshotPhysicsGame game, IReadOnlyList<(float Vx, float Vy)> history)
        {
            var tries = new List<(float Vx, float Vy, float Y)>();
            foreach (PhysicsItem item in Reachable(game))
            {
                // Its best straight shot and its best lob, and the first shot at a side or its top.
                int taken = 0;
                foreach ((float vx, float vy) in game.AimsAt(item, X, Y))
                {
                    tries.Add((vx, vy, item.Y));
                    if (++taken == 3)
                    {
                        break;
                    }
                }
            }

            if (tries.Count == 0)
            {
                return Simple(game);
            }

            (float Vx, float Vy) best = (tries[0].Vx, tries[0].Vy);
            int bestLeft = int.MaxValue, bestBroken = -1;
            float bestY = float.MaxValue;
            foreach ((float vx, float vy, float y) in tries)
            {
                SlingshotPhysicsGame copy = Replay(game.Stages, game.Stage, history);
                copy.AddAcorns(1);
                copy.Fire(X, Y, vx, vy);
                copy.RunShot();
                int left = copy.Items.Count, broken = copy.Broken;
                if (left < bestLeft || (left == bestLeft && (broken > bestBroken || (broken == bestBroken && y < bestY))))
                {
                    best = (vx, vy);
                    bestLeft = left;
                    bestBroken = broken;
                    bestY = y;
                }
            }

            return best;
        }

        /// <summary>A fresh game on <paramref name="stage"/> with <paramref name="shots"/> played (the same build gives the same table).</summary>
        public static SlingshotPhysicsGame Replay(IReadOnlyList<PhysicsStage> stages, int stage, IReadOnlyList<(float Vx, float Vy)> shots)
        {
            var game = new SlingshotPhysicsGame(stages, stage);
            game.AddAcorns(shots.Count);
            foreach ((float vx, float vy) in shots)
            {
                game.Fire(X, Y, vx, vy);
                game.RunShot();
            }

            return game;
        }

        /// <summary>
        /// Plays <paramref name="stage"/> from its start with a bot (<paramref name="pick"/> gets the game and the stage's shots
        /// so far) until the table is clear or <paramref name="maxShots"/> are spent.
        /// </summary>
        public static PhysicsStageRun Play(IReadOnlyList<PhysicsStage> stages, int stage, Func<SlingshotPhysicsGame, IReadOnlyList<(float Vx, float Vy)>, (float Vx, float Vy)> pick, int maxShots = 60)
        {
            var game = new SlingshotPhysicsGame(stages, stage);
            var run = new PhysicsStageRun(stage);
            var shots = new List<(float Vx, float Vy)>();
            while (!game.StageCleared && run.Shots < maxShots)
            {
                (float vx, float vy) = pick(game, shots);
                game.AddAcorns(1);
                int before = game.Items.Count, steps = game.Steps;
                game.Fire(X, Y, vx, vy);
                game.RunShot();
                shots.Add((vx, vy));
                int fallen = 0;
                foreach (PhysicsHit hit in game.Hits)
                {
                    fallen += hit.Cause == PhysicsBreakCause.Fall ? 1 : 0;
                }

                run.Broken.Add(before - game.Items.Count);
                run.Fallen.Add(fallen);
                run.Steps.Add(game.Steps - steps);
            }

            run.Cleared = game.StageCleared;
            return run;
        }
    }
}
#endif
