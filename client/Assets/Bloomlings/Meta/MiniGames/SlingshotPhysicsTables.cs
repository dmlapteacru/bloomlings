using System.Collections.Generic;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>
    /// The physics slingshot's six tables of 2026-12-21, kept as a library to compare with and for the tools ("fair" there; the game's
    /// are <see cref="PhysicsSetStages"/> since 2026-12-22): a village fair of packs (the owner's word of
    /// 2026-12-21: "stacked in packs, as the levels go on, in several levels, layers, rows; not just one row with an unclear stack
    /// where things barely hold"). Each is one structure somebody built, of like things two or three rows deep, and each has more
    /// in it than the one before: the jam shop (20 things), the can wall (28), the keg cellar (29), the brick house (37), the
    /// pantry (46) and the castle (48), from three fifths of the table's length to six sevenths. Every one of the twenty-two
    /// kinds stands on some table.
    /// <para>
    /// What the balance came to (tools/slingshot-physics/README.md has the numbers): a shot takes a file of things, front to back
    /// (the acorn goes on through what breaks) and all that stands on it, so the acorns a table costs go by its files and its
    /// heavy things, not by how many things it has. The more stands over few files, the more a shot brings down.
    /// </para>
    /// Everything stands on something of its own width or well over two things of one height, near the table's back edge, so what a
    /// blow shoves goes over it; nothing moves on a table tilted by five degrees (<c>EveryStage_StandsStillWhenPlaced</c>).
    /// </summary>
    public static class PhysicsTables
    {
        private const PhysicsItemKind Jar = PhysicsItemKind.Jar, Bottle = PhysicsItemKind.Bottle, Cup = PhysicsItemKind.Cup, Plate = PhysicsItemKind.Plate,
            Vase = PhysicsItemKind.Vase, Apple = PhysicsItemKind.Apple, Pot = PhysicsItemKind.Pot, Honey = PhysicsItemKind.HoneyPot, Crate = PhysicsItemKind.Crate,
            Birdhouse = PhysicsItemKind.Birdhouse, Keg = PhysicsItemKind.Keg, Can = PhysicsItemKind.Can, WateringCan = PhysicsItemKind.WateringCan,
            Ball = PhysicsItemKind.Ball, Yarn = PhysicsItemKind.Yarn, Boot = PhysicsItemKind.Boot, Slab = PhysicsItemKind.Slab, Post = PhysicsItemKind.Post,
            Boulder = PhysicsItemKind.Boulder, Stone = PhysicsItemKind.Stone, Brick = PhysicsItemKind.Brick;

        private const PhysicsPose Inverted = PhysicsPose.Inverted, LyingZ = PhysicsPose.LyingZ;

        /// <summary>The jars' other sizes (<see cref="PhysicsVolumes"/>).</summary>
        private const float Small = PhysicsVolumes.SmallJar, Large = PhysicsVolumes.LargeJar;

        /// <summary>The table's middle (x): every table is built round it (<see cref="PhysicsView.Mid"/>).</summary>
        private const float Mid = PhysicsView.Mid;

        /// <summary>What each table is, in order.</summary>
        public static readonly IReadOnlyList<string> Names = new[] { "the jam shop", "the can wall", "the keg cellar", "the brick house", "the pantry", "the castle" };

        public static readonly IReadOnlyList<PhysicsStage> Stages = new[]
        {
            // 1. The jam shop: two rows of four jars of jam, a cup of cocoa on every lid, and over the back row's flowers in pots
            // and vases. Glass, porcelain and two pots: a struck jar takes the one behind it and all that stood on the two.
            Table(1,
                Block(Jar, 0f, 0.05f, 4, 2), Block(Cup, 0f, -0.32f, 4, 2, gap: 0.04f),
                Pair(Pot, 0.47f, 0.8f), Pair(Vase, 1.24f, 0.65f)),

            // 2. The can wall: three stepped walls of tin cans one before the other, five, four and three cans long and each half a
            // can to the side of the next, so every row shows; the good plates on top. Tin never breaks: hit low in the front, a
            // file goes and the walls come down over it.
            Table(2,
                Steps(Can, 0f, 0.82f, 5, 1, 3, 0.14f), Steps(Can, 0f, 0.28f, 4, 1, 3, 0.14f), Steps(Can, 0f, -0.26f, 3, 1, 2, 0.14f),
                Pile(Plate, 0f, 0.5f, 2)),

            // 3. The keg cellar: kegs lying with their lids to the viewer, a little apart, two rows of three between two stacks of
            // jam jars (which keep them from rolling) and two more on the back row with the honey pot astride them; small jars in
            // the front row's grooves, yarn and balls against the jars, bottles on their lids. Shove the middle kegs out and what
            // stood in their grooves slips into the gap; pop a stack of jars and the kegs roll out.
            Table(3,
                Block(Jar, -1.8f, 0.3f, 1, 2, 2), Block(Jar, 1.8f, 0.3f, 1, 2, 2),
                Block(Keg, 0f, 0.1f, 3, 2, 1, LyingZ, gap: 0.14f), Block(Keg, 0f, 0.58f, 2, 1, 1, LyingZ, gap: 0.14f),
                One(Honey, 0f, 0.55f), Pair(Jar, 0.49f, -0.38f, Small), Pair(Yarn, 1.085f, 0.08f), Pair(Ball, 1.09f, 0.74f),
                Block(Bottle, -1.8f, 0.3f, 1, 3), Block(Bottle, 1.8f, 0.3f, 1, 3)),

            // 4. The brick house: two walls three courses high in running bond, their ends closed with half bricks, and a doorway
            // between them: two cups on the way out, two vases at the back that carry the beams with the walls. On the two broad
            // beams the stepped brick gable under a birdhouse's roof, a row of small jars and one of bottles at each side. The
            // bricks crack first and break at their second knock; without a wall or the vases the beams tip and all on them goes.
            Table(4,
                Wall(-1.32f, 0.15f, 3), Wall(1.32f, 0.15f, 3), Block(Cup, -0.04f, -0.42f, 1, 2), Block(Vase, 0f, 0.56f, 2, 1),
                Shelf(0f, 0.32f, 4.1f),
                Block(Brick, 0f, 0.32f, 2, 2), Block(Brick, 0f, 0.32f, 1, 2), One(Birdhouse, 0f, 0.32f),
                Block(Bottle, -1.79f, 0.32f, 1, 3), Block(Bottle, 1.79f, 0.32f, 1, 3),
                Block(Jar, -1.26f, 0.32f, 1, 3, size: Small), Block(Jar, 1.26f, 0.32f, 1, 3, size: Small)),

            // 5. The pantry: two full shelves on two large jam jars at each end, nine small ones put away between them. On the lower
            // shelf small jars and tins, on the upper one bottles, rubber boots three deep and a watering can before two vases.
            // Only the large jars carry: pop an end's and both shelves come down on what is under them.
            Table(5,
                Block(Jar, -1.5f, 0.03f, 1, 2, size: Large), Block(Jar, 1.5f, 0.03f, 1, 2, size: Large), Block(Jar, 0f, 0f, 3, 3, size: Small),
                Shelf(0f, 0.2f, 4.1f),
                Block(Jar, -1.5f, 0.2f, 2, 2, size: Small), Block(Jar, 1.5f, 0.2f, 2, 2, size: Small), Block(Can, 0f, 0.2f, 3, 2),
                Shelf(0f, 0.2f, 4.1f),
                Block(Bottle, -1.75f, 0.2f, 1, 3), Block(Bottle, 1.75f, 0.2f, 1, 3), Block(Boot, -1.05f, 0.2f, 1, 3), Block(Boot, 1.05f, 0.2f, 1, 3),
                One(WateringCan, -0.03f, -0.15f), Pair(Vase, 0.32f, 0.5f)),

            // 6. The castle: a white wall of cups upside down, two rows three high and a lower one before them with an apple on each
            // cup, between two towers of crates, each with a mossy post on top and a small jar before it (a bottle there hid the post:
            // it looked like glass under moss) and a vase at its foot; along the wall's top a walk of two boards with a mossy slab, the
            // boulder and a pebble for the keep, between bottles for flags. The boards tie the wall's files together, so what goes
            // takes its neighbours along.
            Table(6,
                Block(Crate, -1.78f, 0.58f, 1, 1, 2), Block(Crate, 1.78f, 0.58f, 1, 1, 2), Pair(Vase, 1.78f, -0.4f),
                Pair(Post, 1.78f, 0.77f), Pair(Jar, 1.78f, 0.195f, Small),
                Block(Cup, 0f, 0.42f, 3, 2, 3, Inverted), Block(Cup, 0f, -0.54f, 3, 1, 2, Inverted), Block(Apple, -0.06f, -0.56f, 3, 1, gap: 0.18f),
                Shelf(0f, 0.42f, 2.4f), One(Slab, 0f, 0.42f, span: 1.1f), One(Boulder, 0f, 0.42f), One(Stone, 0f, 0.42f, PhysicsVolumes.Pebble),
                Block(Bottle, -0.85f, 0.42f, 1, 3), Block(Bottle, 0.85f, 0.42f, 1, 3)),
        };

        // ---- Packs round the table's middle: x is counted from it. The pieces of a table drop onto those listed before them.

        /// <summary>Table <paramref name="number"/> (from 1) of its packs, with the precomputed slingshot's reward of that number.</summary>
        private static PhysicsStage Table(int number, params IEnumerable<PhysicsPiece>[] packs)
        {
            var pieces = new List<PhysicsPiece>();
            foreach (IEnumerable<PhysicsPiece> pack in packs)
            {
                pieces.AddRange(pack);
            }

            return new PhysicsStage(pieces, SlingshotGame.Stages[number - 1]);
        }

        private static IEnumerable<PhysicsPiece> One(PhysicsItemKind kind, float x, float z, float span = 0f)
        {
            yield return new PhysicsPiece(kind, Mid + x, z, PhysicsPose.Upright, span);
        }

        /// <summary>The same thing <paramref name="x"/> cells to the left and to the right of the middle.</summary>
        private static IEnumerable<PhysicsPiece> Pair(PhysicsItemKind kind, float x, float z, float span = 0f)
        {
            yield return new PhysicsPiece(kind, Mid - x, z, PhysicsPose.Upright, span);
            yield return new PhysicsPiece(kind, Mid + x, z, PhysicsPose.Upright, span);
        }

        private static IEnumerable<PhysicsPiece> Block(PhysicsItemKind kind, float x, float z, int columns, int rows, int layers = 1, PhysicsPose pose = PhysicsPose.Upright, float size = 0f, float gap = 0f) =>
            PhysicsItems.Block(kind, Mid + x, z, columns, rows, layers, pose, size, gap);

        /// <summary>A stepped wall (<see cref="PhysicsItems.Steps"/>) with <paramref name="gap"/> cells between its things.</summary>
        private static IEnumerable<PhysicsPiece> Steps(PhysicsItemKind kind, float x, float z, int bottom, int rows, int layers, float gap) =>
            PhysicsItems.Steps(kind, Mid + x, z, bottom, rows, layers, gap: gap);

        /// <summary>
        /// A house's wall, a brick and a half long: each of its <paramref name="courses"/> a brick and one turned across (its end the
        /// half brick of the running bond), on the outer side and the inner one in turn, all flush at the front. The turned ones
        /// reach back a brick's length, so the wall stands though it is thin.
        /// </summary>
        private static IEnumerable<PhysicsPiece> Wall(float x, float z, int courses)
        {
            (float w, _, float d) = PhysicsVolumes.Size(Brick);
            for (int course = 0; course < courses; course++)
            {
                float side = (course % 2 == 0) == (x < 0f) ? -1f : 1f;
                yield return new PhysicsPiece(Brick, Mid + x - (side * d / 2f), z);
                yield return new PhysicsPiece(Brick, Mid + x + (side * w / 2f), z + (d / 2f), PhysicsPose.Turned);
            }
        }

        private static IEnumerable<PhysicsPiece> Pile(PhysicsItemKind kind, float x, float z, int count) =>
            PhysicsItems.Pile(kind, Mid + x, z, count);

        /// <summary>A shelf of two boards, front and back (<see cref="PhysicsItems.Shelf"/>).</summary>
        private static IEnumerable<PhysicsPiece> Shelf(float x, float z, float span) =>
            PhysicsItems.Shelf(Mid + x, z, span, 2);
    }
}
