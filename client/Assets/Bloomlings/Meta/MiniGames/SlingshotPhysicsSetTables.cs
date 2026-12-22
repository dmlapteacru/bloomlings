using System;
using System.Collections.Generic;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>The colours a table of the building set wears, all of it in one: sets that stand out from the fair's green, one for each of the game's tables.</summary>
    public enum PhysicsSetPalette
    {
        /// <summary>Coral blocks, cream stone, teal enamel and hoops.</summary>
        Fair,

        /// <summary>Violet blocks, rose stone, raspberry enamel and hoops.</summary>
        Berry,

        /// <summary>Blue blocks, sand stone, sunny enamel and hoops.</summary>
        Sky,

        /// <summary>Golden blocks, white stone, blue enamel and hoops.</summary>
        Honey,

        /// <summary>Turquoise blocks, pale stone, orange enamel and hoops.</summary>
        Lagoon,

        /// <summary>Pink blocks, white stone, violet enamel and hoops.</summary>
        Rose,
    }

    /// <summary>A block's emblem: one of the four families' own (Bloom's flower, Sprig's leaf, Drop's drop, Twig's acorn).</summary>
    public enum PhysicsSetEmblem
    {
        Flower,
        Leaf,
        Drop,
        Acorn,
    }

    /// <summary>
    /// The building set (the owner's word of 2026-12-22: "revise our things, or stack them more logically, so it looks organic"):
    /// eight kinds in whole units (<see cref="PhysicsVolumes.Unit"/>), one material and one big emblem each, so that whatever stands
    /// beside, on or before another touches it and forty pieces read as one castle. This names their looks and lays them out on
    /// the unit grid (<see cref="Grid"/>).
    /// </summary>
    public static class PhysicsSet
    {
        public const float Unit = PhysicsVolumes.Unit;

        public const int Palettes = 6, Emblems = 4, Fruits = 4;

        /// <summary>Whether a kind is of the building set.</summary>
        public static bool Has(PhysicsItemKind kind) => kind >= PhysicsItemKind.Block && kind <= PhysicsItemKind.Gable;

        /// <summary>How many looks a kind comes in: a block a palette and an emblem, a jar its fruit, the rest a palette.</summary>
        public static int Looks(PhysicsItemKind kind) => kind == PhysicsItemKind.Block ? Palettes * Emblems : kind == PhysicsItemKind.Preserve ? Fruits : Palettes;

        /// <summary>The look (<see cref="PhysicsPiece.Look"/>) of a kind in a palette; <paramref name="variant"/>: a block's emblem, a jar's fruit.</summary>
        public static int Wear(PhysicsItemKind kind, PhysicsSetPalette palette, int variant = 0) =>
            1 + (kind == PhysicsItemKind.Block ? ((int)palette * Emblems) + (variant % Emblems) : kind == PhysicsItemKind.Preserve ? variant % Fruits : (int)palette);
    }

    /// <summary>
    /// Draft tables of the building set (<see cref="PhysicsSet"/>), what the game's six (<see cref="PhysicsSetStages"/>) grew from, kept to compare: eight structures somebody could have
    /// built, on the unit grid: each piece's middle is told in units from the table's middle, along it and away from the viewer,
    /// and it comes down onto what stands there. Every cell of a structure is filled or meant to be open (a door, a gap to see
    /// through), so nothing hangs and nothing barely holds. At most seven units long, six high and three deep; two of them stand
    /// on two tables.
    /// </summary>
    public static class PhysicsSetTables
    {
        private const PhysicsItemKind Block = PhysicsItemKind.Block, Beam = PhysicsItemKind.Beam, Barrel = PhysicsItemKind.Barrel, Churn = PhysicsItemKind.Churn,
            Jar = PhysicsItemKind.Preserve, Pot = PhysicsItemKind.Planter, Cap = PhysicsItemKind.Toadstool, Gable = PhysicsItemKind.Gable;

        private const float U = PhysicsSet.Unit;

        /// <summary>The names of the drafts, in order.</summary>
        public static readonly IReadOnlyList<string> Names = new[] { "the jam shop", "the stepped pyramid", "the gate with towers", "the wall with windows", "the bridge (two tables)", "the twin towers (two tables)", "the temple", "the castle" };

        /// <summary>
        /// Two tables side by side with a gap between them four fifths of a unit wide, each a little longer at both ends than the three
        /// units that stand on it (nothing stands on an edge): a lintel laid over the gap rests on both.
        /// </summary>
        public static readonly IReadOnlyList<PhysicsBoard> Two = new[]
        {
            new PhysicsBoard(PhysicsView.Mid - (2.05f * U), 0f, 0f, 3.3f * U, PhysicsView.TableDepth), new PhysicsBoard(PhysicsView.Mid + (2.05f * U), 0f, 0f, 3.3f * U, PhysicsView.TableDepth),
        };

        private static IReadOnlyList<PhysicsStage>? _drafts;

        /// <summary>The drafts as stages, with the game's own rewards in turn.</summary>
        public static IReadOnlyList<PhysicsStage> Drafts => _drafts ??= new[]
        {
            Stage(0, JamShop()), Stage(1, Pyramid()), Stage(2, Gate()), Stage(3, Wall()), Stage(4, Bridge(), Two), Stage(5, TwinTowers(), Two), Stage(6, Temple()), Stage(7, Castle()),
        };

        private static PhysicsStage Stage(int number, Layout layout, IReadOnlyList<PhysicsBoard>? boards = null) => new PhysicsStage(layout.Pieces, SlingshotGame.Stages[number % SlingshotGame.Stages.Count], boards);

        /// <summary>Pieces on the unit grid in one palette, their rows (a unit deep each) round the table's middle line.</summary>
        private sealed class Layout
        {
            private readonly PhysicsSetPalette _palette;
            private readonly PhysicsSetEmblem _emblem;
            private readonly float _middle;

            public Layout(PhysicsSetPalette palette, PhysicsSetEmblem emblem, float middle = 0.1f)
            {
                _palette = palette;
                _emblem = emblem;
                _middle = middle;
            }

            public List<PhysicsPiece> Pieces { get; } = new List<PhysicsPiece>();

            /// <summary>
            /// The same on both back rows (row 0 and 1, the front one at 0) at each of <paramref name="at"/> (units from the middle):
            /// a jar's fruit goes round with its place.
            /// </summary>
            public Layout Both(PhysicsItemKind kind, params float[] at) => Rows(kind, PhysicsPose.Upright, 0, 2, at);

            /// <summary>Lying along the table, on both rows.</summary>
            public Layout Laid(PhysicsItemKind kind, params float[] at) => Rows(kind, PhysicsPose.LyingX, 0, 2, at);

            /// <summary>One alone, astride the two rows: what crowns a tower.</summary>
            public Layout Crown(PhysicsItemKind kind, params float[] at) => Rows(kind, PhysicsPose.Upright, 0.5f, 1, at);

            /// <summary>In one row only (−1: before the two).</summary>
            public Layout In(int row, PhysicsItemKind kind, params float[] at) => Rows(kind, PhysicsPose.Upright, row, 1, at);

            /// <summary>Lying with their lids to the viewer, on both rows.</summary>
            public Layout Ends(PhysicsItemKind kind, params float[] at) => Rows(kind, PhysicsPose.LyingZ, 0, 2, at);

            private Layout Rows(PhysicsItemKind kind, PhysicsPose pose, float from, int count, float[] at)
            {
                for (float row = from + count - 1; row >= from; row--)
                {
                    foreach (float x in at)
                    {
                        int fruit = (int)Math.Floor(Math.Abs(x) + 0.5f) + (Pieces.Count / 7);
                        Pieces.Add(new PhysicsPiece(kind, PhysicsView.Mid + (x * U), _middle + ((row - 0.5f) * U), pose, 0f, PhysicsSet.Wear(kind, _palette, kind == PhysicsItemKind.Block ? (int)_emblem : fruit)));
                    }
                }

                return this;
            }
        }

        // 1. Two piles of blocks with flower pots, a counter over barrels between them, jam on it.
        private static Layout JamShop() => new Layout(PhysicsSetPalette.Fair, PhysicsSetEmblem.Flower)
            .Both(Block, -2f, 2f).Both(Barrel, -1f, 0f, 1f)
            .Both(Block, -2f, 2f).Laid(Beam, 0f)
            .In(1, Jar, -2f, 2f).In(0, Pot, -2f, 2f).Both(Jar, -1f, 0f, 1f);

        // 2. Four steps, blocks and barrels turn about.
        private static Layout Pyramid() => new Layout(PhysicsSetPalette.Sky, PhysicsSetEmblem.Drop)
            .Both(Block, -3f, -1f, 1f, 3f).Ends(Barrel, -2f, 0f, 2f)
            .Both(Block, -2f, 0f, 2f).Ends(Barrel, -1f, 1f)
            .Both(Block, -1f, 1f).Ends(Barrel, 0f)
            .Crown(Pot, 0f);

        // 3. A door under a gable, a tower at each side.
        private static Layout Gate() => new Layout(PhysicsSetPalette.Fair, PhysicsSetEmblem.Leaf)
            .Both(Churn, -3f, 3f).Both(Block, -2f, 2f).Both(Beam, -1f, 1f).Both(Block, -2f, 2f).Both(Block, -2f, 2f)
            .Laid(Beam, 0f).Both(Barrel, -3f, 3f).Both(Jar, -2f, 2f)
            .Both(Gable, 0f).Crown(Cap, -3f, 3f);

        // 4. A wall with three windows, a flower pot in each, barrels for its battlements.
        private static Layout Wall() => new Layout(PhysicsSetPalette.Berry, PhysicsSetEmblem.Flower)
            .Both(Block, -3f, -2f, -1f, 0f, 1f, 2f, 3f)
            .Both(Block, -3f, -1f, 1f, 3f).Both(Pot, -2f, 0f, 2f)
            .Laid(Beam, -2f, 2f).Both(Block, 0f)
            .Both(Barrel, -3f, -1f, 1f, 3f).Both(Jar, 0f);

        // 5. A bridge from one table to the other, jam on its way over.
        private static Layout Bridge() => new Layout(PhysicsSetPalette.Sky, PhysicsSetEmblem.Acorn)
            .Both(Churn, -3f, 3f).Both(Block, -2f, 2f).Both(Beam, -1f, 1f).Both(Barrel, -2f, 2f).Both(Block, -2f, 2f)
            .Laid(Beam, 0f).Both(Block, -3f, -2f, 2f, 3f)
            .Both(Jar, -1f, 0f, 1f).Crown(Cap, -3f, 3f);

        // 6. A tower on each table.
        private static Layout TwinTowers()
        {
            var layout = new Layout(PhysicsSetPalette.Berry, PhysicsSetEmblem.Leaf);
            return layout.Both(Beam, -3.1f, 3.1f).Both(Beam, -1.1f, 1.1f).Both(Block, -2.1f, 2.1f).Both(Jar, -2.1f, 2.1f).Both(Block, -2.1f, 2.1f)
                .Laid(Beam, -2.1f, 2.1f).Both(Barrel, -3.1f, -2.1f, -1.1f, 1.1f, 2.1f, 3.1f)
                .Both(Gable, -2.1f, 2.1f);
        }

        // 7. Steps of stone, four pillars, a lintel, a gable; an offering between the pillars.
        private static Layout Temple() => new Layout(PhysicsSetPalette.Sky, PhysicsSetEmblem.Flower)
            .Laid(Beam, -1.5f, 1.5f)
            .Both(Churn, -2.5f, -0.5f, 0.5f, 2.5f).Both(Block, -1.5f, 1.5f).In(1, Jar, -1.5f, 1.5f).In(0, Pot, -1.5f, 1.5f)
            .Laid(Beam, -1.5f, 1.5f)
            .Both(Gable, 0f).Crown(Cap, -2.5f, 2.5f);

        // 8. Towers, walls, a keep with a gate full of jam, and a low wall before it.
        private static Layout Castle() => new Layout(PhysicsSetPalette.Berry, PhysicsSetEmblem.Acorn, 0.32f)
            .Both(Churn, -3f, 3f).Both(Beam, -1f, 1f).Both(Block, -2f, 2f).Both(Jar, 0f).Both(Block, -2f, 2f).Both(Jar, 0f).Both(Block, -2f, 2f).Both(Jar, 0f)
            .Laid(Beam, 0f).Both(Barrel, -3f, -2f, 2f, 3f)
            .Both(Block, -1f, 0f, 1f).Both(Barrel, -3f, 3f)
            .Both(Gable, 0f).Crown(Cap, -3f, 3f)
            .In(-1, Barrel, -3f, -2f, 2f, 3f);
    }
}
