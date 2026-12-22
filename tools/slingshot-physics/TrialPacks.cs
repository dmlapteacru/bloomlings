using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Tools.SlingshotPhysics
{
    /// <summary>
    /// Four packed trial tables for the shot's tuning, its films (<c>--slingshot-film</c>) and its tests: a jar shop's shelves, a
    /// wall of cans between kegs, a brick wall with honey pots over it, and a market stall of crates, jars, cups and bottles. Not
    /// the game's tables (<see cref="PhysicsItems.Stages"/>).
    /// </summary>
    public static class TrialPacks
    {
        private const float Mid = PhysicsView.Mid;

        public static readonly IReadOnlyList<string> Names = new[] { "stall", "cans", "bricks", "jars" };

        public static readonly IReadOnlyList<PhysicsStage> Stages = new[]
        {
            Stage(
                PhysicsItems.Block(PhysicsItemKind.Crate, Mid, 0f, 4, 2),
                PhysicsItems.Shelf(Mid, 0f, 4.4f),
                PhysicsItems.Block(PhysicsItemKind.Jar, Mid - 1.3f, 0f, 3, 3, 1, PhysicsPose.Upright, PhysicsVolumes.SmallJar),
                PhysicsItems.Block(PhysicsItemKind.Cup, Mid + 1.0f, 0f, 3, 3),
                PhysicsItems.Shelf(Mid, 0f, 4.2f),
                PhysicsItems.Block(PhysicsItemKind.Bottle, Mid, 0f, 5, 2)),
            Stage(
                PhysicsItems.Block(PhysicsItemKind.Keg, Mid - 2.2f, 0f, 1, 2),
                PhysicsItems.Block(PhysicsItemKind.Keg, Mid + 2.2f, 0f, 1, 2),
                PhysicsItems.Steps(PhysicsItemKind.Can, Mid, 0f, 6, 3, 4)),
            Stage(
                PhysicsItems.Courses(Mid, 0f, 5, 2, 3),
                PhysicsItems.Block(PhysicsItemKind.Pot, Mid, 0f, 4, 2, 1, PhysicsPose.Inverted),
                PhysicsItems.Shelf(Mid, 0f, 4.2f),
                PhysicsItems.Block(PhysicsItemKind.HoneyPot, Mid, 0f, 3, 2)),
            Stage(
                PhysicsItems.Block(PhysicsItemKind.Jar, Mid, 0f, 6, 2),
                PhysicsItems.Shelf(Mid, 0f, 5.2f),
                PhysicsItems.Block(PhysicsItemKind.Jar, Mid, 0f, 6, 3, 1, PhysicsPose.Upright, PhysicsVolumes.SmallJar),
                PhysicsItems.Shelf(Mid, 0f, 3.6f),
                PhysicsItems.Block(PhysicsItemKind.Vase, Mid, 0f, 4, 2)),
        };

        private static PhysicsStage Stage(params IEnumerable<PhysicsPiece>[] packs) =>
            new PhysicsStage(packs.SelectMany(pack => pack).ToArray(), SlingshotGame.Stages[0]);
    }
}
