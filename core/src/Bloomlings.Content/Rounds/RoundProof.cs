using System;
using System.Collections.Generic;
using Bloomlings.Core.Rounds;
using Newtonsoft.Json.Linq;

namespace Bloomlings.Content.Rounds
{
    /// <summary>The kind of a recorded round command: a pod tap, the choice of a Sprig bridge site or of a channel exit, a seed's planting.</summary>
    public enum RoundCommandType
    {
        Tap,
        Bridge,

        /// <summary>The choice of a Drop water channel exit (rules 17 §8, 2026-11-05; <c>{"type": "channel", "exit": i}</c>).</summary>
        Channel,

        /// <summary>The planting of a ripe seed (rules 17 §8, 2026-12-28; <c>{"type": "plant", "seed": k, "column": c}</c>).</summary>
        Plant,
    }

    /// <summary>
    /// One recorded command with its model time in microseconds (constitution III): a tap of pod <see cref="Index"/>, the
    /// bridge choice <see cref="Index"/> (an index into the level's <c>hero.choices</c>), the channel exit
    /// <see cref="Index"/> (an index into <c>board.channel.exits</c>) or the planting of seed <see cref="Seed"/> in column
    /// <see cref="Index"/>.
    /// </summary>
    public sealed class RoundCommand : IEquatable<RoundCommand>
    {
        public RoundCommand(RoundCommandType type, int index, long atUs, int seed = -1)
        {
            Seed = seed;
            Type = type;
            Index = index;
            AtUs = atUs;
        }

        public RoundCommandType Type { get; }

        /// <summary>The pod index of a tap, the choice index of a bridge, the exit index of a channel choice or the column of a planting.</summary>
        public int Index { get; }

        /// <summary>The seed of a planting (its index in the level's <c>seeds</c>), else -1.</summary>
        public int Seed { get; }

        public long AtUs { get; }

        public bool Equals(RoundCommand? other) => other != null && other.Type == Type && other.Index == Index && other.Seed == Seed && other.AtUs == AtUs;

        public override bool Equals(object? obj) => Equals(obj as RoundCommand);

        public override int GetHashCode() => ((int)Type * 397) ^ (Index * 31) ^ (Seed * 7) ^ AtUs.GetHashCode();

        /// <summary>The replay command of this record (<see cref="RoundInput"/> at <see cref="AtUs"/>).</summary>
        public RoundInput Input => RoundInput.Of(Action, AtUs);

        /// <summary>The player action of this record.</summary>
        public RoundAction Action => Type switch
        {
            RoundCommandType.Tap => RoundAction.Tap(Index),
            RoundCommandType.Bridge => RoundAction.BuildBridge(Index),
            RoundCommandType.Channel => RoundAction.ChooseExit(Index),
            _ => RoundAction.Plant(Seed, Index),
        };

        public override string ToString() => Type switch
        {
            RoundCommandType.Tap => $"tap pod {Index} at {AtUs} µs",
            RoundCommandType.Bridge => $"bridge {Index} at {AtUs} µs",
            RoundCommandType.Channel => $"channel exit {Index} at {AtUs} µs",
            _ => $"plant seed {Seed} in column {Index} at {AtUs} µs",
        };
    }

    /// <summary>The saved solution: the reference's patient replay, each command when all prior work has settled.</summary>
    public sealed class RoundSolution
    {
        public RoundSolution(IReadOnlyList<RoundCommand> commands, long endUs)
        {
            Commands = commands ?? throw new ArgumentNullException(nameof(commands));
            EndUs = endUs;
        }

        public IReadOnlyList<RoundCommand> Commands { get; }

        /// <summary>Always <c>Won</c>: a proof only records a winning solution.</summary>
        public string Outcome => "Won";

        public long EndUs { get; }
    }

    /// <summary>The random-test record of rules 17 §5 (spec 006 FR-031).</summary>
    public sealed class RoundRandomTest
    {
        /// <summary>The only policy a proof may name.</summary>
        public const string PolicyName = "17§5 extended: uniform over legal actions + wait before a state event";

        public RoundRandomTest(long seedBase, int runs, int wins, decimal share, decimal wilsonLow, decimal wilsonHigh, RoundClass classOfShare, bool? borderline = null,
            int? bridge = null, int? exit = null)
        {
            if (bridge < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(bridge));
            }

