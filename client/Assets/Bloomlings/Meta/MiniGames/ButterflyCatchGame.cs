using System;
using System.Collections.Generic;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>
    /// One meadow of Butterfly Catch: how many butterflies fly on it (all to be caught), how many bees (never to be caught), the
    /// seed that lays them out (<see cref="ButterflyCatchGame.Layout(ButterflyMeadow)"/>) and the reward its checkpoint shows
    /// (<see cref="SlingshotStage"/>).
    /// </summary>
    public sealed class ButterflyMeadow
    {
        /// <summary>The most butterflies and bees a meadow holds (the flight's field keeps them apart, <see cref="ButterflyCatchGame.Spacing"/>).</summary>
        public const int MaxButterflies = 12, MaxBees = 4;

        public ButterflyMeadow(int butterflies, int bees, uint seed, SlingshotStage reward)
        {
            if (butterflies < 1 || butterflies > MaxButterflies)
            {
                throw new ArgumentOutOfRangeException(nameof(butterflies), butterflies, "A meadow has 1 to " + MaxButterflies + " butterflies.");
            }

            if (bees < 0 || bees > MaxBees)
            {
                throw new ArgumentOutOfRangeException(nameof(bees), bees, "A meadow has 0 to " + MaxBees + " bees.");
            }

            Butterflies = butterflies;
            Bees = bees;
            Seed = seed;
            Reward = reward ?? throw new ArgumentNullException(nameof(reward));
        }

        public int Butterflies { get; }

        public int Bees { get; }

        /// <summary>Its insects: the butterflies, then the bees.</summary>
        public int Insects => Butterflies + Bees;

        public uint Seed { get; }

        public SlingshotStage Reward { get; }
    }

    /// <summary>
    /// Butterfly Catch's meadows in order (the plan's addendum 02 §3, game 16: "in the test three meadows with 4, 6 and 8
    /// butterflies and with 1, 2 and 3 bees"), each a checkpoint of the bar with its own reward and the chest at the end.
    /// </summary>
    public static class ButterflyMeadows
    {
        public static IReadOnlyList<ButterflyMeadow> All { get; } = new[]
        {
            new ButterflyMeadow(4, 1, 11u, Reward(SlingshotRewardKind.Coins, 50)),
            new ButterflyMeadow(6, 2, 23u, Reward(SlingshotRewardKind.Booster, 1, "shuffle")),
            new ButterflyMeadow(8, 3, 37u, Reward(SlingshotRewardKind.Chest, 300).And(Reward(SlingshotRewardKind.Booster, 1, "shuffle"), Reward(SlingshotRewardKind.Booster, 1, "extra_slot"))),
        };

        /// <summary>The rewards of the meadows, in order (the progress bar's checkpoints).</summary>
        public static IReadOnlyList<SlingshotStage> Rewards(IReadOnlyList<ButterflyMeadow> meadows)
        {
            var rewards = new SlingshotStage[meadows.Count];
            for (int i = 0; i < rewards.Length; i++)
            {
                rewards[i] = meadows[i].Reward;
            }

            return rewards;
        }

        private static SlingshotStage Reward(SlingshotRewardKind kind, int amount, string? booster = null) =>
            new SlingshotStage(Array.Empty<string>(), Array.Empty<string>(), kind, amount, booster);
    }

    /// <summary>What a throw did.</summary>
    public enum ButterflyThrowResult
    {
        /// <summary>Nothing, and nothing spent: no net in stock, the meadow already done, or every meadow done.</summary>
        Refused,

        /// <summary>A net spent and no butterfly caught (a net holding only bees is a miss too, its <see cref="ButterflyThrowOutcome.Bees"/> above 0).</summary>
        Missed,

        /// <summary>A net spent and one butterfly or more caught.</summary>
        Caught,

        /// <summary>A net spent and a bee in it freed the whole catch (the V2 README: "the bee frees the whole current catch").</summary>
        Freed,
    }

    /// <summary>
    /// A throw's outcome: its result, the net thrown (the current one when refused), the butterflies it caught or a bee freed,
    /// the bees in it, the coins of its group bonus and whether it finished the meadow and the game. The ids are the caller's
    /// own hits list; the outcome holds none.
    /// </summary>
    public readonly struct ButterflyThrowOutcome
    {
        public ButterflyThrowOutcome(ButterflyThrowResult result, NetShape net, int caught, int freed, int bees, int bonus, bool meadowDone, bool allDone)
        {
            Result = result;
            Net = net;
            Caught = caught;
            Freed = freed;
            Bees = bees;
            Bonus = bonus;
            MeadowDone = meadowDone;
            AllDone = allDone;
        }

        public ButterflyThrowResult Result { get; }

        public NetShape Net { get; }

        /// <summary>The butterflies this throw caught.</summary>
        public int Caught { get; }

        /// <summary>The butterflies a bee freed (in the net, not caught).</summary>
        public int Freed { get; }

        /// <summary>The bees in the net.</summary>
        public int Bees { get; }

        /// <summary>The coins of the group bonus (<see cref="ButterflyCatchGame.BonusPerExtra"/> for each butterfly beyond the first; 0 for one).</summary>
        public int Bonus { get; }

        /// <summary>Whether the meadow's last butterfly is caught (the passage to the next one is due).</summary>
        public bool MeadowDone { get; }

        /// <summary>Whether the last meadow is done.</summary>
        public bool AllDone { get; }
    }

    /// <summary>
    /// Butterfly Catch's rules, variant B, the shaped nets (the owner's V2 demo and README of 2026-12-19; the plan's addendum 02
    /// §3, game 16), engine-free and deterministic. Each meadow lays out its butterflies and bees from its seed
    /// (<see cref="Layout(ButterflyMeadow)"/>); the flight (<c>ButterflyMotion</c>) moves them and tells which are in the
    /// net at the release. The nets come in their fixed queue (<see cref="ButterflyNets.Queue"/>: the game's twelve, the circle first;
    /// no turning, no Catch button); a throw (<see cref="Throw(IReadOnlyList{int}, IReadOnlyList{bool})"/>) spends one net from the stock, a release
    /// outside the field cancels and spends nothing (the page never calls it). The butterflies in the net are caught, two or more
    /// at once giving a group bonus; a bee in the net frees them all (the V2 README), and a bee is never caught. The meadow's last
    /// butterfly caught, the meadow is done and waits for the page's passage (<see cref="NextMeadow"/>): the outcome is fixed
    /// before the passage shows it. Rewards and bonuses are shown, not credited.
    /// </summary>
    public sealed class ButterflyCatchGame
    {
        /// <summary>The nets the game starts with (the demo's 12).</summary>
        public const int StartNets = 12;

        /// <summary>The nets the prototype's test adds once the stock is empty (as the other mini-games' "+10").</summary>
        public const int TestNets = 10;

        /// <summary>The coins of the group bonus for each butterfly beyond the first caught by one throw (the prototype's test value).</summary>
        public const int BonusPerExtra = 10;

        /// <summary>How far apart the insects start, in field units (<see cref="ButterflyField"/>).</summary>
        public const float Spacing = 150f;

        /// <summary>How many random places an insect tries before the layout falls back to a spaced grid.</summary>
        public const int LayoutTries = 200;

        private readonly IReadOnlyList<ButterflyMeadow> _meadows;
        private ButterflyInsect[] _insects = Array.Empty<ButterflyInsect>();
        private bool[] _caught = Array.Empty<bool>();
        private bool[] _seen = Array.Empty<bool>();

        /// <summary>
        /// A game over <paramref name="meadows"/> (null for <see cref="ButterflyMeadows.All"/>). A caller's list is copied, so
        /// changing it later changes nothing here; it needs a meadow and none of them missing.
        /// </summary>
        public ButterflyCatchGame(IReadOnlyList<ButterflyMeadow>? meadows = null)
        {
            _meadows = meadows == null ? ButterflyMeadows.All : Copy(meadows);
            Nets = StartNets;
            Begin(0);
        }

        public IReadOnlyList<ButterflyMeadow> Meadows => _meadows;

        public int MeadowCount => _meadows.Count;

        /// <summary>The meadow on (0-based; the last one stays on once it is done).</summary>
        public int Meadow { get; private set; }

        public ButterflyMeadow Current => _meadows[Meadow];

        /// <summary>The meadow's insects (<see cref="Layout(ButterflyMeadow)"/>): the butterflies (ids 0..), then the bees.</summary>
        public IReadOnlyList<ButterflyInsect> Insects => _insects;

        /// <summary>Whether insect <paramref name="id"/> of the meadow is a caught butterfly (false out of range).</summary>
        public bool IsCaught(int id) => id >= 0 && id < _caught.Length && _caught[id];

        /// <summary>Whether insect <paramref name="id"/> of the meadow is a bee (false out of range).</summary>
        public bool IsBee(int id) => id >= 0 && id < _insects.Length && _insects[id].Bee;

        /// <summary>The meadow's butterflies caught.</summary>
        public int Caught { get; private set; }

        public int Butterflies => Current.Butterflies;

        public int ButterfliesLeft => Butterflies - Caught;

        /// <summary>Every butterfly of the meadow caught (bees never need catching).</summary>
        public bool MeadowDone => Caught >= Butterflies;

        /// <summary>The last meadow done.</summary>
        public bool AllDone => Meadow == _meadows.Count - 1 && MeadowDone;

        /// <summary>The nets in stock.</summary>
        public int Nets { get; private set; }

        /// <summary>The throws made (a cancelled throw never counts): the queue's place.</summary>
        public int Thrown { get; private set; }

        /// <summary>The net a throw takes now.</summary>
        public NetShape Net => ButterflyNets.At(Thrown);

        /// <summary>The net after it (the tray's "Next").</summary>
        public NetShape NextNet => ButterflyNets.At(Thrown + 1);

        /// <summary>The coins of the group bonuses so far (shown, not credited, as every prototype's rewards).</summary>
        public int BonusCoins { get; private set; }

        /// <summary>Whether a throw would count: a net in stock and the meadow not done.</summary>
        public bool CanThrow => Nets > 0 && !MeadowDone;

        /// <summary>
        /// A throw whose net held the insects <paramref name="hits"/> at the release (the flight's <c>Throw</c>). The rules take
        /// whether an insect is a bee from <see cref="Insects"/>; <paramref name="bee"/> (the caller's own flags, the same order)
        /// is not needed and may be empty. Refused, spending nothing, without a net or once the meadow is done; else one net is
        /// spent and the queue moves on. Ids out of range, repeated or of a butterfly already caught are left out. A bee among the
        /// hits frees every butterfly in the net (<see cref="ButterflyThrowResult.Freed"/>, no bonus); without one, the butterflies
        /// are caught, each once, two or more giving <see cref="BonusPerExtra"/> coins for each beyond the first.
        /// </summary>
        public ButterflyThrowOutcome Throw(IReadOnlyList<int> hits, IReadOnlyList<bool> bee) => Throw(hits);

        /// <summary>A throw whose net held the insects <paramref name="hits"/> at the release (see <see cref="Throw(IReadOnlyList{int}, IReadOnlyList{bool})"/>).</summary>
        public ButterflyThrowOutcome Throw(IReadOnlyList<int> hits)
        {
            if (!Release(out NetShape net))
            {
                return new ButterflyThrowOutcome(ButterflyThrowResult.Refused, Net, 0, 0, 0, 0, MeadowDone, AllDone);
            }

            return Land(net, hits);
        }

        /// <summary>
        /// A net leaves the hand (the owner's word of 2026-12-20: "a bit of dynamics", so the catch is decided where the net lands,
        /// not at the tap): the net of the queue is spent and the queue moves on, <paramref name="net"/> the one thrown. False,
        /// spending nothing, without a net or once the meadow is done. <see cref="Land"/> then says what it caught.
        /// </summary>
        public bool Release(out NetShape net)
        {
            net = Net;
            if (!CanThrow)
            {
                return false;
            }

            Nets--;
            Thrown++;
            return true;
        }

        /// <summary>
        /// A released net (<see cref="Release"/>) landed holding the insects <paramref name="hits"/>: as <see cref="Throw(IReadOnlyList{int})"/>
        /// says, without spending a net.
        /// </summary>
        public ButterflyThrowOutcome Land(NetShape net, IReadOnlyList<int> hits)
        {

            int bees = 0, butterflies = 0;
            int count = hits?.Count ?? 0;
            for (int i = 0; i < count; i++)
            {
                int id = hits![i];
                if (id < 0 || id >= _insects.Length || _seen[id])
                {
                    continue;
                }

                _seen[id] = true;
                if (_insects[id].Bee)
                {
                    bees++;
                }
                else if (!_caught[id])
                {
                    butterflies++;
                }
            }

            for (int i = 0; i < count; i++)
            {
                int id = hits![i];
                if (id < 0 || id >= _insects.Length || !_seen[id])
                {
                    continue;
                }

                _seen[id] = false;
                if (bees == 0 && !_insects[id].Bee && !_caught[id])
                {
                    _caught[id] = true;
                    Caught++;
                }
            }

            if (bees > 0 && butterflies > 0)
            {
                return new ButterflyThrowOutcome(ButterflyThrowResult.Freed, net, 0, butterflies, bees, 0, MeadowDone, AllDone);
            }

            if (butterflies == 0)
            {
                return new ButterflyThrowOutcome(ButterflyThrowResult.Missed, net, 0, 0, bees, 0, MeadowDone, AllDone);
            }

            int bonus = (butterflies - 1) * BonusPerExtra;
            BonusCoins += bonus;
            return new ButterflyThrowOutcome(ButterflyThrowResult.Caught, net, butterflies, 0, 0, bonus, MeadowDone, AllDone);
        }

        /// <summary>
        /// After the passage: the next meadow's layout, its catches cleared, at no cost (the nets and the queue's place go on).
        /// False, changing nothing, when there is no next meadow (<see cref="AllDone"/>) and also while the meadow on still has a
        /// butterfly to catch, so no meadow is ever skipped (as <c>LuckyMushroomsGame.Next</c> waits for its glade's end). A page
        /// calls it once <see cref="MeadowDone"/> holds and tells the end by <see cref="AllDone"/>, not by this result.
        /// </summary>
        public bool NextMeadow()
        {
            if (!MeadowDone || Meadow >= _meadows.Count - 1)
            {
                return false;
            }

            Begin(Meadow + 1);
            return true;
        }

        /// <summary>More nets (a won level's tokens); nothing for a count below 1.</summary>
        public void AddNets(int count) => Nets += Math.Max(0, count);

        /// <summary>The prototype's test: <see cref="TestNets"/> more nets, only once the stock is empty.</summary>
        public bool Refill()
        {
            if (Nets > 0)
            {
                return false;
            }

            Nets += TestNets;
            return true;
        }

        /// <summary>Plays again from the first meadow, as the demo's reset: the queue from its start, no bonus yet; the nets in stock stay.</summary>
        public void Restart()
        {
            Begin(0);
            Thrown = 0;
            BonusCoins = 0;
        }

        /// <summary>
        /// A meadow's insects from its seed (xorshift numbers, the same on every machine): its butterflies first (ids 0..), then
        /// its bees, each starting at a whole field unit inside the flight's box (<see cref="ButterflyField.FlightLeft"/> ..
        /// <see cref="ButterflyField.FlightBottom"/>) at least <see cref="Spacing"/> from every other; an insect that finds no
        /// such place in <see cref="LayoutTries"/> tries sends the whole meadow to a spaced grid, its cells shuffled. The
        /// butterflies' colours are the six shuffled and dealt in turn, so none repeats while there are fewer than seven and
        /// the counts differ by one at most; each insect has its own seed, mixed from the meadow's and its id.
        /// </summary>
        public static IReadOnlyList<ButterflyInsect> Layout(ButterflyMeadow meadow) => Lay(meadow, LayoutTries, out _);

        /// <summary>The butterflies' colours (<see cref="ButterflyColor"/>).</summary>
        private const int Colors = 6;

        /// <summary>
        /// The layout itself, as an array the game keeps, with <paramref name="tries"/> random places an insect (0 lays out the
        /// grid at once); <paramref name="scattered"/> tells whether every insect found its random place (false: the grid).
        /// Named apart from <see cref="Layout(ButterflyMeadow)"/> so that one stays a plain method group (a second
        /// <c>Layout(meadow, int)</c> would match <c>Select</c>'s indexed overload too).
        /// </summary>
        internal static ButterflyInsect[] Lay(ButterflyMeadow meadow, int tries, out bool scattered)
        {
            if (meadow == null)
            {
                throw new ArgumentNullException(nameof(meadow));
            }

            int n = meadow.Insects;
            uint state = Mix(meadow.Seed ^ 0x6A09E667u);
            if (state == 0)
            {
                state = 0x9E3779B9u;
            }

            var colors = new ButterflyColor[Colors];
            for (int i = 0; i < Colors; i++)
            {
                colors[i] = (ButterflyColor)i;
            }

            for (int i = Colors - 1; i > 0; i--)
            {
                state = Next(state);
                int j = (int)(state % (uint)(i + 1));
                (colors[i], colors[j]) = (colors[j], colors[i]);
            }

            var xs = new float[n];
            var ys = new float[n];
            scattered = Scatter(xs, ys, ref state, tries);
            if (!scattered)
            {
                Grid(xs, ys, ref state);
            }

            var insects = new ButterflyInsect[n];
            for (int id = 0; id < n; id++)
            {
                bool bee = id >= meadow.Butterflies;
                ButterflyColor color = bee ? default : colors[id % Colors];
                insects[id] = new ButterflyInsect(id, bee, color, xs[id], ys[id], InsectSeed(meadow.Seed, id));
            }

            return insects;
        }

        /// <summary>Random whole places in the flight's box, each at least <see cref="Spacing"/> from the others; false when one found none.</summary>
        private static bool Scatter(float[] xs, float[] ys, ref uint state, int tries)
        {
            uint spanX = (uint)(ButterflyField.FlightRight - ButterflyField.FlightLeft) + 1u;
            uint spanY = (uint)(ButterflyField.FlightBottom - ButterflyField.FlightTop) + 1u;
            for (int i = 0; i < xs.Length; i++)
            {
                bool placed = false;
                for (int t = 0; t < tries && !placed; t++)
                {
                    state = Next(state);
                    float x = ButterflyField.FlightLeft + (state % spanX);
                    state = Next(state);
                    float y = ButterflyField.FlightTop + (state % spanY);
                    if (Clear(xs, ys, i, x, y))
                    {
                        xs[i] = x;
                        ys[i] = y;
                        placed = true;
                    }
                }

                if (!placed)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// The fallback: a grid of up to four columns over the flight's box (at most 16 insects, so at most four rows: the cells
        /// stand 239 and 306 units apart or more), its cells shuffled so the bees are not always last.
        /// </summary>
        private static void Grid(float[] xs, float[] ys, ref uint state)
        {
            int n = xs.Length;
            int columns = Math.Min(n, 4);
            int rows = (n + columns - 1) / columns;
            var cells = new int[columns * rows];
            for (int i = 0; i < cells.Length; i++)
            {
                cells[i] = i;
            }

            for (int i = cells.Length - 1; i > 0; i--)
            {
                state = Next(state);
                int j = (int)(state % (uint)(i + 1));
                (cells[i], cells[j]) = (cells[j], cells[i]);
            }

            float width = ButterflyField.FlightRight - ButterflyField.FlightLeft;
            float height = ButterflyField.FlightBottom - ButterflyField.FlightTop;
            for (int i = 0; i < n; i++)
            {
                int column = cells[i] % columns, row = cells[i] / columns;
                xs[i] = columns == 1 ? ButterflyField.FlightLeft + (width / 2f) : ButterflyField.FlightLeft + (width * column / (columns - 1));
                ys[i] = rows == 1 ? ButterflyField.FlightTop + (height / 2f) : ButterflyField.FlightTop + (height * row / (rows - 1));
            }
        }

        /// <summary>Whether (x, y) stands at least <see cref="Spacing"/> from the first <paramref name="count"/> places.</summary>
        private static bool Clear(float[] xs, float[] ys, int count, float x, float y)
        {
            for (int k = 0; k < count; k++)
            {
                float dx = xs[k] - x, dy = ys[k] - y;
                if ((dx * dx) + (dy * dy) < Spacing * Spacing)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>An insect's own seed: the meadow's and its id mixed (never 0, different for every id of a meadow).</summary>
        private static uint InsectSeed(uint meadowSeed, int id)
        {
            uint s = Mix(unchecked((meadowSeed * 0x9E3779B9u) + ((uint)(id + 1) * 0x85EBCA6Bu)));
            return s == 0 ? 0x2545F491u : s;
        }

        /// <summary>A xorshift step: the same numbers on every machine.</summary>
        private static uint Next(uint s)
        {
            s ^= s << 13;
            s ^= s >> 17;
            s ^= s << 5;
            return s;
        }

        /// <summary>A 32-bit mix (a bijection), so nearby seeds give unrelated numbers.</summary>
        private static uint Mix(uint x)
        {
            unchecked
            {
                x ^= x >> 16;
                x *= 0x7FEB352Du;
                x ^= x >> 15;
                x *= 0x846CA68Bu;
                x ^= x >> 16;
                return x;
            }
        }

        /// <summary>A caller's meadows copied, every one there (a missing one would only fail later, half way into a meadow change).</summary>
        private static ButterflyMeadow[] Copy(IReadOnlyList<ButterflyMeadow> meadows)
        {
            if (meadows.Count == 0)
            {
                throw new ArgumentException("A butterfly game needs a meadow.", nameof(meadows));
            }

            var copy = new ButterflyMeadow[meadows.Count];
            for (int i = 0; i < copy.Length; i++)
            {
                copy[i] = meadows[i] ?? throw new ArgumentException("Meadow " + i + " is missing.", nameof(meadows));
            }

            return copy;
        }

        /// <summary>Puts meadow <paramref name="meadow"/> on, its catches cleared: laid out first, so a failure leaves the game as it was.</summary>
        private void Begin(int meadow)
        {
            ButterflyInsect[] insects = Lay(_meadows[meadow], LayoutTries, out _);
            Meadow = meadow;
            _insects = insects;
            _caught = new bool[insects.Length];
            _seen = new bool[insects.Length];
            Caught = 0;
        }
    }
}
