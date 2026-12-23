using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// One checkpoint of Slingshot+'s progress bar: the table (0-based) whose clearing reaches it, and its reward as the
    /// screens show it (<see cref="SlingshotStage"/>: the table's own, coins, a Coin Rush or a booster's charge, with more rewards
    /// beside it or without, or a chest), and whether it is the final prize at the bar's end.
    /// </summary>
    public readonly struct SlingshotCheckpoint
    {
        public SlingshotCheckpoint(int stage, SlingshotStage reward, bool final = false)
        {
            Stage = stage;
            Reward = reward;
            Final = final;
        }

        public int Stage { get; }

        public SlingshotStage Reward { get; }

        /// <summary>Whether it is the final prize, the chest at the bar's end.</summary>
        public bool Final { get; }

        /// <summary>Whether it is a chest: the final prize, and any stage's whose reward is one.</summary>
        public bool Chest => Reward.Reward == SlingshotRewardKind.Chest;

        /// <summary>The booster's id of a booster checkpoint (null for coins, a Coin Rush or the chest).</summary>
        public string? Booster => Reward.Reward == SlingshotRewardKind.Booster ? Reward.Booster : null;
    }

    /// <summary>
    /// Slingshot+'s progress bar at the top of its page (the owner's word of 2026-12-14: "3 boosters as checkpoints and the
    /// final prize, a chest; if there are more checkpoints they scroll when you reach them; the chest is always at the end in
    /// its place, it does not scroll"; then "bring the coins back"), engine-free: one checkpoint a table with that table's own
    /// reward (coins, a Coin Rush or a booster) and the chest for the last, on the game's checkpoint track
    /// (<see cref="CheckpointTrack"/>, the owner's word of 2026-12-15 after the reference game's "Cannon Fest"): at most
    /// <see cref="Window"/> checkpoints show at a time between the bar's start and the chest, the last reached one keeping the
    /// first place with its check and the table's own next to it; when the next table comes on and more wait beyond the
    /// window, the checkpoints and the fill scroll left by one (<see cref="Offset"/>), the reached one sliding to the first
    /// place, the one before it out past the bar's start and a new one coming in from under the chest. Places along the bar
    /// run from 0 (its start) to 1 (the chest). Rewards are shown, not credited (a prototype).
    /// </summary>
    public sealed class SlingshotPhysicsCheckpoints
    {
        /// <summary>The checkpoints shown at a time between the bar's start and the chest: the game's two (<see cref="CheckpointTrack.DefaultWindow"/>).</summary>
        public const int Window = CheckpointTrack.DefaultWindow;

        /// <summary>The scroll after the next table comes on: its wait, then how long it takes (eased in and out).</summary>
        public const float ScrollDelay = 0.35f, ScrollSeconds = CheckpointTrack.ScrollSeconds;

        /// <summary>The pop of a checkpoint as it is reached: how long, and how much it grows at its top.</summary>
        public const float PopSeconds = CheckpointTrack.PopSeconds, PopGrowth = CheckpointTrack.PopGrowth;

        private readonly SlingshotCheckpoint[] _all;
        private readonly CheckpointTrack _track;

        /// <summary>
        /// The checkpoints of the tables whose rewards are <paramref name="rewards"/>, in order (at least one, any number of them): each as it is
        /// (<see cref="SlingshotStage.All"/>), the last one's always a chest, holding whatever that stage gives (<see cref="SlingshotStage.Contents"/>).
        /// </summary>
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
                SlingshotStage reward = rewards[i];
                if (i == last && reward.Reward != SlingshotRewardKind.Chest)
                {
                    reward = SlingshotStage.Of(SlingshotRewardKind.Chest, 0).And(reward);
                }

                _all[i] = new SlingshotCheckpoint(i, reward, i == last);
                foreach (SlingshotStage given in reward.Contents)
                {
                    Timed |= given.Reward == SlingshotRewardKind.CoinRush;
                }
            }

            _track = new CheckpointTrack(_all.Length, Window, keepReached: true);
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

        /// <summary>Whether a stage gives a Coin Rush, alone, beside others or in a chest: it is drawn with the stopwatch.</summary>
        public bool Timed { get; }

        /// <summary>The bar's checkpoint track: the window, its scroll and the places.</summary>
        public CheckpointTrack Track => _track;

        /// <summary>The checkpoints, one a table.</summary>
        public int Count => _all.Length;

        /// <summary>The steps: every checkpoint but the chest.</summary>
        public int Steps => _all.Length - 1;

        /// <summary>The steps shown at a time: <see cref="Window"/>, or all of them when there are fewer.</summary>
        public int Shown => _track.Shown;

        /// <summary>The final prize at the bar's end.</summary>
        public SlingshotCheckpoint Chest => _all[_all.Length - 1];

        /// <summary>The checkpoint table <paramref name="stage"/> reaches when cleared: the next one while it is on.</summary>
        public SlingshotCheckpoint Next(int stage) => _all[Math.Max(0, Math.Min(_all.Length - 1, stage))];

        /// <summary>Whether checkpoint <paramref name="checkpoint"/> is reached while table <paramref name="stage"/> is on (<paramref name="cleared"/>: emptied).</summary>
        public static bool Reached(int checkpoint, int stage, bool cleared) => checkpoint < stage || (checkpoint == stage && cleared);

        /// <summary>
        /// The window while table <paramref name="stage"/> is on (the tables cleared before it): the last cleared table's
        /// checkpoint first, then the table's own and the next ones; held at the last window, whose last checkpoint sits next to
        /// the chest (<see cref="CheckpointTrack.First"/>).
        /// </summary>
        public int First(int stage) => _track.First(stage);

        /// <summary>
        /// The window's place now, <paramref name="since"/> seconds after table <paramref name="stage"/> came on: the previous
        /// table's window until <see cref="ScrollDelay"/>, then sliding to this one's over <see cref="ScrollSeconds"/>, eased in
        /// and out (in checkpoints, fractional while it moves).
        /// </summary>
        public float Offset(int stage, float since) => _track.Offset(stage, since, ScrollDelay);

        /// <summary>The place of a checkpoint along the bar with the window at <paramref name="offset"/> (<see cref="CheckpointTrack.At"/>).</summary>
        public float At(int checkpoint, float offset) => _track.At(checkpoint, offset);

        /// <summary>How much of a checkpoint shows at <paramref name="offset"/> (<see cref="CheckpointTrack.Opacity"/>).</summary>
        public float Opacity(int checkpoint, float offset) => _track.Opacity(checkpoint, offset);

        /// <summary>
        /// The fill's end along the bar (0–1) with the window at <paramref name="offset"/> and <paramref name="progress"/> tables
        /// done (the tables cleared plus the share of the one on that is gone; <see cref="CheckpointTrack.Fill"/>).
        /// </summary>
        public float Fill(float progress, float offset) => _track.Fill(progress, offset);

        /// <summary>A reached checkpoint's pop, <paramref name="since"/> seconds after it was reached: its scale, up and back to 1.</summary>
        public static float Pop(float since) => CheckpointTrack.Pop(since);
    }
}
