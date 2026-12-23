using System;
using System.Collections.Generic;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>
    /// One drop let fall: where it started (a lane, 0 the left), its way down (its place, in lanes, as it hangs and after each
    /// leaf row and the pots' rims), the pot it fell into and the points it brought.
    /// </summary>
    public sealed class DropletRun
    {
        public DropletRun(int index, int start, float[] path, int pot, int points)
        {
            Index = index;
            Start = start;
            Path = path;
            Pot = pot;
            Points = points;
        }

        /// <summary>The run's number in the game (0 the first).</summary>
        public int Index { get; }

        public int Start { get; }

        /// <summary>
        /// Its place in lanes (a lane's middle a whole number): [0] as it hangs, [1 + r] after leaf row r, the last in its pot.
        /// </summary>
        public IReadOnlyList<float> Path { get; }

        public int Pot { get; }

        public int Points { get; }
    }

    /// <summary>
    /// Droplet Drop's board (the owner's mockup of 2026-12-16; plan §1.6): six lanes, a drop hanging over each from the branch;
    /// seven rows of leaves, six in a row on the lanes' middles and five between them in turn; six pots on the plank under
    /// the lanes with their points (the mockup's 5, 10, 20, 50, 20, 10); the milestones of points with their rewards, the chest
    /// at the last.
    /// </summary>
    public static class DropletBoard
    {
        public const int Lanes = 6, LeafRows = 7;

        public static readonly IReadOnlyList<int> PotPoints = new[] { 5, 10, 20, 50, 20, 10 };

        /// <summary>The points each milestone needs (plan §1.6: about forty drops for them all).</summary>
        public static readonly IReadOnlyList<int> Milestones = new[] { 100, 200, 350, 550, 800, 1000 };

        /// <summary>The milestones' rewards, in order (the progress bar's checkpoints; as the other mini-games').</summary>
        public static readonly IReadOnlyList<SlingshotStage> Rewards = new[]
        {
            Reward(SlingshotRewardKind.Coins, 50),
            Reward(SlingshotRewardKind.Booster, 1, "shuffle"),
            Reward(SlingshotRewardKind.Coins, 100),
            Reward(SlingshotRewardKind.Booster, 1, "extra_slot"),
            Reward(SlingshotRewardKind.CoinRush, 60),
            Reward(SlingshotRewardKind.Chest, 300).And(Reward(SlingshotRewardKind.Booster, 1, "shuffle"), Reward(SlingshotRewardKind.Booster, 1, "extra_slot")),
        };

        /// <summary>Whether leaf row <paramref name="row"/> has a leaf at lane place <paramref name="x"/> (six on the lanes' middles in the even rows, five between them in the odd ones).</summary>
        public static bool HasLeaf(int row, float x)
        {
            if (row < 0 || row >= LeafRows)
            {
                return false;
            }

            float whole = (float)Math.Round(x);
            bool middle = Math.Abs(x - whole) < 1e-3f;
            return row % 2 == 0 ? middle && whole >= 0 && whole <= Lanes - 1 : !middle && x > 0f && x < Lanes - 1;
        }

        /// <summary>
        /// A drop's way down from lane <paramref name="start"/> by the bits of <paramref name="bits"/> (bit k: right at bounce k):
        /// each leaf sends it half a lane left or right (the outer leaves of the even rows only inward), and the pots' rims a last
        /// half lane into a pot.
        /// </summary>
        public static float[] Fall(int start, uint bits)
        {
            var path = new float[LeafRows + 2];
            float x = start;
            path[0] = x;
            for (int k = 0; k <= LeafRows; k++)
            {
                bool right = ((bits >> k) & 1u) != 0;
                x += right ? 0.5f : -0.5f;
                if (x < 0f)
                {
                    x = 0.5f;
                }
                else if (x > Lanes - 1)
                {
                    x = Lanes - 1.5f;
                }

                path[k + 1] = x;
            }

            return path;
        }

        private static SlingshotStage Reward(SlingshotRewardKind kind, int amount, string? booster = null) =>
            new SlingshotStage(Array.Empty<string>(), Array.Empty<string>(), kind, amount, booster);
    }

    /// <summary>
    /// Droplet Drop, the fourth weekly mini-game (the owner's mockup and pictures of 2026-12-16: "the last mini-game"; plan §1.6,
    /// "Drop's drip: choose where to drip, the drop bounces down the leaves into a pot of points; points add up to milestones;
    /// paths worked out beforehand with an honest random number"), engine-free and deterministic: a tap on a lane lets one drop
    /// fall for one drop of the game's (<see cref="Drip"/>), its way down by the game's seeded random numbers
    /// (<see cref="DropletBoard.Fall"/>), its pot's points added at once; the milestones reached follow the points. Drops are
    /// counted; none left, nothing falls (the prototype's test adds more). Rewards are shown, not credited.
    /// </summary>
    public sealed class DropletDropGame
    {
        /// <summary>The drops the game starts with (drops are to come from won levels, never sold), and how many the prototype's test adds.</summary>
        public const int StartDrops = 2, TestDrops = 10;

        /// <summary>The game's seed (the prototype's; a live week would take its own).</summary>
        public const uint DefaultSeed = 0x2026_1216u;

        private readonly List<DropletRun> _runs = new List<DropletRun>();
        private uint _state;

        public DropletDropGame(uint seed = DefaultSeed)
        {
            _state = seed == 0 ? 0x9E3779B9u : seed;
            Drops = StartDrops;
        }

        public int Drops { get; private set; }

        public int Points { get; private set; }

        /// <summary>The milestones reached (0 to <see cref="StageCount"/>).</summary>
        public int Stage
        {
            get
            {
                int n = 0;
                while (n < DropletBoard.Milestones.Count && Points >= DropletBoard.Milestones[n])
                {
                    n++;
                }

                return n;
            }
        }

        public int StageCount => DropletBoard.Milestones.Count;

        /// <summary>Whether every milestone is reached (nothing more falls).</summary>
        public bool Finished => Stage >= StageCount;

        /// <summary>The drops let fall, in order.</summary>
        public IReadOnlyList<DropletRun> Runs => _runs;

        /// <summary>
        /// Lets a drop fall from lane <paramref name="start"/> for one drop: its way down by the next random number, its pot's
        /// points added. Nothing when the lane is off the board, no drop is left or every milestone is reached.
        /// </summary>
        public DropletRun? Drip(int start)
        {
            if (start < 0 || start >= DropletBoard.Lanes || Drops <= 0 || Finished)
            {
                return null;
            }

            _state = Next(_state);
            float[] path = DropletBoard.Fall(start, _state >> 8);
            int pot = (int)Math.Round(path[path.Length - 1]);
            int points = DropletBoard.PotPoints[pot];
            var run = new DropletRun(_runs.Count, start, path, pot, points);
            _runs.Add(run);
            Drops--;
            Points += points;
            return run;
        }

        public void AddDrops(int count)
        {
            Drops = Math.Max(0, Drops + Math.Max(0, count));
        }

        private static uint Next(uint s)
        {
            s ^= s << 13;
            s ^= s >> 17;
            s ^= s << 5;
            return s;
        }
    }
}