            if (exit < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(exit));
            }

            SeedBase = seedBase;
            Runs = runs;
            Wins = wins;
            Share = share;
            WilsonLow = wilsonLow;
            WilsonHigh = wilsonHigh;
            ClassOfShare = classOfShare;
            Borderline = borderline;
            Bridge = bridge;
            Exit = exit;
        }

        public string Policy => PolicyName;

        public long SeedBase { get; }

        /// <summary>100, or 400 when the Wilson interval of 100 crossed a class border.</summary>
        public int Runs { get; }

        public int Wins { get; }

        public decimal Share { get; }

        public decimal WilsonLow { get; }

        public decimal WilsonHigh { get; }

        public RoundClass ClassOfShare { get; }

        public bool? Borderline { get; }

        /// <summary>
        /// A bridge level's class test (rules 17 §5 as amended on 2026-10-30): the only bridge choice the bot may build,
        /// every other bridge action left out of its moves; null when every bridge may be built.
        /// </summary>
        public int? Bridge { get; }

        /// <summary>
        /// A deciding-exit water channel level's class test (a Super Hard where exactly one exit wins; rules 17 §5, the
        /// owner, 2026-11-05): the only channel exit the bot may choose, every other channel action left out of its moves;
        /// null when every exit may be chosen (Normal and Hard keep choosing the exit uniformly).
        /// </summary>
        public int? Exit { get; }
    }

    /// <summary>The audit result of a level (rules 17 §13 layer A, with the layer B notes).</summary>
    public sealed class RoundAudit
    {
        public const string Ok = "OK";

        public const string OkWithException = "OK with exception";

        public RoundAudit(string result, string report, IReadOnlyList<string>? notes = null)
        {
            Result = result ?? throw new ArgumentNullException(nameof(result));
            Report = report ?? throw new ArgumentNullException(nameof(report));
            Notes = notes;
        }

        /// <summary><see cref="Ok"/> or <see cref="OkWithException"/>.</summary>
        public string Result { get; }

        /// <summary>The audit report's path, e.g. <c>content/rounds/audit-L0001-L0020.md</c>.</summary>
        public string Report { get; }

        public IReadOnlyList<string>? Notes { get; }
    }

    /// <summary>
    /// Why a round level is valid and how hard it is (spec 006 FR-022, data model RoundProof; wire format
    /// <c>round-proof.v1</c>). Times are model microseconds. <see cref="Checks"/> is kept as written by the reference's
    /// <c>measure.mjs</c> (opening, forced, hold, greedyLoses, hiddenMatters, bridgeKind, bridgeSingle, pressure).
    /// </summary>
    public sealed class RoundProof
    {
        /// <summary>The class checks a complete proof carries (data model RoundProof).</summary>
        public static readonly IReadOnlyList<string> CheckNames = new[]
        {
            "opening", "forced", "hold", "greedyLoses", "hiddenMatters", "bridgeKind", "bridgeSingle", "pressure",
        };

        private readonly JObject _checks;

        public RoundProof(int number, int definitionVersion, RoundSolution solution, RoundRandomTest randomTest, JObject checks, RoundAudit audit, RoundEngineVersion engine)
        {
            Number = number;
            DefinitionVersion = definitionVersion;
            Solution = solution ?? throw new ArgumentNullException(nameof(solution));
            RandomTest = randomTest ?? throw new ArgumentNullException(nameof(randomTest));
            _checks = (JObject)(checks ?? throw new ArgumentNullException(nameof(checks))).DeepClone();
            Audit = audit ?? throw new ArgumentNullException(nameof(audit));
            Engine = engine ?? throw new ArgumentNullException(nameof(engine));
        }

        public int Number { get; }

        public int DefinitionVersion { get; }

        public RoundSolution Solution { get; }

        public RoundRandomTest RandomTest { get; }

        /// <summary>A copy of the class checks object.</summary>
        public JObject Checks => (JObject)_checks.DeepClone();

        public RoundAudit Audit { get; }

        public RoundEngineVersion Engine { get; }

        /// <summary>Whether the checks object carries the named check.</summary>
        public bool HasCheck(string name) => _checks[name] != null;
    }
}
