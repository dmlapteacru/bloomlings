using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>Ladybug Match's rules (the owner's pictures and preview of 2026-12-18; the plan's addendum 02 §3, game 05).</summary>
    public class LadybugMatchGameTests
    {
        /// <summary>The cards of each picture in <paramref name="game"/>'s layout.</summary>
        private static Dictionary<LadybugItem, List<int>> Pairs(LadybugMatchGame game)
        {
            var pairs = new Dictionary<LadybugItem, List<int>>();
            for (int i = 0; i < game.Items.Count; i++)
            {
                if (!pairs.TryGetValue(game.Items[i], out List<int>? list))
                {
                    pairs[game.Items[i]] = list = new List<int>();
                }

                list.Add(i);
            }

            return pairs;
        }

        /// <summary>Two cards of different pictures.</summary>
        private static (int A, int B) Mismatch(LadybugMatchGame game)
        {
            for (int b = 1; b < game.Items.Count; b++)
            {
                if (game.Items[b] != game.Items[0] && game.States[b] == LadybugCardState.Down)
                {
                    return (0, b);
                }
            }

            throw new AssertionException("no mismatch");
        }

        [Test]
        public void TheLayouts_GrowFromThreePairsToTwelve_TheGoldenPairFromTheSecond()
        {
            Assert.That(LadybugStages.All.Select(s => (s.Columns, s.Rows)), Is.EqualTo(new[] { (2, 3), (3, 4), (4, 4), (4, 5), (4, 6) }));
            Assert.That(LadybugStages.All.Select(s => s.Pairs), Is.EqualTo(new[] { 3, 6, 8, 10, 12 }));
            Assert.That(LadybugStages.All.Select(s => s.Golden), Is.EqualTo(new[] { false, true, true, true, true }));
            Assert.That(LadybugStages.All[^1].Reward.Reward, Is.EqualTo(SlingshotRewardKind.Chest), "the chest at the end");
            Assert.That(LadybugStages.Rewards(LadybugStages.All).Count, Is.EqualTo(5));
        }

        [Test]
        public void ALayout_HoldsEachPictureTwice_TheStarOnlyAsTheGoldenPair_TheSameFromItsSeed()
        {
            foreach (LadybugStage stage in LadybugStages.All)
            {
                LadybugItem[] cards = LadybugMatchGame.Layout(stage.Pairs, stage.Golden, stage.Seed);
                Assert.That(cards.Length, Is.EqualTo(stage.Columns * stage.Rows));
                Assert.That(cards.GroupBy(c => c).All(g => g.Count() == 2), Is.True, "each picture twice");
                Assert.That(cards.Distinct().Count(), Is.EqualTo(stage.Pairs));
                Assert.That(cards.Contains(LadybugItem.Star), Is.EqualTo(stage.Golden), "the star is the golden pair's");
                Assert.That(LadybugMatchGame.Layout(stage.Pairs, stage.Golden, stage.Seed), Is.EqualTo(cards), "the same seed, the same layout");
            }

            Assert.That(LadybugMatchGame.Layout(6, true, 19u), Is.Not.EqualTo(LadybugMatchGame.Layout(6, true, 20u)), "another seed, another layout");
            Assert.That(LadybugMatchGame.Layout(16, true, 3u).Distinct().Count(), Is.EqualTo(16), "all sixteen fit");
        }

        [Test]
        public void APair_StaysOpenAndCostsNothing_AMiss_CostsALeaf_AndTurnsBack()
        {
            var game = new LadybugMatchGame();
            int leaves = game.Leaves;
            (int a, int b) = Mismatch(game);
            Assert.That(game.Flip(a).Kind, Is.EqualTo(LadybugFlipKind.First));
            Assert.That(game.First, Is.EqualTo(a));
            Assert.That(game.Flip(a).Kind, Is.EqualTo(LadybugFlipKind.Refused), "the card up takes no second tap");
            LadybugFlip miss = game.Flip(b);
            Assert.That((miss.Kind, miss.First, miss.Second), Is.EqualTo((LadybugFlipKind.Mismatch, a, b)));
            Assert.That(game.Leaves, Is.EqualTo(leaves - 1), "a miss costs a leaf");
            Assert.That((game.States[a], game.States[b]), Is.EqualTo((LadybugCardState.Up, LadybugCardState.Up)), "both held up");
            Assert.That(game.Flip(b).Kind, Is.EqualTo(LadybugFlipKind.Refused), "a held card takes no tap");
            game.Conceal();
            Assert.That((game.States[a], game.States[b], game.Missed), Is.EqualTo((LadybugCardState.Down, LadybugCardState.Down, (-1, -1))));

            List<int> pair = Pairs(game)[game.Items[a]];
            game.Flip(pair[0]);
            LadybugFlip match = game.Flip(pair[1]);
            Assert.That(match.Kind, Is.EqualTo(LadybugFlipKind.Match));
            Assert.That(game.Leaves, Is.EqualTo(leaves - 1), "a pair costs nothing");
            Assert.That(game.Found, Is.EqualTo(1));
            Assert.That(game.Flip(pair[0]).Kind, Is.EqualTo(LadybugFlipKind.Refused), "a found card stays open");
        }

        [Test]
        public void ATapWhileAMissIsUp_TurnsItBackFirst()
        {
            var game = new LadybugMatchGame();
            (int a, int b) = Mismatch(game);
            game.Flip(a);
            game.Flip(b);
            int c = Enumerable.Range(0, game.Items.Count).First(i => i != a && i != b);
            Assert.That(game.Flip(c).Kind, Is.EqualTo(LadybugFlipKind.First));
            Assert.That((game.States[a], game.States[b], game.States[c]), Is.EqualTo((LadybugCardState.Down, LadybugCardState.Down, LadybugCardState.Up)));
        }

        [Test]
        public void AnAttempt_StartsOnlyWithALeaf_ItsFirstCardKept_AndTheSecondAlwaysTaken()
        {
            var game = new LadybugMatchGame();
            game.AddLeaves(-5);
            Assert.That(game.Leaves, Is.EqualTo(LadybugMatchGame.StartLeaves), "no negative gift");
            while (game.Leaves > 0)
            {
                (int a, int b) = Mismatch(game);
                game.Flip(a);
                game.Flip(b);
                game.Conceal();
            }

            Assert.That(game.Flip(0).Kind, Is.EqualTo(LadybugFlipKind.Refused), "no leaf, no attempt");
            game.AddLeaves(1);
            Assert.That(game.Flip(0).Kind, Is.EqualTo(LadybugFlipKind.First));
            Assert.That(game.First, Is.EqualTo(0), "the first card stays up (the page left and back)");
            int other = Enumerable.Range(1, game.Items.Count - 1).First(i => game.Items[i] != game.Items[0]);
            Assert.That(game.Flip(other).Kind, Is.EqualTo(LadybugFlipKind.Mismatch), "the attempt's second card is always taken");
            Assert.That(game.Leaves, Is.EqualTo(0));
            game.AddLeaves(LadybugMatchGame.TestLeaves);
            Assert.That(game.Leaves, Is.EqualTo(LadybugMatchGame.TestLeaves));
        }

        [Test]
        public void TheLastPair_FinishesTheLayout_TheNextComesOnAtOnce_ThePreviousKept()
        {
            var game = new LadybugMatchGame();
            LadybugItem[] first = game.Items.ToArray();
            LadybugFlip last = default;
            foreach (List<int> pair in Pairs(game).Values)
            {
                game.Flip(pair[0]);
                last = game.Flip(pair[1]);
            }

            Assert.That((last.Kind, last.Cleared), Is.EqualTo((LadybugFlipKind.Match, true)));
            Assert.That(game.Stage, Is.EqualTo(1), "the next layout on at once");
            Assert.That(game.Items.Count, Is.EqualTo(12));
            Assert.That(game.States.All(s => s == LadybugCardState.Down), Is.True, "all face down");
            Assert.That((game.Found, game.First, game.Missed), Is.EqualTo((0, -1, (-1, -1))));
            Assert.That(game.Previous!.Stage, Is.EqualTo(0));
            Assert.That(game.Previous.Items, Is.EqualTo(first));
            Assert.That(game.Previous.States.All(s => s == LadybugCardState.Found), Is.True, "the layout done, as it stood");
        }

        [Test]
        public void TheGoldenPair_SaysSo_AndAllLayoutsFinishTheGame()
        {
            var game = new LadybugMatchGame(stage: 1);
            bool goldenSeen = false;
            while (!game.Finished)
            {
                Dictionary<LadybugItem, List<int>> pairs = Pairs(game);
                foreach ((LadybugItem item, List<int> pair) in pairs)
                {
                    game.Flip(pair[0]);
                    LadybugFlip flip = game.Flip(pair[1]);
                    Assert.That(flip.Golden, Is.EqualTo(item == LadybugItem.Star));
                    goldenSeen |= flip.Golden;
                }
            }

            Assert.That(goldenSeen, Is.True);
            Assert.That(game.Stage, Is.EqualTo(game.StageCount));
            Assert.That(game.Flip(0).Kind, Is.EqualTo(LadybugFlipKind.Refused), "nothing after the last layout");
            Assert.That(game.Previous!.Stage, Is.EqualTo(game.StageCount - 1), "the last layout kept for the page");
            Assert.That((game.FitColumns, game.FitRows), Is.EqualTo((4, 6)));
        }
    }
}
