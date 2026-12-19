using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// Flower Pop's rules (the owner's Flower_Pop.md of 2026-12-19 and his test.js): the masks, his plan's chain and timing, his
    /// sample paths, the stages' boards, the cans, the save.
    /// </summary>
    public class FlowerPopGameTests
    {
        private static readonly string[] Play = FlowerPopData.Boards[0];
        private static readonly string[] Mix = FlowerPopData.Boards[1];

        /// <summary>His reference.json: any flower clears the pond (for checking the chain only).</summary>
        private static readonly string[] Reference =
            "Y1 P2 B3 . V1 P1 V2 Y1 B2 P3 B2 . P2 Y1 V2 V3 B1 . P2 G1 P1 Y2 B2 V1 .".Split(' ');

        [Test]
        public void TheMasks_AreHisTypes_OneBitADirection()
        {
            Assert.That(new string(FlowerPopData.Letters), Is.EqualTo("PYBVGDLT"));
            Assert.That(FlowerPopRules.MaskOf(0), Is.EqualTo(0b01010101), "the plus: up, right, down, left");
            Assert.That(FlowerPopRules.MaskOf(1), Is.EqualTo(0b10101010), "the cross: the four diagonals");
            Assert.That(FlowerPopRules.MaskOf(4), Is.EqualTo(0xFF), "gold: all eight");
            Assert.That(FlowerPopRules.MaskOf(7), Is.EqualTo((1 << 0) | (1 << 2) | (1 << 6)), "T: left, up, right");
            for (int t = 0; t < FlowerPopData.Letters.Length; t++)
            {
                Assert.That(FlowerPopRules.MaskOf(t), Is.Not.Zero);
                Assert.That(FlowerPopData.Rays[t].Distinct().Count(), Is.EqualTo(FlowerPopData.Rays[t].Length), "no direction twice");
                Assert.That(FlowerPopData.Rays[t].All(d => d >= 0 && d <= 7), Is.True);
            }

            Assert.That(FlowerPopRules.Step(0), Is.EqualTo((0, -1)), "0 is up");
            Assert.That(FlowerPopRules.Step(3), Is.EqualTo((1, 1)), "3 is down-right");
            Assert.That(FlowerCell.Parse("P2"), Is.EqualTo(new FlowerCell(0, 2)));
            Assert.That(FlowerCell.Parse("."), Is.EqualTo(FlowerCell.Empty));
            Assert.That(FlowerCell.Parse("Q1"), Is.Null);
            Assert.That(FlowerCell.Parse("P0"), Is.Null);
            Assert.That(FlowerCell.Parse("P"), Is.Null);
        }

        [Test]
        public void HisTest_EveryStartPopsEachFlowerOnce_AndEmptyPadsStartNothing()
        {
            foreach (string[] codes in new[] { Play, Mix, Reference })
            {
                FlowerCell[] board = FlowerPopRules.Board(codes);
                for (int i = 0; i < FlowerPopRules.Cells; i++)
                {
                    FlowerPopPlan plan = FlowerPopRules.Plan(board, i);
                    Assert.That(plan.Hits.Select(h => h.Cell).Distinct().Count(), Is.EqualTo(plan.Hits.Count), "a flower pops once");
                    if (!board[i].IsFlower)
                    {
                        Assert.That(plan.Hits, Is.Empty);
                        Assert.That(plan.Rays, Is.Empty);
                    }
                    else if (codes == Reference)
                    {
                        Assert.That(plan.Hits.Count, Is.EqualTo(21), "his reference: any flower clears it");
                    }

                    Assert.That(plan.After.Count(c => c.IsFlower), Is.EqualTo(FlowerPopRules.Flowers(board) - plan.Hits.Count));
                }
            }

            Assert.That(FlowerPopRules.Plan(FlowerPopRules.Board(Play), 12).Hits.Count, Is.EqualTo(12), "his: on play the centre sets off 12 of 21");
        }

        [Test]
        public void HisPaths_ClearPlayAndMix()
        {
            foreach ((string[] codes, int[] path) in new[] { (Play, new[] { 21, 4, 19, 5 }), (Mix, new[] { 0, 23, 24 }) })
            {
                FlowerCell[] board = FlowerPopRules.Board(codes);
                foreach (int i in path)
                {
                    Assert.That(board[i].IsFlower, Is.True, "his path taps a flower");
                    board = FlowerPopRules.Plan(board, i).After;
                }

                Assert.That(FlowerPopRules.Flowers(board), Is.Zero);
            }
        }

        [Test]
        public void ThePlan_KeepsHisTiming_AndTheRaysWalkCellByCell()
        {
            FlowerPopPlan plan = FlowerPopRules.Plan(FlowerPopRules.Board(Play), 12);
            Assert.That(plan.Hits[0], Is.EqualTo(new FlowerHit(12, FlowerPopData.WaterMs)), "the water lands first");
            Assert.That(plan.Hits.Select(h => h.AtMs), Is.Ordered, "in the order of time");
            foreach (FlowerHit hit in plan.Hits.Skip(1))
            {
                FlowerRay ray = plan.Rays.First(r => r.To == hit.Cell && r.EndMs == hit.AtMs);
                Assert.That(ray.EndMs - ray.StartMs, Is.EqualTo(FlowerPopData.StepMs));
                (int dx, int dy) = FlowerPopRules.Step(ray.Direction);
                Assert.That(ray.To - ray.From, Is.EqualTo((5 * dy) + dx), "a ray moves one cell a step");
            }

            // The centre's P2: its first ray cell 95 ms after the water, then 120 ms a cell.
            Assert.That(plan.Rays.Where(r => r.From == 12).Select(r => r.EndMs).Distinct(), Is.EqualTo(new[] { FlowerPopData.WaterMs + FlowerPopData.RelayMs + FlowerPopData.StepMs }));
            Assert.That(plan.EndMs, Is.EqualTo(plan.Rays.Max(r => r.EndMs)), "the last ray ends the chain here");
            Assert.That(plan.HitAt(12), Is.EqualTo(FlowerPopData.WaterMs));
            Assert.That(plan.HitAt(3), Is.EqualTo(-1), "an empty pad is never hit");
        }

        [Test]
        public void ARay_PassesEmptyPadsAndFlowers_UpToItsReach()
        {
            // A blue (left, right) 3 in the corner of an otherwise empty pond but for two violets (up, down) 1 on its row.
            var codes = Enumerable.Repeat(".", 25).ToArray();
            codes[0] = "B3";
            codes[2] = "V1";
            codes[4] = "V1";
            FlowerPopPlan plan = FlowerPopRules.Plan(FlowerPopRules.Board(codes), 0);
            Assert.That(plan.Hits.Select(h => h.Cell), Is.EqualTo(new[] { 0, 2 }), "reach 3 gets past the empty pad 1 to the violet on 2, but not to 4");
            Assert.That(plan.Rays.Where(r => r.Direction == 2).Select(r => r.To), Is.EqualTo(new[] { 1, 2, 3 }));
            Assert.That(plan.Rays.Where(r => r.Direction == 6), Is.Empty, "a ray leaving the pond stops at its edge");
            Assert.That(plan.Rays.Where(r => r.Direction == 4).Select(r => (r.From, r.To)), Is.EqualTo(new[] { (2, 7) }), "the violet's ray up leaves the pond, down reaches pad 7");
            Assert.That(plan.Rays.Where(r => r.Direction == 0), Is.Empty);
        }

        [Test]
        public void TheStages_AreHisPlayAndMix_ThenFourOfHisRules_NoneClearedByOneTap()
        {
            Assert.That(FlowerPopPlanData.Stages, Is.EqualTo(6));
            Assert.That(FlowerPopData.Fewest, Is.EqualTo(new[] { 4, 3, 4, 4, 5, 5 }));
            for (int s = 0; s < FlowerPopPlanData.Stages; s++)
            {
                FlowerCell[] board = FlowerPopRules.Board(FlowerPopData.Boards[s]);
                Assert.That(Fewest(board), Is.EqualTo(FlowerPopData.Fewest[s]), "stage " + (s + 1));
                int flowers = FlowerPopRules.Flowers(board);
                int best = Enumerable.Range(0, 25).Where(i => board[i].IsFlower).Max(i => FlowerPopRules.Plan(board, i).Hits.Count);
                Assert.That(best, Is.LessThan(flowers), "no first tap clears a pond");
            }

            Assert.That(Enumerable.Range(0, 6).Select(s => FlowerPopPlanData.Reward(s) != null), Is.EqualTo(new[] { false, true, false, true, false, true }), "a chest at 2 and 4, the royal at 6");
            Assert.That(FlowerPopPlanData.Reward(5)!.Royal, Is.True);
            Assert.That(FlowerPopPlanData.NextChest(0), Is.EqualTo(1));
            Assert.That(FlowerPopPlanData.NextChest(2), Is.EqualTo(3));
            Assert.That(FlowerPopPlanData.NextChest(6), Is.EqualTo(-1));
        }

        [Test]
        public void AWatering_CostsOneCanForTheWholeChain_AndAClearedPondAdvances()
        {
            var game = new FlowerPopGame();
            Assert.That(game.Cans, Is.EqualTo(FlowerPopPlanData.StartCans));
            Assert.That(game.Water(3), Is.Null, "an empty pad");
            Assert.That(game.Cans, Is.EqualTo(FlowerPopPlanData.StartCans), "nothing spent");
            int flowers = game.Flowers;
            FlowerPopPlan? plan = game.Water(12);
            Assert.That(plan, Is.Not.Null);
            Assert.That(game.Cans, Is.EqualTo(FlowerPopPlanData.StartCans - 1), "one can for the chain");
            Assert.That(game.Flowers, Is.EqualTo(flowers - plan!.Hits.Count));
            Assert.That(game.Operations, Is.EqualTo(1));

            game = new FlowerPopGame();
            foreach (int i in new[] { 21, 4, 19, 5 })
            {
                Assert.That(game.Water(i), Is.Not.Null);
            }

            Assert.That(game.Cleared, Is.True);
            Assert.That(game.StagesDone, Is.EqualTo(1));
            Assert.That(game.CanWater(0), Is.False, "nothing to water until the next pond");
            Assert.That(game.Cans, Is.EqualTo(1), "the cans left carry over");
            Assert.That(game.Advance(), Is.True);
            Assert.That(game.Stage, Is.EqualTo(1));
            Assert.That(game.Board.Select(c => c.Code), Is.EqualTo(Mix));
            Assert.That(game.Cans, Is.EqualTo(1));
            Assert.That(game.Advance(), Is.False, "only a cleared pond advances");
        }

        [Test]
        public void NoCans_NoWatering_UntilAWinOrTheTestGivesSome()
        {
            var game = new FlowerPopGame();
            for (int k = 0; k < FlowerPopPlanData.StartCans && game.CanWater(game.Board.ToList().FindIndex(c => c.IsFlower)); k++)
            {
                game.Water(game.Board.ToList().FindIndex(c => c.IsFlower));
            }

            Assert.That(game.Cans, Is.Zero);
            int left = game.Board.ToList().FindIndex(c => c.IsFlower);
            if (left >= 0)
            {
                Assert.That(game.Water(left), Is.Null, "no can, no watering");
            }

            game.AddCans(FlowerPopPlanData.TestCans);
            Assert.That(game.Cans, Is.EqualTo(FlowerPopPlanData.TestCans));
            game.AddCans(-3);
            Assert.That(game.Cans, Is.EqualTo(FlowerPopPlanData.TestCans), "a negative grant adds nothing");
        }

        [Test]
        public void TheLastStage_FinishesTheGame()
        {
            var game = new FlowerPopGame();
            for (int s = 0; s < FlowerPopPlanData.Stages; s++)
            {
                game.AddCans(10);
                while (!game.Cleared)
                {
                    FlowerCell[] board = game.Board.ToArray();
                    int best = Enumerable.Range(0, 25).Where(i => board[i].IsFlower).OrderByDescending(i => FlowerPopRules.Plan(board, i).Hits.Count).First();
                    game.Water(best);
                }

                if (s < FlowerPopPlanData.Stages - 1)
                {
                    Assert.That(game.Finished, Is.False);
                    Assert.That(game.Advance(), Is.True);
                }
            }

            Assert.That(game.Finished, Is.True);
            Assert.That(game.StagesDone, Is.EqualTo(6));
            Assert.That(game.Advance(), Is.False);
            game.Restart();
            Assert.That(game.Stage, Is.Zero);
            Assert.That(game.Finished, Is.False);
            Assert.That(game.Board.Select(c => c.Code), Is.EqualTo(Play));
        }

        [Test]
        public void TheState_IsWrittenAndReadBack_ABrokenOneStartsFresh()
        {
            var game = new FlowerPopGame();
            game.Water(12);
            game.AddCans(7);
            FlowerPopGame back = FlowerPopGame.Parse(game.Format());
            Assert.That(back.Stage, Is.EqualTo(game.Stage));
            Assert.That(back.Cans, Is.EqualTo(game.Cans));
            Assert.That(back.Board.Select(c => c.Code), Is.EqualTo(game.Board.Select(c => c.Code)));
            Assert.That(back.Operations, Is.EqualTo(1));
            Assert.That(back.Cleared, Is.False);

            foreach (int i in new[] { 21, 4, 19, 5 })
            {
                back.Water(i);
            }

            FlowerPopGame cleared = FlowerPopGame.Parse(back.Format());
            Assert.That(cleared.Cleared, Is.True, "a cleared pond read back waits for its passage");
            Assert.That(cleared.Advance(), Is.True);

            Assert.That(FlowerPopGame.Parse(null).Stage, Is.Zero);
            Assert.That(FlowerPopGame.Parse(new[] { "stage=9", "cans=1" }).Cans, Is.EqualTo(FlowerPopPlanData.StartCans), "a broken state starts fresh");
            Assert.That(FlowerPopGame.Parse(new[] { "stage=1", "cans=2", "board=P1 Q9" }).Stage, Is.Zero);
            Assert.That(FlowerPopGame.RewardKey(3, "p1"), Is.EqualTo("event.flowerpop.stage4:p1"));
        }

        /// <summary>The fewest taps that clear <paramref name="board"/> (breadth-first over the flowers left, as boards.py).</summary>
        private static int Fewest(FlowerCell[] board)
        {
            int start = 0;
            for (int i = 0; i < 25; i++)
            {
                if (board[i].IsFlower)
                {
                    start |= 1 << i;
                }
            }

            var frontier = new HashSet<int> { start };
            var seen = new HashSet<int> { start };
            for (int depth = 0; depth < 12; depth++)
            {
                if (frontier.Contains(0))
                {
                    return depth;
                }

                var next = new HashSet<int>();
                foreach (int left in frontier)
                {
                    var b = new FlowerCell[25];
                    for (int i = 0; i < 25; i++)
                    {
                        b[i] = (left & (1 << i)) != 0 ? board[i] : FlowerCell.Empty;
                    }

                    for (int i = 0; i < 25; i++)
                    {
                        if ((left & (1 << i)) == 0)
                        {
                            continue;
                        }

                        int after = left;
                        foreach (FlowerHit h in FlowerPopRules.Plan(b, i).Hits)
                        {
                            after &= ~(1 << h.Cell);
                        }

                        if (seen.Add(after))
                        {
                            next.Add(after);
                        }
                    }
                }

                frontier = next;
            }

            return 99;
        }
    }
}
