using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// One checkpoint of Slingshot+'s progress bar: the table (0-based) whose clearing reaches it, and its reward as the
    /// screens show it (<see cref="SlingshotStage"/>: a booster's charge, or the chest at the bar's end).
    /// </summary>
    public readonly struct SlingshotCheckpoint
    {
        public SlingshotCheckpoint(int stage, SlingshotStage reward)
        {
            Stage = stage;
            Reward = reward;
        }

        public int Stage { get; }

        public SlingshotStage Reward { get; }

        /// <summary>Whether it is the final prize, the chest.</summary>
        public bool Chest => Reward.Reward == SlingshotRewardKind.Chest;

        /// <summary>The booster's id of a booster checkpoint (null for the chest).</summary>
        public string? Booster => Chest ? null : Reward.Booster;
    }

    /// <summary>
    /// Slingshot+'s progress bar at the top of its page (the owner's word of 2026-12-14: "3 boosters as checkpoints and the
    /// final prize, a chest; if there are more checkpoints they scroll when you reach them; the chest is always at the end in
    /// its place, it does not scroll"), engine-free: one checkpoint a table, a booster for every table but the last and the
    /// chest for the last; at most <see cref="Window"/> boosters show at a time between the bar's start and the chest, the
    /// next one first; when a table is cleared and more wait beyond the window, the boosters and the fill scroll along by one
    /// as the next table comes on (<see cref="Offset"/>), the reached one sliding out past the bar's start and the new one
    /// coming in from under the chest. Places along the bar run from 0 (its start) to 1 (the chest). Rewards are shown, not
    /// credited (a prototype).
    /// </summary>
    public sealed class SlingshotPhysicsCheckpoints
    {
        /// <summary>The boosters shown at a time between the bar's start and the chest.</summary>
        public const int Window = 3;

        /// <summary>The scroll after the next table comes on: its wait, then how long it takes (eased in and out).</summary>
        public const float ScrollDelay = 0.35f, ScrollSeconds = 0.7f;

        /// <summary>The pop of a checkpoint as it is reached: how long, and how much it grows at its top.</summary>
        public const float PopSeconds = 0.45f, PopGrowth = 0.28f;

        /// <summary>The chest's coins when the last table's reward does not say (it says 300 today: "300 + boosters").</summary>
        public const int ChestCoins = 300;

        /// <summary>
        /// The boosters in turn for a table whose own reward is not a booster: table i takes the i-th, round again; ordered so
        /// the tables that do give a booster (Shuffle on the second, Extra Slot on the fourth) keep theirs in the same turn,
        /// and the four show one after another.
        /// </summary>
        public static readonly string[] Turn = { "return", "shuffle", "bloom_burst", "extra_slot" };

        private readonly SlingshotCheckpoint[] _all;

        /// <summary>The checkpoints of the tables whose rewards are <paramref name="rewards"/>, in order (at least one).</summary>
        public SlingshotPhysicsCheckpoints(IReadOnlyList<SlingshotStage> rewards)
        {
            if (rewards == null || rewards.Count == 0)
            {
                throw new ArgumentException("A bar needs at least one table.", nameof(rewards));
            }

            _all = new SlingshotCheckpoint[rewards.Count];
            int last = rewards.Count - 1;
            for (int i = 0; i < rewards.Count; i++)
            {
                SlingshotStage stage = rewards[i];
                SlingshotStage reward;
                if (i == last)
                {
                    int coins = stage.Reward == SlingshotRewardKind.Chest ? stage.Amount : ChestCoins;
                    reward = Reward(SlingshotRewardKind.Chest, coins, null);
                }
                else if (stage.Reward == SlingshotRewardKind.Booster && stage.Booster != null)
                {
                    reward = Reward(SlingshotRewardKind.Booster, Math.Max(1, stage.Amount), stage.Booster);
                }
                else
                {
                    reward = Reward(SlingshotRewardKind.Booster, 1, Turn[i % Turn.Length]);
                }

                _all[i] = new SlingshotCheckpoint(i, reward);
            }
        }

        /// <summary>The checkpoints of a game's tables (their rewards, <see cref="PhysicsStage.Reward"/>).</summary>
        public static SlingshotPhysicsCheckpoints Of(IReadOnlyList<PhysicsStage> stages)
        {
            var rewards = new SlingshotStage[stages.Count];
            for (int i = 0; i < rewards.Length; i++)
            {
                rewards[i] = stages[i].Reward;
            }

            return new SlingshotPhysicsCheckpoints(rewards);
        }

        public IReadOnlyList<SlingshotCheckpoint> All => _all;

        /// <summary>The checkpoints, one a table.</summary>
        public int Count => _all.Length;

        /// <summary>The boosters: every checkpoint but the chest.</summary>
        public int Boosters => _all.Length - 1;

        /// <summary>The boosters shown at a time: <see cref="Window"/>, or all of them when there are fewer.</summary>
        public int Shown => Math.Min(Window, Boosters);

        /// <summary>The final prize at the bar's end.</summary>
        public SlingshotCheckpoint Chest => _all[_all.Length - 1];

        /// <summary>The checkpoint table <paramref name="stage"/> reaches when cleared: the next one while it is on.</summary>
        public SlingshotCheckpoint Next(int stage) => _all[Math.Max(0, Math.Min(_all.Length - 1, stage))];

        /// <summary>Whether checkpoint <paramref name="checkpoint"/> is reached while table <paramref name="stage"/> is on (<paramref name="cleared"/>: emptied).</summary>
        public static bool Reached(int checkpoint, int stage, bool cleared) => checkpoint < stage || (checkpoint == stage && cleared);

        /// <summary>
        /// The window while table <paramref name="stage"/> is on (the tables cleared before it): the first booster shown, so
        /// the table's own checkpoint shows first and the next ones after it; held at the last window, whose last booster sits
        /// next to the chest.
        /// </summary>
        public int First(int stage) => Math.Max(0, Math.Min(stage, Boosters - Shown));

        /// <summary>
        /// The window's place now, <paramref name="since"/> seconds after table <paramref name="stage"/> came on: the previous
        /// table's window until <see cref="ScrollDelay"/>, then sliding to this one's over <see cref="ScrollSeconds"/>, eased in
        /// and out (in boosters, fractional while it moves).
        /// </summary>
        public float Offset(int stage, float since)
        {
            int to = First(stage);
            int from = stage > 0 ? First(stage - 1) : to;
            if (from == to)
            {
                return to;
            }

            float t = Math.Max(0f, Math.Min(1f, (since - ScrollDelay) / ScrollSeconds));
            float eased = t * t * (3f - (2f * t));
            return from + ((to - from) * eased);
        }

        /// <summary>
        /// The place of a checkpoint along the bar with the window at <paramref name="offset"/>: the chest always at 1; the
        /// boosters at even steps from the bar's start, the window's first at 1 / (<see cref="Shown"/> + 1) (below 0 or over 1
        /// for those scrolled out or still to come).
        /// </summary>
        public float At(int checkpoint, float offset) =>
            checkpoint >= Boosters ? 1f : (checkpoint - offset + 1f) / (Shown + 1f);

        /// <summary>
        /// How much of a checkpoint shows at <paramref name="offset"/> (0–1): the chest always; a booster in full at its window's
        /// places, fading out as it slides past the bar's start and in as it comes from under the chest, none beyond.
        /// </summary>
        public float Opacity(int checkpoint, float offset)
        {
            if (checkpoint >= Boosters)
            {
                return 1f;
            }

            float steps = Shown + 1f;
            float at = At(checkpoint, offset) * steps;
            return Math.Max(0f, Math.Min(1f, Math.Min(at, steps - at)));
        }

        /// <summary>
        /// The fill's end along the bar (0–1) with the window at <paramref name="offset"/> and <paramref name="progress"/> tables
        /// done (the tables cleared plus the share of the one on that is gone): on a reached checkpoint's place once its table is
        /// cleared, moving along with the window as it scrolls.
        /// </summary>
        public float Fill(float progress, float offset) => Math.Max(0f, Math.Min(1f, (progress - offset) / (Shown + 1f)));

        /// <summary>A reached checkpoint's pop, <paramref name="since"/> seconds after it was reached: its scale, up and back to 1.</summary>
        public static float Pop(float since)
        {
            if (since < 0f || since >= PopSeconds)
            {
                return 1f;
            }

            return 1f + (PopGrowth * (float)Math.Sin(Math.PI * since / PopSeconds));
        }

        private static SlingshotStage Reward(SlingshotRewardKind kind, int amount, string? booster) =>
            new SlingshotStage(Array.Empty<string>(), Array.Empty<string>(), kind, amount, booster);
    }
}
