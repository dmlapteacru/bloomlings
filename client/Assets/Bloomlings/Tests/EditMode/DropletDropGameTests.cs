using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>Droplet Drop's rules (the owner's mockup of 2026-12-16, plan §1.6): the leaves' rows, a drop's way down, its pot's points, the drops and the milestones.</summary>
    public class DropletDropGameTests
    {
        [Test]
        public void TheBoard_IsTheMockups_SixLanes_LeafRowsOfSixAndFiveInTurn_PotsOf5To50()
        {
            Assert.That((DropletBoard.Lanes, DropletBoard.LeafRows), Is.EqualTo((6, 7)));
            Assert.That(DropletBoard.PotPoints, Is.EqualTo(new[] { 5, 10, 20, 50, 20, 10 }));
            for (int row = 0; row < DropletBoard.LeafRows; row++)
            {
                int leaves = Enumerable.Range(0, 12).Count(h => DropletBoard.HasLeaf(row, h * 0.5f));
                Assert.That(leaves, Is.EqualTo(row % 2 == 0 ? 6 : 5), "row " + row);
            }
        }

        [Test]
        public void EveryWayDown_HitsALeafInEveryRow_StepsHalfALane_AndEndsInAPot()
        {
            for (int start = 0; start < DropletBoard.Lanes; start++)
            {
                for (uint bits = 0; bits < 256; bits++)
                {
                    float[] path = DropletBoard.Fall(start, bits);
                    Assert.That(path.Length, Is.EqualTo(DropletBoard.LeafRows + 2));
                    Assert.That(path[0], Is.EqualTo((float)start));
                    for (int row = 0; row < DropletBoard.LeafRows; row++)
                    {
                        Assert.That(DropletBoard.HasLeaf(row, path[row]), Is.True, "lane " + start + " bits " + bits + " row " + row + " at " + path[row]);
                        Assert.That(System.Math.Abs(path[row + 1] - path[row]), Is.EqualTo(0.5f), "half a lane a bounce");
                    }

                    float pot = path[path.Length - 1];
                    Assert.That(pot, Is.EqualTo((float)System.Math.Round(pot)), "a pot's middle");
                    Assert.That(pot >= 0f && pot <= DropletBoard.Lanes - 1, Is.True);
                }
            }
        }

        [Test]
        public void ADrop_CostsOne_BringsItsPotsPoints_TheSameForTheSameSeed()
        {
            var a = new DropletDropGame();
            var b = new DropletDropGame();
            Assert.That(a.Drops, Is.EqualTo(DropletDropGame.StartDrops));
            Assert.That(a.Drip(-1), Is.Null, "off the board");
            Assert.That(a.Drip(DropletBoard.Lanes), Is.Null);
            DropletRun first = a.Drip(3)!;
            Assert.That(first.Points, Is.EqualTo(DropletBoard.PotPoints[first.Pot]));
            Assert.That((a.Drops, a.Points, a.Runs.Count), Is.EqualTo((DropletDropGame.StartDrops - 1, first.Points, 1)));
            Assert.That(b.Drip(3)!.Path, Is.EqualTo(first.Path), "the same seed, the same way down");
            a.Drip(0);
            Assert.That(a.Drops, Is.EqualTo(0));
            Assert.That(a.Drip(3), Is.Null, "no drop, nothing falls");
            a.AddDrops(DropletDropGame.TestDrops);
            Assert.That(a.Drip(3), Is.Not.Null);

            var other = new DropletDropGame(seed: 7u);
            other.AddDrops(30);
            var mine = new DropletDropGame();
            mine.AddDrops(30);
            var ours = Enumerable.Range(0, 30).Select(_ => mine.Drip(3)!.Pot).ToList();
            var theirs = Enumerable.Range(0, 30).Select(_ => other.Drip(3)!.Pot).ToList();
            Assert.That(ours, Is.Not.EqualTo(theirs), "another seed, other ways");
        }

        [Test]
        public void TheMilestones_FollowThePoints_TheChestLast_AndNothingFallsOnceAllAreReached()
        {
            Assert.That(DropletBoard.Milestones.Count, Is.EqualTo(DropletBoard.Rewards.Count));
            for (int i = 1; i < DropletBoard.Milestones.Count; i++)
            {
                Assert.That(DropletBoard.Milestones[i], Is.GreaterThan(DropletBoard.Milestones[i - 1]));
            }

            Assert.That(DropletBoard.Rewards[DropletBoard.Rewards.Count - 1].Reward, Is.EqualTo(SlingshotRewardKind.Chest));
            var game = new DropletDropGame();
            game.AddDrops(1000);
            int last = 0;
            while (!game.Finished)
            {
                game.Drip(3);
                Assert.That(game.Stage, Is.GreaterThanOrEqualTo(last));
                Assert.That(game.Stage == 0 || game.Points >= DropletBoard.Milestones[game.Stage - 1], Is.True);
                last = game.Stage;
            }

            Assert.That(game.Points, Is.GreaterThanOrEqualTo(DropletBoard.Milestones[DropletBoard.Milestones.Count - 1]));
            Assert.That(game.Drip(3), Is.Null, "every milestone reached: nothing more falls");
        }

        [Test]
        public void TheMiddleLane_BringsAboutTwentyFivePointsADrop_AndAllMilestonesTakeAboutForty()
        {
            // Plan §1.6: about forty drops for the whole game. Over every way down, the lane over the 50 brings on average:
            double sum = 0;
            for (uint bits = 0; bits < 256; bits++)
            {
                float[] path = DropletBoard.Fall(3, bits);
                sum += DropletBoard.PotPoints[(int)System.Math.Round(path[path.Length - 1])];
            }

            double mean = sum / 256.0;
            TestContext.WriteLine("lane 3 mean " + mean.ToString("0.0"));
            Assert.That(mean, Is.InRange(18.0, 32.0));

            var counts = new List<int>();
            foreach (uint seed in new uint[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 })
            {
                var game = new DropletDropGame(seed);
                game.AddDrops(1000);
                int drops = 0;
                while (!game.Finished)
                {
                    game.Drip(3);
                    drops++;
                }

                counts.Add(drops);
            }

            TestContext.WriteLine("drops to the chest: " + string.Join(", ", counts));
            Assert.That(counts.Average(), Is.InRange(30.0, 55.0));
        }
    }
}
