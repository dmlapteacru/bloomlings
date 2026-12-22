using System;
using System.Collections.Generic;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>
    /// The physics slingshot's six tables (<see cref="PhysicsItems.Stages"/>) since the owner's recordings of 2026-12-22 ("the things
    /// must be stacked more logically, so it looks organic"; "we can make two tables, so the player works on two in a level"): one
    /// building each, of the set's whole units (<see cref="PhysicsSet"/>), in a palette of its own, more of it from table to table (21
    /// things to 48), the third and the fourth on two tables. The village fair's six before them stay in <see cref="PhysicsTables"/>.
    /// <para>
    /// How they are built, so that a shot shows (tools/slingshot-physics/README.md has the measurements):
    /// </para>
    /// <list type="bullet">
    /// <item><description>A front and a back with a third to a half of a unit of air between them. What the front is shoved back into then has
    /// room to go and speed to strike with; two rows that touch only pass the blow on, and the front looks whole.</description></item>
    /// <item><description>What the front carries juts out over it (a lintel, a gable, a course a tenth of a unit before the one under it), its
    /// weight still well over what bears it: once its carrier slides back it tips forward and comes down before the table.</description></item>
    /// <item><description>Each table is a hand longer and deeper than what stands on it, no more, so what falls about goes over an edge.</description></item>
    /// <item><description>Few things stand alone on top: a shot at one of those moves nothing else.</description></item>
    /// </list>
    /// </summary>
    public static class PhysicsSetStages
    {
        private const PhysicsItemKind Block = PhysicsItemKind.Block, Beam = PhysicsItemKind.Beam, Barrel = PhysicsItemKind.Barrel, Churn = PhysicsItemKind.Churn,
            Jar = PhysicsItemKind.Preserve, Pot = PhysicsItemKind.Planter, Cap = PhysicsItemKind.Toadstool, Gable = PhysicsItemKind.Gable;

        private const float U = PhysicsSet.Unit;

        /// <summary>What each table is, in order.</summary>
        public static readonly IReadOnlyList<string> Names = new[] { "the jam shop", "the stepped pyramid", "the two stands", "the bridge", "the arcade", "the castle" };

        private static IReadOnlyList<PhysicsStage>? _stages;

        /// <summary>The six, with the precomputed slingshot's rewards.</summary>
        public static IReadOnlyList<PhysicsStage> Stages => _stages ??= new[] { JamShop(), Pyramid(), TwoStands(), Bridge(), Arcade(), Castle() };

        /// <summary>
        /// Pieces on one table, told in units from its middle, along it (x) and away from the viewer (z), and turned with it. Each
        /// comes down onto what was named before it, so a table is named from the ground up and what juts out over others last.
        /// </summary>
        private sealed class Layout
        {
            private readonly PhysicsSetPalette _palette;
            private readonly PhysicsSetEmblem _emblem;
            private readonly PhysicsBoard _board;
            private int _jars;

            public Layout(PhysicsSetPalette palette, PhysicsSetEmblem emblem, PhysicsBoard board)
            {
                _palette = palette;
                _emblem = emblem;
                _board = board;
            }

            public List<PhysicsPiece> Pieces { get; } = new List<PhysicsPiece>();

            /// <summary>Standing in the row <paramref name="z"/> at each of <paramref name="at"/>.</summary>
            public Layout Up(float z, PhysicsItemKind kind, params float[] at) => Row(kind, PhysicsPose.Upright, z, at);

            /// <summary>Lying along the table.</summary>
            public Layout Along(float z, PhysicsItemKind kind, params float[] at) => Row(kind, PhysicsPose.LyingX, z, at);

            /// <summary>Lying toward the viewer: a barrel's lid, a beam's end.</summary>
            public Layout Toward(float z, PhysicsItemKind kind, params float[] at) => Row(kind, PhysicsPose.LyingZ, z, at);

            private Layout Row(PhysicsItemKind kind, PhysicsPose pose, float z, float[] at)
            {
                float cos = (float)Math.Cos(_board.Turn), sin = (float)Math.Sin(_board.Turn), dz = z * U;
                _jars += kind == Jar ? 1 : 0;
                foreach (float x in at)
                {
                    int fruit = (int)Math.Floor(x + 8f) + _jars;
                    float dx = x * U;
                    Pieces.Add(new PhysicsPiece(kind, _board.X + (dx * cos) + (dz * sin), _board.Z + (dz * cos) - (dx * sin), pose, 0f, PhysicsSet.Wear(kind, _palette, kind == Block ? (int)_emblem : fruit), _board.Turn));
                }

                return this;
            }
        }

        private static PhysicsStage Stage(int number, IReadOnlyList<PhysicsBoard> boards, params Layout[] layouts)
        {
            var pieces = new List<PhysicsPiece>();
            foreach (Layout layout in layouts)
            {
                pieces.AddRange(layout.Pieces);
            }

            return new PhysicsStage(pieces, SlingshotGame.Stages[number - 1], boards);
        }

        // 1. The jam shop, 21: two rows of a counter of blocks and barrels, flowers at its ends, jars of jam two high in its middle and its
        // gable resting on them. Small and all light: nearly every shot takes a file of it.
        private static PhysicsStage JamShop()
        {
            var board = new PhysicsBoard(PhysicsView.Mid, 0f, 0f, 4.5f * U, 2.4f * U);
            return Stage(1, new[] { board }, new Layout(PhysicsSetPalette.Fair, PhysicsSetEmblem.Flower, board)
                .Up(0.6f, Block, -1.5f, 1.5f).Up(0.6f, Barrel, -0.5f, 0.5f).Up(0.6f, Barrel, -1.5f, 1.5f).Up(0.6f, Jar, -0.5f, 0.5f)
                .Up(-0.65f, Block, -1.5f, 1.5f).Up(-0.65f, Barrel, -0.5f, 0.5f).Up(-0.65f, Pot, -1.5f, 1.5f).Up(-0.75f, Jar, -0.5f, 0.5f)
                .Up(0.6f, Jar, -0.5f, 0.5f).Up(-0.85f, Jar, -0.5f, 0.5f).Up(-1f, Gable, 0f));
        }

        // 2. The stepped pyramid, 28: three steps of blocks and barrels lying with their lids to the viewer, each a little before the one
        // under it; behind it a lower wall whose joints are half a unit to the side, so what is shoved into it strikes two things.
        private static PhysicsStage Pyramid()
        {
            var board = new PhysicsBoard(PhysicsView.Mid, 0f, 0f, 7.3f * U, 2.6f * U);
            return Stage(2, new[] { board }, new Layout(PhysicsSetPalette.Sky, PhysicsSetEmblem.Drop, board)
            .Up(0.65f, Barrel, -2.5f, -1.5f, -0.5f, 0.5f, 1.5f, 2.5f)
            .Up(0.65f, Block, -1.5f, -0.5f, 0.5f, 1.5f).Up(0.65f, Jar, -0.5f, 0.5f)
            .Up(-0.65f, Block, -3f, -1f, 1f, 3f).Toward(-0.65f, Barrel, -2f, 0f, 2f)
            .Up(-0.75f, Block, -2f, 0f, 2f).Toward(-0.75f, Barrel, -1f, 1f)
            .Up(-0.85f, Block, -1f, 1f).Toward(-0.85f, Barrel, 0f)
            .Up(-0.95f, Pot, 0f));
        }

        // 3. Two stands, 30: a tower two by two on a small table, higher and turned a quarter of a right angle, and a little temple on a
        // lower one: enamel churns for pillars, a lintel and a gable jutting out over them, the same in stone behind.
        private static PhysicsStage TwoStands()
        {
            var high = new PhysicsBoard(PhysicsView.Mid - 1.42f, 0.42f, 0f, 1.95f, 1.6f, 0.42f);
            var low = new PhysicsBoard(PhysicsView.Mid + 1.22f, -0.3f, 0f, 2.75f, 1.7f);
            return Stage(3, new[] { high, low },
                new Layout(PhysicsSetPalette.Honey, PhysicsSetEmblem.Leaf, high)
                    .Up(0.6f, Block, -0.5f, 0.5f).Up(-0.6f, Barrel, -0.5f, 0.5f)
                    .Up(0.6f, Jar, -0.5f, 0.5f).Up(-0.65f, Jar, -0.5f, 0.5f)
                    .Up(0.6f, Barrel, -0.5f, 0.5f).Up(-0.75f, Block, -0.5f, 0.5f)
                    .Up(0.6f, Block, -0.5f, 0.5f).Up(-0.8f, Barrel, -0.5f, 0.5f)
                    .Up(-0.8f, Cap, 0f),
                new Layout(PhysicsSetPalette.Honey, PhysicsSetEmblem.Leaf, low)
                    .Up(0.75f, Beam, -1f, 1f).Up(0.75f, Block, 0f).Up(0.75f, Barrel, 0f).Up(0.75f, Jar, 0f).Along(0.75f, Beam, 0f).Up(0.75f, Gable, 0f)
                    .Up(-0.65f, Churn, -1f, 1f).Up(-0.65f, Block, 0f).Up(-0.65f, Pot, 0f)
                    .Along(-0.9f, Beam, 0f).Up(-0.9f, Gable, 0f));
        }

        // 4. The bridge, 37: a roofed road of jam from one table to the other over a gap a unit and a quarter wide (nothing gets stuck in
        // it), its lintels on stone pillars, a gatehouse at each end. Either pillar shoved back, the road tips over the gap.
        private static PhysicsStage Bridge()
        {
            const float Gap = 1.25f, Wide = 3.25f;
            float off = (Gap + Wide) / 2f * U;
            PhysicsBoard left = new PhysicsBoard(PhysicsView.Mid - off, 0f, 0f, Wide * U, 2.6f * U), right = new PhysicsBoard(PhysicsView.Mid + off, 0f, 0f, Wide * U, 2.6f * U);
            return Stage(4, new[] { left, right }, new Layout(PhysicsSetPalette.Lagoon, PhysicsSetEmblem.Acorn, PhysicsBoard.Usual)
                .Up(0.65f, Beam, -1.15f, 1.15f).Up(0.65f, Block, -2.15f, 2.15f, -3.15f, 3.15f).Up(0.65f, Block, -2.15f, 2.15f).Up(0.65f, Barrel, -2.15f, 2.15f, -3.15f, 3.15f)
                .Along(0.65f, Beam, 0f)
                .Up(-0.75f, Churn, -3.15f, 3.15f).Up(-0.75f, Block, -2.15f, 2.15f).Up(-0.75f, Beam, -1.15f, 1.15f).Up(-0.75f, Barrel, -2.15f, 2.15f).Up(-0.75f, Block, -2.15f, 2.15f)
                .Along(-1.05f, Beam, 0f).Up(-0.95f, Block, -3.15f, -2.15f, 2.15f, 3.15f)
                .Up(-1.05f, Jar, -1f, 0f, 1f).Up(0.65f, Barrel, -1f, 0f, 1f).Up(-1.05f, Gable, 0f).Up(-0.95f, Pot, -2.65f, 2.65f));
        }

        // 5. The arcade, 43: four churns carry two long lintels with barrels and flowers along them, a flower on a block in each arch and a
        // stack of jam between; behind it a wall with jam in its windows.
        private static PhysicsStage Arcade()
        {
            var board = new PhysicsBoard(PhysicsView.Mid, 0f, 0f, 7.6f * U, 2.7f * U);
            return Stage(5, new[] { board }, new Layout(PhysicsSetPalette.Rose, PhysicsSetEmblem.Flower, board)
            .Up(0.75f, Block, -3f, -2f, -1f, 0f, 1f, 2f, 3f).Up(0.75f, Block, -3f, -2f, -1f, 0f, 1f, 2f, 3f).Up(0.75f, Barrel, -3f, -1f, 1f, 3f).Up(0.75f, Jar, -2f, 2f)
            .Up(-0.75f, Churn, -3f, -1f, 1f, 3f).Up(-0.75f, Block, -2f, 0f, 2f).Up(-0.75f, Pot, -2f, 2f).Up(-0.75f, Jar, 0f)
            .Along(-1.05f, Beam, -2f, 2f).Up(-0.8f, Barrel, 0f).Up(-1f, Jar, 0f)
            .Up(-1.05f, Barrel, -3f, -1f, 1f, 3f).Up(-1.05f, Pot, -2f, 0f, 2f)
            .Up(-1.05f, Cap, -3f, 3f));
        }

        // 6. The castle, 48: two towers and a keep with a gate full of jam, its lintel, battlement and gable jutting out; a low wall with
        // flowers and jam before it, a high one behind: three deep, six high.
        private static PhysicsStage Castle()
        {
            var board = new PhysicsBoard(PhysicsView.Mid, 0f, 0f, 7.6f * U, 3.4f * U);
            return Stage(6, new[] { board }, new Layout(PhysicsSetPalette.Berry, PhysicsSetEmblem.Acorn, board)
            .Up(1.15f, Block, -3f, -2f, 2f, 3f).Up(1.15f, Barrel, -3f, -2f, 2f, 3f).Up(1.15f, Block, -3f, -2f, 2f, 3f)
            .Up(-1.18f, Barrel, -3f, -2f, 2f, 3f).Up(-1.18f, Block, -1f, 1f).Up(-1.18f, Pot, -1f, 1f).Up(-1.18f, Jar, -2.5f, 2.5f)
            .Up(-0.15f, Churn, -3f, 3f).Up(-0.15f, Beam, -1f, 1f).Up(-0.15f, Block, -2f, 2f).Up(-0.15f, Jar, 0f).Up(-0.15f, Block, -2f, 2f).Up(-0.15f, Jar, 0f).Up(-0.15f, Block, -2f, 2f).Up(-0.15f, Jar, 0f)
            .Along(-0.45f, Beam, 0f).Up(-0.35f, Barrel, -3f, -2f, 2f, 3f)
            .Up(-0.45f, Block, -1f, 0f, 1f).Up(-0.35f, Barrel, -3f, 3f)
            .Up(-0.45f, Gable, 0f).Up(-0.35f, Cap, -3f, 3f));
        }
    }
}
