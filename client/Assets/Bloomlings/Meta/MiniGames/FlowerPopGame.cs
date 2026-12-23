using System;
using System.Collections.Generic;
using System.Globalization;
using Bloomlings.Client.Services.Save;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>A pad of the pond: a flower of a type with its reach, or empty (the pad stays when its flower popped).</summary>
    public readonly struct FlowerCell : IEquatable<FlowerCell>
    {
        public FlowerCell(int type, int reach)
        {
            Type = type;
            Reach = reach;
        }

        /// <summary>The empty pad.</summary>
        public static FlowerCell Empty => new FlowerCell(-1, 0);

        /// <summary>The flower's type (its index in <see cref="FlowerPopData.Letters"/>), or −1 for an empty pad.</summary>
        public int Type { get; }

        /// <summary>How many cells its rays reach in each of its directions (the number on its core, 1–3).</summary>
        public int Reach { get; }

        public bool IsFlower => Type >= 0;

        /// <summary>Its code in the owner's config ("P2"), or "." for an empty pad.</summary>
        public string Code => IsFlower ? FlowerPopData.Letters[Type].ToString() + Reach.ToString(CultureInfo.InvariantCulture) : ".";

        /// <summary>A cell from his code (a type's letter and a number 1–9, or "."); null for anything else.</summary>
        public static FlowerCell? Parse(string code)
        {
            if (code == ".")
            {
                return Empty;
            }

            if (code == null || code.Length != 2 || code[1] < '1' || code[1] > '9')
            {
                return null;
            }

            int type = Array.IndexOf(FlowerPopData.Letters, code[0]);
            return type < 0 ? null : new FlowerCell(type, code[1] - '0');
        }

        public bool Equals(FlowerCell other) => Type == other.Type && Reach == other.Reach;

        public override bool Equals(object? obj) => obj is FlowerCell other && Equals(other);

        public override int GetHashCode() => (Type * 16) + Reach;
    }

    /// <summary>A flower hit by the water or by a ray: its cell and when (milliseconds from the tap that confirmed the watering).</summary>
    public readonly struct FlowerHit
    {
        public FlowerHit(int cell, int atMs)
        {
            Cell = cell;
            AtMs = atMs;
        }

        public int Cell { get; }

        public int AtMs { get; }
    }

    /// <summary>One cell of a ray's flight: from the cell before to <see cref="To"/> in direction <see cref="Direction"/>, over [<see cref="StartMs"/>, <see cref="EndMs"/>].</summary>
    public readonly struct FlowerRay
    {
        public FlowerRay(int from, int to, int startMs, int endMs, int direction)
        {
            From = from;
            To = to;
            StartMs = startMs;
            EndMs = endMs;
            Direction = direction;
        }

        public int From { get; }

        public int To { get; }

        public int StartMs { get; }

        public int EndMs { get; }

        /// <summary>His direction d: 0 up, then clockwise by 45 degrees.</summary>
        public int Direction { get; }
    }

    /// <summary>What a watering does (the owner's pure <c>Plan(board, index)</c>): the hits in their order, the rays' cells, when it ends, the pond after.</summary>
    public sealed class FlowerPopPlan
    {
        public FlowerPopPlan(IReadOnlyList<FlowerHit> hits, IReadOnlyList<FlowerRay> rays, int endMs, FlowerCell[] after)
        {
            Hits = hits;
            Rays = rays;
            EndMs = endMs;
            After = after;
        }

        /// <summary>The flowers popped, each at its first real hit, in the order of (time, cell).</summary>
        public IReadOnlyList<FlowerHit> Hits { get; }

        /// <summary>The rays' flights, cell by cell.</summary>
        public IReadOnlyList<FlowerRay> Rays { get; }

        /// <summary>When the last ray landed or the last flower finished popping.</summary>
        public int EndMs { get; }

        /// <summary>The pond after: the popped flowers' pads empty.</summary>
        public FlowerCell[] After { get; }

        /// <summary>When the flower on <paramref name="cell"/> is hit, or −1 when it is not.</summary>
        public int HitAt(int cell)
        {
            for (int i = 0; i < Hits.Count; i++)
            {
                if (Hits[i].Cell == cell)
                {
                    return Hits[i].AtMs;
                }
            }

            return -1;
        }
    }

    /// <summary>
    /// Flower Pop's rules (the owner's Flower_Pop.md of 2026-12-19, "Bloomlings · Flower Pop · Японский пруд", and his logic.js):
    /// a five by five pond of pads, a flower on a pad sending rays in its type's directions (his mask, one byte, bit d for
    /// direction d) as far as its number. The water from the can hits the tapped flower; a hit flower pops and, a moment later,
    /// its rays fly out cell by cell through empty pads and through flowers up to their reach or the pond's edge, each flower
    /// they meet popping in turn with its own mask and number; a flower already popped is passed over. Engine-free and pure.
    /// </summary>
    public static class FlowerPopRules
    {
        /// <summary>The pond's side (five pads).</summary>
        public const int Side = 5;

        /// <summary>The pads.</summary>
        public const int Cells = Side * Side;

        private static readonly int[] s_dx = { 0, 1, 1, 1, 0, -1, -1, -1 };
        private static readonly int[] s_dy = { -1, -1, 0, 1, 1, 1, 0, -1 };
        private static readonly byte[] s_masks = Masks();

        /// <summary>The step of direction <paramref name="d"/> (0 up, clockwise): one cell across, down the rows.</summary>
        public static (int Dx, int Dy) Step(int d) => (s_dx[d], s_dy[d]);

        /// <summary>A type's mask: bit d set for each of its rays (his "byte mask through OR of 1 &lt;&lt; d").</summary>
        public static byte MaskOf(int type) => s_masks[type];

        /// <summary>Whether a type sends a ray in direction <paramref name="d"/>.</summary>
        public static bool HasRay(int type, int d) => (s_masks[type] & (1 << d)) != 0;

        /// <summary>
        /// Builds the types' masks from <see cref="FlowerPopData.Rays"/>, refusing what his README forbids: a direction outside
        /// 0–7, a direction twice, an empty mask.
        /// </summary>
        public static byte[] Masks()
        {
            var masks = new byte[FlowerPopData.Rays.Length];
            for (int t = 0; t < masks.Length; t++)
            {
                int mask = 0;
                foreach (int d in FlowerPopData.Rays[t])
                {
                    if (d < 0 || d > 7)
                    {
                        throw new InvalidOperationException($"Flower type {FlowerPopData.Letters[t]}: direction {d} is outside 0-7.");
                    }

                    if ((mask & (1 << d)) != 0)
                    {
                        throw new InvalidOperationException($"Flower type {FlowerPopData.Letters[t]}: direction {d} twice.");
                    }

                    mask |= 1 << d;
                }

                if (mask == 0)
                {
                    throw new InvalidOperationException($"Flower type {FlowerPopData.Letters[t]}: no ray.");
                }

                masks[t] = (byte)mask;
            }

            return masks;
        }

        /// <summary>A board from his codes (25 of them, from the top left); throws on a wrong code or count.</summary>
        public static FlowerCell[] Board(IReadOnlyList<string> codes)
        {
            if (codes.Count != Cells)
            {
                throw new ArgumentException($"A pond has {Cells} pads, not {codes.Count}.", nameof(codes));
            }

            var board = new FlowerCell[Cells];
            for (int i = 0; i < Cells; i++)
            {
                board[i] = FlowerCell.Parse(codes[i]) ?? throw new ArgumentException($"Pad {i}: \"{codes[i]}\" is not a flower code.", nameof(codes));
            }

            return board;
        }

        /// <summary>The flowers left on <paramref name="board"/>.</summary>
        public static int Flowers(IReadOnlyList<FlowerCell> board)
        {
            int n = 0;
            for (int i = 0; i < board.Count; i++)
            {
                if (board[i].IsFlower)
                {
                    n++;
                }
            }

            return n;
        }

        /// <summary>
        /// His <c>plan(cfg, board, start)</c>: what watering the flower on <paramref name="start"/> does. The water lands at
        /// <see cref="FlowerPopData.WaterMs"/>; hits are taken in the order of (time, cell); a flower is popped at its first real
        /// hit (its pop ends <see cref="FlowerPopData.PopMs"/> later) and its rays leave <see cref="FlowerPopData.RelayMs"/> after,
        /// <see cref="FlowerPopData.StepMs"/> a cell (a diagonal step a cell too), as far as its number or the edge. An empty pad
        /// starts nothing (no hit).
        /// </summary>
        public static FlowerPopPlan Plan(IReadOnlyList<FlowerCell> board, int start)
        {
            var hits = new List<FlowerHit>();
            var rays = new List<FlowerRay>();
            var after = new FlowerCell[Cells];
            for (int i = 0; i < Cells; i++)
            {
                after[i] = board[i];
            }

            var seen = new bool[Cells];
            var todo = new List<(int At, int Cell)> { (FlowerPopData.WaterMs, start) };
            int end = 0;
            while (todo.Count > 0)
            {
                int best = 0;
                for (int k = 1; k < todo.Count; k++)
                {
                    if (todo[k].At < todo[best].At || (todo[k].At == todo[best].At && todo[k].Cell < todo[best].Cell))
                    {
                        best = k;
                    }
                }

                (int t, int i) = todo[best];
                todo.RemoveAt(best);
                if (i < 0 || i >= Cells || seen[i] || !board[i].IsFlower)
                {
                    continue;
                }

                seen[i] = true;
                hits.Add(new FlowerHit(i, t));
                after[i] = FlowerCell.Empty;
                end = Math.Max(end, t + FlowerPopData.PopMs);
                FlowerCell f = board[i];
                int from = t + FlowerPopData.RelayMs;
                foreach (int d in FlowerPopData.Rays[f.Type])
                {
                    for (int k = 1; k <= f.Reach; k++)
                    {
                        int x = (i % Side) + (k * s_dx[d]), y = (i / Side) + (k * s_dy[d]);
                        if (x < 0 || x >= Side || y < 0 || y >= Side)
                        {
                            break;
                        }

                        int j = (Side * y) + x, at = from + (k * FlowerPopData.StepMs);
                        rays.Add(new FlowerRay(j - (Side * s_dy[d]) - s_dx[d], j, at - FlowerPopData.StepMs, at, d));
                        todo.Add((at, j));
                        end = Math.Max(end, at);
                    }
                }
            }

            return new FlowerPopPlan(hits, rays, end, after);
        }
    }

    /// <summary>
    /// What a stage's chest gives (test data: the owner's README leaves the thresholds and rewards to telemetry): one to five rewards of any
    /// kind (<see cref="SlingshotStage.Contents"/>), and what of them the save can hold, credited when the pond is cleared
    /// (<see cref="Coins"/>, <see cref="Boosters"/>; a Coin Rush is only shown, the save has no timed boosters).
    /// </summary>
    public sealed class FlowerPopReward
    {
        public FlowerPopReward(SlingshotStage given, bool royal = false)
        {
            Given = given;
            Royal = royal;
            int extraSlot = 0, shuffle = 0, back = 0, burst = 0;
            foreach (SlingshotStage reward in given.Contents)
            {
                int amount = reward.Reward == SlingshotRewardKind.Booster ? reward.Amount : 0;
                Coins += reward.Reward == SlingshotRewardKind.Coins ? reward.Amount : 0;
                extraSlot += reward.Booster == "extra_slot" ? amount : 0;
                shuffle += reward.Booster == "shuffle" ? amount : 0;
                back += reward.Booster == "return" ? amount : 0;
                burst += reward.Booster == "bloom_burst" ? amount : 0;
            }

            Boosters = new BoosterGrant(extraSlot, shuffle, back, burst);
        }

        /// <summary>The chest: a stage's reward as every mini-game's.</summary>
        public SlingshotStage Given { get; }

        /// <summary>Whether it is the last one, the royal chest.</summary>
        public bool Royal { get; }

        public int Coins { get; }

        public BoosterGrant Boosters { get; }
    }

    /// <summary>
    /// Flower Pop's plan (the owner's README: "the cost, the thresholds and the pay for the main levels to be set after telemetry";
    /// these are the prototype's): six stages, a chest at the second and the fourth stage's end, the royal chest at the last.
    /// </summary>
    public static class FlowerPopPlanData
    {
        /// <summary>The stages (one board each, <see cref="FlowerPopData.Boards"/>).</summary>
        public static int Stages => FlowerPopData.Boards.Length;

        /// <summary>The cans a first visit starts with.</summary>
        public const int StartCans = 5;

        /// <summary>The cans the prototype's test gives on a tap on the empty can.</summary>
        public const int TestCans = 10;

        /// <summary>The event's id in the reward keys.</summary>
        public const string EventId = "flowerpop";

        /// <summary>Each stage's chest, null for a stage without one.</summary>
        public static readonly IReadOnlyList<FlowerPopReward?> Rewards = new[]
        {
            null, new FlowerPopReward(Chest(50, "shuffle")), null, new FlowerPopReward(Chest(100, "extra_slot", "return")), null, new FlowerPopReward(Chest(250, "extra_slot", "shuffle", "return", "bloom_burst"), royal: true),
        };

        private static SlingshotStage Chest(int coins, params string[] boosters) =>
            SlingshotStage.Of(SlingshotRewardKind.Chest, coins).And(Array.ConvertAll(boosters, id => SlingshotStage.Of(SlingshotRewardKind.Booster, 1, id)));

        /// <summary>The chest a stage's clearing opens (by its index, 0-based), or null for a stage without one.</summary>
        public static FlowerPopReward? Reward(int stage) => stage >= 0 && stage < Rewards.Count ? Rewards[stage] : null;

        /// <summary>The stage (0-based) whose chest is the next to open after <paramref name="stage"/>, or −1 past the last.</summary>
        public static int NextChest(int stage)
        {
            for (int s = Math.Max(0, stage); s < Stages; s++)
            {
                if (Reward(s) != null)
                {
                    return s;
                }
            }

            return -1;
        }

        /// <summary>The reward id of a stage's chest.</summary>
        public static string RewardId(int stage) => "event." + EventId + ".stage" + (stage + 1).ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Flower Pop's game (the owner's Flower_Pop.md of 2026-12-19): the stages in turn, each a pond to clear; the first tap on a
    /// flower only chooses it (free, the page's), the second waters it for one can (<see cref="Water"/>: the whole chain for
    /// one can); a pond left empty is the stage cleared, its chest (if any) won at once, the next stage laid out by
    /// <see cref="Advance"/> after the page's passage; the cans left carry over. Its state is written as lines
    /// (<see cref="Format"/>, <see cref="Parse"/>) before a watering's show, with a running operation number, so a restart shows
    /// the saved pond. Engine-free.
    /// </summary>
    public sealed class FlowerPopGame
    {
        private FlowerCell[] _board;

        public FlowerPopGame()
            : this(0, FlowerPopPlanData.StartCans)
        {
        }

        private FlowerPopGame(int stage, int cans)
        {
            Stage = stage;
            Cans = cans;
            _board = FlowerPopRules.Board(FlowerPopData.Boards[stage]);
        }

        /// <summary>The stage being played (0-based).</summary>
        public int Stage { get; private set; }

        /// <summary>The cans left (one a watering).</summary>
        public int Cans { get; private set; }

        /// <summary>The pond.</summary>
        public IReadOnlyList<FlowerCell> Board => _board;

        /// <summary>The flowers left on the pond.</summary>
        public int Flowers => FlowerPopRules.Flowers(_board);

        /// <summary>Whether the stage's pond was cleared and the next one is not laid out yet (the passage's time).</summary>
        public bool Cleared { get; private set; }

        /// <summary>Whether every stage was cleared.</summary>
        public bool Finished { get; private set; }

        /// <summary>The waterings so far (the next one's operation id is this plus one).</summary>
        public int Operations { get; private set; }

        /// <summary>The stages cleared (the bar's fill).</summary>
        public int StagesDone => Finished ? FlowerPopPlanData.Stages : Stage + (Cleared ? 1 : 0);

        /// <summary>Whether the flower on <paramref name="cell"/> can be watered now.</summary>
        public bool CanWater(int cell) => !Cleared && !Finished && Cans > 0 && cell >= 0 && cell < FlowerPopRules.Cells && _board[cell].IsFlower;

        /// <summary>
        /// Waters the flower on <paramref name="cell"/> for one can: its chain popped (<see cref="FlowerPopRules.Plan"/>), the pond
        /// after kept; an empty pond clears the stage (and the last one finishes the game). Null when it cannot be watered.
        /// </summary>
        public FlowerPopPlan? Water(int cell)
        {
            if (!CanWater(cell))
            {
                return null;
            }

            FlowerPopPlan plan = FlowerPopRules.Plan(_board, cell);
            Cans--;
            Operations++;
            _board = plan.After;
            if (FlowerPopRules.Flowers(_board) == 0)
            {
                Cleared = true;
                if (Stage == FlowerPopPlanData.Stages - 1)
                {
                    Finished = true;
                }
            }

            return plan;
        }

        /// <summary>Lays out the next stage's pond once a cleared one's passage is over (the cans carry over); false when there is none.</summary>
        public bool Advance()
        {
            if (!Cleared || Finished)
            {
                return false;
            }

            Stage++;
            Cleared = false;
            _board = FlowerPopRules.Board(FlowerPopData.Boards[Stage]);
            return true;
        }

        /// <summary>Adds cans (a win's tokens, or the prototype's test).</summary>
        public void AddCans(int cans)
        {
            if (cans > 0)
            {
                Cans += cans;
            }
        }

        /// <summary>The prototype's start over: the first stage again, the cans kept.</summary>
        public void Restart()
        {
            Stage = 0;
            Cleared = false;
            Finished = false;
            _board = FlowerPopRules.Board(FlowerPopData.Boards[0]);
        }

        /// <summary>The reward key of a stage's chest: the event, the stage's reward and the player (credited once under it).</summary>
        public static string RewardKey(int stage, string playerId) => FlowerPopPlanData.RewardId(stage) + ":" + playerId;

        /// <summary>The state as lines: the stage, the cans, the pond's codes, whether cleared or finished, the waterings.</summary>
        public IReadOnlyList<string> Format()
        {
            var codes = new string[FlowerPopRules.Cells];
            for (int i = 0; i < codes.Length; i++)
            {
                codes[i] = _board[i].Code;
            }

            return new[]
            {
                "stage=" + Stage.ToString(CultureInfo.InvariantCulture),
                "cans=" + Cans.ToString(CultureInfo.InvariantCulture),
                "board=" + string.Join(" ", codes),
                "cleared=" + (Cleared ? "1" : "0"),
                "finished=" + (Finished ? "1" : "0"),
                "operations=" + Operations.ToString(CultureInfo.InvariantCulture),
            };
        }

        /// <summary>A state read back from <see cref="Format"/>'s lines; a fresh game when they are missing or broken.</summary>
        public static FlowerPopGame Parse(IReadOnlyList<string>? lines)
        {
            if (lines == null)
            {
                return new FlowerPopGame();
            }

            var values = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (string line in lines)
            {
                int eq = line.IndexOf('=');
                if (eq > 0)
                {
                    values[line.Substring(0, eq)] = line.Substring(eq + 1);
                }
            }

            if (!Int("stage", out int stage) || stage < 0 || stage >= FlowerPopPlanData.Stages || !Int("cans", out int cans) || cans < 0
                || !values.TryGetValue("board", out string? board))
            {
                return new FlowerPopGame();
            }

            string[] codes = board.Split(' ');
            if (codes.Length != FlowerPopRules.Cells)
            {
                return new FlowerPopGame();
            }

            var cells = new FlowerCell[FlowerPopRules.Cells];
            for (int i = 0; i < cells.Length; i++)
            {
                if (FlowerCell.Parse(codes[i]) is not FlowerCell cell)
                {
                    return new FlowerPopGame();
                }

                cells[i] = cell;
            }

            var game = new FlowerPopGame(stage, cans) { _board = cells };
            game.Finished = Int("finished", out int finished) && finished == 1;
            game.Cleared = game.Finished || (Int("cleared", out int cleared) && cleared == 1);
            game.Operations = Int("operations", out int operations) && operations >= 0 ? operations : 0;
            return game;

            bool Int(string key, out int value)
            {
                value = 0;
                return values.TryGetValue(key, out string? text) && int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
            }
        }
    }
}
