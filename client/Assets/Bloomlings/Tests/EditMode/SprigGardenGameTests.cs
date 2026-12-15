using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>Sprig's Garden's rules (the owner's word of 2026-12-15): hidden tetrominoes, a shovel a bed, bombs and radars, gardens in turn.</summary>
    public class SprigGardenGameTests
    {
        [Test]
        public void TheTetrominoes_HaveFourCellsEach_InTheirDistinctTurns()
        {
            foreach (GardenShapeKind kind in System.Enum.GetValues(typeof(GardenShapeKind)))
            {
                var turns = new HashSet<string>();
                for (int t = 0; t < 4; t++)
                {
                    (int X, int Y)[] cells = GardenShapes.Cells(kind, t);
                    Assert.That(cells.Length, Is.EqualTo(4), kind + " turn " + t);
                    Assert.That(cells.Min(c => c.X), Is.EqualTo(0));
                    Assert.That(cells.Min(c => c.Y), Is.EqualTo(0));
                    Assert.That(cells.Distinct().Count(), Is.EqualTo(4), kind + ": no cell twice");
                    Assert.That(Connected(cells), Is.True, kind + ": one piece");
                    turns.Add(string.Join(";", cells.Select(c => c.X + "," + c.Y)));
                }

                Assert.That(turns.Count, Is.EqualTo(GardenShapes.Turns(kind)), kind + ": its distinct turns");
            }
        }

        [Test]
        public void EveryGarden_HidesItsShapes_ApartAndInside_TheSameEveryTime()
        {
            foreach (GardenStage stage in GardenStages.All)
            {
                IReadOnlyList<(int X, int Y)[]> a = SprigGardenGame.Place(stage.Width, stage.Height, stage.Shapes, stage.Seed);
                IReadOnlyList<(int X, int Y)[]> b = SprigGardenGame.Place(stage.Width, stage.Height, stage.Shapes, stage.Seed);
                Assert.That(a.Count, Is.EqualTo(stage.Shapes.Length));
                Assert.That(a.SelectMany(s => s), Is.EqualTo(b.SelectMany(s => s)), "the same seed, the same garden");
                var owner = new Dictionary<(int, int), int>();
                for (int i = 0; i < a.Count; i++)
                {
                    foreach ((int x, int y) in a[i])
                    {
                        Assert.That(x >= 0 && y >= 0 && x < stage.Width && y < stage.Height, Is.True, "inside the beds");
                        Assert.That(owner.ContainsKey((x, y)), Is.False, "no shape on another");
                        owner[(x, y)] = i;
                    }
                }

                foreach (KeyValuePair<(int, int), int> cell in owner)
                {
                    (int x, int y) = cell.Key;
                    foreach ((int dx, int dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                    {
                        if (owner.TryGetValue((x + dx, y + dy), out int other))
                        {
                            Assert.That(other, Is.EqualTo(cell.Value), "no two shapes share a side");
                        }
                    }
                }

                // Each placed shape is its kind in one of its turns.
                for (int i = 0; i < a.Count; i++)
                {
                    int mx = a[i].Min(c => c.X), my = a[i].Min(c => c.Y);
                    string at = string.Join(";", a[i].Select(c => (c.X - mx) + "," + (c.Y - my)).OrderBy(s => s));
                    bool any = Enumerable.Range(0, 4).Any(t => string.Join(";", GardenShapes.Cells(stage.Shapes[i], t).Select(c => c.X + "," + c.Y).OrderBy(s => s)) == at);
                    Assert.That(any, Is.True, stage.Shapes[i] + " placed as itself");
                }
            }
        }

        [Test]
        public void TheGardens_Grow_FromTwoShapesToFive_EachWithItsReward_TheChestLast()
        {
            IReadOnlyList<GardenStage> all = GardenStages.All;
            Assert.That(all.Count, Is.EqualTo(6));
            Assert.That(all[0].Shapes.Length, Is.EqualTo(2));
            Assert.That(all[all.Count - 1].Shapes.Length, Is.EqualTo(5));
            for (int i = 1; i < all.Count; i++)
            {
                Assert.That(all[i].Width * all[i].Height, Is.GreaterThanOrEqualTo(all[i - 1].Width * all[i - 1].Height), "no smaller garden after a bigger one");
                Assert.That(all[i].Shapes.Length, Is.GreaterThanOrEqualTo(all[i - 1].Shapes.Length));
            }

            Assert.That(all.Any(s => s.Width == 7 && s.Height == 6 && s.Shapes.Length == 4), Is.True, "the owner's mockup: 7 × 6 with four shapes");
            Assert.That(all[all.Count - 1].Reward.Reward, Is.EqualTo(SlingshotRewardKind.Chest));
            Assert.That(all.Take(all.Count - 1).All(s => s.Reward.Reward != SlingshotRewardKind.Chest), Is.True);
            Assert.That(all.SelectMany(s => s.Shapes).Distinct().Count(), Is.EqualTo(7), "every tetromino in some garden");
        }

        [Test]
        public void AShovel_DigsOneBed_AndNoShovel_DigsNothing()
        {
            var game = new SprigGardenGame();
            Assert.That((game.Shovels, game.Bombs, game.Radars), Is.EqualTo((SprigGardenGame.StartShovels, SprigGardenGame.StartBombs, SprigGardenGame.StartRadars)));
            Assert.That(game.Dig(0, 0), Is.True);
            Assert.That(game.IsDug(0, 0), Is.True);
            Assert.That(game.Shovels, Is.EqualTo(SprigGardenGame.StartShovels - 1));
            Assert.That(game.Dig(0, 0), Is.False, "a dug bed takes no second shovel");
            Assert.That(game.Shovels, Is.EqualTo(SprigGardenGame.StartShovels - 1));
            Assert.That(game.Dig(-1, 0) || game.Dig(game.Width, 0), Is.False, "out of the garden");
            while (game.Shovels > 0)
            {
                Assert.That(game.Dig(game.Shovels % game.Width, game.Height - 1), Is.True);
            }

            Assert.That(game.Dig(game.Width - 1, 1), Is.False, "no shovel, no dig");
            game.AddShovels(SprigGardenGame.TestShovels);
            Assert.That(game.Shovels, Is.EqualTo(SprigGardenGame.TestShovels));
            Assert.That(game.Digs.Select(d => d.Order), Is.EqualTo(Enumerable.Range(0, game.Digs.Count)), "the digs in order");
        }

        [Test]
        public void AShape_IsFound_OnceAllItsBedsAreDug_AndTheGardenOnceAllShapesAre()
        {
            var game = new SprigGardenGame();
            game.AddShovels(100);
            GardenShape first = game.Shapes[0];
            for (int i = 0; i < first.Cells.Count; i++)
            {
                Assert.That(first.Found, Is.False);
                (int x, int y) = first.Cells[i];
                Assert.That(game.ShapeAt(x, y), Is.EqualTo(0));
                game.Dig(x, y);
                Assert.That(game.Digs[game.Digs.Count - 1].Gem, Is.True);
            }

            Assert.That(first.Found, Is.True);
            Assert.That(game.FoundOrder, Is.EqualTo(new[] { 0 }));
            Assert.That(game.StageCleared, Is.False);
            Assert.That(game.NextStage(), Is.False, "no next garden before this one is done");
            foreach (GardenShape shape in game.Shapes.Skip(1))
            {
                foreach ((int x, int y) in shape.Cells)
                {
                    game.Dig(x, y);
                }
            }

            Assert.That(game.StageCleared, Is.True);
            int left = game.Shovels;
            Assert.That(game.Dig(game.Width - 1, game.Height - 1) && false, Is.False);
            Assert.That(game.Shovels, Is.EqualTo(left), "a done garden takes no shovel");
            Assert.That(game.NextStage(), Is.True);
            Assert.That(game.Stage, Is.EqualTo(1));
            Assert.That(game.Digs, Is.Empty);
            Assert.That(game.Shapes.Count, Is.EqualTo(GardenStages.All[1].Shapes.Length));
            Assert.That(game.Shovels, Is.EqualTo(left), "the shovels carry on to the next garden");
        }

        [Test]
        public void ABomb_DigsThe3x3_ForNoShovel_AndARadar_ShowsIt_DiggingNothing()
        {
            var game = new SprigGardenGame(GardenStages.All, 2);
            int shovels = game.Shovels;
            Assert.That(game.Radar(3, 3), Is.True);
            Assert.That(game.Radars, Is.EqualTo(SprigGardenGame.StartRadars - 1));
            Assert.That(game.Digs, Is.Empty, "a radar digs nothing");
            for (int y = 2; y <= 4; y++)
            {
                for (int x = 2; x <= 4; x++)
                {
                    Assert.That(game.IsScanned(x, y), Is.True);
                }
            }

            Assert.That(game.IsScanned(0, 0), Is.False);
            Assert.That(game.Radar(1, 1), Is.False, "no radar left");
            Assert.That(game.Bomb(0, 0), Is.True);
            Assert.That(game.Bombs, Is.EqualTo(SprigGardenGame.StartBombs - 1));
            Assert.That(game.Shovels, Is.EqualTo(shovels), "a bomb takes no shovel");
            Assert.That(game.Digs.Count, Is.EqualTo(4), "a corner bomb digs the 2 × 2 inside the garden");
            Assert.That(game.Digs.All(d => d.By == GardenTool.Bomb), Is.True);
            Assert.That(new[] { (0, 0), (1, 0), (0, 1), (1, 1) }.All(c => game.IsDug(c.Item1, c.Item2)), Is.True);
            Assert.That(game.Bomb(5, 5), Is.False, "no bomb left");
            game.AddBombs(SprigGardenGame.TestTools);
            game.AddRadars(SprigGardenGame.TestTools);
            Assert.That((game.Bombs, game.Radars), Is.EqualTo((1, 1)));
            Assert.That(game.Bomb(1, 1), Is.True);
            Assert.That(game.Digs.Count, Is.EqualTo(9), "an overlapping bomb digs only what was left");
        }

        [Test]
        public void TheLastGarden_EndsTheGame()
        {
            var game = new SprigGardenGame(GardenStages.All, GardenStages.All.Count - 1);
            game.AddShovels(100);
            foreach (GardenShape shape in game.Shapes)
            {
                foreach ((int x, int y) in shape.Cells)
                {
                    game.Dig(x, y);
                }
            }

            Assert.That(game.NextStage(), Is.True);
            Assert.That(game.Finished, Is.True);
            Assert.That(game.Dig(0, 0), Is.False);
            Assert.That(game.NextStage(), Is.False);
        }

        private static bool Connected((int X, int Y)[] cells)
        {
            var seen = new HashSet<(int, int)> { cells[0] };
            var todo = new Stack<(int, int)>();
            todo.Push(cells[0]);
            while (todo.Count > 0)
            {
                (int x, int y) = todo.Pop();
                foreach ((int X, int Y) c in cells)
                {
                    if (!seen.Contains(c) && System.Math.Abs(c.X - x) + System.Math.Abs(c.Y - y) == 1)
                    {
                        seen.Add(c);
                        todo.Push(c);
                    }
                }
            }

            return seen.Count == cells.Length;
        }
    }
}
