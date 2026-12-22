using System.Collections.Generic;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>
    /// The physics slingshot's six tables (<see cref="PhysicsItems.Stages"/>), a village fair of packs (the owner's word of
    /// 2026-12-21: "stacked in packs, as the levels go on, in several levels, layers, rows; not just one row with an unclear stack
    /// where things barely hold"). Each is one structure somebody built, of like things two or three rows deep, and each has more
    /// in it than the one before: the jam shop (18 things), the can wall (24), the keg cellar (27), the brick house (35), the
    /// pantry (42) and the castle (44). Every one of the twenty-two kinds stands on some table.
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

        private const PhysicsPose Inverted = PhysicsPose.Inverted;

        /// <summary>The jars' other sizes (<see cref="PhysicsVolumes"/>).</summary>
        private const float Small = PhysicsVolumes.SmallJar, Large = PhysicsVolumes.LargeJar;

        /// <summary>The table's middle (x): every table is built round it (<see cref="PhysicsView.Mid"/>).</summary>
        private const float Mid = PhysicsView.Mid;

        public static readonly IReadOnlyList<PhysicsStage> Stages = new[]
        {
            // 1. The jam shop: three files of jars side by side, two rows deep, large ones under medium ones, with cups of cocoa on
            // the outer files and a honey pot behind an apple on the middle one. Glass and nothing but: a struck large jar takes
            // the one behind it and all that stood on the two. The honey pot's clay is what makes three acorns too few.
            Table(1,
                Block(Jar, 0f, 0.03f, 3, 2, size: Large),
                Block(Jar, 0f, 0.14f, 3, 2, gap: 0.26f),
                Pair(Cup, 1.06f, 0.54f), Pair(Cup, 1.06f, -0.26f), One(Honey, 0f, 0.54f), One(Apple, 0f, -0.26f)),

            // 2. The can wall: tin cans in two stepped walls three storeys high, the one behind a can longer, crowned with a ball of
            // yarn, a bottle and a rubber ball. Tin never breaks: it stands at the back edge, where a blow sends it over.
            Table(2,
                Steps(Can, 0f, 0.82f, 5, 1, 3), Steps(Can, 0f, 0.28f, 4, 1, 3),
                One(Yarn, -0.57f, 0.77f), One(Bottle, 0f, 0.82f), One(Ball, 0.57f, 0.77f)),

            // 3. The keg cellar: four kegs round four jars of jam under a full shelf, on it four more kegs with a honey pot astride
            // them between a dozen bottles. Pop the jars or shove the kegs away and the shelf tips its bottles off.
            Table(3,
                Block(Keg, 0f, 0.25f, 2, 2, gap: 1.7f), Block(Jar, 0f, 0.25f, 2, 2, gap: 0.05f), Shelf(0f, 0.25f, 4f),
                Block(Keg, 0f, 0.25f, 2, 2), One(Honey, 0f, 0.55f),
                Block(Bottle, -1.4f, 0.25f, 2, 3), Block(Bottle, 1.4f, 0.25f, 2, 3)),

            // 4. The brick house: two brick piers with a doorway between them (a watering can in it) under a wooden floor; upstairs
            // two rows of vases, over them the mossy roof with a birdhouse between two flower pots and a pebble at each end. Knock a
            // pier away and the roof comes down on everything; the bricks crack first and break at their second knock.
            Table(4,
                Block(Brick, -1.3f, 0.38f, 1, 2, 4), Block(Brick, 1.3f, 0.38f, 1, 2, 4), One(WateringCan, 0f, 0.08f), Shelf(0f, 0.38f, 3.7f),
                Block(Vase, 0f, 0.38f, 5, 2, gap: 0.05f), One(Slab, 0f, 0.38f, span: 3.9f),
                One(Birdhouse, 0f, 0.38f), Pair(Pot, 1f, 0.38f), Pair(Stone, 1.7f, 0.38f, PhysicsVolumes.Pebble)),

            // 5. The pantry: two full shelves on a pair of large jam jars at each end, with four lower jars put away between them. On
            // the lower shelf small jars and cups three deep, on the upper one the good plates with a cup on each pile and four
            // rubber boots. Only the large jars carry: pop an end's and both shelves come down on what is under them.
            Table(5,
                Block(Jar, 0f, 0.03f, 2, 2, size: Large, gap: 1.73f), Block(Jar, 0f, 0.3f, 2, 2), Shelf(0f, 0.3f, 3.9f),
                Block(Jar, -1.36f, 0.28f, 2, 3, size: Small), Block(Jar, 1.36f, 0.28f, 2, 3, size: Small), Block(Cup, 0f, 0.14f, 2, 3),
                Shelf(0f, 0.3f, 3.9f),
                Pile(Plate, -1.4f, 0.3f, 3), Pile(Plate, 1.4f, 0.3f, 3), Pair(Cup, 1.4f, 0.3f),
                Block(Boot, 0f, 0.3f, 2, 2)),

            // 6. The castle: a white wall of cups upside down, three wide, three deep and three high, between two towers of crates,
            // each with a mossy post for a turret and a vase at its foot; along the wall's top a walk of two boards with the boulder on
            // it between bottles for flags. The boards tie the wall's files together, so what goes takes its neighbours along.
            Table(6,
                Block(Crate, -1.75f, 0.58f, 1, 1, 2), Block(Crate, 1.75f, 0.58f, 1, 1, 2), Pair(Post, 1.75f, 0.58f), Pair(Vase, 1.75f, -0.3f),
                Block(Cup, 0f, 0.1f, 3, 3, 3, Inverted), Shelf(0f, 0.1f, 2.4f),
                One(Boulder, 0f, 0.1f), Block(Bottle, -0.85f, 0.1f, 1, 3), Block(Bottle, 0.85f, 0.1f, 1, 3)),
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

        private static IEnumerable<PhysicsPiece> Steps(PhysicsItemKind kind, float x, float z, int bottom, int rows, int layers) =>
            PhysicsItems.Steps(kind, Mid + x, z, bottom, rows, layers);

        private static IEnumerable<PhysicsPiece> Pile(PhysicsItemKind kind, float x, float z, int count) =>
            PhysicsItems.Pile(kind, Mid + x, z, count);

        /// <summary>A shelf of two boards, front and back (<see cref="PhysicsItems.Shelf"/>).</summary>
        private static IEnumerable<PhysicsPiece> Shelf(float x, float z, float span) =>
            PhysicsItems.Shelf(Mid + x, z, span, 2);
    }
}
